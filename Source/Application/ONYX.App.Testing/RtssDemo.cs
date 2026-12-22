using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class RtssDemo
{
	public static int Run(string[] args)
	{
		LogService.DivertToSelftestFile = true;
		double num = double.Parse(args[1], CultureInfo.InvariantCulture);
		string[] gameExes = args[2].Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		int layout = 2;
		int size = 1;
		int corner = 1;
		int bgOp = 18;
		string preset = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU();
		float uiScale = 1f;
		bool flag = false;
		string text = null;
		for (int i = 3; i < args.Length - 1; i++)
		{
			string text2 = args[i];
			if (text2 == null)
			{
				continue;
			}
			switch (text2.Length)
			{
			case 8:
				switch (text2[2])
				{
				case 'l':
					if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajj())
					{
						layout = int.Parse(args[i + 1], CultureInfo.InvariantCulture);
					}
					break;
				case 'c':
					if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHu())
					{
						corner = int.Parse(args[i + 1], CultureInfo.InvariantCulture);
					}
					break;
				case 'p':
					if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajO())
					{
						preset = args[i + 1];
					}
					break;
				}
				break;
			case 6:
				switch (text2[2])
				{
				case 's':
					if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajK())
					{
						size = int.Parse(args[i + 1], CultureInfo.InvariantCulture);
					}
					break;
				case 'b':
					if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHV())
					{
						flag = args[i + 1] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk();
					}
					break;
				}
				break;
			case 4:
				if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajQ())
				{
					bgOp = int.Parse(args[i + 1], CultureInfo.InvariantCulture);
				}
				break;
			case 7:
				if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHv())
				{
					uiScale = float.Parse(args[i + 1], CultureInfo.InvariantCulture);
				}
				break;
			case 5:
				if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHW())
				{
					text = args[i + 1];
				}
				break;
			}
		}
		using OverlayWindow overlayWindow = RtssTestHud.Make(layout, size, preset, !flag, clock: true, session: true, bgOp, 100, shadow: true, uiScale);
		using RtssHudBridge rtssHudBridge = new RtssHudBridge(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHx());
		long tickCount = Environment.TickCount64;
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		int num2 = 0;
		List<float> list = new List<float>();
		Random random = new Random(7);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		while ((double)(Environment.TickCount64 - tickCount) < num * 1000.0)
		{
			double num3 = (double)(Environment.TickCount64 - tickCount) / 1000.0;
			double num4 = 142.0 + 97.0 * Math.Sin(num3 * 0.9) + (double)random.Next(-4, 5);
			list.Add((float)num4);
			if (list.Count > 24)
			{
				list.RemoveAt(0);
			}
			overlayWindow.SetTestClock(DateTime.Now, TimeSpan.FromSeconds(3725.0 + num3));
			overlayWindow.UpdateData(new FpsMonitorService.LiveSample(Math.Round(num4), Math.Round(1000.0 / num4, 1), Math.Round(num4 * 0.7), list.ToArray(), Capturing: true), (float)(64.0 + 8.0 * Math.Sin(num3 * 0.3)), (float)(52.0 + 6.0 * Math.Cos(num3 * 0.4)), (float)(2600.0 + 40.0 * Math.Sin(num3)), (float)(80.0 + 15.0 * Math.Sin(num3 * 0.7)), 46f, 9840f, (float)(30.0 + 10.0 * Math.Cos(num3)), 2518f, (float)(290.0 + 20.0 * Math.Sin(num3)), 84f, 5350f, 18.2f, 74f, 1420f, 68f, 32f, 0.912f, (float)(24.0 + 20.0 * Math.Sin(num3 * 0.5)), 1.2f);
			bool value = rtssHudBridge.Tick(new RtssHudBridge.Input(Enabled: true, Show: true, (IReadOnlyCollection<string>)(object)gameExes, corner, Custom: false, Point.Empty), overlayWindow);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 5);
			defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.State);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHY());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHy());
			defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.HookedExe);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHZ());
			defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.AtlasBuilds);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHz());
			defaultInterpolatedStringHandler.AppendFormatted(rtssHudBridge.LastText?.Length ?? 0);
			string text4 = defaultInterpolatedStringHandler.ToStringAndClear();
			if (text4 != text3)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
				defaultInterpolatedStringHandler.AppendFormatted(num3, 6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSO());
				defaultInterpolatedStringHandler.AppendFormatted(text4);
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
				text3 = text4;
			}
			num2++;
			Thread.Sleep(500);
		}
		if (text != null)
		{
			RtssAtlas atlas = rtssHudBridge.Atlas;
			if (atlas != null)
			{
				string lastText = rtssHudBridge.LastText;
				if (lastText != null)
				{
					using Bitmap bitmap = RtssEmulator.Render(atlas.Image, lastText, rtssHudBridge.Zoom, Point.Empty, new Size(1920, 1080));
					bitmap.Save(text, ImageFormat.Png);
					Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chA() + text);
				}
			}
		}
		rtssHudBridge.Stop();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cha());
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chB());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		return 0;
	}
}
