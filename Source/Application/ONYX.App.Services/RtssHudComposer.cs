using System;
using System.Drawing;
using System.Globalization;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class RtssHudComposer
{
	public static Point Place(int corner, bool custom, Point customAt, Rectangle client, Size res, Size panel, int zoom, Point osd = default(Point))
	{
		zoom = Math.Max(1, zoom);
		int num;
		int num2;
		if (res.Width <= 0 || res.Height <= 0)
		{
			num = 16;
			num2 = 16;
		}
		else
		{
			if (custom && client.Width > 0 && client.Height > 0)
			{
				num = (int)Math.Round((double)(customAt.X - client.Left) * (double)res.Width / (double)client.Width);
				num2 = (int)Math.Round((double)(customAt.Y - client.Top) * (double)res.Height / (double)client.Height);
			}
			else
			{
				num = ((corner == 4 || corner == 5) ? ((res.Width - panel.Width) / 2) : ((corner == 0 || corner == 2) ? (res.Width - panel.Width - 16) : 16));
				num2 = ((corner == 4 || (uint)corner <= 1u) ? 16 : (res.Height - panel.Height - 16));
			}
			num = Math.Clamp(num, 0, Math.Max(0, res.Width - panel.Width));
			num2 = Math.Clamp(num2, 0, Math.Max(0, res.Height - panel.Height));
		}
		num = osd.X + Math.Max(0, (num - osd.X) / zoom * zoom);
		num2 = osd.Y + Math.Max(0, (num2 - osd.Y) / zoom * zoom);
		return new Point(num, num2);
	}

	public static string Compose(string atlasPath, RtssAtlas a, RtssCapture cap, Point origin, Point osd, int zoom, int fgAlpha, float stretch = 1f)
	{
		int z = Math.Max(1, zoom);
		bool scaled = stretch != 1f;
		StringBuilder sb = new StringBuilder(4096);
		sb.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cLF()).Append(atlasPath).Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EjS());
		uint? curC = null;
		int num20 = 4;
		int value11 = a.Block.X + num20;
		int value12 = a.Block.Y + num20;
		int value13 = a.Block.W - 2 * num20;
		int value14 = a.Block.H - 2 * num20;
		curC = uint.MaxValue;
		sb.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ejs());
		(RtssSprite, int, int)[] panel = a.Panel;
		for (int i = 0; i < panel.Length; i++)
		{
			var (rtssSprite, num21, num22) = panel[i];
			P(num21, num22);
			I(Wz(num21, rtssSprite.W), Hz(num22, rtssSprite.H), rtssSprite.X, rtssSprite.Y, rtssSprite.W, rtssSprite.H);
		}
		foreach (var area in cap.Areas)
		{
			var (array, num23, _) = area;
			C(area.C);
			int num24 = Snap(num23);
			for (int j = 0; j + 1 < array.Length; j++)
			{
				int num25 = Snap(array[j].X);
				int num26 = Snap(array[j + 1].X);
				if (num26 - num25 >= z)
				{
					int num27 = Snap(array[j].Y);
					int num28 = Snap(array[j + 1].Y);
					int num29 = Math.Max(num27, num28);
					if (num24 - num29 >= z)
					{
						P(num25, num29);
						I(Wz(num25, num26 - num25), Hz(num29, num24 - num29), value11, value12, value13, value14);
					}
					int num30 = Math.Min(num27, num28);
					if (num29 - num30 >= z)
					{
						RtssSprite rtssSprite2 = ((num27 < num28) ? a.WedgeLL : a.WedgeLR);
						P(num25, num30);
						I(Wz(num25, num26 - num25), Hz(num30, num29 - num30), rtssSprite2.X, rtssSprite2.Y, rtssSprite2.W, rtssSprite2.H);
					}
				}
			}
		}
		foreach (var piece in cap.Pieces)
		{
			RtssPiece item = piece.K;
			Color item2 = piece.C;
			int item3 = piece.X;
			int item4 = piece.Y;
			int item5 = piece.W;
			int item6 = piece.H;
			int item7 = piece.SX;
			int item8 = piece.Rest.Item1;
			int item9 = piece.Rest.Item2;
			int item10 = piece.Rest.Item3;
			if (item5 >= z && item6 >= z && a.Pieces.TryGetValue(item, out var value15))
			{
				C(item2);
				P(item3, item4);
				I(Wz(item3, item5), Hz(item4, item6), value15.X + item7, value15.Y + item8, item9, item10);
			}
		}
		foreach (var (key, baseColor2, num31, num32, num33, num34) in cap.Meters)
		{
			if (num33 >= z && num34 >= z && a.Decos.TryGetValue(key, out var value16))
			{
				C(baseColor2);
				P(num31, num32);
				I(Wz(num31, num33), Hz(num32, num34), value16.X, value16.Y, Math.Min(num33, value16.W), Math.Min(num34, value16.H));
			}
		}
		foreach (var (key2, baseColor3, px3, px4, num35, num36, num37) in cap.Strips)
		{
			if (a.Strips.TryGetValue(key2, out var value17))
			{
				C(baseColor3);
				P(px3, px4);
				I(scaled ? Math.Max(1, (int)Math.Round((float)num35 * stretch)) : num35, scaled ? Math.Max(1, (int)Math.Round((float)num36 * stretch)) : num36, value17.X + 2, value17.Y, value17.W - 4, value17.H, num37);
			}
		}
		foreach (var (key3, baseColor4, num38, num39) in cap.Dots)
		{
			if (a.Dots.TryGetValue(key3, out var value18))
			{
				C(baseColor4);
				P(num38, num39);
				I(Wz(num38, value18.W), Hz(num39, value18.H), value18.X, value18.Y, value18.W, value18.H);
			}
		}
		foreach (var (key4, baseColor5, num40, num41) in cap.Glyphs)
		{
			if (a.Glyphs.TryGetValue(key4, out var value19))
			{
				C(baseColor5);
				P(num40, num41);
				I(Wz(num40, value19.W), Hz(num41, value19.H), value19.X, value19.Y, value19.W, value19.H);
			}
		}
		foreach (var (text, color2, num42, num43, num44, num45) in cap.Top)
		{
			if (num44 >= z && num45 >= z && color2.A != 0)
			{
				RtssSprite value20;
				if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EjN())
				{
					Raw(color2);
					P(num42, num43);
					I(Wz(num42, num44), Hz(num43, num45), value11, value12, value13, value14);
				}
				else if (a.Decos.TryGetValue(text, out value20))
				{
					Raw(color2);
					P(num42, num43);
					I(Wz(num42, num44), Hz(num43, num45), value20.X, value20.Y, value20.W, value20.H);
				}
			}
		}
		sb.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cig());
		return sb.ToString();
		void C(Color baseColor)
		{
			uint num47 = (uint)Color.FromArgb(Math.Clamp(baseColor.A * fgAlpha / 255, 0, 255), baseColor).ToArgb();
			if (curC != num47)
			{
				curC = num47;
				sb.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EjT()).Append(num47.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CS(), CultureInfo.InvariantCulture)).Append('>');
			}
		}
		int Hz(int num19, int hPx)
		{
			if (scaled)
			{
				return Math.Max(1, Uy(num19 + hPx) - Uy(num19));
			}
			return hPx / z;
		}
		void I(int dw, int dh, int value7, int value8, int value9, int value10, int num19 = 0)
		{
			sb.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ejt()).Append(dw).Append(',')
				.Append(dh)
				.Append(',')
				.Append(value7)
				.Append(',')
				.Append(value8)
				.Append(',')
				.Append(value9)
				.Append(',')
				.Append(value10);
			if (num19 != 0)
			{
				sb.Append(',').Append(num19);
			}
			sb.Append('>');
		}
		void P(int px, int px2)
		{
			sb.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cls()).Append(Ux(px)).Append(',')
				.Append(Uy(px2))
				.Append('>');
		}
		void Raw(Color color)
		{
			uint num46 = (uint)color.ToArgb();
			if (curC != num46)
			{
				curC = num46;
				sb.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EjT()).Append(num46.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CS(), CultureInfo.InvariantCulture)).Append('>');
			}
		}
		int Snap(float num19)
		{
			return (int)Math.Round(num19 / (float)z) * z;
		}
		int Ux(int px)
		{
			return (origin.X - osd.X + (scaled ? ((int)Math.Round((float)px * stretch)) : px)) / z;
		}
		int Uy(int px)
		{
			return (origin.Y - osd.Y + (scaled ? ((int)Math.Round((float)px * stretch)) : px)) / z;
		}
		int Wz(int num19, int wPx)
		{
			if (scaled)
			{
				return Math.Max(1, Ux(num19 + wPx) - Ux(num19));
			}
			return wPx / z;
		}
	}
}
