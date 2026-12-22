using System;
using System.Collections.Generic;
using System.Text;

namespace ONYX.Rgb.Drivers;

public static class ZotacGpuSeq
{
	public const byte Addr4A = 74;

	public const byte Reg4A = 90;

	public const byte AddrLegacy = 73;

	public const byte AddrRtx50 = 75;

	public const byte Reg = 160;

	public const byte ReadLen = 32;

	public const byte V2Static = 0;

	public const byte V2Breath = 1;

	public const byte V2Fade = 2;

	public const byte V2Idle = 0;

	public const byte V2Active = 1;

	public const byte V2SyncSynchronized = 1;

	public const int V2CommandLen = 21;

	public const int QueryLen = 8;

	public const byte TuringStatic = 0;

	public const byte TuringBreath = 3;

	public const byte TuringCycle = 4;

	public const byte R50Static = 1;

	public const byte R50Breath = 2;

	public const byte R50Fade = 3;

	public const byte R50First = 32;

	public const byte R50Last = 47;

	public const byte R50Commit = 23;

	public const byte R50Presence = 16;

	public const byte R50Version = 240;

	public static readonly IReadOnlyDictionary<string, (int Zones, bool External)> V2Versions = new Dictionary<string, (int, bool)>(StringComparer.Ordinal)
	{
		["N653E-1013"] = (2, false),
		["N653A-1013"] = (1, false),
		["N612E-1011"] = (2, false),
		["N612A-1012"] = (2, false),
		["N617E-1011"] = (3, false),
		["N618E-1013"] = (4, true),
		["N618A-1015"] = (4, true),
		["N696E-1040"] = (1, false),
		["N675E-1019"] = (1, true),
		["N675E-1062"] = (1, true),
		["N675A-1019"] = (5, true),
		["N675A-1062"] = (5, true)
	};

	public static GpuOp Set4A(ZotacLook l)
	{
		return GpuOp.WriteI2cBlock(90, new byte[10]
		{
			0,
			1,
			l.Mode,
			l.Colour.R,
			l.Colour.G,
			l.Colour.B,
			(byte)((l.Mode == 0) ? 45u : ((uint)(254 - l.Speed))),
			10,
			8,
			0
		});
	}

	public static ZotacLook? State4A(ReadOnlySpan<byte> b)
	{
		if (b.Length < 19 || b[10] != 1 || b[11] > 2 || b[15] > 254 || b[16] != 10 || b[17] != 8 || b[18] != 0 || (b[11] == 0 && b[15] != 45))
		{
			return null;
		}
		return new ZotacLook(b[11], new Rgb8(b[12], b[13], b[14]), 0, (byte)((b[11] != 0) ? ((uint)(254 - b[15])) : 0u));
	}

	public static int V2SyncZone(int zones, bool external)
	{
		return zones + (external ? 1 : 0);
	}

	public static GpuOp V2VersionQuery()
	{
		return GpuOp.RawWrite(new byte[8] { 160, 241, 0, 0, 0, 0, 0, 0 });
	}

	public static GpuOp V2StateQuery(int zone)
	{
		return GpuOp.RawWrite(new byte[8]
		{
			160,
			240,
			0,
			0,
			0,
			0,
			(byte)zone,
			0
		});
	}

	public static GpuOp RawRead()
	{
		return GpuOp.RawRead(32);
	}

	public static GpuOp V2Command(byte idleActive, int zone, byte sync, ZotacLook l)
	{
		return GpuOp.RawWrite(new byte[21]
		{
			160,
			1,
			0,
			0,
			0,
			idleActive,
			(byte)zone,
			l.Mode,
			l.Colour.R,
			l.Colour.G,
			l.Colour.B,
			l.Speed,
			l.Bright,
			0,
			0,
			sync,
			0,
			0,
			0,
			0,
			0
		});
	}

	public static List<GpuOp> V2Set(int syncZone, ZotacLook l)
	{
		return new List<GpuOp>
		{
			V2Command(0, 0, 0, new ZotacLook(0, Rgb8.Black, 0, 0)),
			V2Command(0, syncZone, 1, l),
			V2Command(1, syncZone, 1, l)
		};
	}

	public static ZotacLook? ParseV2State(ReadOnlySpan<byte> r, int syncZone)
	{
		bool flag = r.Length < 20 || r[0] != 1 || r[4] != 0 || r[5] != syncZone || r[14] != 1;
		if (!flag)
		{
			byte b = r[6];
			bool flag2 = (uint)b <= 2u;
			flag = !flag2;
		}
		if (flag || r[10] > 100 || r[11] > 100)
		{
			return null;
		}
		return new ZotacLook(r[6], new Rgb8(r[7], r[8], r[9]), r[11], r[10]);
	}

	public static string Ascii(ReadOnlySpan<byte> r)
	{
		int i;
		for (i = 0; i < r.Length && r[i] != 0; i++)
		{
		}
		while (i > 0 && (r[i - 1] == byte.MaxValue || r[i - 1] == 32))
		{
			i--;
		}
		for (int j = 0; j < i; j++)
		{
			if (r[j] < 32 || r[j] > 126)
			{
				return "";
			}
		}
		return Encoding.ASCII.GetString(r.Slice(0, i));
	}

	public static GpuOp TuringEnable()
	{
		return GpuOp.RawWrite(new byte[8] { 160, 241, 1, 0, 0, 0, 0, 0 });
	}

	public static byte TuringSpeed(int speed)
	{
		return (byte)(9 - (Math.Clamp(speed, 0, 100) * 9 + 50) / 100);
	}

	public static List<GpuOp> TuringSet(ZotacLook l, bool enable)
	{
		List<GpuOp> list = new List<GpuOp>();
		if (enable)
		{
			list.Add(TuringEnable());
		}
		list.Add(GpuOp.RawWrite(new byte[8]
		{
			160,
			0,
			l.Mode,
			l.Colour.R,
			l.Colour.G,
			l.Colour.B,
			0,
			l.Speed
		}));
		list.Add(RawRead());
		return list;
	}

	public static List<GpuOp> R50Set(int zones, ZotacLook l)
	{
		List<GpuOp> list = new List<GpuOp>();
		for (int i = 0; i < zones; i++)
		{
			byte[] array = new byte[16]
			{
				0,
				(byte)i,
				l.Mode,
				l.Colour.R,
				l.Colour.G,
				l.Colour.B,
				0,
				0,
				0,
				l.Bright,
				l.Speed,
				0,
				0,
				0,
				0,
				0
			};
			for (int j = 0; j < array.Length; j++)
			{
				list.Add(GpuOp.WriteByteData((byte)(32 + j), array[j]));
			}
			list.Add(GpuOp.WriteByteData(23, 1));
		}
		return list;
	}
}
