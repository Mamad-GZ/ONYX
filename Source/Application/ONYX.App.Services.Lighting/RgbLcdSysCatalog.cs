using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Models;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public static class RgbLcdSysCatalog
{
	public sealed record Item(string Key, string Label, Func<LcdSensors, string?> Value)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRG());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.El());
			builder.Append((object?)Key);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwm());
			builder.Append((object?)Label);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cl());
			builder.Append(Value);
			return true;
		}
	}

	public sealed record FrameSpec(string Key, string Label, string Unit, Func<LcdSensors, float?> Num, float Max, int Decimals)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRg());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.El());
			builder.Append((object?)Key);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwm());
			builder.Append((object?)Label);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cL());
			builder.Append((object?)Unit);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRH());
			builder.Append(Num);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsd());
			builder.Append(Max.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRh());
			builder.Append(Decimals.ToString());
			return true;
		}
	}

	public sealed record Shown(string Label, string Text, string Unit, float? Num, float? Frac)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRI());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyx());
			builder.Append((object?)Label);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoW());
			builder.Append((object?)Text);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cL());
			builder.Append((object?)Unit);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRH());
			builder.Append(Num.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRi());
			builder.Append(Frac.ToString());
			return true;
		}
	}

	private sealed record Lc3Spec(string Key, string Label, Func<LcdSensors, float?> Num, float Max, int Decimals)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRJ());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.El());
			builder.Append((object?)Key);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwm());
			builder.Append((object?)Label);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRH());
			builder.Append(Num);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsd());
			builder.Append(Max.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRh());
			builder.Append(Decimals.ToString());
			return true;
		}
	}

	public static readonly IReadOnlyList<Item> Items = new Item[11]
	{
		new Item(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXH(), (LcdSensors s) => F(s.CpuTemp, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRj())),
		new Item(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXI(), (LcdSensors s) => F(s.CpuLoad, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR())),
		new Item(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXJ(), (LcdSensors s) => F(s.CpuClockMhz / 1000f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRK())),
		new Item(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXK(), (LcdSensors s) => F(s.CpuPowerW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC())),
		new Item(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXk(), (LcdSensors s) => F(s.GpuTemp, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRj())),
		new Item(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Su(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXL(), (LcdSensors s) => F(s.GpuHotspot, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRj())),
		new Item(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXM(), (LcdSensors s) => F(s.GpuLoad, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR())),
		new Item(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXN(), (LcdSensors s) => F(s.GpuClockMhz / 1000f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRK())),
		new Item(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVx(), (LcdSensors s) => F(s.GpuPowerW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC())),
		new Item(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXo(), (LcdSensors s) => F(s.GpuFanRpm, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRk())),
		new Item(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXP(), (LcdSensors s) => (s.RamTotalGb > 0f) ? F(s.RamUsedGb * 100f / s.RamTotalGb, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nf())
	};

	public static readonly IReadOnlyList<FrameSpec> Frames = new FrameSpec[11]
	{
		new FrameSpec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl(), (LcdSensors s) => s.CpuTemp, 100f, 0),
		new FrameSpec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR(), (LcdSensors s) => s.CpuLoad, 100f, 0),
		new FrameSpec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXR(), (LcdSensors s) => s.CpuClockMhz / 1000f, 6f, 2),
		new FrameSpec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC(), (LcdSensors s) => s.CpuPowerW, 250f, 0),
		new FrameSpec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl(), (LcdSensors s) => s.GpuTemp, 100f, 0),
		new FrameSpec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Su(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl(), (LcdSensors s) => s.GpuHotspot, 110f, 0),
		new FrameSpec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR(), (LcdSensors s) => s.GpuLoad, 100f, 0),
		new FrameSpec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXR(), (LcdSensors s) => s.GpuClockMhz / 1000f, 3.2f, 2),
		new FrameSpec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC(), (LcdSensors s) => s.GpuPowerW, 450f, 0),
		new FrameSpec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXV(), (LcdSensors s) => s.GpuFanRpm, 3500f, 0),
		new FrameSpec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR(), delegate(LcdSensors s)
		{
			if (s.RamTotalGb > 0f)
			{
				float? ramUsedGb2 = s.RamUsedGb;
				if (ramUsedGb2.HasValue)
				{
					return ramUsedGb2.GetValueOrDefault() * 100f / s.RamTotalGb;
				}
			}
			return (float?)null;
		}, 100f, 0)
	};

	public static readonly string[] Defaults = new string[4]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SU(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXh(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXl()
	};

	private static readonly IReadOnlyList<Lc3Spec> Lc3Items = new Lc3Spec[11]
	{
		new Lc3Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXv(), (LcdSensors s) => s.CpuTemp, 200f, 1),
		new Lc3Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXW(), (LcdSensors s) => s.CpuLoad, 100f, 0),
		new Lc3Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXw(), (LcdSensors s) => s.CpuClockMhz, 99999f, 0),
		new Lc3Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXX(), (LcdSensors s) => s.CpuPowerW, 99999f, 0),
		new Lc3Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXx(), (LcdSensors s) => s.GpuTemp, 200f, 1),
		new Lc3Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Su(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXY(), (LcdSensors s) => s.GpuHotspot, 200f, 1),
		new Lc3Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXy(), (LcdSensors s) => s.GpuLoad, 100f, 0),
		new Lc3Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXZ(), (LcdSensors s) => s.GpuClockMhz, 99999f, 0),
		new Lc3Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXz(), (LcdSensors s) => s.GpuPowerW, 99999f, 0),
		new Lc3Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExA(), (LcdSensors s) => s.GpuFanRpm, 99999f, 0),
		new Lc3Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exa(), delegate(LcdSensors s)
		{
			if (s.RamTotalGb > 0f && float.IsFinite(s.RamTotalGb))
			{
				float? ramUsedGb = s.RamUsedGb;
				if (ramUsedGb.HasValue)
				{
					float valueOrDefault = ramUsedGb.GetValueOrDefault();
					if (float.IsFinite(valueOrDefault) && valueOrDefault >= 0f && valueOrDefault <= s.RamTotalGb)
					{
						return valueOrDefault / s.RamTotalGb * 100f;
					}
				}
			}
			return (float?)null;
		}, 100f, 0)
	};

	private static string F(float? v, string fmt, string unit)
	{
		if (v.HasValue)
		{
			float valueOrDefault = v.GetValueOrDefault();
			if (!float.IsNaN(valueOrDefault))
			{
				return valueOrDefault.ToString(fmt, CultureInfo.InvariantCulture) + unit;
			}
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nf();
	}

	public static Item? ByKey(string? k)
	{
		string j = k;
		return Items.FirstOrDefault((Item i) => i.Key == j);
	}

	public static RgbLcdSysSettings Clean(RgbLcdSysSettings? s)
	{
		RgbLcdSysSettings s2 = s;
		RgbLcdSysSettings obj = new RgbLcdSysSettings
		{
			On = (s2?.On ?? false)
		};
		RgbLcdSysSettings rgbLcdSysSettings = s2;
		obj.Theme = ((rgbLcdSysSettings == null || rgbLcdSysSettings.Theme != 0) ? 1 : 0);
		obj.Count = Math.Clamp(s2?.Count ?? 1, 1, 4);
		obj.Items = Enumerable.Range(0, 4).Select(delegate(int i)
		{
			List<string> list = s2?.Items;
			return (list != null && i < list.Count && (object)ByKey(list[i]) != null) ? list[i] : Defaults[i];
		}).ToList();
		return obj;
	}

	public static List<RgbLcdSysItemDto> Build(RgbLcdSysSettings cfg, LcdSensors s)
	{
		return (from k in cfg.Items.Take(cfg.Count)
			select ByKey(k) into i
			select new RgbLcdSysItemDto
			{
				Label = i.Label,
				Value = (i.Value(s) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nf())
			}).ToList();
	}

	public static RgbLcdSysSettings CleanLc3(RgbLcdSysSettings? s)
	{
		RgbLcdSysSettings rgbLcdSysSettings = Clean(s);
		rgbLcdSysSettings.Count = 1;
		rgbLcdSysSettings.Theme = 0;
		return rgbLcdSysSettings;
	}

	public static List<RgbLcdSysItemDto> BuildLc3(RgbLcdSysSettings cfg, LcdSensors sensors)
	{
		RgbLcdSysSettings clean = CleanLc3(cfg);
		Lc3Spec lc3Spec = Lc3Items.First((Lc3Spec i) => i.Key == clean.Items[0]);
		string value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nf();
		float? num = lc3Spec.Num(sensors);
		if (num.HasValue)
		{
			float valueOrDefault = num.GetValueOrDefault();
			if (float.IsFinite(valueOrDefault) && valueOrDefault >= 0f && valueOrDefault <= lc3Spec.Max)
			{
				string text = valueOrDefault.ToString((lc3Spec.Decimals == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo(), CultureInfo.InvariantCulture);
				if (text.Length <= 5)
				{
					value = text;
				}
			}
		}
		return new List<RgbLcdSysItemDto>
		{
			new RgbLcdSysItemDto
			{
				Label = lc3Spec.Label,
				Value = value
			}
		};
	}

	public static List<Shown> BuildShown(RgbLcdSysSettings cfg, LcdSensors s)
	{
		return (from k in cfg.Items.Take(cfg.Count)
			select Frames.First((FrameSpec f) => f.Key == k)).Select(delegate(FrameSpec f)
		{
			float? num = f.Num(s);
			float? num2;
			if (num.HasValue)
			{
				float valueOrDefault = num.GetValueOrDefault();
				if (!float.IsNaN(valueOrDefault) && !float.IsInfinity(valueOrDefault))
				{
					num2 = valueOrDefault;
					goto IL_0049;
				}
			}
			num2 = null;
			goto IL_0049;
			IL_0049:
			float? num3 = num2;
			string label = f.Label;
			string text = LcdFrameRenderer.Num(num3, f.Decimals);
			string unit = f.Unit;
			float? num4 = num3;
			float? frac;
			if (num3.HasValue)
			{
				float valueOrDefault2 = num3.GetValueOrDefault();
				frac = Math.Clamp(valueOrDefault2 / f.Max, 0f, 1f);
			}
			else
			{
				frac = null;
			}
			return new Shown(label, text, unit, num4, frac);
		}).ToList();
	}
}
