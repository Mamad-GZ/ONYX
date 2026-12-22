using System;
using System.Buffers.Binary;

namespace ONYX.Rgb;

public static class Lc3Avi
{
	public sealed record Info(int Frames, int Fps, int Bytes, string Profile = "browser_mjpg_v1", int LargestFrameBytes = 0)
	{
		public double DurationSeconds => (double)Frames / (double)Fps;
	}

	public const int MaxBytes = 16777216;

	public const int MaxFrames = 600;

	public const int MaxSeconds = 20;

	public const int MinFps = 5;

	public const int MaxFps = 30;

	public const int DefaultFps = 15;

	public const int MaxFrameBytes = 60000;

	public const int MaxReferenceFrameBytes = 1048576;

	public static bool Validate(byte[]? data, out Info? info, out string reason)
	{
		info = null;
		reason = "bad_size";
		if (data == null || data.Length < 264 || data.Length > 16777216)
		{
			return false;
		}
		if (U32(data, 16) != 192)
		{
			return ValidateReference(data, out info, out reason);
		}
		return ValidateBrowser(data, out info, out reason);
	}

	private static bool ValidateBrowser(byte[]? data, out Info? info, out string reason)
	{
		info = null;
		reason = "bad_size";
		if (data == null || data.Length < 264 || data.Length > 16777216)
		{
			return false;
		}
		Span<byte> span = data.AsSpan();
		reason = "bad_format";
		if (!Tag(span, 0, "RIFF") || U32(span, 4) != span.Length - 8 || !Tag(span, 8, "AVI ") || !Tag(span, 12, "LIST") || U32(span, 16) != 192 || !Tag(span, 20, "hdrl") || !Tag(span, 24, "avih") || U32(span, 28) != 56 || !Tag(span, 88, "LIST") || U32(span, 92) != 116 || !Tag(span, 96, "strl") || !Tag(span, 100, "strh") || U32(span, 104) != 56 || !Tag(span, 108, "vids") || !Tag(span, 112, "MJPG") || !Tag(span, 164, "strf") || U32(span, 168) != 40 || U32(span, 172) != 40 || !Tag(span, 188, "MJPG") || !Tag(span, 212, "LIST") || !Tag(span, 220, "movi"))
		{
			return false;
		}
		reason = "bad_dims";
		if (U32(span, 64) != 480 || U32(span, 68) != 480 || U32(span, 176) != 480 || U32(span, 180) != 480 || U32(span, 156) != 0 || U16(span, 160) != 480 || U16(span, 162) != 480)
		{
			return false;
		}
		reason = "bad_fps";
		uint num = U32(span, 132);
		if (num < 5 || num > 30 || U32(span, 128) != 1 || U32(span, 32) != (uint)Math.Round(1000000.0 / (double)num, MidpointRounding.AwayFromZero))
		{
			return false;
		}
		reason = "bad_frames";
		uint num2 = U32(span, 48);
		bool flag = ((num2 > 600 || num2 == 0) ? true : false);
		if (flag || U32(span, 140) != num2)
		{
			return false;
		}
		reason = "bad_duration";
		if (num2 > 20 * num)
		{
			return false;
		}
		reason = "bad_format";
		if (U32(span, 40) != 0 || U32(span, 44) != 16 || U32(span, 52) != 0 || U32(span, 56) != 1 || !Zero(span.Slice(72, 16)) || !Zero(span.Slice(116, 12)) || U32(span, 136) != 0 || U32(span, 148) != uint.MaxValue || U32(span, 152) != 0 || U16(span, 184) != 1 || U16(span, 186) != 24 || U32(span, 192) != 691200 || !Zero(span.Slice(196, 16)))
		{
			return false;
		}
		uint num3 = U32(span, 216);
		if (num3 < 4 || (num3 & 1) != 0 || num3 > span.Length - 220 - 8)
		{
			return false;
		}
		int num4 = (int)(220 + num3);
		if (!Tag(span, num4, "idx1") || U32(span, num4 + 4) != num2 * 16 || (long)num4 + 8L + num2 * 16 != span.Length)
		{
			return false;
		}
		int num5 = 224;
		int num6 = 0;
		for (int i = 0; i < num2; i++)
		{
			if (num5 > num4 - 8 || !Tag(span, num5, "00dc"))
			{
				return false;
			}
			uint num7 = U32(span, num5 + 4);
			flag = ((num7 < 128 || num7 > 60000) ? true : false);
			if (flag || (long)num5 + 8L + num7 + (num7 & 1) > num4)
			{
				return false;
			}
			int num8 = (int)num7;
			int num9 = num4 + 8 + i * 16;
			if (!Tag(span, num9, "00dc") || U32(span, num9 + 4) != 16 || U32(span, num9 + 8) != num5 - 220 || U32(span, num9 + 12) != num7)
			{
				return false;
			}
			if (!ValidateFrame(span.Slice(num5 + 8, num8)))
			{
				return false;
			}
			if ((num7 & 1) != 0 && span[num5 + 8 + num8] != 0)
			{
				return false;
			}
			num6 = Math.Max(num6, num8);
			num5 += 8 + num8 + (num8 & 1);
		}
		if (num5 != num4 || U32(span, 60) != num6 || U32(span, 144) != num6 || U32(span, 36) != num6 * num)
		{
			return false;
		}
		info = new Info((int)num2, (int)num, span.Length, "browser_mjpg_v1", num6);
		reason = "";
		return true;
	}

