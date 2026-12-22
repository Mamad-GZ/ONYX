using System;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Models;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class OverlayInputSelftest
{
	private readonly record struct DropCase(Point Drop, Rectangle Wa, Point CornerPt)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbC());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbc());
			builder.Append(Drop.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbD());
			builder.Append(Wa.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbd());
			builder.Append(CornerPt.ToString());
			return true;
		}
	}

	private sealed class FakeHud : IHudPlacementSink
	{
		public string Told = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

		public void AdoptCustomPosition(int x, int y)
		{
			Told = Told + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbE() + x.ToString(CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG() + y.ToString(CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
		}

		public void AdoptCustomMode()
		{
			Told += _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmG();
		}
	}

	private static int _fails;

	private static readonly Rectangle A = new Rectangle(0, 0, 1920, 1040);

	private static readonly Rectangle B = new Rectangle(-1920, 0, 1920, 1040);

	private static readonly Rectangle Above = new Rectangle(0, -1080, 1920, 1040);

	private static readonly Size Hud = new Size(340, 190);

	private const uint ALT = 1u;

	private const uint CTRL = 2u;

	private const uint SHIFT = 4u;

	private const uint WIN = 8u;

	private const int Corner = 1;

	private static readonly DropCase LeftMon = new DropCase(new Point(-1600, 300), B, new Point(B.Left + 16, B.Top + 16));

	private static readonly DropCase MainMon = new DropCase(new Point(300, 700), A, new Point(16, 16));

	private static void C(string name, string got, string want, string why = "")
	{
		bool flag = got == want;
		if (!flag)
		{
			_fails++;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 5);
		defaultInterpolatedStringHandler.AppendFormatted<string>(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
		defaultInterpolatedStringHandler.AppendFormatted<string>(name, -46);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPQ());
		defaultInterpolatedStringHandler.AppendFormatted(got);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPq());
		defaultInterpolatedStringHandler.AppendFormatted(want);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPR());
		defaultInterpolatedStringHandler.AppendFormatted(why);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	private static Rectangle ScreenAt(Point p)
	{
		if (p.Y >= 0)
		{
			if (p.X >= 0)
			{
				return A;
			}
			return B;
		}
		return Above;
	}

	private static string Nm(Rectangle r)
	{
		if (!(r == A))
		{
			if (!(r == B))
			{
				if (!(r == Above))
				{
					return r.ToString();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLh();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLI();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBp();
	}

	private static string Pick(bool customMode, int x, int y, bool set, Rectangle foreground)
	{
		return Nm(OverlayWindow.PickWorkArea(customMode, new Point(x, y), Hud, ScreenAt, () => foreground, set));
	}

	private static string OldPick(bool customMode, int x, int y, Rectangle foreground)
	{
		if (!customMode || x < 0 || y < 0)
		{
			return Nm(foreground);
		}
		return Nm(ScreenAt(new Point(x + Hud.Width / 2, y + Hud.Height / 2)));
	}

	private static string Fires(uint want, uint down)
	{
		if (!OverlayService.ModsMatch(want, down))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLi();
	}

	private static string OldFires(uint want, uint down)
	{
		if ((want & (true ? 1u : 0u)) != 0 && (down & 1) == 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt();
		}
		if ((want & 2u) != 0 && (down & 2) == 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt();
		}
		if ((want & 4u) != 0 && (down & 4) == 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt();
		}
		if ((want & 8u) != 0 && (down & 8) == 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLi();
	}

	private static (string corners, string scales) PlayResize(bool latch, Rectangle wa, Rectangle start, int baseW, int baseH, Point[] mouse)
	{
		Rectangle hud = start;
		float num = 1f;
		int latched = (latch ? OverlayWindow.HandleCornerFor(wa, start) : (-1));
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		for (int i = 0; i < mouse.Length; i++)
		{
			Point point = mouse[i];
			int corner = OverlayWindow.ActiveCornerFor(latched, wa, hud);
			text += corner.ToString(CultureInfo.InvariantCulture);
			PointF pointF = OverlayWindow.ResizeAnchor(corner, hud.Width, hud.Height);
			float num2 = OverlayWindow.ResizeScaleFor((float)point.X - pointF.X, (float)point.Y - pointF.Y, baseW, baseH, 1f);
			if (!(num2 < 0f))
			{
				if (Math.Abs(num2 - num) > 0.002f)
				{
					int anchorX = hud.Left + (int)pointF.X;
					int anchorY = hud.Top + (int)pointF.Y;
					num = num2;
					int nw = (int)Math.Round((float)baseW * num);
					int nh = (int)Math.Round((float)baseH * num);
					hud = OverlayWindow.ResizeBounds(corner, anchorX, anchorY, nw, nh);
				}
				text2 = text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + num.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE(), CultureInfo.InvariantCulture);
			}
		}
		return (corners: text, scales: text2.Trim());
	}

	public static int Run()
	{
		_fails = 0;
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLJ());
		Console.WriteLine();
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLj(), Pick(customMode: true, -1600, 300, set: true, A), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLK());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLk(), Pick(customMode: true, 640, -780, set: true, A), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLL());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLl(), Pick(customMode: true, 200, 300, set: true, B), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLM());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLm(), Pick(customMode: false, -1600, 300, set: true, A), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLN());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLn(), Pick(customMode: true, -1600, 300, set: false, A), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLO());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLo(), Pick(customMode: true, -1, -1, set: false, A), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLP());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLp(), Pick(customMode: true, -1, -1, set: true, B), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLQ());
		Console.WriteLine();
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLq(), OldPick(customMode: true, -1600, 300, A), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLR());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLr(), OldPick(customMode: true, 640, -780, A), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKN(), OldPick(customMode: true, 200, 300, B), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLS());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYE(), (OldPick(customMode: true, -1600, 300, A) == Pick(customMode: true, -1600, 300, set: true, A)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckw());
		Console.WriteLine();
		Rectangle a = A;
		Rectangle rectangle = new Rectangle(700, 300, 340, 190);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLs(), OverlayWindow.HandleCornerFor(a, rectangle).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLT());
		Point[] mouse = new Point[5]
		{
			new Point(408, 228),
			new Point(476, 266),
			new Point(544, 304),
			new Point(612, 342),
			new Point(680, 380)
		};
		(string, string) tuple = PlayResize(latch: true, a, rectangle, 340, 190, mouse);
		(string, string) tuple2 = PlayResize(latch: false, a, rectangle, 340, 190, mouse);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLt(), tuple.Item1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLu());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLV(), IsMonotonic(tuple.Item2) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLv() : tuple.Item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLW() + tuple.Item2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLw());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLX(), tuple.Item2.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLx(), StringComparison.Ordinal) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLx() : tuple.Item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLY());
		Console.WriteLine();
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLy(), (tuple2.Item1 == tuple.Item1) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLz() + tuple2.Item1 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClA());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cla(), IsMonotonic(tuple2.Item2) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLW() + tuple2.Item2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Clb());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClC(), (BiggestDrop(tuple2.Item2) >= 0.5f) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClD() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Clc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cld() + BiggestDrop(tuple2.Item2).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE(), CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClE());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cle(), (BiggestDrop(tuple.Item2) >= 0.5f) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClD() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Clc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Clc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClF());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Clf(), (OverlayWindow.HandleCornerFor(a, rectangle) == OverlayWindow.HandleCornerFor(a, new Rectangle(700, 300, 680, 380))) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CC() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Clg());
		Console.WriteLine();
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClH(), Fires(1u, 3u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Clh());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClI(), Fires(1u, 1u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cli());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClJ(), Fires(3u, 3u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Clj());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClK(), Fires(3u, 1u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Clk());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClL(), Fires(1u, 5u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cll());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClM(), Fires(1u, 9u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Clm(), Fires(0u, 4u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClN());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cln(), Fires(0u, 0u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClO());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Clo(), Fires(16385u, 1u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClP());
		int num = 0;
		for (uint num2 = 0u; num2 < 16; num2++)
		{
			if (OverlayService.ModsMatch(1u, num2))
			{
				num++;
			}
		}
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Clp(), num.ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClQ());
		Console.WriteLine();
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Clq(), OldFires(1u, 3u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClR());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Clr(), OldFireCount(1u).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cls());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKN(), OldFires(1u, 1u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClT());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYE(), (OldFires(1u, 3u) == Fires(1u, 3u)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckw());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Clt(), (OldFires(3u, 3u) == Fires(3u, 3u)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClU());
		Console.WriteLine();
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Clu(), Gap(100), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Clv());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClW(), Gap(200), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Clw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Clx(), Gap(312), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cly());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClZ(), Gap(500), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Clz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMA());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMa(), Gap(10000), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMb());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMC(), Gap(10), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ClV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMc());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMD(), (OverlayService.SensorGapFor(100) >= 120 && OverlayService.SensorGapFor(1) >= 120) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CME());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMe(), OldGap(100).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMf());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMG(), OldGap(312).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMg());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMH(), (OldGap(500) == OverlayService.SensorGapFor(500)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMh());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMI(), (OldGap(100) == OverlayService.SensorGapFor(100)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Console.WriteLine();
		OverlayWindow.HudPlacement hudPlacement = new OverlayWindow.HudPlacement(CustomMode: false, CustomSet: false, -1, -1);
		OverlayWindow.HudPlacement p = OverlayWindow.PlacementAfterDrag(hudPlacement, LeftMon.Drop.X, LeftMon.Drop.Y, scaleOnly: false);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMi(), Belief(p), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMj());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMK(), Place(p, LeftMon), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMk());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CML(), Place(hudPlacement, LeftMon), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMM());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMm(), Belief(OverlayWindow.PlacementAfterDrag(hudPlacement, 0, 0, scaleOnly: true)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMn());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMO(), Belief(OverlayWindow.PlacementAfterDrag(OverlayWindow.PlacementAfterDrag(hudPlacement, 0, 0, scaleOnly: true), LeftMon.Drop.X, LeftMon.Drop.Y, scaleOnly: false)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMo());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMP(), Place(OverlayWindow.PlacementAfterDrag(hudPlacement, MainMon.Drop.X, MainMon.Drop.Y, scaleOnly: false), MainMon), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMp());
		string text = PlayDrag(adopt: true, customModeBefore: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMQ(), LeftMon);
		string text2 = PlayDrag(adopt: false, customModeBefore: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMQ(), LeftMon);
		string text3 = PlayDrag(adopt: false, customModeBefore: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMQ(), MainMon);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMq(), text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMr());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMS(), Jumps(text).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMs());
		Console.WriteLine();
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMT(), Where(OldPlacementPoint(customMode: false, LeftMon.Drop.X, LeftMon.Drop.Y, 1, LeftMon.Wa, Hud), LeftMon), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMt());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMU(), text2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMV());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMv(), text3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMw());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMX(), Jumps(text2).ToString(CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + Jumps(text3).ToString(CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + Jumps(text).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMY());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKN(), PlayDrag(adopt: false, customModeBefore: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMQ(), MainMon), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMy());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYE(), (text2 == text) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckw());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMZ(), (PlayDrag(adopt: false, customModeBefore: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMQ(), MainMon) == PlayDrag(adopt: true, customModeBefore: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMQ(), MainMon)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMz());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmA(), Where(OldPlacementPoint(customMode: true, LeftMon.Drop.X, LeftMon.Drop.Y, 1, LeftMon.Wa, Hud), LeftMon), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cma());
		Console.WriteLine();
		AgentSettings s = new AgentSettings();
		FakeHud fakeHud = new FakeHud();
		OverlayService.ApplyHudDrag(s, LeftMon.Drop.X, LeftMon.Drop.Y, fakeHud);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmB(), Saved(s), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmC());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmc(), fakeHud.Told, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmd());
		AgentSettings s2 = new AgentSettings();
		FakeHud fakeHud2 = new FakeHud();
		OverlayService.ApplyHudScale(s2, 1.7f, fakeHud2);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmE(), Scaled(s2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cme(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmF());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmf(), fakeHud2.Told, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmg());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmH(), ScaleOnly(9f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmh());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmI(), ScaleOnly(0.05f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmJ());
		AgentSettings s3 = new AgentSettings();
		OverlayService.ApplyHudDrag(s3, 40, 50, null);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmj(), Saved(s3), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmk());
		Console.WriteLine();
		AgentSettings s4 = new AgentSettings();
		FakeHud fakeHud3 = new FakeHud();
		OldOnHudDragged(s4, LeftMon.Drop.X, LeftMon.Drop.Y, fakeHud3);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmL(), (fakeHud3.Told.Length == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVw() : fakeHud3.Told, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cml());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmM(), Saved(s4), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmN());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYE(), (fakeHud3.Told == fakeHud.Told) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckw());
		AgentSettings s5 = new AgentSettings();
		FakeHud fakeHud4 = new FakeHud();
		OldOnHudScaled(s5, 1.7f, fakeHud4);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmn(), (fakeHud4.Told.Length == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVw() : fakeHud4.Told, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmO());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmo(), (Scaled(s5) == Scaled(s2)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmP());
		Console.WriteLine();
		string value;
		if (_fails != 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmp());
			defaultInterpolatedStringHandler.AppendFormatted(_fails);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmQ();
		}
		Console.WriteLine(value);
		return (_fails != 0) ? 1 : 0;
		static string Gap(int ms)
		{
			return OverlayService.SensorGapFor(ms).ToString(CultureInfo.InvariantCulture);
		}
	}

	private static string Where(Point p, DropCase c)
	{
		if (!(p == c.Drop))
		{
			if (!(p == c.CornerPt))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler.AppendFormatted(p.X);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
				defaultInterpolatedStringHandler.AppendFormatted(p.Y);
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMl();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa();
	}

	private static string Belief(OverlayWindow.HudPlacement p)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 4);
		defaultInterpolatedStringHandler.AppendFormatted(p.CustomMode ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMl());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmq());
		defaultInterpolatedStringHandler.AppendFormatted(p.CustomSet ? 1 : 0);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(p.X);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
		defaultInterpolatedStringHandler.AppendFormatted(p.Y);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private static string Place(OverlayWindow.HudPlacement p, DropCase c)
	{
		return Where(OverlayWindow.PlacementPointFor(p, 1, c.Wa, Hud), c);
	}

	private static Point OldPlacementPoint(bool customMode, int x, int y, int corner, Rectangle wa, Size hud)
	{
		if (customMode && x >= 0 && y >= 0)
		{
			return new Point(Math.Clamp(x, wa.Left, Math.Max(wa.Left, wa.Right - hud.Width)), Math.Clamp(y, wa.Top, Math.Max(wa.Top, wa.Bottom - hud.Height)));
		}
		return new Point((corner == 0 || corner == 2) ? (wa.Right - hud.Width - 16) : (wa.Left + 16), ((uint)corner <= 1u) ? (wa.Top + 16) : (wa.Bottom - hud.Height - 16));
	}

	private static string PlayDrag(bool adopt, bool customModeBefore, string script, DropCase c)
	{
		OverlayWindow.HudPlacement hudPlacement = new OverlayWindow.HudPlacement(customModeBefore, CustomSet: false, -1, -1);
		OverlayWindow.HudPlacement hudPlacement2 = hudPlacement;
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		foreach (char c2 in script)
		{
			if (c2 != 'D')
			{
				if (c2 != 'P')
				{
					if (c2 != 'R')
					{
						continue;
					}
				}
				else
				{
					hudPlacement = hudPlacement2;
				}
				text = text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + (adopt ? Place(hudPlacement, c) : Where(OldPlacementPoint(hudPlacement.CustomMode, hudPlacement.X, hudPlacement.Y, 1, c.Wa, Hud), c));
				continue;
			}
			hudPlacement = hudPlacement with
			{
				X = c.Drop.X,
				Y = c.Drop.Y
			};
			hudPlacement2 = new OverlayWindow.HudPlacement(CustomMode: true, adopt, c.Drop.X, c.Drop.Y);
			if (adopt)
			{
				hudPlacement = OverlayWindow.PlacementAfterDrag(hudPlacement, c.Drop.X, c.Drop.Y, scaleOnly: false);
			}
			text += _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmR();
		}
		return text.Trim();
	}

	private static int Jumps(string seen)
	{
		int num = 0;
		string text = null;
		string[] array = seen.Split(' ', StringSplitOptions.RemoveEmptyEntries);
		foreach (string text2 in array)
		{
			if (text != null && text2 != text)
			{
				num++;
			}
			text = text2;
		}
		return num;
	}

	private static string Saved(AgentSettings s)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 4);
		defaultInterpolatedStringHandler.AppendFormatted(s.OverlayCustomX.ToString(CultureInfo.InvariantCulture));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
		defaultInterpolatedStringHandler.AppendFormatted(s.OverlayCustomY.ToString(CultureInfo.InvariantCulture));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(s.OverlayCustomMode ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMl());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmq());
		defaultInterpolatedStringHandler.AppendFormatted(s.OverlayCustomSet ? 1 : 0);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private static string Scaled(AgentSettings s)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 3);
		defaultInterpolatedStringHandler.AppendFormatted(s.OverlayHudScale.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE(), CultureInfo.InvariantCulture));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(s.OverlayCustomMode ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CMl());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmq());
		defaultInterpolatedStringHandler.AppendFormatted(s.OverlayCustomSet ? 1 : 0);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private static string ScaleOnly(float v)
	{
		AgentSettings agentSettings = new AgentSettings();
		OverlayService.ApplyHudScale(agentSettings, v, null);
		return agentSettings.OverlayHudScale.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE(), CultureInfo.InvariantCulture);
	}

	private static void OldOnHudDragged(AgentSettings s, int x, int y, IHudPlacementSink hud)
	{
		s.OverlayCustomX = x;
		s.OverlayCustomY = y;
		s.OverlayCustomMode = true;
	}

	private static void OldOnHudScaled(AgentSettings s, float scale, IHudPlacementSink hud)
	{
		s.OverlayHudScale = Math.Clamp(scale, 0.6, 2.0);
		s.OverlayCustomMode = true;
	}

	private static int OldGap(int intervalMs)
	{
		return Math.Max(250, (int)((double)intervalMs * 0.8));
	}

	private static int OldFireCount(uint want)
	{
		int num = 0;
		for (uint num2 = 0u; num2 < 16; num2++)
		{
			if (OldFires(want, num2) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLi())
			{
				num++;
			}
		}
		return num;
	}

	private static bool IsMonotonic(string scales)
	{
		return BiggestDrop(scales) <= 0.0001f;
	}

	private static float BiggestDrop(string scales)
	{
		float num = 0f;
		float num2 = -1f;
		string[] array = scales.Split(' ', StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			float num3 = float.Parse(array[i], CultureInfo.InvariantCulture);
			if (num2 >= 0f && num2 - num3 > num)
			{
				num = num2 - num3;
			}
			num2 = num3;
		}
		return num;
	}
}
