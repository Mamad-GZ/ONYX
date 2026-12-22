using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb.Testing;

public sealed class EngineSuite : IRgbSelftestSuite
{
	private sealed record VCase(int Index, string Kind, string Fx, string Color, string Id, string Dir, int Speed, int Bright, string Off, string Style = "", double[]? Au = null, bool On = false)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gfz());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGA());
			builder.Append(Index.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ck());
			builder.Append((object?)Kind);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LR());
			builder.Append((object?)Fx);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ib());
			builder.Append((object?)Color);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GME());
			builder.Append((object?)Id);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ie());
			builder.Append((object?)Dir);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iC());
			builder.Append(Speed.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ic());
			builder.Append(Bright.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGa());
			builder.Append((object?)Off);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iF());
			builder.Append((object?)Style);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGB());
			builder.Append(Au);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lN());
			builder.Append(On.ToString());
			return true;
		}
	}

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
			using Stream stream = RgbData.Open(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGb());
			if (stream == null)
			{
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGC(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGc());
				return null;
			}
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGC(), ok: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			try
			{
				using JsonDocument jsonDocument = JsonDocument.Parse(stream);
				JsonElement rootElement = jsonDocument.RootElement;
				Vectors vectors = new Vectors();
				t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGD(), 2, rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fnZ()).GetInt32());
				vectors.T = rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYa()).EnumerateArray().Select(delegate(JsonElement e)
				{
					JsonElement jsonElement5 = e;
					return jsonElement5.GetDouble();
				})
					.ToArray();
				vectors.SnapT = rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGd()).GetDouble();
				vectors.OffPlastic = rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGE()).EnumerateArray().Select(delegate(JsonElement e)
				{
					JsonElement jsonElement4 = e;
					return jsonElement4.GetInt32();
				})
					.ToArray();
				JsonElement property = rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGe());
				vectors.Card = property.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExX()).EnumerateArray().Select(Pt)
					.ToArray();
				vectors.Preview = property.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNO()).EnumerateArray().Select(Pt)
					.ToArray();
				vectors.PreviewDev = property.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNO()).EnumerateArray().Select(delegate(JsonElement e)
				{
					JsonElement jsonElement3 = e;
					return jsonElement3[3].GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				})
					.ToArray();
				vectors.Gpu = property.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji()).EnumerateArray().Select(Pt)
					.ToArray();
				vectors.GpuDev = property.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji()).EnumerateArray().Select(delegate(JsonElement e)
				{
					JsonElement jsonElement2 = e;
					return jsonElement2[3].GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				})
					.ToArray();
				JsonElement property2 = property.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGF());
				vectors.GpuCx = property2[0].GetDouble();
				vectors.GpuCy = property2[1].GetDouble();
				vectors.All = vectors.Card.Concat(vectors.Preview).Concat(vectors.Gpu).ToArray();
				vectors.Bpc = rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGf()).GetInt32();
				int num = 0;
				foreach (JsonElement item in rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bss()).EnumerateArray())
				{
					vectors.Cases.Add(new VCase(num++, Str(item, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXq()), Str(item, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kf()), Str(item, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kG()), Str(item, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kd()), Str(item, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kh()), item.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kp()).GetInt32(), item.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg()).GetInt32(), Str(item, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd()), Str(item, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kI()), item.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGG(), out var value) ? value.EnumerateArray().Select(delegate(JsonElement e)
					{
						JsonElement jsonElement = e;
						return jsonElement.GetDouble();
					}).ToArray() : null, item.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv(), out var value2) && value2.ValueKind == JsonValueKind.True));
				}
				using (MemoryStream stream2 = new MemoryStream(Convert.FromBase64String(rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rZ()).GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())))
				{
					using DeflateStream deflateStream = new DeflateStream(stream2, CompressionMode.Decompress);
					using MemoryStream memoryStream = new MemoryStream();
					deflateStream.CopyTo(memoryStream);
					vectors.Rgb = memoryStream.ToArray();
				}
				bool flag = vectors.Bpc == vectors.T.Length * vectors.All.Length * 3 && vectors.Rgb.Length == vectors.Cases.Count * vectors.Bpc && vectors.Cases.Count > 0;
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGg(), flag, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGH() + vectors.Bpc + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGh() + vectors.All.Length + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGI() + vectors.T.Length + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGi() + vectors.Cases.Count + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nl() + vectors.Rgb.Length);
				return flag ? vectors : null;
			}
			catch (Exception ex)
			{
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGJ(), ok: false, ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message);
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
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			return value.GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
	}

	private sealed class Tally
	{
		public long Total;

		public long Exceed;

		public int Max;

		public string First = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

		public string Detail => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGj() + Exceed + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + Total + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIZ() + Max + ((First.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGK() + First) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());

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

	private sealed record Cls(string Name, RgbDeviceCaps Caps, RgbZone Zone)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGk());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBa());
			builder.Append((object?)Name);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGL());
			builder.Append(Caps);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWY());
			builder.Append(Zone.ToString());
			return true;
		}
	}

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
			_trace.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGl() + _id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGM() + revision + (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGm()));
			return flag;
		}

		public void EndBurst()
		{
			_trace.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGN() + _id);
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

		public string Brand => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LA();

		public string Name => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGn() + Id;

		public RgbDeviceCaps CapsValue { get; init; } = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, 30, HwSpeed: true, HwBrightness: true, PreferHwForFree: true);


		public RgbDeviceCaps Caps => CapsValue;

		public IReadOnlyList<RgbZone> Zones { get; init; } = new RgbZone[1]
		{
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 60)
		};


		public IRgbPortControl Port => _port;

		public FakePort FPort => _port;

		public string FieldLine => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eci();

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
			_trace.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGO() + Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGM() + output.Revision);
			if (Throw)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGo());
			}
			Clock?.Advance(CostMs);
			ApplyCount++;
			OnApply?.Invoke();
		}

		public void Reinit(RgbReinitReason reason)
		{
			_trace.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGP() + Id);
		}

		public void Close()
		{
			_trace.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGp() + Id);
		}
	}

	private static readonly DateTime Now = new DateTime(2026, 9, 26, 12, 0, 0, DateTimeKind.Utc);

	private static readonly string[] HashMotions = new string[16]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GY(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gb(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gZ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hc(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HQ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gf(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gm(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gu(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gF(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gi(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gk(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hm(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HS(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HJ()
	};

	private const RgbHwModes AllModes = RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow;

	private static readonly Cls[] Classes = new Cls[9]
	{
		new Cls(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgV(), new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, 30, HwSpeed: true, HwBrightness: true, PreferHwForFree: true), new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 60)),
		new Cls(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgW(), new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, 30, HwSpeed: false, HwBrightness: false, PreferHwForFree: false), new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 60)),
		new Cls(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgX(), new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.Static, 30, HwSpeed: false, HwBrightness: false, PreferHwForFree: true), new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 0, 8)),
		new Cls(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgY(), new RgbDeviceCaps(RgbClass.UsbZone, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, 0, HwSpeed: true, HwBrightness: true, PreferHwForFree: true), new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 0, 4)),
		new Cls(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI(), new RgbDeviceCaps(RgbClass.SmbusRam, RgbHwModes.None, 4, HwSpeed: false, HwBrightness: false, PreferHwForFree: false), new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, 1, 10)),
		new Cls(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgZ(), new RgbDeviceCaps(RgbClass.GpuNv, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, 2, HwSpeed: true, HwBrightness: true, PreferHwForFree: false), new RgbZone(RgbGroup.Gpu, RgbZoneKind.GpuZone, 0, 1)),
		new Cls(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgz(), new RgbDeviceCaps(RgbClass.GpuNv, RgbHwModes.Static, 2, HwSpeed: true, HwBrightness: true, PreferHwForFree: false), new RgbZone(RgbGroup.Gpu, RgbZoneKind.GpuZone, 0, 1)),
		new Cls(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHA(), new RgbDeviceCaps(RgbClass.GpuNv, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, 0, HwSpeed: true, HwBrightness: true, PreferHwForFree: false), new RgbZone(RgbGroup.Gpu, RgbZoneKind.GpuZone, 0, 1)),
		new Cls(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHa(), new RgbDeviceCaps(RgbClass.GpuAmd, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, 0, HwSpeed: true, HwBrightness: true, PreferHwForFree: false), new RgbZone(RgbGroup.Gpu, RgbZoneKind.GpuZone, 0, 1))
	};

	private static readonly RgbPolicy[] Policies = new RgbPolicy[3]
	{
		RgbPolicy.Animate,
		RgbPolicy.HoldNoLease,
		RgbPolicy.HoldGame
	};

	public string Name => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPS();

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
		RgbF a = ((c.Off == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGe()) ? RgbEffects.OffPlastic : RgbEffects.OffBlack);
		int speed = ((speedOverride >= 0) ? speedOverride : c.Speed);
		if (c.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM())
		{
			double p2 = (new double[5] { 0.1, 0.3, 0.5, 0.7, 0.9 })[Array.IndexOf(new double[5] { 0.0, 1.7, 3.1, 12.5, 600.0 }, t)];
			RgbWireNames.TryPower(c.Fx, out var p3);
			RgbF c2 = RgbEffects.Free(new RgbLook(FreeFx.Wave, new Rgb8(124, 77, byte.MaxValue), 100, 45), in p, 3.1, in a);
			return RgbPower.Apply(p3, in p, p2, in c2, c.On, in a);
		}
		if (c.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bew())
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
		RgbF b = RgbEffects.Premium(def, new RgbPremCfg(speed, d, st), in p, t, in a);
		return RgbFxMath.Mix(in a, in b, (double)c.Bright / 100.0);
	}

	private static string MotionOf(VCase c)
	{
		string kind = c.Kind;
		if (kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bew() || ((kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM()) ? true : false))
		{
			if (!(c.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM()))
			{
				return c.Fx;
			}
			return c.Fx + (c.On ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGf() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGF());
		}
		RgbWireNames.TryStyle(c.Style, out var st);
		return RgbCatalog.ById(c.Id)?.MotionFor(st) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj();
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
				list.Add(item.Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			}
			string dirs = item.Dirs;
			foreach (char c in dirs)
			{
				ReadOnlySpan<char> readOnlySpan = item.Id;
				char reference = '/';
				ReadOnlySpan<char> readOnlySpan2 = new ReadOnlySpan<char>(ref reference);
				char reference2 = c;
				list.Add(string.Concat(readOnlySpan, readOnlySpan2, new ReadOnlySpan<char>(ref reference2)));
			}
		}
		List<string> list2 = (from vCase in v.Cases
			where vCase.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kx() && vCase.Off == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGQ()
			select vCase.Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + vCase.Dir).Distinct().ToList();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGG(), list.OrderBy<string, string>((string x) => x, StringComparer.Ordinal).SequenceEqual(list2.OrderBy<string, string>((string x) => x, StringComparer.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGg() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list2) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGH() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list));
		IOrderedEnumerable<string> first = (from vCase in v.Cases
			where vCase.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bew()
			select vCase.Fx).Distinct().OrderBy<string, string>((string x) => x, StringComparer.Ordinal);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGh(), first.SequenceEqual(RgbCatalog.FreeFxIds.OrderBy<string, string>((string x) => x, StringComparer.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int[] first2 = (from x in v.Cases.Select((VCase vCase) => vCase.Speed).Distinct()
			orderby x
			select x).ToArray();
		int[] first3 = (from x in v.Cases.Select((VCase vCase) => vCase.Bright).Distinct()
			orderby x
			select x).ToArray();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGI(), first2.SequenceEqual(new int[3] { 0, 50, 100 }) && first3.SequenceEqual(new int[2] { 37, 100 }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGi(), v.T.SequenceEqual(new double[5] { 0.0, 1.7, 3.1, 12.5, 600.0 }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGJ(), v.Cases.Any((VCase vCase) => vCase.Off == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGe() && vCase.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bew()) && v.Cases.Any((VCase vCase) => vCase.Off == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGe() && vCase.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kx()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Parity(RgbTest t, Vectors v)
	{
		SortedDictionary<string, (Tally, bool)> sortedDictionary = new SortedDictionary<string, (Tally, bool)>(StringComparer.Ordinal);
		foreach (VCase @case in v.Cases)
		{
			string text = MotionOf(@case);
			bool flag = @case.Style.Length > 0;
			string text2 = ((@case.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwh() : (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGL() : ((!(@case.Off == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGe())) ? ((@case.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bew()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGK() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGj()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGk())));
			string key = text2 + text;
			if (!sortedDictionary.TryGetValue(key, out var value))
			{
				(Tally, bool) tuple2 = (sortedDictionary[key] = (new Tally(), IsHash(text)));
				value = tuple2;
			}
			for (int i = 0; i < v.T.Length; i++)
			{
				for (int j = 0; j < v.All.Length; j++)
				{
					int num = v.Offset(@case, i, j);
					int num2 = Diff(Compute(@case, in v.All[j], v.T[i]).ToRgb8(), v.Rgb[num], v.Rgb[num + 1], v.Rgb[num + 2]);
					value.Item1.Add(num2, (num2 > 1) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGl() + @case.Index + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGM() + i + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGm() + j) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				}
			}
		}
		foreach (KeyValuePair<string, (Tally, bool)> item in sortedDictionary)
		{
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGN() + item.Key, item.Value.Item1.Ok(item.Value.Item2), item.Value.Item1.Detail);
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGn(), sortedDictionary.Count == 70, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGO() + sortedDictionary.Count);
		VCase vCase4 = v.Cases.First(delegate(VCase vCase3)
		{
			if (vCase3.Fx == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HV())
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
		for (int k = 0; k < v.T.Length; k++)
		{
			for (int l = 0; l < v.All.Length; l++)
			{
				int num3 = v.Offset(vCase4, k, l);
				tally.Add(Diff(Compute(vCase4 with
				{
					Au = null
				}, in v.All[l], v.T[k]).ToRgb8(), v.Rgb[num3], v.Rgb[num3 + 1], v.Rgb[num3 + 2]), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGo(), tally.Exceed > tally.Total / 2, tally.Detail);
		IOrderedEnumerable<string> first = RgbCatalog.Premium.Select((PremiumDef p) => p.Id).OrderBy<string, string>((string x) => x, StringComparer.Ordinal);
		IOrderedEnumerable<string> orderedEnumerable = (from vCase3 in v.Cases
			where vCase3.Style.Length > 0
			select vCase3.Id).Distinct().OrderBy<string, string>((string x) => x, StringComparer.Ordinal);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGP(), first.SequenceEqual(orderedEnumerable), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), orderedEnumerable));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGp(), v.Cases.Where((VCase vCase3) => vCase3.Style.Length > 0).All((VCase vCase3) => RgbWireNames.TryStyle(vCase3.Style, out var st) && st != RgbCatalog.ById(vCase3.Id).DefaultStyle), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGQ(), RgbCatalog.Premium.All((PremiumDef p) => p.HasStyle && RgbEffects.Knows(p.Motion) && RgbEffects.Knows(p.GradMotion) && p.Motion != p.GradMotion), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		VCase vCase5 = v.Cases.First((VCase vCase3) => vCase3.Style == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kU() && vCase3.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fu() && vCase3.Speed == 50);
		VCase c = vCase5 with
		{
			Style = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()
		};
		Tally tally2 = new Tally();
		for (int m = 1; m < v.T.Length; m++)
		{
			for (int n = 0; n < v.All.Length; n++)
			{
				int num4 = v.Offset(vCase5, m, n);
				tally2.Add(Diff(Compute(c, in v.All[n], v.T[m]).ToRgb8(), v.Rgb[num4], v.Rgb[num4 + 1], v.Rgb[num4 + 2]), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGq(), tally2.Exceed > tally2.Total / 4, tally2.Detail);
		VCase c2 = v.Cases.First((VCase vCase3) => vCase3.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kx() && vCase3.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GB());
		Tally tally3 = new Tally();
		for (int num5 = 0; num5 < v.All.Length; num5++)
		{
			int num6 = v.Offset(c2, 1, num5);
			Rgb8 a = Compute(c2, in v.All[num5], v.T[1]).ToRgb8();
			byte b = v.Rgb[num6];
			if (num5 == 7)
			{
				b = (byte)((b > 128) ? (b - 3) : (b + 3));
			}
			tally3.Add(Diff(a, b, v.Rgb[num6 + 1], v.Rgb[num6 + 2]), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKI() + num5);
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGR(), tally3.Exceed == 1, tally3.Detail);
		VCase c3 = v.Cases.First((VCase vCase3) => vCase3.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kx() && vCase3.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gt() && vCase3.Speed == 50 && vCase3.Bright == 100);
		Tally tally4 = new Tally();
		for (int num7 = 1; num7 < v.T.Length; num7++)
		{
			for (int num8 = 0; num8 < v.All.Length; num8++)
			{
				int num9 = v.Offset(c3, num7, num8);
				tally4.Add(Diff(Compute(c3, in v.All[num8], v.T[num7], 60).ToRgb8(), v.Rgb[num9], v.Rgb[num9 + 1], v.Rgb[num9 + 2]), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGr(), tally4.Exceed > tally4.Total / 4, tally4.Detail);
	}

	private static void Geometry(RgbTest t, Vectors v)
	{
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGS(), Same(CaseGeometry.Preview, v.Preview, v.PreviewDev, out var reference2) && v.Preview.Length == 65, reference2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGs(), Same(CaseGeometry.GpuBar, v.Gpu, v.GpuDev, out var reference3) && v.Gpu.Length == 14 && v.Gpu[0].K == 65 && v.Gpu[13].K == 78, reference3);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGT(), Math.Abs(CaseGeometry.GpuBar[0].X - 50.5) < 1E-09 && Math.Abs(CaseGeometry.GpuBar[13].X - 253.5) < 1E-09 && CaseGeometry.GpuBar.All((RgbCasePoint p) => p.Y == 192.5), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGt(), CaseGeometry.GpuCenter.X == v.GpuCx && CaseGeometry.GpuCenter.Y == v.GpuCy && v.GpuCx == 152.0 && v.GpuCy == 192.5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		bool flag = CaseGeometry.Card.Count == v.Card.Length;
		int num = 0;
		while (flag && num < v.Card.Length)
		{
			flag = Math.Abs(CaseGeometry.Card[num].X - v.Card[num].X) <= 1E-09 && CaseGeometry.Card[num].Y == v.Card[num].Y && CaseGeometry.Card[num].K == v.Card[num].K && Math.Abs(CaseGeometry.Card[num].U - v.Card[num].U) <= 1E-12;
			num++;
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGU(), flag && v.Card.Length == 36, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGu(), CaseGeometry.RamSlotX(1) == v.Preview[21].X && CaseGeometry.RamSlotX(3) == v.Preview[31].X && CaseGeometry.RamRowY.Count == 10 && CaseGeometry.RamRowY[0] == v.Preview[21].Y && CaseGeometry.RamRowY[9] == v.Preview[30].Y, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGV(), CaseGeometry.IoStrip.Count == 6 && CaseGeometry.Chipset.Count == 3 && CaseGeometry.CoolerRing.Count == 12 && CaseGeometry.Fans.Count == 3 && CaseGeometry.Fans.All((IReadOnlyList<RgbFxPoint> f) => f.Count == 8) && CaseGeometry.CoolerRing[0].X == CaseGeometry.Preview[9].X && CaseGeometry.Fans[2][7].Y == CaseGeometry.Preview[64].Y, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		static string G(RgbGroup g)
		{
			return RgbWireNames.Group(g);
		}
		static bool Same(IReadOnlyList<RgbCasePoint> cs, RgbFxPoint[] js, string[] dev, out string reference)
		{
			reference = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			if (cs.Count != js.Length)
			{
				reference = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FiM() + cs.Count + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fim() + js.Length;
				return false;
			}
			for (int i = 0; i < js.Length; i++)
			{
				if (Math.Abs(cs[i].X - js[i].X) > 1E-09 || Math.Abs(cs[i].Y - js[i].Y) > 1E-09 || cs[i].K != js[i].K || G(cs[i].Group) != dev[i] || Math.Abs(cs[i].U - js[i].U) > 1E-12)
				{
					reference = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FiN() + i + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fin() + cs[i].X + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG() + cs[i].Y + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG() + cs[i].K + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG() + G(cs[i].Group) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FiO() + js[i].X + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG() + js[i].Y + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG() + js[i].K + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG() + dev[i] + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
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
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGv(), 3.1 == v.SnapT && v.SnapT == 3.1 && num >= 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (num < 0)
		{
			return;
		}
		RgbLedPoint[] array = Pts(CaseGeometry.Card, RgbGroup.Mb);
		Rgb8[] array2 = new Rgb8[array.Length];
		new FakeDevice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lp(), new RgbTrace(), null);
		Tally tally = new Tally();
		Tally tally2 = new Tally();
		foreach (PremiumDef def in RgbCatalog.Premium)
		{
			VCase vCase = v.Find((VCase x) => x.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kx() && x.Off == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGQ() && x.Id == def.Id && x.Speed == 50 && x.Bright == 100 && x.Dir == RgbWireNames.Dir(def.DefaultDir) && x.Style.Length == 0);
			if ((object)vCase == null)
			{
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGW() + def.Id, ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGw());
				continue;
			}
			RgbRenderer.RenderDesign(Scene(delegate(RgbSceneDto d)
			{
				d.Prem = new RgbPremDto
				{
					Active = def.Id,
					Bright = 100,
					Cfg = new Dictionary<string, RgbPremCfgDto>()
				};
			}), array, 3.1, premiumAllowed: true, array2, snapshot: true);
			Tally tally3 = (IsHash(def.MotionFor(PremStyle.Default)) ? tally2 : tally);
			for (int i = 0; i < array.Length; i++)
			{
				int num2 = v.Offset(vCase, num, i);
				tally3.Add(Diff(array2[i], v.Rgb[num2], v.Rgb[num2 + 1], v.Rgb[num2 + 2]), def.Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGm() + i);
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGX(), tally.Ok(hash: false) && tally2.Ok(hash: true) && tally.Total + tally2.Total == 864 && tally2.Total > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGx() + tally.Detail + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGY() + tally2.Detail);
	}

	private static void RendererParity(RgbTest t, Vectors v)
	{
		RgbLedPoint[] pts = AllCasePoints(RgbGroup.Mb);
		new FakeDevice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGy(), new RgbTrace(), null);
		Rgb8[] buf = new Rgb8[pts.Length];
		Compare(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGZ(), v.Find((VCase c) => c.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bew() && c.Fx == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ht() && c.Color == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL() && c.Speed == 50 && c.Bright == 37 && c.Off == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGQ()), Scene(delegate(RgbSceneDto d)
		{
			d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()] = new RgbLookDto
			{
				Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ht(),
				Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL(),
				Bright = 37,
				Speed = 50
			};
		}), premium: false);
		Compare(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGz(), v.Find((VCase c) => c.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bew() && c.Fx == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU() && c.Speed == 100 && c.Bright == 100 && c.Off == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGQ()), Scene(delegate(RgbSceneDto d)
		{
			d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()] = new RgbLookDto
			{
				Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(),
				Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL(),
				Bright = 100,
				Speed = 100
			};
		}), premium: false);
		Compare(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgA(), v.Find((VCase c) => c.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kx() && c.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GB() && c.Dir == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kT() && c.Speed == 50 && c.Bright == 37 && c.Off == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGQ()), PremScene(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GB(), 37, 50, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kT()), premium: true);
		Compare(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fga(), v.Find((VCase c) => c.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kx() && c.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gh() && c.Dir == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kS() && c.Speed == 100 && c.Bright == 100 && c.Off == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGQ()), PremScene(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gh(), 100, 100, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kS()), premium: true);
		void Compare(string row, VCase? c, RgbScene scene, bool premium)
		{
			if ((object)c == null)
			{
				t.Check(row, ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGw());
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
						tally.Add(Diff(buf[j], v.Rgb[num], v.Rgb[num + 1], v.Rgb[num + 2]), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYa() + v.T[i] + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGm() + j);
					}
				}
				t.Check(row, tally.Ok(IsHash(MotionOf(c))), tally.Detail);
			}
		}
	}

	private static void SpeedAndOff(RgbTest t)
	{
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgB(), Math.Abs(RgbEffects.PremiumSpeed(0) - 0.35) < 1E-12, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgb(), Math.Abs(RgbEffects.PremiumSpeed(50) - 1.0) < 1E-12, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgC(), Math.Abs(RgbEffects.PremiumSpeed(100) - 1.65) < 1E-12, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbFxPoint l = new RgbFxPoint(100.0, 100.0, 3);
		RgbLook look = new RgbLook(FreeFx.Static, new Rgb8(124, 77, byte.MaxValue), 0, 50);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgc(), Rgb8.Black, RgbEffects.Free(look, in l, 1.0, in RgbEffects.OffBlack).ToRgb8());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgD(), new Rgb8(34, 34, 42), RgbEffects.Free(look, in l, 1.0, in RgbEffects.OffPlastic).ToRgb8());
		RgbLook look2 = new RgbLook(FreeFx.Static, new Rgb8(200, 100, 50), 50, 50);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgd(), new Rgb8(100, 50, 25), RgbEffects.Free(look2, in l, 1.0, in RgbEffects.OffBlack).ToRgb8());
		RgbLook look3 = new RgbLook(FreeFx.Breath, new Rgb8(124, 77, byte.MaxValue), 100, 50);
		Rgb8 rgb = RgbEffects.Free(look3, in l, 0.0, in RgbEffects.OffBlack).ToRgb8();
		Rgb8 rgb2 = RgbEffects.Free(look3, in l, 0.0, in RgbEffects.OffPlastic).ToRgb8();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgE(), rgb == new Rgb8(15, 9, 31) && rgb2 != rgb, rgb.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVB() + rgb2);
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
		t.Check("rainbow/seven-colors-spectrum", b7, "");
		RgbAudio auSilent = RgbAudio.Silent;
		RgbLook[] musicIdleSilent = new RgbLook[3]
		{
			new RgbLook(FreeFx.Music, new Rgb8(124, 77, byte.MaxValue), 100, 50),
			new RgbLook(FreeFx.Music, new Rgb8(124, 77, byte.MaxValue), 100, 0),
			new RgbLook(FreeFx.Music, new Rgb8(124, 77, byte.MaxValue), 100, 50, Rainbow: true)
		};
		int litSilent = 0;
		foreach (RgbLook ml in musicIdleSilent)
		{
			for (double tt = 0.0; tt < 14.0; tt += 0.125)
			{
				for (int uu = 0; uu < 4; uu++)
				{
					if (RgbEffects.Free(ml, new RgbFxPoint(100.0, 100.0, 3, (double)uu / 4.0), tt, in RgbEffects.OffBlack, in auSilent).ToRgb8() != Rgb8.Black)
					{
						litSilent++;
					}
				}
			}
		}
		t.Check("music/silent-idle-is-dark", litSilent == 0, litSilent + " lit samples");
		int litSound = 0;
		for (double tt2 = 0.0; tt2 < 6.0; tt2 += 0.05)
		{
			if (RgbEffects.Free(musicIdleSilent[0], in l, tt2, in RgbEffects.OffBlack, in au).ToRgb8() != Rgb8.Black)
			{
				litSound++;
			}
		}
		t.Check("music/sound-still-lights", litSound > 0, litSound + " lit samples");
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
		t.Check("rainbow/enabled-for-seven-fx", Array.TrueForAll(rainbowOk, (RgbLook r) => r.UsesRainbow && RgbEffects.Free(r, in l, 0.4, in RgbEffects.OffBlack, in au).ToRgb8() != new Rgb8(124, 77, byte.MaxValue)), "");
		RgbLook look5 = new RgbLook(FreeFx.Fill, new Rgb8(124, 77, byte.MaxValue), 100, 50, Rainbow: true);
		RgbLook look6 = new RgbLook(FreeFx.Fill, new Rgb8(124, 77, byte.MaxValue), 100, 50);
		RgbF solid = RgbEffects.Free(look6, in l, 0.4, in RgbEffects.OffBlack);
		RgbLook still1 = new RgbLook(FreeFx.Static, new Rgb8(124, 77, byte.MaxValue), 100, 50);
		t.Check("rainbow/off-uses-solid-color", !look6.UsesRainbow && look5.UsesRainbow && RgbEffects.Free(still1, in l, 0.4, in RgbEffects.OffBlack) == RgbEffects.Free(still1, in l, 0.9, in RgbEffects.OffBlack) && solid != RgbEffects.Free(look5, in l, 0.4, in RgbEffects.OffBlack), "");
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
		t.Check("free/new-fx-visible", pat, "");
		RgbLook look8 = new RgbLook(FreeFx.Static, new Rgb8(124, 77, byte.MaxValue), 100, 50, Rainbow: true);
		RgbLook look9 = new RgbLook(FreeFx.Wave, new Rgb8(124, 77, byte.MaxValue), 100, 50, Rainbow: true);
		bool ign = !look8.UsesRainbow && !look9.UsesRainbow;
		bool same = RgbEffects.Free(look9, in l, 1.0, in RgbEffects.OffBlack) == RgbEffects.Free(new RgbLook(FreeFx.Wave, new Rgb8(124, 77, byte.MaxValue), 100, 50), in l, 1.0, in RgbEffects.OffBlack);
		t.Check("rainbow/ignored-for-static-wave", ign && same && RgbEffects.Free(look8, in l, 1.0, in RgbEffects.OffBlack).ToRgb8() == new Rgb8(124, 77, byte.MaxValue), "");
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fge(), RenderOne(Scene(delegate(RgbSceneDto d)
		{
			d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()] = new RgbLookDto
			{
				Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT(),
				Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL(),
				Bright = 0,
				Speed = 0
			};
		}), RgbGroup.Mb) == Rgb8.Black, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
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
		Dictionary<string, bool> devs2 = devs;
		return Scene(delegate(RgbSceneDto d)
		{
			d.Mine = new List<RgbMineDto>
			{
				new RgbMineDto
				{
					Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FcC(),
					Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGT(),
					Motion = motion,
					Pal = pal.ToList(),
					Devs = devs2
				}
			};
			d.Prem = new RgbPremDto
			{
				Active = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FcC(),
				Bright = 100,
				Cfg = new Dictionary<string, RgbPremCfgDto> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FcC()] = new RgbPremCfgDto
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
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgF(), Twin(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kT()) && Twin(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ks()) && Twin(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbScene rgbScene = MineScene(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IM(), new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FeW()
		}, new Dictionary<string, bool> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()] = false }, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ks());
		RgbScene @default = RgbScene.Default;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgf(), RenderOne(rgbScene, RgbGroup.Ram, premium: true) == RenderOne(@default, RgbGroup.Ram, premium: true) && RenderOne(rgbScene, RgbGroup.Ram, premium: true) != Rgb8.Black, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgG(), RenderOne(rgbScene, RgbGroup.Mb, premium: true) != RenderOne(@default, RgbGroup.Mb, premium: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgg(), RenderOne(rgbScene, RgbGroup.Mb) == RenderOne(@default, RgbGroup.Mb), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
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
		RgbDevicePlan rgbDevicePlan2 = RgbResolver.Resolve(@default, caps, zones, RgbPolicy.Animate, premiumAllowed: true);
		RgbDevicePlan rgbDevicePlan3 = RgbResolver.Resolve(rgbScene, caps2, zones2, RgbPolicy.Animate, premiumAllowed: true);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgH(), rgbDevicePlan != null && rgbDevicePlan2 != null && !rgbDevicePlan.Premium && rgbDevicePlan.Code == rgbDevicePlan2.Code, rgbDevicePlan?.Code + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVB() + rgbDevicePlan2?.Code);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgh(), rgbDevicePlan3 != null && rgbDevicePlan3.Premium && rgbDevicePlan3.Code != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lo(), rgbDevicePlan3?.Code);
		RgbPremIntent rgbPremIntent = RgbRenderer.PremIntentOf(rgbScene, premiumAllowed: true);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgI(), (object)rgbPremIntent != null && rgbPremIntent.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FcC() && rgbPremIntent.Motion == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IM() && rgbPremIntent.Palette.Length == 4 && rgbPremIntent.Palette[2] == RgbFxMath.H2R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()).ToRgb8() && rgbPremIntent.Dir == FxDir.R && (object)RgbRenderer.PremIntentOf(rgbScene, premiumAllowed: false) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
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
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgi(), flag, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbLedPoint[] array2 = RgbLedMap.Map(new RgbZone[1]
		{
			new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 0, 1)
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgJ(), array2.Length == 1 && array2[0].X == CaseGeometry.Preview[4].X && array2[0].Y == CaseGeometry.Preview[4].Y, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbLedPoint[] array3 = RgbLedMap.Map(new RgbZone[2]
		{
			new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 0, 4),
			new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 1, 5)
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgj(), array3.Length == 9 && array3[4].X == CaseGeometry.Preview[4].X && array3[8].X == CaseGeometry.Preview[8].X, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbLedPoint[] array4 = RgbLedMap.Map(new RgbZone[1]
		{
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 24)
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgK(), array4.Length == 24 && array4[13].X == CaseGeometry.CoolerRing[1].X && array4[13].Y == CaseGeometry.CoolerRing[1].Y && array4[0].X == CaseGeometry.CoolerRing[0].X && array4.All((RgbLedPoint p) => p.Group == RgbGroup.Argb), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbLedPoint[] array5 = RgbLedMap.Map(new RgbZone[1]
		{
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 2, 30)
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgk(), array5[9].X == CaseGeometry.Fans[1][1].X && array5[9].Y == CaseGeometry.Fans[1][1].Y && array5[25].Y == CaseGeometry.Fans[0][1].Y && array5[23].Y == CaseGeometry.Fans[2][7].Y, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbLedPoint[] array6 = RgbLedMap.Map(new RgbZone[1]
		{
			new RgbZone(RgbGroup.Argb, RgbZoneKind.Rgb12vHeader, 0, 1)
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgL(), array6.Length == 1 && array6[0].X == 330.0 && array6[0].Y == 170.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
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
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgl(), flag2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbLedPoint[] array8 = RgbLedMap.Map(new RgbZone[1]
		{
			new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, 3, 12)
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgM(), array8[0].Y == CaseGeometry.RamRowY[0] && array8[11].Y == CaseGeometry.RamRowY[9] && array8.All((RgbLedPoint p) => p.X == CaseGeometry.RamSlotX(3)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbLedPoint[] array9 = RgbLedMap.Map(new RgbZone[1]
		{
			new RgbZone(RgbGroup.Gpu, RgbZoneKind.GpuZone, 0, 3)
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgm(), array9.Length == 3 && array9.All((RgbLedPoint p) => p.X == 152.0 && p.Y == 192.5 && p.Group == RgbGroup.Gpu), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbLedPoint[] array10 = RgbLedMap.Map((from i in Enumerable.Range(0, 14)
			select new RgbZone(RgbGroup.Gpu, RgbZoneKind.GpuZone, i, 1)).ToArray());
		bool flag3 = array10.Length == 14;
		int num3 = 0;
		while (flag3 && num3 < 14)
		{
			flag3 = array10[num3].X == CaseGeometry.GpuBar[num3].X && array10[num3].Y == 192.5;
			num3++;
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgN(), flag3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbZone[] zones = new RgbZone[3]
		{
			new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 0, 9),
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 60),
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 1, 60)
		};
		RgbLedPoint[] array11 = RgbLedMap.Map(zones);
		RgbLedPoint[] second = RgbLedMap.Map(zones);
		RgbLedPoint[] second2 = RgbLedMap.Map(zones, 1);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgn(), array11.Select((RgbLedPoint p) => p.K).Distinct().Count() == array11.Length, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgO(), array11.SequenceEqual(second), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgo(), array11.Zip(second2).All(((RgbLedPoint First, RgbLedPoint Second) z) => z.First.K != z.Second.K), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgP(), array11[10].K == array11[9].K + 1 && array11[11].K == array11[10].K + 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgp(), 129, RgbLedMap.LedCount(zones));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgQ(), RgbLedMap.Spread(0, 9, 9) == 0 && RgbLedMap.Spread(8, 9, 9) == 8 && RgbLedMap.Spread(0, 1, 9) == 4 && RgbLedMap.Spread(5, 3, 9) == 8 && RgbLedMap.Spread(1, 3, 9) == 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static RgbScene Scene(Action<RgbSceneDto> edit)
	{
		RgbSceneDto rgbSceneDto = RgbScene.Default.ToDto();
		edit(rgbSceneDto);
		if (!RgbSceneValidator.TryParse(rgbSceneDto, Now, out var scene, out var reason))
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgq() + reason);
		}
		return scene;
	}

	private static RgbScene Look(string fx, string color = "#7c4dff", int bright = 85, int speed = 45)
	{
		return Scene(delegate(RgbSceneDto d)
		{
			d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()] = new RgbLookDto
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
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GI(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fY(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gt(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gl(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gE(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gh(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gn(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gq(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gT(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hl(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HP(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HR()
		};
		string[] source2 = new string[12]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gp(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fu(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GB(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GX(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ga(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ge(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gL(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gV(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gY(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hb(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.He(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HI()
		};
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgR(), source.All((string id) => Same(PremScene(id, 100, 50, (RgbCatalog.ById(id).Dirs.Length > 0) ? RgbCatalog.ById(id).Dirs.Substring(0, 1) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()))), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), source.Where((string id) => !Same(PremScene(id, 100, 50, (RgbCatalog.ById(id).Dirs.Length > 0) ? RgbCatalog.ById(id).Dirs.Substring(0, 1) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())))));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgr(), source2.All((string id) => !Same(Styled(id, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ku()))), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), source2.Where((string id) => Same(Styled(id, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ku())))));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgS(), Same(Styled(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kU())) && Same(Styled(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kU())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgs(), Same(Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL())) && Same(Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ht(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgT(), (from p in RgbCatalog.Premium
			where !p.RamSynced(PremStyle.Default)
			select p.Id into x
			orderby x
			select x).SequenceEqual(source2.OrderBy((string x) => x)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string premId = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GI();
		RgbFxPoint l = a[0].Fx;
		RgbF rgbF = RgbEffects.Premium(premId, 50, FxDir.R, in l, 1.7, in RgbEffects.OffBlack);
		string premId2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GI();
		l = b[0].Fx;
		RgbF other = RgbEffects.Premium(premId2, 50, FxDir.R, in l, 1.7, in RgbEffects.OffBlack);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgt(), !rgbF.Equals(other), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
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
			return Scene(delegate(RgbSceneDto d)
			{
				d.Prem = new RgbPremDto
				{
					Active = id,
					Bright = 100,
					Cfg = new Dictionary<string, RgbPremCfgDto> { [id] = new RgbPremCfgDto
					{
						Speed = 50,
						Dir = ((RgbCatalog.ById(id).Dirs.Length > 0) ? RgbCatalog.ById(id).Dirs.Substring(0, 1) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
						Style = style
					} }
				};
			});
		}
	}

	private static RgbScene PremScene(string id, int bright, int speed, string dir)
	{
		return Scene(delegate(RgbSceneDto d)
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
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT()] = RgbScene.Default,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ht()] = Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ht(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL()),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU()] = Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL()),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hu()] = Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL()),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYA()] = PremScene(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GB(), 90, 50, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kT())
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
				list.Add(RgbResolver.Resolve(s, c.Caps, new RgbZone[1] { c.Zone }, policy, premiumAllowed)?.Code ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke());
			}
		}
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list);
	}

	private static void Resolver(RgbTest t)
	{
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lQ() + 30;
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lQ() + 4;
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lQ() + 2;
		string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgU();
		string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgu();
		Dictionary<string, (string, string)> dictionary = new Dictionary<string, (string, string)>(StringComparer.Ordinal)
		{
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgV()] = (text4, text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgv()),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgW()] = (text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgw(), text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgv()),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgX()] = (text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgx(), text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgv()),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgY()] = (text4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgy()),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()] = (text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgx(), text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgv()),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgZ()] = (text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgw(), text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgv()),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgz()] = (text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgx(), text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgv()),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHA()] = (text4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgy()),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHa()] = (text4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fgy())
		};
		Dictionary<string, RgbScene> scenes = LookScenes();
		Cls[] classes = Classes;
		foreach (Cls cls in classes)
		{
			(string, string) tuple = dictionary[cls.Name];
			foreach (KeyValuePair<string, RgbScene> item in scenes)
			{
				string text6;
				if (!(item.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT()))
				{
					if (!(item.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYA()))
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
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHB() + cls.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + item.Key, text8 == text7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eWZ() + text7 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qw() + text8 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
			}
		}
		RgbDeviceCaps ro = new RgbDeviceCaps(RgbClass.SmbusRam, RgbHwModes.None, 4, HwSpeed: false, HwBrightness: false, PreferHwForFree: false, ReadOnly: true);
		RgbZone[] roZone = new RgbZone[1]
		{
			new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, 0, 10)
		};
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHb(), Policies.All((RgbPolicy p) => RgbResolver.Resolve(scenes[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ht()], ro, roZone, p, premiumAllowed: true) == null && RgbResolver.Resolve(scenes[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYA()], ro, roZone, p, premiumAllowed: true) == null), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Cls cls2 = Classes[0];
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHc(), Codes(Scene(delegate(RgbSceneDto d)
		{
			d.On = false;
		}), cls2));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHc(), Codes(Scene(delegate(RgbSceneDto d)
		{
			d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()].Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ht();
			d.DevOn[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh()] = false;
		}), cls2));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHd(), text4, Codes(Scene(delegate(RgbSceneDto d)
		{
			d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()].Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ht();
			d.DevOn[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH()] = false;
		}), cls2));
		RgbZone[] zones = new RgbZone[3]
		{
			new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 0, 6),
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 60),
			new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, 0, 10)
		};
		RgbDevicePlan rgbDevicePlan = RgbResolver.Resolve(Scene(delegate(RgbSceneDto d)
		{
			d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH()] = new RgbLookDto
			{
				Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT(),
				Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbV(),
				Bright = 100,
				Speed = 10
			};
			d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh()] = new RgbLookDto
			{
				Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(),
				Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FEg(),
				Bright = 40,
				Speed = 70
			};
			d.DevOn[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()] = false;
		}), cls2.Caps, zones, RgbPolicy.Animate, premiumAllowed: true);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHE(), rgbDevicePlan.Kind == RgbOutputKind.Hw && rgbDevicePlan.Hw.Length == 3 && rgbDevicePlan.Hw[0] == new RgbHwIntent(HwMode.Static, new Rgb8(byte.MaxValue, 0, 0), 10, 100) && rgbDevicePlan.Hw[1] == new RgbHwIntent(HwMode.Rainbow, new Rgb8(0, byte.MaxValue, 0), 70, 40) && rgbDevicePlan.Hw[2].Mode == HwMode.Off && rgbDevicePlan.Hw[2].Color == Rgb8.Black, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PZ(), rgbDevicePlan.Hw));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHe(), RgbResolver.HwModeFor(FreeFx.Breath) == HwMode.Breath && RgbResolver.HwModeFor(FreeFx.Cycle) == HwMode.Cycle && RgbResolver.HwModeFor(FreeFx.Wave) == HwMode.Rainbow && RgbResolver.HwModeFor(FreeFx.Static) == HwMode.Static, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbDevicePlan rgbDevicePlan2 = RgbResolver.Resolve(Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL(), 61, 33), cls2.Caps, new RgbZone[1] { cls2.Zone }, RgbPolicy.HoldGame, premiumAllowed: true);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHF(), rgbDevicePlan2.Hw.Length == 1 && rgbDevicePlan2.Hw[0].Mode == HwMode.Cycle && rgbDevicePlan2.Hw[0].Speed == 33 && rgbDevicePlan2.Hw[0].Bright == 61, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbDevicePlan rgbDevicePlan3 = RgbResolver.Resolve(Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL()), cls2.Caps, new RgbZone[1] { cls2.Zone }, RgbPolicy.Animate, premiumAllowed: true);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHf(), rgbDevicePlan3.Kind == RgbOutputKind.Frame && rgbDevicePlan3.Fps > 0 && !rgbDevicePlan3.Snapshot, rgbDevicePlan3.Kind.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nQ() + rgbDevicePlan3.Fps);
		RgbLedPoint[] array = new RgbLedPoint[1]
		{
			new RgbLedPoint(RgbGroup.Mb, 150.0, 150.0, 1)
		};
		Rgb8[] array2 = new Rgb8[1];
		RgbScene scene = Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL(), 100);
		RgbAudioFeed.Current = new RgbAudio(1.0, 1.0, 1.0, 1.0, 1.0);
		RgbRenderer.Render(scene, array, 1.0, premiumAllowed: false, array2, snapshot: false);
		Rgb8 rgb = array2[0];
		RgbRenderer.Render(scene, array, 1.0, premiumAllowed: false, array2, snapshot: true);
		Rgb8 rgb2 = array2[0];
		RgbAudioFeed.Current = RgbAudio.Silent;
		RgbRenderer.Render(scene, array, 1.0, premiumAllowed: false, array2, snapshot: false);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHG(), rgb.B > array2[0].B * 3 && rgb2 == array2[0], rgb.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHg() + array2[0].ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHH() + rgb2);
		RgbScene rgbScene = Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL(), 100);
		RgbScene scene2 = rgbScene.WithPower(new RgbPowerTrans(RgbPowerFx.Fade, 10.0, 1.0, On: true));
		RgbDevicePlan rgbDevicePlan4 = RgbResolver.Resolve(scene2, cls2.Caps, new RgbZone[1] { cls2.Zone }, RgbPolicy.Animate, premiumAllowed: true);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHh(), rgbDevicePlan4.Kind == RgbOutputKind.Frame && rgbDevicePlan4.Fps > 0 && !rgbDevicePlan4.Snapshot && RgbResolver.Resolve(rgbScene, cls2.Caps, new RgbZone[1] { cls2.Zone }, RgbPolicy.Animate, premiumAllowed: true).Fps == 0, rgbDevicePlan4.Kind.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nQ() + rgbDevicePlan4.Fps);
		Rgb8[] array3 = new Rgb8[1];
		RgbRenderer.Render(scene2, array, 10.0, premiumAllowed: false, array3, snapshot: false);
		Rgb8 rgb3 = array3[0];
		RgbRenderer.Render(scene2, array, 11.0, premiumAllowed: false, array3, snapshot: false);
		Rgb8 rgb4 = array3[0];
		RgbRenderer.Render(rgbScene, array, 11.0, premiumAllowed: false, array3, snapshot: false);
		Rgb8 rgb5 = array3[0];
		RgbRenderer.Render(scene2, array, 10.0, premiumAllowed: false, array3, snapshot: true);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHI(), rgb3 == Rgb8.Black && rgb4 == rgb5 && array3[0] == rgb5, rgb3.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + rgb4.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + rgb5.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHH() + array3[0]);
		RgbScene scene3 = Scene(delegate(RgbSceneDto d)
		{
			d.Mine = new List<RgbMineDto>
			{
				new RgbMineDto
				{
					Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FcC(),
					Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGq(),
					Motion = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HV(),
					Pal = new List<string>
					{
						_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FEg(),
						_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw()
					},
					Bands = new Dictionary<string, string>
					{
						[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kX(),
						[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kY()
					}
				}
			};
			d.Prem = new RgbPremDto
			{
				Active = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FcC(),
				Bright = 100,
				Cfg = new Dictionary<string, RgbPremCfgDto> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FcC()] = new RgbPremCfgDto
				{
					Speed = 50,
					Dir = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()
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
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHi(), tuple3.Item1.G > tuple3.Item2.G * 3 && array5[1].G > array5[0].G * 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHJ() + tuple3.Item1.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + tuple3.Item2.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHj() + array5[0].ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + array5[1]);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHK(), 30, P(cls2.Caps with
		{
			StreamMaxFps = 60
		}, cls2.Zone).Fps);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHk(), 15, P(cls2.Caps with
		{
			StreamMaxFps = 15
		}, cls2.Zone).Fps);
		Cls cls3 = Classes[5];
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHL(), 2, P(cls3.Caps with
		{
			StreamMaxFps = 30
		}, cls3.Zone).Fps);
		Cls cls4 = Classes[4];
		t.Eq<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lQ() + 1, P(cls4.Caps, cls4.Zone, 1).Code);
		t.Eq<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lQ() + 4, P(cls4.Caps, cls4.Zone, 99).Code);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHm(), 25, P(cls4.Caps, cls4.Zone).DutyPct);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHN(), P(cls2.Caps, cls2.Zone).Anim == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lq() && P(cls4.Caps, cls4.Zone).Anim == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lR() && P(cls3.Caps, cls3.Zone).Anim == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lR() && RgbResolver.Resolve(scenes[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ht()], cls2.Caps, new RgbZone[1] { cls2.Zone }, RgbPolicy.Animate, premiumAllowed: true).Anim == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lo() && RgbResolver.Resolve(scenes[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT()], cls2.Caps, new RgbZone[1] { cls2.Zone }, RgbPolicy.Animate, premiumAllowed: true).Anim == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHn(), P(cls2.Caps, cls2.Zone).Premium && !RgbResolver.Resolve(scenes[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYA()], cls2.Caps, new RgbZone[1] { cls2.Zone }, RgbPolicy.Animate, premiumAllowed: false).Premium, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHO(), RgbResolver.Resolve(scenes[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ht()], new FakeDevice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kt(), new RgbTrace(), null)
		{
			CapsValue = cls2.Caps
		}, RgbPolicy.Animate, premiumAllowed: true).Code == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Cls cls5 = Classes.First((Cls c) => c.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FgZ());
		foreach (string item2 in RgbCatalog.Premium.Select((PremiumDef p) => p.Id))
		{
			PremiumDef premiumDef = RgbCatalog.ById(item2);
			RgbDevicePlan rgbDevicePlan5 = RgbResolver.Resolve(PremScene(item2, 100, 50, (premiumDef.Dirs.Length > 0) ? premiumDef.Dirs.Substring(0, 1) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), cls5.Caps, new RgbZone[1] { cls5.Zone }, RgbPolicy.Animate, premiumAllowed: true);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHo() + item2, rgbDevicePlan5.Streaming && rgbDevicePlan5.Premium && rgbDevicePlan5.Fps <= cls5.Caps.StreamMaxFps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		string[] array6 = new string[4]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ht(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hu(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HV()
		};
		foreach (string text9 in array6)
		{
			RgbDevicePlan rgbDevicePlan6 = RgbResolver.Resolve(Look(text9, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL()), cls5.Caps with
			{
				PreferHwForFree = true
			}, new RgbZone[1] { cls5.Zone }, RgbPolicy.Animate, premiumAllowed: false);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHP() + text9, rgbDevicePlan6.Streaming && !rgbDevicePlan6.Premium && !rgbDevicePlan6.Snapshot, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		RgbDevicePlan P(RgbDeviceCaps caps, RgbZone z, int ramFps = 4)
		{
			return RgbResolver.Resolve(scenes[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EYA()], caps, new RgbZone[1] { z }, RgbPolicy.Animate, premiumAllowed: true, ramFps);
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
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHp(), rgbDevicePlan != null && rgbDevicePlan.Kind == RgbOutputKind.Hw && rgbDevicePlan.Fps == 0 && !rgbDevicePlan.Streaming && rgbDevicePlan.Anim == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lo() && rgbDevicePlan.Hw.Take(2).All((RgbHwIntent h) => h.Mode == HwMode.Meteor && h.Speed == 34 && h.Bright == 71), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHQ(), rgbDevicePlan.Hw[2] == new RgbHwIntent(HwMode.Breath, RgbFxMath.ToLed(new Rgb8(238, 68, 0)), 82, 42) && !rgbScene.ZoneOn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHR()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbPolicy[] array = new RgbPolicy[2]
		{
			RgbPolicy.HoldGame,
			RgbPolicy.HoldNoLease
		};
		RgbDevicePlan rgbDevicePlan2;
		foreach (RgbPolicy rgbPolicy in array)
		{
			string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHr() + RgbWireNames.Policy(rgbPolicy);
			rgbDevicePlan2 = RgbResolver.Resolve(rgbScene, fakeDevice, rgbPolicy, premiumAllowed: false);
			t.Check(row, rgbDevicePlan2 != null && rgbDevicePlan2.Kind == RgbOutputKind.Hw && !rgbDevicePlan2.Streaming, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHS(), RgbResolver.Resolve(rgbScene, Device(nativeCaps with
		{
			HwModes = (RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow)
		}), RgbPolicy.Animate, premiumAllowed: false).Hw[0].Mode == HwMode.Rainbow, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHs(), RgbResolver.Resolve(rgbScene, Device(null, RgbFamily.AuraUsb), RgbPolicy.Animate, premiumAllowed: false).Hw[0].Mode == HwMode.Rainbow, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHT(), RgbResolver.Resolve(rgbScene, Device(nativeCaps with
		{
			ReadOnly = true
		}), RgbPolicy.Animate, premiumAllowed: false) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbScene scene = Selected(delegate(RgbSceneDto d)
		{
			d.DevOpt[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGR()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iR();
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHt(), RgbResolver.Resolve(scene, fakeDevice, RgbPolicy.Animate, premiumAllowed: false).Hw[0].Mode == HwMode.Rainbow, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbScene scene2 = Selected(delegate(RgbSceneDto d)
		{
			d.DevOn[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh()] = false;
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHU(), RgbResolver.Resolve(scene2, fakeDevice, RgbPolicy.Animate, premiumAllowed: false).Hw.Select((RgbHwIntent h) => h.Mode).SequenceEqual(new HwMode[3]
		{
			HwMode.Off,
			HwMode.Off,
			HwMode.Breath
		}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHu();
		RgbDevicePlan rgbDevicePlan3 = RgbResolver.Resolve(Selected(delegate(RgbSceneDto d)
		{
			d.On = false;
		}), fakeDevice, RgbPolicy.Animate, premiumAllowed: false);
		t.Check(row2, rgbDevicePlan3 != null && rgbDevicePlan3.Kind == RgbOutputKind.Off, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbScene scene3 = Selected(delegate(RgbSceneDto d)
		{
			d.Prem = new RgbPremDto
			{
				Active = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GB(),
				Bright = 90
			};
		});
		string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHV();
		rgbDevicePlan2 = RgbResolver.Resolve(scene3, fakeDevice, RgbPolicy.Animate, premiumAllowed: true);
		t.Check(row3, rgbDevicePlan2 != null && rgbDevicePlan2.Kind == RgbOutputKind.Frame && rgbDevicePlan2.Premium, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHv(), RgbResolver.Resolve(scene3, fakeDevice, RgbPolicy.Animate, premiumAllowed: false).Hw[0].Mode == HwMode.Meteor, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbScene rgbScene2 = Selected(delegate(RgbSceneDto d)
		{
			d.ArgbSegments = new Dictionary<string, List<RgbArgbSegmentDto>> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGr()] = new List<RgbArgbSegmentDto>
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
		string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHW();
		rgbDevicePlan2 = RgbResolver.Resolve(rgbScene2, fakeDevice, RgbPolicy.Animate, premiumAllowed: false);
		int num;
		if (rgbDevicePlan2 != null && rgbDevicePlan2.Kind == RgbOutputKind.Frame && rgbDevicePlan2.Streaming)
		{
			rgbDevicePlan2 = RgbResolver.Resolve(rgbScene2, fakeDevice, RgbPolicy.HoldGame, premiumAllowed: false);
			num = ((rgbDevicePlan2 != null && rgbDevicePlan2.Kind == RgbOutputKind.Frame && rgbDevicePlan2.Snapshot) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		t.Check(row4, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbScene scene4 = rgbScene.WithPower(new RgbPowerTrans(RgbPowerFx.Fade, 0.0, 1.0, On: true));
		string row5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHw();
		rgbDevicePlan2 = RgbResolver.Resolve(scene4, fakeDevice, RgbPolicy.Animate, premiumAllowed: false);
		t.Check(row5, rgbDevicePlan2 != null && rgbDevicePlan2.Kind == RgbOutputKind.Frame && rgbDevicePlan2.Streaming, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHX();
		rgbDevicePlan2 = RgbResolver.Resolve(Selected(delegate(RgbSceneDto d)
		{
			d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH()].Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HV();
		}), fakeDevice, RgbPolicy.Animate, premiumAllowed: false);
		t.Check(row6, rgbDevicePlan2 != null && rgbDevicePlan2.Kind == RgbOutputKind.Frame && rgbDevicePlan2.Streaming, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbScene scene5 = Scene(delegate(RgbSceneDto d)
		{
			d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()] = new RgbLookDto
			{
				Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT(),
				Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FEg(),
				Bright = 61,
				Speed = 20
			};
			d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH()] = new RgbLookDto
			{
				Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT(),
				Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw(),
				Bright = 23,
				Speed = 80
			};
		});
		RgbDevicePlan rgbDevicePlan4 = RgbResolver.Resolve(scene5, fakeDevice, RgbPolicy.Animate, premiumAllowed: false);
		RgbLedPoint[] array2 = RgbLedMap.Map(fakeDevice);
		Rgb8[] array3 = new Rgb8[array2.Length];
		RgbRenderer.Render(scene5, fakeDevice, array2, 0.0, premiumAllowed: false, array3);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHx(), rgbDevicePlan4.Kind == RgbOutputKind.Hw && rgbDevicePlan4.Hw[0] == new RgbHwIntent(HwMode.Static, array3[0], 20, 100) && rgbDevicePlan4.Hw[2] == new RgbHwIntent(HwMode.Static, array3[^1], 80, 100), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int[] array4 = new int[5] { 0, 1, 9, 40, 100 };
		for (int j = 0; j < array4.Length; j++)
		{
			int brightness = array4[j];
			RgbScene scene6 = Scene(delegate(RgbSceneDto d)
			{
				d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()] = new RgbLookDto
				{
					Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT(),
					Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGu(),
					Bright = brightness,
					Speed = 20
				};
				d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH()] = new RgbLookDto
				{
					Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT(),
					Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGS(),
					Bright = brightness,
					Speed = 80
				};
			});
			RgbRenderer.Render(scene6, fakeDevice, array2, 0.0, premiumAllowed: false, array3);
			RgbDevicePlan rgbDevicePlan5 = RgbResolver.Resolve(scene6, fakeDevice, RgbPolicy.Animate, premiumAllowed: false);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHY() + brightness, rgbDevicePlan5.Hw[0].Color == array3[0] && rgbDevicePlan5.Hw[1].Color == array3[12] && rgbDevicePlan5.Hw[2].Color == array3[^1] && rgbDevicePlan5.Hw.All((RgbHwIntent h) => h.Bright == ((brightness != 0) ? 100 : 0)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		RgbScene scene7 = Selected(delegate(RgbSceneDto d)
		{
			d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH()] = new RgbLookDto
			{
				Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT(),
				Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGS(),
				Bright = 9,
				Speed = 80
			};
		});
		RgbRenderer.Render(scene7, fakeDevice, array2, 0.0, premiumAllowed: false, array3);
		RgbDevicePlan rgbDevicePlan6 = RgbResolver.Resolve(scene7, fakeDevice, RgbPolicy.Animate, premiumAllowed: false);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHy(), rgbDevicePlan6.Hw[2] == new RgbHwIntent(HwMode.Static, array3[^1], 80, 100) && rgbDevicePlan6.Hw[0].Mode == HwMode.Meteor, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHZ();
		rgbDevicePlan2 = RgbResolver.Resolve(scene5, Device(nativeCaps with
		{
			PreferHwForStatic = false
		}), RgbPolicy.Animate, premiumAllowed: false);
		t.Check(row7, rgbDevicePlan2 != null && rgbDevicePlan2.Kind == RgbOutputKind.Frame && !rgbDevicePlan2.Snapshot, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHz();
		rgbDevicePlan2 = RgbResolver.Resolve(scene5, Device(nativeCaps with
		{
			HwModes = RgbHwModes.Rainbow
		}), RgbPolicy.Animate, premiumAllowed: false);
		t.Check(row8, rgbDevicePlan2 != null && rgbDevicePlan2.Kind == RgbOutputKind.Frame && !rgbDevicePlan2.Snapshot, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbSceneDto staticLayout = rgbScene2.ToDto();
		staticLayout.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()].Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT();
		staticLayout.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH()].Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT();
		string row9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FhA();
		rgbDevicePlan2 = RgbResolver.Resolve(Scene(delegate(RgbSceneDto d)
		{
			d.Looks = staticLayout.Looks;
			d.ArgbSegments = staticLayout.ArgbSegments;
		}), fakeDevice, RgbPolicy.Animate, premiumAllowed: false);
		t.Check(row9, rgbDevicePlan2 != null && rgbDevicePlan2.Kind == RgbOutputKind.Frame && !rgbDevicePlan2.Snapshot, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		FakeDevice Device(RgbDeviceCaps? caps = null, RgbFamily family = RgbFamily.MysticLight)
		{
			return new FakeDevice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FHq(), new RgbTrace(), null)
			{
				FamilyValue = family,
				CapsValue = (caps ?? nativeCaps),
				Zones = zones
			};
		}
		static RgbScene Selected(Action<RgbSceneDto>? edit = null)
		{
			Action<RgbSceneDto> edit2 = edit;
			return Scene(delegate(RgbSceneDto d)
			{
				d.DevOpt = new Dictionary<string, string>
				{
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGR()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KV(),
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGt()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd()
				};
				d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()] = new RgbLookDto
				{
					Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(),
					Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPA(),
					Bright = 71,
					Speed = 34
				};
				d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH()] = new RgbLookDto
				{
					Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ht(),
					Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGU(),
					Bright = 42,
					Speed = 82
				};
				edit2?.Invoke(d);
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
		for (int j = 0; j < array.Length; j++)
		{
			int i = array[j];
			RgbDevicePlan rgbDevicePlan = RgbResolver.Resolve(Wave(i, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ks()), fakeDevice, RgbPolicy.Animate, premiumAllowed: true);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fha() + i, rgbDevicePlan != null && rgbDevicePlan.Kind == RgbOutputKind.Hw && !rgbDevicePlan.Streaming && !rgbDevicePlan.Premium && rgbDevicePlan.Hw.Take(3).All(delegate(RgbHwIntent rgbHwIntent3)
			{
				if (rgbHwIntent3.Mode == HwMode.UserWave)
				{
					RgbWavePalette? wave2 = rgbHwIntent3.Wave;
					if (wave2.HasValue)
					{
						RgbWavePalette valueOrDefault2 = wave2.GetValueOrDefault();
						if (valueOrDefault2.Count == i && valueOrDefault2.C0 == new Rgb8(18, 52, 86) && valueOrDefault2.C1 == new Rgb8(120, 154, 188) && !valueOrDefault2.Reverse && rgbHwIntent3.Speed == 50)
						{
							return rgbHwIntent3.Bright == 60;
						}
					}
				}
				return false;
			}) && rgbDevicePlan.Hw[3].Mode == HwMode.Breath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		RgbScene rgbScene = Wave(4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ks());
		RgbDevicePlan rgbDevicePlan2 = RgbResolver.Resolve(rgbScene, fakeDevice, RgbPolicy.Animate, premiumAllowed: true);
		RgbDevicePlan rgbDevicePlan3 = RgbResolver.Resolve(Wave(4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kS()), fakeDevice, RgbPolicy.Animate, premiumAllowed: true);
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FhB();
		RgbWavePalette? wave = rgbDevicePlan3.Hw[0].Wave;
		int num;
		if (wave.HasValue)
		{
			RgbWavePalette valueOrDefault = wave.GetValueOrDefault();
			if (valueOrDefault.Reverse)
			{
				Rgb8 c = valueOrDefault.C0;
				if (c.R == 18 && c.G == 52 && c.B == 86)
				{
					num = ((rgbDevicePlan3.Hw[0].Color != RgbFxMath.ToLed(new Rgb8(18, 52, 86))) ? 1 : 0);
					goto IL_0237;
				}
			}
		}
		num = 0;
		goto IL_0237;
		IL_0237:
		t.Check(row, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbLedPoint[] array2 = RgbLedMap.Map(fakeDevice);
		Rgb8[] scratch = new Rgb8[array2.Length];
		RgbOutput rgbOutput = RgbRenderer.Compose(rgbDevicePlan2, rgbScene, array2, 0.0, premiumAllowed: true, scratch, null, 8L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fhb(), rgbOutput.Kind == RgbOutputKind.Hw && rgbOutput == RgbRenderer.Compose(rgbDevicePlan2, rgbScene, array2, 60.0, premiumAllowed: true, scratch, rgbOutput, 8L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FhC();
		int num2;
		if (!rgbDevicePlan2.Hw.AsSpan().SequenceEqual(rgbDevicePlan3.Hw))
		{
			RgbHwIntent rgbHwIntent4 = rgbDevicePlan2.Hw[0];
			RgbHwIntent rgbHwIntent5 = rgbDevicePlan2.Hw[0];
			wave = rgbDevicePlan2.Hw[0].Wave;
			rgbHwIntent5 = rgbHwIntent5 with
			{
				Wave = wave.Value with
				{
					C1 = Rgb8.Black
				}
			};
			num2 = ((rgbHwIntent4 != rgbHwIntent5) ? 1 : 0);
		}
		else
		{
			num2 = 0;
		}
		t.Check(row2, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbPolicy[] array3 = new RgbPolicy[2]
		{
			RgbPolicy.HoldGame,
			RgbPolicy.HoldNoLease
		};
		RgbDevicePlan rgbDevicePlan4;
		foreach (RgbPolicy rgbPolicy in array3)
		{
			string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fhc() + RgbWireNames.Policy(rgbPolicy);
			rgbDevicePlan4 = RgbResolver.Resolve(rgbScene, fakeDevice, rgbPolicy, premiumAllowed: true);
			t.Check(row3, rgbDevicePlan4 != null && rgbDevicePlan4.Kind == RgbOutputKind.Hw && !rgbDevicePlan4.Streaming, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		RgbScene rgbScene2 = Wave(4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ks(), delegate(RgbSceneDto d)
		{
			d.ArgbSegments = new Dictionary<string, List<RgbArgbSegmentDto>> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGs()] = new List<RgbArgbSegmentDto>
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
		string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FhD();
		rgbDevicePlan4 = RgbResolver.Resolve(rgbScene2, fakeDevice, RgbPolicy.Animate, premiumAllowed: true);
		t.Check(row4, rgbDevicePlan4 != null && rgbDevicePlan4.Kind == RgbOutputKind.Hw && !rgbDevicePlan4.SuppressPremium && rgbScene2.ArgbSegments.Count == 1 && RgbTopology.AppliesTo(rgbScene2, fakeDevice), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		FakeDevice fakeDevice2 = Device(caps with
		{
			HwModes = (caps.HwModes & ~RgbHwModes.UserWave)
		});
		RgbDevicePlan rgbDevicePlan5 = RgbResolver.Resolve(rgbScene2, fakeDevice2, RgbPolicy.Animate, premiumAllowed: true);
		RgbLedPoint[] array4 = RgbLedMap.Map(fakeDevice2, rgbScene2);
		RgbOutput rgbOutput2 = RgbRenderer.Compose(rgbDevicePlan5, rgbScene2, array4, 2.0, premiumAllowed: true, scratch, null, 1L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fhd(), rgbDevicePlan5 != null && rgbDevicePlan5.Kind == RgbOutputKind.Frame && rgbDevicePlan5.SuppressPremium && (object)rgbOutput2.Prem == null && rgbOutput2.Frame[0] != Rgb8.Black && rgbOutput2.Frame.Skip(6).Take(6).All((Rgb8 rgb) => rgb == Rgb8.Black), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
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
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FhE() + fakeDevice3.Family.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fhe(), rgbDevicePlan6.SuppressPremium && !rgbDevicePlan6.Premium && rgbDevicePlan6.Hw.All((RgbHwIntent rgbHwIntent3) => rgbHwIntent3.Mode != HwMode.UserWave) && (object)RgbRenderer.Compose(rgbDevicePlan6, rgbScene, array2, 2.0, premiumAllowed: true, scratch, null, 1L).Prem == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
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
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FhF(), rgbDevicePlan7.SuppressPremium && rgbOutput3.Kind == RgbOutputKind.Frame && !rgbOutput3.Frame.All((Rgb8 rgb) => rgb == Rgb8.Black) && rgbOutput3.Frame.AsSpan().SequenceEqual(array6) && (object)rgbOutput3.Prem == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbScene scene = rgbScene.WithPower(new RgbPowerTrans(RgbPowerFx.Fade, 0.0, 1.0, On: true));
		RgbDevicePlan rgbDevicePlan8 = RgbResolver.Resolve(scene, fakeDevice, RgbPolicy.Animate, premiumAllowed: true);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fhf(), rgbDevicePlan8.SuppressPremium && rgbDevicePlan8.Kind == RgbOutputKind.Frame && (object)RgbRenderer.Compose(rgbDevicePlan8, scene, array2, 0.5, premiumAllowed: true, scratch, null, 1L).Prem == null && RgbResolver.Resolve(rgbScene, fakeDevice, RgbPolicy.Animate, premiumAllowed: true).Hw[0].Mode == HwMode.UserWave, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FhG();
		rgbDevicePlan4 = RgbResolver.Resolve(Wave(4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ks(), delegate(RgbSceneDto d)
		{
			d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH()].Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HV();
		}), fakeDevice, RgbPolicy.Animate, premiumAllowed: true);
		t.Check(row5, rgbDevicePlan4 != null && rgbDevicePlan4.SuppressPremium && !rgbDevicePlan4.Premium, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fhg(), RgbResolver.Resolve(rgbScene, Device(caps with
		{
			ReadOnly = true
		}), RgbPolicy.Animate, premiumAllowed: true) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FhH();
		RgbDevicePlan rgbDevicePlan9 = RgbResolver.Resolve(Wave(4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ks(), delegate(RgbSceneDto d)
		{
			d.On = false;
		}), fakeDevice, RgbPolicy.Animate, premiumAllowed: true);
		t.Check(row6, rgbDevicePlan9 != null && rgbDevicePlan9.Kind == RgbOutputKind.Off, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fhh(), RgbResolver.Resolve(rgbScene, fakeDevice, RgbPolicy.Animate, premiumAllowed: false).Hw[0].Mode == HwMode.Meteor, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FhI();
		rgbDevicePlan4 = RgbResolver.Resolve(MineScene(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IM(), new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FeW()
		}, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ks()), fakeDevice, RgbPolicy.Animate, premiumAllowed: true);
		t.Check(row7, rgbDevicePlan4 != null && rgbDevicePlan4.Kind == RgbOutputKind.Frame && rgbDevicePlan4.Streaming && rgbDevicePlan4.Premium && !rgbDevicePlan4.SuppressPremium, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		FakeDevice Device(RgbDeviceCaps? rgbDeviceCaps = null, RgbFamily family = RgbFamily.MysticLight)
		{
			return new FakeDevice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fio(), new RgbTrace(), null)
			{
				FamilyValue = family,
				CapsValue = (rgbDeviceCaps ?? caps),
				Zones = zones
			};
		}
		static RgbScene Wave(int count = 4, string dir = "r", Action<RgbSceneDto>? edit = null)
		{
			Action<RgbSceneDto> edit2 = edit;
			return Scene(delegate(RgbSceneDto d)
			{
				d.On = true;
				d.Smooth = false;
				d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()] = new RgbLookDto
				{
					Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT(),
					Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGV(),
					Bright = 73,
					Speed = 0
				};
				d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH()] = new RgbLookDto
				{
					Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ht(),
					Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGU(),
					Bright = 40,
					Speed = 50
				};
				d.Mine = new List<RgbMineDto>
				{
					new RgbMineDto
					{
						Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FcC(),
						Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FEl(),
						Motion = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Il(),
						Pal = new string[4]
						{
							_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDa(),
							_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGv(),
							_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGW(),
							_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGw()
						}.Take(count).ToList()
					}
				};
				d.Prem = new RgbPremDto
				{
					Active = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FcC(),
					Bright = 60,
					Cfg = new Dictionary<string, RgbPremCfgDto> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FcC()] = new RgbPremCfgDto
					{
						Speed = 50,
						Dir = dir
					} }
				};
				d.DevOpt = new Dictionary<string, string> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGX()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KV() };
				edit2?.Invoke(d);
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
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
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
						if (rgbPolicy != 0)
						{
							num++;
							text = cls.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + item.Key + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + rgbPolicy;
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
						RgbClass @class = cls.Caps.Class;
						if (@class == RgbClass.UsbZone || @class == RgbClass.GpuAmd || false || (cls.Caps.Class == RgbClass.GpuNv && cls.Caps.StreamMaxFps == 0))
						{
							num4++;
						}
					}
				}
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fhi(), num == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgU() + num + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgv() + text);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FhJ(), num3 == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fhj() + num3);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FhK(), num4 == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fhk(), num2 > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FhL() + num2);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fhl(), 0, 0);
	}

	private static void Invariant9(RgbTest t)
	{
		RgbScene rgbScene = PremScene(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GX(), 90, 70, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kS());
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
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FhM(), num == 0 && num2 == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fhm() + num + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FhN() + num2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fhn(), num3 > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbLedPoint[] array = Pts(CaseGeometry.Preview.Select((RgbCasePoint p) => p.Fx), RgbGroup.Argb);
		Rgb8[] array2 = new Rgb8[array.Length];
		Rgb8[] array3 = new Rgb8[array.Length];
		Rgb8[] array4 = new Rgb8[array.Length];
		RgbRenderer.Render(rgbScene, array, 1.7, premiumAllowed: false, array2, snapshot: false);
		RgbRenderer.Render(scene, array, 1.7, premiumAllowed: true, array3, snapshot: false);
		RgbRenderer.Render(rgbScene, array, 1.7, premiumAllowed: true, array4, snapshot: false);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FhO(), array2.SequenceEqual(array3), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fho(), !array2.SequenceEqual(array4), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void FreeWaveHuePreservation(RgbTest t)
	{
		RgbZone[] obj = new RgbZone[5]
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
		RgbZone[] array = (RgbZone[])obj.Clone();
		array[0] = array[0]with
		{
			PreserveFreeWaveHue = true
		};
		RgbLedPoint[] array2 = RgbLedMap.Map(obj);
		RgbLedPoint[] array3 = RgbLedMap.Map(array);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FhP(), array3.Take(2).All((RgbLedPoint p) => p.PreserveFreeWaveHue) && array3.Skip(2).All((RgbLedPoint p) => !p.PreserveFreeWaveHue) && array2.All((RgbLedPoint p) => !p.PreserveFreeWaveHue) && array3.Select((RgbLedPoint p) => p with
		{
			PreserveFreeWaveHue = false
		}).SequenceEqual(array2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rgb8[] array4 = new Rgb8[array2.Length];
		Rgb8[] array5 = new Rgb8[array3.Length];
		double num16 = double.PositiveInfinity;
		double num17 = double.NegativeInfinity;
		double num18 = double.PositiveInfinity;
		double num19 = double.NegativeInfinity;
		int[] array6 = new int[3] { 37, 69, 100 };
		for (int i = 0; i < array6.Length; i++)
		{
			int num20 = array6[i];
			int[] array7 = new int[4] { 0, 15, 30, 60 };
			for (int j = 0; j < array7.Length; j++)
			{
				int num21 = array7[j];
				RgbScene scene6 = Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL(), num20);
				bool flag = true;
				bool flag2 = true;
				bool flag3 = true;
				bool flag4 = false;
				for (int k = 0; k < 360; k++)
				{
					double t3 = (double)k / 130.0;
					Render(scene6, array2, t3, num21, premium: false, array4);
					Render(scene6, array3, t3, num21, premium: false, array5);
					double num22 = Gap(array5[0], array5[1]);
					flag &= double.IsFinite(num22) && Math.Abs(num22 - 40.0) <= 5.0;
					flag2 &= Peak(array5[0]) == Peak(array4[0]) && Peak(array5[1]) == Peak(array4[1]);
					flag3 &= array4.AsSpan(2).SequenceEqual(array5.AsSpan(2));
					flag4 |= array5[0] != array4[0] || array5[1] != array4[1];
					if (num20 == 69 && num21 == 30)
					{
						double val = Gap(array4[0], array4[1]);
						num16 = Math.Min(num16, val);
						num17 = Math.Max(num17, val);
						num18 = Math.Min(num18, num22);
						num19 = Math.Max(num19, num22);
					}
				}
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fhp() + num20 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FhQ() + num21, flag && flag2 && flag3 && flag4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fhq(), num16 < 20.0 && num17 > 60.0 && num17 - num16 > 40.0 && num18 >= 35.0 && num19 <= 45.0 && num19 - num18 < 6.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		bool flag5 = true;
		array6 = new int[7] { 0, 1, 2, 10, 37, 69, 100 };
		int[] array8 = array6;
		foreach (int num23 in array8)
		{
			RgbScene scene7 = Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL(), num23);
			for (int m = 0; m < 360; m += 15)
			{
				Render(scene7, array2, (double)m / 130.0, 0, premium: false, array4);
				Render(scene7, array3, (double)m / 130.0, 0, premium: false, array5);
				flag5 &= Peak(array5[0]) == Peak(array4[0]) && Peak(array5[1]) == Peak(array4[1]);
				if (num23 <= 2)
				{
					flag5 &= array5.Take(2).All((Rgb8 rgb) => rgb == Rgb8.Black);
				}
			}
			double[] array9 = new double[6] { 0.0, 60.0, 120.0, 180.0, 240.0, 300.0 };
			foreach (double h in array9)
			{
				RgbF b2 = RgbFxMath.Hsv(h, 1.0, 1.0);
				RgbF c3 = RgbFxMath.Mix(in RgbEffects.OffBlack, in b2, (double)num23 / 100.0);
				flag5 &= RgbFxMath.ToLedPreserveHue(in c3) == RgbFxMath.ToLed(in c3);
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FhR(), flag5 && RgbFxMath.ToLedPreserveHue(in RgbEffects.OffBlack) == Rgb8.Black, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		bool flag6 = true;
		bool flag7 = true;
		bool flag8 = true;
		RgbAudio current = RgbAudioFeed.Current;
		try
		{
			RgbAudioFeed.Current = new RgbAudio(0.47, 0.62, 0.31, 0.24, 0.18);
			RgbScene[] array10 = new RgbScene[6]
			{
				Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL()),
				Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL()),
				Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ht(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL()),
				Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL()),
				PremScene(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fu(), 69, 45, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kT()),
				MineScene(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IM(), new string[2]
				{
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FeW()
				}, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ks())
			};
			double[] array9;
			foreach (RgbScene scene8 in array10)
			{
				array9 = new double[4] { 0.0, 0.3, 1.7, 9.3 };
				foreach (double t4 in array9)
				{
					array6 = new int[4] { 0, 15, 30, 60 };
					array8 = array6;
					foreach (int num25 in array8)
					{
						Render(scene8, array2, t4, num25, premium: true, array4);
						Render(scene8, array3, t4, num25, premium: true, array5);
						flag6 &= array4.AsSpan().SequenceEqual(array5);
					}
				}
			}
			RgbScene rgbScene = Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL(), 69);
			array9 = new double[4] { 0.0, 0.3, 1.7, 9.3 };
			foreach (double num26 in array9)
			{
				RgbRenderer.RenderDesign(rgbScene, array2, num26, premiumAllowed: false, array4, snapshot: false);
				RgbRenderer.RenderDesign(rgbScene, array3, num26, premiumAllowed: false, array5, snapshot: false);
				flag7 &= array4.AsSpan().SequenceEqual(array5);
				RgbPowerFx[] values = Enum.GetValues<RgbPowerFx>();
				foreach (RgbPowerFx kind in values)
				{
					bool[] array11 = new bool[2] { false, true };
					foreach (bool on in array11)
					{
						RgbScene scene9 = rgbScene.WithPower(new RgbPowerTrans(kind, 0.0, 2.0, on));
						Render(scene9, array2, num26, 0, premium: true, array4);
						Render(scene9, array3, num26, 0, premium: true, array5);
						flag8 &= array4.AsSpan().SequenceEqual(array5);
						Render(scene9, array2, num26, 30, premium: true, array4);
						Render(scene9, array3, num26, 30, premium: true, array5);
						flag8 &= array4.AsSpan().SequenceEqual(array5);
					}
				}
			}
		}
		finally
		{
			RgbAudioFeed.Current = current;
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fhr(), flag6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FhS(), flag7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fhs(), flag8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Render(Scene(delegate(RgbSceneDto d)
		{
			d.On = false;
			d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()] = new RgbLookDto
			{
				Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(),
				Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HG(),
				Bright = 69,
				Speed = 45
			};
		}), array3, 1.0, 30, premium: false, array5);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FhT(), array5.All((Rgb8 rgb) => rgb == Rgb8.Black), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Render(Scene(delegate(RgbSceneDto d)
		{
			d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()] = new RgbLookDto
			{
				Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(),
				Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HG(),
				Bright = 69,
				Speed = 45
			};
			d.Mine = new List<RgbMineDto>
			{
				new RgbMineDto
				{
					Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FcC(),
					Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGT(),
					Motion = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IM(),
					Pal = new List<string>
					{
						_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw(),
						_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FeW()
					},
					Devs = new Dictionary<string, bool> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH()] = false }
				}
			};
			d.Prem = new RgbPremDto
			{
				Active = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FcC(),
				Bright = 100,
				Cfg = new Dictionary<string, RgbPremCfgDto> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FcC()] = new RgbPremCfgDto
				{
					Speed = 45,
					Dir = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ks()
				} }
			};
		}), array3, 0.4, 0, premium: true, array5);
		Render(Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL(), 69), array3, 0.4, 0, premium: false, array4);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fht(), array5.AsSpan(0, 2).SequenceEqual(array4.AsSpan(0, 2)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		static double Gap(Rgb8 a, Rgb8 b)
		{
			return (Hue(b) - Hue(a) + 360.0) % 360.0;
		}
		static double Hue(Rgb8 c2)
		{
			int num27 = Peak(c2);
			byte b3 = Math.Min(c2.R, Math.Min(c2.G, c2.B));
			int num28 = num27 - b3;
			if (num28 == 0)
			{
				return double.NaN;
			}
			return (((num27 == c2.R) ? ((double)(c2.G - c2.B) / (double)num28) : ((num27 == c2.G) ? (2.0 + (double)(c2.B - c2.R) / (double)num28) : (4.0 + (double)(c2.R - c2.G) / (double)num28))) * 60.0 + 360.0) % 360.0;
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
		hintedZones[0] = hintedZones[0]with
		{
			FreeWaveStepDegrees = 40.0
		};
		RgbLedPoint[] array = RgbLedMap.Map(zones);
		RgbLedPoint[] array2 = RgbLedMap.Map(hintedZones);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FhU(), array.All((RgbLedPoint p) => !p.FreeWaveU.HasValue) && array2.Select((RgbLedPoint p) => p with
		{
			FreeWaveU = null
		}).SequenceEqual(array) && array[1].U == 0.5 && array2[0].FreeWaveU == 0.0 && array2[1].FreeWaveU.GetValueOrDefault() == 1.0 / 9.0 && array2.Skip(2).All((RgbLedPoint p) => !p.FreeWaveU.HasValue), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		double[] source = new double[6]
		{
			double.NaN,
			double.PositiveInfinity,
			double.NegativeInfinity,
			-1.0,
			0.0,
			361.0
		};
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fhu(), source.All((double step) => RgbLedMap.Map(new RgbZone[1] { zones[0]with
		{
			FreeWaveStepDegrees = step
		} }).All((RgbLedPoint p) => !p.FreeWaveU.HasValue)) && zones.Skip(1).All((RgbZone z) => RgbLedMap.Map(new RgbZone[1] { z with
		{
			FreeWaveStepDegrees = 40.0
		} }).All((RgbLedPoint p) => !p.FreeWaveU.HasValue)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbLedPoint[] array3 = RgbLedMap.Map(new RgbZone[2]
		{
			zones[0]with
			{
				FreeWaveStepDegrees = 40.0
			},
			new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 1, 1)
			{
				FreeWaveStepDegrees = 40.0
			}
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FhV(), array3[2].FreeWaveU.GetValueOrDefault() == 2.0 / 9.0 && array3[2].U == 2.0 / 3.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rgb8[] array4 = new Rgb8[array.Length];
		Rgb8[] array5 = new Rgb8[array.Length];
		RgbScene scene = Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL(), 100, 0);
		bool flag = true;
		bool flag2 = true;
		bool flag3 = false;
		double[] array6 = new double[6] { 0.0, 7.9, 8.0, 8.75, 9.0, 18.4 };
		foreach (double num in array6)
		{
			RgbRenderer.RenderDesign(scene, array, num, premiumAllowed: false, array4, snapshot: false);
			RgbRenderer.RenderDesign(scene, array2, num, premiumAllowed: false, array5, snapshot: false);
			flag &= array5[0] == RgbFxMath.Hsv(num * 40.0, 1.0, 1.0).ToRgb8() && array5[1] == RgbFxMath.Hsv(num * 40.0 + 40.0, 1.0, 1.0).ToRgb8() && array4[1] == RgbFxMath.Hsv(num * 40.0 + 180.0, 1.0, 1.0).ToRgb8();
			flag2 &= array4.AsSpan(2).SequenceEqual(array5.AsSpan(2));
			flag3 |= array4[1] != array5[1];
			RgbRenderer.Render(scene, array, num, premiumAllowed: false, array4, snapshot: false);
			RgbRenderer.Render(scene, array2, num, premiumAllowed: false, array5, snapshot: false);
			flag2 &= array4.AsSpan(2).SequenceEqual(array5.AsSpan(2));
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fhv(), flag && flag3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FhW(), flag2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbAudio current = RgbAudioFeed.Current;
		bool flag4 = true;
		try
		{
			RgbAudioFeed.Current = new RgbAudio(0.47, 0.62, 0.31, 0.24, 0.18);
			RgbScene[] array7 = new RgbScene[5]
			{
				Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL()),
				Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL()),
				Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ht(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL()),
				Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL()),
				MineScene(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IM(), new string[2]
				{
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FeW()
				}, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ks())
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
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fhw(), flag4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbScene dim = Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL(), 37, 80);
		bool flag5 = true;
		array6 = new double[3] { 0.2, 1.73, 4.9 };
		foreach (double num2 in array6)
		{
			RgbRenderer.Render(dim, array2, num2, premiumAllowed: false, array5, snapshot: false);
			for (int l = 0; l < 2; l++)
			{
				bool num3 = flag5;
				Rgb8 rgb3 = array5[l];
				RgbF b = RgbFxMath.Hsv(num2 * 200.0 + (double)(l * 40), 1.0, 1.0);
				RgbF c = RgbFxMath.Mix(in RgbEffects.OffBlack, in b, 0.37);
				flag5 = num3 & (rgb3 == RgbFxMath.ToLed(in c));
			}
			RgbRenderer.RenderSmooth(dim, array2, num2, 30, premiumAllowed: false, array5);
			for (int m = 0; m < 2; m++)
			{
				RgbF rgbF = RgbFxMath.Hsv((num2 - 1.0 / 120.0) * 200.0 + (double)(m * 40), 1.0, 1.0);
				RgbF rgbF2 = RgbFxMath.Hsv((num2 + 1.0 / 120.0) * 200.0 + (double)(m * 40), 1.0, 1.0);
				RgbF b = new RgbF((rgbF.R + rgbF2.R) * 0.185, (rgbF.G + rgbF2.G) * 0.185, (rgbF.B + rgbF2.B) * 0.185);
				Rgb8 rgb4 = RgbFxMath.ToLed(in b);
				flag5 &= Math.Abs(array5[m].R - rgb4.R) <= 1 && Math.Abs(array5[m].G - rgb4.G) <= 1 && Math.Abs(array5[m].B - rgb4.B) <= 1;
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FhX(), flag5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		bool flag6 = true;
		bool[] array8 = new bool[2] { false, true };
		foreach (bool on in array8)
		{
			RgbPowerFx[] values = Enum.GetValues<RgbPowerFx>();
			foreach (RgbPowerFx kind2 in values)
			{
				RgbRenderer.Render(dim.WithPower(new RgbPowerTrans(kind2, 0.0, 2.0, on)), array2, 0.7, premiumAllowed: false, array5, snapshot: false);
				for (int n = 0; n < 2; n++)
				{
					RgbLook look = dim.LookFor(RgbGroup.Mb);
					RgbFxPoint l2 = array2[n].Fx with
					{
						U = (double)n / 9.0
					};
					RgbF c2 = RgbEffects.Free(look, in l2, 0.7, in RgbEffects.OffBlack);
					bool num4 = flag6;
					Rgb8 rgb5 = array5[n];
					l2 = array[n].Fx;
					RgbF b = RgbPower.Apply(kind2, in l2, 0.35, in c2, on, in RgbEffects.OffBlack);
					flag6 = num4 & (rgb5 == RgbFxMath.ToLed(in b));
				}
			}
		}
		RgbScene scene3 = dim.WithPower(new RgbPowerTrans(RgbPowerFx.Fade, 0.0, 1.0, On: false));
		RgbRenderer.Render(scene3, array2, 1.0, premiumAllowed: false, array5, snapshot: false);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fhx(), flag6 && array5.All((Rgb8 rgb2) => rgb2 == Rgb8.Black), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		FakeDevice device = new FakeDevice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FhY(), new RgbTrace(), null)
		{
			Zones = hintedZones
		};
		RgbRenderer.RenderSnapshot(scene3, device, array2, premiumAllowed: false, array5);
		RgbRenderer.Render(dim, array2, 3.1, premiumAllowed: false, array4, snapshot: false);
		bool flag7 = array4.AsSpan().SequenceEqual(array5);
		RgbRenderer.Render(Scene(delegate(RgbSceneDto d)
		{
			d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()].Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU();
			d.DevOn[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH()] = false;
		}), array2, 1.0, premiumAllowed: false, array5, snapshot: false);
		bool flag8 = array5.Take(2).All((Rgb8 rgb2) => rgb2 == Rgb8.Black) && array5.Skip(2).All((Rgb8 rgb2) => rgb2 != Rgb8.Black);
		RgbRenderer.Render(Scene(delegate(RgbSceneDto d)
		{
			d.On = false;
		}), array2, 1.0, premiumAllowed: false, array5, snapshot: false);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fhy(), flag7 && flag8 && array5.All((Rgb8 rgb2) => rgb2 == Rgb8.Black), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbDeviceCaps caps = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, 30, HwSpeed: false, HwBrightness: false, PreferHwForFree: false);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FhZ(), Policies.All(delegate(RgbPolicy policy)
		{
			RgbDevicePlan rgbDevicePlan = RgbResolver.Resolve(dim, caps, zones, policy, premiumAllowed: false);
			RgbDevicePlan rgbDevicePlan2 = RgbResolver.Resolve(dim, caps, hintedZones, policy, premiumAllowed: false);
			return rgbDevicePlan.Code == rgbDevicePlan2.Code && rgbDevicePlan.Fps == rgbDevicePlan2.Fps && rgbDevicePlan.Hw.SequenceEqual(rgbDevicePlan2.Hw);
		}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		for (int num5 = 0; num5 < 10; num5++)
		{
			RgbRenderer.Render(dim, array2, (double)num5 * 0.033, premiumAllowed: false, array5, snapshot: false);
		}
		long allocatedBytesForCurrentThread = GC.GetAllocatedBytesForCurrentThread();
		for (int num6 = 0; num6 < 200; num6++)
		{
			RgbRenderer.Render(dim, array2, (double)num6 * 0.033, premiumAllowed: false, array5, snapshot: false);
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fhz(), GC.GetAllocatedBytesForCurrentThread() - allocatedBytesForCurrentThread < 1024, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Renderer(RgbTest t)
	{
		RgbLedPoint[] pts = Pts(CaseGeometry.Preview.Select((RgbCasePoint p) => p.Fx), RgbGroup.Mb).Select((RgbLedPoint p, int i) => p with
		{
			Group = CaseGeometry.Preview[i].Group
		}).ToArray();
		Rgb8[] buf = new Rgb8[pts.Length];
		RgbRenderer.Render(Scene(delegate(RgbSceneDto d)
		{
			d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()].Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU();
			d.DevOn[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh()] = false;
		}), pts, 2.2, premiumAllowed: false, buf, snapshot: false);
		bool flag = pts.Select((RgbLedPoint p, int i) => (p: p, i: i)).Where(delegate((RgbLedPoint p, int i) x)
		{
			(RgbLedPoint, int) tuple3 = x;
			return tuple3.Item1.Group == RgbGroup.Argb;
		}).All(((RgbLedPoint p, int i) x) => buf[x.i] == Rgb8.Black);
		bool flag2 = pts.Select((RgbLedPoint p, int i) => (p: p, i: i)).Where(delegate((RgbLedPoint p, int i) x)
		{
			(RgbLedPoint, int) tuple2 = x;
			return tuple2.Item1.Group != RgbGroup.Argb;
		}).All(((RgbLedPoint p, int i) x) => buf[x.i] != Rgb8.Black);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIA(), flag && flag2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbRenderer.Render(Scene(delegate(RgbSceneDto d)
		{
			d.On = false;
		}), pts, 2.2, premiumAllowed: false, buf, snapshot: false);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIa(), buf.All((Rgb8 c) => c == Rgb8.Black), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbRenderer.RenderDesign(Scene(delegate(RgbSceneDto d)
		{
			d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()] = new RgbLookDto
			{
				Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT(),
				Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fbw(),
				Bright = 100,
				Speed = 0
			};
		}), pts, 0.0, premiumAllowed: false, buf, snapshot: false);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIB(), buf[21] == new Rgb8(byte.MaxValue, 0, 0) && buf[0] == new Rgb8(124, 77, byte.MaxValue).ScalePct(85), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Throws<ArgumentException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIb(), delegate
		{
			RgbRenderer.Render(RgbScene.Default, pts, 0.0, premiumAllowed: false, new Rgb8[3], snapshot: false);
		});
		FakeDevice device = new FakeDevice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ks(), new RgbTrace(), null);
		RgbLedPoint[] array = new RgbLedPoint[1]
		{
			new RgbLedPoint(RgbGroup.Mb, 100.0, 100.0, 0)
		};
		Rgb8[] array2 = new Rgb8[1];
		RgbScene scene = Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ht(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIC(), 100);
		RgbRenderer.RenderSnapshot(scene, device, array, premiumAllowed: false, array2);
		Rgb8 rgb = array2[0];
		RgbRenderer.Render(scene, device, array, 3.1, premiumAllowed: false, array2);
		Rgb8 rgb2 = RgbFxMath.ToLed(new Rgb8(31, 224, 168));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIc(), rgb == rgb2 && array2[0] != rgb, rgb.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ask() + array2[0]);
		Rgb8[] array3 = new Rgb8[pts.Length];
		Rgb8[] array4 = new Rgb8[pts.Length];
		bool flag3 = true;
		(RgbScene, bool, bool)[] array5 = new(RgbScene, bool, bool)[3]
		{
			(Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL(), 85, 80), false, false),
			(PremScene(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fu(), 100, 50, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ks()), true, false),
			(PremScene(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gl(), 60, 70, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kS()), true, true)
		};
		double[] array6;
		for (int j = 0; j < array5.Length; j++)
		{
			(RgbScene, bool, bool) tuple = array5[j];
			RgbScene item = tuple.Item1;
			bool item2 = tuple.Item2;
			bool item3 = tuple.Item3;
			array6 = new double[3] { 0.0, 1.3, 7.9 };
			foreach (double t2 in array6)
			{
				RgbRenderer.RenderDesign(item, pts, t2, item2, array3, item3);
				RgbRenderer.Render(item, pts, t2, item2, array4, item3);
				for (int l = 0; l < pts.Length; l++)
				{
					Rgb8 rgb3 = RgbFxMath.ToLed(array3[l]);
					flag3 &= Math.Abs(rgb3.R - array4[l].R) <= 1 && Math.Abs(rgb3.G - array4[l].G) <= 1 && Math.Abs(rgb3.B - array4[l].B) <= 1;
				}
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FID(), flag3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rgb8 rgb4 = RgbFxMath.ToLed(new Rgb8(43, byte.MaxValue, 28));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FId(), rgb4.G == byte.MaxValue && rgb4.R < 10 && rgb4.B < 7 && RgbFxMath.ToLed(new Rgb8(byte.MaxValue, byte.MaxValue, byte.MaxValue)) == new Rgb8(byte.MaxValue, byte.MaxValue, byte.MaxValue) && RgbFxMath.ToLed(Rgb8.Black) == Rgb8.Black && RgbFxMath.ToLed(new Rgb8(byte.MaxValue, 0, 0)) == new Rgb8(byte.MaxValue, 0, 0), rgb4.ToHex());
		RgbScene scene2 = Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL(), 85, 80);
		Rgb8[] array7 = new Rgb8[pts.Length];
		RgbRenderer.RenderSnapshot(scene2, device, pts, premiumAllowed: false, array7);
		RgbRenderer.Render(scene2, device, pts, 3.1, premiumAllowed: false, buf);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIE(), array7.SequenceEqual(buf), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbScene scene3 = PremScene(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gl(), 80, 60, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kS());
		RgbScene scene4 = Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL(), 85, 30);
		Rgb8[] array8 = new Rgb8[pts.Length];
		for (int m = 0; m < 60; m++)
		{
			RgbRenderer.Render(scene3, pts, (double)m * 0.05, premiumAllowed: true, array8, snapshot: false);
			RgbRenderer.Render(scene4, pts, (double)m * 0.05, premiumAllowed: false, array8, snapshot: false);
			RgbRenderer.Render(scene3, pts, (double)m * 0.05, premiumAllowed: true, array8, snapshot: true);
		}
		long allocatedBytesForCurrentThread = GC.GetAllocatedBytesForCurrentThread();
		for (int n = 0; n < 200; n++)
		{
			RgbRenderer.Render(scene3, pts, (double)n * 0.033, premiumAllowed: true, array8, snapshot: false);
			RgbRenderer.Render(scene4, pts, (double)n * 0.033, premiumAllowed: false, array8, snapshot: false);
		}
		long num = GC.GetAllocatedBytesForCurrentThread() - allocatedBytesForCurrentThread;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIe(), num < 1024, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIF() + num);
		Rgb8[] array9 = new Rgb8[pts.Length];
		RgbDevicePlan plan = new RgbDevicePlan
		{
			Kind = RgbOutputKind.Frame,
			Fps = 0
		};
		RgbOutput rgbOutput = RgbRenderer.Compose(plan, RgbScene.Default, pts, 0.0, premiumAllowed: false, array9, null, 4L);
		RgbOutput rgbOutput2 = RgbRenderer.Compose(plan, RgbScene.Default, pts, 9.0, premiumAllowed: false, array9, rgbOutput, 4L);
		RgbOutput rgbOutput3 = RgbRenderer.Compose(plan, RgbScene.Default, pts, 9.0, premiumAllowed: false, array9, rgbOutput, 5L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIf(), rgbOutput == rgbOutput2 && rgbOutput.Kind == RgbOutputKind.Frame && !rgbOutput.Streaming && rgbOutput.Revision == 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIG(), rgbOutput != rgbOutput3 && rgbOutput3.Revision == 5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIg(), rgbOutput.Frame != array9 && rgbOutput.Frame.Length == pts.Length, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbDevicePlan plan2 = new RgbDevicePlan
		{
			Kind = RgbOutputKind.Frame,
			Fps = 30
		};
		RgbOutput rgbOutput4 = RgbRenderer.Compose(plan2, scene2, pts, 0.0, premiumAllowed: false, array9, null, 6L);
		RgbOutput rgbOutput5 = RgbRenderer.Compose(plan2, scene2, pts, 0.5, premiumAllowed: false, array9, rgbOutput4, 6L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIH(), rgbOutput4.Streaming && rgbOutput4 != rgbOutput5 && !rgbOutput4.Frame.SequenceEqual(rgbOutput5.Frame), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbDevicePlan plan3 = new RgbDevicePlan
		{
			Kind = RgbOutputKind.Frame,
			Fps = 0,
			Snapshot = true
		};
		RgbOutput rgbOutput6 = RgbRenderer.Compose(plan3, scene2, pts, 77.0, premiumAllowed: false, array9, null, 7L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIh(), rgbOutput6.Frame.SequenceEqual(array7) && !rgbOutput6.Streaming, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbDevicePlan? plan4 = RgbResolver.Resolve(Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ht(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL()), Classes[0].Caps, new RgbZone[1] { Classes[0].Zone }, RgbPolicy.HoldGame, premiumAllowed: true);
		RgbOutput rgbOutput7 = RgbRenderer.Compose(plan4, Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ht(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL()), pts, 0.0, premiumAllowed: false, array9, null, 8L);
		RgbOutput rgbOutput8 = RgbRenderer.Compose(plan4, Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ht(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL()), pts, 3.0, premiumAllowed: false, array9, rgbOutput7, 8L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FII(), rgbOutput7.Kind == RgbOutputKind.Hw && rgbOutput7.Hw.Length == 1 && rgbOutput7.Hw[0].Mode == HwMode.Breath && rgbOutput7 == rgbOutput8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbOutput rgbOutput9 = RgbRenderer.Compose(RgbDevicePlan.Off, RgbScene.Default, pts, 0.0, premiumAllowed: false, array9, null, 9L);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIi(), rgbOutput9.Kind == RgbOutputKind.Off && rgbOutput9.Revision == 9, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbLedPoint[] array10 = RgbLedMap.Map(new RgbZone[2]
		{
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 120),
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 1, 60)
		});
		Rgb8[] array11 = new Rgb8[array10.Length];
		RgbScene scene5 = Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL(), 85, 60);
		bool flag4 = true;
		array6 = new double[3] { 0.0, 1.7, 9.3 };
		foreach (double t3 in array6)
		{
			RgbRenderer.RenderDesign(scene5, array10, t3, premiumAllowed: false, array11, snapshot: false);
			for (int num2 = 0; num2 < 60; num2++)
			{
				flag4 &= array11[2 * num2] == array11[120 + num2];
			}
		}
		bool flag5 = RgbFxMath.Hsv(272.0 + array10[0].X * 0.9 + array10[0].Y * 0.45, 1.0, 1.0).ToRgb8() != RgbFxMath.Hsv(272.0 + array10[120].X * 0.9 + array10[120].Y * 0.45, 1.0, 1.0).ToRgb8();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIJ(), flag4 && flag5 && array10[0].U == 0.0 && array10[60].U == 0.5 && array10[150].U == 0.5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbLedPoint[] array12 = RgbLedMap.Map(new RgbZone[2]
		{
			new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, 0, 8),
			new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, 2, 8)
		});
		Rgb8[] ramBuf = new Rgb8[16];
		RgbRenderer.RenderDesign(scene5, array12, 4.2, premiumAllowed: false, ramBuf, snapshot: false);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIj(), Enumerable.Range(0, 8).All((int i) => ramBuf[i] == ramBuf[8 + i]) && ramBuf[0] != ramBuf[4], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIK(), RgbRenderer.SmoothSamples(0) == 1 && RgbRenderer.SmoothSamples(2) == 8 && RgbRenderer.SmoothSamples(4) == 8 && RgbRenderer.SmoothSamples(10) == 6 && RgbRenderer.SmoothSamples(30) == 2 && RgbRenderer.SmoothSamples(60) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbScene rgbScene = Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL(), 85, 100);
		RgbDevicePlan plan5 = new RgbDevicePlan
		{
			Kind = RgbOutputKind.Frame,
			Fps = 4
		};
		RgbOutput rgbOutput10 = RgbRenderer.Compose(plan5, rgbScene, pts, 5.0, premiumAllowed: false, array9, null, 10L);
		double[] array13 = new double[pts.Length * 3];
		Rgb8[] array14 = new Rgb8[pts.Length];
		for (int num3 = 0; num3 < 8; num3++)
		{
			RgbRenderer.RenderDesign(rgbScene, pts, 5.0 + 0.25 * (((double)num3 + 0.5) / 8.0 - 0.5), premiumAllowed: false, array14, snapshot: false);
			for (int num4 = 0; num4 < pts.Length; num4++)
			{
				array13[num4 * 3] += (int)array14[num4].R;
				array13[num4 * 3 + 1] += (int)array14[num4].G;
				array13[num4 * 3 + 2] += (int)array14[num4].B;
			}
		}
		bool flag6 = true;
		for (int num5 = 0; num5 < pts.Length; num5++)
		{
			RgbF c2 = new RgbF(array13[num5 * 3] / 8.0, array13[num5 * 3 + 1] / 8.0, array13[num5 * 3 + 2] / 8.0);
			Rgb8 rgb5 = RgbFxMath.ToLed(in c2);
			flag6 &= Math.Abs(rgb5.R - rgbOutput10.Frame[num5].R) <= 2 && Math.Abs(rgb5.G - rgbOutput10.Frame[num5].G) <= 2 && Math.Abs(rgb5.B - rgbOutput10.Frame[num5].B) <= 2;
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIk(), flag6 && rgbOutput10.Streaming, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbScene scene6 = Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL(), 85, 0);
		RgbLedPoint[] array15 = new RgbLedPoint[1]
		{
			new RgbLedPoint(RgbGroup.Gpu, 0.0, 0.0, 0)
		};
		Rgb8[] array16 = new Rgb8[1];
		Rgb8[] array17 = new Rgb8[1];
		RgbRenderer.Render(scene6, array15, 0.5, premiumAllowed: false, array16, snapshot: false);
		int[] array18 = new int[3] { 2, 4, 30 };
		for (int num6 = 0; num6 < array18.Length; num6++)
		{
			int fps = array18[num6];
			RgbRenderer.RenderSmooth(scene6, array15, 0.5, fps, premiumAllowed: false, array17);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIL() + fps, Math.Abs(array16[0].R - array17[0].R) <= 1 && Math.Abs(array16[0].G - array17[0].G) <= 1 && Math.Abs(array16[0].B - array17[0].B) <= 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		RgbScene rgbScene2 = Scene(delegate(RgbSceneDto d)
		{
			d.Looks[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()] = new RgbLookDto
			{
				Fx = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU(),
				Color = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FbL(),
				Bright = 85,
				Speed = 100
			};
			d.Smooth = false;
		});
		RgbOutput rgbOutput11 = RgbRenderer.Compose(plan5, rgbScene2, pts, 5.0, premiumAllowed: false, array9, null, 11L);
		Rgb8[] array19 = new Rgb8[pts.Length];
		RgbRenderer.Render(rgbScene2, pts, 5.0, premiumAllowed: false, array19, snapshot: false);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIl(), rgbOutput11.Frame.SequenceEqual(array19) && !rgbOutput11.Frame.SequenceEqual(rgbOutput10.Frame), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbScene scene7 = Look(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fW(), 100);
		RgbOutput rgbOutput12 = RgbRenderer.Compose(plan5, scene7, pts, 5.0, premiumAllowed: false, array9, null, 12L);
		RgbRenderer.Render(scene7, pts, 5.0, premiumAllowed: false, array19, snapshot: false);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIM(), rgbOutput12.Frame.SequenceEqual(array19), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbOutput rgbOutput13 = RgbRenderer.Compose(plan3, rgbScene, pts, 77.0, premiumAllowed: false, array9, null, 13L);
		Rgb8[] array20 = new Rgb8[pts.Length];
		RgbRenderer.RenderSnapshot(rgbScene, device, pts, premiumAllowed: false, array20);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIm(), rgbOutput13.Frame.SequenceEqual(array20), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIN(), RgbScene.Default.Smooth && rgbScene.Smooth && !rgbScene2.Smooth && rgbScene2.ToDto().Smooth == false && RgbSceneValidator.TryParse(rgbScene2.ToDto(), DateTime.UtcNow, out var scene8, out var _) && !scene8.Smooth, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		for (int num7 = 0; num7 < 20; num7++)
		{
			RgbRenderer.RenderSmooth(scene3, pts, (double)num7 * 0.25, 4, premiumAllowed: true, array8);
		}
		long allocatedBytesForCurrentThread2 = GC.GetAllocatedBytesForCurrentThread();
		for (int num8 = 0; num8 < 200; num8++)
		{
			RgbRenderer.RenderSmooth(scene3, pts, (double)num8 * 0.25, 4, premiumAllowed: true, array8);
		}
		long num9 = GC.GetAllocatedBytesForCurrentThread() - allocatedBytesForCurrentThread2;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIn(), num9 < 1024, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIF() + num9);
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
		RgbOutput value;
		bool flag = mb.TryTake(out value);
		RgbOutput value2;
		bool flag2 = mb.TryTake(out value2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIO(), rgbOutput4 == null && rgbOutput5 == rgbOutput && rgbOutput6 == rgbOutput2 && flag && value == rgbOutput3 && !flag2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIo(), mb.Posted == 3 && mb.Superseded == 2 && mb.Taken == 1 && !mb.HasValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Throws<ArgumentNullException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIP(), delegate
		{
			mb.Post(null);
		});
		RgbMailbox<object> box = new RgbMailbox<object>();
		long taken = 0L;
		int done = 0;
		Thread[] array = (from _ in Enumerable.Range(0, 2)
			select new Thread((ThreadStart)delegate
			{
				for (int k = 0; k < 20000; k++)
				{
					box.Post(new object());
				}
				Interlocked.Increment(ref done);
			})).ToArray();
		Thread thread = new Thread((ThreadStart)delegate
		{
			while (Volatile.Read(ref done) < 2 || box.HasValue)
			{
				if (box.TryTake(out var _))
				{
					taken++;
				}
			}
		});
		Thread[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].Start();
		}
		thread.Start();
		array2 = array;
		for (int j = 0; j < array2.Length; j++)
		{
			array2[j].Join();
		}
		thread.Join();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIp(), box.Posted == 40000 && taken + box.Superseded == 40000 && box.Taken == taken, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIQ() + box.Posted + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIq() + taken + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LZ() + box.Superseded);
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
		RgbLane rgbLane = new RgbLane(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIR(), new FakeClock(1000000L));
		FakeDevice fakeDevice = new FakeDevice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr(), rgbTrace, holdGate);
		rgbLane.Add(fakeDevice);
		rgbLane.Publish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr(), Out(5L));
		int num = rgbLane.Pump();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIS(), rgbTrace.Events.SequenceEqual(new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIs(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIT(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIt()
		}) && num == 0, rgbTrace.ToString());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIU(), -1, rgbLane.Pump());
		rgbLane.Publish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr(), Out(5L));
		rgbLane.Pump();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIu(), fakeDevice.ApplyCount == 2 && rgbLane.Held == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbTrace rgbTrace2 = new RgbTrace();
		HoldGate holdGate2 = new HoldGate();
		RgbLane rgbLane2 = new RgbLane(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIV(), new FakeClock(1000000L));
		FakeDevice fakeDevice2 = new FakeDevice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr(), rgbTrace2, holdGate2);
		rgbLane2.Add(fakeDevice2);
		rgbLane2.Publish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr(), Out(7L));
		rgbLane2.Pump();
		rgbLane2.Publish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr(), Out(7L));
		rgbLane2.Pump();
		bool ok = fakeDevice2.ApplyCount == 1 && rgbLane2.Held == 1 && rgbTrace2.Events.Count((string e) => e.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azU(), StringComparison.Ordinal)) == 1 && rgbTrace2.Events.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIv()) && rgbTrace2.Events.Count((string e) => e == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIt()) == 1;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIW(), ok, rgbTrace2.ToString());
		holdGate2.SetPolicy(RgbPolicy.HoldGame);
		rgbLane2.Publish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr(), Out(7L));
		rgbLane2.Pump();
		rgbLane2.Publish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr(), Out(7L));
		rgbLane2.Pump();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIw(), fakeDevice2.ApplyCount == 2 && rgbLane2.Held == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbTrace rgbTrace3 = new RgbTrace();
		RgbLane rgbLane3 = new RgbLane(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIX(), new FakeClock(1000000L));
		rgbLane3.Add(new FakeDevice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr(), rgbTrace3, null));
		rgbLane3.Publish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr(), Out(1L));
		rgbLane3.Publish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr(), Out(2L));
		rgbLane3.Publish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr(), Out(3L));
		rgbLane3.Pump();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIx(), rgbTrace3.Only(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azU()).SequenceEqual(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIY() }) && rgbLane3.Superseded == 2, rgbTrace3.ToString());
		RgbTrace rgbTrace4 = new RgbTrace();
		RgbLane rgbLane4 = new RgbLane(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIy(), new FakeClock(1000000L));
		FakeDevice fakeDevice3 = new FakeDevice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIZ(), rgbTrace4, null)
		{
			Throw = true
		};
		FakeDevice fakeDevice4 = new FakeDevice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIz(), rgbTrace4, null);
		rgbLane4.Add(fakeDevice3);
		rgbLane4.Add(fakeDevice4);
		RgbSelftestRunner.Capture.Clear();
		rgbLane4.Publish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIZ(), Out(1L));
		rgbLane4.Publish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIz(), Out(1L));
		rgbLane4.Pump();
		bool flag = !rgbLane4.Publish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIZ(), Out(2L));
		rgbLane4.Publish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIz(), Out(2L));
		rgbLane4.Pump();
		fakeDevice3.Throw = false;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FiA(), rgbLane4.IsFaulted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIZ()) && !rgbLane4.IsFaulted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIz()) && fakeDevice4.ApplyCount == 2 && fakeDevice3.ApplyCount == 0 && flag && rgbLane4.Faults == 1, rgbTrace4.ToString());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fia(), RgbSelftestRunner.Capture.Count(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FiB()) == 1, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), RgbSelftestRunner.Capture.Lines));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fib(), rgbTrace4.Events.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FiC()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		FakeClock fakeClock = new FakeClock(1000000L);
		RgbTrace trace = new RgbTrace();
		RgbLane rgbLane5 = new RgbLane(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fic(), fakeClock);
		FakeDevice fakeDevice5 = new FakeDevice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr(), trace, null);
		rgbLane5.Add(fakeDevice5);
		rgbLane5.SetPacing(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr(), 100);
		rgbLane5.Publish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr(), Out(1L));
		rgbLane5.Pump();
		rgbLane5.Publish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr(), Out(2L));
		int num2 = rgbLane5.Pump();
		fakeClock.Advance(60L);
		int num3 = rgbLane5.Pump();
		fakeClock.Advance(40L);
		int num4 = rgbLane5.Pump();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FiD(), num2 == 100 && num3 == 40 && num4 == 0 && fakeDevice5.ApplyCount == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cqy() + num2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG() + num3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG() + num4 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LY() + fakeDevice5.ApplyCount);
		FakeClock clock = new FakeClock(1000000L);
		RgbTrace trace2 = new RgbTrace();
		RgbLane rgbLane6 = new RgbLane(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fid(), clock);
		FakeDevice device = new FakeDevice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI(), trace2, null)
		{
			Clock = clock,
			CostMs = 30
		};
		rgbLane6.Add(device);
		rgbLane6.SetPacing(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI(), 0, 25);
		rgbLane6.Publish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI(), Out(1L));
		rgbLane6.Pump();
		rgbLane6.Publish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI(), Out(2L));
		int actual = rgbLane6.Pump();
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FiE(), 90, actual);
		RgbTrace rgbTrace5 = new RgbTrace();
		RgbLane rgbLane7 = new RgbLane(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fie(), new FakeClock(1000000L));
		FakeDevice fakeDevice6 = new FakeDevice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr(), rgbTrace5, null);
		fakeDevice6.FPort.Health = DeviceHealthState.Disabled;
		rgbLane7.Add(fakeDevice6);
		rgbLane7.Publish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr(), Out(1L));
		rgbLane7.Pump();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FiF(), rgbTrace5.Events.Count == 0 && rgbLane7.Skipped == 1 && fakeDevice6.ApplyCount == 0, rgbTrace5.ToString());
		RgbTrace rgbTrace6 = new RgbTrace();
		RgbLane rgbLane8 = new RgbLane(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fif(), new FakeClock(1000000L));
		rgbLane8.Add(new FakeDevice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr(), rgbTrace6, null));
		rgbLane8.Pause();
		rgbLane8.Publish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr(), Out(1L));
		rgbLane8.Publish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr(), Out(2L));
		bool flag2 = rgbLane8.Pump() == -1 && rgbTrace6.Events.Count == 0 && rgbLane8.HasPending;
		rgbLane8.Resume();
		rgbLane8.Pump();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FiG(), flag2 && rgbTrace6.Only(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azU()).SequenceEqual(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fig() }), rgbTrace6.ToString());
		RgbTrace tr = new RgbTrace();
		RgbLane lane = new RgbLane(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FiH(), new FakeClock(1000000L));
		lane.Add(new FakeDevice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr(), tr, null));
		t.Throws<InvalidOperationException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fih(), delegate
		{
			lane.Add(new FakeDevice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr(), tr, null));
		});
		lane.Publish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr(), Out(1L));
		lane.Pump();
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FiI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fii(), lane.StatsLine());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FiJ(), lane.Remove(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr()) && !lane.Remove(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr()) && !lane.Publish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr(), Out(2L)) && lane.DeviceCount == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void LaneThreaded(RgbTest t)
	{
		ManualResetEventSlim applied = new ManualResetEventSlim(initialState: false);
		try
		{
			RgbTrace trace = new RgbTrace();
			RgbLane lane = new RgbLane(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCZ());
			lane.Add(new FakeDevice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr(), trace, null)
			{
				OnApply = delegate
				{
					applied.Set();
				}
			});
			lane.Start();
			try
			{
				lane.Publish(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FIr(), Out(1L));
				bool flag = applied.Wait(5000);
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fij(), flag && lane.WaitIdle(2000) && SpinWait.SpinUntil(() => lane.Wakeups > 0, 2000), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				long wakeups = lane.Wakeups;
				Thread.Sleep(150);
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FiK(), lane.Wakeups == wakeups, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fik() + wakeups + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZB() + lane.Wakeups);
				t.Throws<InvalidOperationException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FiL(), delegate
				{
					lane.Pump();
				});
			}
			finally
			{
				t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fil(), lane.Stop(2000) && !lane.Running, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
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
