using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal static class EneDram
{
	public const byte CmdPointer = 0;

	public const byte CmdWriteByte = 1;

	public const byte CmdWriteBlock = 3;

	public const byte CmdReadByte = 129;

	public const byte SigFirst = 160;

	public const byte SigLast = 175;

	public const byte Default = 119;

	public const ushort RegName = 4096;

	public const ushort RegMicronA = 4133;

	public const ushort RegMicronB = 4144;

	public const ushort RegConfig = 7168;

	public const ushort RegDirect = 32800;

	public const ushort RegMode = 32801;

	public const ushort RegSpeed = 32802;

	public const ushort RegDirection = 32803;

	public const ushort RegApply = 32928;

	public const ushort RegSlot = 33016;

	public const ushort RegNewAddr = 33017;

	public const ushort ColoursGen1 = 32768;

	public const ushort ColoursGen2 = 33024;

	public const byte ApplyValue = 1;

	public const byte SaveValue = 170;

	public const int MaxBlockLeds = 5;

	public const int NameLen = 16;

	public const int ConfigLen = 35;

	public const int MicronLen = 6;

	public const int CfgLedCount = 2;

	public const int CfgZoneCounts = 3;

	public const int CfgZoneChannels = 19;

	public const int CfgZones = 8;

	public const string NameGen1 = "DIMM_LED-0102";

	public const string NameGen1Delta = "DIMM_LED-0103";

	public const string NameGen2 = "AUDA0-E6K5-0101";

	internal const string TeamDdr5AudaZone10Profile = "team_ddr5_auda_zone10_exact";

	private static readonly byte[] TeamDdr5AudaZone10Config = Convert.FromHexString("0000010A00000000000000190000000000000019000000000000000000000000000000");

	internal const int KingmaxArchonConfigLength = 64;

	internal const string KingmaxArchonProfile = "kingmax_archon_ddr5_auda8_exact";

	private static readonly byte[] KingmaxArchonConfig = Convert.FromHexString("0101080800000000000000050000000000000005000000000000000000000000000000000102030405060708090A0B0C0D0E0F1011121314151617FF0000FF00");

	public static readonly byte[] Micron = new byte[6] { 77, 105, 99, 114, 111, 110 };

	public const ushort XtIdA = 61468;

	public const ushort XtIdB = 61469;

	public const ushort XtIdC = 16384;

	public const ushort XtIdD = 16385;

	public const ushort XtDirect = 57376;

	public const ushort XtApply = 57391;

	public const ushort XtSlot = 57592;

	public const ushort XtNewAddr = 57593;

	public const ushort XtColours = 57600;

	public const int XtLeds = 15;

	public const byte XtSigA0 = 32;

	public static readonly byte[] XtIdentity = new byte[4] { 0, 0, 119, 66 };

	public static readonly int[] XtFold = new int[15]
	{
		0, 2, 4, 6, 8, 10, 12, 14, 13, 11,
		9, 7, 5, 3, 1
	};

	public static readonly SmbusBatch EnterDirect = new SmbusBatch(Pointer(32800), SmbusOp.WriteByteData(1, 1), Pointer(32928), SmbusOp.WriteByteData(1, 1));

	public static readonly SmbusBatch EnterDirectXtreem = new SmbusBatch(Pointer(57376), SmbusOp.WriteByteData(1, 1), Pointer(57391), SmbusOp.WriteByteData(1, 1));

	internal static bool KingmaxArchonConfigMatches(SmbiosInfo? smbios, string? name, ReadOnlySpan<byte> cfg, out int leds)
	{
		leds = 0;
		if (DramIdentity.KingmaxArchonPopulation(smbios) && name == "AUDA0-E6K5-0101" && cfg.SequenceEqual(KingmaxArchonConfig) && ConfigSane(cfg, 8, out leds))
		{
			return leds == 8;
		}
		return false;
	}

	public static bool InXtreemReadSet(int reg)
	{
		switch (reg)
		{
		case 16384:
		case 16385:
		case 57376:
		case 57377:
		case 57378:
		case 57379:
		case 61468:
		case 61469:
			return true;
		default:
			return false;
		}
	}

	public static SmbusOp Pointer(ushort reg)
	{
		return SmbusOp.WriteWordData(0, (ushort)((reg >> 8) | ((reg & 0xFF) << 8)));
	}

	public static int PointerOf(in SmbusOp op)
	{
		if (op.Write && op.Protocol == SmbusProtocol.WordData && op.Command == 0)
		{
			byte[] data = op.Data;
			if (data != null && data.Length == 2)
			{
				return (data[0] << 8) | data[1];
			}
		}
		return -1;
	}

	public static bool IsDataRead(in SmbusOp op)
	{
		if (!op.Write && op.Protocol == SmbusProtocol.ByteData)
		{
			return op.Command == 129;
		}
		return false;
	}

	public static bool IsByteWrite(in SmbusOp op, out byte v)
	{
		v = 0;
		if (op.Write && op.Protocol == SmbusProtocol.ByteData && op.Command == 1)
		{
			byte[] data = op.Data;
			if (data != null && data.Length == 1)
			{
				v = data[0];
				return true;
			}
		}
		return false;
	}

	public static bool IsColourBlock(in SmbusOp op, int maxLeds = 1)
	{
		if (op.Write && op.Protocol == SmbusProtocol.BlockData && op.Command == 3)
		{
			byte[] data = op.Data;
			if (data != null && data.Length >= 3 && data.Length % 3 == 0)
			{
				return data.Length <= 3 * Math.Max(1, maxLeds);
			}
		}
		return false;
	}

	public static bool IsSignatureRead(in SmbusOp op)
	{
		if (!op.Write && op.Protocol == SmbusProtocol.ByteData && op.Command >= 144)
		{
			return op.Command <= 175;
		}
		return false;
	}

	public static bool InReadSet(int reg)
	{
		switch (reg)
		{
		case 4096:
		case 4097:
		case 4098:
		case 4099:
		case 4100:
		case 4101:
		case 4102:
		case 4103:
		case 4104:
		case 4105:
		case 4106:
		case 4107:
		case 4108:
		case 4109:
		case 4110:
		case 4111:
		case 4133:
		case 4134:
		case 4135:
		case 4136:
		case 4137:
		case 4138:
		case 4144:
		case 4145:
		case 4146:
		case 4147:
		case 4148:
		case 4149:
		case 7168:
		case 7169:
		case 7170:
		case 7171:
		case 7172:
		case 7173:
		case 7174:
		case 7175:
		case 7176:
		case 7177:
		case 7178:
		case 7179:
		case 7180:
		case 7181:
		case 7182:
		case 7183:
		case 7184:
		case 7185:
		case 7186:
		case 7187:
		case 7188:
		case 7189:
		case 7190:
		case 7191:
		case 7192:
		case 7193:
		case 7194:
		case 7195:
		case 7196:
		case 7197:
		case 7198:
		case 7199:
		case 7200:
		case 7201:
		case 7202:
		case 7203:
		case 7204:
		case 7205:
		case 7206:
		case 7207:
		case 7208:
		case 7209:
		case 7210:
		case 7211:
		case 7212:
		case 7213:
		case 7214:
		case 7215:
		case 7216:
		case 7217:
		case 7218:
		case 7219:
		case 7220:
		case 7221:
		case 7222:
		case 7223:
		case 7224:
		case 7225:
		case 7226:
		case 7227:
		case 7228:
		case 7229:
		case 7230:
		case 7231:
		case 32800:
		case 32801:
		case 32802:
		case 32803:
			return true;
		default:
			return false;
		}
	}

	public static bool InDiagnosticReadSet(int reg)
	{
		switch (reg)
		{
		case 4096:
		case 4097:
		case 4098:
		case 4099:
		case 4100:
		case 4101:
		case 4102:
		case 4103:
		case 4104:
		case 4105:
		case 4106:
		case 4107:
		case 4108:
		case 4109:
		case 4110:
		case 4111:
		case 4133:
		case 4134:
		case 4135:
		case 4136:
		case 4137:
		case 4138:
		case 4144:
		case 4145:
		case 4146:
		case 4147:
		case 4148:
		case 4149:
		case 7168:
		case 7169:
		case 7170:
		case 7171:
		case 7172:
		case 7173:
		case 7174:
		case 7175:
		case 7176:
		case 7177:
		case 7178:
		case 7179:
		case 7180:
		case 7181:
		case 7182:
		case 7183:
		case 7184:
		case 7185:
		case 7186:
		case 7187:
		case 7188:
		case 7189:
		case 7190:
		case 7191:
		case 7192:
		case 7193:
		case 7194:
		case 7195:
		case 7196:
		case 7197:
		case 7198:
		case 7199:
		case 7200:
		case 7201:
		case 7202:
		case 7203:
		case 7204:
		case 7205:
		case 7206:
		case 7207:
		case 7208:
		case 7209:
		case 7210:
		case 7211:
		case 7212:
		case 7213:
		case 7214:
		case 7215:
		case 7216:
		case 7217:
		case 7218:
		case 7219:
		case 7220:
		case 7221:
		case 7222:
		case 7223:
		case 7224:
		case 7225:
		case 7226:
		case 7227:
		case 7228:
		case 7229:
		case 7230:
		case 7231:
			return true;
		default:
			return false;
		}
	}

	public static bool IsReadPairs(IReadOnlyList<SmbusOp> ops)
	{
		return IsReadPairs(ops, InReadSet);
	}

	public static bool IsReadPairs(IReadOnlyList<SmbusOp> ops, Func<int, bool> readSet)
	{
		if (ops.Count == 1 && IsSignatureRead(ops[0]))
		{
			return true;
		}
		if (ops.Count == 0 || ops.Count % 2 != 0)
		{
			return false;
		}
		for (int i = 0; i < ops.Count; i += 2)
		{
			if (!readSet(PointerOf(ops[i])) || !IsDataRead(ops[i + 1]))
			{
				return false;
			}
		}
		return true;
	}

	public static SmbusBatch ReadRegs(ushort r0, ushort? r1 = null)
	{
		if (r1.HasValue)
		{
			ushort valueOrDefault = r1.GetValueOrDefault();
			return new SmbusBatch(Pointer(r0), SmbusOp.ReadByteData(129), Pointer(valueOrDefault), SmbusOp.ReadByteData(129));
		}
		return new SmbusBatch(Pointer(r0), SmbusOp.ReadByteData(129));
	}

	public static SmbusBatch Remap(byte slot, byte target)
	{
		return new SmbusBatch(Pointer(33016), SmbusOp.WriteByteData(1, slot), Pointer(33017), SmbusOp.WriteByteData(1, (byte)(target << 1)));
	}

	public static SmbusBatch RemapXtreem(byte slot, byte target)
	{
		return new SmbusBatch(Pointer(57592), SmbusOp.WriteByteData(1, slot), Pointer(57593), SmbusOp.WriteByteData(1, (byte)(target << 1)));
	}

	public static (ushort Base, int MaxLeds)? Generation(string name)
	{
		switch (name)
		{
		case "DIMM_LED-0102":
		case "DIMM_LED-0103":
			return (32768, 5);
		case "AUDA0-E6K5-0101":
			return (33024, 10);
		default:
			return null;
		}
	}

	public static bool ConfigSane(ReadOnlySpan<byte> cfg, int maxLeds, out int leds, bool allowUnnamed = false)
	{
		leds = 0;
		if (cfg.Length < 35)
		{
			return false;
		}
		byte b = cfg[2];
		if (b < 1 || b > maxLeds)
		{
			return false;
		}
		int num = 0;
		for (int i = 0; i < 8; i++)
		{
			byte b2 = cfg[3 + i];
			num += b2;
			bool flag = b2 != 0;
			if (flag)
			{
				byte b3 = cfg[19 + i];
				bool flag2 = ((b3 == 5 || b3 == 14 || b3 == 138) ? true : false);
				flag = !flag2;
			}
			if (flag && (!allowUnnamed || cfg[19 + i] != 0))
			{
				return false;
			}
		}
		if (num != b)
		{
			return false;
		}
		leds = b;
		return true;
	}

	internal static bool TryTeamDdr5AudaZone10(SmbiosInfo? smbios, string? name, ReadOnlySpan<byte> cfg, out int leds)
	{
		leds = 0;
		if (!(name != "AUDA0-E6K5-0101") && cfg.Length == 35 && cfg.SequenceEqual(TeamDdr5AudaZone10Config))
		{
			IReadOnlyList<SmbiosMemory> readOnlyList = smbios?.Memory;
			if (readOnlyList != null && readOnlyList.Count > 0 && !readOnlyList.Any((SmbiosMemory m) => m.MemoryType != 34 || m.FormFactor != 9 || EneBrands.Of(m) != EneBrand.TeamGroup))
			{
				leds = 10;
				return true;
			}
		}
		return false;
	}
}
