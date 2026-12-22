using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace ONYX.App.Services;

internal static class RtssGameWindow
{
	private delegate bool EnumProc(nint h, nint p);

	private struct Rect
	{
		public int L;

		public int T;

		public int R;

		public int B;
	}

	private struct Pt
	{
		public int X;

		public int Y;
	}

	[DllImport("user32.dll")]
	private static extern bool EnumWindows(EnumProc cb, nint p);

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(nint h, out uint pid);

	[DllImport("user32.dll")]
	private static extern bool IsWindowVisible(nint h);

	[DllImport("user32.dll")]
	private static extern bool GetClientRect(nint h, out Rect r);

	[DllImport("user32.dll")]
	private static extern bool ClientToScreen(nint h, ref Pt p);

	public static Rectangle ClientRectOf(uint pid)
	{
		Rectangle best = Rectangle.Empty;
		try
		{
			EnumWindows(delegate(nint h, nint _)
			{
				GetWindowThreadProcessId(h, out var pid2);
				if (pid2 != pid || !IsWindowVisible(h) || !GetClientRect(h, out var r))
				{
					return true;
				}
				int num = r.R - r.L;
				int num2 = r.B - r.T;
				if (num < 64 || num2 < 64 || (long)num * (long)num2 <= (long)best.Width * (long)best.Height)
				{
					return true;
				}
				Pt p = default(Pt);
				if (!ClientToScreen(h, ref p))
				{
					return true;
				}
				best = new Rectangle(p.X, p.Y, num, num2);
				return true;
			}, IntPtr.Zero);
		}
		catch
		{
		}
		return best;
	}
}