	private static bool ValidateReference(byte[] data, out Info? info, out string reason)
	{
		info = null;
		reason = "bad_format";
		Span<byte> span = data.AsSpan();
		if (!Tag(span, 0, "RIFF") || U32(span, 4) != span.Length - 8 || !Tag(span, 8, "AVI ") || !Chunk(span, 12, span.Length, "LIST", out var payload, out var end, out var next) || payload.Length < 4 || !Tag(payload, 0, "hdrl"))
		{
			return false;
		}
		if (!Chunk(span, 24, end, "avih", out var payload2, out var i, out var next2) || payload2.Length != 56 || !Chunk(span, next2, end, "LIST", out var payload3, out var end2, out var next3) || payload3.Length < 4 || !Tag(payload3, 0, "strl"))
		{
			return false;
		}
		int next4 = next2 + 12;
		if (!Chunk(span, next4, end2, "strh", out var payload4, out i, out next4) || payload4.Length != 56 || !Tag(payload4, 0, "vids") || !Tag(payload4, 4, "MJPG") || !Chunk(span, next4, end2, "strf", out var payload5, out i, out next4) || payload5.Length != 40 || U32(payload5, 0) != 40 || !Tag(payload5, 16, "MJPG"))
		{
			return false;
		}
		bool flag = !Chunk(span, next4, end2, "JUNK", out var payload6, out i, out next4);
		if (!flag)
		{
			i = payload6.Length;
			bool flag2 = ((i < 280 || i > 65560) ? true : false);
			flag = flag2;
		}
		if (flag || (payload6.Length - 24) % 16 != 0 || U16(payload6, 0) != 4 || payload6[2] != 0 || payload6[3] != 0 || U32(payload6, 4) != 0 || !Tag(payload6, 8, "00dc") || !Zero(payload6.Slice(12)))
		{
			return false;
		}
		ReadOnlySpan<byte> payload7 = default;
		if (next4 < end2 && (!Chunk(span, next4, end2, "vprp", out payload7, out i, out next4) || payload7.Length != 68))
		{
			return false;
		}
		if (next4 != end2 || !Chunk(span, next3, end, "JUNK", out var payload8, out i, out next4) || next4 != end || payload8.Length != 260 || !Tag(payload8, 0, "odml") || !Tag(payload8, 4, "dmlh") || U32(payload8, 8) != 248 || !Zero(payload8.Slice(12)))
		{
			return false;
		}
		next4 = next;
		if (Tag(span, next4, "LIST") && Tag(span, next4 + 8, "INFO"))
		{
			ReadOnlySpan<byte> payload10 = default;
			flag = !Chunk(span, next4, span.Length, "LIST", out var _, out var end3, out var next5) || !Chunk(span, next4 + 12, end3, "ISFT", out payload10, out i, out var next6) || next6 != end3;
			if (!flag)
			{
				i = payload10.Length;
				bool flag2 = ((i < 5 || i > 128) ? true : false);
				flag = flag2;
			}
			if (!flag)
			{
				if (payload10[payload10.Length - 1] == 0 && Tag(payload10, 0, "Lavf"))
				{
					ReadOnlySpan<byte> readOnlySpan = payload10.Slice(0, payload10.Length - 1);
					for (i = 0; i < readOnlySpan.Length; i++)
					{
						byte b = readOnlySpan[i];
						if ((b < 32 || b > 126) ? true : false)
						{
							return false;
						}
					}
					next4 = next5;
					goto IL_03f1;
				}
			}
			return false;
		}
		goto IL_03f1;
		IL_03f1:
		if (!Chunk(span, next4, span.Length, "JUNK", out var payload11, out i, out next4) || payload11.Length > 65536 || !Zero(payload11) || !Chunk(span, next4, span.Length, "LIST", out var payload12, out var end4, out var next7) || payload12.Length < 4 || !Tag(payload12, 0, "movi"))
		{
			return false;
		}
		int num = next4 + 8;
		if (!Chunk(span, next7, span.Length, "idx1", out var payload13, out i, out var next8) || next8 != span.Length || payload13.Length == 0 || payload13.Length % 16 != 0)
		{
			return false;
		}
		reason = "bad_dims";
		if (U32(payload2, 32) != 480 || U32(payload2, 36) != 480 || U32(payload5, 4) != 480 || U32(payload5, 8) != 480 || U32(payload4, 48) != 0 || U16(payload4, 52) != 480 || U16(payload4, 54) != 480)
		{
			return false;
		}
		reason = "bad_fps";
		uint num2 = U32(payload4, 24);
		if (num2 < 5 || num2 > 30 || U32(payload4, 20) != 1 || U32(payload2, 0) != 1000000 / num2)
		{
			return false;
		}
		reason = "bad_frames";
		uint num3 = U32(payload2, 16);
		flag = ((num3 > 600 || num3 == 0) ? true : false);
		if (flag || U32(payload4, 32) != num3 || payload13.Length != num3 * 16)
		{
			return false;
		}
		reason = "bad_duration";
		if (num3 > 20 * num2)
		{
			return false;
		}
		reason = "bad_format";
		if (U32(payload2, 4) > 1048576 * num2 || U32(payload2, 8) != 0 || U32(payload2, 12) != 2320 || U32(payload2, 20) != 0 || U32(payload2, 24) != 1 || U32(payload2, 28) != 1048576 || !Zero(payload2.Slice(40)) || !Zero(payload4.Slice(8, 12)) || U32(payload4, 28) != 0 || U32(payload4, 40) != uint.MaxValue || U32(payload4, 44) != 0 || U16(payload5, 12) != 1 || U16(payload5, 14) != 24 || U32(payload5, 20) != 691200 || !Zero(payload5.Slice(24)))
		{
			return false;
		}
		if (!payload7.IsEmpty && (!Zero(payload7.Slice(0, 8)) || U32(payload7, 8) != num2 || U32(payload7, 12) != 480 || U32(payload7, 16) != 480 || U16(payload7, 20) != 1 || U16(payload7, 22) != 1 || U32(payload7, 24) != 480 || U32(payload7, 28) != 480 || U32(payload7, 32) != 1 || U32(payload7, 36) != 480 || U32(payload7, 40) != 480 || U32(payload7, 44) != 480 || U32(payload7, 48) != 480 || !Zero(payload7.Slice(52))))
		{
			return false;
		}
		int num4 = 0;
		next4 = num + 4;
		for (int j = 0; j < num3; j++)
		{
			int num5 = next4;
			flag = !Chunk(span, next4, end4, "00dc", out var payload14, out i, out next4);
			if (!flag)
			{
				i = payload14.Length;
				bool flag2 = ((i < 128 || i > 1048576) ? true : false);
				flag = flag2;
			}
			if (flag || !ValidateFrame(payload14, reference: true))
			{
				return false;
			}
			ReadOnlySpan<byte> f = payload13.Slice(j * 16, 16);
			if (!Tag(f, 0, "00dc") || U32(f, 4) != 16 || U32(f, 8) != num5 - num || U32(f, 12) != payload14.Length)
			{
				return false;
			}
			num4 = Math.Max(num4, payload14.Length);
		}
		if (next4 != end4 || U32(payload4, 36) != num4)
		{
			return false;
		}
		info = new Info((int)num3, (int)num2, span.Length, "ffmpeg_mjpg_v1", num4);
		reason = "";
		return true;
	}

