using System;
using System.Text;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class Fusion2ConfigTable
{
	public const int Length = 64;

	private readonly byte[] _raw;

	public byte Product { get; }

	public byte DeviceNum { get; }

	public byte StripDetect { get; }

	public string Firmware { get; }

	public byte FwRev { get; }

	public byte FwId { get; }

	public byte Flags { get; }

	public bool SupportsPersist => (Flags & 1) != 0;

	public bool HasLampArray => (Flags & 2) != 0;

	public string ProductString { get; }

	public uint CalSpare0 { get; }

	public uint CalStrip0 { get; }

	public uint CalStrip1 { get; }

	public uint RgbCali { get; }

	public uint ChipId { get; }

	public uint CalSpare1 { get; }

	public string ChipIdText => "0x" + ChipId.ToString("X8");

	public byte[] RawCountBytes => new byte[3]
	{
		_raw[8],
		_raw[9],
		_raw[10]
	};

	private Fusion2ConfigTable(byte[] raw)
	{
		_raw = raw;
		Product = raw[1];
		DeviceNum = raw[2];
		StripDetect = raw[3];
		Firmware = raw[4] + "." + raw[5] + "." + raw[6] + "." + raw[7];
		FwRev = raw[6];
		FwId = raw[7];
		Flags = raw[11];
		int i;
		for (i = 12; i < 40 && raw[i] != 0; i++)
		{
		}
		ProductString = Encoding.ASCII.GetString(raw, 12, i - 12);
		CalSpare0 = U32(raw, 40);
		CalStrip0 = U32(raw, 44);
		CalStrip1 = U32(raw, 48);
		RgbCali = U32(raw, 52);
		ChipId = U32(raw, 56);
		CalSpare1 = U32(raw, 60);
	}

	public int RawNibble(int ch)
	{
		if (ch < 0 || ch > 5)
		{
			return 0;
		}
		byte b = _raw[8 + ch / 2];
		if ((ch & 1) != 0)
		{
			return b >> 4;
		}
		return b & 0xF;
	}

	public int CountEnum(int ch)
	{
		return Fusion2Packets.DecodeCountNibble(RawNibble(ch));
	}

	public static bool TryParse(ReadOnlySpan<byte> reply, int count, out Fusion2ConfigTable? table, out string reason)
	{
		table = null;
		if (count < 64 || reply.Length < 64)
		{
			reason = "short";
			return false;
		}
		if (reply[0] != 204)
		{
			reason = "report_id";
			return false;
		}
		if (reply[2] > 1)
		{
			reason = "device_num";
			return false;
		}
		bool flag = false;
		for (int i = 12; i < 40; i++)
		{
			switch (reply[i])
			{
			default:
				reason = "product_string";
				return false;
			case 32:
			case 33:
			case 34:
			case 35:
			case 36:
			case 37:
			case 38:
			case 39:
			case 40:
			case 41:
			case 42:
			case 43:
			case 44:
			case 45:
			case 46:
			case 47:
			case 48:
			case 49:
			case 50:
			case 51:
			case 52:
			case 53:
			case 54:
			case 55:
			case 56:
			case 57:
			case 58:
			case 59:
			case 60:
			case 61:
			case 62:
			case 63:
			case 64:
			case 65:
			case 66:
			case 67:
			case 68:
			case 69:
			case 70:
			case 71:
			case 72:
			case 73:
			case 74:
			case 75:
			case 76:
			case 77:
			case 78:
			case 79:
			case 80:
			case 81:
			case 82:
			case 83:
			case 84:
			case 85:
			case 86:
			case 87:
			case 88:
			case 89:
			case 90:
			case 91:
			case 92:
			case 93:
			case 94:
			case 95:
			case 96:
			case 97:
			case 98:
			case 99:
			case 100:
			case 101:
			case 102:
			case 103:
			case 104:
			case 105:
			case 106:
			case 107:
			case 108:
			case 109:
			case 110:
			case 111:
			case 112:
			case 113:
			case 114:
			case 115:
			case 116:
			case 117:
			case 118:
			case 119:
			case 120:
			case 121:
			case 122:
			case 123:
			case 124:
			case 125:
			case 126:
				flag = true;
				break;
			case 0:
				break;
			}
		}
		if (!flag)
		{
			reason = "product_string";
			return false;
		}
		table = new Fusion2ConfigTable(reply.Slice(0, 64).ToArray());
		reason = "";
		return true;
	}

	internal static uint U32(ReadOnlySpan<byte> b, int at)
	{
		return (uint)(b[at] | (b[at + 1] << 8) | (b[at + 2] << 16) | (b[at + 3] << 24));
	}
}
