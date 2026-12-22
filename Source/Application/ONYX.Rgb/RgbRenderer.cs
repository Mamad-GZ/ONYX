using System;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public static class RgbRenderer
{
	public const int SmoothMaxSamples = 8;

	public const int SmoothRefFps = 60;

	[ThreadStatic]
	private static RgbF[]? _acc;

	[ThreadStatic]
	private static RgbF[]? _tmp;

	public static void Render(RgbScene scene, IRgbDevice device, ReadOnlySpan<RgbLedPoint> points, double t, bool premiumAllowed, Rgb8[] buffer)
	{
		Render(scene, points, t, premiumAllowed, buffer, snapshot: false);
	}

	public static void RenderSnapshot(RgbScene scene, IRgbDevice device, ReadOnlySpan<RgbLedPoint> points, bool premiumAllowed, Rgb8[] buffer)
	{
		Render(scene, points, 3.1, premiumAllowed, buffer, snapshot: true);
	}

	public static void Render(RgbScene scene, ReadOnlySpan<RgbLedPoint> points, double t, bool premiumAllowed, Span<Rgb8> buffer, bool snapshot)
	{
		if (buffer.Length < points.Length)
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ln(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lO());
		}
		RgbF[] array = Scratch(ref _acc, points.Length);
		RenderLinear(scene, points, t, premiumAllowed, array, snapshot);
		for (int i = 0; i < points.Length; i++)
		{
			buffer[i] = HardwareColour(scene, in points[i], in array[i], premiumAllowed);
		}
	}

	public static void RenderDesign(RgbScene scene, ReadOnlySpan<RgbLedPoint> points, double t, bool premiumAllowed, Span<Rgb8> buffer, bool snapshot)
	{
		if (buffer.Length < points.Length)
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ln(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lO());
		}
		RgbF[] array = Scratch(ref _acc, points.Length);
		RenderLinear(scene, points, t, premiumAllowed, array, snapshot);
		for (int i = 0; i < points.Length; i++)
		{
			buffer[i] = array[i].ToRgb8();
		}
	}

	public static void RenderSmooth(RgbScene scene, ReadOnlySpan<RgbLedPoint> points, double t, int fps, bool premiumAllowed, Span<Rgb8> buffer)
	{
		if (buffer.Length < points.Length)
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ln(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lO());
		}
		int num = SmoothSamples(fps);
		if (num <= 1)
		{
			Render(scene, points, t, premiumAllowed, buffer, snapshot: false);
			return;
		}
		RgbF[] array = Scratch(ref _acc, points.Length);
		RgbF[] array2 = Scratch(ref _tmp, points.Length);
		Array.Clear(array, 0, points.Length);
		double num2 = 1.0 / (double)fps;
		for (int i = 0; i < num; i++)
		{
			RenderLinear(scene, points, t + num2 * (((double)i + 0.5) / (double)num - 0.5), premiumAllowed, array2, snapshot: false);
			for (int j = 0; j < points.Length; j++)
			{
				RgbF rgbF = array[j];
				RgbF rgbF2 = array2[j];
				array[j] = new RgbF(rgbF.R + rgbF2.R, rgbF.G + rgbF2.G, rgbF.B + rgbF2.B);
			}
		}
		for (int k = 0; k < points.Length; k++)
		{
			RgbF rgbF3 = array[k];
			ref Rgb8 reference = ref buffer[k];
			ref readonly RgbLedPoint point = ref points[k];
			RgbF colour = new RgbF(rgbF3.R / (double)num, rgbF3.G / (double)num, rgbF3.B / (double)num);
			reference = HardwareColour(scene, in point, in colour, premiumAllowed);
		}
	}

	private static Rgb8 HardwareColour(RgbScene scene, in RgbLedPoint point, in RgbF colour, bool premiumAllowed)
	{
		if (point.PreserveFreeWaveHue && (object)scene.Power == null && scene.LookFor(point.Group).Fx == FreeFx.Wave && (!premiumAllowed || (object)scene.PremDef(scene.PremActive) == null || !scene.PremOn(point.Group)))
		{
			return RgbFxMath.ToLedPreserveHue(in colour);
		}
		return RgbFxMath.ToLed(in colour);
	}

	public static int SmoothSamples(int fps)
	{
		if (fps > 0)
		{
			return Math.Clamp((60 + fps - 1) / fps, 1, 8);
		}
		return 1;
	}

	private static RgbF[] Scratch(ref RgbF[]? field, int n)
	{
		if (field == null || field.Length < n)
		{
			field = new RgbF[Math.Max(n, 64)];
		}
		return field;
	}

	private static void RenderLinear(RgbScene scene, ReadOnlySpan<RgbLedPoint> points, double t, bool premiumAllowed, Span<RgbF> into, bool snapshot)
	{
		RgbF off = RgbEffects.OffBlack;
		string id = (premiumAllowed ? scene.PremActive : null);
		PremiumDef premiumDef = scene.PremDef(id);
		int speed = 50;
		FxDir dir = FxDir.None;
		PremStyle style = PremStyle.Default;
		if ((object)premiumDef != null)
		{
			if (scene.PremCfg.TryGetValue(premiumDef.Id, out var value))
			{
				speed = value.Speed;
				dir = value.Dir;
				style = value.Style;
			}
			else
			{
				dir = premiumDef.DefaultDir;
			}
		}
		double t2 = (double)scene.PremBright / 100.0;
		bool flag = premiumDef?.RamSynced(style) ?? false;
		RgbAudio au = (snapshot ? RgbAudio.Silent : RgbAudioFeed.Current);
		RgbCustomFx rgbCustomFx = (((object)premiumDef != null) ? scene.MineBy(premiumDef.Id) : null);
		RgbPowerTrans rgbPowerTrans = (snapshot ? null : scene.Power);
		double p = rgbPowerTrans?.Progress(t) ?? 1.0;
		RgbStrimerSettings rgbStrimerSettings = RgbStrimerSettings.From(scene);
		for (int i = 0; i < points.Length; i++)
		{
			RgbLedPoint p2 = points[i];
			if (!p2.Enabled || !scene.GroupOn(p2.Group))
			{
				into[i] = off;
				continue;
			}
			RgbFxPoint l = ((flag && p2.Group == RgbGroup.Ram) ? RgbLedMap.RamShared(in p2) : p2.Fx);
			if ((object)premiumDef != null && scene.PremOn(p2.Group))
			{
				ref RgbF reference = ref into[i];
				RgbF b = RgbEffects.Premium(premiumDef, speed, dir, style, in l, t, in off, in au, rgbCustomFx?.BandFor(p2.Group) ?? RgbBand.All);
				reference = RgbFxMath.Mix(in off, in b, t2);
			}
			else
			{
				RgbLook rgbLook = scene.LookFor(p2.Group);
				if (rgbLook.Fx == FreeFx.Wave)
				{
					double? freeWaveU = p2.FreeWaveU;
					if (freeWaveU.HasValue)
					{
						double valueOrDefault = freeWaveU.GetValueOrDefault();
						l = l with
						{
							U = valueOrDefault
						};
					}
				}
				into[i] = (snapshot ? RgbEffects.FreeSnapshot(rgbLook, in l, t, in off) : RgbEffects.Free(rgbLook, in l, t, in off, in au));
			}
			if ((object)rgbPowerTrans != null)
			{
				ref RgbF reference2 = ref into[i];
				RgbPowerFx kind = rgbPowerTrans.Kind;
				RgbFxPoint l2 = p2.Fx;
				reference2 = RgbPower.Apply(kind, in l2, p, in into[i], rgbPowerTrans.On, in off);
			}
			if (p2.StrimerRow >= 0)
			{
				into[i] = RgbFxMath.Mix(in off, in into[i], rgbStrimerSettings.Gain(p2.U, p2.StrimerRow, t));
			}
		}
	}

	public static RgbOutput Compose(RgbDevicePlan plan, RgbScene scene, ReadOnlySpan<RgbLedPoint> points, double t, bool premiumAllowed, Rgb8[] scratch, RgbOutput? previous, long revision)
	{
		premiumAllowed &= !plan.SuppressPremium;
		switch (plan.Kind)
		{
		case RgbOutputKind.Off:
			if (previous == null || previous.Kind != 0 || previous.Revision != revision)
			{
				return new RgbOutput
				{
					Kind = RgbOutputKind.Off,
					Revision = revision
				};
			}
			return previous;
		case RgbOutputKind.Hw:
			if (previous == null || previous.Kind != RgbOutputKind.Hw || previous.Revision != revision || !previous.Hw.AsSpan().SequenceEqual(plan.Hw))
			{
				return new RgbOutput
				{
					Kind = RgbOutputKind.Hw,
					Hw = plan.Hw,
					Revision = revision,
					Strimer = RgbStrimerSettings.From(scene)
				};
			}
			return previous;
		default:
		{
			int length = points.Length;
			bool flag = plan.Fps > 0;
			if (flag && !plan.Snapshot && scene.Smooth)
			{
				RenderSmooth(scene, points, t, plan.Fps, premiumAllowed, scratch.AsSpan(0, length));
			}
			else
			{
				Render(scene, points, plan.Snapshot ? 3.1 : t, premiumAllowed, scratch.AsSpan(0, length), plan.Snapshot);
			}
			if (!plan.RefreshUnchanged && previous != null && previous.Kind == RgbOutputKind.Frame && previous.Revision == revision && previous.Streaming == flag && previous.Frame.Length == length && previous.Frame.AsSpan().SequenceEqual(scratch.AsSpan(0, length)))
			{
				return previous;
			}
			return new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Frame = scratch.AsSpan(0, length).ToArray(),
				Streaming = flag,
				Revision = revision,
				Prem = (plan.Premium ? PremIntentOf(scene, premiumAllowed) : null),
				Strimer = RgbStrimerSettings.From(scene)
			};
		}
		}
	}

	public static RgbPremIntent? PremIntentOf(RgbScene scene, bool premiumAllowed)
	{
		PremiumDef premiumDef = (premiumAllowed ? scene.PremDef(scene.PremActive) : null);
		if ((object)premiumDef == null)
		{
			return null;
		}
		RgbPremCfg value;
		RgbPremCfg rgbPremCfg = (scene.PremCfg.TryGetValue(premiumDef.Id, out value) ? value : new RgbPremCfg(50, premiumDef.DefaultDir));
		Rgb8[] array = new Rgb8[premiumDef.PaletteHex.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = RgbFxMath.H2R(premiumDef.PaletteHex[i]).ToRgb8();
		}
		return new RgbPremIntent(premiumDef.Id, premiumDef.MotionFor(rgbPremCfg.Style), array, rgbPremCfg.Speed, rgbPremCfg.Dir, rgbPremCfg.Style, scene.PremBright)
		{
			Def = premiumDef
		};
	}
}
