using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public static class HwEncoder
{
	public enum Backend
	{
		Nvenc,
		Amf,
		Qsv,
		Cpu,
		None
	}

	public enum Effort
	{
		Fast,
		Balanced,
		Quality,
		Max,
		Turbo
	}

	public enum NvPack
	{
		Unknown,
		None,
		Base,
		Full
	}

	public const int HwH264MaxWidth = 4096;

	public const int AmfHevcMinWidth = 384;

	public const int AmfAv1MinWidth = 320;

	private static readonly HashSet<int> _zeroCopyDenied = new HashSet<int>();

	private static readonly ConcurrentDictionary<string, bool> _amfZeroCopyOk = new ConcurrentDictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

	public const string ColorTags = "setparams=range=tv:colorspace=bt470bg:color_primaries=bt709:color_trc=iec61966-2-1";

	private static readonly ConcurrentDictionary<string, NvPack> _nvPackLevel = new ConcurrentDictionary<string, NvPack>(StringComparer.OrdinalIgnoreCase);

	private static readonly ConcurrentDictionary<string, bool> _amfPreencodeOk = new ConcurrentDictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

	private static readonly HashSet<int> _qualityDenied = new HashSet<int>();

	public static Backend Of(string enc)
	{
		if (!enc.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXS()))
		{
			if (!enc.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXs()))
			{
				if (!enc.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXT()))
				{
					if (!enc.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VE()))
					{
						return Backend.None;
					}
					return Backend.Cpu;
				}
				return Backend.Qsv;
			}
			return Backend.Amf;
		}
		return Backend.Nvenc;
	}

	public static string? PickHardware(string family, IReadOnlyCollection<string> available)
	{
		string[] array = ((!(family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brx())) ? ((family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVE()) ? new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbe(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvl(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvk()
		} : new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caz(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvL(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbI()
		}) : new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVZ(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvB(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvA()
		});
		array = array;
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (available.Contains(text))
			{
				return text;
			}
		}
		return null;
	}

	public static string? Resolve(string code, IReadOnlyCollection<string> available)
	{
		if (code != null)
		{
			switch (code.Length)
			{
			case 7:
				switch (code[3])
				{
				case '5':
					if (code == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXt())
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvM();
					}
					break;
				case '4':
					if (code == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXU())
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd();
					}
					break;
				}
				break;
			case 6:
				switch (code[3])
				{
				case '4':
					if (!(code == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dve()))
					{
						_ = code == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXu();
						return PickHardware(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brx(), available);
					}
					return PickHardware(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brx(), available);
				case '5':
					if (!(code == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvF()))
					{
						if (code == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXV())
						{
							return PickHardware(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VD(), available);
						}
						break;
					}
					return PickHardware(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VD(), available);
				}
				break;
			case 5:
				switch (code[3])
				{
				case 'h':
					if (code == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvf())
					{
						return PickHardware(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVE(), available);
					}
					break;
				case 'n':
					if (code == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXv())
					{
						return PickHardware(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVE(), available);
					}
					break;
				}
				break;
			}
		}
		return PickHardware(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brx(), available);
	}

	public static string ResolveLive(string code, IReadOnlyCollection<string> available, int cpuThreads, Action<string>? log = null, bool realtime = true)
	{
		string text = Resolve(code, available);
		if (!realtime && text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvB() && WeakHwH264(available) && cpuThreads >= 12)
		{
			log?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXW());
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd();
		}
		if (text != null)
		{
			return text;
		}
		if (code.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lo(), StringComparison.OrdinalIgnoreCase) || code.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dX(), StringComparison.OrdinalIgnoreCase))
		{
			string text2 = PickHardware(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brx(), available);
			if (text2 != null)
			{
				if (log != null)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
					defaultInterpolatedStringHandler.AppendFormatted(code);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXw());
					defaultInterpolatedStringHandler.AppendFormatted(text2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					log(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXX());
				}
				return text2;
			}
			log?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj() + code + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXx());
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd();
		}
		if (code.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChO(), StringComparison.OrdinalIgnoreCase))
		{
			if (!code.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VD(), StringComparison.OrdinalIgnoreCase))
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvM();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd();
	}

	public static bool WeakHwH264(IReadOnlyCollection<string> available)
	{
		if (available.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvB()))
		{
			return !available.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvl());
		}
		return false;
	}

	internal static bool EncProbe()
	{
		int pass = 0;
		int fail = 0;
		string[] available = new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvB(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvM(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd()
		};
		string[] available2 = new string[5]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caz(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVZ(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbe(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvM(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd()
		};
		string[] available3 = new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvM(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd()
		};
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXY());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvF(), ResolveLive(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvF(), (IReadOnlyCollection<string>)(object)available, 8), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvB());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvf(), ResolveLive(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvf(), (IReadOnlyCollection<string>)(object)available, 8), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvB());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dve(), ResolveLive(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dve(), (IReadOnlyCollection<string>)(object)available, 8), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvB());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXy(), ResolveLive(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXt(), (IReadOnlyCollection<string>)(object)available, 8), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvM());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXZ(), ResolveLive(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXU(), (IReadOnlyCollection<string>)(object)available, 8), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd());
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXz());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxA(), ResolveLive(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dve(), (IReadOnlyCollection<string>)(object)available, 16), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvB());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxa(), ResolveLive(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dve(), (IReadOnlyCollection<string>)(object)available, 16, null, realtime: false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxB(), ResolveLive(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dve(), (IReadOnlyCollection<string>)(object)available, 8, null, realtime: false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvB());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxb(), ResolveLive(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dve(), (IReadOnlyCollection<string>)(object)available2, 16, null, realtime: false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVZ());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxC(), WeakHwH264((IReadOnlyCollection<string>)(object)available).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxc(), WeakHwH264((IReadOnlyCollection<string>)(object)available2).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQY());
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxD());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvF(), ResolveLive(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvF(), (IReadOnlyCollection<string>)(object)available2, 16), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caz());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dve(), ResolveLive(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dve(), (IReadOnlyCollection<string>)(object)available2, 16), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVZ());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvf(), ResolveLive(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvf(), (IReadOnlyCollection<string>)(object)available2, 16), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbe());
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxd());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvF(), ResolveLive(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvF(), (IReadOnlyCollection<string>)(object)available3, 16), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dve(), ResolveLive(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dve(), (IReadOnlyCollection<string>)(object)available3, 16), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxE(), ResolveLive(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dXt(), (IReadOnlyCollection<string>)(object)available3, 16), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvM());
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxe());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxF(), ResolveLive(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wl(), (IReadOnlyCollection<string>)(object)available2, 16), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVZ());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxf(), ResolveLive(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wl(), (IReadOnlyCollection<string>)(object)available3, 16), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxG(), ResolveLive(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), (IReadOnlyCollection<string>)(object)available3, 16), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd());
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxg());
		ResetAmfZeroCopy();
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxH(), NeedsSystemFrames(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvB(), captureOnEncGpu: true).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA());
		SetAmfZeroCopy(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvB(), ok: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxh());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxI(), NeedsSystemFrames(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvB(), captureOnEncGpu: true).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQY());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxi(), NeedsSystemFrames(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvB()).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxJ(), NeedsSystemFrames(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvL(), captureOnEncGpu: true).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA());
		DenyZeroCopy(7);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxj(), NeedsSystemFrames(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvB(), captureOnEncGpu: true, 7).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxK(), WouldZeroCopy(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvB(), nativeRes: false, captureOnEncGpu: true).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQY());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxk(), WouldZeroCopy(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvB(), nativeRes: true, captureOnEncGpu: true).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxL(), NeedsSystemFrames(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvA(), captureOnEncGpu: true).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxl(), NeedsSystemFrames(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd(), captureOnEncGpu: true).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA());
		ResetAmfZeroCopy();
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxM());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxm(), HwDeviceArgs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVZ(), 0, zeroCopy: true, out var devLabel), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxN());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxn(), HwDeviceArgs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVZ(), 0, zeroCopy: false, out var devLabel2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxO());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxo(), devLabel2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxP());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxp(), HwDeviceArgs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVZ(), 1, zeroCopy: false, out devLabel), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxQ());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxq(), HwDeviceArgs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvB(), 0, zeroCopy: false, out devLabel), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxN());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxR(), HwDeviceArgs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvL(), 1, zeroCopy: true, out devLabel), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxr());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxS(), ZeroCopyProbeArgs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvB()).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxs()).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA());
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxT());
		defaultInterpolatedStringHandler.AppendFormatted(pass);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddy());
		defaultInterpolatedStringHandler.AppendFormatted(fail);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPf());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		return fail == 0;
		void Check(string what, string got, string want)
		{
			if (got == want)
			{
				pass++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyj() + what + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx() + got);
			}
			else
			{
				fail++;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(22, 3);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF());
				defaultInterpolatedStringHandler2.AppendFormatted(what);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
				defaultInterpolatedStringHandler2.AppendFormatted(got);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyK());
				defaultInterpolatedStringHandler2.AppendFormatted(want);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				Console.WriteLine(defaultInterpolatedStringHandler2.ToStringAndClear());
			}
		}
	}

	public static string EnsureWidthSupported(string enc, int outWidth, IReadOnlyCollection<string> available)
	{
		if (outWidth <= 0)
		{
			return enc;
		}
		if (outWidth > 4096 && enc.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brx(), StringComparison.OrdinalIgnoreCase) && Of(enc) != Backend.Cpu)
		{
			string text = PickHardware(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VD(), available) ?? PickHardware(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVE(), available) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxt());
			defaultInterpolatedStringHandler.AppendFormatted(enc);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxU());
			defaultInterpolatedStringHandler.AppendFormatted(outWidth);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxu());
			defaultInterpolatedStringHandler.AppendFormatted(4096);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxV());
			defaultInterpolatedStringHandler.AppendFormatted(text);
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			return text;
		}
		if (Of(enc) == Backend.Amf)
		{
			int num = (enc.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVE(), StringComparison.OrdinalIgnoreCase) ? 320 : (enc.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Del(), StringComparison.OrdinalIgnoreCase) ? 384 : 0));
			if (num > 0 && outWidth < num)
			{
				string text2 = ((!available.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvB())) ? (enc.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVE(), StringComparison.OrdinalIgnoreCase) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvM()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvB());
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(37, 4);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxt());
				defaultInterpolatedStringHandler2.AppendFormatted(enc);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxU());
				defaultInterpolatedStringHandler2.AppendFormatted(outWidth);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxv());
				defaultInterpolatedStringHandler2.AppendFormatted(num);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxV());
				defaultInterpolatedStringHandler2.AppendFormatted(text2);
				LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
				return text2;
			}
		}
		return enc;
	}

	public static bool NeedsSystemFrames(string enc, bool captureOnEncGpu = false, int adapterIdx = 0)
	{
		if (Of(enc) == Backend.Amf)
		{
			if (!AmfZeroCopyGranted(enc))
			{
				return true;
			}
			if (ZeroCopyDenied(adapterIdx))
			{
				return true;
			}
			return !captureOnEncGpu;
		}
		if (Of(enc) != 0)
		{
			return true;
		}
		if (ZeroCopyDenied(adapterIdx))
		{
			return true;
		}
		if (captureOnEncGpu)
		{
			return false;
		}
		if (GpuInfo.HasNvidia)
		{
			return GpuInfo.Vendors.Count > 1;
		}
		return false;
	}

	public static bool ZeroCopyDenied(int adapterIdx)
	{
		lock (_zeroCopyDenied)
		{
			return _zeroCopyDenied.Contains(adapterIdx);
		}
	}

	public static void DenyZeroCopy(int adapterIdx)
	{
		lock (_zeroCopyDenied)
		{
			if (!_zeroCopyDenied.Add(adapterIdx))
			{
				return;
			}
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxW());
		defaultInterpolatedStringHandler.AppendFormatted(adapterIdx);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxw());
	}

	public static bool WouldZeroCopy(string enc, bool nativeRes, bool captureOnEncGpu, int adapterIdx = 0)
	{
		if (nativeRes)
		{
			return !NeedsSystemFrames(enc, captureOnEncGpu, adapterIdx);
		}
		return false;
	}

	public static void SetAmfZeroCopy(string enc, bool ok, string? reason = null)
	{
		_amfZeroCopyOk[enc] = ok;
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxt() + enc + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxX() + (ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxx() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ca()) + (string.IsNullOrEmpty(reason) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti() + reason)));
	}

	public static bool AmfZeroCopyGranted(string enc)
	{
		return _amfZeroCopyOk.GetValueOrDefault(enc);
	}

	internal static void ResetAmfZeroCopy()
	{
		_amfZeroCopyOk.Clear();
	}

	public static string ZeroCopyProbeArgs(string enc)
	{
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxY() + VideoCapped(enc, 28, 4000, Effort.Balanced, lowLatency: false, live: true) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDm();
	}

	internal static string FileDeviceArgs(string enc, bool hwDecode, out string label)
	{
		if (!hwDecode)
		{
			label = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxy();
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		if (Of(enc) == Backend.Nvenc)
		{
			label = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxZ();
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbf();
		}
		label = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxz();
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbJ();
	}

	public static string HwDeviceArgs(string enc, int adapterIdx, bool zeroCopy, out string devLabel)
	{
		string text;
		if (adapterIdx <= 0)
		{
			text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbq();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYA());
			defaultInterpolatedStringHandler.AppendFormatted(adapterIdx);
			text = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		string text2 = (devLabel = text);
		if (Of(enc) == Backend.Nvenc && !zeroCopy)
		{
			devLabel = text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYa();
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYB() + ((adapterIdx > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + adapterIdx) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYb();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYC() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET();
	}

	public static bool EncoderOpenFailed(string stderrTail)
	{
		string text = stderrTail.ToLowerInvariant();
		if (!text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYc()) && !text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYD()) && !text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYd()) && !text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYE()) && !text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYe()) && !text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYF()) && !text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYf()) && !text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYG()) && !text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYg()) && !text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYH()) && !text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYh()) && !text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYI()) && !text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYi()) && !text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYJ()))
		{
			return text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYj());
		}
		return true;
	}

	public static string FrameChain(string enc, int? scaleH, bool captureOnEncGpu = false, int adapterIdx = 0)
	{
		if (!NeedsSystemFrames(enc, captureOnEncGpu, adapterIdx) && !scaleH.HasValue)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYK();
		if (scaleH.HasValue && scaleH.GetValueOrDefault() > 0)
		{
			string text2 = text;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYk());
			defaultInterpolatedStringHandler.AppendFormatted(scaleH);
			text = text2 + defaultInterpolatedStringHandler.ToStringAndClear();
		}
		text += ((Of(enc) == Backend.Cpu) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYl() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYL());
		return text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsc();
	}

	private static int ScaleCq(string enc, int cq)
	{
		if (!enc.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVE(), StringComparison.OrdinalIgnoreCase))
		{
			return cq;
		}
		return Of(enc) switch
		{
			Backend.Amf => (int)Math.Round((double)cq * 255.0 / 51.0), 
			Backend.Nvenc => (int)Math.Round((double)cq * 63.0 / 51.0), 
			_ => cq, 
		};
	}

	public static void SetNvPackLevel(string enc, NvPack level)
	{
		_nvPackLevel[enc] = level;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxt());
		defaultInterpolatedStringHandler.AppendFormatted(enc);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYM());
		defaultInterpolatedStringHandler.AppendFormatted(level);
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	public static string NvPackFlags(string enc, NvPack level)
	{
		if ((uint)level <= 1u)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYm();
		if (level == NvPack.Full)
		{
			text += _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYN();
		}
		if (enc.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brx(), StringComparison.OrdinalIgnoreCase))
		{
			text += _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYn();
		}
		return text;
	}

	private static string NvLivePack(string enc, int adapterIdx, bool lowImpact = false)
	{
		if (QualityFlagsDenied(adapterIdx))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		NvPack nvPack = _nvPackLevel.GetValueOrDefault(enc, NvPack.Unknown);
		if (nvPack == NvPack.Unknown)
		{
			nvPack = (enc.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brx(), StringComparison.OrdinalIgnoreCase) ? NvPack.Full : NvPack.Base);
		}
		if (nvPack == NvPack.None)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		if (lowImpact)
		{
			string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYO();
			if (nvPack == NvPack.Full)
			{
				text += _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYo();
			}
			if (enc.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brx(), StringComparison.OrdinalIgnoreCase))
			{
				text += _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYn();
			}
			return text;
		}
		return NvPackFlags(enc, nvPack);
	}

	public static string FloorProbeArgs(string enc)
	{
		int value = (enc.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVE(), StringComparison.OrdinalIgnoreCase) ? 255 : 51);
		switch (Of(enc))
		{
		case Backend.Nvenc:
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(33, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYP());
			defaultInterpolatedStringHandler2.AppendFormatted(enc);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYp());
			defaultInterpolatedStringHandler2.AppendFormatted(value);
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		case Backend.Amf:
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(64, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYP());
			defaultInterpolatedStringHandler.AppendFormatted(enc);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYQ());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYq());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		case Backend.Qsv:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYP() + enc + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYR();
		default:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYP() + enc + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYr();
		}
	}

	private static string NvLlPack(string enc, int adapterIdx)
	{
		if (QualityFlagsDenied(adapterIdx))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		if (_nvPackLevel.GetValueOrDefault(enc, NvPack.Unknown) == NvPack.None)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYO();
	}

	public static bool NvDriverTooOldError(string stderr)
	{
		string text = stderr.ToLowerInvariant();
		if (!text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYf()))
		{
			return text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYS());
		}
		return true;
	}

	public static void SetAmfPreencode(string enc, bool ok)
	{
		_amfPreencodeOk[enc] = ok;
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxt() + enc + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYs() + (ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dxx() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ca()));
	}

	public static string AmfExtraFlags(string enc, bool granted)
	{
		if (!granted || !enc.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brx(), StringComparison.OrdinalIgnoreCase))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYT();
	}

	private static string AmfExtras(string enc)
	{
		return AmfExtraFlags(enc, _amfPreencodeOk.GetValueOrDefault(enc));
	}

	public static bool QualityFlagsDenied(int adapterIdx)
	{
		lock (_qualityDenied)
		{
			return _qualityDenied.Contains(adapterIdx);
		}
	}

	public static void DenyQualityFlags(int adapterIdx)
	{
		lock (_qualityDenied)
		{
			if (!_qualityDenied.Add(adapterIdx))
			{
				return;
			}
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYt());
		defaultInterpolatedStringHandler.AppendFormatted(adapterIdx);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYU());
	}

	public static string VideoCq(string enc, int cq, Effort e, bool live = false, int adapterIdx = 0, bool lowImpact = false)
	{
		int value = ScaleCq(enc, cq);
		switch (Of(enc))
		{
		case Backend.Nvenc:
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(36, 3);
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYP());
			defaultInterpolatedStringHandler4.AppendFormatted(enc);
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYu());
			defaultInterpolatedStringHandler4.AppendFormatted(NvP(e));
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYV());
			defaultInterpolatedStringHandler4.AppendFormatted(value);
			return defaultInterpolatedStringHandler4.ToStringAndClear() + (live ? NvLivePack(enc, adapterIdx, lowImpact) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		case Backend.Amf:
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(56, 4);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYP());
			defaultInterpolatedStringHandler3.AppendFormatted(enc);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYv());
			defaultInterpolatedStringHandler3.AppendFormatted(AmfQ(e));
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYW());
			defaultInterpolatedStringHandler3.AppendFormatted(value);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYq());
			defaultInterpolatedStringHandler3.AppendFormatted(value);
			return defaultInterpolatedStringHandler3.ToStringAndClear() + AmfExtras(enc);
		}
		case Backend.Qsv:
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(31, 3);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYP());
			defaultInterpolatedStringHandler2.AppendFormatted(enc);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYu());
			defaultInterpolatedStringHandler2.AppendFormatted(QsvP(e));
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYw());
			defaultInterpolatedStringHandler2.AppendFormatted(value);
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		default:
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYP());
			defaultInterpolatedStringHandler.AppendFormatted(enc);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYu());
			defaultInterpolatedStringHandler.AppendFormatted(CpuP(e));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYX());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYx());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		}
	}

	public static string VideoCapped(string enc, int cq, int kbps, Effort e, bool lowLatency = false, bool live = false, int adapterIdx = 0, bool lowImpact = false)
	{
		int value = ScaleCq(enc, cq);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYY());
		defaultInterpolatedStringHandler.AppendFormatted(kbps);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYy());
		defaultInterpolatedStringHandler.AppendFormatted(kbps * 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGO());
		string value2 = defaultInterpolatedStringHandler.ToStringAndClear();
		switch (Of(enc))
		{
		case Backend.Nvenc:
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYP());
			defaultInterpolatedStringHandler.AppendFormatted(enc);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYu());
			defaultInterpolatedStringHandler.AppendFormatted(NvP(e));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYZ());
			defaultInterpolatedStringHandler.AppendFormatted(lowLatency ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYz());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dya());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(value2);
			string text = defaultInterpolatedStringHandler.ToStringAndClear();
			string text2 = ((!live) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (lowLatency ? NvLlPack(enc, adapterIdx) : NvLivePack(enc, adapterIdx, lowImpact)));
			return text + text2;
		}
		case Backend.Amf:
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(63, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYP());
			defaultInterpolatedStringHandler.AppendFormatted(enc);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYv());
			defaultInterpolatedStringHandler.AppendFormatted(AmfQ(e));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyB());
			defaultInterpolatedStringHandler.AppendFormatted(kbps);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRT());
			defaultInterpolatedStringHandler.AppendFormatted(value2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyb());
			return defaultInterpolatedStringHandler.ToStringAndClear() + AmfExtras(enc);
		case Backend.Qsv:
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYP());
			defaultInterpolatedStringHandler.AppendFormatted(enc);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYu());
			defaultInterpolatedStringHandler.AppendFormatted(QsvP(e));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyC());
			defaultInterpolatedStringHandler.AppendFormatted(kbps);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRT());
			defaultInterpolatedStringHandler.AppendFormatted(value2);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		default:
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYP());
			defaultInterpolatedStringHandler.AppendFormatted(enc);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYu());
			defaultInterpolatedStringHandler.AppendFormatted(CpuP(e));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYX());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(value2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYx());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
	}

	public static string VideoCbr(string enc, int kbps, Effort e, bool lowLatency = false, bool live = false, int adapterIdx = 0, bool lowImpact = false)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyc());
		defaultInterpolatedStringHandler.AppendFormatted(kbps);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyD());
		defaultInterpolatedStringHandler.AppendFormatted(kbps);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYy());
		defaultInterpolatedStringHandler.AppendFormatted(kbps * 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGO());
		string value = defaultInterpolatedStringHandler.ToStringAndClear();
		switch (Of(enc))
		{
		case Backend.Nvenc:
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYP());
			defaultInterpolatedStringHandler.AppendFormatted(enc);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYu());
			defaultInterpolatedStringHandler.AppendFormatted(NvP(e));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYZ());
			defaultInterpolatedStringHandler.AppendFormatted(lowLatency ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYz());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyd());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			string text = defaultInterpolatedStringHandler.ToStringAndClear();
			string text2 = ((!live) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (lowLatency ? NvLlPack(enc, adapterIdx) : NvLivePack(enc, adapterIdx, lowImpact)));
			return text + text2;
		}
		case Backend.Amf:
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(51, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYP());
			defaultInterpolatedStringHandler.AppendFormatted(enc);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYv());
			defaultInterpolatedStringHandler.AppendFormatted(AmfQ(e));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyd());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyb());
			return defaultInterpolatedStringHandler.ToStringAndClear() + AmfExtras(enc);
		case Backend.Qsv:
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYP());
			defaultInterpolatedStringHandler.AppendFormatted(enc);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYu());
			defaultInterpolatedStringHandler.AppendFormatted(QsvP(e));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		default:
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYP());
			defaultInterpolatedStringHandler.AppendFormatted(enc);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYu());
			defaultInterpolatedStringHandler.AppendFormatted(CpuP(e));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYx());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
	}

	public static string LowRamFlags(string enc)
	{
		return Of(enc) switch
		{
			Backend.Nvenc => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyE(), 
			Backend.Amf => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dye(), 
			Backend.Qsv => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dye(), 
			_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dye(), 
		};
	}

	private static string NvP(Effort e)
	{
		switch (e)
		{
		case Effort.Fast:
		case Effort.Turbo:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyF();
		case Effort.Balanced:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyf();
		default:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyG();
		}
	}

	private static string AmfQ(Effort e)
	{
		switch (e)
		{
		case Effort.Fast:
		case Effort.Turbo:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kp();
		case Effort.Balanced:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU();
		default:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyg();
		}
	}

	private static string QsvP(Effort e)
	{
		return e switch
		{
			Effort.Fast => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyH(), 
			Effort.Turbo => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyh(), 
			Effort.Balanced => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyI(), 
			Effort.Quality => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lR(), 
			_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyi(), 
		};
	}

	private static string CpuP(Effort e)
	{
		return e switch
		{
			Effort.Fast => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyJ(), 
			Effort.Turbo => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyh(), 
			Effort.Balanced => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyI(), 
			_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lR(), 
		};
	}
}
