using System;
using System.Linq;
using System.Runtime.CompilerServices;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class ForeignOffsetTextSelftest
{
	private static int _pass;

	private static int _fail;

	private const string Promise = "صفرش کنم";

	private static void C(string name, bool ok, string detail)
	{
		if (ok)
		{
			_pass++;
		}
		else
		{
			_fail++;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted<string>(name, -44);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(detail);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	private static string T(bool pressAgain, GpuVendor primary, string[] running, string[] oem, bool laptop, string what = "آفست")
	{
		return GpuTuneService.ForeignOffsetText(what, 100, pressAgain, primary, running, oem, laptop);
	}

	public static int Run()
	{
		_pass = (_fail = 0);
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOh());
		Console.WriteLine();
		string text = T(pressAgain: false, GpuVendor.Nvidia, new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOI() }, Array.Empty<string>(), laptop: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOi());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOJ(), !text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOj()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOK());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOk(), !text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bko()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOL());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOl(), text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOM()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOm());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bON(), text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOn()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOO());
		string text2 = T(pressAgain: false, GpuVendor.Nvidia, Array.Empty<string>(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOo() }, laptop: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOi());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOP(), text2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOo()) && !text2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOj()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOp());
		string text3 = T(pressAgain: false, GpuVendor.Nvidia, Array.Empty<string>(), Array.Empty<string>(), laptop: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOi());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOQ(), !text3.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOj()) && text3.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOn()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOq());
		string text4 = T(pressAgain: true, GpuVendor.Nvidia, Array.Empty<string>(), Array.Empty<string>(), laptop: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOR());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOr(), text4.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOj()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOS());
		string text5 = T(pressAgain: false, GpuVendor.Nvidia, new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOs() }, Array.Empty<string>(), laptop: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOi());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOT(), text5.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOs()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOt());
		string text6 = T(pressAgain: false, GpuVendor.Nvidia, new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOs() }, Array.Empty<string>(), laptop: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOi());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOU(), text6.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOs()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOu());
		string text7 = T(pressAgain: false, GpuVendor.Amd, new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOI() }, Array.Empty<string>(), laptop: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOi());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOV(), text7.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOI()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOv());
		string text8 = T(pressAgain: false, GpuVendor.Amd, new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOW() }, Array.Empty<string>(), laptop: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOi());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOw(), !text8.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOW()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOX());
		string[] running = new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOI(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOW(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOs()
		};
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOx(), TuningConflictService.RelevantTo(GpuVendor.Nvidia, running).SequenceEqual(new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOW(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOs()
		}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOY());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOy(), TuningConflictService.RelevantTo(GpuVendor.Amd, running).SequenceEqual(new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOI(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOs()
		}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOZ());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOz(), TuningConflictService.RelevantTo(GpuVendor.Unknown, running).Count == 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boA());
		int num = 0;
		GpuVendor[] array = new GpuVendor[3]
		{
			GpuVendor.Nvidia,
			GpuVendor.Amd,
			GpuVendor.Unknown
		};
		foreach (GpuVendor primary in array)
		{
			bool[] array2 = new bool[2] { false, true };
			foreach (bool laptop in array2)
			{
				string[][] array3 = new string[4][]
				{
					Array.Empty<string>(),
					new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOI() },
					new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOW() },
					new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOs() }
				};
				foreach (string[] running2 in array3)
				{
					string[][] array4 = new string[2][]
					{
						Array.Empty<string>(),
						new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hE() }
					};
					foreach (string[] oem in array4)
					{
						if (T(pressAgain: false, primary, running2, oem, laptop, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOi()).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOj()))
						{
							num++;
						}
					}
				}
			}
		}
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boa();
		bool ok = num == 0;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boB());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bob());
		C(name, ok, defaultInterpolatedStringHandler.ToStringAndClear());
		Console.WriteLine();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPe());
		defaultInterpolatedStringHandler.AppendFormatted(_pass);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPF());
		defaultInterpolatedStringHandler.AppendFormatted(_fail);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPf());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		return (_fail != 0) ? 1 : 0;
	}
}
