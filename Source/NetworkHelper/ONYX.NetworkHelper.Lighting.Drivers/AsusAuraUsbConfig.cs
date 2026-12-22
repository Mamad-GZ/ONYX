using System;
using System.Collections.Generic;
using System.Text;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public static class AsusAuraUsbConfig
{
	public const int TableLength = 60;

	public const int GenBMaxArgb = 4;

	public const int GenAMaxArgb = 5;

	public const int GenAMinHeaders = 2;

	public const int MaxFixedLeds = 60;

	public const int Max12v = 8;

	internal const string TufB760WaveProfileKey = "tuf-b760-0304-local-spectrum";

	private const string TufB760WaveTableHex = "1E9F03010000783C00010000783C00010000783C0000000000000004070201F400000000000000000000000000000000000000000000000000000000";

	public static AuraUsbParse ParseReply(AuraUsbGen gen, ReadOnlySpan<byte> reply, string firmware, string boardProduct)
	{
		if (reply.Length < 64 || reply[0] != 236 || reply[1] != 48)
		{
			return new AuraUsbParse(Ok: false, "config_reply_malformed", null, "", "", null, null);
		}
		return Parse(gen, reply.Slice(4, 60), firmware, boardProduct);
	}

	public static AuraUsbParse Parse(AuraUsbGen gen, ReadOnlySpan<byte> table, string firmware, string boardProduct)
	{
		if (table.Length < 60)
		{
			return new AuraUsbParse(Ok: false, "table_short", null, Convert.ToHexString(table), "", null, null);
		}
		string rawTableHex = Convert.ToHexString(table.Slice(0, 60));
		int num = table[2];
		int num2 = table[27];
		int num3 = table[29];
		if (gen == AuraUsbGen.A)
		{
			if (num > 5)
			{
				return new AuraUsbParse(Ok: false, "argb_limit", null, rawTableHex, "argb " + num, null, null);
			}
			int argbHeaders = Math.Max(num, 2);
			string note = ((num < 2) ? ("table reports " + num + " ARGB header" + ((num == 1) ? "" : "s") + ", using " + argbHeaders) : null);
			return new AuraUsbParse(Ok: true, "", new AuraUsbLayout(AuraUsbGen.A, 0, 0, argbHeaders), rawTableHex, "argb " + num, null, note);
		}
		int num4 = num2;
		int num5 = num3;
		if (num5 == 3)
		{
			num5 = 1;
		}
		if (num4 < num5)
		{
			num5 = 0;
		}
		AuraUsbLayout auraUsbLayout = new AuraUsbLayout(AuraUsbGen.B, num4 - num5, num5, num);
		string parsedCounts = "onboard " + auraUsbLayout.Onboard + " 12v " + auraUsbLayout.Rgb12v + " argb " + auraUsbLayout.ArgbHeaders;
		AuraUsbOverride auraUsbOverride = FindOverride(firmware, boardProduct);
		AuraUsbLayout auraUsbLayout2 = (((object)auraUsbOverride == null) ? auraUsbLayout : new AuraUsbLayout(AuraUsbGen.B, auraUsbOverride.Onboard, auraUsbOverride.Rgb12v, auraUsbOverride.ArgbHeaders));
		string overrideKey = (((object)auraUsbOverride == null) ? null : ((auraUsbOverride.IsFirmwareKey ? "firmware:" : "board:") + auraUsbOverride.Key));
		string text = null;
		if (auraUsbLayout2.ArgbHeaders > 4)
		{
			text = "argb_limit";
		}
		else if (auraUsbLayout2.FixedLeds > 60)
		{
			text = "fixed_limit";
		}
		else if (auraUsbLayout2.Rgb12v > 8)
		{
			text = "rgb12v_limit";
		}
		if (text != null)
		{
			return new AuraUsbParse(Ok: false, text, null, rawTableHex, parsedCounts, overrideKey, null);
		}
		return new AuraUsbParse(Ok: true, "", auraUsbLayout2, rawTableHex, parsedCounts, overrideKey, null);
	}

	internal static double? OnboardWaveStepDegrees(ushort vid, ushort pid, AuraUsbParse parse, string firmware, string boardProduct)
	{
		if (vid == 2821 && pid == 6575 && parse.Ok)
		{
			AuraUsbLayout layout = parse.Layout;
			if ((object)layout != null && layout.Gen == AuraUsbGen.B && layout.Onboard == 2 && layout.Rgb12v == 2 && layout.ArgbHeaders == 3 && string.Equals(parse.RawTableHex, "1E9F03010000783C00010000783C00010000783C0000000000000004070201F400000000000000000000000000000000000000000000000000000000", StringComparison.Ordinal) && string.Equals(NormFirmware(firmware), "AULA3-AR32-0304", StringComparison.OrdinalIgnoreCase) && string.Equals(NormBoard(boardProduct), "TUF GAMING B760-PLUS WIFI", StringComparison.OrdinalIgnoreCase))
			{
				return 40.0;
			}
		}
		return null;
	}

	public static AuraUsbOverride? FindOverride(string? firmware, string? boardProduct)
	{
		string text = NormFirmware(firmware);
		string text2 = NormBoard(boardProduct);
		if ((string.Equals(text2, "PRIME B560M-A", StringComparison.OrdinalIgnoreCase) || string.Equals(text2, "TUF GAMING Z590-PLUS WIFI", StringComparison.OrdinalIgnoreCase)) && string.Equals(text, "AULA3-AR32-0207", StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		if (text.Length > 0)
		{
			foreach (AuraUsbOverride @override in AsusAuraUsbIds.Overrides)
			{
				if (@override.IsFirmwareKey && string.Equals(NormFirmware(@override.Key), text, StringComparison.OrdinalIgnoreCase))
				{
					return @override;
				}
			}
		}
		if (text2.Length > 0)
		{
			foreach (AuraUsbOverride override2 in AsusAuraUsbIds.Overrides)
			{
				if (!override2.IsFirmwareKey && string.Equals(NormBoard(override2.Key), text2, StringComparison.OrdinalIgnoreCase))
				{
					return override2;
				}
			}
		}
		return null;
	}

	internal static string HeaderStateSnapshot(AuraUsbGen gen, ReadOnlySpan<byte> table)
	{
		if (gen != AuraUsbGen.B || table.Length < 60 || table[2] > 4)
		{
			return "header_snapshot=unavailable";
		}
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		for (int i = 0; i < table[2]; i++)
		{
			list.Add(table[4 + 6 * i].ToString("X2"));
			list2.Add(table[32 + i].ToString("X2"));
		}
		return "raw_header_protocols=" + ((list.Count == 0) ? "none" : string.Join("/", list)) + " raw_header_subchannels=" + ((list2.Count == 0) ? "none" : string.Join("/", list2)) + " header_snapshot=identity_not_live";
	}

	public static string NormFirmware(string? s)
	{
		return (s ?? "").Trim(' ', '\0');
	}

	public static string NormBoard(string? s)
	{
		string text = (s ?? "").Trim();
		if (text.StartsWith("ASUS ", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(5).Trim();
		}
		return text;
	}

	public static bool TryParseFirmware(ReadOnlySpan<byte> reply, out string firmware)
	{
		firmware = "";
		if (reply.Length < 18 || reply[0] != 236 || reply[1] != 2)
		{
			return false;
		}
		StringBuilder stringBuilder = new StringBuilder(16);
		bool flag = false;
		for (int i = 2; i < 18; i++)
		{
			byte b = reply[i];
			switch (b)
			{
			case 0:
				flag = true;
				break;
			default:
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
				if (flag && b != 32)
				{
					return false;
				}
				if (!flag)
				{
					stringBuilder.Append((char)b);
				}
				break;
			}
		}
		firmware = NormFirmware(stringBuilder.ToString());
		return true;
	}
}
