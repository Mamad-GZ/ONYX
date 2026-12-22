using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using LibreHardwareMonitor.Hardware;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class AmdIoHost
{
	internal sealed record Request([property: JsonPropertyName("id")] long Id, [property: JsonPropertyName("operation")] string Operation, [property: JsonPropertyName("arguments")] JsonElement Arguments, [property: JsonPropertyName("preserve_reset_debt")] bool PreserveResetDebt = false)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frj());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQ());
			builder.Append(Id.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZW());
			builder.Append((object?)Operation);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsy());
			builder.Append(Arguments.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsZ());
			builder.Append(PreserveResetDebt.ToString());
			return true;
		}
	}

	internal sealed record Response([property: JsonPropertyName("Id")] long Id, [property: JsonPropertyName("Value")] JsonElement Value, [property: JsonPropertyName("Error")] string? Error, [property: JsonPropertyName("State")] Dictionary<string, JsonElement>? State, [property: JsonPropertyName("Logs")] LogEntry[]? Logs = null)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyl());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQ());
			builder.Append(Id.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cl());
			builder.Append(Value.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QM());
			builder.Append((object?)Error);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mn());
			builder.Append(State);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsz());
			builder.Append(Logs);
			return true;
		}
	}

	internal sealed record LogEntry([property: JsonPropertyName("Level")] string Level, [property: JsonPropertyName("Message")] string Message)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTA());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fK());
			builder.Append((object?)Level);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTa());
			builder.Append((object?)Message);
			return true;
		}
	}

	internal const string Flag = "--amd-io-host";

	private static string? _fake;

	private static string? _fakeStatePath;

	private static int _fakeValue;

	private static int _fakeWrites;

	internal static int Run(string[] args)
	{
		try
		{
			SetErrorMode(32771u);
		}
		catch
		{
		}
		using StreamWriter streamWriter = new StreamWriter(Console.OpenStandardOutput(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false))
		{
			AutoFlush = true
		};
		StreamWriter diagnostics = new StreamWriter(Console.OpenStandardError(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false))
		{
			AutoFlush = true
		};
		try
		{
			using StreamReader streamReader = new StreamReader(Console.OpenStandardInput(), Encoding.UTF8);
			_fake = After(args, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIX());
			string text = After(args, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIx());
			if (_fake != null && text == null)
			{
				return 2;
			}
			AmdRestoreDebt.PathOverride = text;
			if (text != null)
			{
				AmdLeverLedger.PathOverride = text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bie();
			}
			LogService.WorkerSink = delegate(string level, string message)
			{
				lock (diagnostics)
				{
					diagnostics.WriteLine(JsonSerializer.Serialize(new LogEntry(level, message)));
				}
			};
			WatchParent(args);
			Mutex mutex = null;
			bool flag = false;
			try
			{
				while (true)
				{
					string text2 = streamReader.ReadLine();
					if (text2 == null)
					{
						break;
					}
					if (text2.Length > 1048576)
					{
						return 2;
					}
					Request request;
					try
					{
						request = JsonSerializer.Deserialize<Request>(text2, AmdIoSession.Json);
					}
					catch
					{
						return 2;
					}
					if ((object)request == null)
					{
						return 2;
					}
					object value = null;
					string text3 = null;
					Dictionary<string, JsonElement> state = null;
					try
					{
						if (!flag)
						{
							if (request.Operation != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiB())
							{
								throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOX());
							}
							string name = LeaseName((_fake == null) ? null : text);
							mutex = new Mutex(initiallyOwned: false, name);
							bool flag2;
							try
							{
								flag2 = mutex.WaitOne(0);
							}
							catch (AbandonedMutexException)
							{
								flag2 = true;
							}
							if (!flag2)
							{
								throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOx());
							}
							AmdIoSession.IsOwner = true;
							if (_fake == null)
							{
								AmdGpuService.ConfigureNativeDebt();
							}
							else
							{
								ConfigureFake(text);
							}
							if (!AmdRestoreDebt.Recover())
							{
								throw new IOException(AmdRestoreDebt.Fault);
							}
							flag = true;
							value = true;
						}
						else if (request.Operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOY())
						{
							if (!AmdRestoreDebt.Recover())
							{
								throw new IOException(AmdRestoreDebt.Fault);
							}
							value = true;
						}
						else
						{
							AmdRestoreDebt.PreserveResetDebt = request.PreserveResetDebt;
							string operation = request.Operation;
							if (!(operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOO()) && !(operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhc()) && !(operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmz()) && !(operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmQ()) && !(operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhA()))
							{
								LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOy() + request.Operation);
							}
							value = ((_fake == null) ? AmdGpuService.NativeDispatch(request.Operation, request.Arguments) : FakeDispatch(request.Operation, request.Arguments));
							string fault = AmdRestoreDebt.Fault;
							if (fault != null)
							{
								throw new IOException(fault);
							}
						}
						state = ((_fake == null) ? AmdGpuService.NativeState() : FakeState());
					}
					catch (Exception ex2)
					{
						text3 = ex2.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex2.Message;
					}
					if (_fake == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIh())
					{
						string operation2 = request.Operation;
						if (!(operation2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiB()) && !(operation2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhA()))
						{
							streamWriter.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJn());
							continue;
						}
					}
					streamWriter.WriteLine(JsonSerializer.Serialize(new Response(request.Id, JsonSerializer.SerializeToElement(value, AmdIoSession.Json), text3, state), AmdIoSession.Json));
					if (text3 != null)
					{
						return 2;
					}
				}
			}
			finally
			{
				if (flag)
				{
					try
					{
						mutex?.ReleaseMutex();
					}
					catch
					{
					}
				}
				mutex?.Dispose();
			}
			return 0;
		}
		finally
		{
			if (diagnostics != null)
			{
				((IDisposable)diagnostics).Dispose();
			}
		}
	}

	internal static string LeaseName(string? fakePath)
	{
		if (fakePath != null)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOZ() + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(fakePath))).Substring(0, 24);
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIw();
	}

	[DllImport("kernel32.dll")]
	private static extern uint SetErrorMode(uint mode);

	private static string? After(string[] args, string key)
	{
		int num = Array.IndexOf(args, key);
		if (num < 0 || num + 1 >= args.Length)
		{
			return null;
		}
		return args[num + 1];
	}

	private static void WatchParent(string[] args)
	{
		long ticks = 0L;
		if (!int.TryParse(After(args, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIY()), out var pid) || !long.TryParse(After(args, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIy()), out ticks))
		{
			Environment.Exit(2);
			return;
		}
		Task.Run(async delegate
		{
			while (true)
			{
				try
				{
					using Process process = Process.GetProcessById(pid);
					if (process.HasExited || process.StartTime.ToUniversalTime().Ticks != ticks)
					{
						Environment.Exit(0);
					}
				}
				catch
				{
					Environment.Exit(0);
				}
				await Task.Delay(500).ConfigureAwait(continueOnCapturedContext: false);
			}
		});
	}

	private static void ConfigureFake(string path)
	{
		_fakeStatePath = path + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIG();
		File.AppendAllText(path + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIM(), Environment.ProcessId + Environment.NewLine);
		_fakeValue = (File.Exists(_fakeStatePath) ? int.Parse(File.ReadAllText(_fakeStatePath), CultureInfo.InvariantCulture) : 0);
		AmdRestoreDebt.Identity = ((_fake == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIF()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOz());
		AmdRestoreDebt.Capabilities = (string _) => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTB();
		AmdRestoreDebt.MatchesFactoryTarget = (string _, int[] a, int[] b) => a.Length == 1 && b.Length == 1 && Math.Abs(a[0] - b[0]) <= 15;
		AmdRestoreDebt.LedgerIds = (string _) => new int[1];
		AmdRestoreDebt.Read = (string _) => new int[1] { _fakeValue };
		AmdRestoreDebt.Write = delegate(string _, int[] values)
		{
			if (_fake == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHX())
			{
				DurableFile.WriteAllText(_fakeStatePath + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Doh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoG());
				Thread.Sleep(-1);
			}
			if (_fake == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHx())
			{
				return false;
			}
			_fakeValue = values[0];
			SaveFake();
			_fakeWrites++;
			return true;
		};
	}

	private static Dictionary<string, JsonElement> FakeState()
	{
		Dictionary<string, JsonElement> state = new Dictionary<string, JsonElement>();
		bool flag = _fake != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km();
		Put(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Doa(), flag);
		Put(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoB(), flag);
		Put(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dob(), true);
		Put(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoC(), true);
		Put(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Doc(), _fakeWrites);
		Put(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoD(), flag);
		Put(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dod(), flag);
		Put(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoE(), flag ? new AmdGpuService.Range(-100, 100, 0) : null);
		return state;
		void Put(string key, object? value)
		{
			state[key] = JsonSerializer.SerializeToElement(value, AmdIoSession.Json);
		}
	}

	private static void SaveFake()
	{
		DurableFile.WriteAllText(_fakeStatePath, _fakeValue.ToString(CultureInfo.InvariantCulture));
	}

	private static object? FakeDispatch(string op, JsonElement args)
	{
		if (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhc())
		{
			if (_fake == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhs())
			{
				Thread.Sleep(-1);
			}
			if (_fake == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhT())
			{
				Environment.Exit(3);
			}
			return new AmdHardwareSensors.Sample(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhE(), Environment.TickCount64, new AmdHardwareSensors.Reading[3]
			{
				new AmdHardwareSensors.Reading(SensorType.Temperature, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhK(), 75f),
				new AmdHardwareSensors.Reading(SensorType.Temperature, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Doe(), 90f),
				new AmdHardwareSensors.Reading(SensorType.SmallData, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoF(), 4096f)
			});
		}
		if (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOO())
		{
			string fake = _fake;
			if (fake == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhz() || ((fake == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIN()) ? true : false))
			{
				DurableFile.WriteAllText(_fakeStatePath + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dof(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoG());
			}
			if (_fake == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhz())
			{
				Thread.Sleep(-1);
			}
			if (_fake == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIN())
			{
				Thread.Sleep(400);
			}
			return new AmdGpuService.Sensors(1370, 2127, 75, null, 1600, 0, 1020, 120, 99);
		}
		if (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNk() || op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhC())
		{
			if (_fake == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHv())
			{
				Thread.Sleep(-1);
			}
			int num = ((op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhC()) ? args[0].GetInt32() : 10);
			AmdRestoreDebt.Before(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dog(), new int[1] { _fakeValue }, new int[1] { num });
			_fakeValue = num;
			SaveFake();
			string fake2 = _fake;
			if (fake2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHW() || fake2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHX() || fake2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHx() || ((fake2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIF()) ? true : false))
			{
				Thread.Sleep(-1);
			}
			if (_fake == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHw())
			{
				Environment.Exit(3);
			}
			_fakeWrites++;
			AmdRestoreDebt.After(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dog());
			return true;
		}
		if (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIT())
		{
			Environment.Exit(3);
		}
		if (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoH())
		{
			AmdRestoreDebt.Before(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dog(), new int[1] { _fakeValue }, new int[1], new int[1]);
			DurableFile.WriteAllText(_fakeStatePath + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Doh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoG());
			Thread.Sleep(-1);
		}
		if (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiD() || op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiE() || op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bih())
		{
			AmdRestoreDebt.Before(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dog(), new int[1] { _fakeValue }, new int[1], new int[1]);
			_fakeValue = ((op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiE()) ? 5 : 0);
			SaveFake();
			_fakeWrites++;
			if (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bih())
			{
				Environment.Exit(3);
			}
			AmdRestoreDebt.After(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dog());
			AmdLeverLedger.Forget(0);
			AmdRestoreDebt.SettleReset((AmdRestoreDebt.Domain _, int[] now) => (Math.Abs(now[0]) <= 15) ? new AmdRestoreDebt.ResetSettlement((int[])now.Clone(), new int[1]) : null);
			return true;
		}
		if (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhF())
		{
			return _fakeValue;
		}
		if (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhA() || op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmH() || op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnI())
		{
			return _fake != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km();
		}
		if (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmq())
		{
			return true;
		}
		if (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmQ())
		{
			if (!(_fake == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km()))
			{
				return new AmdGpuService.Range(-100, 100, 0);
			}
			return null;
		}
		if (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIs())
		{
			if (!(_fake == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km()))
			{
				return new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoI() };
			}
			return Array.Empty<string>();
		}
		if (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmz())
		{
			return _fakeValue;
		}
		if (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOi() || op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOj())
		{
			return 1;
		}
		if (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOl() || op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnU())
		{
			return null;
		}
		throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Doi() + op);
	}
}
