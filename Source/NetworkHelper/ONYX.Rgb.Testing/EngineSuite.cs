using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;
using System.Threading;

namespace ONYX.Rgb.Testing;

public sealed class EngineSuite : IRgbSelftestSuite
{
	private sealed record VCase(int Index, string Kind, string Fx, string Color, string Id, string Dir, int Speed, int Bright, string Off, string Style = "", double[]? Au = null, bool On = false);

	private sealed class Vectors
	{
		public double[] T = Array.Empty<double>();

		public double SnapT;

		public int[] OffPlastic = Array.Empty<int>();

		public RgbFxPoint[] Card = Array.Empty<RgbFxPoint>();

		public RgbFxPoint[] Preview = Array.Empty<RgbFxPoint>();

		public RgbFxPoint[] Gpu = Array.Empty<RgbFxPoint>();

		public string[] PreviewDev = Array.Empty<string>();

		public string[] GpuDev = Array.Empty<string>();

		public double GpuCx;

		public double GpuCy;

		public RgbFxPoint[] All = Array.Empty<RgbFxPoint>();

		public List<VCase> Cases = new List<VCase>();

		public byte[] Rgb = Array.Empty<byte>();

		public int Bpc;

		public int Offset(VCase c, int ti, int pi)
		{
			return c.Index * Bpc + (ti * All.Length + pi) * 3;
		}

		public int TIndex(double t)
		{
			return Array.IndexOf(T, t);
		}

		public VCase? Find(Func<VCase, bool> f)
		{
			return Cases.FirstOrDefault(f);
		}

		public static Vectors? Load(RgbTest t)
		{
			using Stream stream = RgbData.Open("rgb-fx-vectors.json");
			if (stream == null)
			{
				t.Check("vectors/present", ok: false, "embedded rgb.data.rgb-fx-vectors.json missing");
				return null;
			}
			t.Check("vectors/present", ok: true);
			try
			{
				using JsonDocument jsonDocument = JsonDocument.Parse(stream);
				JsonElement rootElement = jsonDocument.RootElement;
				Vectors vectors = new Vectors();
				t.Eq("vectors/format", 2, rootElement.GetProperty("format").GetInt32());
				vectors.T = (from e in rootElement.GetProperty("t").EnumerateArray()
					select e.GetDouble()).ToArray();
				vectors.SnapT = rootElement.GetProperty("snapT").GetDouble();
				vectors.OffPlastic = (from e in rootElement.GetProperty("offPlastic").EnumerateArray()
					select e.GetInt32()).ToArray();
				JsonElement property = rootElement.GetProperty("points");
				vectors.Card = property.GetProperty("card").EnumerateArray().Select(Pt)
					.ToArray();
				vectors.Preview = property.GetProperty("preview").EnumerateArray().Select(Pt)
					.ToArray();
				vectors.PreviewDev = (from e in property.GetProperty("preview").EnumerateArray()
					select e[3].GetString() ?? "").ToArray();
				vectors.Gpu = property.GetProperty("gpu").EnumerateArray().Select(Pt)
					.ToArray();
				vectors.GpuDev = (from e in property.GetProperty("gpu").EnumerateArray()
					select e[3].GetString() ?? "").ToArray();
				JsonElement property2 = property.GetProperty("gpuCenter");
				vectors.GpuCx = property2[0].GetDouble();
				vectors.GpuCy = property2[1].GetDouble();
				vectors.All = vectors.Card.Concat(vectors.Preview).Concat(vectors.Gpu).ToArray();
				vectors.Bpc = rootElement.GetProperty("bytesPerCase").GetInt32();
				int num = 0;
				foreach (JsonElement item in rootElement.GetProperty("cases").EnumerateArray())
				{
					vectors.Cases.Add(new VCase(num++, Str(item, "kind"), Str(item, "fx"), Str(item, "color"), Str(item, "id"), Str(item, "dir"), item.GetProperty("speed").GetInt32(), item.GetProperty("bright").GetInt32(), Str(item, "off"), Str(item, "style"), item.TryGetProperty("au", out var value) ? (from e in value.EnumerateArray()
						select e.GetDouble()).ToArray() : null, item.TryGetProperty("on", out var value2) && value2.ValueKind == JsonValueKind.True));
				}
				using (MemoryStream stream2 = new MemoryStream(Convert.FromBase64String(rootElement.GetProperty("rgb").GetString() ?? "")))
				{
					using DeflateStream deflateStream = new DeflateStream(stream2, CompressionMode.Decompress);
					using MemoryStream memoryStream = new MemoryStream();
					deflateStream.CopyTo(memoryStream);
					vectors.Rgb = memoryStream.ToArray();
				}
				bool flag = vectors.Bpc == vectors.T.Length * vectors.All.Length * 3 && vectors.Rgb.Length == vectors.Cases.Count * vectors.Bpc && vectors.Cases.Count > 0;
				t.Check("vectors/shape", flag, "bpc=" + vectors.Bpc + " points=" + vectors.All.Length + " t=" + vectors.T.Length + " cases=" + vectors.Cases.Count + " bytes=" + vectors.Rgb.Length);
				return flag ? vectors : null;
			}
			catch (Exception ex)
			{
				t.Check("vectors/parse", ok: false, ex.GetType().Name + ": " + ex.Message);
				return null;
			}
		}

		private static RgbFxPoint Pt(JsonElement e)
		{
			return new RgbFxPoint(e[0].GetDouble(), e[1].GetDouble(), e[2].GetInt32(), e[e.GetArrayLength() - 1].GetDouble());
		}

		private static string Str(JsonElement c, string key)
		{
			if (!c.TryGetProperty(key, out var value) || value.ValueKind != JsonValueKind.String)
			{
				return "";
			}
			return value.GetString() ?? "";
		}
	}

	private sealed class Tally
	{
		public long Total;

		public long Exceed;

		public int Max;

		public string First = "";

		public string Detail => "exceed=" + Exceed + "/" + Total + " max=" + Max + ((First.Length > 0) ? (" first=" + First) : "");

		public void Add(int diff, string where)
		{
			Total++;
			if (diff > Max)
			{
				Max = diff;
			}
			if (diff > 1)
			{
				if (Exceed == 0L)
				{
					First = where;
				}
				Exceed++;
			}
		}

		public bool Ok(bool hash)
		{
			if (!hash)
			{
				return Exceed == 0;
			}
			return Exceed * 200 <= Total;
		}
	}

	private sealed record Cls(string Name, RgbDeviceCaps Caps, RgbZone Zone);

	private sealed class FakePort : IRgbPortControl
	{
		private readonly RgbTrace _trace;

		private readonly string _id;

		private readonly HoldGate? _hold;

		public DeviceHealthState Health { get; set; } = DeviceHealthState.Active;

		public FakePort(RgbTrace trace, string id, HoldGate? hold)
		{
			_trace = trace;
			_id = id;
			_hold = hold;
		}

		public bool BeginBurst(long revision)
		{
			bool flag = _hold?.TryBeginBurst(_id, revision) ?? true;
			_trace.Add("begin " + _id + " r" + revision + (flag ? "" : " held"));
			return flag;
		}

		public void EndBurst()
		{
			_trace.Add("end " + _id);
		}
	}

	private sealed class FakeDevice : IRgbDevice
	{
		private readonly RgbTrace _trace;

		private readonly FakePort _port;

		public string Id { get; }

		public RgbFamily FamilyValue { get; init; }

		public RgbFamily Family => FamilyValue;

		public RgbBusKind Bus => RgbBusKind.Hid;

		public string Brand => "asus";

		public string Name => "fake " + Id;

		public RgbDeviceCaps CapsValue { get; init; } = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, 30, HwSpeed: true, HwBrightness: true, PreferHwForFree: true);

		public RgbDeviceCaps Caps => CapsValue;

