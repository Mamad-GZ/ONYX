using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal static class CrucialDram
{
	internal const int Leds = 8;

	internal static readonly byte[] Addresses = new byte[8] { 57, 58, 59, 60, 32, 33, 34, 35 };

	private static readonly Regex RgbPart = new Regex("^BL(?:2K)?(?:8|16|32)G(?:32|36)C16U4[BWR]L(?:\\.[A-Z0-9]{1,16})?$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

	internal static readonly SmbusBatch Mode = Write(33295, 207, 33518, 0);

	internal static readonly SmbusBatch Apply = Write(33519, 16, 33520, 132);

	internal static bool IsRgbPart(string? part)
	{
		return RgbPart.IsMatch((part ?? "").Trim().Trim('\0').Trim());
	}

	internal static bool IsManufacturer(string? name)
	{
		switch (DramIdentity.Normalize(name))
		{
		case "crucial":
		case "ballistix":
		case "micron":
		case "microntechnology":
		case "microntechnologyinc":
		case "802c":
			return true;
		default:
			return false;
		}
	}

	internal static bool Gate(SmbiosInfo? info, out string reason)
	{
		IReadOnlyList<SmbiosMemory> readOnlyList = info?.Memory;
		if (readOnlyList == null || readOnlyList.Count == 0)
		{
			reason = "unknown";
			return false;
		}
		if (!readOnlyList.Any((SmbiosMemory m) => IsRgbPart(m.PartNumber)))
		{
			reason = "no_crucial_rgb";
			return false;
		}
		if (readOnlyList.Any((SmbiosMemory m) => m.MemoryType != 26 || m.FormFactor != 9))
		{
			reason = "not_desktop_ddr4";
			return false;
		}
		if (readOnlyList.Count > 4 || readOnlyList.Any((SmbiosMemory m) => !IsRgbPart(m.PartNumber)))
		{
			reason = "mixed_or_unmapped_population";
			return false;
		}
		if (readOnlyList.Any((SmbiosMemory m) => !IsManufacturer(m.Manufacturer) && !DramIdentity.IsUnknown(m.Manufacturer)))
		{
			reason = "manufacturer";
			return false;
		}
		reason = "ok";
		return true;
	}

	internal static bool IsPopulationSupported(SmbiosInfo? info)
	{
		string reason;
		return Gate(info, out reason);
	}

	internal static string? SmbiosClass(SmbiosInfo? info)
	{
		if ((object)info == null || !info.Memory.Any((SmbiosMemory m) => IsRgbPart(m.PartNumber)))
		{
			return null;
		}
		if (!IsPopulationSupported(info))
		{
			return "crucial_other";
		}
		return "crucial_ballistix_ddr4";
	}

	internal static bool ReadRegister(int register)
	{
		switch (register)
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
		case 4139:
		case 4140:
		case 4141:
		case 4142:
		case 4143:
		case 4144:
		case 4145:
		case 4146:
		case 4147:
		case 4148:
		case 4149:
		case 4150:
		case 4151:
		case 4152:
		case 4153:
		case 4154:
		case 4155:
		case 4156:
		case 4157:
		case 4158:
		case 4159:
			return true;
		default:
			return false;
		}
	}

	internal static SmbusOp Pointer(ushort register)
	{
		return SmbusOp.WriteWordData(0, (ushort)((register >> 8) | ((register & 0xFF) << 8)));
	}

	internal static int PointerOf(in SmbusOp op)
	{
		if (op.Write && op.Command == 0 && op.Protocol == SmbusProtocol.WordData)
		{
			byte[] data = op.Data;
			if (data != null && data.Length == 2)
			{
				return (data[0] << 8) | data[1];
			}
		}
		return -1;
	}

	internal static SmbusBatch Read(ushort a, ushort b)
	{
		return new SmbusBatch(Pointer(a), SmbusOp.ReadByteData(129), Pointer(b), SmbusOp.ReadByteData(129));
	}

	internal static SmbusBatch Write(ushort a, byte av, ushort b, byte bv)
	{
		return new SmbusBatch(Pointer(a), SmbusOp.WriteByteData(1, av), Pointer(b), SmbusOp.WriteByteData(1, bv));
	}

	internal static int Zone(byte address)
	{
		if (address < 57)
		{
			return 4 + address - 32;
		}
		return address - 57;
	}

	internal static string Id(byte address)
	{
		return "ram:crucial" + address.ToString("x2");
	}
}
