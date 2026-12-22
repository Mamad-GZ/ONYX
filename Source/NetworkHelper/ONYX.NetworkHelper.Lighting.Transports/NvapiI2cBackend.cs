using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

public sealed class NvapiI2cBackend : IGpuI2cBackend, IDisposable
{
	private readonly struct OpPlan
	{
		public int Refusal { get; }

		public bool Write { get; }

		public bool HasRegister { get; }

		public int Size { get; }

		public byte[]? Payload { get; }

		public OpPlan(int refusal)
		{
			Refusal = refusal;
			Write = false;
			HasRegister = false;
			Size = 0;
			Payload = null;
		}

		public OpPlan(bool write, bool hasRegister, int size, byte[]? payload)
		{
			Refusal = 0;
			Write = write;
			HasRegister = hasRegister;
			Size = size;
			Payload = payload;
		}
	}

	public const int SlowCallLimitMs = 100;

	private readonly INvapiApi _api;

	private readonly IRgbClock _clock;

	private readonly object _call = new object();

	private readonly Dictionary<GpuBusKey, nint> _handles = new Dictionary<GpuBusKey, nint>();

	private readonly HashSet<GpuBusKey> _zotac4a = new HashSet<GpuBusKey>();

	private int _initStatus = int.MinValue;

	private int _enumStatus = int.MinValue;

	private bool _firstReadSeen;

	private volatile bool _latencyTripped;

	private volatile bool _recoverySpent;

	private long _latencyAt;

	public const long RecoveryCooldownMs = 60000L;

	private readonly Dictionary<GpuBusKey, GpuQuad> _quads = new Dictionary<GpuBusKey, GpuQuad>();

	private long _reads;

	private long _writes;

	private long _errors;

	private long _slow;

	private long _totalMs;

	private long _maxMs;

	private long _nextReportAt;

	private bool _errorLogged;

	public const int SlowSampleMs = 20;

	public const long FirstReportMs = 60000L;

	public const long ReportIntervalMs = 600000L;

	public bool LatencyTripped => _latencyTripped;

	internal string LatencyState
	{
		get
		{
			if (_latencyTripped)
			{
				if (!_recoverySpent)
				{
					if (_clock.NowMs - Interlocked.Read(in _latencyAt) >= 60000)
					{
						return "latency_retry";
					}
					return "latency_wait";
				}
				return "latency_restart";
			}
			return "ok";
		}
	}

	public GpuBusType Type => GpuBusType.Nv;

	public bool Session0Denied { get; private set; }

	public int FirstReadStatus { get; private set; } = int.MinValue;

	public string TransportState
	{
		get
		{
			if (_latencyTripped)
			{
				return "unavailable";
			}
			if (_initStatus == int.MinValue || _initStatus == -910006 || _initStatus == -6)
			{
				return "none";
			}
			if (_initStatus != 0)
			{
				return "unavailable";
			}
			if (_enumStatus == -6)
			{
				return "none";
			}
			if (_enumStatus != 0)
			{
				return "unavailable";
			}
			if (Session0Denied)
			{
				return "session0_denied";
			}
			if (_handles.Count != 0)
			{
				return "ok";
			}
			return "none";
		}
	}

	public NvapiI2cBackend(INvapiApi api, IRgbClock? clock = null)
	{
		_api = api ?? throw new ArgumentNullException("api");
		_clock = clock ?? SystemRgbClock.Instance;
		_nextReportAt = _clock.NowMs + 60000;
	}

	internal bool TryRecoverLatency()
	{
		lock (_call)
		{
			if (!_latencyTripped || _recoverySpent || _clock.NowMs - _latencyAt < 60000)
			{
				return false;
			}
			_recoverySpent = true;
			foreach (KeyValuePair<GpuBusKey, nint> handle in _handles)
			{
				if (_api.GetPciIdentifiers(handle.Value, out var deviceId, out var subSystemId, out var _, out var _) != 0 || !_quads.TryGetValue(handle.Key, out var value) || GpuQuad.FromNv(deviceId, subSystemId) != value)
				{
					return false;
				}
			}
			_latencyTripped = false;
		}
		RgbLog.Info("nvapi RGB latency recovery: one rescan attempt, existing PCI handles verified");
		return true;
	}

