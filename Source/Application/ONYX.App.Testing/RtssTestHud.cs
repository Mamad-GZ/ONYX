using System;
using System.Windows.Forms;
using ONYX.App.Models;
using ONYX.App.Services;

namespace ONYX.App.Testing;

internal static class RtssTestHud
{
	public static void NoWinFormsSyncContext()
	{
		WindowsFormsSynchronizationContext.AutoInstall = false;
	}

	public static OverlayWindow Make(int layout, int size = 1, string preset = "def", bool graphLine = true, bool clock = true, bool session = true, int bgOp = 18, int fgOp = 100, bool shadow = true, float uiScale = 1f, bool custom = false)
	{
		AgentSettings s = new AgentSettings
		{
			OverlayShowFps = true,
			OverlayShowFrameTime = true,
			OverlayShowLow1 = true,
			OverlayShowSparkline = true,
			OverlayShowGpuTemp = true,
			OverlayShowGpuLoad = true,
			OverlayShowGpuClock = true,
			OverlayShowGpuPower = true,
			OverlayShowGpuFan = true,
			OverlayShowGpuMemClock = true,
			OverlayShowVram = true,
			OverlayShowGpuHotspot = true,
			OverlayShowCpuTemp = true,
			OverlayShowCpuLoad = true,
			OverlayShowCpuClock = true,
			OverlayShowCpuPower = true,
			OverlayShowRam = true,
			OverlayShowNetDown = true,
			OverlayShowNetUp = true,
			OverlayShowClock = clock,
			OverlayShowSession = session,
			OverlayGraphLine = graphLine,
			OverlayLayoutStyle = layout,
			OverlaySize = size,
			OverlayOpacity = bgOp,
			OverlayContentOpacity = fgOp,
			OverlayPreset = preset,
			OverlayShowGroupNames = true,
			OverlayTempAlarm = false,
			OverlayTextShadow = shadow,
			OverlayCustomMode = custom
		};
		OverlayWindow overlayWindow = new OverlayWindow();
		if (Math.Abs(uiScale - 1f) > 0.001f)
		{
			overlayWindow.SetTestDpiScale(uiScale);
		}
		overlayWindow.ApplyPrefs(s);
		return overlayWindow;
	}

	public static void FeedVarying(OverlayWindow w, double t)
	{
		double num = 140.0 + 60.0 * Math.Sin(t * 0.7);
		float[] array = new float[24];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = (float)(num + 20.0 * Math.Sin(t + (double)i * 0.3));
		}
		w.SetTestClock(DateTime.Today + TimeSpan.FromSeconds(3725.0 + t), TimeSpan.FromSeconds(600.0 + t));
		w.UpdateData(new FpsMonitorService.LiveSample(Math.Round(num), Math.Round(1000.0 / num, 1), Math.Round(num * 0.8), array, Capturing: true), (float)(55.0 + 9.0 * Math.Sin(t * 0.3)), (float)(50.0 + 8.0 * Math.Cos(t * 0.4)), (float)(2400.0 + 300.0 * Math.Sin(t)), (float)(50.0 + 45.0 * Math.Sin(t * 0.6)), 46f, (float)(6000.0 + 3000.0 * Math.Sin(t * 0.8)), (float)(20.0 + 20.0 * Math.Cos(t)), 2518f, (float)(120.0 + 90.0 * Math.Sin(t)), 84f, 5350f, (float)(14.0 + 9.0 * Math.Sin(t * 0.2)), 74f, 1420f, 68f, 32f, 0.912f, (float)(3.0 + 30.0 * Math.Abs(Math.Sin(t * 0.5))), (float)(0.4 + Math.Abs(Math.Sin(t))));
	}

	public static void Feed(OverlayWindow w, int variant, string? note = null)
	{
		bool flag = variant == 0;
		w.SetTestClock(DateTime.Today + (flag ? new TimeSpan(12, 34, 56) : new TimeSpan(21, 43, 7)), flag ? new TimeSpan(1, 23, 45) : new TimeSpan(0, 7, 9));
		float[] array = new float[24];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = (flag ? (120f + (float)(i % 7) * 9f) : (200f - (float)(i % 5) * 13f));
		}
		FpsMonitorService.LiveSample live = ((note == null) ? new FpsMonitorService.LiveSample(flag ? 144 : 97, flag ? 6.9 : 10.3, flag ? 118 : 71, array, Capturing: true) : new FpsMonitorService.LiveSample(null, null, null, Array.Empty<float>(), Capturing: false, note));
		w.UpdateData(live, flag ? 61 : 57, flag ? 54 : 49, flag ? 2610 : 1875, flag ? 78 : 45, flag ? 46 : 33, flag ? 9840 : 7012, flag ? 31 : 12, flag ? 2518 : 1400, flag ? 297 : 180, flag ? 84 : 61, flag ? 5350f : 4200f, flag ? 18.2f : 12.9f, flag ? 74 : 69, flag ? 1420 : 980, flag ? 68 : 60, 32f, flag ? 0.912f : 0.87f, flag ? 24.6f : 3.2f, flag ? 1.2f : 0.4f);
	}
}
