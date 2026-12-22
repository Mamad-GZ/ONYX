using System;
using System.Collections.Generic;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public static class DeepCoolProtocol
{
	public const ushort Vid = 13875;

	public const int Len = 64;

	public const int PeriodMs = 1000;

	public const byte ReportId = 16;

	public const byte ModeAnimation = 170;

	public const byte ModeTempC = 19;

	public const byte ModeUsage = 76;

	public const byte Frame68 = 104;

	public const byte Terminator = 22;

	public static bool ModeSupported(DeepCoolKind kind, string mode)
	{
		if (!(mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML()))
		{
			switch (kind)
			{
			case DeepCoolKind.Ak:
			case DeepCoolKind.Ag:
				if (mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ml())
				{
					return true;
				}
				break;
			case DeepCoolKind.Ls:
				if (mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM())
				{
					return true;
				}
				break;
			}
			return false;
		}
		return true;
	}

	private static byte[] Report(bool se)
	{
		byte[] array = new byte[64];
		array[0] = (byte)((!se) ? 16u : 0u);
		return array;
	}

	public static List<byte[]> Init(DeepCoolKind kind, bool se)
	{
		List<byte[]> list = new List<byte[]>();
		switch (kind)
		{
		case DeepCoolKind.Ak:
		case DeepCoolKind.Ls:
		{
			byte[] array = Report(se);
			array[1] = 170;
			list.Add(array);
			break;
		}
		case DeepCoolKind.Ld:
			list.Add(Frame(new byte[6] { 104, 1, 1, 2, 3, 1 }));
			list.Add(Frame(new byte[6] { 104, 1, 1, 2, 2, 0 }));
			break;
		}
		return list;
	}

	public static byte[]? Idle(DeepCoolKind kind, bool se)
	{
		if (kind != 0 && kind != DeepCoolKind.Ls)
		{
			return null;
		}
		return Init(kind, se)[0];
	}

	private static byte[] Frame(byte[] body)
	{
		byte[] array = new byte[64];
		array[0] = 16;
		body.CopyTo(array, 1);
		int num = 0;
		for (int i = 1; i <= body.Length; i++)
		{
			num += array[i];
		}
		array[body.Length + 1] = (byte)(num % 256);
		array[body.Length + 2] = 22;
		return array;
	}

	private static int Clamp(float v, int max)
	{
		if (!float.IsNaN(v))
		{
			return (int)Math.Clamp(MathF.Round(v), 0f, max);
		}
		return 0;
	}

	public static byte[] Status(DeepCoolKind kind, bool se, DeepCoolReading x)
	{
		int num = Clamp(x.TempC, 199);
		int num2 = Math.Clamp(x.Usage, 0, 100);
		int num3 = Math.Clamp(x.PowerW, 0, 999);
		int num4 = Math.Clamp(x.FreqMhz, 0, 9999);
		byte b = (byte)((num2 < 15) ? 1u : ((uint)Math.Clamp((int)MathF.Round((float)num2 / 10f), 1, 10)));
		switch (kind)
		{
		case DeepCoolKind.Ak:
		case DeepCoolKind.Ls:
		{
			byte[] array = Report(se);
			int num5 = ((!(x.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML())) ? ((kind == DeepCoolKind.Ls) ? num3 : num2) : num);
			array[1] = (byte)((x.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML()) ? 19u : 76u);
			array[2] = b;
			array[3] = (byte)(num5 / 100 % 10);
			array[4] = (byte)(num5 / 10 % 10);
			array[5] = (byte)(num5 % 10);
			return array;
		}
		case DeepCoolKind.Ag:
		{
			byte[] array2 = Report(se);
			int num6 = ((x.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML()) ? num : num2);
			array2[1] = (byte)((x.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML()) ? 19u : 76u);
			array2[3] = (byte)((num6 >= 100) ? 9u : ((uint)(num6 / 10)));
			array2[4] = (byte)((num6 >= 100) ? 9u : ((uint)(num6 % 10)));
			return array2;
		}
		default:
		{
			byte[] bytes = BitConverter.GetBytes((float)num);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			List<byte> list = new List<byte>(kind switch
			{
				DeepCoolKind.Ld => new byte[7] { 104, 1, 1, 11, 1, 2, 5 }, 
				DeepCoolKind.AkPro => new byte[7] { 104, 1, 2, 11, 1, 2, 5 }, 
				DeepCoolKind.AkProF => new byte[7] { 104, 1, 4, 13, 1, 2, 8 }, 
				_ => new byte[6] { 104, 1, 8, 12, 1, 2 }, 
			})
			{
				(byte)(num3 >> 8),
				(byte)num3,
				0
			};
			list.AddRange(bytes);
			list.Add((byte)num2);
			if ((uint)(kind - 5) <= 1u)
			{
				list.Add((byte)(num4 >> 8));
				list.Add((byte)num4);
			}
			return Frame(list.ToArray());
		}
		}
	}

	public static bool Allowed(DeepCoolKind kind, bool se, byte[]? r)
	{
		if (r == null || r.Length != 64)
		{
			return false;
		}
		int num5;
		bool flag2;
		bool flag;
		switch (kind)
		{
		case DeepCoolKind.Ak:
		case DeepCoolKind.Ls:
			flag2 = r[0] == ((!se) ? 16 : 0);
			if (!flag2)
			{
				goto IL_020a;
			}
			flag = r[1] == 170 && Zero(r, 2);
			if (!flag)
			{
				byte b = r[1];
				if (b == 19 || b == 76)
				{
					byte b2 = r[2];
					if (b2 >= 1 && b2 <= 10 && r[3] <= 9 && r[4] <= 9 && r[5] <= 9 && r[6] == 0)
					{
						num5 = (Zero(r, 7) ? 1 : 0);
						goto IL_020c;
					}
				}
				num5 = 0;
				goto IL_020c;
			}
			goto IL_0212;
		case DeepCoolKind.Ag:
			flag2 = r[0] == ((!se) ? 16 : 0);
			if (flag2)
			{
				byte b3 = r[1];
				flag = ((b3 == 19 || b3 == 76) ? true : false);
				flag2 = flag;
			}
			if (flag2 && r[2] == 0 && r[3] <= 9 && r[4] <= 9 && r[5] == 0)
			{
				return Zero(r, 6);
			}
			return false;
		default:
			{
				if (r[0] != 16 || r[1] != 104 || r[2] != 1)
				{
					return false;
				}
				int num;
				if (kind == DeepCoolKind.Ld && r[3] == 1 && r[4] == 2)
				{
					if ((r[5] != 3 || r[6] != 1) && (r[5] != 2 || r[6] > 1))
					{
						return false;
					}
					num = 7;
				}
				else
				{
					var (num2, num3) = kind switch
					{
						DeepCoolKind.Ld => (1, 11), 
						DeepCoolKind.AkPro => (2, 11), 
						DeepCoolKind.AkProF => (4, 13), 
						DeepCoolKind.Lq => (8, 12), 
						_ => (0, 0), 
					};
					if (num3 == 0 || r[3] != num2 || r[4] != num3 || r[5] != 1 || r[6] != 2)
					{
						return false;
					}
					num = 5 + num3;
				}
				int num4 = 0;
				for (int i = 1; i < num; i++)
				{
					num4 += r[i];
				}
				if (r[num] == (byte)(num4 % 256) && r[num + 1] == 22)
				{
					return Zero(r, num + 2);
				}
				return false;
			}
			IL_020c:
			flag = (byte)num5 != 0;
			goto IL_0212;
			IL_020a:
			return flag2;
			IL_0212:
			flag2 = flag;
			goto IL_020a;
		}
	}

	private static bool Zero(byte[] r, int from)
	{
		for (int i = from; i < r.Length; i++)
		{
			if (r[i] != 0)
			{
				return false;
			}
		}
		return true;
	}
}
