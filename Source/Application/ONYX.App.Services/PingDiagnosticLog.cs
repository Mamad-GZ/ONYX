using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class PingDiagnosticLog
{
	private static readonly object Gate;

	private static long Dropped;

	private static readonly Channel<(bool Helper, string Trace, string Stage, IReadOnlyDictionary<string, long> Metrics)> Queue;

	static PingDiagnosticLog()
	{
		Gate = new object();
		Queue = Channel.CreateBounded<(bool, string, string, IReadOnlyDictionary<string, long>)>(new BoundedChannelOptions(128)
		{
			FullMode = BoundedChannelFullMode.Wait,
			SingleReader = true,
			AllowSynchronousContinuations = false
		});
		Task.Run(async delegate
		{
			await foreach ((bool, string, string, IReadOnlyDictionary<string, long>) item in Queue.Reader.ReadAllAsync())
			{
				try
				{
					Append(Path.Combine(Environment.GetFolderPath(item.Item1 ? Environment.SpecialFolder.CommonApplicationData : Environment.SpecialFolder.LocalApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFh()), item.Item2, item.Item3, item.Item4);
				}
				catch
				{
				}
			}
		});
	}

	public static string Trace(string sessionId)
	{
		if (!Guid.TryParseExact(sessionId, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtA(), out var result))
		{
			throw new FormatException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFd());
		}
		return Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(result.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtA())))).Substring(0, 16).ToLowerInvariant();
	}

	public static long Phase(string? phase)
	{
		return (!(phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd())) ? ((phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFE()) ? 1 : ((phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EER()) ? 2 : ((phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFe()) ? 3 : ((!(phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EEt())) ? 5 : 4)))) : 0;
	}

	public static void Write(bool helper, string trace, string stage, IReadOnlyDictionary<string, long> metrics)
	{
		try
		{
			if (trace.Length <= 32 && stage.Length <= 64 && metrics.Count <= 22)
			{
				Dictionary<string, long> item = new Dictionary<string, long>(metrics)
				{
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFF()] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFf()] = Environment.TickCount64
				};
				if (!Queue.Writer.TryWrite((helper, trace, stage, item)))
				{
					Interlocked.Increment(ref Dropped);
				}
			}
		}
		catch
		{
		}
	}

	internal static bool Append(string path, string trace, string stage, IReadOnlyDictionary<string, long> metrics, int maxBytes = 524288)
	{
		if (!Regex.IsMatch(trace, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFG()) || !Regex.IsMatch(stage, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFg()) || metrics.Count > 24 || metrics.Keys.Any((string k) => !Regex.IsMatch(k, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GKr())) || maxBytes < 1024)
		{
			return false;
		}
		string text = JsonSerializer.Serialize(new
		{
			schema = 1,
			utc = DateTimeOffset.UtcNow,
			monotonic_ms = Environment.TickCount64,
			version = typeof(PingDiagnosticLog).Assembly.GetName().Version?.ToString(),
			build = typeof(PingDiagnosticLog).Assembly.ManifestModule.ModuleVersionId.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()),
			trace = trace,
			stage = stage,
			dropped_records = Interlocked.Read(ref Dropped),
			metrics = metrics
		});
		if (Encoding.UTF8.GetByteCount(text) > 2048 || Encoding.UTF8.GetByteCount(text) + 1 > maxBytes)
		{
			return false;
		}
		try
		{
			lock (Gate)
			{
				Directory.CreateDirectory(Path.GetDirectoryName(path));
				if (File.Exists(path) && (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
				{
					return false;
				}
				if (File.Exists(path) && new FileInfo(path).Length + Encoding.UTF8.GetByteCount(text) + 1 > maxBytes)
				{
					File.Move(path, path + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iY(), overwrite: true);
				}
				File.AppendAllText(path, text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZ(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	internal static void AddToExport(ZipArchive zip, string mainLog, string helper)
	{
		List<string> list = new List<string>();
		(string, string)[] array = new(string, string)[2]
		{
			(mainLog, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azW()),
			(helper, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEY())
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, string) tuple = array[i];
			string[] array2 = new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iY()
			};
			foreach (string text in array2)
			{
				string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFH() + tuple.Item2 + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdu();
				try
				{
					string path = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(tuple.Item1)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFh() + text);
					if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
					{
						list.Add(text2);
						continue;
					}
					using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
					using Stream stream = zip.CreateEntry(text2, CompressionLevel.Optimal).Open();
					long num = Math.Min(fileStream.Length, 524288L);
					byte[] array3 = new byte[8192];
					while (num > 0)
					{
						int num2 = fileStream.Read(array3, 0, (int)Math.Min(num, array3.Length));
						if (num2 != 0)
						{
							stream.Write(array3, 0, num2);
							num -= num2;
							continue;
						}
						break;
					}
				}
				catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
				{
					list.Add(text2);
				}
			}
		}
		using StreamWriter streamWriter = new StreamWriter(zip.CreateEntry(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFI()).Open());
		streamWriter.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFi());
		streamWriter.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFJ());
		if (list.Count > 0)
		{
			streamWriter.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFj() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list));
		}
	}
}
