using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class HudColorPreview
{
	internal static readonly string[] Scenarios = new string[4]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qX(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKI(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzR(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKJ()
	};

	internal static readonly DateTime Clock = new DateTime(2026, 1, 1, 14, 32, 18);

	internal static string NormalizeScenario(string? value)
	{
		if (!Scenarios.Contains<string>(value, StringComparer.Ordinal))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qX();
		}
		return value;
	}

	internal static IReadOnlyDictionary<string, string>? Colors(AgentSettings saved, string preset, IReadOnlyDictionary<string, string>? draft)
	{
		object obj = draft;
		if (obj == null)
		{
			if (saved.OverlayColors == null || !saved.OverlayColors.TryGetValue(preset, out var value))
			{
				return null;
			}
			obj = value;
		}
		return (IReadOnlyDictionary<string, string>)obj;
	}

	internal static string Signature(AgentSettings saved, string preset, string scenario, IReadOnlyDictionary<string, string>? draft, int? previewLayout = null)
	{
		string scenario2 = NormalizeScenario(scenario);
		string code = UiLang.Code;
		int layout = Math.Clamp(previewLayout ?? saved.OverlayLayoutStyle, 0, 2);
		int size = Math.Clamp(saved.OverlaySize, 0, 2);
		bool overlayGraphLine = saved.OverlayGraphLine;
		return JsonSerializer.Serialize(new
		{
			preset = preset,
			scenario = scenario2,
			language = code,
			layout = layout,
			size = size,
			graphLine = overlayGraphLine,
			colors = Colors(saved, preset, draft)?.OrderBy<KeyValuePair<string, string>, string>((KeyValuePair<string, string> p) => p.Key, StringComparer.Ordinal).ToArray()
		});
	}

	internal static AgentSettings Settings(AgentSettings saved, string preset, int? previewLayout = null)
	{
		return new AgentSettings
		{
			UiTheme = saved.UiTheme,
			OverlayPreset = preset,
			OverlayLayoutStyle = Math.Clamp(previewLayout ?? saved.OverlayLayoutStyle, 0, 2),
			OverlaySize = Math.Clamp(saved.OverlaySize, 0, 2),
			OverlayGraphLine = saved.OverlayGraphLine,
			OverlayOpacity = 100,
			OverlayContentOpacity = 100,
			OverlayHudScale = 1.0,
			OverlayCustomMode = false,
			OverlayShowFps = true,
			OverlayShowFrameTime = true,
			OverlayShowLow1 = true,
			OverlayShowSparkline = true,
			OverlayShowGpuTemp = true,
			OverlayShowGpuClock = true,
			OverlayShowGpuLoad = true,
			OverlayShowGpuFan = true,
			OverlayShowVram = true,
			OverlayShowGpuMemClock = true,
			OverlayShowGpuHotspot = true,
			OverlayShowGpuFanRpm = true,
			OverlayShowVramTemp = true,
			OverlayShowGpuPower = true,
			OverlayShowGpuVolt = true,
			OverlayShowCpuTemp = true,
			OverlayShowCpuLoad = true,
			OverlayShowCpuPower = true,
			OverlayShowCpuClock = true,
			OverlayShowRam = true,
			OverlayShowNetDown = true,
			OverlayShowNetUp = true,
			OverlayShowClock = true,
			OverlayShowSession = true,
			OverlayShowGroupNames = true,
			OverlayTempAlarm = false
		};
	}
}
