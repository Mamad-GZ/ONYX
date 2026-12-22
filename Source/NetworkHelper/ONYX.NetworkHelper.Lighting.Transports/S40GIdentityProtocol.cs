using System;
using System.Buffers.Binary;
using System.Linq;
using System.Text;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal static class S40GIdentityProtocol
{
	internal const uint QueryProperty = 2954240u;

	internal const uint ProtocolCommand = 3003328u;

	internal const int DescriptorCapacity = 4096;

	internal const int ProtocolHeader = 80;

	internal const int ErrorOffset = 144;

	internal const int DataOffset = 208;

	internal const string CandidatePrefix = "SCSI#Disk&Ven_NVMe&Prod_XPG_SPECTRIX_S40#";

	internal static bool Candidate(string? alias)
	{
		if (alias != null)
		{
			int length = alias.Length;
			if (length > 40 && length < 512 && alias.StartsWith("SCSI#Disk&Ven_NVMe&Prod_XPG_SPECTRIX_S40#", StringComparison.OrdinalIgnoreCase))
			{
				return alias.Skip("SCSI#Disk&Ven_NVMe&Prod_XPG_SPECTRIX_S40#".Length).All((char c) =>
				{
					bool flag = char.IsAsciiLetterOrDigit(c);
					if (!flag)
					{
						bool flag2;
						switch (c)
						{
						case '#':
						case '&':
						case '-':
						case '_':
						case '{':
						case '}':
							flag2 = true;
							break;
						default:
							flag2 = false;
							break;
						}
						flag = flag2;
					}
					return flag;
				});
			}
		}
		return false;
	}

	internal static uint U32(ReadOnlySpan<byte> b, int at)
	{
		return BinaryPrimitives.ReadUInt32LittleEndian(b.Slice(at, 4));
	}

	internal static void Put(byte[] b, int at, uint v)
	{
		BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(at, 4), v);
	}

	internal static S40GRequest Descriptor()
	{
		return new S40GRequest(2954240u, new byte[4096], 12);
	}

	internal static S40GRequest Effects()
	{
		byte[] array = new byte[4144];
		Put(array, 0, 49u);
		Put(array, 8, 3u);
		Put(array, 12, 2u);
		Put(array, 16, 5u);
		Put(array, 24, 40u);
		Put(array, 28, 4096u);
		return new S40GRequest(2954240u, array, array.Length);
	}

	internal static bool IdentityRegister(int r)
	{
		switch (r)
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

	internal static S40GRequest Read(ushort reg)
	{
		if (!IdentityRegister(reg))
		{
			throw new ArgumentOutOfRangeException("reg");
		}
		byte[] array = new byte[216];
		Put(array, 0, 1u);
		Put(array, 4, 84u);
		Put(array, 8, 3u);
		Put(array, 12, 2147483648u);
		Put(array, 24, 64u);
		Put(array, 28, 64u);
		Put(array, 36, 1u);
		Put(array, 40, 1u);
		Put(array, 44, 144u);
		Put(array, 52, 208u);
		Put(array, 56, 1u);
		array[80] = 250;
		uint num = (uint)(((reg & 0xFF) << 8) | (reg >> 8));
		Put(array, 128, (num << 16) | 0xCE);
		Put(array, 132, 2165309441u);
		return new S40GRequest(3003328u, array, array.Length);
	}

	internal static bool Allowed(S40GRequest r)
	{
		if (r.Buffer == null)
		{
			return false;
		}
		if (r.Ioctl == 2954240)
		{
			S40GRequest s40GRequest = Descriptor();
			S40GRequest s40GRequest2 = Effects();
			if (r.InputLength != s40GRequest.InputLength || !r.Buffer.AsSpan().SequenceEqual(s40GRequest.Buffer))
			{
				if (r.InputLength == s40GRequest2.InputLength)
				{
					return r.Buffer.AsSpan().SequenceEqual(s40GRequest2.Buffer);
				}
				return false;
			}
			return true;
		}
		if (r.Ioctl != 3003328 || r.Buffer.Length != 216 || r.InputLength != 216)
		{
			return false;
		}
		uint num = U32(r.Buffer, 128);
		ushort num2 = (ushort)((num >> 16 >> 8) | (((num >> 16) & 0xFF) << 8));
		if (IdentityRegister(num2))
		{
			return r.Buffer.AsSpan().SequenceEqual(Read(num2).Buffer);
		}
		return false;
	}

	private static bool Envelope(S40GReply r, int min)
	{
		if (r.Ok && r.Returned >= min)
		{
			return r.Returned <= r.Buffer.Length;
		}
		return false;
	}

	internal static bool Device(S40GReply r, out string firmware, out string why)
	{
		firmware = "unavailable";
		why = "descriptor_invalid";
		byte[] buffer = r.Buffer;
		if (!Envelope(r, 36) || U32(buffer, 0) < 36 || U32(buffer, 4) < 36 || U32(buffer, 4) > r.Returned)
		{
			return false;
		}
		int size = (int)U32(buffer, 4);
		if (U32(buffer, 28) != 17)
		{
			why = "not_nvme";
			return false;
		}
		string text = CString(buffer, U32(buffer, 16), size, 128);
		if (text == null || !string.Equals(string.Join(" ", text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)), "XPG SPECTRIX S40G", StringComparison.OrdinalIgnoreCase))
		{
			why = "model_mismatch";
			return false;
		}
		firmware = Token(CString(buffer, U32(buffer, 20), size, 32));
		why = "verified_os_identity";
		return true;
	}

	private static string? CString(byte[] b, uint offset, int size, int max)
	{
		if (offset < 36 || offset >= size)
		{
			return null;
		}
		int num = Array.IndexOf(b, (byte)0, (int)offset, Math.Min(max + 1, size - (int)offset));
		if (num < (int)offset || num - (int)offset > max)
		{
			return null;
		}
		Span<byte> span = b.AsSpan((int)offset, num - (int)offset);
		Span<byte> span2 = span;
		for (int i = 0; i < span2.Length; i++)
		{
			byte b2 = span2[i];
			if (b2 < 32 || b2 > 126)
			{
				return null;
			}
		}
		return Encoding.ASCII.GetString(span).Trim();
	}

	internal static bool Capability(S40GReply r, out uint effects, out string why)
	{
		effects = 0u;
		why = "effects_descriptor_invalid";
		if (!Envelope(r, 48) || U32(r.Buffer, 0) != 48 || U32(r.Buffer, 4) != 48 || U32(r.Buffer, 8) != 3 || U32(r.Buffer, 12) != 2 || U32(r.Buffer, 16) != 5)
		{
			return false;
		}
		uint num = U32(r.Buffer, 24);
		uint num2 = U32(r.Buffer, 28);
		if (num < 40 || num % 4 != 0 || num2 != 4096 || (ulong)(8L + (long)num + num2) > (ulong)r.Returned)
		{
			return false;
		}
		effects = U32(r.Buffer, checked((int)(8 + num + 1000)));
		if ((effects & 1) == 0)
		{
			why = "fa_not_supported";
			return false;
		}
		if (effects != 1)
		{
			why = "fa_effects_not_readonly";
			return false;
		}
		why = "fa_supported_no_effects";
		return true;
	}

	internal static bool Byte(S40GReply r, S40GRequest request, out byte value, out string why)
	{
		value = 0;
		why = "command_reply_invalid";
		if (!Envelope(r, 209) || r.Buffer.Length != request.Buffer.Length)
		{
			return false;
		}
		byte[] buffer = r.Buffer;
		int[] array = new int[13]
		{
			0, 4, 8, 12, 24, 28, 32, 36, 40, 44,
			48, 52, 56
		};
		foreach (int at in array)
		{
			if (U32(buffer, at) != U32(request.Buffer, at))
			{
				return false;
			}
		}
		if (!buffer.AsSpan(80, 64).SequenceEqual(request.Buffer.AsSpan(80, 64)))
		{
			return false;
		}
		if (U32(buffer, 16) != 1 || U32(buffer, 20) != 0)
		{
			why = "command_status_" + U32(buffer, 16) + "_error_" + U32(buffer, 20);
			return false;
		}
		if ((BinaryPrimitives.ReadUInt16LittleEndian(buffer.AsSpan(156, 2)) & 0xFFFE) != 0)
		{
			why = "nvme_error_status";
			return false;
		}
		value = buffer[208];
		why = "ok";
		return true;
	}

	internal static string Token(string? s)
	{
		if (!string.IsNullOrWhiteSpace(s))
		{
			return new string(s.Take(64).Select((char c) =>
			{
				bool flag = char.IsAsciiLetterOrDigit(c);
				if (!flag)
				{
					bool flag2 = ((c == '-' || c == '.' || c == '_') ? true : false);
					flag = flag2;
				}
				return (!flag) ? '_' : c;
			}).ToArray());
		}
		return "unavailable";
	}
}
