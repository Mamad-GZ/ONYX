using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ONYX.HydroShift2LcdLab;
using ONYX.NetworkHelper.Lighting.Testing;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal static class HydroShift2Worker
{
	[Obfuscation(Exclude = true, ApplyToMembers = true)]
	internal sealed record Request(string Selector, byte[] Jpeg, bool Offline = false, int OfflineDelayMs = 0, string Type = "jpg");

	[Obfuscation(Exclude = true, ApplyToMembers = true)]
	internal sealed record Reply(HydroShift2Result Result, LabEvidence? Evidence);

	internal const string Argument = "--hydroshift2-worker";

	private const int Magic = 843597648;

	private const int MaxReply = 524288;

	private static int _parentId;

	private static long _parentStart;

	internal static bool IsParent(ProcessImageSnapshot image, string helper)
	{
		if (image.Available && image.ProcessId == _parentId && image.CreationTime == _parentStart)
		{
			return string.Equals(image.Path, helper, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static HydroShift2Result Send(string selector, byte[] jpeg, CancellationToken token)
	{
		return SendCore(new Request(selector, jpeg), token).Result;
	}

	internal static HydroShift2Result Play(string selector, byte[] pack, CancellationToken token, Action ready)
	{
		return SendCore(new Request(selector, pack, Offline: false, 0, "pack"), token, closeInputAfterPayload: false, ready).Result;
	}

	internal static HydroShift2Result Power(string selector, int value, CancellationToken token)
	{
		if ((value < 0 || value > 100) ? true : false)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		return SendCore(new Request(selector, new byte[1] { (byte)value }, Offline: false, 0, "power"), token).Result;
	}

	internal static Reply SendCore(Request request, CancellationToken token, bool closeInputAfterPayload = false, Action? ready = null)
	{
		token.ThrowIfCancellationRequested();
		byte[] array = JsonSerializer.SerializeToUtf8Bytes(request);
		using Process process = Process.GetCurrentProcess();
		ProcessStartInfo processStartInfo = new ProcessStartInfo(Environment.ProcessPath ?? throw new InvalidOperationException("worker_executable_unavailable"))
		{
			UseShellExecute = false,
			CreateNoWindow = true,
			WindowStyle = ProcessWindowStyle.Hidden,
			RedirectStandardInput = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			WorkingDirectory = AppContext.BaseDirectory
		};
		processStartInfo.ArgumentList.Add("--hydroshift2-worker");
		processStartInfo.ArgumentList.Add(process.Id.ToString(CultureInfo.InvariantCulture));
		processStartInfo.ArgumentList.Add(process.StartTime.ToUniversalTime().ToFileTimeUtc().ToString(CultureInfo.InvariantCulture));
		Process worker = Process.Start(processStartInfo) ?? throw new IOException("worker_start_failed");
		try
		{
			Task<string> task = ReadLimited(worker.StandardOutput, 524288, () =>
			{
				try
				{
					ready?.Invoke();
				}
				catch
				{
					try
					{
						worker.StandardInput.Close();
					}
					catch (IOException)
					{
					}
					throw;
				}
			});
			Task<string> task2 = ReadLimited(worker.StandardError, 4096);
			Reply reply;
			try
			{
				using (BinaryWriter binaryWriter = new BinaryWriter(worker.StandardInput.BaseStream, Encoding.UTF8, leaveOpen: true))
				{
					binaryWriter.Write(843597648);
					binaryWriter.Write(array.Length);
					binaryWriter.Write(array);
					binaryWriter.Flush();
				}
				if (closeInputAfterPayload)
				{
					worker.StandardInput.Close();
				}
				using (token.Register(() =>
				{
					try
					{
						worker.StandardInput.BaseStream.WriteByte(1);
						worker.StandardInput.BaseStream.Flush();
					}
					catch (IOException)
					{
					}
					catch (ObjectDisposedException)
					{
					}
				}))
				{
					worker.WaitForExit();
					string result = task.GetAwaiter().GetResult();
					task2.GetAwaiter().GetResult();
					if (worker.ExitCode != 0)
					{
						throw new IOException("worker_failed");
					}
					reply = JsonSerializer.Deserialize<Reply>(result) ?? throw new IOException("worker_reply_invalid");
				}
			}
			catch
			{
				reply = new Reply(new HydroShift2Result("worker_failed", null, "RestorePending", "worker_failed", PendingRecovery: true), null);
			}
			finally
			{
				try
				{
					worker.StandardInput.Close();
				}
				catch (IOException)
				{
				}
				if (!worker.HasExited)
				{
					worker.WaitForExit();
				}
			}
			RgbLog.Info("hydroshift2 worker outcome=" + (reply.Result.Error ?? "completed") + " firmware=" + (reply.Result.Firmware ?? "unavailable") + " overlay=" + reply.Evidence?.OverlayCleanup + " recovery=" + (reply.Result.RecoveryError ?? "restored"));
			if (reply.Evidence != null)
			{
				RgbLog.Info("hydroshift2 evidence=" + JsonSerializer.Serialize(reply.Evidence));
			}
			if (!request.Offline && reply.Result.PendingRecovery)
			{
				HydroShift2Result hydroShift2Result = new HydroShift2Upload().Restore();
				reply = reply with
				{
					Result = reply.Result with
					{
						ServiceState = hydroShift2Result.ServiceState,
						RecoveryError = hydroShift2Result.RecoveryError,
						PendingRecovery = hydroShift2Result.PendingRecovery
					}
				};
				RgbLog.Info("hydroshift2 after_owner_exit recovery=" + (hydroShift2Result.RecoveryError ?? "restored") + " pending=" + hydroShift2Result.PendingRecovery);
			}
			return reply;
		}
		finally
		{
			if (worker != null)
			{
				((IDisposable)worker).Dispose();
			}
		}
	}

	private static async Task<string> ReadLimited(StreamReader reader, int maximum, Action? ready = null)
	{
		StringBuilder text = new StringBuilder();
		char[] buffer = new char[1024];
		bool overflow = false;
		bool prefix = true;
		int num;
		while ((num = await reader.ReadAsync(buffer)) != 0)
		{
			if (text.Length + num > maximum)
			{
				overflow = true;
			}
			if (!overflow)
			{
				text.Append(buffer, 0, num);
			}
			if (prefix && text.Length >= 6)
			{
				prefix = false;
				if (text.ToString(0, 6) == "READY\n")
				{
					text.Remove(0, 6);
					ready?.Invoke();
				}
			}
		}
		if (overflow)
		{
			throw new IOException("worker_reply_too_large");
		}
		return text.ToString();
	}

	internal static int Run(string[] args)
	{
		if (args.Length != 3 || !int.TryParse(args[1], out _parentId) || _parentId <= 0 || !long.TryParse(args[2], out _parentStart) || _parentStart <= 0)
		{
			return 2;
		}
		try
		{
			using NativeProcessImageSession nativeProcessImageSession = new NativeProcessImageSession(_parentId);
			if (!IsParent(nativeProcessImageSession.Read(), Environment.ProcessPath))
			{
				return 2;
			}
			BinaryReader reader = new BinaryReader(Console.OpenStandardInput(), Encoding.UTF8, leaveOpen: true);
			try
			{
				if (reader.ReadInt32() != 843597648)
				{
					return 2;
				}
				int num = reader.ReadInt32();
				if (num < 1 || num > 33558528)
				{
					return 2;
				}
				byte[] array = reader.ReadBytes(num);
				if (array.Length != num)
				{
					return 2;
				}
				Request request = JsonSerializer.Deserialize<Request>(array);
				bool flag = (object)request == null || string.IsNullOrEmpty(request.Selector) || request.Selector.Length > 80;
				if (!flag)
				{
					bool flag2;
					switch (request.Type)
					{
					case "jpg":
					case "pack":
					case "power":
						flag2 = true;
						break;
					default:
						flag2 = false;
						break;
					}
					flag = !flag2;
				}
				if (!flag && request.Jpeg != null)
				{
					bool num2;
					if (!(request.Type == "power"))
					{
						num2 = request.Jpeg.Length < 32;
					}
					else
					{
						if (request.Jpeg.Length != 1)
						{
							goto IL_01c0;
						}
						num2 = request.Jpeg[0] > 100;
					}
					if (!num2 && request.Jpeg.Length <= ((request.Type == "pack") ? 25165824 : 153600))
					{
						if (!request.Offline && !ElevationSupport.IsElevated())
						{
							return 2;
						}
						CancellationTokenSource cancel = new CancellationTokenSource();
						try
						{
							Task.Run(() =>
							{
								try
								{
									reader.BaseStream.ReadByte();
									cancel.Cancel();
								}
								catch
								{
								}
							});
							Reply value;
							if (request.Offline)
							{
								int offlineDelayMs = request.OfflineDelayMs;
								if ((offlineDelayMs < 0 || offlineDelayMs > 10000) ? true : false)
								{
									return 2;
								}
								cancel.Token.WaitHandle.WaitOne(request.OfflineDelayMs);
								value = HydroShift2MainSuite.RunOfflineWorker(cancel.Token, request.Type == "pack", () =>
								{
									Console.Write("READY\n");
									Console.Out.Flush();
								}, (request.Type == "power") ? request.Jpeg[0] : (-1));
							}
							else
							{
								HydroShift2Upload hydroShift2Upload = new HydroShift2Upload();
								value = new Reply(hydroShift2Upload.Upload(request.Selector, request.Jpeg, cancel.Token, request.Type, () =>
								{
									Console.Write("READY\n");
									Console.Out.Flush();
								}), hydroShift2Upload.LastEvidence);
							}
							Console.Write(JsonSerializer.Serialize(value));
							Console.Out.Flush();
							return 0;
						}
						finally
						{
							if (cancel != null)
							{
								((IDisposable)cancel).Dispose();
							}
						}
					}
				}
				goto IL_01c0;
				IL_01c0:
				return 2;
			}
			finally
			{
				if (reader != null)
				{
					((IDisposable)reader).Dispose();
				}
			}
		}
		catch
		{
			return 1;
		}
	}
}
