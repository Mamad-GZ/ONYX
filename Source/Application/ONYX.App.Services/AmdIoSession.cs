using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ONYX.App.Engine;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class AmdIoSession
{
	private sealed class FailureScope
	{
		internal MeasurementFailure Failure;
	}

	private sealed class Scope : IDisposable
	{
		[CompilerGenerated]
		private Action _003Crestore_003EP;

		public Scope(Action restore)
		{
			_003Crestore_003EP = restore;
		}

		public void Dispose()
		{
			_003Crestore_003EP();
		}
	}

	internal static readonly JsonSerializerOptions Json = new JsonSerializerOptions
	{
		IncludeFields = true
	};

	internal const int RequestMs = 8000;

	internal const int ExitMs = 2000;

	private static readonly SemaphoreSlim Serial = new SemaphoreSlim(1, 1);

	private static readonly object LifetimeGate = new object();

	private static readonly ConcurrentDictionary<string, JsonElement> Cache = new ConcurrentDictionary<string, JsonElement>();

	private static readonly ConcurrentDictionary<string, byte> Queued = new ConcurrentDictionary<string, byte>();

	private static readonly ConcurrentDictionary<string, long> CachedAt = new ConcurrentDictionary<string, long>();

	private static readonly AsyncLocal<CancellationToken> Cancellation = new AsyncLocal<CancellationToken>();

	private static readonly AsyncLocal<MeasurementFailure> CallerFailure = new AsyncLocal<MeasurementFailure>();

	private static readonly AsyncLocal<FailureScope?> ScopedFailure = new AsyncLocal<FailureScope>();

	private static readonly AsyncLocal<bool> PreserveResetDebt = new AsyncLocal<bool>();

	private static volatile bool _wasEverReady;

	private static int _priorOwnerWrites;

	private static int _ownerWritesObserved;

	private static volatile bool _stopping;

	private static Process? _owner;

	private static nint _job;

	private static Task? _stderr;

	private static long _sequence;

	private static long _generation;

	internal static bool ForbidNativeBackendForTest;

	private static volatile bool _quarantined;

	private static volatile bool _exitConfirmed = true;

	private static MeasurementFailure _failure;

	private static readonly object FailureGate = new object();

	internal static string? FakeScenario;

	internal static string? DebtPathOverride;

	internal static int TimeoutOverrideMs;

	internal static bool RefuseTerminationForTest;

	internal static bool WasEverReady => _wasEverReady;

	internal static int ObservedWritesThisRun => Volatile.Read(ref _priorOwnerWrites) + Volatile.Read(ref _ownerWritesObserved);

	internal static bool IsOwner { get; set; }

	internal static bool ShouldRoute => !IsOwner;

	internal static bool IsQuarantined => _quarantined;

	internal static MeasurementFailure LastFailure
	{
		get
		{
			lock (FailureGate)
			{
				if (!_failure.Present)
				{
					FailureScope value = ScopedFailure.Value;
					return (value != null && value.Failure.Present) ? value.Failure : CallerFailure.Value;
				}
				return _failure;
			}
		}
	}

	internal static bool UiThread
	{
		get
		{
			if (!(SynchronizationContext.Current is WindowsFormsSynchronizationContext))
			{
				return Application.MessageLoop;
			}
			return true;
		}
	}

	internal static IDisposable PushCancellation(CancellationToken token, bool preserveResetDebt = true)
	{
		CancellationToken old = Cancellation.Value;
		FailureScope oldScope = ScopedFailure.Value;
		MeasurementFailure oldCaller = CallerFailure.Value;
		bool oldPreserve = PreserveResetDebt.Value;
		Cancellation.Value = token;
		ScopedFailure.Value = new FailureScope();
		CallerFailure.Value = default(MeasurementFailure);
		PreserveResetDebt.Value = preserveResetDebt;
		return new Scope(delegate
		{
			Cancellation.Value = old;
			ScopedFailure.Value = oldScope;
			CallerFailure.Value = oldCaller;
			PreserveResetDebt.Value = oldPreserve;
		});
	}

	internal static void ThrowIfUnavailable()
	{
		MeasurementFailure lastFailure = LastFailure;
		if (lastFailure.IsCancelled)
		{
			throw new OperationCanceledException(lastFailure.Detail, Cancellation.Value);
		}
		if (_quarantined || lastFailure.IsFailure)
		{
			throw new AmdIoUnavailableException(lastFailure);
		}
	}

	internal static T Call<T>(string operation, T fallback, bool mutation = false, params object?[] arguments)
	{
		if (!ShouldRoute)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoJ());
		}
		CallerFailure.Value = default(MeasurementFailure);
		if (_stopping)
		{
			SetCallerFailure(new MeasurementFailure(MeasurementFailureKind.BackendUnavailable, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Doj()));
			return fallback;
		}
		if (FakeScenario == null && !GpuInfo.HasAmd)
		{
			return fallback;
		}
		string text = operation + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + JsonSerializer.Serialize(arguments, Json);
		if (UiThread)
		{
			if (mutation)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoK() + operation);
				return fallback;
			}
			if (_quarantined)
			{
				return fallback;
			}
			string queryOperation = operation;
			object?[] queryArguments = arguments;
			string queryKey = text;
			if (!Cache.ContainsKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Doa()))
			{
				queryOperation = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhA();
				queryArguments = Array.Empty<object>();
				queryKey = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Doa();
			}
			string text2 = queryOperation;
			if (!(text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOO()) && !(text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmz()) && !(text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmr()) && !(text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnE()))
			{
				_ = text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhA();
			}
			long value;
			long num = (CachedAt.TryGetValue(queryKey, out value) ? (Environment.TickCount64 - value) : long.MaxValue);
			int num2 = ((queryOperation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhA()) ? 5000 : 500);
			long generation = Interlocked.Read(ref _generation);
			if ((!Cache.ContainsKey(queryKey) || num >= num2) && Queued.TryAdd(queryKey, 0))
			{
				Task.Run(delegate
				{
					try
					{
						CallCore(queryOperation, queryArguments, queryKey, CancellationToken.None, generation);
					}
					finally
					{
						Queued.TryRemove(queryKey, out var _);
					}
				});
			}
			return Cached(text, fallback);
		}
		JsonElement? jsonElement = CallCore(operation, arguments, text, Cancellation.Value);
		if (!jsonElement.HasValue)
		{
			return fallback;
		}
		try
		{
			return jsonElement.Value.Deserialize<T>(Json);
		}
		catch (Exception ex)
		{
			Fail(MeasurementFailureKind.BackendUnavailable, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dok() + operation + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoL() + ex.GetType().Name);
			if (Serial.Wait(2000))
			{
				try
				{
					TerminateOwner();
				}
				finally
				{
					Serial.Release();
				}
			}
			return fallback;
		}
	}

	internal static T Cached<T>(string operation, T fallback, params object?[] arguments)
	{
		return Cached(operation + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + JsonSerializer.Serialize(arguments, Json), fallback);
	}

	private static T Cached<T>(string key, T fallback)
	{
		if (!Cache.TryGetValue(key, out var value))
		{
			return fallback;
		}
		try
		{
			return value.Deserialize<T>(Json);
		}
		catch
		{
			return fallback;
		}
	}

	private static JsonElement? CallCore(string operation, object?[] arguments, string key, CancellationToken token, long? queuedGeneration = null)
	{
		if (_quarantined)
		{
			return null;
		}
		if (_stopping)
		{
			SetCallerFailure(new MeasurementFailure(MeasurementFailureKind.BackendUnavailable, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dol()));
			return null;
		}
		using CancellationTokenSource cancellationTokenSource = RequestDeadline(token);
		bool flag = false;
		try
		{
			Serial.Wait(cancellationTokenSource.Token);
			flag = true;
			if (queuedGeneration.HasValue && queuedGeneration.GetValueOrDefault() != Interlocked.Read(ref _generation))
			{
				return null;
			}
			if (_quarantined)
			{
				return null;
			}
			if (_stopping)
			{
				SetCallerFailure(new MeasurementFailure(MeasurementFailureKind.BackendUnavailable, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dol()));
				return null;
			}
			cancellationTokenSource.Token.ThrowIfCancellationRequested();
			if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOq())
			{
				Process owner = _owner;
				if (owner == null || owner.HasExited)
				{
					return null;
				}
			}
			else
			{
				EnsureOwner(cancellationTokenSource.Token);
			}
			JsonElement value = Exchange(operation, arguments, cancellationTokenSource.Token);
			Cache[key] = value;
			CachedAt[key] = Environment.TickCount64;
			AmdLeverLedger.Reload();
			return value;
		}
		catch (OperationCanceledException)
		{
			if (!flag)
			{
				SetCallerFailure(new MeasurementFailure(token.IsCancellationRequested ? MeasurementFailureKind.Cancelled : MeasurementFailureKind.BackendUnavailable, 0, operation + (token.IsCancellationRequested ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dom() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoM())));
				return null;
			}
			Fail(token.IsCancellationRequested ? MeasurementFailureKind.Cancelled : MeasurementFailureKind.BackendUnavailable, 0, operation + (token.IsCancellationRequested ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Don() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoN()));
			TerminateOwner();
			AmdLeverLedger.Reload();
			return null;
		}
		catch (Exception ex2)
		{
			if (!flag)
			{
				return null;
			}
			int code = ((ex2 is Win32Exception ex3) ? ex3.NativeErrorCode : 0);
			Fail(MeasurementFailureKind.BackendUnavailable, code, operation + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex2.Message);
			TerminateOwner();
			AmdLeverLedger.Reload();
			return null;
		}
		finally
		{
			if (flag)
			{
				Serial.Release();
			}
		}
	}

	private static CancellationTokenSource RequestDeadline(CancellationToken token)
	{
		CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(token);
		int num = ((TimeoutOverrideMs > 0) ? TimeoutOverrideMs : 8000);
		TimeSpan? remaining = NetworkHelperClient.ThreadDeadline.Remaining;
		if (remaining.HasValue)
		{
			int num2 = (int)Math.Min(2147483647.0, Math.Floor(remaining.GetValueOrDefault().TotalMilliseconds));
			long num3 = Math.Min(2000L, ((long)num2 + 1L) / 2);
			num = (int)Math.Min(num, Math.Max(0L, num2 - num3));
		}
		if (num <= 0)
		{
			cancellationTokenSource.Cancel();
		}
		else
		{
			cancellationTokenSource.CancelAfter(num);
		}
		return cancellationTokenSource;
	}

	private static int TerminationWaitMs()
	{
		TimeSpan? remaining = NetworkHelperClient.ThreadDeadline.Remaining;
		if (!remaining.HasValue)
		{
			return 2000;
		}
		return (int)Math.Min(2000.0, Math.Max(0.0, Math.Floor(remaining.GetValueOrDefault().TotalMilliseconds)));
	}

	private static void EnsureOwner(CancellationToken token)
	{
		token.ThrowIfCancellationRequested();
		Process owner = _owner;
		if (owner != null && !owner.HasExited)
		{
			return;
		}
		if (_owner != null)
		{
			TerminateOwner();
			if (!_exitConfirmed)
			{
				throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoO());
			}
		}
		if (!_exitConfirmed)
		{
			throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Doo());
		}
		if (_stopping)
		{
			throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dol());
		}
		Interlocked.Add(ref _priorOwnerWrites, Interlocked.Exchange(ref _ownerWritesObserved, 0));
		Interlocked.Increment(ref _generation);
		Cache.Clear();
		CachedAt.Clear();
		if (ForbidNativeBackendForTest && FakeScenario == null)
		{
			throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoP());
		}
		ProcessStartInfo processStartInfo = new ProcessStartInfo(Environment.ProcessPath ?? throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dop()))
		{
			UseShellExecute = false,
			RedirectStandardInput = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			CreateNoWindow = true,
			StandardInputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
			StandardOutputEncoding = Encoding.UTF8,
			StandardErrorEncoding = Encoding.UTF8,
			WorkingDirectory = AppContext.BaseDirectory
		};
		processStartInfo.ArgumentList.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uq());
		processStartInfo.ArgumentList.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIY());
		processStartInfo.ArgumentList.Add(Environment.ProcessId.ToString(CultureInfo.InvariantCulture));
		processStartInfo.ArgumentList.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIy());
		processStartInfo.ArgumentList.Add(Process.GetCurrentProcess().StartTime.ToUniversalTime().Ticks.ToString(CultureInfo.InvariantCulture));
		string fakeScenario = FakeScenario;
		if (fakeScenario != null)
		{
			processStartInfo.ArgumentList.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIX());
			processStartInfo.ArgumentList.Add(fakeScenario);
		}
		string debtPathOverride = DebtPathOverride;
		if (debtPathOverride != null)
		{
			processStartInfo.ArgumentList.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIx());
			processStartInfo.ArgumentList.Add(debtPathOverride);
		}
		_job = WorkerRunner.CreateJob(8192u);
		if (_job == IntPtr.Zero)
		{
			throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoQ());
		}
		token.ThrowIfCancellationRequested();
		_owner = Process.Start(processStartInfo) ?? throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Doq());
		_exitConfirmed = false;
		_stderr = PumpDiagnostics(_owner);
		if (_stopping)
		{
			throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoR());
		}
		if (!WorkerRunner.AssignToJob(_job, _owner))
		{
			throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dor());
		}
		Exchange(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BiB(), Array.Empty<object>(), token);
	}

	private static JsonElement Exchange(string operation, object?[] arguments, CancellationToken token)
	{
		token.ThrowIfCancellationRequested();
		Process? obj = _owner ?? throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoS());
		long num = Interlocked.Increment(ref _sequence);
		string text = JsonSerializer.Serialize(new AmdIoHost.Request(num, operation, JsonSerializer.SerializeToElement(arguments, Json), PreserveResetDebt.Value), Json);
		obj.StandardInput.WriteLineAsync(text.AsMemory(), token).GetAwaiter().GetResult();
		obj.StandardInput.FlushAsync(token).GetAwaiter().GetResult();
		string result = obj.StandardOutput.ReadLineAsync(token).AsTask().GetAwaiter()
			.GetResult();
		if (result == null || result.Length > 1048576)
		{
			throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dos());
		}
		AmdIoHost.Response response = JsonSerializer.Deserialize<AmdIoHost.Response>(result, Json) ?? throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoT());
		if (response.Id != num)
		{
			throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dot());
		}
		AmdIoHost.LogEntry[] array = response.Logs ?? Array.Empty<AmdIoHost.LogEntry>();
		foreach (AmdIoHost.LogEntry logEntry in array)
		{
			if (logEntry.Level == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZK())
			{
				LogService.Error(logEntry.Message);
			}
			else if (logEntry.Level == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZj())
			{
				LogService.Warn(logEntry.Message);
			}
			else
			{
				LogService.Info(logEntry.Message);
			}
		}
		Dictionary<string, JsonElement> state = response.State;
		if (state != null)
		{
			foreach (var (text3, value) in state)
			{
				Cache[text3] = value;
				CachedAt[text3] = Environment.TickCount64;
				if (text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoB() && value.ValueKind == JsonValueKind.True)
				{
					_wasEverReady = true;
				}
				if (text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Doc() && value.TryGetInt32(out var value2))
				{
					_ownerWritesObserved = Math.Max(_ownerWritesObserved, value2);
				}
			}
		}
		string error = response.Error;
		if (error != null && error.Length > 0)
		{
			throw new IOException(error);
		}
		return response.Value;
	}

	private static async Task PumpDiagnostics(Process process)
	{
		try
		{
			while (true)
			{
				string text = await process.StandardError.ReadLineAsync().ConfigureAwait(continueOnCapturedContext: false);
				if (text == null)
				{
					break;
				}
				if (text.Length > 16384)
				{
					continue;
				}
				AmdIoHost.LogEntry logEntry;
				try
				{
					logEntry = JsonSerializer.Deserialize<AmdIoHost.LogEntry>(text);
				}
				catch
				{
					continue;
				}
				if ((object)logEntry != null)
				{
					string message = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTb() + logEntry.Message;
					if (logEntry.Level == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZK())
					{
						LogService.Error(message);
					}
					else if (logEntry.Level == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZj())
					{
						LogService.Warn(message);
					}
					else
					{
						LogService.Info(message);
					}
				}
			}
		}
		catch
		{
		}
	}

	private static void Fail(MeasurementFailureKind kind, int code, string detail)
	{
		lock (FailureGate)
		{
			_failure = new MeasurementFailure(kind, code, detail);
		}
		_quarantined = true;
		LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoU() + detail);
	}

	private static void TerminateOwner()
	{
		lock (LifetimeGate)
		{
			TerminateOwnerLocked();
		}
	}

	private static void TerminateOwnerLocked()
	{
		Process owner = _owner;
		if (owner == null)
		{
			WorkerRunner.CloseJob(_job);
			_job = IntPtr.Zero;
			return;
		}
		try
		{
			if (!owner.HasExited)
			{
				owner.Kill(entireProcessTree: true);
			}
		}
		catch
		{
		}
		WorkerRunner.CloseJob(_job);
		_job = IntPtr.Zero;
		try
		{
			_exitConfirmed = owner.WaitForExit(TerminationWaitMs()) && !RefuseTerminationForTest;
		}
		catch
		{
			_exitConfirmed = false;
		}
		if (!_exitConfirmed)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dou());
			return;
		}
		owner.Dispose();
		_owner = null;
		_stderr = null;
	}

	internal static bool TryRestorePending()
	{
		if (UiThread || _stopping)
		{
			return false;
		}
		CancellationToken value = Cancellation.Value;
		using CancellationTokenSource cancellationTokenSource = RequestDeadline(value);
		bool flag = false;
		try
		{
			Serial.Wait(cancellationTokenSource.Token);
			flag = true;
			cancellationTokenSource.Token.ThrowIfCancellationRequested();
			if (!_exitConfirmed && _quarantined)
			{
				TerminateOwner();
				if (!_exitConfirmed)
				{
					return false;
				}
			}
			cancellationTokenSource.Token.ThrowIfCancellationRequested();
			EnsureOwner(cancellationTokenSource.Token);
			Exchange(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOY(), Array.Empty<object>(), cancellationTokenSource.Token);
			lock (FailureGate)
			{
				_failure = default(MeasurementFailure);
			}
			_quarantined = false;
			AmdLeverLedger.Reload();
			return true;
		}
		catch (Exception ex)
		{
			MeasurementFailure callerFailure = new MeasurementFailure(value.IsCancellationRequested ? MeasurementFailureKind.Cancelled : MeasurementFailureKind.BackendUnavailable, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoV() + ex.Message);
			if (!flag)
			{
				SetCallerFailure(callerFailure);
			}
			else
			{
				Fail(callerFailure.Kind, callerFailure.NativeCode, callerFailure.Detail);
				TerminateOwner();
			}
			return false;
		}
		finally
		{
			if (flag)
			{
				Serial.Release();
			}
		}
	}

	private static void SetCallerFailure(MeasurementFailure failure)
	{
		lock (FailureGate)
		{
			CallerFailure.Value = failure;
			FailureScope value = ScopedFailure.Value;
			if (value != null)
			{
				value.Failure = failure;
			}
		}
	}

	internal static bool CloseForShutdown()
	{
		if (UiThread)
		{
			return false;
		}
		_stopping = true;
		TimeSpan? remaining = NetworkHelperClient.ThreadDeadline.Remaining;
		int millisecondsTimeout = ((!remaining.HasValue) ? 10000 : Math.Min(10000, Math.Max(0, (int)remaining.GetValueOrDefault().TotalMilliseconds)));
		if (!Serial.Wait(millisecondsTimeout))
		{
			Fail(MeasurementFailureKind.BackendUnavailable, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dov());
			TerminateOwner();
			return _exitConfirmed;
		}
		try
		{
			TerminateOwner();
			return _exitConfirmed;
		}
		finally
		{
			Serial.Release();
		}
	}

	internal static void ResetForTest()
	{
		Serial.Wait();
		try
		{
			TerminateOwner();
			if (!_exitConfirmed)
			{
				throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoW());
			}
			Interlocked.Increment(ref _generation);
			_stopping = false;
			_quarantined = false;
			_wasEverReady = false;
			_priorOwnerWrites = (_ownerWritesObserved = 0);
			PreserveResetDebt.Value = false;
			CallerFailure.Value = default(MeasurementFailure);
			ScopedFailure.Value = null;
			lock (FailureGate)
			{
				_failure = default(MeasurementFailure);
			}
			Cache.Clear();
			CachedAt.Clear();
			FakeScenario = null;
			TimeoutOverrideMs = 0;
			DebtPathOverride = null;
			RefuseTerminationForTest = false;
		}
		finally
		{
			Serial.Release();
		}
	}
}