	internal void StopFailedRecovery()
	{
		_latencyTripped = true;
		RgbLog.Info("nvapi RGB latency recovery failed; service restart required");
	}

	public IReadOnlyList<GpuBusInfo> Enumerate()
	{
		List<GpuBusInfo> list = new List<GpuBusInfo>();
		lock (_call)
		{
			if (_latencyTripped)
			{
				return list;
			}
			_handles.Clear();
			_quads.Clear();
			_zotac4a.Clear();
			if (_initStatus != 0)
			{
				_initStatus = _api.Initialize();
				if (_initStatus != 0)
				{
					RgbLog.Once("nvapi:init:" + _initStatus, "nvapi init status " + _initStatus + ", no NVIDIA RGB");
					return list;
				}
			}
			nint[] array = new nint[64];
			_enumStatus = _api.EnumPhysicalGpus(array, out var count);
			if (_enumStatus != 0)
			{
				RgbLog.Once("nvapi:enum:" + _enumStatus, "nvapi enum status " + _enumStatus + ", no NVIDIA RGB");
				return list;
			}
			if (count < 0 || count > 64)
			{
				_enumStatus = -910002;
				RgbLog.Once("nvapi:enum-count", "nvapi enum count " + count + " out of range, no NVIDIA RGB");
				return list;
			}
			for (int i = 0; i < count; i++)
			{
				nint num = array[i];
				if (num == IntPtr.Zero)
				{
					continue;
				}
				int pciIdentifiers = _api.GetPciIdentifiers(num, out var deviceId, out var subSystemId, out var _, out var _);
				if (pciIdentifiers != 0)
				{
					RgbLog.Once("nvapi:ids:" + i, "nvapi pci ids status " + pciIdentifiers + " on handle #" + i + ", skipped");
					continue;
				}
				GpuQuad gpuQuad = GpuQuad.FromNv(deviceId, subSystemId);
				if (gpuQuad.Ven != 4318)
				{
					RgbLog.Once("nvapi:ven:" + i, "nvapi handle #" + i + " vendor " + gpuQuad.Ven.ToString("X4") + ", skipped");
					continue;
				}
				GpuBusKey gpuBusKey = new GpuBusKey(GpuBusType.Nv, i, -1);
				_handles[gpuBusKey] = num;
				_quads[gpuBusKey] = gpuQuad;
				if (GpuAllowlist.For(gpuQuad, GpuBusType.Nv).Any((GpuAllowRow r) => r.Family == RgbFamily.ZotacGpu && r.Variant == "4a" && r.Addr7 == 74))
				{
					_zotac4a.Add(gpuBusKey);
				}
				list.Add(new GpuBusInfo(gpuBusKey, gpuQuad));
			}
			return list;
		}
	}

