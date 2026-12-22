using System;
using System.Buffers.Binary;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal static class S40GControlProtocol
{
	internal static bool Capability(S40GReply reply, out uint fa, out uint fb, out string why)
	{
		fb = 0u;
		if (!S40GIdentityProtocol.Capability(reply, out fa, out why))
		{
			return false;
		}
		uint num = S40GIdentityProtocol.U32(reply.Buffer, 24);
		fb = S40GIdentityProtocol.U32(reply.Buffer, checked((int)(8 + num + 1004)));
		if (fb != 1)
		{
			why = "fb_unsupported_or_storage_effects";
			return false;
		}
		why = "fa_fb_supported_no_storage_effects";
		return true;
	}

	internal static ushort Register(S40GRequest request)
	{
		uint num = S40GIdentityProtocol.U32(request.Buffer, 128) >> 16;
		return (ushort)((num >> 8) | ((num & 0xFF) << 8));
	}

	internal static S40GRequest Control(ushort register)
	{
		if ((register != 32800 && register != 32928) || 1 == 0)
		{
			throw new ArgumentOutOfRangeException("register");
		}
		return Write(register, new byte[1] { 1 }, block: false);
	}

	internal static S40GRequest Colors(S40GProfile profile, int offset, ReadOnlySpan<byte> bytes)
	{
		bool flag = offset < 0 || offset % 3 != 0;
		if (!flag)
		{
			int length = bytes.Length;
			bool flag2 = ((length < 3 || length > 24) ? true : false);
			flag = flag2;
		}
		if (flag || bytes.Length % 3 != 0 || offset + bytes.Length > profile.Leds * 3)
		{
			throw new ArgumentOutOfRangeException("offset");
		}
		return Write((ushort)(profile.Colors + offset), bytes, block: true);
	}

	private static S40GRequest Write(ushort register, ReadOnlySpan<byte> data, bool block)
	{
		byte[] array = new byte[(208 + data.Length + 7) & -8];
		S40GIdentityProtocol.Put(array, 0, 1u);
		S40GIdentityProtocol.Put(array, 4, 84u);
		S40GIdentityProtocol.Put(array, 8, 3u);
		S40GIdentityProtocol.Put(array, 12, 2147483648u);
		S40GIdentityProtocol.Put(array, 24, 64u);
		S40GIdentityProtocol.Put(array, 28, 64u);
		S40GIdentityProtocol.Put(array, 32, (uint)data.Length);
		S40GIdentityProtocol.Put(array, 40, 1u);
		S40GIdentityProtocol.Put(array, 44, 144u);
		S40GIdentityProtocol.Put(array, 48, 208u);
		S40GIdentityProtocol.Put(array, 56, 1u);
		array[80] = 251;
		uint num = (uint)(((register & 0xFF) << 8) | (register >> 8));
		S40GIdentityProtocol.Put(array, 128, (num << 16) | 0xCE);
		S40GIdentityProtocol.Put(array, 132, block ? ((uint)(0x3100000 | data.Length)) : 17825793u);
		data.CopyTo(array.AsSpan(208));
		return new S40GRequest(3003328u, array, array.Length);
	}

	internal static bool Allowed(S40GProfile profile, S40GRequest request)
	{
		bool flag = request.Ioctl != 3003328 || request.Buffer == null;
		if (!flag)
		{
			int num = request.Buffer.Length;
			bool flag2 = ((num < 216 || num > 232) ? true : false);
			flag = flag2;
		}
		if (flag || request.InputLength != request.Buffer.Length)
		{
			return false;
		}
		uint num2 = S40GIdentityProtocol.U32(request.Buffer, 32);
		flag = ((num2 < 1 || num2 > 24) ? true : false);
		if (flag || 208 + num2 > request.Buffer.Length)
		{
			return false;
		}
		ushort num3 = Register(request);
		S40GRequest s40GRequest;
		if ((num3 == 32800 || num3 == 32928) ? true : false)
		{
			if (num2 != 1 || request.Buffer[208] != 1)
			{
				return false;
			}
			s40GRequest = Control(num3);
		}
		else
		{
			int num4 = num3 - profile.Colors;
			if (num4 < 0 || num4 % 3 != 0 || num2 % 3 != 0 || num4 + num2 > profile.Leds * 3)
			{
				return false;
			}
			s40GRequest = Colors(profile, num4, request.Buffer.AsSpan(208, (int)num2));
		}
		return request.Buffer.AsSpan().SequenceEqual(s40GRequest.Buffer);
	}

	internal static bool Completion(S40GReply reply, S40GRequest request, out string why)
	{
		why = "write_reply_invalid";
		if (!reply.Ok || reply.Returned < 208 || reply.Returned > reply.Buffer.Length || reply.Buffer.Length != request.Buffer.Length)
		{
			return false;
		}
		int[] array = new int[13]
		{
			0, 4, 8, 12, 24, 28, 32, 36, 40, 44,
			48, 52, 56
		};
		foreach (int at in array)
		{
			if (S40GIdentityProtocol.U32(reply.Buffer, at) != S40GIdentityProtocol.U32(request.Buffer, at))
			{
				return false;
			}
		}
		if (!reply.Buffer.AsSpan(80, 64).SequenceEqual(request.Buffer.AsSpan(80, 64)))
		{
			return false;
		}
		if (S40GIdentityProtocol.U32(reply.Buffer, 16) != 1 || S40GIdentityProtocol.U32(reply.Buffer, 20) != 0)
		{
			why = "write_command_status_error";
			return false;
		}
		if ((BinaryPrimitives.ReadUInt16LittleEndian(reply.Buffer.AsSpan(156, 2)) & 0xFFFE) != 0)
		{
			why = "write_nvme_status_error";
			return false;
		}
		why = "command_complete_physical_unverified";
		return true;
	}
}
