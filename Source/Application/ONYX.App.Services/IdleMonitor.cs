using System;
using System.Runtime.InteropServices;

namespace ONYX.App.Services;

public static class IdleMonitor
{
	private struct LASTINPUTINFO
	{
		public uint cbSize;

		public uint dwTime;
	}

	[DllImport("user32.dll")]
	private static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);

	public static int? IdleSeconds()
	{
		try
		{
			LASTINPUTINFO lASTINPUTINFO = default(LASTINPUTINFO);
			lASTINPUTINFO.cbSize = (uint)Marshal.SizeOf<LASTINPUTINFO>();
			LASTINPUTINFO plii = lASTINPUTINFO;
			if (!GetLastInputInfo(ref plii))
			{
				return null;
			}
			uint num = (uint)Environment.TickCount - plii.dwTime;
			if (num > 2592000000u)
			{
				return null;
			}
			return (int)(num / 1000);
		}
		catch
		{
			return null;
		}
	}
}