	public int Execute(GpuBusKey key, byte addr7, in GpuOp op, Span<byte> readInto)
	{
		if (GpuDenylist.Denies(addr7))
		{
			RgbLog.Once("nvapi:deny:" + addr7.ToString("X2"), "nvapi refused denied address 0x" + addr7.ToString("X2") + " below the guard");
			return -910001;
		}
		nint value;
		uint speedKhz;
		lock (_call)
		{
			if (_latencyTripped)
			{
				return -910010;
			}
			if (key.Type != GpuBusType.Nv || !_handles.TryGetValue(key, out value))
			{
				return -910004;
			}
			speedKhz = ((addr7 == 74 && _zotac4a.Contains(key)) ? 2u : 0u);
		}
		OpPlan opPlan = Plan(in op, readInto.Length);
		if (opPlan.Refusal != 0)
		{
			return opPlan.Refusal;
		}
		byte[] array = NvI2cInfo.Build((byte)(addr7 << 1), opPlan.HasRegister, opPlan.Size, speedKhz);
		byte[] reg = ((!opPlan.HasRegister) ? null : new byte[1] { op.Reg });
		byte[] array2 = (opPlan.Write ? opPlan.Payload : new byte[opPlan.Size]);
		int num = Invoke(key, opPlan.Write, value, addr7, array, reg, array2);
		if (num != 0 || opPlan.Write)
		{
			return num;
		}
		uint num2 = NvI2cInfo.ReadSize(array);
		if (num2 > (uint)opPlan.Size)
		{
			RgbLog.Once("nvapi:size-over:" + key.Index + ":" + addr7.ToString("X2"), "nvapi read size " + opPlan.Size + "/" + num2 + " overflow nv#" + key.Index + " 0x" + addr7.ToString("X2"));
			return -910005;
		}
		if (num2 < (uint)opPlan.Size)
		{
			RgbLog.Once("nvapi:size-short:" + key.Index + ":" + addr7.ToString("X2"), "nvapi read size " + opPlan.Size + "/" + num2 + " nv#" + key.Index + " 0x" + addr7.ToString("X2"));
			array2.AsSpan((int)num2).Clear();
		}
		array2.AsSpan(0, op.ReadLen).CopyTo(readInto);
		return 0;
	}

	private int Invoke(GpuBusKey key, bool write, nint handle, byte addr7, byte[] info, byte[]? reg, byte[] data)
	{
		if (GpuDenylist.Denies(addr7) || NvI2cInfo.DevAddress(info) != (byte)(addr7 << 1))
		{
			return -910001;
		}
		string text = null;
		int status;
		lock (_call)
		{
			if (_latencyTripped)
			{
				return -910010;
			}
			long nowMs = _clock.NowMs;
			status = (write ? _api.I2CWriteEx(handle, info, reg, data) : _api.I2CReadEx(handle, info, reg, data));
			long elapsed = Math.Max(0L, _clock.NowMs - nowMs);
			if (write)
			{
				_writes++;
			}
			else
			{
				_reads++;
			}
			if (status != 0)
			{
				_errors++;
			}
			if (elapsed >= 20)
			{
				_slow++;
			}
			_totalMs += elapsed;
			_maxMs = Math.Max(_maxMs, elapsed);
			if (!write && !_firstReadSeen)
			{
				_firstReadSeen = true;
				FirstReadStatus = status;
				if (NvapiStatus.IsAccessDenied(status))
				{
					Session0Denied = true;
				}
			}
			if (elapsed >= 100)
			{
				Interlocked.Exchange(ref _latencyAt, _clock.NowMs);
				_latencyTripped = true;
				text = "nvapi RGB latency cutoff: " + Detail() + "; NVIDIA lighting I2C paused; bounded rescan recovery required";
				status = -910010;
			}
			else if (status != 0 && !_errorLogged)
			{
				_errorLogged = true;
				text = "nvapi first I2C error: " + Detail();
			}
			string Detail()
			{
				GpuQuad value;
				return (write ? "write" : "read") + " nv#" + key.Index + " pci=" + (_quads.TryGetValue(key, out value) ? value.ToString() : "unknown") + " addr=0x" + addr7.ToString("X2") + ((reg == null) ? " raw" : (" reg=0x" + reg[0].ToString("X2"))) + " len=" + data.Length + " elapsed=" + elapsed + "ms status=" + status;
			}
		}
		if (text != null)
		{
			RgbLog.Info(text);
		}
		if (Session0Denied && !write && NvapiStatus.IsAccessDenied(status))
		{
			RgbLog.Once("nvapi:session0", "nvapi i2c read status " + status + " from the service session, session0_denied");
		}
		return status;
	}

