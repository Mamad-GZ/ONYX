using System;
using System.Collections.Generic;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed class AdlI2cBackend : IGpuI2cBackend, IDisposable
{
	public const int SlowCallMs = 50;

	public const int SlowStreakMs = 20;

	public const int SlowStreakCount = 3;

	private readonly IAdlApi _api;

	private readonly IRgbClock _clock;

	private readonly object _sync = new object();

	private readonly byte[] _buf = GC.AllocateArray<byte>(64, pinned: true);

	private readonly HashSet<(int Index, int Bus)> _known = new HashSet<(int, int)>();

	private readonly HashSet<int> _touched = new HashSet<int>();

	private readonly Dictionary<(int Index, byte Addr), int> _slowStreak = new Dictionary<(int, byte), int>();

	private bool _openTried;

	private bool _created;

	private bool _disposed;

	private volatile bool _off;

	private string? _offReason;

	public GpuBusType Type => GpuBusType.Amd;

	public bool TransportOff => _off;

	public string? OffReason
	{
		get
		{
			lock (_sync)
			{
				return _offReason;
			}
		}
	}

	public AdlI2cBackend(IAdlApi api, IRgbClock? clock = null)
	{
		_api = api ?? throw new ArgumentNullException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EEH());
		_clock = clock ?? SystemRgbClock.Instance;
	}

	public bool Open()
	{
		string text = null;
		lock (_sync)
		{
			if (_openTried)
			{
				return _created && !_off && !_disposed;
			}
			_openTried = true;
			if (_disposed)
			{
				return false;
			}
			try
			{
				int num = _api.CreateContext(1, 1);
				if (num == 0)
				{
					_created = true;
				}
				else
				{
					text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTK() + num;
				}
			}
			catch (Exception ex)
			{
				text = ReasonOf(ex, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMm());
			}
			if (text != null)
			{
				TurnOffLocked(text);
			}
		}
		if (text != null)
		{
			LogOff(text);
			return false;
		}
		return true;
	}

	public IReadOnlyList<GpuBusInfo> Enumerate()
	{
		if (!Open())
		{
			return Array.Empty<GpuBusInfo>();
		}
		string text = null;
		string text2 = null;
		IReadOnlyList<string> notes = Array.Empty<string>();
		List<GpuBusInfo> list = new List<GpuBusInfo>();
		lock (_sync)
		{
			_known.Clear();
			if (_disposed || _off)
			{
				return Array.Empty<GpuBusInfo>();
			}
			try
			{
				int num = _api.AdapterCount(out var count);
				if (num != 0 || count <= 0 || count > 64)
				{
					text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTk() + num + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTk() + count;
				}
				else
				{
					num = _api.AdapterInfo(count, out var records, out var stride);
					if (num != 0 || records == null)
					{
						text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTL() + num;
					}
					else
					{
						string refusal;
						IReadOnlyList<AdlAdapterRecord> records2 = AdlLayout.ParseAdapters(records, stride, out refusal);
						if (refusal != null)
						{
							text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTl() + refusal;
						}
						else
						{
							foreach (AdlGpu item in AdlLayout.SelectGpus(records2, out notes))
							{
								_known.Add((item.AdapterIndex, item.BusNumber));
								list.Add(new GpuBusInfo(new GpuBusKey(GpuBusType.Amd, item.AdapterIndex, item.BusNumber), item.Quad));
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				text = ReasonOf(ex, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTM());
				TurnOffLocked(text);
				_known.Clear();
				list.Clear();
			}
		}
		if (text != null)
		{
			LogOff(text);
			return Array.Empty<GpuBusInfo>();
		}
		if (text2 != null)
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTm() + text2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTN() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTn());
		}
		foreach (string item2 in notes)
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTO() + item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTN() + item2);
		}
		return list;
	}

	public int Execute(GpuBusKey key, byte addr7, in GpuOp op, Span<byte> readInto)
	{
		if (GpuDenylist.Denies(addr7))
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTo() + addr7.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTP() + addr7.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTp());
			return -920001;
		}
		if (key.Type != GpuBusType.Amd)
		{
			return -920004;
		}
		string text = null;
		string text2 = null;
		int num;
		lock (_sync)
		{
			if (_disposed || _off || !_created)
			{
				return -920003;
			}
			if (!_known.Contains((key.Index, key.BusNumber)))
			{
				return -920004;
			}
			AdlI2cRecord rec;
			AdlRefusal adlRefusal = AdlLayout.TryBuild(addr7, in op, _buf, out rec);
			if (adlRefusal != 0)
			{
				_buf.AsSpan().Clear();
				return (adlRefusal == AdlRefusal.Denied) ? (-920001) : (-920002);
			}
			if (op.IsRead && readInto.Length < op.ReadLen)
			{
				_buf.AsSpan().Clear();
				return -920002;
			}
			long nowMs = _clock.NowMs;
			try
			{
				num = _api.WriteAndReadI2C(key.Index, in rec, _buf.AsSpan(0, rec.DataSize));
			}
			catch (Exception ex)
			{
				text = ReasonOf(ex, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTQ());
				TurnOffLocked(text);
				_buf.AsSpan().Clear();
				num = -920003;
			}
			long elapsedMs = _clock.NowMs - nowMs;
			if (text == null)
			{
				if (_touched.Add(key.Index) && AdlLayout.IsEnvironmentError(num))
				{
					text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTq() + num;
					TurnOffLocked(text);
				}
				else if (num == 0)
				{
					if (op.IsRead)
					{
						_buf.AsSpan(0, op.ReadLen).CopyTo(readInto);
					}
					text2 = SlowCheckLocked(key.Index, addr7, elapsedMs);
					if (text2 != null)
					{
						num = -920005;
					}
				}
				_buf.AsSpan(0, rec.DataSize).Clear();
			}
		}
		if (text != null)
		{
			LogOff(text);
		}
		if (text2 != null)
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTR() + key.Index + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + addr7.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTN() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTr() + key.Index + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ES() + addr7.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTS());
		}
		return num;
	}

	public void Dispose()
	{
		lock (_sync)
		{
			if (_disposed)
			{
				return;
			}
			_disposed = true;
			_known.Clear();
			if (!_created)
			{
				return;
			}
			try
			{
				_api.Destroy();
			}
			catch
			{
			}
		}
	}

	private string? SlowCheckLocked(int index, byte addr7, long elapsedMs)
	{
		(int, byte) key = (index, addr7);
		if (elapsedMs > 50)
		{
			_slowStreak[key] = 0;
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTs() + elapsedMs + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uM();
		}
		if (elapsedMs > 20)
		{
			_slowStreak.TryGetValue(key, out var value);
			value++;
			if (value >= 3)
			{
				_slowStreak[key] = 0;
				return 3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTT() + 20 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uM();
			}
			_slowStreak[key] = value;
			return null;
		}
		_slowStreak[key] = 0;
		return null;
	}

	private void TurnOffLocked(string reason)
	{
		_off = true;
		if (_offReason == null)
		{
			_offReason = reason;
		}
		_known.Clear();
	}

	private static void LogOff(string reason)
	{
		RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTU() + reason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
	}

	private static string ReasonOf(Exception ex, string stage)
	{
		if (!(ex is EntryPointNotFoundException))
		{
			if (!(ex is DllNotFoundException))
			{
				if (!(ex is BadImageFormatException))
				{
					if (ex is PlatformNotSupportedException)
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTW();
					}
					return stage + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTw() + ex.GetType().Name;
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTv();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTV();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTu();
	}

	int IGpuI2cBackend.Execute(GpuBusKey key, byte addr7, in GpuOp op, Span<byte> readInto)
	{
		return Execute(key, addr7, in op, readInto);
	}
}
