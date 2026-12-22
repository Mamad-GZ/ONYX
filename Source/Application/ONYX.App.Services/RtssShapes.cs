using System;
using System.Collections.Generic;
using System.Drawing;

namespace ONYX.App.Services;

internal static class RtssShapes
{
	internal const int Q = 4;

	internal const int StripW = 8;

	internal static int FloorZ(float v, int z)
	{
		return (int)Math.Floor(v / (float)z) * z;
	}

	internal static int CeilZ(float v, int z)
	{
		return (int)Math.Ceiling(v / (float)z) * z;
	}

	internal static int UpZ(float v, int z)
	{
		return Math.Max(z, (int)Math.Ceiling(v / (float)z - 0.0001f) * z);
	}

	internal static int Q64(float v)
	{
		return (int)Math.Round(v * 64f);
	}

	internal static int CapLen(float rad, int z)
	{
		return UpZ((float)(1 + z) + rad + 1f, z);
	}

	internal static int SliceLen(int z)
	{
		return 3 * z;
	}

	internal static int LenOf(RtssPiece k, int z)
	{
		if (k.Kind != 1)
		{
			return CapLen((float)k.RadQ / 64f, z);
		}
		return SliceLen(z);
	}

	internal static int CrossLen(RtssPiece k, int z)
	{
		return UpZ((float)k.CrossQ / 64f + (float)k.ThickQ / 64f + 1f, z);
	}

	internal static int StripH(float w, int z, bool tall = false)
	{
		return UpZ(w + (float)z + 3f, z) + (tall ? z : 0);
	}

	internal static int DotLen(float w, int z)
	{
		return UpZ((float)(1 + z) + w + 1f, z);
	}

	internal static IEnumerable<int> DotPhases(int z)
	{
		for (int i = 4; i < (1 + z) * 4; i++)
		{
			yield return i;
		}
	}

	public static (RtssDot K, int X, int Y) Dot(PointF c, float w, int z)
	{
		float num = c.X - w / 2f;
		float num2 = c.Y - w / 2f;
		int num3 = FloorZ(num - 1f, z);
		int num4 = FloorZ(num2 - 1f, z);
		int num5 = (int)MathF.Round((num - (float)num3) * 4f);
		int num6 = (int)MathF.Round((num2 - (float)num4) * 4f);
		if (num5 >= (1 + z) * 4)
		{
			num3 += z;
			num5 -= z * 4;
		}
		if (num6 >= (1 + z) * 4)
		{
			num4 += z;
			num6 -= z * 4;
		}
		return (K: new RtssDot(Q64(w), num5, num6), X: num3, Y: num4);
	}

	internal static IEnumerable<int> CapPhasesQ(int z)
	{
		for (int i = 0; i < z * 4; i++)
		{
			yield return Q64(1f + (float)i / 4f);
		}
	}

	private static (int Cell, float Ph) EdgeFromStart(float edge, int z)
	{
		int num = FloorZ(edge - 1f, z);
		float num2 = MathF.Round((edge - (float)num) * 4f) / 4f;
		if (num2 >= (float)(1 + z))
		{
			num += z;
			num2 -= (float)z;
		}
		return (Cell: num, Ph: num2);
	}

	private static (int End, float Ph) EdgeFromEnd(float edge, int z)
	{
		int num = CeilZ(edge + 1f, z);
		float num2 = MathF.Round(((float)num - edge) * 4f) / 4f;
		if (num2 >= (float)(1 + z))
		{
			num -= z;
			num2 -= (float)z;
		}
		return (End: num, Ph: num2);
	}