	private static bool Chunk(ReadOnlySpan<byte> f, int at, int limit, string tag, out ReadOnlySpan<byte> payload, out int end, out int next)
	{
		payload = default;
		end = (next = at);
		if (limit > f.Length || at < 0 || at > limit - 8 || !Tag(f, at, tag))
		{
			return false;
		}
		uint num = U32(f, at + 4);
		long num2 = (long)at + 8L + num;
		long num3 = num2 + (num & 1);
		if (num3 > limit || ((num & 1) != 0 && f[(int)num2] != 0))
		{
			return false;
		}
		end = (int)num2;
		next = (int)num3;
		payload = f.Slice(at + 8, (int)num);
		return true;
	}

	private static bool ValidateFrame(ReadOnlySpan<byte> f, bool reference = false)
	{
		if (f[0] == byte.MaxValue && f[1] == 216)
		{
			if (f[f.Length - 2] == byte.MaxValue)
			{
				if (f[f.Length - 1] == 217)
				{
					int i = 2;
					bool flag = false;
					int num = 0;
					int num2 = 0;
					int num3 = 0;
					int num4 = 0;
					int num5 = 0;
					int num6 = 0;
					Span<byte> span = stackalloc byte[3];
					int num7;
					for (; i < f.Length - 2; i += num7 + 2)
					{
						if (i > f.Length - 4 || f[i] != byte.MaxValue)
						{
							return false;
						}
						byte b = f[i + 1];
						num7 = (f[i + 2] << 8) | f[i + 3];
						if (num7 < 2 || num7 > f.Length - i - 2)
						{
							return false;
						}
						ReadOnlySpan<byte> f2 = f.Slice(i + 4, num7 - 2);
						bool flag2;
						switch (b)
						{
						case 219:
						{
							if (reference && (((++num3 != 1) | flag) || num4 != 0 || f2.Length != 65 || f2[0] != 0))
							{
								return false;
							}
							int l;
							for (l = 0; l < f2.Length; l += 64)
							{
								byte b3 = f2[l++];
								if (b3 > 3 || f2.Length - l < 64)
								{
									return false;
								}
								for (int m = 0; m < 64; m++)
								{
									if (f2[l + m] == 0)
									{
										return false;
									}
								}
								num |= 1 << (int)b3;
							}
							if (l != 0)
							{
								continue;
							}
							return false;
						}
						case 196:
						{
							if (reference && (((++num4 != 1) | flag) || num != 1))
							{
								return false;
							}
							int n;
							int num8;
							for (n = 0; n < f2.Length; n += num8)
							{
								byte b4 = f2[n++];
								if ((b4 & 0xEC) != 0 || f2.Length - n < 16)
								{
									return false;
								}
								num8 = 0;
								int num9 = 1;
								for (int num10 = 0; num10 < 16; num10++)
								{
									byte b5 = f2[n++];
									num8 += b5;
									num9 = num9 * 2 - b5;
									if (num9 < 0)
									{
										return false;
									}
								}
								flag2 = ((num8 > 256 || num8 == 0) ? true : false);
								if (flag2 || f2.Length - n < num8)
								{
									return false;
								}
								for (int num11 = 0; num11 < num8; num11++)
								{
									byte b6 = f2[n + num11];
									bool num12;
									if ((b4 & 0x10) != 0)
									{
										if ((b6 & 0xF) > 10)
										{
											goto IL_029f;
										}
										if ((b6 & 0xF) != 0 || b6 == 0)
										{
											continue;
										}
										num12 = b6 != 240;
									}
									else
									{
										num12 = b6 > 11;
									}
									if (!num12)
									{
										continue;
									}
									goto IL_029f;
									IL_029f:
									return false;
								}
								num2 |= 1 << (b4 & 3) + (((b4 & 0x10) != 0) ? 4 : 0);
							}
							if (n != 0)
							{
								continue;
							}
							return false;
						}
						case 192:
						{
							if (flag || f2.Length != 15 || f2[0] != 8 || f2[1] != 1 || f2[2] != 224 || f2[3] != 1 || f2[4] != 224 || f2[5] != 3)
							{
								return false;
							}
							if (reference && (num3 != 1 || num4 != 1 || num2 != 51 || num5 != 1 || num6 != 1))
							{
								return false;
							}
							for (int k = 0; k < 3; k++)
							{
								if (f2[6 + k * 3] != k + 1 || f2[7 + k * 3] != ((k == 0) ? 34 : 17) || f2[8 + k * 3] > 3 || (reference && f2[8 + k * 3] != 0))
								{
									return false;
								}
								span[k] = f2[8 + k * 3];
							}
							flag = true;
							continue;
						}
						case 218:
						{
							if (!flag || f2.Length != 10 || f2[0] != 3 || f2[7] != 0 || f2[8] != 63 || f2[9] != 0)
							{
								return false;
							}
							for (int j = 0; j < 3; j++)
							{
								byte b2 = f2[2 + j * 2];
								if (f2[1 + j * 2] != j + 1 || (b2 & 0xCC) != 0 || (num & (1 << (int)span[j])) == 0 || (num2 & (1 << (b2 >> 4))) == 0 || (num2 & (1 << 4 + (b2 & 0xF))) == 0)
								{
									return false;
								}
								if (reference && b2 != ((j != 0) ? 17 : 0))
								{
									return false;
								}
							}
							i += num7 + 2;
							if (i >= f.Length - 2)
							{
								return false;
							}
							while (i < f.Length - 2)
							{
								if (f[i++] == byte.MaxValue && (i >= f.Length - 2 || f[i++] != 0))
								{
									return false;
								}
							}
							return i == f.Length - 2;
						}
						default:
							flag2 = true;
							break;
						case 224:
						case 225:
						case 226:
						case 227:
						case 228:
						case 229:
						case 230:
						case 231:
						case 232:
						case 233:
						case 234:
						case 235:
						case 236:
						case 237:
						case 238:
						case 239:
						case 254:
							flag2 = false;
							break;
						}
						if (flag2)
						{
							return false;
						}
						if (reference && b != 224 && b != 254)
						{
							return false;
						}
						if (reference && b == 224)
						{
							if (++num5 != 1 || i != 2 || f2.Length != 14 || !Tag(f2, 0, "JFIF") || f2[4] != 0 || f2[5] != 1 || f2[6] != 2 || f2[7] != 0 || f2[8] != 0 || f2[9] != 1 || f2[10] != 0 || f2[11] != 1 || f2[12] != 0 || f2[13] != 0)
							{
								return false;
							}
						}
						else
						{
							if (!reference || b != 254)
							{
								continue;
							}
							flag2 = ++num6 != 1 || num5 != 1 || num3 != 0;
							if (!flag2)
							{
								int length = f2.Length;
								bool flag3 = ((length < 6 || length > 128) ? true : false);
								flag2 = flag3;
							}
							if (!flag2 && Tag(f2, 0, "Lavc"))
							{
								if (f2[f2.Length - 1] == 0)
								{
									ReadOnlySpan<byte> readOnlySpan = f2.Slice(0, f2.Length - 1);
									for (int length = 0; length < readOnlySpan.Length; length++)
									{
										byte b7 = readOnlySpan[length];
										if ((b7 < 32 || b7 > 126) ? true : false)
										{
											return false;
										}
									}
									continue;
								}
							}
							return false;
						}
					}
					return false;
				}
			}
		}
		return false;
	}

	private static bool Tag(ReadOnlySpan<byte> f, int at, string value)
	{
		if (at >= 0 && at <= f.Length - 4 && f[at] == value[0] && f[at + 1] == value[1] && f[at + 2] == value[2])
		{
			return f[at + 3] == value[3];
		}
		return false;
	}

	private static uint U32(ReadOnlySpan<byte> f, int at)
	{
		return BinaryPrimitives.ReadUInt32LittleEndian(f.Slice(at, 4));
	}

	private static int U16(ReadOnlySpan<byte> f, int at)
	{
		return f[at] | (f[at + 1] << 8);
	}

	private static bool Zero(ReadOnlySpan<byte> f)
	{
		ReadOnlySpan<byte> readOnlySpan = f;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			if (readOnlySpan[i] != 0)
			{
				return false;
			}
		}
		return true;
	}
}
