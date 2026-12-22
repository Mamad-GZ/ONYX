using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using ONYX.App.Forms.Theme;
using ONYX.App.Models;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class OverlayCustomizeSelftest
{
	private sealed class Px
	{
		public readonly int W;

		public readonly int H;

		private readonly byte[] _b;

		private readonly int _stride;

		public Px(Bitmap bmp)
		{
			W = bmp.Width;
			H = bmp.Height;
			BitmapData bitmapData = bmp.LockBits(new Rectangle(0, 0, W, H), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
			try
			{
				_stride = bitmapData.Stride;
				_b = new byte[_stride * H];
				Marshal.Copy(bitmapData.Scan0, _b, 0, _b.Length);
			}
			finally
			{
				bmp.UnlockBits(bitmapData);
			}
		}

		public (int A, int R, int G, int B) At(int x, int y)
		{
			int num = y * _stride + x * 4;
			return (A: _b[num + 3], R: _b[num + 2], G: _b[num + 1], B: _b[num]);
		}

		public bool SameAs(Px o)
		{
			if (W == o.W && H == o.H)
			{
				return _b.AsSpan().SequenceEqual(o._b);
			}
			return false;
		}

		public int Count(Func<(int A, int R, int G, int B), bool> pick)
		{
			int num = 0;
			for (int i = 0; i < H; i++)
			{
				for (int j = 0; j < W; j++)
				{
					if (pick(At(j, i)))
					{
						num++;
					}
				}
			}
			return num;
		}

		public (int L, int T, int R, int B) Bounds(Func<(int A, int R, int G, int B), bool> pick)
		{
			int num = int.MaxValue;
			int num2 = int.MaxValue;
			int num3 = -1;
			int num4 = -1;
			for (int i = 0; i < H; i++)
			{
				for (int j = 0; j < W; j++)
				{
					if (pick(At(j, i)))
					{
						if (j < num)
						{
							num = j;
						}
						if (i < num2)
						{
							num2 = i;
						}
						if (j > num3)
						{
							num3 = j;
						}
						if (i > num4)
						{
							num4 = i;
						}
					}
				}
			}
			if (num3 >= 0)
			{
				return (L: num, T: num2, R: num3, B: num4);
			}
			return (L: -1, T: -1, R: -1, B: -1);
		}
	}

	private static int _fails;

	private const int PadH = 13;

	private const int PadV = 9;

	private const int RowH = 23;

	private const int BlkMinW = 126;

	private const float ValFontPt = 8.25f;

	private const float RtssValPt = 10.875f;

	private const float RtssNamePt = 9f;

	private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

	private static readonly (string Name, Action<AgentSettings, bool> Set)[] HardwareFlags = new(string, Action<AgentSettings, bool>)[18]
	{
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cjk(), delegate(AgentSettings s, bool v)
		{
			s.OverlayShowGpuTemp = v;
		}),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjL(), delegate(AgentSettings s, bool v)
		{
			s.OverlayShowGpuLoad = v;
		}),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cjl(), delegate(AgentSettings s, bool v)
		{
			s.OverlayShowGpuClock = v;
		}),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjM(), delegate(AgentSettings s, bool v)
		{
			s.OverlayShowGpuPower = v;
		}),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cjm(), delegate(AgentSettings s, bool v)
		{
			s.OverlayShowGpuVolt = v;
		}),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjN(), delegate(AgentSettings s, bool v)
		{
			s.OverlayShowGpuHotspot = v;
		}),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cjn(), delegate(AgentSettings s, bool v)
		{
			s.OverlayShowGpuFan = v;
		}),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjO(), delegate(AgentSettings s, bool v)
		{
			s.OverlayShowGpuFanRpm = v;
		}),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cjo(), delegate(AgentSettings s, bool v)
		{
			s.OverlayShowGpuMemClock = v;
		}),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjP(), delegate(AgentSettings s, bool v)
		{
			s.OverlayShowVramTemp = v;
		}),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa(), delegate(AgentSettings s, bool v)
		{
			s.OverlayShowVram = v;
		}),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cjp(), delegate(AgentSettings s, bool v)
		{
			s.OverlayShowCpuTemp = v;
		}),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjQ(), delegate(AgentSettings s, bool v)
		{
			s.OverlayShowCpuLoad = v;
		}),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cjq(), delegate(AgentSettings s, bool v)
		{
			s.OverlayShowCpuPower = v;
		}),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjR(), delegate(AgentSettings s, bool v)
		{
			s.OverlayShowCpuClock = v;
		}),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI(), delegate(AgentSettings s, bool v)
		{
			s.OverlayShowRam = v;
		}),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cjr(), delegate(AgentSettings s, bool v)
		{
			s.OverlayShowNetDown = v;
		}),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjS(), delegate(AgentSettings s, bool v)
		{
			s.OverlayShowNetUp = v;
		})
	};

	private static void C(string name, string got, string want, string why = "")
	{
		bool flag = got == want;
		if (!flag)
		{
			_fails++;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 5);
		defaultInterpolatedStringHandler.AppendFormatted<string>(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
		defaultInterpolatedStringHandler.AppendFormatted<string>(name, -44);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPQ());
		defaultInterpolatedStringHandler.AppendFormatted(got);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPq());
		defaultInterpolatedStringHandler.AppendFormatted(want);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPR());
		defaultInterpolatedStringHandler.AppendFormatted(why);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	public static int Run()
	{
		_fails = 0;
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChF());
		Console.WriteLine();
		Palette();
		Migration();
		Columns();
		OrderAndMerge();
		Parsing();
		Texts();
		Alarm();
		GroupsAgree();
		Rendering();
		Console.WriteLine();
		string value;
		if (_fails != 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Chf());
			defaultInterpolatedStringHandler.AppendFormatted(_fails);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChG();
		}
		Console.WriteLine(value);
		return (_fails != 0) ? 1 : 0;
	}

	private static string Hex(Color c)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fH());
		defaultInterpolatedStringHandler.AppendFormatted(c.R, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER());
		defaultInterpolatedStringHandler.AppendFormatted(c.G, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER());
		defaultInterpolatedStringHandler.AppendFormatted(c.B, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER());
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		string text2;
		if (c.A != byte.MaxValue)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn());
			defaultInterpolatedStringHandler.AppendFormatted(c.A);
			text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		return text + text2;
	}

	private static string Cols(List<List<string>>? cols)
	{
		if (cols != null)
		{
			return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc(), cols.Select((List<string> c) => string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), c)));
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke();
	}

	private static string Seq(List<string>? s)
	{
		if (s != null)
		{
			return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), s);
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke();
	}

	private static List<string> Ids(params string[] ids)
	{
		return ids.ToList();
	}

	private static List<List<string>> Cs(params List<string>[] cols)
	{
		return cols.ToList();
	}

	private static List<(string Id, int Items)> G(params (string Id, int Items)[] g)
	{
		return g.ToList();
	}

	private static JsonElement J(string json)
	{
		using JsonDocument jsonDocument = JsonDocument.Parse(json);
		return jsonDocument.RootElement.Clone();
	}

	private static AgentSettings AllOff()
	{
		AgentSettings agentSettings = new AgentSettings();
		agentSettings.OverlayShowFps = false;
		agentSettings.OverlayShowFrameTime = false;
		agentSettings.OverlayShowLow1 = false;
		agentSettings.OverlayShowSparkline = false;
		(string, Action<AgentSettings, bool>)[] hardwareFlags = HardwareFlags;
		for (int i = 0; i < hardwareFlags.Length; i++)
		{
			hardwareFlags[i].Item2(agentSettings, arg2: false);
		}
		agentSettings.OverlayShowClock = false;
		agentSettings.OverlayShowSession = false;
		agentSettings.OverlaySize = 1;
		agentSettings.OverlayOpacity = 88;
		agentSettings.OverlayContentOpacity = 100;
		agentSettings.OverlayPreset = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU();
		agentSettings.OverlayShowGroupNames = true;
		agentSettings.OverlayTempAlarm = false;
		agentSettings.OverlayLayoutStyle = 0;
		return agentSettings;
	}

	private static AgentSettings Look(Action<AgentSettings>? tweak = null)
	{
		AgentSettings agentSettings = AllOff();
		agentSettings.OverlayShowFps = true;
		agentSettings.OverlayShowFrameTime = true;
		agentSettings.OverlayShowLow1 = true;
		agentSettings.OverlayShowGpuTemp = true;
		agentSettings.OverlayShowGpuLoad = true;
		agentSettings.OverlayShowGpuClock = true;
		agentSettings.OverlayShowCpuTemp = true;
		agentSettings.OverlayShowCpuLoad = true;
		agentSettings.OverlayShowRam = true;
		tweak?.Invoke(agentSettings);
		return agentSettings;
	}

	private static Bitmap Shot(AgentSettings s, bool hot = false, bool narrow = false, bool noSession = false, bool over = false)
	{
		using OverlayWindow overlayWindow = new OverlayWindow();
		overlayWindow.SetTestClock(new DateTime(2026, 9, 15, 21, 47, 0), noSession ? null : new TimeSpan?(TimeSpan.FromMinutes(84.0)));
		FpsMonitorService.LiveSample live = (narrow ? new FpsMonitorService.LiveSample(8.0, 9.9, 8.0, Array.Empty<float>(), Capturing: true) : new FpsMonitorService.LiveSample(144.0, 6.9, 118.0, Array.Empty<float>(), Capturing: true));
		float? gpuTemp = (hot ? 88 : (narrow ? 9 : (over ? 100 : 61)));
		float? cpuTemp = (hot ? 93 : (narrow ? 7 : (over ? 100 : 54)));
		float? gpuClock = (narrow ? 1111 : 2610);
		float? gpuLoad = (narrow ? 8 : (over ? 100 : 78));
		float? cpuLoad = (narrow ? 5 : (over ? 100 : 31));
		float? ram = (narrow ? 1.1f : 18.2f);
		float? ramTotalGb = 32f;
		float? gpuHotspot = (hot ? 101 : 74);
		float? gpuVramTemp = (hot ? 96 : 68);
		float? netDownMbps = (narrow ? 0.1f : 24.6f);
		float? netUpMbps = (narrow ? 0f : 1.2f);
		overlayWindow.UpdateData(live, gpuTemp, cpuTemp, gpuClock, gpuLoad, null, null, cpuLoad, null, null, null, null, ram, gpuHotspot, null, gpuVramTemp, ramTotalGb, null, netDownMbps, netUpMbps);
		overlayWindow.ApplyPrefs(s);
		return overlayWindow.RenderForTest();
	}

	private static void Palette()
	{
		IReadOnlyList<HudPreset> presets = HudPalette.Presets;
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Chg(), presets.Count.ToString(Inv), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Chh());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChI(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), presets.Select((HudPreset x) => x.Id)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Chi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChJ());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Chj(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), presets.Select((HudPreset x) => x.Name)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Chk());
		HudPreset @default = HudPalette.Default;
		List<string> list = new(string, Color, Color)[12]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChL(), @default.Bg, Color.FromArgb(255, 9, 9, 12)),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SN(), @default.FpsGood, GcColors.Success),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Chl(), @default.Label, Color.FromArgb(184, 255, 255, 255)),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lk(), @default.Value, GcColors.Text),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChM(), @default.Dim, Color.FromArgb(158, 255, 255, 255)),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Chm(), @default.SparkGood, Color.FromArgb(255, 78, 227, 170)),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChN(), @default.SparkMid, Color.FromArgb(255, 140, 224, 181)),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Chn(), @default.SparkLow, Color.FromArgb(255, 255, 198, 89)),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji(), @default.Gpu, Color.FromArgb(255, 78, 227, 170)),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChO(), @default.Cpu, Color.FromArgb(255, 119, 173, 255)),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdg(), @default.Mem, Color.FromArgb(255, 255, 198, 89)),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sn(), @default.Net, Color.FromArgb(255, 183, 154, 255))
		}.Where(((string Field, Color Got, Color Want) l) => l.Got.ToArgb() != l.Want.ToArgb()).Select(delegate((string Field, Color Got, Color Want) l)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(2, 3);
			defaultInterpolatedStringHandler3.AppendFormatted(l.Field);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			defaultInterpolatedStringHandler3.AppendFormatted(Hex(l.Got));
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyE());
			defaultInterpolatedStringHandler3.AppendFormatted(Hex(l.Want));
			return defaultInterpolatedStringHandler3.ToStringAndClear();
		}).ToList();
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cho(), (list.Count == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO() : string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChP());
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Chp();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(HudPalette.FpsMid.ToArgb() == GcColors.Warning.ToArgb());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(HudPalette.FpsLow.ToArgb() == GcColors.Danger.ToArgb());
		C(name, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bum(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChQ());
		List<string> list2 = (from c in presets.SelectMany((HudPreset x) => new(string, Color)[4]
			{
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji(), x.Gpu),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChO(), x.Cpu),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdg(), x.Mem),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sn(), x.Net)
			}.Select(((string, Color) c) => (Id: x.Id, Field: c.Item1, Color: c.Item2))).Where(delegate((string Id, string Field, Color Color) c)
			{
				(string, string, Color) tuple = c;
				if (tuple.Item3.ToArgb() != HudPalette.Alarm.ToArgb())
				{
					tuple = c;
					if (tuple.Item3.R >= 200)
					{
						tuple = c;
						if (tuple.Item3.G <= 110)
						{
							tuple = c;
							return tuple.Item3.B <= 110;
						}
					}
					return false;
				}
				return true;
			})
			select c.Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd() + c.Field).ToList();
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Chq(), (list2.Count == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw() : string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChR());
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Chr();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(Hex(HudPalette.For(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcn()).Bg));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(Hex(HudPalette.For(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChS()).Bg));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(Hex(HudPalette.For(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Chs()).Bg));
		C(name2, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cht());
		string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChU();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
		defaultInterpolatedStringHandler.AppendFormatted(HudPalette.For(null).Id);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
		defaultInterpolatedStringHandler.AppendFormatted(HudPalette.For(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Id);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
		defaultInterpolatedStringHandler.AppendFormatted(HudPalette.For(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xa()).Id);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
		defaultInterpolatedStringHandler.AppendFormatted(HudPalette.For(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Chu()).Id);
		C(name3, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Chv());
		bool flag = new float[3] { 240f, 200f, 120f }.All((float v) => OverlayWindow.SparkColorFor(v, 240f) == OverlayWindow.SparkColorFor(v, 240f, HudPalette.Default));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChW(), flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Chw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChX());
		using JsonDocument jsonDocument = JsonDocument.Parse(JsonSerializer.Serialize(HudPalette.WebList));
		List<string> list3 = jsonDocument.RootElement.EnumerateArray().Select(delegate(JsonElement e)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(2, 3);
			defaultInterpolatedStringHandler2.AppendFormatted(e.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kd()).GetString());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			defaultInterpolatedStringHandler2.AppendFormatted(e.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChL()).GetString());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			defaultInterpolatedStringHandler2.AppendFormatted(e.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bar()).GetArrayLength());
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}).ToList();
		string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Chx();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(list3.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted((list3.Count > 4) ? list3[4] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
		C(name4, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Chy());
	}

	private static void Migration()
	{
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChZ(), AgentSettings.MigratedContentOpacity(wholeWindow: true, 40, 100).ToString(Inv), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Chz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIA());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIa(), AgentSettings.MigratedContentOpacity(wholeWindow: false, 40, 100).ToString(Inv), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIb());
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIC();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(AgentSettings.MigratedContentOpacity(wholeWindow: true, 150, 100));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
		defaultInterpolatedStringHandler.AppendFormatted(AgentSettings.MigratedContentOpacity(wholeWindow: true, -5, 100));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
		defaultInterpolatedStringHandler.AppendFormatted(AgentSettings.MigratedContentOpacity(wholeWindow: false, 0, 180));
		C(name, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CID());
		AgentSettings agentSettings = new AgentSettings();
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CId();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(52, 8);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIE());
		defaultInterpolatedStringHandler.AppendFormatted(agentSettings.OverlayContentOpacity);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIe());
		defaultInterpolatedStringHandler.AppendFormatted(agentSettings.OverlayPreset);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKp());
		defaultInterpolatedStringHandler.AppendFormatted(agentSettings.OverlayShowGroupNames);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKQ());
		defaultInterpolatedStringHandler.AppendFormatted(agentSettings.OverlayTempAlarm);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIF());
		defaultInterpolatedStringHandler.AppendFormatted(agentSettings.OverlayShowClock);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIf());
		defaultInterpolatedStringHandler.AppendFormatted(agentSettings.OverlayShowSession);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIG());
		defaultInterpolatedStringHandler.AppendFormatted((agentSettings.OverlayColumns == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIg());
		defaultInterpolatedStringHandler.AppendFormatted((agentSettings.OverlayRowOrder == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa());
		C(name2, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIh());
	}

	private static List<List<string>> OldAuto(List<(string Id, int Items)> groups)
	{
		int num = 0;
		foreach (var group in groups)
		{
			num += group.Items;
		}
		if (groups.Count <= 1 || num <= 3)
		{
			return new List<List<string>>
			{
				groups.Select(((string Id, int Items) g) => g.Id).ToList(),
				new List<string>(),
				new List<string>()
			};
		}
		List<(string, int)> list = new List<(string, int)>(groups);
		list.Sort(((string Id, int Items) a, (string Id, int Items) b) => W(b).CompareTo(W(a)));
		List<(string, int)> list2 = new List<(string, int)>();
		List<(string, int)> list3 = new List<(string, int)>();
		float num2 = 0f;
		float num3 = 0f;
		foreach (var item in list)
		{
			if (num2 <= num3)
			{
				list2.Add(item);
				num2 += W(item);
			}
			else
			{
				list3.Add(item);
				num3 += W(item);
			}
		}
		list2.Sort(((string Id, int Items) a, (string Id, int Items) b) => Rank(a).CompareTo(Rank(b)));
		list3.Sort(((string Id, int Items) a, (string Id, int Items) b) => Rank(a).CompareTo(Rank(b)));
		return new List<List<string>>
		{
			list2.Select<(string, int), string>(((string Id, int Items) g) => g.Id).ToList(),
			list3.Select<(string, int), string>(((string Id, int Items) g) => g.Id).ToList(),
			new List<string>()
		};
		int Rank((string Id, int Items) g)
		{
			return groups.IndexOf(g);
		}
		static float W((string Id, int Items) g)
		{
			return (float)g.Items + 1.4f;
		}
	}

	private static void Columns()
	{
		int num = 0;
		int num2 = 0;
		string text = null;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		for (int i = 0; i <= 11; i++)
		{
			for (int j = 0; j <= 4; j++)
			{
				for (int k = 0; k <= 1; k++)
				{
					for (int l = 0; l <= 2; l++)
					{
						List<(string, int)> list = new List<(string, int)>();
						if (i > 0)
						{
							list.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe(), i));
						}
						if (j > 0)
						{
							list.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), j));
						}
						if (k > 0)
						{
							list.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII(), k));
						}
						if (l > 0)
						{
							list.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIi(), l));
						}
						num++;
						string text2 = Cols(HudArrange.Columns(list, null));
						string text3 = Cols(OldAuto(list));
						if (text2 == text3)
						{
							num2++;
						}
						else if (text == null)
						{
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 6);
							defaultInterpolatedStringHandler.AppendFormatted(i);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
							defaultInterpolatedStringHandler.AppendFormatted(j);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
							defaultInterpolatedStringHandler.AppendFormatted(k);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
							defaultInterpolatedStringHandler.AppendFormatted(l);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
							defaultInterpolatedStringHandler.AppendFormatted(text2);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVB());
							defaultInterpolatedStringHandler.AppendFormatted(text3);
							text = defaultInterpolatedStringHandler.ToStringAndClear();
						}
					}
				}
			}
		}
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIJ();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		C(name, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIj(), text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIK());
		string text4 = Cols(HudArrange.Columns(G((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe(), 3), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), 2), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII(), 1)), null));
		string text5 = Cols(HudArrange.Columns(G((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe(), 3), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), 2), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII(), 1), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIi(), 2)), null));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIk(), text4 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx() + text5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIl());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIM(), Cols(HudArrange.Columns(G((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe(), 3), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), 2), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII(), 1), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIi(), 2)), Cs(Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe()), Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII()), Ids()))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIN());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIn(), Cols(HudArrange.Columns(G((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe(), 3), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), 2), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII(), 1), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIi(), 2)), Cs(Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf()), Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe()), Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIi())))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIo());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIP(), Cols(HudArrange.Columns(G((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe(), 3), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), 2), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII(), 1)), Cs(Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf()), Ids(), Ids()))) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa() + Cols(HudArrange.Columns(G((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe(), 3), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), 2), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII(), 1), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIi(), 2)), Cs(Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe()), Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf()), Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII())))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIQ());
		List<List<string>> custom = Cs(Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe()), Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII()), Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf()));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIq(), Cols(HudArrange.Columns(G((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe(), 3), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII(), 1)), custom)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx() + Cols(HudArrange.Columns(G((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe(), 3), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), 2), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII(), 1)), custom)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIr());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIS(), Cols(HudArrange.Columns(G((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe(), 3), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), 2)), new List<IReadOnlyList<string>>
		{
			null,
			Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe()),
			Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe())
		})), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIt());
	}

	private static void OrderAndMerge()
	{
		List<(string, int)> active = G((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe(), 3), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), 2), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII(), 1), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIi(), 2));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIU(), Seq(HudArrange.RowOrder(active, null)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIV(), Seq(HudArrange.RowOrder(active, Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe()))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIW(), Seq(HudArrange.RowOrder(G((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe(), 3), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII(), 1), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIi(), 2)), Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf()))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIX(), Cols(HudArrange.MergeColumns(null, Cs(Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe())), Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe()))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIx());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIY(), Cols(HudArrange.MergeColumns(Cs(Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe()), Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf()), Ids()), Cs(Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIi()), Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf()), Ids()), Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf()))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIy());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIZ(), Cols(HudArrange.MergeColumns(Cs(Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe()), Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf()), Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIs())), null, Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf()))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiA(), Seq(HudArrange.MergeRowOrder(Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe()), Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf()), Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf()))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cia(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiB());
		using JsonDocument jsonDocument = JsonDocument.Parse(JsonSerializer.Serialize(HudArrange.WebState(Look())));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cib(), jsonDocument.RootElement.GetRawText(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cic());
	}

	private static void Parsing()
	{
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiD(), Cols(HudArrange.ParseColumns(J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cid()))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cie(), Cols(HudArrange.ParseColumns(J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke()))) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + Cols(HudArrange.ParseColumns(J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiF()))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cif(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiG(), Cols(HudArrange.ParseColumns(J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cig()))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cih(), Cols(HudArrange.ParseColumns(J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiI()))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cii(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiJ(), Seq(HudArrange.ParseRowOrder(J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cij()))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cik(), Cols(HudArrange.ParseColumns(default(JsonElement))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiL());
	}

	private static void Texts()
	{
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		try
		{
			Thread.CurrentThread.CurrentCulture = new CultureInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOC());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cil(), HudArrange.ClockText(new DateTime(2026, 9, 15, 21, 7, 5)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cim());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiN(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), new TimeSpan?[7]
			{
				TimeSpan.FromSeconds(5047.0),
				TimeSpan.FromMinutes(5.0),
				TimeSpan.FromMinutes(605.0) + TimeSpan.FromSeconds(59.0),
				TimeSpan.FromHours(25.0) + TimeSpan.FromMinutes(3.0),
				TimeSpan.FromMilliseconds(59999.0),
				null,
				TimeSpan.FromMinutes(-4.0)
			}.Select(HudArrange.SessionText)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cin(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiO());
		}
		finally
		{
			Thread.CurrentThread.CurrentCulture = currentCulture;
		}
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cio(), HudArrange.ClockText(new DateTime(2026, 9, 15, 0, 0, 0)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cip(), U(GameTrackerService.ParseSessionStart(new DateTime(2026, 9, 15, 6, 30, 0, DateTimeKind.Utc).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iL()))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ciq());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiR(), U(GameTrackerService.ParseSessionStart(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cir())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiS(), U(GameTrackerService.ParseSessionStart(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wl())) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + U(GameTrackerService.ParseSessionStart(null)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cif(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cis());
		static string U(DateTime? t)
		{
			return t?.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cjs(), CultureInfo.InvariantCulture) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke();
		}
	}

	private static void Alarm()
	{
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiT(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), new bool[5]
		{
			HudArrange.IsHot(85f, 85f, alarmOn: true),
			HudArrange.IsHot(84.9f, 85f, alarmOn: true),
			HudArrange.IsHot(99f, 85f, alarmOn: false),
			HudArrange.IsHot(null, 85f, alarmOn: true),
			HudArrange.IsHot(99f, null, alarmOn: true)
		}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cit(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiU());
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ciu();
		IFormatProvider inv = Inv;
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(3, 4, inv);
		handler.AppendFormatted(85f);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		handler.AppendFormatted(100f);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		handler.AppendFormatted(95f);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		handler.AppendFormatted(90f);
		C(name, string.Create(inv, ref handler), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Civ());
	}

	private static void GroupsAgree()
	{
		Random random = new Random(24);
		List<AgentSettings> list = new List<AgentSettings>();
		for (int i = 0; i < 300; i++)
		{
			AgentSettings agentSettings = AllOff();
			(string, Action<AgentSettings, bool>)[] hardwareFlags = HardwareFlags;
			for (int j = 0; j < hardwareFlags.Length; j++)
			{
				hardwareFlags[j].Item2(agentSettings, random.Next(3) == 0);
			}
			list.Add(agentSettings);
		}
		using (OverlayWindow overlayWindow = new OverlayWindow())
		{
			int num = 0;
			int num2 = 0;
			string text = null;
			foreach (AgentSettings s in list)
			{
				overlayWindow.ApplyPrefs(s);
				string text2 = Str(overlayWindow.GroupsForTest());
				string text3 = Str(HudArrange.ActiveGroups(s));
				if (text2 == text3)
				{
					num++;
				}
				else if (text == null)
				{
					text = text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVB() + text3;
				}
				if (Str(from a in HudArrange.ActiveGroups(s)
					select ((string Id, int))((a.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe() && s.OverlayShowGpuVolt) ? (Id: a.Id, a.Items - 1) : a) into a
					where a.Item2 > 0
					select a) != text2)
				{
					num2++;
				}
			}
			string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiW();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(list.Count);
			string got = defaultInterpolatedStringHandler.ToStringAndClear();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(list.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(list.Count);
			C(name, got, defaultInterpolatedStringHandler.ToStringAndClear(), text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ciw());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiX(), (num2 > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiY() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cix(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ciy());
		}
		static string Str(IEnumerable<(string Id, int Items)> g)
		{
			return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), g.Select(((string Id, int Items) a) => a.Id + a.Items.ToString(Inv)));
		}
	}

	private static void Rendering()
	{
		HudPreset defPal;
		using (Bitmap bitmap = new Bitmap(1, 1, PixelFormat.Format32bppPArgb))
		{
			bitmap.SetResolution(OverlayWindow.RenderDpi, OverlayWindow.RenderDpi);
			Graphics gfx = Graphics.FromImage(bitmap);
			try
			{
				gfx.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
				using Font font = GcFonts.Latin(8.25f, GcWeight.DemiBold);
				using Font font2 = GcFonts.Latin(10.875f, GcWeight.DemiBold);
				Font nameFont = GcFonts.Latin(9f, GcWeight.Bold);
				try
				{
					StringFormat sf = new StringFormat(StringFormat.GenericTypographic)
					{
						FormatFlags = (StringFormatFlags.NoWrap | StringFormatFlags.NoClip)
					};
					try
					{
						int value = (int)Math.Ceiling(font.GetHeight(gfx)) + 4;
						int value2 = 14 + (int)Math.Ceiling(font2.GetHeight(gfx));
						(int, string)[] array = new(int, string)[2]
						{
							(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiZ()),
							(1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dn())
						};
						for (int i = 0; i < array.Length; i++)
						{
							var (ls, text) = array[i];
							using Bitmap bitmap3 = Shot(Look(delegate(AgentSettings s)
							{
								s.OverlayLayoutStyle = ls;
							}));
							using Bitmap bitmap2 = Shot(Look(delegate(AgentSettings s)
							{
								s.OverlayLayoutStyle = ls;
								s.OverlayShowClock = true;
								s.OverlayShowSession = true;
							}));
							using Bitmap bitmap4 = Shot(Look(delegate(AgentSettings s)
							{
								s.OverlayLayoutStyle = ls;
								s.OverlayShowSession = true;
							}));
							string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ciz() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJA();
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
							defaultInterpolatedStringHandler.AppendFormatted(bitmap2.Height - bitmap3.Height);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
							defaultInterpolatedStringHandler.AppendFormatted(bitmap4.Height - bitmap3.Height);
							string got = defaultInterpolatedStringHandler.ToStringAndClear();
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
							defaultInterpolatedStringHandler.AppendFormatted(value);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
							defaultInterpolatedStringHandler.AppendFormatted(value);
							C(name, got, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJa());
						}
						using (OverlayWindow overlayWindow = new OverlayWindow())
						{
							DateTime now = new DateTime(2026, 9, 15, 21, 47, 5, 100);
							overlayWindow.SetTestClock(now, TimeSpan.FromSeconds(5047.2));
							overlayWindow.ApplyPrefs(Look(delegate(AgentSettings s)
							{
								s.OverlayShowClock = true;
								s.OverlayShowSession = true;
							}));
							using (overlayWindow.RenderForTest())
							{
							}
							bool clockStale = overlayWindow.ClockStale;
							overlayWindow.SetTestClock(now.AddMilliseconds(500.0), TimeSpan.FromSeconds(5047.7));
							bool clockStale2 = overlayWindow.ClockStale;
							overlayWindow.SetTestClock(now.AddMilliseconds(500.0), TimeSpan.FromSeconds(5048.1));
							bool clockStale3 = overlayWindow.ClockStale;
							using (overlayWindow.RenderForTest())
							{
							}
							overlayWindow.SetTestClock(now.AddSeconds(1.0), TimeSpan.FromSeconds(5048.4));
							bool clockStale4 = overlayWindow.ClockStale;
							using (overlayWindow.RenderForTest())
							{
							}
							overlayWindow.ApplyPrefs(Look());
							overlayWindow.SetTestClock(now.AddSeconds(9.0), null);
							bool clockStale5 = overlayWindow.ClockStale;
							string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJB();
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(4, 5);
							defaultInterpolatedStringHandler2.AppendFormatted(clockStale);
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
							defaultInterpolatedStringHandler2.AppendFormatted(clockStale2);
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
							defaultInterpolatedStringHandler2.AppendFormatted(clockStale3);
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
							defaultInterpolatedStringHandler2.AppendFormatted(clockStale4);
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
							defaultInterpolatedStringHandler2.AppendFormatted(clockStale5);
							C(name2, defaultInterpolatedStringHandler2.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJC());
						}
						using (Bitmap bitmap6 = Shot(Look()))
						{
							using Bitmap bitmap7 = Shot(Look(delegate(AgentSettings s)
							{
								s.OverlayShowGroupNames = false;
							}));
							int num = Math.Max(Col(names: true, new int[1] { 3 }), Col(names: true, new int[2] { 2, 1 })) - Math.Max(Col(names: false, new int[1] { 3 }), Col(names: false, new int[2] { 2, 1 }));
							C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJc(), (bitmap6.Height - bitmap7.Height).ToString(Inv), num.ToString(Inv), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJD());
						}
						using (Bitmap bmp11 = Shot(Look()))
						{
							using Bitmap bmp12 = Shot(Look(delegate(AgentSettings s)
							{
								s.OverlayContentOpacity = 50;
							}));
							using Bitmap bmp13 = Shot(Look(delegate(AgentSettings s)
							{
								s.OverlayContentOpacity = 0;
							}));
							Px px = new Px(bmp11);
							Px px2 = new Px(bmp12);
							Px px3 = new Px(bmp13);
							(int A, int R, int G, int B) bg = px3.At(px3.W - 5, px3.H / 2);
							(long, int) tuple2 = Dev(px3);
							(long, int) tuple3 = Dev(px);
							(long, int) tuple4 = Dev(px2);
							string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJd();
							string text2;
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3;
							if (tuple2.Item2 != 0)
							{
								defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(2, 1);
								defaultInterpolatedStringHandler3.AppendFormatted(tuple2.Item2);
								defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJE());
								text2 = defaultInterpolatedStringHandler3.ToStringAndClear();
							}
							else
							{
								text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJe();
							}
							C(name3, text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ((tuple3.Item2 > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJF() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJe()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJG());
							double num2 = ((tuple3.Item1 == 0L) ? 0.0 : ((double)tuple4.Item1 / (double)tuple3.Item1));
							C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJg(), (num2 >= 0.42 && num2 <= 0.58) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJH() : num2.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE(), Inv), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJh());
							string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJI();
							defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(1, 2);
							defaultInterpolatedStringHandler3.AppendFormatted(px.At(px.W - 5, px.H / 2).A);
							defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
							defaultInterpolatedStringHandler3.AppendFormatted(px2.At(px2.W - 5, px2.H / 2).A);
							string got2 = defaultInterpolatedStringHandler3.ToStringAndClear();
							defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(1, 2);
							defaultInterpolatedStringHandler3.AppendFormatted(px.At(px.W - 5, px.H / 2).A);
							defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
							defaultInterpolatedStringHandler3.AppendFormatted(px.At(px.W - 5, px.H / 2).A);
							C(name4, got2, defaultInterpolatedStringHandler3.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJi());
							(long sum, int differing) Dev(Px p)
							{
								long num5 = 0L;
								int num6 = 0;
								for (int k = 8; k < p.H - 8; k++)
								{
									for (int l = 8; l < p.W - 8; l++)
									{
										(int, int, int, int) tuple13 = p.At(l, k);
										int num7 = Math.Abs(tuple13.Item1 - bg.A) + Math.Abs(tuple13.Item2 - bg.R) + Math.Abs(tuple13.Item3 - bg.G) + Math.Abs(tuple13.Item4 - bg.B);
										num5 += num7;
										if (num7 > 0)
										{
											num6++;
										}
									}
								}
								return (sum: num5, differing: num6);
							}
						}
						using (Bitmap bmp14 = Shot(Look(delegate(AgentSettings s)
						{
							s.OverlayOpacity = 0;
						})))
						{
							using Bitmap bmp15 = Shot(Look(delegate(AgentSettings s)
							{
								s.OverlayOpacity = 100;
							}));
							using Bitmap bmp16 = Shot(Look(delegate(AgentSettings s)
							{
								s.OverlayOpacity = 100;
								s.OverlayPreset = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcn();
							}));
							Px px4 = new Px(bmp14);
							Px px5 = new Px(bmp15);
							Px px6 = new Px(bmp16);
							string name5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJJ();
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(1, 2);
							defaultInterpolatedStringHandler4.AppendFormatted(px4.At(px4.W - 5, px4.H / 2).A);
							defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
							defaultInterpolatedStringHandler4.AppendFormatted(px5.At(px5.W - 5, px5.H / 2).A);
							C(name5, defaultInterpolatedStringHandler4.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
							(int, int, int, int) tuple5 = px6.At(px6.W - 5, px6.H / 2);
							(int, int, int, int) tuple6 = px5.At(px5.W - 5, px5.H / 2);
							string name6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJK();
							defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(5, 6);
							defaultInterpolatedStringHandler4.AppendFormatted(tuple5.Item2);
							defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
							defaultInterpolatedStringHandler4.AppendFormatted(tuple5.Item3);
							defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
							defaultInterpolatedStringHandler4.AppendFormatted(tuple5.Item4);
							defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
							defaultInterpolatedStringHandler4.AppendFormatted(tuple6.Item2);
							defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
							defaultInterpolatedStringHandler4.AppendFormatted(tuple6.Item3);
							defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
							defaultInterpolatedStringHandler4.AppendFormatted(tuple6.Item4);
							C(name6, defaultInterpolatedStringHandler4.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJL());
						}
						array = new(int, string)[3]
						{
							(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiZ()),
							(1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dn()),
							(2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJl())
						};
						for (int j = 0; j < array.Length; j++)
						{
							var (ls2, text3) = array[j];
							using Bitmap bmp17 = Shot(Look(delegate(AgentSettings s)
							{
								s.OverlayLayoutStyle = ls2;
								s.OverlayTempAlarm = true;
							}), hot: true);
							using Bitmap bmp18 = Shot(Look(delegate(AgentSettings s)
							{
								s.OverlayLayoutStyle = ls2;
								s.OverlayTempAlarm = true;
							}));
							using Bitmap bmp19 = Shot(Look(delegate(AgentSettings s)
							{
								s.OverlayLayoutStyle = ls2;
							}), hot: true);
							string name7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJM() + text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJm();
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(2, 3);
							defaultInterpolatedStringHandler5.AppendFormatted(R(bmp17));
							defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
							defaultInterpolatedStringHandler5.AppendFormatted(R(bmp18));
							defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
							defaultInterpolatedStringHandler5.AppendFormatted(R(bmp19));
							C(name7, defaultInterpolatedStringHandler5.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJn());
						}
						using (Bitmap bmp20 = Shot(Look(delegate(AgentSettings s)
						{
							s.OverlayOpacity = 20;
						})))
						{
							using Bitmap bitmap8 = Shot(Look(delegate(AgentSettings s)
							{
								s.OverlayOpacity = 40;
							}));
							using Bitmap bmp21 = Shot(Look(delegate(AgentSettings s)
							{
								s.OverlayOpacity = 20;
								s.OverlayTextShadow = false;
							}));
							using Bitmap bmp22 = Shot(Look(delegate(AgentSettings s)
							{
								s.OverlayOpacity = 40;
								s.OverlayTextShadow = false;
							}));
							C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJO(), H(bmp20) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + H(bitmap8), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJP());
							C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJp(), H(bmp21), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJQ());
							C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJq(), new Px(bitmap8).SameAs(new Px(bmp22)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJr());
							using Bitmap bmp23 = Shot(Look(delegate(AgentSettings s)
							{
								s.OverlayLayoutStyle = 2;
								s.OverlayOpacity = 20;
							}));
							Px px7 = new Px(bmp23);
							(int, int, int, int) tuple8 = px7.Bounds(BrightInk);
							(int, int, int, int) tuple9 = px7.Bounds(DarkSolid);
							string name8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJS();
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler6 = new DefaultInterpolatedStringHandler(3, 4);
							defaultInterpolatedStringHandler6.AppendFormatted((tuple9.Item2 > tuple8.Item2) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJs());
							defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
							defaultInterpolatedStringHandler6.AppendFormatted((tuple9.Item1 > tuple8.Item1) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJU() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJt());
							defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
							defaultInterpolatedStringHandler6.AppendFormatted((tuple9.Item4 > tuple8.Item4) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJu() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQ());
							defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
							defaultInterpolatedStringHandler6.AppendFormatted((tuple9.Item3 >= tuple8.Item3) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJV() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQ());
							C(name8, defaultInterpolatedStringHandler6.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJW());
						}
						using (Bitmap bitmap9 = Shot(Look(delegate(AgentSettings s)
						{
							s.OverlayColumns = Cs(Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe()), Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf()), Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII()));
						})))
						{
							C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJw(), bitmap9.Width.ToString(Inv), 436.ToString(Inv), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJX());
						}
						using (Bitmap bitmap10 = Shot(Look(delegate(AgentSettings s)
						{
							s.OverlayLayoutStyle = 2;
						})))
						{
							using Bitmap bitmap11 = Shot(Look(delegate(AgentSettings s)
							{
								s.OverlayLayoutStyle = 2;
								s.OverlayShowClock = true;
								s.OverlayShowSession = true;
								s.OverlayShowNetDown = true;
							}));
							using Bitmap bitmap12 = Shot(AllOff().Also(delegate(AgentSettings s)
							{
								s.OverlayLayoutStyle = 2;
							}));
							using Bitmap bitmap13 = Shot(Look(delegate(AgentSettings s)
							{
								s.OverlayLayoutStyle = 2;
								s.OverlayRowOrder = Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII());
							}));
							using Bitmap bmp24 = Shot(Look(delegate(AgentSettings s)
							{
								s.OverlayLayoutStyle = 2;
								s.OverlayRowOrder = Ids(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII());
							}));
							using Bitmap bitmap14 = Shot(Look(delegate(AgentSettings s)
							{
								s.OverlayLayoutStyle = 2;
								s.OverlayShowGroupNames = false;
							}));
							string name9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJx();
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler7 = new DefaultInterpolatedStringHandler(1, 2);
							defaultInterpolatedStringHandler7.AppendFormatted(bitmap10.Height);
							defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
							defaultInterpolatedStringHandler7.AppendFormatted(bitmap11.Height);
							string got3 = defaultInterpolatedStringHandler7.ToStringAndClear();
							defaultInterpolatedStringHandler7 = new DefaultInterpolatedStringHandler(1, 2);
							defaultInterpolatedStringHandler7.AppendFormatted(value2);
							defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
							defaultInterpolatedStringHandler7.AppendFormatted(value2);
							C(name9, got3, defaultInterpolatedStringHandler7.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJY());
							string name10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJy();
							defaultInterpolatedStringHandler7 = new DefaultInterpolatedStringHandler(1, 2);
							defaultInterpolatedStringHandler7.AppendFormatted(bitmap12.Width);
							defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
							defaultInterpolatedStringHandler7.AppendFormatted(bitmap12.Height);
							string got4 = defaultInterpolatedStringHandler7.ToStringAndClear();
							defaultInterpolatedStringHandler7 = new DefaultInterpolatedStringHandler(1, 2);
							defaultInterpolatedStringHandler7.AppendFormatted(152);
							defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
							defaultInterpolatedStringHandler7.AppendFormatted(value2);
							C(name10, got4, defaultInterpolatedStringHandler7.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJZ());
							Px px8 = new Px(bitmap10);
							Px px9 = new Px(bitmap13);
							Px o = new Px(bmp24);
							string name11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJz();
							defaultInterpolatedStringHandler7 = new DefaultInterpolatedStringHandler(2, 3);
							defaultInterpolatedStringHandler7.AppendFormatted((Math.Abs(bitmap10.Width - bitmap13.Width) <= 1) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cja() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjA());
							defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
							defaultInterpolatedStringHandler7.AppendFormatted(px8.SameAs(px9) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjB());
							defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
							defaultInterpolatedStringHandler7.AppendFormatted(px9.SameAs(o) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cjb() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bXj());
							C(name11, defaultInterpolatedStringHandler7.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cjc());
							float num3 = new string[3]
							{
								_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe(),
								_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(),
								_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII()
							}.Sum((string n) => gfx.MeasureString(n, nameFont, PointF.Empty, sf).Width + 5f);
							int num4 = bitmap10.Width - bitmap14.Width;
							string name12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjD();
							string got5;
							if (!(Math.Abs((float)num4 - num3) <= 1f))
							{
								defaultInterpolatedStringHandler7 = new DefaultInterpolatedStringHandler(4, 2);
								defaultInterpolatedStringHandler7.AppendFormatted(num4);
								defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVB());
								defaultInterpolatedStringHandler7.AppendFormatted(num3.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo(), Inv));
								got5 = defaultInterpolatedStringHandler7.ToStringAndClear();
							}
							else
							{
								got5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
							}
							C(name12, got5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cjd());
						}
						defPal = HudPalette.For(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU());
						using Bitmap bitmap15 = Shot(Look(delegate(AgentSettings s)
						{
							s.OverlayLayoutStyle = 2;
						}));
						using Bitmap bitmap16 = Shot(Look(delegate(AgentSettings s)
						{
							s.OverlayLayoutStyle = 2;
						}), hot: false, narrow: true);
						using Bitmap bitmap17 = Shot(Look(delegate(AgentSettings s)
						{
							s.OverlayLayoutStyle = 2;
						}), hot: false, narrow: false, noSession: false, over: true);
						using Bitmap bitmap18 = Shot(Look(delegate(AgentSettings s)
						{
							s.OverlayLayoutStyle = 2;
							s.OverlayShowClock = true;
							s.OverlayShowSession = true;
						}));
						using Bitmap bitmap20 = Shot(Look(delegate(AgentSettings s)
						{
							s.OverlayLayoutStyle = 2;
							s.OverlayShowClock = true;
							s.OverlayShowSession = true;
						}), hot: false, narrow: false, noSession: true);
						using Bitmap bitmap19 = Shot(Look(delegate(AgentSettings s)
						{
							s.OverlayLayoutStyle = 2;
							s.OverlayShowClock = true;
						}));
						string name13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjE();
						string got6;
						if (bitmap15.Width != bitmap16.Width)
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler8 = new DefaultInterpolatedStringHandler(4, 2);
							defaultInterpolatedStringHandler8.AppendFormatted(bitmap15.Width);
							defaultInterpolatedStringHandler8.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVB());
							defaultInterpolatedStringHandler8.AppendFormatted(bitmap16.Width);
							got6 = defaultInterpolatedStringHandler8.ToStringAndClear();
						}
						else
						{
							got6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO();
						}
						C(name13, got6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cje());
						string name14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjF();
						string got7;
						if (bitmap15.Width != bitmap17.Width)
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler9 = new DefaultInterpolatedStringHandler(4, 2);
							defaultInterpolatedStringHandler9.AppendFormatted(bitmap15.Width);
							defaultInterpolatedStringHandler9.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVB());
							defaultInterpolatedStringHandler9.AppendFormatted(bitmap17.Width);
							got7 = defaultInterpolatedStringHandler9.ToStringAndClear();
						}
						else
						{
							got7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO();
						}
						C(name14, got7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cjf());
						Px px10 = new Px(bitmap15);
						(int, int, int, int) tuple10 = px10.Bounds(ValueInk);
						(int, int, int, int) tuple11 = px10.Bounds(FpsInk);
						string name15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjG();
						string got8;
						if (Math.Abs(tuple11.Item4 - tuple10.Item4) > 1)
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler10 = new DefaultInterpolatedStringHandler(4, 2);
							defaultInterpolatedStringHandler10.AppendFormatted(tuple11.Item4);
							defaultInterpolatedStringHandler10.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVB());
							defaultInterpolatedStringHandler10.AppendFormatted(tuple10.Item4);
							got8 = defaultInterpolatedStringHandler10.ToStringAndClear();
						}
						else
						{
							got8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cjg();
						}
						C(name15, got8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cjg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjH());
						(int, int, int, int) tuple12 = new Px(bitmap18).Bounds(AnyInk);
						string name16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cjh();
						string got9;
						if (Math.Abs(tuple12.Item2 - (bitmap18.Height - 1 - tuple12.Item4)) > 1)
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler11 = new DefaultInterpolatedStringHandler(4, 2);
							defaultInterpolatedStringHandler11.AppendFormatted(tuple12.Item2);
							defaultInterpolatedStringHandler11.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVB());
							defaultInterpolatedStringHandler11.AppendFormatted(bitmap18.Height - 1 - tuple12.Item4);
							got9 = defaultInterpolatedStringHandler11.ToStringAndClear();
						}
						else
						{
							got9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjI();
						}
						C(name16, got9, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cji());
						string name17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjJ();
						string got10;
						if (bitmap19.Width >= bitmap20.Width || bitmap20.Width >= bitmap18.Width)
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler12 = new DefaultInterpolatedStringHandler(2, 3);
							defaultInterpolatedStringHandler12.AppendFormatted(bitmap19.Width);
							defaultInterpolatedStringHandler12.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
							defaultInterpolatedStringHandler12.AppendFormatted(bitmap20.Width);
							defaultInterpolatedStringHandler12.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
							defaultInterpolatedStringHandler12.AppendFormatted(bitmap18.Width);
							got10 = defaultInterpolatedStringHandler12.ToStringAndClear();
						}
						else
						{
							got10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cjj();
						}
						C(name17, got10, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cjj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjK());
					}
					finally
					{
						if (sf != null)
						{
							((IDisposable)sf).Dispose();
						}
					}
				}
				finally
				{
					if (nameFont != null)
					{
						((IDisposable)nameFont).Dispose();
					}
				}
			}
			finally
			{
				if (gfx != null)
				{
					((IDisposable)gfx).Dispose();
				}
			}
		}
		static bool AnyInk((int A, int R, int G, int B) c)
		{
			if (c.A >= 200)
			{
				return Math.Max(c.R, Math.Max(c.G, c.B)) >= 120;
			}
			return false;
		}
		static int Block(int items, bool names)
		{
			if (!names)
			{
				return 23 * items + 5 * (items - 1);
			}
			return 23 * (1 + items) + 5 * items;
		}
		static bool BrightInk((int A, int R, int G, int B) c)
		{
			if (c.A >= 200)
			{
				return Math.Max(c.R, Math.Max(c.G, c.B)) >= 150;
			}
			return false;
		}
		static int Col(bool names, int[] groups)
		{
			return groups.Sum((int g) => Block(g, names)) + (groups.Length - 1) * (names ? 5 : 9);
		}
		static bool DarkSolid((int A, int R, int G, int B) c)
		{
			if (c.A >= 120)
			{
				return Math.Max(c.R, Math.Max(c.G, c.B)) <= 40;
			}
			return false;
		}
		bool FpsInk((int A, int R, int G, int B) c)
		{
			return Same(defPal.FpsGood, c);
		}
		static string H(Bitmap bmp10)
		{
			if (new Px(bmp10).Count(DarkSolid) <= 0)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CjT();
		}
		static bool IsAlarm((int A, int R, int G, int B) c)
		{
			if (c.A == 255 && Math.Abs(c.R - 255) <= 6 && Math.Abs(c.G - 90) <= 12)
			{
				return Math.Abs(c.B - 82) <= 12;
			}
			return false;
		}
		static string R(Bitmap bmp10)
		{
			if (new Px(bmp10).Count(IsAlarm) <= 0)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWa();
		}
		static bool Same(Color want, (int A, int R, int G, int B) c)
		{
			if (c.A >= 200 && Math.Abs(c.R - want.R) <= 6 && Math.Abs(c.G - want.G) <= 6)
			{
				return Math.Abs(c.B - want.B) <= 6;
			}
			return false;
		}
		bool ValueInk((int A, int R, int G, int B) c)
		{
			return Same(defPal.Value, c);
		}
	}

	private static AgentSettings Also(this AgentSettings s, Action<AgentSettings> tweak)
	{
		tweak(s);
		return s;
	}
}