	internal void PollDiagnostics()
	{
		long nowMs = _clock.NowMs;
		if (nowMs < _nextReportAt)
		{
			return;
		}
		_nextReportAt = nowMs + 1000;
		if (!Monitor.TryEnter(_call))
		{
			return;
		}
		string text = null;
		try
		{
			_nextReportAt = nowMs + 600000;
			if (_reads + _writes == 0L)
			{
				return;
			}
			text = "nvapi I2C summary reads=" + _reads + " writes=" + _writes + " errors=" + _errors + " slow20=" + _slow + " total_ms=" + _totalMs + " max_ms=" + _maxMs + " cutoff=" + (int)(_latencyTripped ? 1 : 0);
			_reads = (_writes = (_errors = (_slow = (_totalMs = (_maxMs = 0L)))));
		}
		finally
		{
			Monitor.Exit(_call);
		}
		if (text != null)
		{
			RgbLog.Info(text);
		}
	}

	private static OpPlan Plan(in GpuOp op, int readIntoLength)
	{
		ReadOnlyMemory<byte> data = op.Data;
		switch (op.Kind)
		{
		case GpuOpKind.ReadByte:
			return ReadPlan(op.ReadLen == 1, hasRegister: false, op.ReadLen, readIntoLength);
		case GpuOpKind.ReadByteData:
			return ReadPlan(op.ReadLen == 1, hasRegister: true, op.ReadLen, readIntoLength);
		case GpuOpKind.ReadWordData:
			return ReadPlan(op.ReadLen == 2, hasRegister: true, op.ReadLen, readIntoLength);
		case GpuOpKind.ReadI2cBlock:
			return ReadPlan(op.ReadLen >= 1, hasRegister: true, op.ReadLen, readIntoLength);
		case GpuOpKind.RawRead:
			return ReadPlan(op.ReadLen >= 1, hasRegister: false, op.ReadLen, readIntoLength);
		case GpuOpKind.WriteByteData:
			if (data.Length != 1)
			{
				return new OpPlan(-910002);
			}
			return new OpPlan(write: true, hasRegister: true, 1, data.ToArray());
		case GpuOpKind.WriteWordData:
			if (data.Length != 2)
			{
				return new OpPlan(-910002);
			}
			return new OpPlan(write: true, hasRegister: true, 2, data.ToArray());
		case GpuOpKind.WriteSmbusBlock:
		{
			if (data.Length < 1)
			{
				return new OpPlan(-910002);
			}
			if (data.Length > 32)
			{
				return new OpPlan(-910003);
			}
			byte[] array = new byte[data.Length + 1];
			array[0] = (byte)data.Length;
			data.Span.CopyTo(array.AsSpan(1));
			return new OpPlan(write: true, hasRegister: true, array.Length, array);
		}
		case GpuOpKind.WriteI2cBlock:
			if (data.Length < 1)
			{
				return new OpPlan(-910002);
			}
			if (data.Length <= 32)
			{
				return new OpPlan(write: true, hasRegister: true, data.Length, data.ToArray());
			}
			return new OpPlan(-910003);
		case GpuOpKind.RawWrite:
			if (data.Length < 1)
			{
				return new OpPlan(-910002);
			}
			if (data.Length <= 64)
			{
				return new OpPlan(write: true, hasRegister: false, data.Length, data.ToArray());
			}
			return new OpPlan(-910003);
		default:
			return new OpPlan(-910002);
		}
	}

	private static OpPlan ReadPlan(bool shapeOk, bool hasRegister, int len, int readIntoLength)
	{
		if (!shapeOk)
		{
			return new OpPlan(-910002);
		}
		if (len > 32)
		{
			return new OpPlan(-910003);
		}
		if (readIntoLength < len)
		{
			return new OpPlan(-910002);
		}
		return new OpPlan(write: false, hasRegister, len, null);
	}

	public void Dispose()
	{
	}

	int IGpuI2cBackend.Execute(GpuBusKey key, byte addr7, in GpuOp op, Span<byte> readInto)
	{
		return Execute(key, addr7, in op, readInto);
	}
}