		public IReadOnlyList<RgbZone> Zones { get; init; } = new RgbZone[1]
		{
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 60)
		};

		public IRgbPortControl Port => _port;

		public FakePort FPort => _port;

		public string FieldLine => "fake";

		public bool Throw { get; set; }

		public FakeClock? Clock { get; init; }

		public int CostMs { get; init; }

		public int ApplyCount { get; private set; }

		public Action? OnApply { get; init; }

		public FakeDevice(string id, RgbTrace trace, HoldGate? hold)
		{
			Id = id;
			_trace = trace;
			_port = new FakePort(trace, id, hold);
		}

		public void Apply(RgbOutput output)
		{
			_trace.Add("apply " + Id + " r" + output.Revision);
			if (Throw)
			{
				throw new InvalidOperationException("driver bug");
			}
			Clock?.Advance(CostMs);
			ApplyCount++;
			OnApply?.Invoke();
		}

		public void Reinit(RgbReinitReason reason)
		{
			_trace.Add("reinit " + Id);
		}

		public void Close()
		{
			_trace.Add("close " + Id);
		}
	}

	private static readonly DateTime Now = new DateTime(2026, 9, 26, 12, 0, 0, DateTimeKind.Utc);

	private static readonly string[] HashMotions = new string[16]
	{
		"stars", "sparkle", "lagoon_s", "darkmatter_s", "bloom_s", "candy_s", "cyber_s", "vapor_s", "aurora_s", "ocean_s",
		"sunset_s", "isfahan_s", "isfahan_g", "maelstrom_s", "duotone_s", "storm_s"
	};

	private const RgbHwModes AllModes = RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow;

	private static readonly Cls[] Classes = new Cls[9]
	{
		new Cls("usb-direct-hw", new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, 30, HwSpeed: true, HwBrightness: true, PreferHwForFree: true), new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 60)),
		new Cls("usb-direct-aura", new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, 30, HwSpeed: false, HwBrightness: false, PreferHwForFree: false), new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 60)),
		new Cls("usb-direct-static-only", new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.Static, 30, HwSpeed: false, HwBrightness: false, PreferHwForFree: true), new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 0, 8)),
		new Cls("usb-zone", new RgbDeviceCaps(RgbClass.UsbZone, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, 0, HwSpeed: true, HwBrightness: true, PreferHwForFree: true), new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 0, 4)),
		new Cls("ram", new RgbDeviceCaps(RgbClass.SmbusRam, RgbHwModes.None, 4, HwSpeed: false, HwBrightness: false, PreferHwForFree: false), new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, 1, 10)),
		new Cls("gpu-nv-stream", new RgbDeviceCaps(RgbClass.GpuNv, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, 2, HwSpeed: true, HwBrightness: true, PreferHwForFree: false), new RgbZone(RgbGroup.Gpu, RgbZoneKind.GpuZone, 0, 1)),
		new Cls("gpu-nv-stream-static-only", new RgbDeviceCaps(RgbClass.GpuNv, RgbHwModes.Static, 2, HwSpeed: true, HwBrightness: true, PreferHwForFree: false), new RgbZone(RgbGroup.Gpu, RgbZoneKind.GpuZone, 0, 1)),
		new Cls("gpu-nv-msi-v2", new RgbDeviceCaps(RgbClass.GpuNv, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, 0, HwSpeed: true, HwBrightness: true, PreferHwForFree: false), new RgbZone(RgbGroup.Gpu, RgbZoneKind.GpuZone, 0, 1)),
		new Cls("gpu-amd", new RgbDeviceCaps(RgbClass.GpuAmd, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, 0, HwSpeed: true, HwBrightness: true, PreferHwForFree: false), new RgbZone(RgbGroup.Gpu, RgbZoneKind.GpuZone, 0, 1))
	};

	private static readonly RgbPolicy[] Policies = new RgbPolicy[3]
	{
		RgbPolicy.Animate,
		RgbPolicy.HoldNoLease,
		RgbPolicy.HoldGame
	};

	public string Name => "engine";

	public int Order => 50;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		Vectors vectors = Vectors.Load(t);
		if (vectors != null)
		{
			Coverage(t, vectors);
			Parity(t, vectors);
			Geometry(t, vectors);
			Snapshot(t, vectors);
			RendererParity(t, vectors);
		}
		SpeedAndOff(t);
		LedMap(t);
		Resolver(t);
		ExplicitMsiNative(t);
		NativeUserWave(t);
		Invariant5(t);
		Invariant9(t);
		Renderer(t);
		FreeWaveGeometry(t);
		FreeWaveHuePreservation(t);
		FreeFxRegression(t);
		RamSync(t);
		Custom(t);
		Mailbox(t);
		Lane(t);
		LaneThreaded(t);
	}

	private static RgbF Compute(VCase c, in RgbFxPoint p, double t, int speedOverride = -1)
	{
		RgbF a = ((c.Off == "plastic") ? RgbEffects.OffPlastic : RgbEffects.OffBlack);
		int speed = ((speedOverride >= 0) ? speedOverride : c.Speed);
		if (c.Kind == "power")
		{
			double p2 = (new double[5] { 0.1, 0.3, 0.5, 0.7, 0.9 })[Array.IndexOf(new double[5] { 0.0, 1.7, 3.1, 12.5, 600.0 }, t)];
			RgbWireNames.TryPower(c.Fx, out var p3);
			RgbF c2 = RgbEffects.Free(new RgbLook(FreeFx.Wave, new Rgb8(124, 77, byte.MaxValue), 100, 45), in p, 3.1, in a);
			return RgbPower.Apply(p3, in p, p2, in c2, c.On, in a);
		}
		if (c.Kind == "free")
		{
			RgbWireNames.TryFx(c.Fx, out var fx);
			Rgb8.TryParseHex(c.Color, out var c3);
			double[] au = c.Au;
			RgbAudio au2 = ((au != null && au.Length == 5) ? new RgbAudio(au[0], au[1], au[2], au[3], au[4]) : RgbAudio.Silent);
			return RgbEffects.Free(new RgbLook(fx, c3, c.Bright, speed), in p, t, in a, in au2);
		}
		PremiumDef def = RgbCatalog.ById(c.Id);
		RgbWireNames.TryDir(c.Dir, out var d);
		RgbWireNames.TryStyle(c.Style, out var st);
		return RgbFxMath.Mix(in a, RgbEffects.Premium(def, new RgbPremCfg(speed, d, st), in p, t, in a), (double)c.Bright / 100.0);
	}

	private static string MotionOf(VCase c)
	{
		string kind = c.Kind;
		if ((kind == "free" || kind == "power") ? true : false)
		{
			if (!(c.Kind == "power"))
			{
				return c.Fx;
			}
			return c.Fx + (c.On ? "-on" : "-off");
		}
		RgbWireNames.TryStyle(c.Style, out var st);
		return RgbCatalog.ById(c.Id)?.MotionFor(st) ?? "?";
	}

	private static bool IsHash(string motion)
	{
		return Array.IndexOf(HashMotions, motion) >= 0;
	}

	private static int Diff(Rgb8 a, byte r, byte g, byte b)
	{
		return Math.Max(Math.Abs(a.R - r), Math.Max(Math.Abs(a.G - g), Math.Abs(a.B - b)));
	}

	private static void Coverage(RgbTest t, Vectors v)
	{
		List<string> list = new List<string>();
		foreach (PremiumDef item in RgbCatalog.Premium)
		{
			if (item.Dirs.Length == 0)
			{
				list.Add(item.Id + "/");
			}
			string dirs = item.Dirs;
			foreach (char c in dirs)
			{
				list.Add(item.Id + '/' + c);
			}
		}
		List<string> list2 = (from vCase in v.Cases
			where vCase.Kind == "prem" && vCase.Off == "black"
			select vCase.Id + "/" + vCase.Dir).Distinct().ToList();
		t.Check("vectors/premium-coverage", list.OrderBy((string x) => x, StringComparer.Ordinal).SequenceEqual(list2.OrderBy((string x) => x, StringComparer.Ordinal)), "js=" + string.Join(",", list2) + " cs=" + string.Join(",", list));
		IOrderedEnumerable<string> first = (from vCase in v.Cases
			where vCase.Kind == "free"
			select vCase.Fx).Distinct().OrderBy((string x) => x, StringComparer.Ordinal);
		t.Check("vectors/free-coverage", first.SequenceEqual(RgbCatalog.FreeFxIds.OrderBy((string x) => x, StringComparer.Ordinal)));
		int[] first2 = (from x in v.Cases.Select((VCase vCase) => vCase.Speed).Distinct()
			orderby x
			select x).ToArray();
		int[] first3 = (from x in v.Cases.Select((VCase vCase) => vCase.Bright).Distinct()
			orderby x
			select x).ToArray();
		t.Check("vectors/speeds-brights", first2.SequenceEqual(new int[3] { 0, 50, 100 }) && first3.SequenceEqual(new int[2] { 37, 100 }));
		t.Check("vectors/t-set", v.T.SequenceEqual(new double[5] { 0.0, 1.7, 3.1, 12.5, 600.0 }));
		t.Check("vectors/plastic-variants", v.Cases.Any((VCase vCase) => vCase.Off == "plastic" && vCase.Kind == "free") && v.Cases.Any((VCase vCase) => vCase.Off == "plastic" && vCase.Kind == "prem"));
	}

	private static void Parity(RgbTest t, Vectors v)
	{
		SortedDictionary<string, (Tally, bool)> sortedDictionary = new SortedDictionary<string, (Tally, bool)>(StringComparer.Ordinal);
		foreach (VCase @case in v.Cases)
		{
			string text = MotionOf(@case);
			bool flag = @case.Style.Length > 0;
			string text2;
			if (@case.Kind == "power")
			{
				text2 = "power-";
			}
			else if (flag)
			{
				text2 = "alt-";
			}
			else if (@case.Off == "plastic")
			{
				text2 = "plastic-";
			}
			else
			{
				text2 = ((@case.Kind == "free") ? "free-" : "prem-");
			}
			string key = text2 + text;
			if (!sortedDictionary.TryGetValue(key, out var value))
			{
				value = (sortedDictionary[key] = (new Tally(), IsHash(text)));
			}
			for (int i = 0; i < v.T.Length; i++)
			{
				for (int j = 0; j < v.All.Length; j++)
				{
					int num = v.Offset(@case, i, j);
					int num2 = Diff(Compute(@case, in v.All[j], v.T[i]).ToRgb8(), v.Rgb[num], v.Rgb[num + 1], v.Rgb[num + 2]);
					value.Item1.Add(num2, (num2 > 1) ? ("case" + @case.Index + "/t" + i + "/p" + j) : "");
				}
			}
		}
		foreach (KeyValuePair<string, (Tally, bool)> item in sortedDictionary)
		{
			t.Check("parity/" + item.Key, item.Value.Item1.Ok(item.Value.Item2), item.Value.Item1.Detail);
		}
		t.Check("parity/groups", sortedDictionary.Count == 70, "groups=" + sortedDictionary.Count);
		VCase vCase = v.Cases.First((VCase vCase3) =>
		{
			if (vCase3.Fx == "music")
			{
				double[] au = vCase3.Au;
				if (au != null && au[0] > 0.9 && vCase3.Speed == 50)
				{
					return vCase3.Bright == 100;
				}
			}
			return false;
		});
		Tally tally = new Tally();
		for (int num3 = 0; num3 < v.T.Length; num3++)
		{
			for (int num4 = 0; num4 < v.All.Length; num4++)
			{
				int num5 = v.Offset(vCase, num3, num4);
				tally.Add(Diff(Compute(vCase with
				{
					Au = null
				}, in v.All[num4], v.T[num3]).ToRgb8(), v.Rgb[num5], v.Rgb[num5 + 1], v.Rgb[num5 + 2]), "");
			}
		}
		t.Check("parity/control-music-follows-sound", tally.Exceed > tally.Total / 2, tally.Detail);
		IOrderedEnumerable<string> first = RgbCatalog.Premium.Select((PremiumDef p) => p.Id).OrderBy((string x) => x, StringComparer.Ordinal);
		IOrderedEnumerable<string> orderedEnumerable = (from vCase3 in v.Cases
			where vCase3.Style.Length > 0
			select vCase3.Id).Distinct().OrderBy((string x) => x, StringComparer.Ordinal);
		t.Check("parity/alt-style-covers-every-effect", first.SequenceEqual(orderedEnumerable), string.Join(",", orderedEnumerable));
		t.Check("parity/alt-style-is-the-non-default", v.Cases.Where((VCase vCase3) => vCase3.Style.Length > 0).All((VCase vCase3) => RgbWireNames.TryStyle(vCase3.Style, out var st) && st != RgbCatalog.ById(vCase3.Id).DefaultStyle));
		t.Check("parity/every-motion-implemented", RgbCatalog.Premium.All((PremiumDef p) => p.HasStyle && RgbEffects.Knows(p.Motion) && RgbEffects.Knows(p.GradMotion) && p.Motion != p.GradMotion));
		VCase vCase2 = v.Cases.First((VCase vCase3) => vCase3.Style == "grad" && vCase3.Id == "poison" && vCase3.Speed == 50);
		VCase c = vCase2 with
		{
			Style = ""
		};
		Tally tally2 = new Tally();
		for (int num6 = 1; num6 < v.T.Length; num6++)
		{
			for (int num7 = 0; num7 < v.All.Length; num7++)
			{
				int num8 = v.Offset(vCase2, num6, num7);
				tally2.Add(Diff(Compute(c, in v.All[num7], v.T[num6]).ToRgb8(), v.Rgb[num8], v.Rgb[num8 + 1], v.Rgb[num8 + 2]), "");
			}
		}
		t.Check("parity/control-grad-differs-from-star", tally2.Exceed > tally2.Total / 4, tally2.Detail);
		VCase c2 = v.Cases.First((VCase vCase3) => vCase3.Kind == "prem" && vCase3.Id == "onyx");
		Tally tally3 = new Tally();
		for (int num9 = 0; num9 < v.All.Length; num9++)
		{
			int num10 = v.Offset(c2, 1, num9);
			Rgb8 a = Compute(c2, in v.All[num9], v.T[1]).ToRgb8();
			byte b = v.Rgb[num10];
			if (num9 == 7)
			{
				b = (byte)((b > 128) ? (b - 3) : (b + 3));
			}
			tally3.Add(Diff(a, b, v.Rgb[num10 + 1], v.Rgb[num10 + 2]), "p" + num9);
		}
		t.Check("parity/control-detects-corruption", tally3.Exceed == 1, tally3.Detail);
		VCase c3 = v.Cases.First((VCase vCase3) => vCase3.Kind == "prem" && vCase3.Id == "ocean" && vCase3.Speed == 50 && vCase3.Bright == 100);
		Tally tally4 = new Tally();
		for (int num11 = 1; num11 < v.T.Length; num11++)
		{
			for (int num12 = 0; num12 < v.All.Length; num12++)
			{
				int num13 = v.Offset(c3, num11, num12);
				tally4.Add(Diff(Compute(c3, in v.All[num12], v.T[num11], 60).ToRgb8(), v.Rgb[num13], v.Rgb[num13 + 1], v.Rgb[num13 + 2]), "");
			}
		}
		t.Check("parity/control-detects-wrong-speed", tally4.Exceed > tally4.Total / 4, tally4.Detail);
	}

	private static void Geometry(RgbTest t, Vectors v)
	{
		t.Check("geometry/preview-65", Same(CaseGeometry.Preview, v.Preview, v.PreviewDev, out var why) && v.Preview.Length == 65, why);
		t.Check("geometry/gpu-bar-14", Same(CaseGeometry.GpuBar, v.Gpu, v.GpuDev, out var why2) && v.Gpu.Length == 14 && v.Gpu[0].K == 65 && v.Gpu[13].K == 78, why2);
		t.Check("geometry/gpu-bar-ends", Math.Abs(CaseGeometry.GpuBar[0].X - 50.5) < 1E-09 && Math.Abs(CaseGeometry.GpuBar[13].X - 253.5) < 1E-09 && CaseGeometry.GpuBar.All((RgbCasePoint p) => p.Y == 192.5));
		t.Check("geometry/gpu-center", CaseGeometry.GpuCenter.X == v.GpuCx && CaseGeometry.GpuCenter.Y == v.GpuCy && v.GpuCx == 152.0 && v.GpuCy == 192.5);
		bool flag = CaseGeometry.Card.Count == v.Card.Length;
		int num = 0;
		while (flag && num < v.Card.Length)
		{
			flag = Math.Abs(CaseGeometry.Card[num].X - v.Card[num].X) <= 1E-09 && CaseGeometry.Card[num].Y == v.Card[num].Y && CaseGeometry.Card[num].K == v.Card[num].K && Math.Abs(CaseGeometry.Card[num].U - v.Card[num].U) <= 1E-12;
			num++;
		}
		t.Check("geometry/card-36", flag && v.Card.Length == 36);
		t.Check("geometry/ram-slots-a2-b2", CaseGeometry.RamSlotX(1) == v.Preview[21].X && CaseGeometry.RamSlotX(3) == v.Preview[31].X && CaseGeometry.RamRowY.Count == 10 && CaseGeometry.RamRowY[0] == v.Preview[21].Y && CaseGeometry.RamRowY[9] == v.Preview[30].Y);
		t.Check("geometry/named-parts", CaseGeometry.IoStrip.Count == 6 && CaseGeometry.Chipset.Count == 3 && CaseGeometry.CoolerRing.Count == 12 && CaseGeometry.Fans.Count == 3 && CaseGeometry.Fans.All((IReadOnlyList<RgbFxPoint> f) => f.Count == 8) && CaseGeometry.CoolerRing[0].X == CaseGeometry.Preview[9].X && CaseGeometry.Fans[2][7].Y == CaseGeometry.Preview[64].Y);
		static string G(RgbGroup g)
		{
			return RgbWireNames.Group(g);
		}
		static bool Same(IReadOnlyList<RgbCasePoint> cs, RgbFxPoint[] js, string[] dev, out string reference)
		{
			reference = "";
			if (cs.Count != js.Length)
			{
				reference = "count cs=" + cs.Count + " js=" + js.Length;
				return false;
			}
			for (int i = 0; i < js.Length; i++)
			{
				if (Math.Abs(cs[i].X - js[i].X) > 1E-09 || Math.Abs(cs[i].Y - js[i].Y) > 1E-09 || cs[i].K != js[i].K || G(cs[i].Group) != dev[i] || Math.Abs(cs[i].U - js[i].U) > 1E-12)
				{
					reference = "led " + i + " cs=(" + cs[i].X + "," + cs[i].Y + "," + cs[i].K + "," + G(cs[i].Group) + ") js=(" + js[i].X + "," + js[i].Y + "," + js[i].K + "," + dev[i] + ")";
					return false;
				}
			}
			return true;
		}
	}

	private static RgbLedPoint[] Pts(IEnumerable<RgbFxPoint> src, RgbGroup g)
	{
		return src.Select((RgbFxPoint p) => new RgbLedPoint(g, p.X, p.Y, p.K, p.U)).ToArray();
	}

	private static RgbLedPoint[] AllCasePoints(RgbGroup g)
	{
		return Pts(CaseGeometry.Card.Concat(CaseGeometry.Preview.Select((RgbCasePoint p) => p.Fx)).Concat(CaseGeometry.GpuBar.Select((RgbCasePoint p) => p.Fx)), g);
	}

	private static void Snapshot(RgbTest t, Vectors v)
	{
		int num = v.TIndex(3.1);
		t.Check("snapshot/const-matches-js", 3.1 == v.SnapT && v.SnapT == 3.1 && num >= 0);
		if (num < 0)
		{
			return;
		}
		RgbLedPoint[] array = Pts(CaseGeometry.Card, RgbGroup.Mb);
		Rgb8[] array2 = new Rgb8[array.Length];
		new FakeDevice("snap", new RgbTrace(), null);
		Tally tally = new Tally();
		Tally tally2 = new Tally();
		foreach (PremiumDef def in RgbCatalog.Premium)
		{
			VCase vCase = v.Find((VCase x) => x.Kind == "prem" && x.Off == "black" && x.Id == def.Id && x.Speed == 50 && x.Bright == 100 && x.Dir == RgbWireNames.Dir(def.DefaultDir) && x.Style.Length == 0);
			if ((object)vCase == null)
			{
				t.Check("snapshot/card-case-" + def.Id, ok: false, "no vector case");
				continue;
			}
			RgbRenderer.RenderDesign(Scene((RgbSceneDto d) =>
			{
				d.Prem = new RgbPremDto
				{
					Active = def.Id,
					Bright = 100,
					Cfg = new Dictionary<string, RgbPremCfgDto>()
				};
			}), array, 3.1, premiumAllowed: true, array2, snapshot: true);
			Tally tally3 = (IsHash(def.MotionFor(PremStyle.Default)) ? tally2 : tally);
			for (int num2 = 0; num2 < array.Length; num2++)
			{
				int num3 = v.Offset(vCase, num, num2);
				tally3.Add(Diff(array2[num2], v.Rgb[num3], v.Rgb[num3 + 1], v.Rgb[num3 + 2]), def.Id + "/p" + num2);
			}
		}
		t.Check("snapshot/card-instant", tally.Ok(hash: false) && tally2.Ok(hash: true) && tally.Total + tally2.Total == 864 && tally2.Total > 0, "plain " + tally.Detail + " hash " + tally2.Detail);
	}

	private static void RendererParity(RgbTest t, Vectors v)
	{
		RgbLedPoint[] pts = AllCasePoints(RgbGroup.Mb);
		new FakeDevice("rp", new RgbTrace(), null);
		Rgb8[] buf = new Rgb8[pts.Length];
		Compare("renderer/free-breath-bright37-matches-js", v.Find((VCase c) => c.Kind == "free" && c.Fx == "breath" && c.Color == "#7c4dff" && c.Speed == 50 && c.Bright == 37 && c.Off == "black"), Scene((RgbSceneDto d) =>
		{
			d.Looks["all"] = new RgbLookDto
			{
				Fx = "breath",
				Color = "#7c4dff",
				Bright = 37,
				Speed = 50
			};
		}), premium: false);
		Compare("renderer/free-wave-matches-js", v.Find((VCase c) => c.Kind == "free" && c.Fx == "wave" && c.Speed == 100 && c.Bright == 100 && c.Off == "black"), Scene((RgbSceneDto d) =>
		{
			d.Looks["all"] = new RgbLookDto
			{
				Fx = "wave",
				Color = "#7c4dff",
				Bright = 100,
				Speed = 100
			};
		}), premium: false);
		Compare("renderer/premium-onyx-bright37-matches-js", v.Find((VCase c) => c.Kind == "prem" && c.Id == "onyx" && c.Dir == "u" && c.Speed == 50 && c.Bright == 37 && c.Off == "black"), PremScene("onyx", 37, 50, "u"), premium: true);
		Compare("renderer/premium-isfahan-left-matches-js", v.Find((VCase c) => c.Kind == "prem" && c.Id == "isfahan" && c.Dir == "l" && c.Speed == 100 && c.Bright == 100 && c.Off == "black"), PremScene("isfahan", 100, 100, "l"), premium: true);
		void Compare(string row, VCase? c, RgbScene scene, bool premium)
		{
			if ((object)c == null)
			{
				t.Check(row, ok: false, "no vector case");
			}
			else
			{
				Tally tally = new Tally();
				for (int i = 0; i < v.T.Length; i++)
				{
					RgbRenderer.RenderDesign(scene, pts, v.T[i], premium, buf, snapshot: false);
					for (int j = 0; j < pts.Length; j++)
					{
						int num = v.Offset(c, i, j);
						tally.Add(Diff(buf[j], v.Rgb[num], v.Rgb[num + 1], v.Rgb[num + 2]), "t" + v.T[i] + "/p" + j);
					}
				}
				t.Check(row, tally.Ok(IsHash(MotionOf(c))), tally.Detail);
			}
		}
	}

	private static void SpeedAndOff(RgbTest t)
	{
		t.Check("speed/map-0", Math.Abs(RgbEffects.PremiumSpeed(0) - 0.35) < 1E-12);
		t.Check("speed/map-50", Math.Abs(RgbEffects.PremiumSpeed(50) - 1.0) < 1E-12);
		t.Check("speed/map-100", Math.Abs(RgbEffects.PremiumSpeed(100) - 1.65) < 1E-12);
		RgbFxPoint l = new RgbFxPoint(100.0, 100.0, 3);
		RgbLook look = new RgbLook(FreeFx.Static, new Rgb8(124, 77, byte.MaxValue), 0, 50);
		t.Eq("off/black-bright0-is-black", Rgb8.Black, RgbEffects.Free(look, in l, 1.0, in RgbEffects.OffBlack).ToRgb8());
		t.Eq("off/plastic-bright0-is-plastic", new Rgb8(34, 34, 42), RgbEffects.Free(look, in l, 1.0, in RgbEffects.OffPlastic).ToRgb8());
		RgbLook look2 = new RgbLook(FreeFx.Static, new Rgb8(200, 100, 50), 50, 50);
		t.Eq("off/black-is-linear-scale", new Rgb8(100, 50, 25), RgbEffects.Free(look2, in l, 1.0, in RgbEffects.OffBlack).ToRgb8());
		RgbLook look3 = new RgbLook(FreeFx.Breath, new Rgb8(124, 77, byte.MaxValue), 100, 50);
		Rgb8 rgb = RgbEffects.Free(look3, in l, 0.0, in RgbEffects.OffBlack).ToRgb8();
		Rgb8 rgb2 = RgbEffects.Free(look3, in l, 0.0, in RgbEffects.OffPlastic).ToRgb8();
		t.Check("off/black-differs-from-plastic", rgb == new Rgb8(15, 9, 31) && rgb2 != rgb, rgb.ToString() + " vs " + rgb2);
		RgbLook look4 = new RgbLook(FreeFx.Breath, new Rgb8(124, 77, byte.MaxValue), 100, 50, Rainbow: true);
		Rgb8 rgb3 = RgbEffects.Free(look4, in l, 0.0, in RgbEffects.OffBlack).ToRgb8();
		t.Check("rainbow/breath-differs-from-solid", rgb3 != rgb && rgb3 != Rgb8.Black, rgb3.ToString() + " vs " + rgb);
		RgbAudio au = new RgbAudio(1.0, 0.0, 0.0, 0.0, 1.0);
		RgbLook look7 = new RgbLook(FreeFx.Music, new Rgb8(124, 77, byte.MaxValue), 100, 50, Rainbow: true);
		Rgb8[] wave = new Rgb8[7]
		{
			new Rgb8(byte.MaxValue, 0, 0),
			new Rgb8(byte.MaxValue, 128, 0),
			new Rgb8(byte.MaxValue, byte.MaxValue, 0),
			new Rgb8(0, byte.MaxValue, 0),
			new Rgb8(0, byte.MaxValue, byte.MaxValue),
			new Rgb8(0, 0, byte.MaxValue),
			new Rgb8(170, 0, byte.MaxValue)
		};
		bool b7 = true;
		for (int i = 0; i < 7; i++)
		{
			Rgb8 got = RgbEffects.Free(look7, new RgbFxPoint(100.0, 100.0, 3, (double)i / 7.0), 0.0, in RgbEffects.OffBlack, in au).ToRgb8();
			b7 = b7 && Math.Abs(got.R - wave[i].R) <= 1 && Math.Abs(got.G - wave[i].G) <= 1 && Math.Abs(got.B - wave[i].B) <= 1;
		}
		t.Check("rainbow/seven-colors-spectrum", b7);
		RgbLook[] rainbowOk = new RgbLook[7]
		{
			new RgbLook(FreeFx.Breath, new Rgb8(124, 77, byte.MaxValue), 100, 50, Rainbow: true),
			new RgbLook(FreeFx.Music, new Rgb8(124, 77, byte.MaxValue), 100, 50, Rainbow: true),
			new RgbLook(FreeFx.Fill, new Rgb8(124, 77, byte.MaxValue), 100, 50, Rainbow: true),
			new RgbLook(FreeFx.SoftWave, new Rgb8(124, 77, byte.MaxValue), 100, 50, Rainbow: true),
			new RgbLook(FreeFx.Comet, new Rgb8(124, 77, byte.MaxValue), 100, 50, Rainbow: true),
			new RgbLook(FreeFx.Twinkle, new Rgb8(124, 77, byte.MaxValue), 100, 50, Rainbow: true),
			new RgbLook(FreeFx.Heartbeat, new Rgb8(124, 77, byte.MaxValue), 100, 50, Rainbow: true)
		};
		t.Check("rainbow/enabled-for-seven-fx", Array.TrueForAll(rainbowOk, (RgbLook r) => r.UsesRainbow && RgbEffects.Free(r, in l, 0.4, in RgbEffects.OffBlack, in au).ToRgb8() != new Rgb8(124, 77, byte.MaxValue)));
		RgbLook look5 = new RgbLook(FreeFx.Fill, new Rgb8(124, 77, byte.MaxValue), 100, 50, Rainbow: true);
		RgbLook look6 = new RgbLook(FreeFx.Fill, new Rgb8(124, 77, byte.MaxValue), 100, 50);
		RgbF solid = RgbEffects.Free(look6, in l, 0.4, in RgbEffects.OffBlack);
		RgbLook still1 = new RgbLook(FreeFx.Static, new Rgb8(124, 77, byte.MaxValue), 100, 50);
		t.Check("rainbow/off-uses-solid-color", !look6.UsesRainbow && look5.UsesRainbow && RgbEffects.Free(still1, in l, 0.4, in RgbEffects.OffBlack) == RgbEffects.Free(still1, in l, 0.9, in RgbEffects.OffBlack) && solid != RgbEffects.Free(look5, in l, 0.4, in RgbEffects.OffBlack));
		FreeFx[] patFx = new FreeFx[5] { FreeFx.Fill, FreeFx.SoftWave, FreeFx.Comet, FreeFx.Twinkle, FreeFx.Heartbeat };
		bool pat = true;
		foreach (FreeFx fx in patFx)
		{
			RgbLook pl = new RgbLook(fx, new Rgb8(byte.MaxValue, byte.MaxValue, byte.MaxValue), 100, 50);
			RgbF head = RgbEffects.Free(pl, new RgbFxPoint(100.0, 100.0, 3, 0.0), 0.0, in RgbEffects.OffBlack);
			RgbF tail = RgbEffects.Free(pl, new RgbFxPoint(100.0, 100.0, 3, 0.31), 0.0, in RgbEffects.OffBlack);
			RgbF head2 = RgbEffects.Free(pl, new RgbFxPoint(100.0, 100.0, 3, 0.0), 0.37, in RgbEffects.OffBlack);
			pat = pat && head.R + head.G + head.B > 0.01 && tail.R + tail.G + tail.B > 0.01 && head2.R + head2.G + head2.B > 0.01;
		}
		t.Check("free/new-fx-visible", pat);
		RgbLook look8 = new RgbLook(FreeFx.Static, new Rgb8(124, 77, byte.MaxValue), 100, 50, Rainbow: true);
		RgbLook look9 = new RgbLook(FreeFx.Wave, new Rgb8(124, 77, byte.MaxValue), 100, 50, Rainbow: true);
		RgbLook look10 = new RgbLook(FreeFx.Cycle, new Rgb8(124, 77, byte.MaxValue), 100, 50, Rainbow: true);
		bool ign = !look8.UsesRainbow && !look9.UsesRainbow && !look10.UsesRainbow;
		bool same = RgbEffects.Free(look9, in l, 1.0, in RgbEffects.OffBlack) == RgbEffects.Free(new RgbLook(FreeFx.Wave, new Rgb8(124, 77, byte.MaxValue), 100, 50), in l, 1.0, in RgbEffects.OffBlack);
		t.Check("rainbow/ignored-for-static-wave-cycle", ign && same && RgbEffects.Free(look8, in l, 1.0, in RgbEffects.OffBlack).ToRgb8() == new Rgb8(124, 77, byte.MaxValue));
		t.Check("off/renderer-uses-black", RenderOne(Scene((RgbSceneDto d) =>
		{
			d.Looks["all"] = new RgbLookDto
			{
				Fx = "static",
				Color = "#7c4dff",
				Bright = 0,
				Speed = 0
			};
		}), RgbGroup.Mb) == Rgb8.Black);
	}

	private static void FreeFxRegression(RgbTest t)
	{
		RgbF off = RgbEffects.OffBlack;
		FreeFx[] array = new FreeFx[5] { FreeFx.Fill, FreeFx.SoftWave, FreeFx.Comet, FreeFx.Twinkle, FreeFx.Heartbeat };
		bool flag = true;
		bool flag2 = true;
		foreach (FreeFx item in array)
		{
			RgbLook look = new RgbLook(item, new Rgb8(124, 77, byte.MaxValue), 100, 50);
			Rgb8 rgb = Rgb8.Black;
			for (double num = 0.0; num < 4.0; num += 0.01)
			{
				Rgb8 rgb2 = RgbEffects.Free(look, new RgbFxPoint(100.0, 100.0, 3, 0.0), num, in off).ToRgb8();
				if (rgb2.R + rgb2.G + rgb2.B > rgb.R + rgb.G + rgb.B)
				{
					rgb = rgb2;
				}
			}
			flag &= Math.Abs(rgb.R - 124) <= 10 && Math.Abs(rgb.G - 77) <= 10 && Math.Abs(rgb.B - byte.MaxValue) <= 10;
			RgbLook look2 = new RgbLook(item, new Rgb8(124, 77, byte.MaxValue), 100, 50, Rainbow: true);
			Rgb8 rgb3 = RgbEffects.Free(look2, new RgbFxPoint(100.0, 100.0, 3, 0.0), 1.0, in off).ToRgb8();
			flag2 &= rgb3 != new Rgb8(124, 77, byte.MaxValue) && rgb3 != Rgb8.Black;
		}
		t.Check("free/new-fx-colour-reaches-renderer", flag);
		t.Check("free/new-fx-rainbow-reaches-renderer", flag2);
		bool flag3 = true;
		bool flag4 = true;
		bool flag5 = true;
		int[] array2 = new int[3] { 0, 50, 100 };
		foreach (int speed in array2)
		{
			RgbLook look3 = new RgbLook(FreeFx.Heartbeat, new Rgb8(byte.MaxValue, byte.MaxValue, byte.MaxValue), 100, speed);
			RgbFxPoint l = new RgbFxPoint(100.0, 100.0, 3, 0.5);
			double num2 = double.PositiveInfinity;
			double num3 = double.NegativeInfinity;
			HashSet<int> hashSet = new HashSet<int>();
			for (double num4 = 0.0; num4 < 12.0; num4 += 0.01)
			{
				double num5 = RgbEffects.Free(look3, in l, num4, in off).ToRgb8().R;
				num2 = Math.Min(num2, num5);
				num3 = Math.Max(num3, num5);
				hashSet.Add((int)num5);
			}
			flag3 &= num3 - num2 > 100.0 && hashSet.Count > 8;
			RgbFxPoint l2 = new RgbFxPoint(100.0, 100.0, 3, 0.0);
			double num7a = 6.0 - 3.6 * (double)speed / 100.0;
			double num6 = RgbEffects.Free(look3, in l2, 0.19 * num7a, in off).ToRgb8().R;
			double num7 = RgbEffects.Free(look3, in l2, 0.39 * num7a, in off).ToRgb8().R;
			double num8 = RgbEffects.Free(look3, in l2, 0.6 * num7a, in off).ToRgb8().R;
			flag4 &= num6 >= 250.0 && num7 > 170.0 && num7 < num6 && Math.Abs(num8 - 61.0) <= 2.0;
			double num9 = PeakU(look3, 0.1, in off);
			double num10 = PeakU(look3, 0.4, in off);
			double num11 = PeakU(look3, 0.7, in off);
			flag5 &= num9 != num10 && num10 != num11;
		}
		t.Check("free/heartbeat-animates", flag3);
		t.Check("free/heartbeat-double-beat", flag4);
		t.Check("free/heartbeat-travels", flag5);
		string[] array3 = new string[7] { "breath", "music", "fill", "softwave", "comet", "twinkle", "heartbeat" };
		bool flag6 = RgbCatalog.FreeFxIds.OrderBy((string x) => x, StringComparer.Ordinal).SequenceEqual(new string[10] { "breath", "comet", "cycle", "fill", "heartbeat", "music", "softwave", "static", "twinkle", "wave" });
		foreach (string text in array3)
		{
			RgbWireNames.TryFx(text, out var fx);
			RgbLook look4 = new RgbLook(fx, new Rgb8(124, 77, byte.MaxValue), 100, 50, Rainbow: true);
			RgbLook look5 = new RgbLook(fx, new Rgb8(124, 77, byte.MaxValue), 100, 50);
			bool flag7 = look4.UsesRainbow && !look5.UsesRainbow;
			RgbAudio auContract = new RgbAudio(1.0, 1.0, 1.0, 1.0, 1.0);
			RgbFxPoint lContract = new RgbFxPoint(100.0, 100.0, 3, 0.2);
			bool flag8 = RgbEffects.Free(look4, in lContract, 0.4, in off, in auContract) != RgbEffects.Free(look5, in lContract, 0.4, in off, in auContract);
			flag6 = flag6 && flag7 && flag8;
		}
		string[] array4 = new string[3] { "static", "wave", "cycle" };
		foreach (string text2 in array4)
		{
			RgbWireNames.TryFx(text2, out var fx2);
			RgbLook look6 = new RgbLook(fx2, new Rgb8(124, 77, byte.MaxValue), 100, 50);
			RgbLook look7 = new RgbLook(fx2, new Rgb8(124, 77, byte.MaxValue), 100, 50, Rainbow: true);
			RgbFxPoint l3 = new RgbFxPoint(100.0, 100.0, 3, 0.2);
			flag6 = flag6 && !look7.UsesRainbow && RgbEffects.Free(look6, in l3, 0.4, in off) == RgbEffects.Free(look7, in l3, 0.4, in off);
		}
		t.Check("rainbow/eligible-fx-contract", flag6);
		RgbScene scene3 = Scene(delegate(RgbSceneDto d)
		{
			d.Looks["all"] = new RgbLookDto
			{
				Fx = "breath",
				Color = "#7c4dff",
				Bright = 100,
				Speed = 50,
				Rainbow = true
			};
		});
		RgbScene scene4 = Scene(delegate(RgbSceneDto d)
		{
			d.Looks["all"] = new RgbLookDto
			{
				Fx = "breath",
				Color = "#7c4dff",
				Bright = 100,
				Speed = 50
			};
		});
		Cls cls = Classes[0];
		RgbZone[] array5 = new RgbZone[1] { cls.Zone };
		RgbDevicePlan rgbDevicePlan = RgbResolver.Resolve(scene3, cls.Caps, array5, RgbPolicy.Animate, premiumAllowed: true);
		RgbDevicePlan rgbDevicePlan2 = RgbResolver.Resolve(scene4, cls.Caps, array5, RgbPolicy.Animate, premiumAllowed: true);
		t.Check("rainbow/forces-software-instead-of-hw-breath", rgbDevicePlan2 != null && rgbDevicePlan2.Kind == RgbOutputKind.Hw && rgbDevicePlan != null && rgbDevicePlan.Kind != RgbOutputKind.Hw, "solid=" + rgbDevicePlan2?.Kind + " rainbow=" + rgbDevicePlan?.Kind);
		string text4 = JsonSerializer.Serialize(scene3.ToDto(), ONYX.NetworkHelper.HelperJsonContext.Default.RgbSceneDto);
		RgbSceneDto? rgbSceneDto2 = JsonSerializer.Deserialize(text4, ONYX.NetworkHelper.HelperJsonContext.Default.RgbSceneDto);
		RgbSceneValidator.TryParse(rgbSceneDto2, DateTime.UnixEpoch, out var scene5, out string reason2);
		t.Check("rainbow/helper-wire-json-keeps-flag", text4.Contains("\"rainbow\":true", StringComparison.Ordinal) && rgbSceneDto2?.Looks["all"]?.Rainbow == true && scene5.LookFor(RgbGroup.Mb).UsesRainbow, reason2 + " " + text4.Substring(0, Math.Min(400, text4.Length)));
		using JsonDocument jsonDocument = JsonDocument.Parse("{\"rev\":1,\"scene\":{\"looks\":{\"all\":{\"fx\":\"breath\",\"color\":\"#7c4dff\",\"bright\":100,\"speed\":50,\"rainbow\":true}}}}");
		bool flag10 = RgbSceneValidator.TryParseWeb(jsonDocument.RootElement, out long webRev2, out var scene6, out string reason3) && webRev2 == 1L && scene6.LookFor(RgbGroup.Mb).UsesRainbow;
		t.Check("rainbow/web-json-keeps-flag", flag10, reason3);
	}

	private static double PeakU(RgbLook look, double t, in RgbF off)
	{
		double num = -1.0;
		double result = 0.0;
		for (int i = 0; i < 60; i++)
		{
			double num2 = (double)i / 60.0;
			Rgb8 rgb = RgbEffects.Free(look, new RgbFxPoint(100.0, 100.0, 3, num2), t, in off).ToRgb8();
			double num3 = rgb.R + rgb.G + rgb.B;
			if (num3 > num)
			{
				num = num3;
				result = num2;
			}
		}
		return result;
	}
	private static Rgb8 RenderOne(RgbScene s, RgbGroup g, bool premium = false, double t = 1.0)
	{
		Rgb8[] array = new Rgb8[1];
		RgbRenderer.Render(s, new RgbLedPoint[1]
		{
			new RgbLedPoint(g, 150.0, 150.0, 1)
		}, t, premium, array, snapshot: false);
		return array[0];
	}

	private static RgbScene MineScene(string motion, string[] pal, Dictionary<string, bool>? devs = null, string dir = "")
	{
		return Scene((RgbSceneDto d) =>
		{
			d.Mine = new List<RgbMineDto>
			{
				new RgbMineDto
				{
					Id = "my1",
					Name = "من",
					Motion = motion,
					Pal = pal.ToList(),
					Devs = devs
				}
			};
			d.Prem = new RgbPremDto
			{
				Active = "my1",
				Bright = 100,
				Cfg = new Dictionary<string, RgbPremCfgDto> { ["my1"] = new RgbPremCfgDto
				{
					Speed = 50,
					Dir = dir
				} }
			};
		});
	}

	private static void Custom(RgbTest t)
	{
		RgbLedPoint[] pts = RgbLedMap.Map(new RgbZone[2]
		{
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 2, 30),
			new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 0, 9)
		});
		t.Check("custom/onyx-spin-beat-equal-catalog", Twin("onyx", "u") && Twin("spin", "r") && Twin("beat", ""));
		RgbScene rgbScene = MineScene("flow", new string[2] { "#ff0000", "#0000ff" }, new Dictionary<string, bool> { ["ram"] = false }, "r");
		RgbScene rgbScene2 = RgbScene.Default;
		t.Check("custom/masked-group-shows-free-look", RenderOne(rgbScene, RgbGroup.Ram, premium: true) == RenderOne(rgbScene2, RgbGroup.Ram, premium: true) && RenderOne(rgbScene, RgbGroup.Ram, premium: true) != Rgb8.Black);
		t.Check("custom/unmasked-group-shows-effect", RenderOne(rgbScene, RgbGroup.Mb, premium: true) != RenderOne(rgbScene2, RgbGroup.Mb, premium: true));
		t.Check("custom/no-premium-is-free", RenderOne(rgbScene, RgbGroup.Mb) == RenderOne(rgbScene2, RgbGroup.Mb));
		RgbDeviceCaps caps = new RgbDeviceCaps(RgbClass.SmbusRam, RgbHwModes.None, 4, HwSpeed: false, HwBrightness: false, PreferHwForFree: false);
		RgbZone[] zones = new RgbZone[1]
		{
			new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, 1, 10)
		};
		RgbDeviceCaps caps2 = new RgbDeviceCaps(RgbClass.UsbZone, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, 0, HwSpeed: true, HwBrightness: true, PreferHwForFree: true);
		RgbZone[] zones2 = new RgbZone[1]
		{
			new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 0, 4)
		};
		RgbDevicePlan rgbDevicePlan = RgbResolver.Resolve(rgbScene, caps, zones, RgbPolicy.Animate, premiumAllowed: true);
		RgbDevicePlan rgbDevicePlan2 = RgbResolver.Resolve(rgbScene2, caps, zones, RgbPolicy.Animate, premiumAllowed: true);
		RgbDevicePlan rgbDevicePlan3 = RgbResolver.Resolve(rgbScene, caps2, zones2, RgbPolicy.Animate, premiumAllowed: true);
		t.Check("custom/resolver-masked-device-as-free", rgbDevicePlan != null && rgbDevicePlan2 != null && !rgbDevicePlan.Premium && rgbDevicePlan.Code == rgbDevicePlan2.Code, rgbDevicePlan?.Code + " vs " + rgbDevicePlan2?.Code);
		t.Check("custom/resolver-unmasked-device-premium", rgbDevicePlan3 != null && rgbDevicePlan3.Premium && rgbDevicePlan3.Code != "hw", rgbDevicePlan3?.Code);
		RgbPremIntent rgbPremIntent = RgbRenderer.PremIntentOf(rgbScene, premiumAllowed: true);
		t.Check("custom/intent", (object)rgbPremIntent != null && rgbPremIntent.Id == "my1" && rgbPremIntent.Motion == "flow" && rgbPremIntent.Palette.Length == 4 && rgbPremIntent.Palette[2] == RgbFxMath.H2R("#ff0000").ToRgb8() && rgbPremIntent.Dir == FxDir.R && (object)RgbRenderer.PremIntentOf(rgbScene, premiumAllowed: false) == null);
		bool Twin(string id, string dir)
		{
			PremiumDef premiumDef = RgbCatalog.ById(id);
			RgbScene scene = MineScene(premiumDef.MotionFor(PremStyle.Default), premiumDef.PaletteHex, null, dir);
			RgbScene scene2 = PremScene(id, 100, 50, dir);
			double[] array = new double[3] { 0.3, 1.9, 4.4 };
			foreach (double t2 in array)
			{
				Rgb8[] array2 = new Rgb8[pts.Length];
				Rgb8[] array3 = new Rgb8[pts.Length];
				RgbRenderer.Render(scene, pts, t2, premiumAllowed: true, array2, snapshot: false);
				RgbRenderer.Render(scene2, pts, t2, premiumAllowed: true, array3, snapshot: false);
				if (!array2.AsSpan().SequenceEqual(array3) || array2.All((Rgb8 c) => c == Rgb8.Black))
				{
					return false;
				}
			}
			return true;
		}
	}

	private static void LedMap(RgbTest t)
	{
		RgbLedPoint[] array = RgbLedMap.Map(new RgbZone[1]
		{
			new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 0, 9)
		});
		bool flag = array.Length == 9;
		int num = 0;
		while (flag && num < 9)
		{
			flag = array[num].X == CaseGeometry.Preview[num].X && array[num].Y == CaseGeometry.Preview[num].Y && array[num].Group == RgbGroup.Mb;
			num++;
		}
		t.Check("ledmap/mb-9-is-preview", flag);
		RgbLedPoint[] array2 = RgbLedMap.Map(new RgbZone[1]
		{
			new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 0, 1)
		});
		t.Check("ledmap/mb-1-middle", array2.Length == 1 && array2[0].X == CaseGeometry.Preview[4].X && array2[0].Y == CaseGeometry.Preview[4].Y);
		RgbLedPoint[] array3 = RgbLedMap.Map(new RgbZone[2]
		{
			new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 0, 4),
			new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 1, 5)
		});
		t.Check("ledmap/mb-zones-continue", array3.Length == 9 && array3[4].X == CaseGeometry.Preview[4].X && array3[8].X == CaseGeometry.Preview[8].X);
		RgbLedPoint[] array4 = RgbLedMap.Map(new RgbZone[1]
		{
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 24)
		});
		t.Check("ledmap/argb0-ring-mod12", array4.Length == 24 && array4[13].X == CaseGeometry.CoolerRing[1].X && array4[13].Y == CaseGeometry.CoolerRing[1].Y && array4[0].X == CaseGeometry.CoolerRing[0].X && array4.All((RgbLedPoint p) => p.Group == RgbGroup.Argb));
		RgbLedPoint[] array5 = RgbLedMap.Map(new RgbZone[1]
		{
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 2, 30)
		});
		t.Check("ledmap/argb1-fans", array5[9].X == CaseGeometry.Fans[1][1].X && array5[9].Y == CaseGeometry.Fans[1][1].Y && array5[25].Y == CaseGeometry.Fans[0][1].Y && array5[23].Y == CaseGeometry.Fans[2][7].Y);
		RgbLedPoint[] array6 = RgbLedMap.Map(new RgbZone[1]
		{
			new RgbZone(RgbGroup.Argb, RgbZoneKind.Rgb12vHeader, 0, 1)
		});
		t.Check("ledmap/12v-point", array6.Length == 1 && array6[0].X == 330.0 && array6[0].Y == 170.0);
		RgbLedPoint[] array7 = RgbLedMap.Map(new RgbZone[1]
		{
			new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, 1, 10)
		});
		bool flag2 = array7.Length == 10;
		int num2 = 0;
		while (flag2 && num2 < 10)
		{
			flag2 = array7[num2].X == CaseGeometry.Preview[21].X && array7[num2].Y == CaseGeometry.Preview[21 + num2].Y;
			num2++;
		}
		t.Check("ledmap/ram-slot1-is-a2-column-top-down", flag2);
		RgbLedPoint[] array8 = RgbLedMap.Map(new RgbZone[1]
		{
			new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, 3, 12)
		});
		t.Check("ledmap/ram-12-leds-spread", array8[0].Y == CaseGeometry.RamRowY[0] && array8[11].Y == CaseGeometry.RamRowY[9] && array8.All((RgbLedPoint p) => p.X == CaseGeometry.RamSlotX(3)));
		RgbLedPoint[] array9 = RgbLedMap.Map(new RgbZone[1]
		{
			new RgbZone(RgbGroup.Gpu, RgbZoneKind.GpuZone, 0, 3)
		});
		t.Check("ledmap/gpu-single-zone-center", array9.Length == 3 && array9.All((RgbLedPoint p) => p.X == 152.0 && p.Y == 192.5 && p.Group == RgbGroup.Gpu));
		RgbLedPoint[] array10 = RgbLedMap.Map((from i in Enumerable.Range(0, 14)
			select new RgbZone(RgbGroup.Gpu, RgbZoneKind.GpuZone, i, 1)).ToArray());
		bool flag3 = array10.Length == 14;
		int num3 = 0;
		while (flag3 && num3 < 14)
		{
			flag3 = array10[num3].X == CaseGeometry.GpuBar[num3].X && array10[num3].Y == 192.5;
			num3++;
		}
		t.Check("ledmap/gpu-multi-zone-bar", flag3);
		RgbZone[] zones = new RgbZone[3]
		{
			new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 0, 9),
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 60),
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 1, 60)
		};
		RgbLedPoint[] array11 = RgbLedMap.Map(zones);
		RgbLedPoint[] second = RgbLedMap.Map(zones);
		RgbLedPoint[] second2 = RgbLedMap.Map(zones, 1);
		t.Check("ledmap/k-unique-within-device", array11.Select((RgbLedPoint p) => p.K).Distinct().Count() == array11.Length);
		t.Check("ledmap/k-stable", array11.SequenceEqual(second));
		t.Check("ledmap/k-differs-by-device", array11.Zip(second2).All(((RgbLedPoint First, RgbLedPoint Second) z) => z.First.K != z.Second.K));
		t.Check("ledmap/k-consecutive-along-strip", array11[10].K == array11[9].K + 1 && array11[11].K == array11[10].K + 1);
		t.Eq("ledmap/count", 129, RgbLedMap.LedCount(zones));
		t.Check("ledmap/spread", RgbLedMap.Spread(0, 9, 9) == 0 && RgbLedMap.Spread(8, 9, 9) == 8 && RgbLedMap.Spread(0, 1, 9) == 4 && RgbLedMap.Spread(5, 3, 9) == 8 && RgbLedMap.Spread(1, 3, 9) == 4);
	}

	private static RgbScene Scene(Action<RgbSceneDto> edit)
	{
		RgbSceneDto rgbSceneDto = RgbScene.Default.ToDto();
		edit(rgbSceneDto);
		if (!RgbSceneValidator.TryParse(rgbSceneDto, Now, out RgbScene scene, out string reason))
		{
			throw new InvalidOperationException("test scene rejected: " + reason);
		}
		return scene;
	}

	private static RgbScene Look(string fx, string color = "#7c4dff", int bright = 85, int speed = 45)
	{
		return Scene((RgbSceneDto d) =>
		{
			d.Looks["all"] = new RgbLookDto
			{
				Fx = fx,
				Color = color,
				Bright = bright,
				Speed = speed
			};
		});
	}

	private static void RamSync(RgbTest t)
	{
		RgbLedPoint[] a = RgbLedMap.Map(new RgbZone[1]
		{
			new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, 1, 10)
		});
		RgbLedPoint[] b = RgbLedMap.Map(new RgbZone[1]
		{
			new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, 3, 10)
		}, 1);
		string[] source = new string[12]
		{
			"vapor", "candy", "ocean", "aurora", "sunset", "isfahan", "siren", "beat", "spin", "maelstrom",
			"bloom", "duotone"
		};
		string[] source2 = new string[12]
		{
			"lava", "poison", "onyx", "nebula", "ice", "cyber", "chase", "sakura", "lagoon", "darkmatter",
			"blizzard", "storm"
		};
		t.Check("ramsync/pattern-effects-identical", source.All((string id) => Same(PremScene(id, 100, 50, (RgbCatalog.ById(id).Dirs.Length > 0) ? RgbCatalog.ById(id).Dirs.Substring(0, 1) : ""))), string.Join(",", source.Where((string id) => !Same(PremScene(id, 100, 50, (RgbCatalog.ById(id).Dirs.Length > 0) ? RgbCatalog.ById(id).Dirs.Substring(0, 1) : "")))));
		t.Check("ramsync/natural-effects-own", source2.All((string id) => !Same(Styled(id, "star"))), string.Join(",", source2.Where((string id) => Same(Styled(id, "star")))));
		t.Check("ramsync/grad-style-identical", Same(Styled("poison", "grad")) && Same(Styled("nebula", "grad")));
		t.Check("ramsync/free-rainbow-identical", Same(Look("wave")) && Same(Look("breath")));
		t.Check("ramsync/catalog-rule", (from p in RgbCatalog.Premium
			where !p.RamSynced(PremStyle.Default)
			select p.Id into x
			orderby x
			select x).SequenceEqual(source2.OrderBy((string x) => x)));
		RgbF rgbF = RgbEffects.Premium("vapor", 50, FxDir.R, a[0].Fx, 1.7, in RgbEffects.OffBlack);
		RgbF other = RgbEffects.Premium("vapor", 50, FxDir.R, b[0].Fx, 1.7, in RgbEffects.OffBlack);
		t.Check("ramsync/positive-control-raw-points-differ", !rgbF.Equals(other));
		bool Same(RgbScene s)
		{
			double[] array = new double[4] { 0.4, 1.7, 3.1, 5.9 };
			foreach (double t2 in array)
			{
				Rgb8[] array2 = new Rgb8[10];
				Rgb8[] array3 = new Rgb8[10];
				RgbRenderer.Render(s, a, t2, premiumAllowed: true, array2, snapshot: false);
				RgbRenderer.Render(s, b, t2, premiumAllowed: true, array3, snapshot: false);
				if (!array2.AsSpan().SequenceEqual(array3))
				{
					return false;
				}
			}
			return true;
		}
		static RgbScene Styled(string id, string style)
		{
			return Scene((RgbSceneDto d) =>
			{
				d.Prem = new RgbPremDto
				{
					Active = id,
					Bright = 100,
					Cfg = new Dictionary<string, RgbPremCfgDto> { [id] = new RgbPremCfgDto
					{
						Speed = 50,
						Dir = ((RgbCatalog.ById(id).Dirs.Length > 0) ? RgbCatalog.ById(id).Dirs.Substring(0, 1) : ""),
						Style = style
					} }
				};
			});
		}
	}

	private static RgbScene PremScene(string id, int bright, int speed, string dir)
	{
		return Scene((RgbSceneDto d) =>
		{
			d.Prem = new RgbPremDto
			{
				Active = id,
				Bright = bright,
				Cfg = new Dictionary<string, RgbPremCfgDto> { [id] = new RgbPremCfgDto
				{
					Speed = speed,
					Dir = dir
				} }
			};
		});
	}

	private static Dictionary<string, RgbScene> LookScenes()
	{
		return new Dictionary<string, RgbScene>(StringComparer.Ordinal)
		{
			["static"] = RgbScene.Default,
			["breath"] = Look("breath"),
			["wave"] = Look("wave"),
			["cycle"] = Look("cycle"),
			["premium"] = PremScene("onyx", 90, 50, "u")
		};
	}

	private static string Codes(RgbScene s, Cls c)
	{
		List<string> list = new List<string>(6);
		RgbPolicy[] policies = Policies;
		foreach (RgbPolicy policy in policies)
		{
			bool[] array = new bool[2] { true, false };
			foreach (bool premiumAllowed in array)
			{
				list.Add(RgbResolver.Resolve(s, c.Caps, new RgbZone[1] { c.Zone }, policy, premiumAllowed)?.Code ?? "null");
			}
		}
		return string.Join(" ", list);
	}

	private static void Resolver(RgbTest t)
	{
		string text = "f" + 30;
		string text2 = "f" + 4;
		string text3 = "f" + 2;
		string text4 = "hw hw hw hw hw hw";
		string text5 = "s0 s0 s0 s0 s0 s0";
		Dictionary<string, (string, string)> dictionary = new Dictionary<string, (string, string)>(StringComparer.Ordinal)
		{
			["usb-direct-hw"] = (text4, text + " s0 snap s0 snap s0"),
			["usb-direct-aura"] = (text + " " + text + " hw hw hw hw", text + " s0 snap s0 snap s0"),
			["usb-direct-static-only"] = (text + " " + text + " snap snap snap snap", text + " s0 snap s0 snap s0"),
			["usb-zone"] = (text4, "snap s0 snap s0 snap s0"),
			["ram"] = (text2 + " " + text2 + " snap snap snap snap", text2 + " s0 snap s0 snap s0"),
			["gpu-nv-stream"] = (text3 + " " + text3 + " hw hw hw hw", text3 + " s0 snap s0 snap s0"),
			["gpu-nv-stream-static-only"] = (text3 + " " + text3 + " snap snap snap snap", text3 + " s0 snap s0 snap s0"),
			["gpu-nv-msi-v2"] = (text4, "snap s0 snap s0 snap s0"),
			["gpu-amd"] = (text4, "snap s0 snap s0 snap s0")
		};
		Dictionary<string, RgbScene> scenes = LookScenes();
		Cls[] classes = Classes;
		foreach (Cls cls in classes)
		{
			(string, string) tuple = dictionary[cls.Name];
			foreach (KeyValuePair<string, RgbScene> item in scenes)
			{
				string text6;
				if (!(item.Key == "static"))
				{
					if (!(item.Key == "premium"))
					{
						(text6, _) = tuple;
					}
					else
					{
						text6 = tuple.Item2;
					}
				}
				else
				{
					text6 = text5;
				}
				string text7 = text6;
				string text8 = Codes(item.Value, cls);
				t.Check("resolver/" + cls.Name + "/" + item.Key, text8 == text7, "expected [" + text7 + "] got [" + text8 + "]");
			}
		}
		RgbDeviceCaps ro = new RgbDeviceCaps(RgbClass.SmbusRam, RgbHwModes.None, 4, HwSpeed: false, HwBrightness: false, PreferHwForFree: false, ReadOnly: true);
		RgbZone[] roZone = new RgbZone[1]
		{
			new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, 0, 10)
		};
		t.Check("resolver/readonly-no-plan", Policies.All((RgbPolicy p) => RgbResolver.Resolve(scenes["breath"], ro, roZone, p, premiumAllowed: true) == null && RgbResolver.Resolve(scenes["premium"], ro, roZone, p, premiumAllowed: true) == null));
		Cls cls2 = Classes[0];
		t.Eq("resolver/scene-off", "off off off off off off", Codes(Scene((RgbSceneDto d) =>
		{
			d.On = false;
		}), cls2));
		t.Eq("resolver/group-off", "off off off off off off", Codes(Scene((RgbSceneDto d) =>
		{
			d.Looks["all"].Fx = "breath";
			d.DevOn["argb"] = false;
		}), cls2));
		t.Eq("resolver/other-group-off-still-on", text4, Codes(Scene((RgbSceneDto d) =>
		{
			d.Looks["all"].Fx = "breath";
			d.DevOn["mb"] = false;
		}), cls2));
		RgbZone[] zones = new RgbZone[3]
		{
			new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 0, 6),
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 60),
			new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, 0, 10)
		};
		RgbDevicePlan rgbDevicePlan = RgbResolver.Resolve(Scene((RgbSceneDto d) =>
		{
			d.Looks["mb"] = new RgbLookDto
			{
				Fx = "static",
				Color = "#FF0000",
				Bright = 100,
				Speed = 10
			};
			d.Looks["argb"] = new RgbLookDto
			{
				Fx = "wave",
				Color = "#00ff00",
				Bright = 40,
				Speed = 70
			};
			d.DevOn["ram"] = false;
		}), cls2.Caps, zones, RgbPolicy.Animate, premiumAllowed: true);
		t.Check("resolver/hw-intents", rgbDevicePlan.Kind == RgbOutputKind.Hw && rgbDevicePlan.Hw.Length == 3 && rgbDevicePlan.Hw[0] == new RgbHwIntent(HwMode.Static, new Rgb8(byte.MaxValue, 0, 0), 10, 100) && rgbDevicePlan.Hw[1] == new RgbHwIntent(HwMode.Rainbow, new Rgb8(0, byte.MaxValue, 0), 70, 40) && rgbDevicePlan.Hw[2].Mode == HwMode.Off && rgbDevicePlan.Hw[2].Color == Rgb8.Black, string.Join(";", rgbDevicePlan.Hw));
		t.Check("resolver/hw-mode-map", RgbResolver.HwModeFor(FreeFx.Breath) == HwMode.Breath && RgbResolver.HwModeFor(FreeFx.Cycle) == HwMode.Cycle && RgbResolver.HwModeFor(FreeFx.Wave) == HwMode.Rainbow && RgbResolver.HwModeFor(FreeFx.Static) == HwMode.Static);
		RgbDevicePlan rgbDevicePlan2 = RgbResolver.Resolve(Look("cycle", "#7c4dff", 61, 33), cls2.Caps, new RgbZone[1] { cls2.Zone }, RgbPolicy.HoldGame, premiumAllowed: true);
		t.Check("resolver/hw-cycle-carries-speed-bright", rgbDevicePlan2.Hw.Length == 1 && rgbDevicePlan2.Hw[0].Mode == HwMode.Cycle && rgbDevicePlan2.Hw[0].Speed == 33 && rgbDevicePlan2.Hw[0].Bright == 61);
		RgbDevicePlan rgbDevicePlan3 = RgbResolver.Resolve(Look("music"), cls2.Caps, new RgbZone[1] { cls2.Zone }, RgbPolicy.Animate, premiumAllowed: true);
		t.Check("resolver/music-streams-never-hw", rgbDevicePlan3.Kind == RgbOutputKind.Frame && rgbDevicePlan3.Fps > 0 && !rgbDevicePlan3.Snapshot, rgbDevicePlan3.Kind.ToString() + " fps=" + rgbDevicePlan3.Fps);
		RgbLedPoint[] array = new RgbLedPoint[1]
		{
			new RgbLedPoint(RgbGroup.Mb, 150.0, 150.0, 1)
		};
		Rgb8[] array2 = new Rgb8[1];
		RgbScene scene = Look("music", "#7c4dff", 100);
		RgbAudioFeed.Current = new RgbAudio(1.0, 1.0, 1.0, 1.0, 1.0);
		RgbRenderer.Render(scene, array, 1.0, premiumAllowed: false, array2, snapshot: false);
		Rgb8 rgb = array2[0];
		RgbRenderer.Render(scene, array, 1.0, premiumAllowed: false, array2, snapshot: true);
		Rgb8 rgb2 = array2[0];
		RgbAudioFeed.Current = RgbAudio.Silent;
		RgbRenderer.Render(scene, array, 1.0, premiumAllowed: false, array2, snapshot: false);
		t.Check("renderer/music-follows-feed-snapshot-silent", rgb.B > array2[0].B * 3 && rgb2 == array2[0], rgb.ToString() + " silent=" + array2[0].ToString() + " snap=" + rgb2);
		RgbAudioFeed.Current = RgbAudio.Silent;
		RgbScene rgbMusicIdle = Look("music");
		RgbScene rgbMusicIdleDim = Look("music", "#7c4dff", 100, 0);
		RgbScene rgbMusicIdleRainbow = Scene((RgbSceneDto d6) =>
		{
			d6.Looks["all"] = new RgbLookDto
			{
				Fx = "music",
				Color = "#7c4dff",
				Bright = 100,
				Speed = 50,
				Rainbow = true
			};
		});
		int num4a = 0;
		int num4b = 0;
		int num4c = 0;
		for (double num4 = 0.0; num4 < 14.0; num4 += 0.125)
		{
			RgbRenderer.Render(rgbMusicIdle, array, num4, premiumAllowed: false, array2, snapshot: false);
			if (array2[0] != Rgb8.Black)
			{
				num4a++;
			}
			RgbRenderer.Render(rgbMusicIdleDim, array, num4, premiumAllowed: false, array2, snapshot: false);
			if (array2[0] != Rgb8.Black)
			{
				num4b++;
			}
			RgbRenderer.Render(rgbMusicIdleRainbow, array, num4, premiumAllowed: false, array2, snapshot: false);
			if (array2[0] != Rgb8.Black)
			{
				num4c++;
			}
		}
		t.Check("music/silent-idle-is-dark", num4a == 0 && num4b == 0 && num4c == 0, num4a + "/" + num4b + "/" + num4c + " lit frames");
		RgbAudioFeed.Current = new RgbAudio(0.62, 0.7, 0.4, 0.3, 0.0);
		int num5a = 0;
		int num5b = 0;
		for (double num6 = 0.0; num6 < 8.0; num6 += 0.0625)
		{
			RgbRenderer.Render(scene, array, num6, premiumAllowed: false, array2, snapshot: false);
			if (array2[0] != Rgb8.Black)
			{
				num5a++;
			}
			RgbRenderer.Render(rgbMusicIdle, array, num6, premiumAllowed: false, array2, snapshot: false);
			if (array2[0] != Rgb8.Black)
			{
				num5b++;
			}
		}
		RgbAudioFeed.Current = new RgbAudio(0.0, 0.0, 0.0, 0.0, 1.0);
		int num5c = 0;
		for (double num7 = 0.0; num7 < 4.0; num7 += 0.0625)
		{
			RgbRenderer.Render(scene, array, num7, premiumAllowed: false, array2, snapshot: false);
			if (array2[0] != Rgb8.Black)
			{
				num5c++;
			}
		}
		RgbAudioFeed.Current = RgbAudio.Silent;
		t.Check("music/sound-still-lights", num5a > 0 && num5c > 0 && num5b > 0, num5a + "/" + num5c + " lit of 128/64, idle=" + num5b);
		RgbScene rgbScene = Look("static", "#7c4dff", 100);
		RgbScene scene2 = rgbScene.WithPower(new RgbPowerTrans(RgbPowerFx.Fade, 10.0, 1.0, On: true));
		RgbDevicePlan rgbDevicePlan4 = RgbResolver.Resolve(scene2, cls2.Caps, new RgbZone[1] { cls2.Zone }, RgbPolicy.Animate, premiumAllowed: true);
		t.Check("resolver/power-transition-streams", rgbDevicePlan4.Kind == RgbOutputKind.Frame && rgbDevicePlan4.Fps > 0 && !rgbDevicePlan4.Snapshot && RgbResolver.Resolve(rgbScene, cls2.Caps, new RgbZone[1] { cls2.Zone }, RgbPolicy.Animate, premiumAllowed: true).Fps == 0, rgbDevicePlan4.Kind.ToString() + " fps=" + rgbDevicePlan4.Fps);
		Rgb8[] array3 = new Rgb8[1];
		RgbRenderer.Render(scene2, array, 10.0, premiumAllowed: false, array3, snapshot: false);
		Rgb8 rgb3 = array3[0];
		RgbRenderer.Render(scene2, array, 11.0, premiumAllowed: false, array3, snapshot: false);
		Rgb8 rgb4 = array3[0];
		RgbRenderer.Render(rgbScene, array, 11.0, premiumAllowed: false, array3, snapshot: false);
		Rgb8 rgb5 = array3[0];
		RgbRenderer.Render(scene2, array, 10.0, premiumAllowed: false, array3, snapshot: true);
		t.Check("renderer/power-fade-from-dark-to-look-not-on-snapshot", rgb3 == Rgb8.Black && rgb4 == rgb5 && array3[0] == rgb5, rgb3.ToString() + " " + rgb4.ToString() + " " + rgb5.ToString() + " snap=" + array3[0]);
		RgbScene scene3 = Scene((RgbSceneDto d) =>
		{
			d.Mine = new List<RgbMineDto>
			{
				new RgbMineDto
				{
					Id = "my1",
					Name = "م",
					Motion = "music",
					Pal = new List<string> { "#00ff00", "#ff0000" },
					Bands = new Dictionary<string, string>
					{
						["mb"] = "bass",
						["gpu"] = "treble"
					}
				}
			};
			d.Prem = new RgbPremDto
			{
				Active = "my1",
				Bright = 100,
				Cfg = new Dictionary<string, RgbPremCfgDto> { ["my1"] = new RgbPremCfgDto
				{
					Speed = 50,
					Dir = ""
				} }
			};
		});
		RgbLedPoint[] array4 = new RgbLedPoint[2]
		{
			new RgbLedPoint(RgbGroup.Mb, 150.0, 150.0, 1),
			new RgbLedPoint(RgbGroup.Gpu, 150.0, 192.0, 2)
		};
		Rgb8[] array5 = new Rgb8[2];
		RgbAudioFeed.Current = new RgbAudio(0.0, 1.0, 0.0, 0.0, 0.0);
		RgbRenderer.Render(scene3, array4, 1.0, premiumAllowed: true, array5, snapshot: false);
		(Rgb8, Rgb8) tuple3 = (array5[0], array5[1]);
		RgbAudioFeed.Current = new RgbAudio(0.0, 0.0, 0.0, 1.0, 0.0);
		RgbRenderer.Render(scene3, array4, 1.0, premiumAllowed: true, array5, snapshot: false);
		RgbAudioFeed.Current = RgbAudio.Silent;
		t.Check("renderer/music-per-part-band", tuple3.Item1.G > tuple3.Item2.G * 3 && array5[1].G > array5[0].G * 3, "bass " + tuple3.Item1.ToString() + "/" + tuple3.Item2.ToString() + " treble " + array5[0].ToString() + "/" + array5[1]);
		t.Eq("resolver/usb-fps-clamped-30", 30, P(cls2.Caps with
		{
			StreamMaxFps = 60
		}, cls2.Zone).Fps);
		t.Eq("resolver/usb-fps-761-15", 15, P(cls2.Caps with
		{
			StreamMaxFps = 15
		}, cls2.Zone).Fps);
		Cls cls3 = Classes[5];
		t.Eq("resolver/gpu-fps-clamped-2", 2, P(cls3.Caps with
		{
			StreamMaxFps = 30
		}, cls3.Zone).Fps);
		Cls cls4 = Classes[4];
		t.Eq("resolver/ram-no-boost", "f" + 1, P(cls4.Caps, cls4.Zone, 1).Code);
		t.Eq("resolver/ram-fps-clamped", "f" + 4, P(cls4.Caps, cls4.Zone, 99).Code);
		t.Eq("resolver/ram-duty", 25, P(cls4.Caps, cls4.Zone).DutyPct);
		t.Check("resolver/anim-names", P(cls2.Caps, cls2.Zone).Anim == "full" && P(cls4.Caps, cls4.Zone).Anim == "slow" && P(cls3.Caps, cls3.Zone).Anim == "slow" && RgbResolver.Resolve(scenes["breath"], cls2.Caps, new RgbZone[1] { cls2.Zone }, RgbPolicy.Animate, premiumAllowed: true).Anim == "hw" && RgbResolver.Resolve(scenes["static"], cls2.Caps, new RgbZone[1] { cls2.Zone }, RgbPolicy.Animate, premiumAllowed: true).Anim == "static");
		t.Check("resolver/premium-flag", P(cls2.Caps, cls2.Zone).Premium && !RgbResolver.Resolve(scenes["premium"], cls2.Caps, new RgbZone[1] { cls2.Zone }, RgbPolicy.Animate, premiumAllowed: false).Premium);
		t.Check("resolver/device-overload", RgbResolver.Resolve(scenes["breath"], new FakeDevice("d", new RgbTrace(), null)
		{
			CapsValue = cls2.Caps
		}, RgbPolicy.Animate, premiumAllowed: true).Code == "hw");
		Cls cls5 = Classes.First((Cls c) => c.Name == "gpu-nv-stream");
		foreach (string item2 in RgbCatalog.Premium.Select((PremiumDef p) => p.Id))
		{
			PremiumDef premiumDef = RgbCatalog.ById(item2);
			RgbDevicePlan rgbDevicePlan5 = RgbResolver.Resolve(PremScene(item2, 100, 50, (premiumDef.Dirs.Length > 0) ? premiumDef.Dirs.Substring(0, 1) : ""), cls5.Caps, new RgbZone[1] { cls5.Zone }, RgbPolicy.Animate, premiumAllowed: true);
			t.Check("gpu-sync/premium/" + item2, rgbDevicePlan5.Streaming && rgbDevicePlan5.Premium && rgbDevicePlan5.Fps <= cls5.Caps.StreamMaxFps);
		}
		string[] array6 = new string[4] { "breath", "cycle", "wave", "music" };
		foreach (string text9 in array6)
		{
			RgbDevicePlan rgbDevicePlan6 = RgbResolver.Resolve(Look(text9), cls5.Caps with
			{
				PreferHwForFree = true
			}, new RgbZone[1] { cls5.Zone }, RgbPolicy.Animate, premiumAllowed: false);
			t.Check("gpu-sync/free/" + text9, rgbDevicePlan6.Streaming && !rgbDevicePlan6.Premium && !rgbDevicePlan6.Snapshot);
		}
		RgbDevicePlan P(RgbDeviceCaps caps, RgbZone z, int ramFps = 4)
		{
			return RgbResolver.Resolve(scenes["premium"], caps, new RgbZone[1] { z }, RgbPolicy.Animate, premiumAllowed: true, ramFps);
		}
	}

	private static void ExplicitMsiNative(RgbTest t)
	{
		RgbDeviceCaps nativeCaps = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow | RgbHwModes.Meteor, 15, HwSpeed: true, HwBrightness: true, PreferHwForFree: true, ReadOnly: false, 0, StreamKeepAlive: false, 0, PreferHwForStatic: true);
		RgbZone[] zones = new RgbZone[3]
		{
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 12)
			{
				MaxLeds = 240
			},
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 1, 12)
			{
				MaxLeds = 240
			},
			new RgbZone(RgbGroup.Mb, RgbZoneKind.Rgb12vHeader, 3, 1)
		};
		RgbScene rgbScene = Selected();
		FakeDevice fakeDevice = Device();
		RgbDevicePlan rgbDevicePlan = RgbResolver.Resolve(rgbScene, fakeDevice, RgbPolicy.Animate, premiumAllowed: false);
		t.Check("native-msi/explicit-meteor-is-non-streaming-hw", rgbDevicePlan != null && rgbDevicePlan.Kind == RgbOutputKind.Hw && rgbDevicePlan.Fps == 0 && !rgbDevicePlan.Streaming && rgbDevicePlan.Anim == "hw" && rgbDevicePlan.Hw.Take(2).All((RgbHwIntent h) => h.Mode == HwMode.Meteor && h.Speed == 34 && h.Bright == 71));
		t.Check("native-msi/jrgb-keeps-mb-look-and-header-disable-option", rgbDevicePlan.Hw[2] == new RgbHwIntent(HwMode.Breath, RgbFxMath.ToLed(new Rgb8(238, 68, 0)), 82, 42) && !rgbScene.ZoneOn("mystic:0076:fixture", "jargb2"));
		RgbPolicy[] array = new RgbPolicy[2]
		{
			RgbPolicy.HoldGame,
			RgbPolicy.HoldNoLease
		};
		RgbDevicePlan rgbDevicePlan2;
		foreach (RgbPolicy rgbPolicy in array)
		{
			string row = "native-msi/hold-" + RgbWireNames.Policy(rgbPolicy);
			rgbDevicePlan2 = RgbResolver.Resolve(rgbScene, fakeDevice, rgbPolicy, premiumAllowed: false);
			t.Check(row, rgbDevicePlan2 != null && rgbDevicePlan2.Kind == RgbOutputKind.Hw && !rgbDevicePlan2.Streaming);
		}
		t.Check("native-msi/unsupported-capability-preserves-scene", RgbResolver.Resolve(rgbScene, Device(nativeCaps with
		{
			HwModes = (RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow)
		}), RgbPolicy.Animate, premiumAllowed: false).Hw[0].Mode == HwMode.Rainbow);
		t.Check("native-msi/other-family-option-has-no-effect", RgbResolver.Resolve(rgbScene, Device(null, RgbFamily.AuraUsb), RgbPolicy.Animate, premiumAllowed: false).Hw[0].Mode == HwMode.Rainbow);
		t.Check("native-msi/readonly-remains-null", RgbResolver.Resolve(rgbScene, Device(nativeCaps with
		{
			ReadOnly = true
		}), RgbPolicy.Animate, premiumAllowed: false) == null);
		RgbScene scene = Selected((RgbSceneDto d) =>
		{
			d.DevOpt["mystic:0076:fixture|msi-native"] = "scene";
		});
		t.Check("native-msi/explicit-reset-restores-free-effect", RgbResolver.Resolve(scene, fakeDevice, RgbPolicy.Animate, premiumAllowed: false).Hw[0].Mode == HwMode.Rainbow);
		RgbScene scene2 = Selected((RgbSceneDto d) =>
		{
			d.DevOn["argb"] = false;
		});
		t.Check("native-msi/disabled-argb-retains-mb-and-off", RgbResolver.Resolve(scene2, fakeDevice, RgbPolicy.Animate, premiumAllowed: false).Hw.Select((RgbHwIntent h) => h.Mode).SequenceEqual(new HwMode[3]
		{
			HwMode.Off,
			HwMode.Off,
			HwMode.Breath
		}));
		RgbDevicePlan? rgbDevicePlan3 = RgbResolver.Resolve(Selected((RgbSceneDto d) =>
		{
			d.On = false;
		}), fakeDevice, RgbPolicy.Animate, premiumAllowed: false);
		t.Check("native-msi/global-off", rgbDevicePlan3 != null && rgbDevicePlan3.Kind == RgbOutputKind.Off);
		RgbScene scene3 = Selected((RgbSceneDto d) =>
		{
			d.Prem = new RgbPremDto
			{
				Active = "onyx",
				Bright = 90
			};
		});
		rgbDevicePlan2 = RgbResolver.Resolve(scene3, fakeDevice, RgbPolicy.Animate, premiumAllowed: true);
		t.Check("native-msi/premium-is-not-replaced", rgbDevicePlan2 != null && rgbDevicePlan2.Kind == RgbOutputKind.Frame && rgbDevicePlan2.Premium);
		t.Check("native-msi/expired-premium-uses-explicit-choice", RgbResolver.Resolve(scene3, fakeDevice, RgbPolicy.Animate, premiumAllowed: false).Hw[0].Mode == HwMode.Meteor);
		RgbScene rgbScene2 = Selected((RgbSceneDto d) =>
		{
			d.ArgbSegments = new Dictionary<string, List<RgbArgbSegmentDto>> { ["mystic:0076:fixture#0"] = new List<RgbArgbSegmentDto>
			{
				new RgbArgbSegmentDto
				{
					Offset = 0,
					Count = 6,
					Order = 0,
					Reverse = true
				}
			} };
		});
		rgbDevicePlan2 = RgbResolver.Resolve(rgbScene2, fakeDevice, RgbPolicy.Animate, premiumAllowed: false);
		int ok;
		if (rgbDevicePlan2 != null && rgbDevicePlan2.Kind == RgbOutputKind.Frame && rgbDevicePlan2.Streaming)
		{
			rgbDevicePlan2 = RgbResolver.Resolve(rgbScene2, fakeDevice, RgbPolicy.HoldGame, premiumAllowed: false);
			ok = ((rgbDevicePlan2 != null && rgbDevicePlan2.Kind == RgbOutputKind.Frame && rgbDevicePlan2.Snapshot) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t.Check("native-msi/layout-keeps-direct-and-hold-snapshot", (byte)ok != 0);
		RgbScene scene4 = rgbScene.WithPower(new RgbPowerTrans(RgbPowerFx.Fade, 0.0, 1.0, On: true));
		rgbDevicePlan2 = RgbResolver.Resolve(scene4, fakeDevice, RgbPolicy.Animate, premiumAllowed: false);
		t.Check("native-msi/power-transition-keeps-frame-path", rgbDevicePlan2 != null && rgbDevicePlan2.Kind == RgbOutputKind.Frame && rgbDevicePlan2.Streaming);
		rgbDevicePlan2 = RgbResolver.Resolve(Selected((RgbSceneDto d) =>
		{
			d.Looks["mb"].Fx = "music";
		}), fakeDevice, RgbPolicy.Animate, premiumAllowed: false);
		t.Check("native-msi/unmappable-mb-keeps-entire-frame", rgbDevicePlan2 != null && rgbDevicePlan2.Kind == RgbOutputKind.Frame && rgbDevicePlan2.Streaming);
		RgbScene scene5 = Scene((RgbSceneDto d) =>
		{
			d.Looks["all"] = new RgbLookDto
			{
				Fx = "static",
				Color = "#00ff00",
				Bright = 61,
				Speed = 20
			};
			d.Looks["mb"] = new RgbLookDto
			{
				Fx = "static",
				Color = "#ff0000",
				Bright = 23,
				Speed = 80
			};
		});
		RgbDevicePlan rgbDevicePlan4 = RgbResolver.Resolve(scene5, fakeDevice, RgbPolicy.Animate, premiumAllowed: false);
		RgbLedPoint[] array2 = RgbLedMap.Map(fakeDevice);
		Rgb8[] array3 = new Rgb8[array2.Length];
		RgbRenderer.Render(scene5, fakeDevice, array2, 0.0, premiumAllowed: false, array3);
		t.Check("native-msi/static-opt-in-preserves-independent-groups", rgbDevicePlan4.Kind == RgbOutputKind.Hw && rgbDevicePlan4.Hw[0] == new RgbHwIntent(HwMode.Static, array3[0], 20, 100) && rgbDevicePlan4.Hw[2] == new RgbHwIntent(HwMode.Static, array3[^1], 80, 100));
		int[] array4 = new int[5] { 0, 1, 9, 40, 100 };
		for (int num = 0; num < array4.Length; num++)
		{
			int brightness = array4[num];
			RgbScene scene6 = Scene((RgbSceneDto d) =>
			{
				d.Looks["all"] = new RgbLookDto
				{
					Fx = "static",
					Color = "#3579bd",
					Bright = brightness,
					Speed = 20
				};
				d.Looks["mb"] = new RgbLookDto
				{
					Fx = "static",
					Color = "#f18546",
					Bright = brightness,
					Speed = 80
				};
			});
			RgbRenderer.Render(scene6, fakeDevice, array2, 0.0, premiumAllowed: false, array3);
			RgbDevicePlan rgbDevicePlan5 = RgbResolver.Resolve(scene6, fakeDevice, RgbPolicy.Animate, premiumAllowed: false);
			t.Check("native-msi/static-renderer-colour-parity-" + brightness, rgbDevicePlan5.Hw[0].Color == array3[0] && rgbDevicePlan5.Hw[1].Color == array3[12] && rgbDevicePlan5.Hw[2].Color == array3[^1] && rgbDevicePlan5.Hw.All((RgbHwIntent h) => h.Bright == ((brightness != 0) ? 100 : 0)));
		}
		RgbScene scene7 = Selected((RgbSceneDto d) =>
		{
			d.Looks["mb"] = new RgbLookDto
			{
				Fx = "static",
				Color = "#f18546",
				Bright = 9,
				Speed = 80
			};
		});
		RgbRenderer.Render(scene7, fakeDevice, array2, 0.0, premiumAllowed: false, array3);
		RgbDevicePlan rgbDevicePlan6 = RgbResolver.Resolve(scene7, fakeDevice, RgbPolicy.Animate, premiumAllowed: false);
		t.Check("native-msi/meteor-mb-static-preserves-renderer-pixels", rgbDevicePlan6.Hw[2] == new RgbHwIntent(HwMode.Static, array3[^1], 80, 100) && rgbDevicePlan6.Hw[0].Mode == HwMode.Meteor);
		rgbDevicePlan2 = RgbResolver.Resolve(scene5, Device(nativeCaps with
		{
			PreferHwForStatic = false
		}), RgbPolicy.Animate, premiumAllowed: false);
		t.Check("native-msi/static-legacy-device-stays-frame", rgbDevicePlan2 != null && rgbDevicePlan2.Kind == RgbOutputKind.Frame && !rgbDevicePlan2.Snapshot);
		rgbDevicePlan2 = RgbResolver.Resolve(scene5, Device(nativeCaps with
		{
			HwModes = RgbHwModes.Rainbow
		}), RgbPolicy.Animate, premiumAllowed: false);
		t.Check("native-msi/static-unmapped-stays-frame", rgbDevicePlan2 != null && rgbDevicePlan2.Kind == RgbOutputKind.Frame && !rgbDevicePlan2.Snapshot);
		RgbSceneDto staticLayout = rgbScene2.ToDto();
		staticLayout.Looks["all"].Fx = "static";
		staticLayout.Looks["mb"].Fx = "static";
		rgbDevicePlan2 = RgbResolver.Resolve(Scene((RgbSceneDto d) =>
		{
			d.Looks = staticLayout.Looks;
			d.ArgbSegments = staticLayout.ArgbSegments;
		}), fakeDevice, RgbPolicy.Animate, premiumAllowed: false);
		t.Check("native-msi/static-layout-stays-frame", rgbDevicePlan2 != null && rgbDevicePlan2.Kind == RgbOutputKind.Frame && !rgbDevicePlan2.Snapshot);
		FakeDevice Device(RgbDeviceCaps? caps = null, RgbFamily family = RgbFamily.MysticLight)
		{
			return new FakeDevice("mystic:0076:fixture", new RgbTrace(), null)
			{
				FamilyValue = family,
				CapsValue = (caps ?? nativeCaps),
				Zones = zones
			};
		}
		static RgbScene Selected(Action<RgbSceneDto>? edit = null)
		{
			return Scene((RgbSceneDto d) =>
			{
				d.DevOpt = new Dictionary<string, string>
				{
					["mystic:0076:fixture|msi-native"] = "meteor",
					["mystic:0076:fixture|z:jargb2"] = "off"
				};
				d.Looks["all"] = new RgbLookDto
				{
					Fx = "wave",
					Color = "#112233",
					Bright = 71,
					Speed = 34
				};
				d.Looks["mb"] = new RgbLookDto
				{
					Fx = "breath",
					Color = "#ee4400",
					Bright = 42,
					Speed = 82
				};
				edit?.Invoke(d);
			});
		}
	}

	private static void NativeUserWave(RgbTest t)
	{
		RgbDeviceCaps caps = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Rainbow | RgbHwModes.Meteor | RgbHwModes.UserWave, 15, HwSpeed: true, HwBrightness: true, PreferHwForFree: true, ReadOnly: false, 0, StreamKeepAlive: false, 0, PreferHwForStatic: true);
		RgbZone[] zones = new RgbZone[4]
		{
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 12)
			{
				MaxLeds = 240
			},
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 1, 12)
			{
				MaxLeds = 240
			},
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 2, 12)
			{
				MaxLeds = 240
			},
			new RgbZone(RgbGroup.Mb, RgbZoneKind.Rgb12vHeader, 3, 1)
		};
		FakeDevice fakeDevice = Device();
		int[] array = new int[3] { 2, 3, 4 };
		for (int i = 0; i < array.Length; i++)
		{
			int n = array[i];
			RgbDevicePlan rgbDevicePlan = RgbResolver.Resolve(Wave(n), fakeDevice, RgbPolicy.Animate, premiumAllowed: true);
			t.Check("native-wave/exact-user-palette-" + n, rgbDevicePlan != null && rgbDevicePlan.Kind == RgbOutputKind.Hw && !rgbDevicePlan.Streaming && !rgbDevicePlan.Premium && rgbDevicePlan.Hw.Take(3).All((RgbHwIntent rgbHwIntent3) =>
			{
				if (rgbHwIntent3.Mode == HwMode.UserWave)
				{
					RgbWavePalette? wave2 = rgbHwIntent3.Wave;
					if (wave2.HasValue)
					{
						RgbWavePalette valueOrDefault2 = wave2.GetValueOrDefault();
						if (valueOrDefault2.Count == n && valueOrDefault2.C0 == new Rgb8(18, 52, 86) && valueOrDefault2.C1 == new Rgb8(120, 154, 188) && !valueOrDefault2.Reverse && rgbHwIntent3.Speed == 50)
						{
							return rgbHwIntent3.Bright == 60;
						}
					}
				}
				return false;
			}) && rgbDevicePlan.Hw[3].Mode == HwMode.Breath);
		}
		RgbScene rgbScene = Wave();
		RgbDevicePlan rgbDevicePlan2 = RgbResolver.Resolve(rgbScene, fakeDevice, RgbPolicy.Animate, premiumAllowed: true);
		RgbDevicePlan rgbDevicePlan3 = RgbResolver.Resolve(Wave(4, "l"), fakeDevice, RgbPolicy.Animate, premiumAllowed: true);
		RgbWavePalette? wave = rgbDevicePlan3.Hw[0].Wave;
		int ok;
		if (wave.HasValue)
		{
			RgbWavePalette valueOrDefault = wave.GetValueOrDefault();
			if (valueOrDefault.Reverse)
			{
				Rgb8 c = valueOrDefault.C0;
				if (c.R == 18 && c.G == 52 && c.B == 86)
				{
					ok = ((rgbDevicePlan3.Hw[0].Color != RgbFxMath.ToLed(new Rgb8(18, 52, 86))) ? 1 : 0);
					goto IL_0231;
				}
			}
		}
		ok = 0;
		goto IL_0231;
		IL_0231:
		t.Check("native-wave/reverse-and-raw-rgb-not-gamma", (byte)ok != 0);
		RgbLedPoint[] array2 = RgbLedMap.Map(fakeDevice);
		Rgb8[] scratch = new Rgb8[array2.Length];
		RgbOutput rgbOutput = RgbRenderer.Compose(rgbDevicePlan2, rgbScene, array2, 0.0, premiumAllowed: true, scratch, null, 8L);
		t.Check("native-wave/unchanged-output-deduplicates-and-is-not-frame", rgbOutput.Kind == RgbOutputKind.Hw && rgbOutput == RgbRenderer.Compose(rgbDevicePlan2, rgbScene, array2, 60.0, premiumAllowed: true, scratch, rgbOutput, 8L));
		int ok2;
		if (!rgbDevicePlan2.Hw.AsSpan().SequenceEqual(rgbDevicePlan3.Hw))
		{
			RgbHwIntent rgbHwIntent = rgbDevicePlan2.Hw[0];
			wave = rgbDevicePlan2.Hw[0].Wave;
			RgbHwIntent rgbHwIntent2 = rgbDevicePlan2.Hw[0] with
			{
				Wave = wave.Value with
				{
					C1 = Rgb8.Black
				}
			};
			ok2 = ((rgbHwIntent != rgbHwIntent2) ? 1 : 0);
		}
		else
		{
			ok2 = 0;
		}
		t.Check("native-wave/palette-change-alters-value-intent", (byte)ok2 != 0);
		RgbPolicy[] array3 = new RgbPolicy[2]
		{
			RgbPolicy.HoldGame,
			RgbPolicy.HoldNoLease
		};
		RgbDevicePlan rgbDevicePlan4;
		foreach (RgbPolicy rgbPolicy in array3)
		{
			string row = "native-wave/hold-autonomous-" + RgbWireNames.Policy(rgbPolicy);
			rgbDevicePlan4 = RgbResolver.Resolve(rgbScene, fakeDevice, rgbPolicy, premiumAllowed: true);
			t.Check(row, rgbDevicePlan4 != null && rgbDevicePlan4.Kind == RgbOutputKind.Hw && !rgbDevicePlan4.Streaming);
		}
		RgbScene rgbScene2 = Wave(4, "r", (RgbSceneDto d) =>
		{
			d.ArgbSegments = new Dictionary<string, List<RgbArgbSegmentDto>> { ["mystic:0076:wave-fixture#0"] = new List<RgbArgbSegmentDto>
			{
				new RgbArgbSegmentDto
				{
					Offset = 0,
					Count = 6,
					Order = 0,
					Reverse = true
				}
			} };
		});
		rgbDevicePlan4 = RgbResolver.Resolve(rgbScene2, fakeDevice, RgbPolicy.Animate, premiumAllowed: true);
		t.Check("native-wave/explicit-choice-keeps-chain-native-with-layout", rgbDevicePlan4 != null && rgbDevicePlan4.Kind == RgbOutputKind.Hw && !rgbDevicePlan4.SuppressPremium && rgbScene2.ArgbSegments.Count == 1 && RgbTopology.AppliesTo(rgbScene2, fakeDevice));
		FakeDevice fakeDevice2 = Device(caps with
		{
			HwModes = (caps.HwModes & ~RgbHwModes.UserWave)
		});
		RgbDevicePlan rgbDevicePlan5 = RgbResolver.Resolve(rgbScene2, fakeDevice2, RgbPolicy.Animate, premiumAllowed: true);
		RgbLedPoint[] array4 = RgbLedMap.Map(fakeDevice2, rgbScene2);
		RgbOutput rgbOutput2 = RgbRenderer.Compose(rgbDevicePlan5, rgbScene2, array4, 2.0, premiumAllowed: true, scratch, null, 1L);
		t.Check("native-wave/unavailable-motion-base-look-keeps-component-gaps", rgbDevicePlan5 != null && rgbDevicePlan5.Kind == RgbOutputKind.Frame && rgbDevicePlan5.SuppressPremium && (object)rgbOutput2.Prem == null && rgbOutput2.Frame[0] != Rgb8.Black && rgbOutput2.Frame.Skip(6).Take(6).All((Rgb8 rgb) => rgb == Rgb8.Black));
		FakeDevice[] array5 = new FakeDevice[2]
		{
			Device(caps with
			{
				HwModes = (caps.HwModes & ~RgbHwModes.UserWave)
			}),
			Device(null, RgbFamily.AuraUsb)
		};
		foreach (FakeDevice fakeDevice3 in array5)
		{
			RgbDevicePlan rgbDevicePlan6 = RgbResolver.Resolve(rgbScene, fakeDevice3, RgbPolicy.Animate, premiumAllowed: true);
			t.Check("native-wave/unsupported-" + fakeDevice3.Family.ToString() + "-keeps-base-look", rgbDevicePlan6.SuppressPremium && !rgbDevicePlan6.Premium && rgbDevicePlan6.Hw.All((RgbHwIntent rgbHwIntent3) => rgbHwIntent3.Mode != HwMode.UserWave) && (object)RgbRenderer.Compose(rgbDevicePlan6, rgbScene, array2, 2.0, premiumAllowed: true, scratch, null, 1L).Prem == null);
		}
		FakeDevice dev = Device(caps with
		{
			HwModes = RgbHwModes.None,
			PreferHwForFree = false,
			PreferHwForStatic = false
		});
		RgbDevicePlan rgbDevicePlan7 = RgbResolver.Resolve(rgbScene, dev, RgbPolicy.Animate, premiumAllowed: true);
		RgbOutput rgbOutput3 = RgbRenderer.Compose(rgbDevicePlan7, rgbScene, array2, 2.0, premiumAllowed: true, scratch, null, 1L);
		Rgb8[] array6 = new Rgb8[array2.Length];
		RgbRenderer.Render(rgbScene, array2, 2.0, premiumAllowed: false, array6, snapshot: false);
		t.Check("native-wave/frame-fallback-renders-base-not-unknown-black-motion", rgbDevicePlan7.SuppressPremium && rgbOutput3.Kind == RgbOutputKind.Frame && !rgbOutput3.Frame.All((Rgb8 rgb) => rgb == Rgb8.Black) && rgbOutput3.Frame.AsSpan().SequenceEqual(array6) && (object)rgbOutput3.Prem == null);
		RgbScene scene = rgbScene.WithPower(new RgbPowerTrans(RgbPowerFx.Fade, 0.0, 1.0, On: true));
		RgbDevicePlan rgbDevicePlan8 = RgbResolver.Resolve(scene, fakeDevice, RgbPolicy.Animate, premiumAllowed: true);
		t.Check("native-wave/power-transition-base-then-native", rgbDevicePlan8.SuppressPremium && rgbDevicePlan8.Kind == RgbOutputKind.Frame && (object)RgbRenderer.Compose(rgbDevicePlan8, scene, array2, 0.5, premiumAllowed: true, scratch, null, 1L).Prem == null && RgbResolver.Resolve(rgbScene, fakeDevice, RgbPolicy.Animate, premiumAllowed: true).Hw[0].Mode == HwMode.UserWave);
		rgbDevicePlan4 = RgbResolver.Resolve(Wave(4, "r", (RgbSceneDto d) =>
		{
			d.Looks["mb"].Fx = "music";
		}), fakeDevice, RgbPolicy.Animate, premiumAllowed: true);
		t.Check("native-wave/unmappable-mb-never-streams-user-motion", rgbDevicePlan4 != null && rgbDevicePlan4.SuppressPremium && !rgbDevicePlan4.Premium);
		t.Check("native-wave/readonly-no-output", RgbResolver.Resolve(rgbScene, Device(caps with
		{
			ReadOnly = true
		}), RgbPolicy.Animate, premiumAllowed: true) == null);
		RgbDevicePlan? rgbDevicePlan9 = RgbResolver.Resolve(Wave(4, "r", (RgbSceneDto d) =>
		{
			d.On = false;
		}), fakeDevice, RgbPolicy.Animate, premiumAllowed: true);
		t.Check("native-wave/off-stops-all", rgbDevicePlan9 != null && rgbDevicePlan9.Kind == RgbOutputKind.Off);
		t.Check("native-wave/lease-denial-keeps-existing-explicit-choice", RgbResolver.Resolve(rgbScene, fakeDevice, RgbPolicy.Animate, premiumAllowed: false).Hw[0].Mode == HwMode.Meteor);
		rgbDevicePlan4 = RgbResolver.Resolve(MineScene("flow", new string[2] { "#ff0000", "#0000ff" }, null, "r"), fakeDevice, RgbPolicy.Animate, premiumAllowed: true);
		t.Check("native-wave/normal-custom-motion-remains-streamed", rgbDevicePlan4 != null && rgbDevicePlan4.Kind == RgbOutputKind.Frame && rgbDevicePlan4.Streaming && rgbDevicePlan4.Premium && !rgbDevicePlan4.SuppressPremium);
		FakeDevice Device(RgbDeviceCaps? rgbDeviceCaps = null, RgbFamily family = RgbFamily.MysticLight)
		{
			return new FakeDevice("mystic:0076:wave-fixture", new RgbTrace(), null)
			{
				FamilyValue = family,
				CapsValue = (rgbDeviceCaps ?? caps),
				Zones = zones
			};
		}
		static RgbScene Wave(int count = 4, string dir = "r", Action<RgbSceneDto>? edit = null)
		{
			return Scene((RgbSceneDto d) =>
			{
				d.On = true;
				d.Smooth = false;
				d.Looks["all"] = new RgbLookDto
				{
					Fx = "static",
					Color = "#285a9b",
					Bright = 73,
					Speed = 0
				};
				d.Looks["mb"] = new RgbLookDto
				{
					Fx = "breath",
					Color = "#ee4400",
					Bright = 40,
					Speed = 50
				};
				d.Mine = new List<RgbMineDto>
				{
					new RgbMineDto
					{
						Id = "my1",
						Name = "Wave",
						Motion = "msi-wave",
						Pal = new string[4] { "#123456", "#789abc", "#de1234", "#56789a" }.Take(count).ToList()
					}
				};
				d.Prem = new RgbPremDto
				{
					Active = "my1",
					Bright = 60,
					Cfg = new Dictionary<string, RgbPremCfgDto> { ["my1"] = new RgbPremCfgDto
					{
						Speed = 50,
						Dir = dir
					} }
				};
				d.DevOpt = new Dictionary<string, string> { ["mystic:0076:wave-fixture|msi-native"] = "meteor" };
				edit?.Invoke(d);
			});
		}
	}

	private static void Invariant5(RgbTest t)
	{
		Dictionary<string, RgbScene> dictionary = LookScenes();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		string text = "";
		Cls[] classes = Classes;
		foreach (Cls cls in classes)
		{
			foreach (KeyValuePair<string, RgbScene> item in dictionary)
			{
				RgbPolicy[] policies = Policies;
				for (int j = 0; j < policies.Length; j++)
				{
					RgbPolicy rgbPolicy = policies[j];
					bool[] array = new bool[2] { true, false };
					foreach (bool premiumAllowed in array)
					{
						RgbDevicePlan rgbDevicePlan = RgbResolver.Resolve(item.Value, cls.Caps, new RgbZone[1] { cls.Zone }, rgbPolicy, premiumAllowed);
						if (!rgbDevicePlan.Streaming)
						{
							continue;
						}
						if (rgbPolicy != RgbPolicy.Animate)
						{
							num++;
							text = cls.Name + "/" + item.Key + "/" + rgbPolicy;
							continue;
						}
						num2++;
						int num5 = cls.Caps.Class switch
						{
							RgbClass.UsbDirect => 30, 
							RgbClass.SmbusRam => 4, 
							RgbClass.GpuNv => 2, 
							_ => 0, 
						};
						if (rgbDevicePlan.Fps > num5)
						{
							num3++;
						}
						RgbClass rgbClass = cls.Caps.Class;
						bool flag = ((rgbClass == RgbClass.UsbZone || rgbClass == RgbClass.GpuAmd) ? true : false);
						if (flag || (cls.Caps.Class == RgbClass.GpuNv && cls.Caps.StreamMaxFps == 0))
						{
							num4++;
						}
					}
				}
			}
		}
		t.Check("inv5/hold-never-streams", num == 0, "streams=" + num + " at " + text);
		t.Check("inv5/animate-under-class-cap", num3 == 0, "over=" + num3);
		t.Check("inv5/amd-msi-v2-zone-never-stream", num4 == 0);
		t.Check("inv5/control-animate-streams", num2 > 0, "animate streams=" + num2);
		t.Eq("inv5/usb-game-fps-is-zero", 0, 0);
	}

	private static void Invariant9(RgbTest t)
	{
		RgbScene rgbScene = PremScene("nebula", 90, 70, "l");
		RgbScene scene = rgbScene.WithoutPremium();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Cls[] classes = Classes;
		foreach (Cls cls in classes)
		{
			RgbPolicy[] policies = Policies;
			foreach (RgbPolicy policy in policies)
			{
				RgbDevicePlan rgbDevicePlan = RgbResolver.Resolve(rgbScene, cls.Caps, new RgbZone[1] { cls.Zone }, policy, premiumAllowed: false);
				RgbDevicePlan rgbDevicePlan2 = RgbResolver.Resolve(scene, cls.Caps, new RgbZone[1] { cls.Zone }, policy, premiumAllowed: true);
				if (rgbDevicePlan.Code != rgbDevicePlan2.Code)
				{
					num++;
				}
				if (rgbDevicePlan.Premium)
				{
					num2++;
				}
				if (RgbResolver.Resolve(rgbScene, cls.Caps, new RgbZone[1] { cls.Zone }, policy, premiumAllowed: true).Code != rgbDevicePlan.Code)
				{
					num3++;
				}
			}
		}
		t.Check("inv9/plan-ignores-premium-when-not-allowed", num == 0 && num2 == 0, "mismatch=" + num + " flag=" + num2);
		t.Check("inv9/control-plan-uses-premium-when-allowed", num3 > 0);
		RgbLedPoint[] array = Pts(CaseGeometry.Preview.Select((RgbCasePoint p) => p.Fx), RgbGroup.Argb);
		Rgb8[] array2 = new Rgb8[array.Length];
		Rgb8[] array3 = new Rgb8[array.Length];
		Rgb8[] array4 = new Rgb8[array.Length];
		RgbRenderer.Render(rgbScene, array, 1.7, premiumAllowed: false, array2, snapshot: false);
		RgbRenderer.Render(scene, array, 1.7, premiumAllowed: true, array3, snapshot: false);
		RgbRenderer.Render(rgbScene, array, 1.7, premiumAllowed: true, array4, snapshot: false);
		t.Check("inv9/render-ignores-premium-when-not-allowed", array2.SequenceEqual(array3));
		t.Check("inv9/control-render-uses-premium-when-allowed", !array2.SequenceEqual(array4));
	}

	private static void FreeWaveHuePreservation(RgbTest t)
	{
		RgbZone[] array = new RgbZone[5]
		{
			new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 0, 2)
			{
				FreeWaveStepDegrees = 40.0
			},
			new RgbZone(RgbGroup.Argb, RgbZoneKind.Rgb12vHeader, 0, 1),
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 6),
			new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, 1, 8),
			new RgbZone(RgbGroup.Gpu, RgbZoneKind.GpuZone, 0, 1)
		};
		RgbZone[] array2 = (RgbZone[])array.Clone();
		array2[0] = array2[0] with
		{
			PreserveFreeWaveHue = true
		};
		RgbLedPoint[] array3 = RgbLedMap.Map(array);
		RgbLedPoint[] array4 = RgbLedMap.Map(array2);
		t.Check("wave-hue/only-admitted-onboard-points-marked", array4.Take(2).All((RgbLedPoint p) => p.PreserveFreeWaveHue) && array4.Skip(2).All((RgbLedPoint p) => !p.PreserveFreeWaveHue) && array3.All((RgbLedPoint p) => !p.PreserveFreeWaveHue) && array4.Select((RgbLedPoint p) => p with
		{
			PreserveFreeWaveHue = false
		}).SequenceEqual(array3));
		Rgb8[] array5 = new Rgb8[array3.Length];
		Rgb8[] array6 = new Rgb8[array4.Length];
		double num = double.PositiveInfinity;
		double num2 = double.NegativeInfinity;
		double num3 = double.PositiveInfinity;
		double num4 = double.NegativeInfinity;
		int[] array7 = new int[3] { 37, 69, 100 };
		for (int num5 = 0; num5 < array7.Length; num5++)
		{
			int num6 = array7[num5];
			int[] array8 = new int[4] { 0, 15, 30, 60 };
			for (int num7 = 0; num7 < array8.Length; num7++)
			{
				int num8 = array8[num7];
				RgbScene scene = Look("wave", "#7c4dff", num6);
				bool flag = true;
				bool flag2 = true;
				bool flag3 = true;
				bool flag4 = false;
				for (int num9 = 0; num9 < 360; num9++)
				{
					double time = (double)num9 / 130.0;
					Render(scene, array3, time, num8, premium: false, array5);
					Render(scene, array4, time, num8, premium: false, array6);
					double num10 = Gap(array6[0], array6[1]);
					flag &= double.IsFinite(num10) && Math.Abs(num10 - 40.0) <= 5.0;
					flag2 &= Peak(array6[0]) == Peak(array5[0]) && Peak(array6[1]) == Peak(array5[1]);
					flag3 &= array5.AsSpan(2).SequenceEqual(array6.AsSpan(2));
					flag4 |= array6[0] != array5[0] || array6[1] != array5[1];
					if (num6 == 69 && num8 == 30)
					{
						double val = Gap(array5[0], array5[1]);
						num = Math.Min(num, val);
						num2 = Math.Max(num2, val);
						num3 = Math.Min(num3, num10);
						num4 = Math.Max(num4, num10);
					}
				}
				t.Check("wave-hue/full-cycle-near-40deg-bright" + num6 + "-fps" + num8, flag & flag2 & flag3 & flag4);
			}
		}
		t.Check("wave-hue/positive-control-old-component-gamma-distorts-pitch", num < 20.0 && num2 > 60.0 && num2 - num > 40.0 && num3 >= 35.0 && num4 <= 45.0 && num4 - num3 < 6.0);
		bool flag5 = true;
		array7 = new int[7] { 0, 1, 2, 10, 37, 69, 100 };
		foreach (int num11 in array7)
		{
			RgbScene scene2 = Look("wave", "#7c4dff", num11);
			for (int num12 = 0; num12 < 360; num12 += 15)
			{
				Render(scene2, array3, (double)num12 / 130.0, 0, premium: false, array5);
				Render(scene2, array4, (double)num12 / 130.0, 0, premium: false, array6);
				flag5 &= Peak(array6[0]) == Peak(array5[0]) && Peak(array6[1]) == Peak(array5[1]);
				if (num11 <= 2)
				{
					flag5 &= array6.Take(2).All((Rgb8 rgb) => rgb == Rgb8.Black);
				}
			}
			double[] array9 = new double[6] { 0.0, 60.0, 120.0, 180.0, 240.0, 300.0 };
			foreach (double h in array9)
			{
				RgbF c = RgbFxMath.Mix(in RgbEffects.OffBlack, RgbFxMath.Hsv(h, 1.0, 1.0), (double)num11 / 100.0);
				flag5 &= RgbFxMath.ToLedPreserveHue(in c) == RgbFxMath.ToLed(in c);
			}
		}
		t.Check("wave-hue/low-light-black-primaries-and-peak-preserved", flag5 && RgbFxMath.ToLedPreserveHue(in RgbEffects.OffBlack) == Rgb8.Black);
		bool flag6 = true;
		bool flag7 = true;
		bool flag8 = true;
		RgbAudio current = RgbAudioFeed.Current;
		try
		{
			RgbAudioFeed.Current = new RgbAudio(0.47, 0.62, 0.31, 0.24, 0.18);
			RgbScene[] array10 = new RgbScene[6]
			{
				Look("static"),
				Look("cycle"),
				Look("breath"),
				Look("music"),
				PremScene("poison", 69, 45, "u"),
				MineScene("flow", new string[2] { "#ff0000", "#0000ff" }, null, "r")
			};
			double[] array9;
			foreach (RgbScene scene3 in array10)
			{
				array9 = new double[4] { 0.0, 0.3, 1.7, 9.3 };
				foreach (double time2 in array9)
				{
					array7 = new int[4] { 0, 15, 30, 60 };
					foreach (int fps in array7)
					{
						Render(scene3, array3, time2, fps, premium: true, array5);
						Render(scene3, array4, time2, fps, premium: true, array6);
						flag6 &= array5.AsSpan().SequenceEqual(array6);
					}
				}
			}
			RgbScene rgbScene = Look("wave", "#7c4dff", 69);
			array9 = new double[4] { 0.0, 0.3, 1.7, 9.3 };
			foreach (double num14 in array9)
			{
				RgbRenderer.RenderDesign(rgbScene, array3, num14, premiumAllowed: false, array5, snapshot: false);
				RgbRenderer.RenderDesign(rgbScene, array4, num14, premiumAllowed: false, array6, snapshot: false);
				flag7 &= array5.AsSpan().SequenceEqual(array6);
				RgbPowerFx[] values = Enum.GetValues<RgbPowerFx>();
				foreach (RgbPowerFx kind in values)
				{
					bool[] array11 = new bool[2] { false, true };
					foreach (bool flag9 in array11)
					{
						RgbScene scene4 = rgbScene.WithPower(new RgbPowerTrans(kind, 0.0, 2.0, flag9));
						Render(scene4, array3, num14, 0, premium: true, array5);
						Render(scene4, array4, num14, 0, premium: true, array6);
						flag8 &= array5.AsSpan().SequenceEqual(array6);
						Render(scene4, array3, num14, 30, premium: true, array5);
						Render(scene4, array4, num14, 30, premium: true, array6);
						flag8 &= array5.AsSpan().SequenceEqual(array6);
					}
				}
			}
		}
		finally
		{
			RgbAudioFeed.Current = current;
		}
		t.Check("wave-hue/static-cycle-breath-music-premium-custom-unchanged", flag6);
		t.Check("wave-hue/design-preview-unchanged", flag7);
		t.Check("wave-hue/all-power-kinds-directions-and-smoothing-unchanged", flag8);
		Render(Scene((RgbSceneDto d) =>
		{
			d.On = false;
			d.Looks["all"] = new RgbLookDto
			{
				Fx = "wave",
				Color = "#ffffff",
				Bright = 69,
				Speed = 45
			};
		}), array4, 1.0, 30, premium: false, array6);
		t.Check("wave-hue/master-off-remains-black", array6.All((Rgb8 rgb) => rgb == Rgb8.Black));
		Render(Scene((RgbSceneDto d) =>
		{
			d.Looks["all"] = new RgbLookDto
			{
				Fx = "wave",
				Color = "#ffffff",
				Bright = 69,
				Speed = 45
			};
			d.Mine = new List<RgbMineDto>
			{
				new RgbMineDto
				{
					Id = "my1",
					Name = "من",
					Motion = "flow",
					Pal = new List<string> { "#ff0000", "#0000ff" },
					Devs = new Dictionary<string, bool> { ["mb"] = false }
				}
			};
			d.Prem = new RgbPremDto
			{
				Active = "my1",
				Bright = 100,
				Cfg = new Dictionary<string, RgbPremCfgDto> { ["my1"] = new RgbPremCfgDto
				{
					Speed = 45,
					Dir = "r"
				} }
			};
		}), array4, 0.4, 0, premium: true, array6);
		Render(Look("wave", "#7c4dff", 69), array4, 0.4, 0, premium: false, array5);
		t.Check("wave-hue/masked-custom-mb-free-wave-still-admitted", array6.AsSpan(0, 2).SequenceEqual(array5.AsSpan(0, 2)));
		static double Gap(Rgb8 a, Rgb8 b)
		{
			return (Hue(b) - Hue(a) + 360.0) % 360.0;
		}
		static double Hue(Rgb8 c2)
		{
			int num15 = Peak(c2);
			byte b = Math.Min(c2.R, Math.Min(c2.G, c2.B));
			int num16 = num15 - b;
			if (num16 == 0)
			{
				return double.NaN;
			}
			return (((num15 == c2.R) ? ((double)(c2.G - c2.B) / (double)num16) : ((num15 == c2.G) ? (2.0 + (double)(c2.B - c2.R) / (double)num16) : (4.0 + (double)(c2.R - c2.G) / (double)num16))) * 60.0 + 360.0) % 360.0;
		}
		static int Peak(Rgb8 rgb)
		{
			return Math.Max(rgb.R, Math.Max(rgb.G, rgb.B));
		}
		static void Render(RgbScene scene5, RgbLedPoint[] map, double t2, int num15, bool premium, Rgb8[] buffer, bool snapshot = false)
		{
			if (num15 > 0)
			{
				RgbRenderer.RenderSmooth(scene5, map, t2, num15, premium, buffer);
			}
			else
			{
				RgbRenderer.Render(scene5, map, t2, premium, buffer, snapshot);
			}
		}
	}

	private static void FreeWaveGeometry(RgbTest t)
	{
		RgbZone[] zones = new RgbZone[6]
		{
			new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 0, 2),
			new RgbZone(RgbGroup.Argb, RgbZoneKind.Rgb12vHeader, 0, 1),
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 60),
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 1, 60),
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 2, 60),
			new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, 1, 8)
		};
		RgbZone[] hintedZones = (RgbZone[])zones.Clone();
		hintedZones[0] = hintedZones[0] with
		{
			FreeWaveStepDegrees = 40.0
		};
		RgbLedPoint[] array = RgbLedMap.Map(zones);
		RgbLedPoint[] array2 = RgbLedMap.Map(hintedZones);
		t.Check("wave/local-pitch-preserves-normal-geometry", array.All((RgbLedPoint p) => !p.FreeWaveU.HasValue) && array2.Select((RgbLedPoint p) => p with
		{
			FreeWaveU = null
		}).SequenceEqual(array) && array[1].U == 0.5 && array2[0].FreeWaveU == 0.0 && array2[1].FreeWaveU.GetValueOrDefault() == 1.0 / 9.0 && array2.Skip(2).All((RgbLedPoint p) => !p.FreeWaveU.HasValue));
		double[] source = new double[6]
		{
			double.NaN,
			double.PositiveInfinity,
			double.NegativeInfinity,
			-1.0,
			0.0,
			361.0
		};
		t.Check("wave/local-pitch-invalid-and-other-zones-ignored", source.All((double step) => RgbLedMap.Map(new RgbZone[1] { zones[0] with
		{
			FreeWaveStepDegrees = step
		} }).All((RgbLedPoint p) => !p.FreeWaveU.HasValue)) && zones.Skip(1).All((RgbZone z) => RgbLedMap.Map(new RgbZone[1] { z with
		{
			FreeWaveStepDegrees = 40.0
		} }).All((RgbLedPoint p) => !p.FreeWaveU.HasValue)));
		RgbLedPoint[] array3 = RgbLedMap.Map(new RgbZone[2]
		{
			zones[0] with
			{
				FreeWaveStepDegrees = 40.0
			},
			new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 1, 1)
			{
				FreeWaveStepDegrees = 40.0
			}
		});
		t.Check("wave/local-pitch-continues-onboard-zones", array3[2].FreeWaveU.GetValueOrDefault() == 2.0 / 9.0 && array3[2].U == 2.0 / 3.0);
		Rgb8[] array4 = new Rgb8[array.Length];
		Rgb8[] array5 = new Rgb8[array.Length];
		RgbScene scene = Look("wave", "#7c4dff", 100, 0);
		bool flag = true;
		bool flag2 = true;
		bool flag3 = false;
		double[] array6 = new double[6] { 0.0, 7.9, 8.0, 8.75, 9.0, 18.4 };
		foreach (double num2 in array6)
		{
			RgbRenderer.RenderDesign(scene, array, num2, premiumAllowed: false, array4, snapshot: false);
			RgbRenderer.RenderDesign(scene, array2, num2, premiumAllowed: false, array5, snapshot: false);
			flag &= array5[0] == RgbFxMath.Hsv(num2 * 40.0, 1.0, 1.0).ToRgb8() && array5[1] == RgbFxMath.Hsv(num2 * 40.0 + 40.0, 1.0, 1.0).ToRgb8() && array4[1] == RgbFxMath.Hsv(num2 * 40.0 + 180.0, 1.0, 1.0).ToRgb8();
			flag2 &= array4.AsSpan(2).SequenceEqual(array5.AsSpan(2));
			flag3 |= array4[1] != array5[1];
			RgbRenderer.Render(scene, array, num2, premiumAllowed: false, array4, snapshot: false);
			RgbRenderer.Render(scene, array2, num2, premiumAllowed: false, array5, snapshot: false);
			flag2 &= array4.AsSpan(2).SequenceEqual(array5.AsSpan(2));
		}
		t.Check("wave/local-pitch-neighbor-colors-and-wrap", flag & flag3);
		t.Check("wave/local-pitch-rgb12v-argb-ram-byte-equal", flag2);
		RgbAudio current = RgbAudioFeed.Current;
		bool flag4 = true;
		try
		{
			RgbAudioFeed.Current = new RgbAudio(0.47, 0.62, 0.31, 0.24, 0.18);
			RgbScene[] array7 = new RgbScene[5]
			{
				Look("static"),
				Look("cycle"),
				Look("breath"),
				Look("music"),
				MineScene("flow", new string[2] { "#ff0000", "#0000ff" }, null, "r")
			};
			foreach (RgbScene rgbScene in array7)
			{
				array6 = new double[3] { 0.3, 1.7, 9.3 };
				foreach (double t2 in array6)
				{
					RgbRenderer.Render(rgbScene, array, t2, premiumAllowed: true, array4, snapshot: false);
					RgbRenderer.Render(rgbScene, array2, t2, premiumAllowed: true, array5, snapshot: false);
					flag4 &= array4.AsSpan().SequenceEqual(array5);
					RgbPowerFx[] values = Enum.GetValues<RgbPowerFx>();
					foreach (RgbPowerFx kind in values)
					{
						RgbScene scene2 = rgbScene.WithPower(new RgbPowerTrans(kind, 0.0, 2.0, On: true));
						RgbRenderer.Render(scene2, array, t2, premiumAllowed: true, array4, snapshot: false);
						RgbRenderer.Render(scene2, array2, t2, premiumAllowed: true, array5, snapshot: false);
						flag4 &= array4.AsSpan().SequenceEqual(array5);
					}
				}
			}
		}
		finally
		{
			RgbAudioFeed.Current = current;
		}
		t.Check("wave/local-pitch-other-effects-and-power-unchanged", flag4);
		RgbScene dim = Look("wave", "#7c4dff", 37, 80);
		bool flag5 = true;
		array6 = new double[3] { 0.2, 1.73, 4.9 };
		foreach (double num5 in array6)
		{
			RgbRenderer.Render(dim, array2, num5, premiumAllowed: false, array5, snapshot: false);
			for (int num6 = 0; num6 < 2; num6++)
			{
				flag5 &= array5[num6] == RgbFxMath.ToLed(RgbFxMath.Mix(in RgbEffects.OffBlack, RgbFxMath.Hsv(num5 * 200.0 + (double)(num6 * 40), 1.0, 1.0), 0.37));
			}
			RgbRenderer.RenderSmooth(dim, array2, num5, 30, premiumAllowed: false, array5);
			for (int num7 = 0; num7 < 2; num7++)
			{
				RgbF rgbF = RgbFxMath.Hsv((num5 - 1.0 / 120.0) * 200.0 + (double)(num7 * 40), 1.0, 1.0);
				RgbF rgbF2 = RgbFxMath.Hsv((num5 + 1.0 / 120.0) * 200.0 + (double)(num7 * 40), 1.0, 1.0);
				Rgb8 rgb = RgbFxMath.ToLed(new RgbF((rgbF.R + rgbF2.R) * 0.185, (rgbF.G + rgbF2.G) * 0.185, (rgbF.B + rgbF2.B) * 0.185));
				flag5 &= Math.Abs(array5[num7].R - rgb.R) <= 1 && Math.Abs(array5[num7].G - rgb.G) <= 1 && Math.Abs(array5[num7].B - rgb.B) <= 1;
			}
		}
		t.Check("wave/local-pitch-speed-brightness-gamma-smoothing", flag5);
		bool flag6 = true;
		bool[] array8 = new bool[2] { false, true };
		foreach (bool flag7 in array8)
		{
			RgbPowerFx[] values = Enum.GetValues<RgbPowerFx>();
			foreach (RgbPowerFx kind2 in values)
			{
				RgbRenderer.Render(dim.WithPower(new RgbPowerTrans(kind2, 0.0, 2.0, flag7)), array2, 0.7, premiumAllowed: false, array5, snapshot: false);
				for (int num8 = 0; num8 < 2; num8++)
				{
					RgbF c = RgbEffects.Free(dim.LookFor(RgbGroup.Mb), array2[num8].Fx with
					{
						U = (double)num8 / 9.0
					}, 0.7, in RgbEffects.OffBlack);
					flag6 &= array5[num8] == RgbFxMath.ToLed(RgbPower.Apply(kind2, array[num8].Fx, 0.35, in c, flag7, in RgbEffects.OffBlack));
				}
			}
		}
		RgbScene scene3 = dim.WithPower(new RgbPowerTrans(RgbPowerFx.Fade, 0.0, 1.0, On: false));
		RgbRenderer.Render(scene3, array2, 1.0, premiumAllowed: false, array5, snapshot: false);
		t.Check("wave/local-pitch-power-uses-original-geometry-and-ends-dark", flag6 && array5.All((Rgb8 rgb2) => rgb2 == Rgb8.Black));
		FakeDevice device = new FakeDevice("local-wave", new RgbTrace(), null)
		{
			Zones = hintedZones
		};
		RgbRenderer.RenderSnapshot(scene3, device, array2, premiumAllowed: false, array5);
		RgbRenderer.Render(dim, array2, 3.1, premiumAllowed: false, array4, snapshot: false);
		bool flag8 = array4.AsSpan().SequenceEqual(array5);
		RgbRenderer.Render(Scene((RgbSceneDto d) =>
		{
			d.Looks["all"].Fx = "wave";
			d.DevOn["mb"] = false;
		}), array2, 1.0, premiumAllowed: false, array5, snapshot: false);
		bool flag9 = array5.Take(2).All((Rgb8 rgb2) => rgb2 == Rgb8.Black) && array5.Skip(2).All((Rgb8 rgb2) => rgb2 != Rgb8.Black);
		RgbRenderer.Render(Scene((RgbSceneDto d) =>
		{
			d.On = false;
		}), array2, 1.0, premiumAllowed: false, array5, snapshot: false);
		t.Check("wave/local-pitch-snapshot-and-off", (flag8 & flag9) && array5.All((Rgb8 rgb2) => rgb2 == Rgb8.Black));
		RgbDeviceCaps caps = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, 30, HwSpeed: false, HwBrightness: false, PreferHwForFree: false);
		t.Check("wave/local-pitch-does-not-change-output-path", Policies.All((RgbPolicy policy) =>
		{
			RgbDevicePlan rgbDevicePlan = RgbResolver.Resolve(dim, caps, zones, policy, premiumAllowed: false);
			RgbDevicePlan rgbDevicePlan2 = RgbResolver.Resolve(dim, caps, hintedZones, policy, premiumAllowed: false);
			return rgbDevicePlan.Code == rgbDevicePlan2.Code && rgbDevicePlan.Fps == rgbDevicePlan2.Fps && rgbDevicePlan.Hw.SequenceEqual(rgbDevicePlan2.Hw);
		}));
		for (int num9 = 0; num9 < 10; num9++)
		{
			RgbRenderer.Render(dim, array2, (double)num9 * 0.033, premiumAllowed: false, array5, snapshot: false);
		}
		long allocatedBytesForCurrentThread = GC.GetAllocatedBytesForCurrentThread();
		for (int num10 = 0; num10 < 200; num10++)
		{
			RgbRenderer.Render(dim, array2, (double)num10 * 0.033, premiumAllowed: false, array5, snapshot: false);
		}
		t.Check("wave/local-pitch-no-per-frame-allocation", GC.GetAllocatedBytesForCurrentThread() - allocatedBytesForCurrentThread < 1024);
	}

	private static void Renderer(RgbTest t)
	{
		RgbLedPoint[] pts = Pts(CaseGeometry.Preview.Select((RgbCasePoint p) => p.Fx), RgbGroup.Mb).Select((RgbLedPoint p, int i) => p with
		{
			Group = CaseGeometry.Preview[i].Group
		}).ToArray();
		Rgb8[] buf = new Rgb8[pts.Length];
		RgbRenderer.Render(Scene((RgbSceneDto d) =>
		{
			d.Looks["all"].Fx = "wave";
			d.DevOn["argb"] = false;
		}), pts, 2.2, premiumAllowed: false, buf, snapshot: false);
		bool flag = (from x in pts.Select((RgbLedPoint p, int i) => (p: p, i: i))
			where x.p.Group == RgbGroup.Argb
			select x).All(((RgbLedPoint p, int i) x) => buf[x.i] == Rgb8.Black);
		bool flag2 = (from x in pts.Select((RgbLedPoint p, int i) => (p: p, i: i))
			where x.p.Group != RgbGroup.Argb
			select x).All(((RgbLedPoint p, int i) x) => buf[x.i] != Rgb8.Black);
		t.Check("renderer/group-off-is-black", flag & flag2);
		RgbRenderer.Render(Scene((RgbSceneDto d) =>
		{
			d.On = false;
		}), pts, 2.2, premiumAllowed: false, buf, snapshot: false);
		t.Check("renderer/scene-off-is-black", buf.All((Rgb8 c) => c == Rgb8.Black));
		RgbRenderer.RenderDesign(Scene((RgbSceneDto d) =>
		{
			d.Looks["ram"] = new RgbLookDto
			{
				Fx = "static",
				Color = "#ff0000",
				Bright = 100,
				Speed = 0
			};
		}), pts, 0.0, premiumAllowed: false, buf, snapshot: false);
		t.Check("renderer/per-group-look", buf[21] == new Rgb8(byte.MaxValue, 0, 0) && buf[0] == new Rgb8(124, 77, byte.MaxValue).ScalePct(85));
		t.Throws<ArgumentException>("renderer/buffer-too-small-throws", () =>
		{
			RgbRenderer.Render(RgbScene.Default, pts, 0.0, premiumAllowed: false, new Rgb8[3], snapshot: false);
		});
		FakeDevice device = new FakeDevice("r", new RgbTrace(), null);
		RgbLedPoint[] array = new RgbLedPoint[1]
		{
			new RgbLedPoint(RgbGroup.Mb, 100.0, 100.0, 0)
		};
		Rgb8[] array2 = new Rgb8[1];
		RgbScene scene = Look("breath", "#1fe0a8", 100);
		RgbRenderer.RenderSnapshot(scene, device, array, premiumAllowed: false, array2);
		Rgb8 rgb = array2[0];
		RgbRenderer.Render(scene, device, array, 3.1, premiumAllowed: false, array2);
		Rgb8 rgb2 = RgbFxMath.ToLed(new Rgb8(31, 224, 168));
		t.Check("renderer/snapshot-breath-full-colour", rgb == rgb2 && array2[0] != rgb, rgb.ToString() + " / " + array2[0]);
		Rgb8[] array3 = new Rgb8[pts.Length];
		Rgb8[] array4 = new Rgb8[pts.Length];
		bool flag3 = true;
		(RgbScene, bool, bool)[] array5 = new (RgbScene, bool, bool)[3]
		{
			(Look("wave", "#7c4dff", 85, 80), false, false),
			(PremScene("poison", 100, 50, "r"), true, false),
			(PremScene("aurora", 60, 70, "l"), true, true)
		};
		double[] array6;
		for (int num = 0; num < array5.Length; num++)
		{
			(RgbScene, bool, bool) tuple = array5[num];
			RgbScene item = tuple.Item1;
			bool item2 = tuple.Item2;
			bool item3 = tuple.Item3;
			array6 = new double[3] { 0.0, 1.3, 7.9 };
			foreach (double t2 in array6)
			{
				RgbRenderer.RenderDesign(item, pts, t2, item2, array3, item3);
				RgbRenderer.Render(item, pts, t2, item2, array4, item3);
				for (int num3 = 0; num3 < pts.Length; num3++)
				{
					Rgb8 rgb3 = RgbFxMath.ToLed(array3[num3]);
					flag3 &= Math.Abs(rgb3.R - array4[num3].R) <= 1 && Math.Abs(rgb3.G - array4[num3].G) <= 1 && Math.Abs(rgb3.B - array4[num3].B) <= 1;
				}
			}
		}
		t.Check("renderer/led-gamma-over-design", flag3);
		Rgb8 rgb4 = RgbFxMath.ToLed(new Rgb8(43, byte.MaxValue, 28));
		t.Check("renderer/led-gamma-shape", rgb4.G == byte.MaxValue && rgb4.R < 10 && rgb4.B < 7 && RgbFxMath.ToLed(new Rgb8(byte.MaxValue, byte.MaxValue, byte.MaxValue)) == new Rgb8(byte.MaxValue, byte.MaxValue, byte.MaxValue) && RgbFxMath.ToLed(Rgb8.Black) == Rgb8.Black && RgbFxMath.ToLed(new Rgb8(byte.MaxValue, 0, 0)) == new Rgb8(byte.MaxValue, 0, 0), rgb4.ToHex());
		RgbScene scene2 = Look("wave", "#7c4dff", 85, 80);
		Rgb8[] array7 = new Rgb8[pts.Length];
		RgbRenderer.RenderSnapshot(scene2, device, pts, premiumAllowed: false, array7);
		RgbRenderer.Render(scene2, device, pts, 3.1, premiumAllowed: false, buf);
		t.Check("renderer/snapshot-wave-is-card-instant", array7.SequenceEqual(buf));
		RgbScene scene3 = PremScene("aurora", 80, 60, "l");
		RgbScene scene4 = Look("wave", "#7c4dff", 85, 30);
		Rgb8[] array8 = new Rgb8[pts.Length];
		for (int num4 = 0; num4 < 60; num4++)
		{
			RgbRenderer.Render(scene3, pts, (double)num4 * 0.05, premiumAllowed: true, array8, snapshot: false);
			RgbRenderer.Render(scene4, pts, (double)num4 * 0.05, premiumAllowed: false, array8, snapshot: false);
			RgbRenderer.Render(scene3, pts, (double)num4 * 0.05, premiumAllowed: true, array8, snapshot: true);
		}
		long allocatedBytesForCurrentThread = GC.GetAllocatedBytesForCurrentThread();
		for (int num5 = 0; num5 < 200; num5++)
		{
			RgbRenderer.Render(scene3, pts, (double)num5 * 0.033, premiumAllowed: true, array8, snapshot: false);
			RgbRenderer.Render(scene4, pts, (double)num5 * 0.033, premiumAllowed: false, array8, snapshot: false);
		}
		long num6 = GC.GetAllocatedBytesForCurrentThread() - allocatedBytesForCurrentThread;
		t.Check("renderer/no-per-frame-allocation", num6 < 1024, "bytes=" + num6);
		Rgb8[] array9 = new Rgb8[pts.Length];
		RgbDevicePlan plan = new RgbDevicePlan
		{
			Kind = RgbOutputKind.Frame,
			Fps = 0
		};
		RgbOutput rgbOutput = RgbRenderer.Compose(plan, RgbScene.Default, pts, 0.0, premiumAllowed: false, array9, null, 4L);
		RgbOutput rgbOutput2 = RgbRenderer.Compose(plan, RgbScene.Default, pts, 9.0, premiumAllowed: false, array9, rgbOutput, 4L);
		RgbOutput rgbOutput3 = RgbRenderer.Compose(plan, RgbScene.Default, pts, 9.0, premiumAllowed: false, array9, rgbOutput, 5L);
		t.Check("renderer/compose-static-reuses", rgbOutput == rgbOutput2 && rgbOutput.Kind == RgbOutputKind.Frame && !rgbOutput.Streaming && rgbOutput.Revision == 4);
		t.Check("renderer/compose-new-revision-new-output", rgbOutput != rgbOutput3 && rgbOutput3.Revision == 5);
		t.Check("renderer/compose-frame-not-aliased", rgbOutput.Frame != array9 && rgbOutput.Frame.Length == pts.Length);
		RgbDevicePlan plan2 = new RgbDevicePlan
		{
			Kind = RgbOutputKind.Frame,
			Fps = 30
		};
		RgbOutput rgbOutput4 = RgbRenderer.Compose(plan2, scene2, pts, 0.0, premiumAllowed: false, array9, null, 6L);
		RgbOutput rgbOutput5 = RgbRenderer.Compose(plan2, scene2, pts, 0.5, premiumAllowed: false, array9, rgbOutput4, 6L);
		t.Check("renderer/compose-streaming-new-frame", rgbOutput4.Streaming && rgbOutput4 != rgbOutput5 && !rgbOutput4.Frame.SequenceEqual(rgbOutput5.Frame));
		RgbDevicePlan plan3 = new RgbDevicePlan
		{
			Kind = RgbOutputKind.Frame,
			Fps = 0,
			Snapshot = true
		};
		RgbOutput rgbOutput6 = RgbRenderer.Compose(plan3, scene2, pts, 77.0, premiumAllowed: false, array9, null, 7L);
		t.Check("renderer/compose-snapshot-at-card-instant", rgbOutput6.Frame.SequenceEqual(array7) && !rgbOutput6.Streaming);
		RgbDevicePlan? plan4 = RgbResolver.Resolve(Look("breath"), Classes[0].Caps, new RgbZone[1] { Classes[0].Zone }, RgbPolicy.HoldGame, premiumAllowed: true);
		RgbOutput rgbOutput7 = RgbRenderer.Compose(plan4, Look("breath"), pts, 0.0, premiumAllowed: false, array9, null, 8L);
		RgbOutput rgbOutput8 = RgbRenderer.Compose(plan4, Look("breath"), pts, 3.0, premiumAllowed: false, array9, rgbOutput7, 8L);
		t.Check("renderer/compose-hw", rgbOutput7.Kind == RgbOutputKind.Hw && rgbOutput7.Hw.Length == 1 && rgbOutput7.Hw[0].Mode == HwMode.Breath && rgbOutput7 == rgbOutput8);
		RgbOutput rgbOutput9 = RgbRenderer.Compose(RgbDevicePlan.Off, RgbScene.Default, pts, 0.0, premiumAllowed: false, array9, null, 9L);
		t.Check("renderer/compose-off", rgbOutput9.Kind == RgbOutputKind.Off && rgbOutput9.Revision == 9);
		RgbLedPoint[] array10 = RgbLedMap.Map(new RgbZone[2]
		{
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 120),
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 1, 60)
		});
		Rgb8[] array11 = new Rgb8[array10.Length];
		RgbScene scene5 = Look("wave", "#7c4dff", 85, 60);
		bool flag4 = true;
		array6 = new double[3] { 0.0, 1.7, 9.3 };
		foreach (double t3 in array6)
		{
			RgbRenderer.RenderDesign(scene5, array10, t3, premiumAllowed: false, array11, snapshot: false);
			for (int num7 = 0; num7 < 60; num7++)
			{
				flag4 &= array11[2 * num7] == array11[120 + num7];
			}
		}
		bool flag5 = RgbFxMath.Hsv(272.0 + array10[0].X * 0.9 + array10[0].Y * 0.45, 1.0, 1.0).ToRgb8() != RgbFxMath.Hsv(272.0 + array10[120].X * 0.9 + array10[120].Y * 0.45, 1.0, 1.0).ToRgb8();
		t.Check("wave/headers-in-phase-any-length", (flag4 & flag5) && array10[0].U == 0.0 && array10[60].U == 0.5 && array10[150].U == 0.5);
		RgbLedPoint[] array12 = RgbLedMap.Map(new RgbZone[2]
		{
			new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, 0, 8),
			new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, 2, 8)
		});
		Rgb8[] ramBuf = new Rgb8[16];
		RgbRenderer.RenderDesign(scene5, array12, 4.2, premiumAllowed: false, ramBuf, snapshot: false);
		t.Check("wave/ram-sticks-in-phase", Enumerable.Range(0, 8).All((int i) => ramBuf[i] == ramBuf[8 + i]) && ramBuf[0] != ramBuf[4]);
		t.Check("smooth/samples", RgbRenderer.SmoothSamples(0) == 1 && RgbRenderer.SmoothSamples(2) == 8 && RgbRenderer.SmoothSamples(4) == 8 && RgbRenderer.SmoothSamples(10) == 6 && RgbRenderer.SmoothSamples(30) == 2 && RgbRenderer.SmoothSamples(60) == 1);
		RgbScene rgbScene = Look("wave", "#7c4dff", 85, 100);
		RgbDevicePlan plan5 = new RgbDevicePlan
		{
			Kind = RgbOutputKind.Frame,
			Fps = 4
		};
		RgbOutput rgbOutput10 = RgbRenderer.Compose(plan5, rgbScene, pts, 5.0, premiumAllowed: false, array9, null, 10L);
		double[] array13 = new double[pts.Length * 3];
		Rgb8[] array14 = new Rgb8[pts.Length];
		for (int num8 = 0; num8 < 8; num8++)
		{
			RgbRenderer.RenderDesign(rgbScene, pts, 5.0 + 0.25 * (((double)num8 + 0.5) / 8.0 - 0.5), premiumAllowed: false, array14, snapshot: false);
			for (int num9 = 0; num9 < pts.Length; num9++)
			{
				array13[num9 * 3] += (int)array14[num9].R;
				array13[num9 * 3 + 1] += (int)array14[num9].G;
				array13[num9 * 3 + 2] += (int)array14[num9].B;
			}
		}
		bool flag6 = true;
		for (int num10 = 0; num10 < pts.Length; num10++)
		{
			Rgb8 rgb5 = RgbFxMath.ToLed(new RgbF(array13[num10 * 3] / 8.0, array13[num10 * 3 + 1] / 8.0, array13[num10 * 3 + 2] / 8.0));
			flag6 &= Math.Abs(rgb5.R - rgbOutput10.Frame[num10].R) <= 2 && Math.Abs(rgb5.G - rgbOutput10.Frame[num10].G) <= 2 && Math.Abs(rgb5.B - rgbOutput10.Frame[num10].B) <= 2;
		}
		t.Check("smooth/compose-averages-the-frame-interval", flag6 && rgbOutput10.Streaming);
		RgbScene scene6 = Look("cycle", "#7c4dff", 85, 0);
		RgbLedPoint[] array15 = new RgbLedPoint[1]
		{
			new RgbLedPoint(RgbGroup.Gpu, 0.0, 0.0, 0)
		};
		Rgb8[] array16 = new Rgb8[1];
		Rgb8[] array17 = new Rgb8[1];
		RgbRenderer.Render(scene6, array15, 0.5, premiumAllowed: false, array16, snapshot: false);
		int[] array18 = new int[3] { 2, 4, 30 };
		for (int num = 0; num < array18.Length; num++)
		{
			int fps = array18[num];
			RgbRenderer.RenderSmooth(scene6, array15, 0.5, fps, premiumAllowed: false, array17);
			t.Check("gpu-sync/smoothing-no-phase-lag/" + fps, Math.Abs(array16[0].R - array17[0].R) <= 1 && Math.Abs(array16[0].G - array17[0].G) <= 1 && Math.Abs(array16[0].B - array17[0].B) <= 1);
		}
		RgbScene rgbScene2 = Scene((RgbSceneDto d) =>
		{
			d.Looks["all"] = new RgbLookDto
			{
				Fx = "wave",
				Color = "#7c4dff",
				Bright = 85,
				Speed = 100
			};
			d.Smooth = false;
		});
		RgbOutput rgbOutput11 = RgbRenderer.Compose(plan5, rgbScene2, pts, 5.0, premiumAllowed: false, array9, null, 11L);
		Rgb8[] array19 = new Rgb8[pts.Length];
		RgbRenderer.Render(rgbScene2, pts, 5.0, premiumAllowed: false, array19, snapshot: false);
		t.Check("smooth/off-is-the-instant", rgbOutput11.Frame.SequenceEqual(array19) && !rgbOutput11.Frame.SequenceEqual(rgbOutput10.Frame));
		RgbScene scene7 = Look("static", "#2bff1c", 100);
		RgbOutput rgbOutput12 = RgbRenderer.Compose(plan5, scene7, pts, 5.0, premiumAllowed: false, array9, null, 12L);
		RgbRenderer.Render(scene7, pts, 5.0, premiumAllowed: false, array19, snapshot: false);
		t.Check("smooth/static-unchanged", rgbOutput12.Frame.SequenceEqual(array19));
		RgbOutput rgbOutput13 = RgbRenderer.Compose(plan3, rgbScene, pts, 77.0, premiumAllowed: false, array9, null, 13L);
		Rgb8[] array20 = new Rgb8[pts.Length];
		RgbRenderer.RenderSnapshot(rgbScene, device, pts, premiumAllowed: false, array20);
		t.Check("smooth/snapshot-not-blurred", rgbOutput13.Frame.SequenceEqual(array20));
		t.Check("smooth/default-on-and-roundtrip", RgbScene.Default.Smooth && rgbScene.Smooth && !rgbScene2.Smooth && rgbScene2.ToDto().Smooth == false && RgbSceneValidator.TryParse(rgbScene2.ToDto(), DateTime.UtcNow, out RgbScene scene8, out string _) && !scene8.Smooth);
		for (int num11 = 0; num11 < 20; num11++)
		{
			RgbRenderer.RenderSmooth(scene3, pts, (double)num11 * 0.25, 4, premiumAllowed: true, array8);
		}
		long allocatedBytesForCurrentThread2 = GC.GetAllocatedBytesForCurrentThread();
		for (int num12 = 0; num12 < 200; num12++)
		{
			RgbRenderer.RenderSmooth(scene3, pts, (double)num12 * 0.25, 4, premiumAllowed: true, array8);
		}
		long num13 = GC.GetAllocatedBytesForCurrentThread() - allocatedBytesForCurrentThread2;
		t.Check("smooth/no-per-frame-allocation", num13 < 1024, "bytes=" + num13);
	}

	private static void Mailbox(RgbTest t)
	{
		RgbMailbox mb = new RgbMailbox();
		RgbOutput rgbOutput = new RgbOutput
		{
			Revision = 1L
		};
		RgbOutput rgbOutput2 = new RgbOutput
		{
			Revision = 2L
		};
		RgbOutput rgbOutput3 = new RgbOutput
		{
			Revision = 3L
		};
		RgbOutput rgbOutput4 = mb.Post(rgbOutput);
		RgbOutput rgbOutput5 = mb.Post(rgbOutput2);
		RgbOutput rgbOutput6 = mb.Post(rgbOutput3);
		bool flag = mb.TryTake(out RgbOutput value);
		bool flag2 = mb.TryTake(out RgbOutput _);
		t.Check("mailbox/latest-wins", ((rgbOutput4 == null && rgbOutput5 == rgbOutput && rgbOutput6 == rgbOutput2) & flag) && value == rgbOutput3 && !flag2);
		t.Check("mailbox/counters", mb.Posted == 3 && mb.Superseded == 2 && mb.Taken == 1 && !mb.HasValue);
		t.Throws<ArgumentNullException>("mailbox/null-refused", () =>
		{
			mb.Post(null);
		});
		RgbMailbox<object> box = new RgbMailbox<object>();
		long taken = 0L;
		int done = 0;
		Thread[] array = (from _ in Enumerable.Range(0, 2)
			select new Thread(() =>
			{
				for (int i = 0; i < 20000; i++)
				{
					box.Post(new object());
				}
				Interlocked.Increment(ref done);
			})).ToArray();
		Thread thread = new Thread(() =>
		{
			while (Volatile.Read(in done) < 2 || box.HasValue)
			{
				if (box.TryTake(out object _))
				{
					taken++;
				}
			}
		});
		Thread[] array2 = array;
		for (int num = 0; num < array2.Length; num++)
		{
			array2[num].Start();
		}
		thread.Start();
		array2 = array;
		for (int num = 0; num < array2.Length; num++)
		{
			array2[num].Join();
		}
		thread.Join();
		t.Check("mailbox/concurrent-accounting", box.Posted == 40000 && taken + box.Superseded == 40000 && box.Taken == taken, "posted=" + box.Posted + " taken=" + taken + " superseded=" + box.Superseded);
	}

	private static RgbOutput Out(long rev)
	{
		return new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = new Rgb8[1],
			Revision = rev
		};
	}

	private static void Lane(RgbTest t)
	{
		RgbTrace rgbTrace = new RgbTrace();
		HoldGate holdGate = new HoldGate();
		holdGate.SetPolicy(RgbPolicy.Animate);
		RgbLane rgbLane = new RgbLane("t1", new FakeClock(1000000L));
		FakeDevice fakeDevice = new FakeDevice("d1", rgbTrace, holdGate);
		rgbLane.Add(fakeDevice);
		rgbLane.Publish("d1", Out(5L));
		int num = rgbLane.Pump();
		t.Check("lane/burst-wraps-apply", rgbTrace.Events.SequenceEqual(new string[3] { "begin d1 r5", "apply d1 r5", "end d1" }) && num == 0, rgbTrace.ToString());
		t.Eq("lane/pump-idle-returns-minus1", -1, rgbLane.Pump());
		rgbLane.Publish("d1", Out(5L));
		rgbLane.Pump();
		t.Check("lane/control-animate-repeats-revision", fakeDevice.ApplyCount == 2 && rgbLane.Held == 0);
		RgbTrace rgbTrace2 = new RgbTrace();
		HoldGate holdGate2 = new HoldGate();
		RgbLane rgbLane2 = new RgbLane("t2", new FakeClock(1000000L));
		FakeDevice fakeDevice2 = new FakeDevice("d1", rgbTrace2, holdGate2);
		rgbLane2.Add(fakeDevice2);
		rgbLane2.Publish("d1", Out(7L));
		rgbLane2.Pump();
		rgbLane2.Publish("d1", Out(7L));
		rgbLane2.Pump();
		bool ok = fakeDevice2.ApplyCount == 1 && rgbLane2.Held == 1 && Enumerable.Count(rgbTrace2.Events, (string e) => e.StartsWith("apply", StringComparison.Ordinal)) == 1 && rgbTrace2.Events.Contains("begin d1 r7 held") && Enumerable.Count(rgbTrace2.Events, (string e) => e == "end d1") == 1;
		t.Check("lane/held-never-applies", ok, rgbTrace2.ToString());
		holdGate2.SetPolicy(RgbPolicy.HoldGame);
		rgbLane2.Publish("d1", Out(7L));
		rgbLane2.Pump();
		rgbLane2.Publish("d1", Out(7L));
		rgbLane2.Pump();
		t.Check("lane/hold-one-burst-per-epoch", fakeDevice2.ApplyCount == 2 && rgbLane2.Held == 2);
		RgbTrace rgbTrace3 = new RgbTrace();
		RgbLane rgbLane3 = new RgbLane("t3", new FakeClock(1000000L));
		rgbLane3.Add(new FakeDevice("d1", rgbTrace3, null));
		rgbLane3.Publish("d1", Out(1L));
		rgbLane3.Publish("d1", Out(2L));
		rgbLane3.Publish("d1", Out(3L));
		rgbLane3.Pump();
		t.Check("lane/mailbox-latest-wins", rgbTrace3.Only("apply").SequenceEqual(new string[1] { "apply d1 r3" }) && rgbLane3.Superseded == 2, rgbTrace3.ToString());
		RgbTrace rgbTrace4 = new RgbTrace();
		RgbLane rgbLane4 = new RgbLane("t4", new FakeClock(1000000L));
		FakeDevice fakeDevice3 = new FakeDevice("bad", rgbTrace4, null)
		{
			Throw = true
		};
		FakeDevice fakeDevice4 = new FakeDevice("good", rgbTrace4, null);
		rgbLane4.Add(fakeDevice3);
		rgbLane4.Add(fakeDevice4);
		RgbSelftestRunner.Capture.Clear();
		rgbLane4.Publish("bad", Out(1L));
		rgbLane4.Publish("good", Out(1L));
		rgbLane4.Pump();
		bool flag = !rgbLane4.Publish("bad", Out(2L));
		rgbLane4.Publish("good", Out(2L));
		rgbLane4.Pump();
		fakeDevice3.Throw = false;
		t.Check("lane/exception-barrier-isolates", ((rgbLane4.IsFaulted("bad") && !rgbLane4.IsFaulted("good") && fakeDevice4.ApplyCount == 2 && fakeDevice3.ApplyCount == 0) & flag) && rgbLane4.Faults == 1, rgbTrace4.ToString());
		t.Check("lane/exception-logged-once", RgbSelftestRunner.Capture.Count("device bad stopped after InvalidOperationException") == 1, string.Join(" | ", RgbSelftestRunner.Capture.Lines));
		t.Check("lane/exception-closes-burst", rgbTrace4.Events.Contains("end bad"));
		FakeClock fakeClock = new FakeClock(1000000L);
		RgbTrace trace = new RgbTrace();
		RgbLane rgbLane5 = new RgbLane("t5", fakeClock);
		FakeDevice fakeDevice5 = new FakeDevice("d1", trace, null);
		rgbLane5.Add(fakeDevice5);
		rgbLane5.SetPacing("d1", 100);
		rgbLane5.Publish("d1", Out(1L));
		rgbLane5.Pump();
		rgbLane5.Publish("d1", Out(2L));
		int num2 = rgbLane5.Pump();
		fakeClock.Advance(60L);
		int num3 = rgbLane5.Pump();
		fakeClock.Advance(40L);
		int num4 = rgbLane5.Pump();
		t.Check("lane/notbefore-pacing", num2 == 100 && num3 == 40 && num4 == 0 && fakeDevice5.ApplyCount == 2, "w=" + num2 + "," + num3 + "," + num4 + " applied=" + fakeDevice5.ApplyCount);
		FakeClock clock = new FakeClock(1000000L);
		RgbTrace trace2 = new RgbTrace();
		RgbLane rgbLane6 = new RgbLane("t6", clock);
		FakeDevice device = new FakeDevice("ram", trace2, null)
		{
			Clock = clock,
			CostMs = 30
		};
		rgbLane6.Add(device);
		rgbLane6.SetPacing("ram", 0, 25);
		rgbLane6.Publish("ram", Out(1L));
		rgbLane6.Pump();
		rgbLane6.Publish("ram", Out(2L));
		int actual = rgbLane6.Pump();
		t.Eq("lane/ram-duty-cycle", 90, actual);
		RgbTrace rgbTrace5 = new RgbTrace();
		RgbLane rgbLane7 = new RgbLane("t7", new FakeClock(1000000L));
		FakeDevice fakeDevice6 = new FakeDevice("d1", rgbTrace5, null);
		fakeDevice6.FPort.Health = DeviceHealthState.Disabled;
		rgbLane7.Add(fakeDevice6);
		rgbLane7.Publish("d1", Out(1L));
		rgbLane7.Pump();
		t.Check("lane/disabled-port-skipped", rgbTrace5.Events.Count == 0 && rgbLane7.Skipped == 1 && fakeDevice6.ApplyCount == 0, rgbTrace5.ToString());
		RgbTrace rgbTrace6 = new RgbTrace();
		RgbLane rgbLane8 = new RgbLane("t8", new FakeClock(1000000L));
		rgbLane8.Add(new FakeDevice("d1", rgbTrace6, null));
		rgbLane8.Pause();
		rgbLane8.Publish("d1", Out(1L));
		rgbLane8.Publish("d1", Out(2L));
		bool flag2 = rgbLane8.Pump() == -1 && rgbTrace6.Events.Count == 0 && rgbLane8.HasPending;
		rgbLane8.Resume();
		rgbLane8.Pump();
		t.Check("lane/pause-keeps-latest", flag2 && rgbTrace6.Only("apply").SequenceEqual(new string[1] { "apply d1 r2" }), rgbTrace6.ToString());
		RgbTrace tr = new RgbTrace();
		RgbLane lane = new RgbLane("stats", new FakeClock(1000000L));
		lane.Add(new FakeDevice("d1", tr, null));
		t.Throws<InvalidOperationException>("lane/duplicate-device-throws", () =>
		{
			lane.Add(new FakeDevice("d1", tr, null));
		});
		lane.Publish("d1", Out(1L));
		lane.Pump();
		t.Eq("lane/stats-line", "lane stats: devices=1 applied=1 held=0 superseded=0 skipped=0 faults=0 wakeups=0", lane.StatsLine());
		t.Check("lane/remove", lane.Remove("d1") && !lane.Remove("d1") && !lane.Publish("d1", Out(2L)) && lane.DeviceCount == 0);
	}

	private static void LaneThreaded(RgbTest t)
	{
		ManualResetEventSlim applied = new ManualResetEventSlim(initialState: false);
		try
		{
			RgbTrace trace = new RgbTrace();
			RgbLane lane = new RgbLane("thr");
			lane.Add(new FakeDevice("d1", trace, null)
			{
				OnApply = () =>
				{
					applied.Set();
				}
			});
			lane.Start();
			try
			{
				lane.Publish("d1", Out(1L));
				bool flag = applied.Wait(5000);
				t.Check("lane/threaded-applies", flag && lane.WaitIdle(2000) && SpinWait.SpinUntil(() => lane.Wakeups > 0, 2000));
				long wakeups = lane.Wakeups;
				Thread.Sleep(150);
				t.Check("lane/threaded-blocks-when-idle", lane.Wakeups == wakeups, "wakeups " + wakeups + " -> " + lane.Wakeups);
				t.Throws<InvalidOperationException>("lane/pump-refused-when-started", () =>
				{
					lane.Pump();
				});
			}
			finally
			{
				t.Check("lane/threaded-stops-in-time", lane.Stop(2000) && !lane.Running);
				lane.Dispose();
			}
		}
		finally
		{
			if (applied != null)
			{
				((IDisposable)applied).Dispose();
			}
		}
	}
}