	public static IEnumerable<(RtssPiece K, int X, int Y, int W, int H, int SX, int SY, int SW, int SH)> Pieces(RectangleF r, float rad, bool upward, bool squareBottom, Size canvas, int z)
	{
		int cap = CapLen(rad, z);
		float num = (upward ? r.Left : r.Top);
		float v = (upward ? r.Width : r.Height);
		int cellC = FloorZ(num - 1f, z);
		RtssPiece fam = new RtssPiece(upward, Q64(v), Q64(num - (float)cellC), Q64(rad), upward && squareBottom, 0, 0);
		int cl = CrossLen(fam, z);
		var (num2, v2) = EdgeFromStart(upward ? r.Top : r.Left, z);
		var (a1, ph1) = EdgeFromEnd(upward ? r.Bottom : r.Right, z);
		if (a1 - num2 < 2 * z)
		{
			a1 = num2 + 2 * z;
		}
		int m0;
		int m1;
		if (a1 - num2 >= 2 * cap)
		{
			m0 = num2 + cap;
			m1 = a1 - cap;
		}
		else
		{
			int num3;
			m1 = (num3 = num2 + FloorZ((float)(a1 - num2) / 2f, z));
			m0 = num3;
		}
		RtssPiece item = fam with
		{
			Kind = 0,
			EndQ = Q64(v2)
		};
		int item2;
		int item3;
		int num4;
		int num5;
		(item2, item3, num4, num5) = Box(num2, m0);
		int item4;
		int item5;
		(item4, item5) = At(0);
		yield return (K: item, X: item2, Y: item3, W: num4, H: num5, SX: item4, SY: item5, SW: num4, SH: num5);
		if (m1 > m0)
		{
			RtssPiece item6 = fam with
			{
				Kind = 1
			};
			(item2, item3, num4, num5) = Box(m0, m1);
			(item4, item5) = At(z);
			int item7;
			int item8;
			if (!upward)
			{
				item7 = cl;
				item8 = z;
			}
			else
			{
				int num6 = cl;
				item7 = z;
				item8 = num6;
			}
			yield return (K: item6, X: item2, Y: item3, W: num4, H: num5, SX: item4, SY: item5, SW: item8, SH: item7);
		}
		RtssPiece item9 = fam with
		{
			Kind = 2,
			EndQ = Q64(ph1)
		};
		(item2, item3, num4, num5) = Box(m1, a1);
		(item4, item5) = At(cap - (a1 - m1));
		yield return (K: item9, X: item2, Y: item3, W: num4, H: num5, SX: item4, SY: item5, SW: num4, SH: num5);
		(int SX, int SY) At(int along)
		{
			if (!upward)
			{
				return (SX: along, SY: 0);
			}
			return (SX: 0, SY: along);
		}
		(int X, int Y, int W, int H) Box(int from, int to)
		{
			if (!upward)
			{
				return (X: from, Y: cellC, W: to - from, H: cl);
			}
			return (X: cellC, Y: from, W: cl, H: to - from);
		}
	}

	public static IEnumerable<(RtssStrip K, int X, int Y, int WU, int HU, int Ang)> Strips(PointF[] p, float w, int z)
	{
		for (int i = 0; i + 1 < p.Length; i++)
		{
			PointF pointF = p[i];
			PointF pointF2 = p[i + 1];
			float num = pointF2.X - pointF.X;
			float num2 = pointF2.Y - pointF.Y;
			float num3 = MathF.Sqrt(num * num + num2 * num2);
			if (num3 < 0.25f)
			{
				continue;
			}
			int num4 = (int)Math.Round(Math.Atan2(num2, num) * 180.0 / Math.PI);
			double num5 = (double)num4 * Math.PI / 180.0;
			float num6 = (float)Math.Cos(num5);
			float num7 = (float)Math.Sin(num5);
			float num8 = 0f - num7;
			float num9 = num6;
			float num10 = (pointF.X + pointF2.X) / 2f + 0.5f;
			float num11 = (pointF.Y + pointF2.Y) / 2f + 0.5f;
			int num12 = Math.Max(1, (int)MathF.Round(num3 / (float)z));
			(int, int, int, bool, float) tuple = default((int, int, int, bool, float));
			float num13 = float.MaxValue;
			int[] array = new int[3]
			{
				num12,
				num12 + 1,
				num12 - 1
			};
			foreach (int num14 in array)
			{
				if (num14 < 1)
				{
					continue;
				}
				int num15 = num14 * z;
				bool[] array2 = new bool[2] { false, true };
				foreach (bool flag in array2)
				{
					int num16 = StripH(w, z, flag);
					int num17 = (int)Math.Floor((num10 - (float)num15 / 2f) / (float)z);
					int num18 = (int)Math.Floor((num11 - (float)num16 / 2f) / (float)z);
					for (int l = num17; l <= num17 + 1; l++)
					{
						for (int m = num18; m <= num18 + 1; m++)
						{
							float num19 = num10 - ((float)(l * z) + (float)num15 / 2f);
							float num20 = num11 - ((float)(m * z) + (float)num16 / 2f);
							float num21 = num19 * num8 + num20 * num9;
							if (!(Math.Abs(num21) > (float)z / 2f + 0.125f))
							{
								float num22 = num19 * num6 + num20 * num7;
								float num23 = ((float)num15 - num3) / 2f;
								float num24 = Math.Max(Math.Abs(num23 - num22), Math.Abs(num23 + num22)) + 0.01f * Math.Abs(num21);
								if (num24 < num13)
								{
									num13 = num24;
									tuple = (l * z, m * z, num14, flag, num21);
								}
							}
						}
					}
				}
			}
			if (num13 != float.MaxValue)
			{
				float v = Math.Clamp(MathF.Round(tuple.Item5 * 4f) / 4f, (float)(-z) / 2f, (float)z / 2f);
				yield return (K: new RtssStrip(Q64(w), Q64(v), tuple.Item4), X: tuple.Item1, Y: tuple.Item2, WU: tuple.Item3, HU: StripH(w, z, tuple.Item4) / z, Ang: num4);
			}
		}
	}
}
