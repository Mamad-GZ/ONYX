using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using ONYX.App.Models;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class EditionHudSelftest
{
	private static int _checks;

	private static int _fails;

	private static void Check(string name, bool pass)
	{
		_checks++;
		if (!pass)
		{
			_fails++;
		}
		Console.WriteLine((pass ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcK() + name);
	}

	internal static int Run()
	{
		RtssTestHud.NoWinFormsSyncContext();
		_checks = (_fails = 0);
		Themes();
		Palette();
		Logos();
		Render();
		PatternAtlas();
		RtssRendering();
		ColorEditor();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(39, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bck());
		defaultInterpolatedStringHandler.AppendFormatted(_checks);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcL());
		defaultInterpolatedStringHandler.AppendFormatted(_fails);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcl());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		return (_fails != 0) ? 1 : 0;
	}

	private static void Themes()
	{
		string[] array = new string[5]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HE(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SI(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHo(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHP(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.La()
		};
		foreach (string text in array)
		{
			string text2 = text;
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcM() + text, UiThemes.Normalize(text) == text2);
			AgentSettings agentSettings = new AgentSettings
			{
				UiTheme = text,
				OverlayPreset = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU()
			};
			AgentSettings agentSettings2 = JsonSerializer.Deserialize<AgentSettings>(JsonSerializer.Serialize(agentSettings));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcm() + text, agentSettings2?.UiTheme == text);
			UiThemes.Select(agentSettings, text);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcN() + text, agentSettings.OverlayPreset == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU());
			agentSettings.OverlayPreset = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcn();
			UiThemes.Select(agentSettings, text);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcO() + text, agentSettings.OverlayPreset == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcn());
			agentSettings.OverlayPreset = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHP();
			UiThemes.Select(agentSettings, text);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bco() + text, agentSettings.OverlayPreset == (UiThemes.IsEdition(text2) ? text2 : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU()));
		}
		array = new string[4]
		{
			null,
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcP(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP()
		};
		foreach (string text3 in array)
		{
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcp() + (text3 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke()), UiThemes.Normalize(text3) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HE());
		}
		AgentSettings agentSettings3 = new AgentSettings
		{
			UiTheme = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xa(),
			OverlayPreset = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHo()
		};
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcQ(), UiThemes.Sanitize(agentSettings3) && agentSettings3.UiTheme == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HE() && agentSettings3.OverlayPreset == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU());
		agentSettings3.UiTheme = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.La();
		agentSettings3.OverlayPreset = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHo();
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcq(), UiThemes.Sanitize(agentSettings3) && agentSettings3.UiTheme == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.La() && agentSettings3.OverlayPreset == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcR(), !UiThemes.Sanitize(agentSettings3));
	}

	private static void Palette()
	{
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcr(), HudPalette.Presets.Count == 12 && HudPalette.WebList.Length == 12);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcS(), HudPalette.Presets.All((HudPreset hudPreset) => (object)hudPreset.Edition == null && !hudPreset.UnitInk.HasValue && !hudPreset.RuleInk.HasValue && !hudPreset.TrackInk.HasValue && !hudPreset.FrameInk.HasValue));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcs(), string.Join(',', HudPalette.EditionPresets.Select((HudPreset hudPreset) => hudPreset.Id)) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcT());
		foreach (HudPreset p in HudPalette.EditionPresets)
		{
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bct() + p.Id, (object)HudPalette.For(p.Id) == p && (object)HudPalette.ForEdition(p.Id, p.Id) == p);
			string[] array = new string[5]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HE(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SI(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHo(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHP(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.La()
			};
			foreach (string text in array)
			{
				string text2 = text;
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcU() + p.Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + text, HudPalette.ForEdition(p.Id, text).Id == ((p.Id == text2) ? p.Id : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU()));
				using JsonDocument jsonDocument = JsonDocument.Parse(JsonSerializer.Serialize(HudPalette.WebListForEdition(text)));
				string[] array2 = jsonDocument.RootElement.EnumerateArray().Select(delegate(JsonElement x)
				{
					JsonElement jsonElement = x;
					return jsonElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kd()).GetString();
				}).ToArray();
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcu() + p.Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + text, array2.Length == 13 && array2.Take(12).SequenceEqual(HudPalette.Presets.Select((HudPreset x) => x.Id)) && array2[^1] == (UiThemes.IsEdition(text2) ? text2 : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa()));
			}
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcV() + p.Id, new Color[9]
			{
				p.FpsGood,
				p.Label,
				p.Value,
				p.Dim,
				p.UnitInk.Value,
				p.Gpu,
				p.Cpu,
				p.Mem,
				p.Net
			}.All((Color c) => Contrast(c, p.Bg) >= 4.5));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcv() + p.Id, new Color[5] { p.FpsGood, p.Gpu, p.Cpu, p.Mem, p.Net }.All((Color c) => c.ToArgb() != HudPalette.Alarm.ToArgb()));
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcW(), HudPalette.For(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcP()).Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU() && HudPalette.ForEdition(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BII(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHo()).Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU());
	}

	private static double Contrast(Color a, Color b)
	{
		double val = Lum(a);
		double val2 = Lum(b);
		return (Math.Max(val, val2) + 0.05) / (Math.Min(val, val2) + 0.05);
		static double Linear(byte v)
		{
			double num = (double)(int)v / 255.0;
			if (!(num <= 0.04045))
			{
				return Math.Pow((num + 0.055) / 1.055, 2.4);
			}
			return num / 12.92;
		}
		static double Lum(Color c)
		{
			return 0.2126 * Linear(c.R) + 0.7152 * Linear(c.G) + 0.0722 * Linear(c.B);
		}
	}

	private static void ColorEditor()
	{
		string id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa();
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcw();
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcx();
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcy();
		string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcz();
		string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDa();
		string text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcy();
		string[] array = HudPalette.ColorRoles;
		AgentSettings agentSettings = Prefs(id);
		agentSettings.UiTheme = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HE();
		agentSettings.OverlayColors = new Dictionary<string, Dictionary<string, string>>
		{
			[id] = new Dictionary<string, string>
			{
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDC()] = text,
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDc()] = text2,
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SN()] = text5
			},
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHo()] = new Dictionary<string, string> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDD()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HG() }
		};
		AgentSettings agentSettings2 = JsonSerializer.Deserialize<AgentSettings>(JsonSerializer.Serialize(agentSettings));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDd(), agentSettings2.OverlayColors[id][_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDC()] == text && agentSettings2.OverlayColors[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHo()][_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDD()] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HG());
		HudPreset hudPreset = HudPalette.Resolve(agentSettings2);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDE(), hudPreset.GroupValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe()) == ColorTranslator.FromHtml(text) && hudPreset.GroupValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDF()) == hudPreset.GroupValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe()) && hudPreset.GroupValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf()) == ColorTranslator.FromHtml(text2) && hudPreset.FpsGood == ColorTranslator.FromHtml(text5) && hudPreset.Value == HudPalette.For(id).Value);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDG(), (object)HudPalette.Resolve(new AgentSettings
		{
			OverlayPreset = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU()
		}) == HudPalette.Default && HudPalette.Default.FpsGood == Color.FromArgb(255, 31, 191, 156));
		string[] colorPresetIds = HudPalette.ColorPresetIds;
		Dictionary<string, string> colors2;
		foreach (string text7 in colorPresetIds)
		{
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDg() + text7, HudPalette.ColorDefaults(text7).Keys.SequenceEqual(HudPalette.ColorRoles));
			string[] colorRoles = HudPalette.ColorRoles;
			foreach (string text8 in colorRoles)
			{
				using JsonDocument jsonDocument = JsonDocument.Parse(JsonSerializer.Serialize(new Dictionary<string, string> { [text8] = ((text7 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDH() : HudPalette.ColorPalette(text7)[0]) }));
				bool flag = true;
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDI() + text7 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + text8, HudPalette.TryReadColors(text7, jsonDocument.RootElement, out var colors) == flag && (!flag || (colors.Count == 1 && colors[text8] == ((text7 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDi() : HudPalette.ColorPalette(text7)[0]))));
			}
			using JsonDocument jsonDocument2 = JsonDocument.Parse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDJ());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDj() + text7, !HudPalette.TryReadColors(text7, jsonDocument2.RootElement, out colors2));
			using JsonDocument jsonDocument3 = JsonDocument.Parse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDK());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDk() + text7, !HudPalette.TryReadColors(text7, jsonDocument3.RootElement, out colors2));
		}
		string text9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHo();
		using (JsonDocument jsonDocument4 = JsonDocument.Parse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDL()))
		{
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDl(), !HudPalette.TryReadColors(text9, jsonDocument4.RootElement, out colors2));
		}
		using (JsonDocument jsonDocument5 = JsonDocument.Parse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDM()))
		{
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDm(), !HudPalette.TryReadColors(id, jsonDocument5.RootElement, out colors2));
		}
		agentSettings2.OverlayColors[text9] = new Dictionary<string, string>
		{
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SN()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcw(),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDD()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDN()
		};
		agentSettings2.OverlayColors[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP()] = new Dictionary<string, string> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SN()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HG() };
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDn(), HudPalette.SanitizeColors(agentSettings2) && !agentSettings2.OverlayColors.ContainsKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP()) && !agentSettings2.OverlayColors[text9].ContainsKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SN()) && agentSettings2.OverlayColors[text9][_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDD()] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDN() && !HudPalette.SanitizeColors(agentSettings2));
		using (OverlayWindow overlayWindow = Window(VisiblePrefs()))
		{
			ActualData(overlayWindow);
			overlayWindow.ApplyPrefs(VisiblePrefs());
			using Bitmap bitmap = overlayWindow.RenderForTest();
			using JsonDocument jsonDocument6 = JsonDocument.Parse(JsonSerializer.Serialize(overlayWindow.RenderColorPreview(id)));
			JsonElement rootElement = jsonDocument6.RootElement;
			int width = rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDO()).GetInt32();
			int height = rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDo()).GetInt32();
			JsonElement[] parts = rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDP()).EnumerateArray().ToArray();
			colorPresetIds = array.Where((string role) => parts.Any((JsonElement p) => p.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDS()).GetString() == role)).ToArray();
			foreach (string text10 in colorPresetIds)
			{
				AgentSettings agentSettings3 = VisiblePrefs();
				agentSettings3.OverlayColors[id] = new Dictionary<string, string> { [text10] = text6 };
				using OverlayWindow overlayWindow2 = Window(agentSettings3);
				ActualData(overlayWindow2);
				overlayWindow2.ApplyPrefs(agentSettings3);
				using Bitmap bitmap2 = overlayWindow2.RenderForTest();
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDp() + text10, bitmap.Size == bitmap2.Size && Difference(bitmap, bitmap2, new Rectangle(Point.Empty, bitmap.Size)) > 0.001);
			}
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDQ(), rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oc()).GetString().StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDq(), StringComparison.Ordinal) && width == bitmap.Width && height == bitmap.Height);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDR(), array.Except(new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDr(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy()
			}).All((string role) => parts.Any((JsonElement p) => p.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDS()).GetString() == role)) && parts[0].GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDS()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDs());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDT(), parts.All((JsonElement p) => p.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua()).GetDouble() >= 0.0 && p.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byL()).GetDouble() >= 0.0 && p.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua()).GetDouble() + p.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDO()).GetDouble() <= (double)width + 0.01 && p.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byL()).GetDouble() + p.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDo()).GetDouble() <= (double)height + 0.01));
			HashSet<string> hashSet = new HashSet<string>();
			AgentSettings agentSettings4 = new AgentSettings
			{
				UiTheme = agentSettings.UiTheme,
				OverlayPreset = id,
				OverlayShowRam = false,
				OverlayShowGpuTemp = false,
				OverlayShowCpuTemp = false,
				OverlayShowClock = false,
				OverlayShowSparkline = false,
				OverlayShowFps = false
			};
			string text11 = JsonSerializer.Serialize(agentSettings4);
			for (int k = 0; k < 3; k++)
			{
				colorPresetIds = HudColorPreview.Scenarios;
				foreach (string text12 in colorPresetIds)
				{
					string text13 = JsonSerializer.Serialize(OverlayWindow.RenderStaticColorPreview(agentSettings4, id, null, text12, k));
					Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDt() + k + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + text12, text13 == JsonSerializer.Serialize(OverlayWindow.RenderStaticColorPreview(agentSettings4, id, null, text12, k)));
					using JsonDocument jsonDocument7 = JsonDocument.Parse(text13);
					foreach (string item in jsonDocument7.RootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDP()).EnumerateArray().Select(delegate(JsonElement p)
					{
						JsonElement jsonElement = p;
						return jsonElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDS()).GetString();
					})
						.Where(((IEnumerable<string>)array).Contains<string>)
						.Distinct())
					{
						if (hashSet.Add(item))
						{
							string value = ((HudPalette.ColorDefaults(id)[item] == text6) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HG() : text6);
							using JsonDocument jsonDocument8 = JsonDocument.Parse(JsonSerializer.Serialize(OverlayWindow.RenderStaticColorPreview(agentSettings4, id, new Dictionary<string, string> { [item] = value }, text12, k)));
							Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDU() + item, jsonDocument7.RootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oc()).GetString() != jsonDocument8.RootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oc()).GetString());
						}
					}
				}
			}
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDu(), array.All(hashSet.Contains));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDV(), JsonSerializer.Serialize(agentSettings4) == text11);
			foreach (HudPreset editionPreset in HudPalette.EditionPresets)
			{
				for (int l = 0; l < 3; l++)
				{
					AgentSettings agentSettings5 = VisiblePrefs(l);
					agentSettings5.OverlayPreset = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU();
					using OverlayWindow overlayWindow3 = Window(agentSettings5);
					ActualData(overlayWindow3);
					overlayWindow3.ApplyPrefs(agentSettings5);
					using Bitmap bitmap4 = overlayWindow3.RenderForTest();
					overlayWindow3.ApplyColorPalette(editionPreset);
					using Bitmap bitmap3 = overlayWindow3.RenderForTest();
					int num = ((l == 2) ? 33 : 0);
					int num2 = ((l != 2) ? 25 : 0);
					Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDv() + editionPreset.Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + l, bitmap3.Width == bitmap4.Width + num && bitmap3.Height == bitmap4.Height + num2);
					using JsonDocument jsonDocument9 = JsonDocument.Parse(JsonSerializer.Serialize(overlayWindow3.RenderColorPreview(editionPreset.Id, 4f)));
					Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDW() + editionPreset.Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + l, jsonDocument9.RootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDO()).GetInt32() == bitmap3.Width && jsonDocument9.RootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDo()).GetInt32() == bitmap3.Height);
					Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDw() + editionPreset.Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + l, agentSettings5.OverlayPreset == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU());
				}
			}
			int[] array2 = new int[3] { 0, 1, 2 };
			for (int m = 0; m < array2.Length; m++)
			{
				int layout4 = array2[m];
				AgentSettings agentSettings6 = VisiblePrefs(layout4);
				agentSettings6.OverlayColors[id] = new Dictionary<string, string>
				{
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDC()] = text,
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDc()] = text2,
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDX()] = text3,
					[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDx()] = text4
				};
				using OverlayWindow overlayWindow4 = Window(agentSettings6);
				ActualData(overlayWindow4);
				overlayWindow4.ApplyPrefs(agentSettings6);
				RtssCapture capture = new RtssCapture(1, shadow: false);
				try
				{
					using (overlayWindow4.RenderRtss(capture))
					{
						Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDY() + layout4, new string[4] { text, text2, text3, text4 }.All((string hex) => capture.Glyphs.Any(delegate((RtssGlyph G, Color C, int X, int Y) g)
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 3);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fH());
							defaultInterpolatedStringHandler.AppendFormatted(g.C.R, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER());
							defaultInterpolatedStringHandler.AppendFormatted(g.C.G, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER());
							defaultInterpolatedStringHandler.AppendFormatted(g.C.B, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER());
							return defaultInterpolatedStringHandler.ToStringAndClear() == hex;
						})));
					}
				}
				finally
				{
					if (capture != null)
					{
						((IDisposable)capture).Dispose();
					}
				}
			}
			array2 = new int[3] { 0, 1, 2 };
			for (int n = 0; n < array2.Length; n++)
			{
				int num3 = array2[n];
				float[] array3 = new float[2] { 30f, 75f };
				foreach (float num4 in array3)
				{
					AgentSettings agentSettings7 = VisiblePrefs(num3);
					agentSettings7.OverlayColors[id] = new Dictionary<string, string> { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SN()] = text5 };
					using OverlayWindow overlayWindow5 = Window(agentSettings7);
					overlayWindow5.UpdateData(new FpsMonitorService.LiveSample(num4, 1000.0 / (double)num4, num4 - 3f, Array.Empty<float>(), Capturing: true), 61f, 54f);
					overlayWindow5.ApplyPrefs(agentSettings7);
					using RtssCapture rtssCapture = new RtssCapture(1, shadow: false);
					using (overlayWindow5.RenderRtss(rtssCapture))
					{
						Color overrideInk = ColorTranslator.FromHtml(text5);
						Color semanticInk = ((num4 >= 60f) ? HudPalette.FpsMid : HudPalette.FpsLow);
						Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDy() + num3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + (int)num4, rtssCapture.Glyphs.Any(((RtssGlyph G, Color C, int X, int Y) g) => g.C == overrideInk) && !rtssCapture.Glyphs.Any(((RtssGlyph G, Color C, int X, int Y) g) => g.C == semanticInk));
						AgentSettings agentSettings8 = Prefs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU(), num3);
						using OverlayWindow overlayWindow6 = Window(agentSettings8);
						overlayWindow6.UpdateData(new FpsMonitorService.LiveSample(num4, 1000.0 / (double)num4, num4 - 3f, Array.Empty<float>(), Capturing: true), 61f, 54f);
						overlayWindow6.ApplyPrefs(agentSettings8);
						using RtssCapture rtssCapture2 = new RtssCapture(1, shadow: false);
						using (overlayWindow6.RenderRtss(rtssCapture2))
						{
							Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDZ() + num3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + (int)num4, rtssCapture2.Glyphs.Any(((RtssGlyph G, Color C, int X, int Y) g) => g.C == semanticInk) && !rtssCapture2.Glyphs.Any(((RtssGlyph G, Color C, int X, int Y) g) => g.C == overrideInk));
						}
					}
				}
			}
			AgentSettings agentSettings9 = VisiblePrefs();
			agentSettings9.OverlayTempAlarm = true;
			agentSettings9.OverlayColors[id] = new Dictionary<string, string>
			{
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDC()] = text,
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji()] = text6
			};
			using OverlayWindow overlayWindow7 = Window(agentSettings9, hot: true);
			using RtssCapture rtssCapture3 = new RtssCapture(1, shadow: false);
			using (overlayWindow7.RenderRtss(rtssCapture3))
			{
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDz(), rtssCapture3.Glyphs.Any(((RtssGlyph G, Color C, int X, int Y) g) => g.C == HudPalette.Alarm));
				using Bitmap bitmap7 = HudEdition.Logo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdA()).Clone(new Rectangle(0, 0, 24, 24), PixelFormat.Format32bppArgb);
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bda(), bitmap7.GetPixel(12, 7).A > 0 && bitmap7.GetPixel(6, 16).A > 0 && bitmap7.GetPixel(18, 16).A > 0 && bitmap7.GetPixel(0, 0).A == 0 && bitmap7.GetPixel(12, 7).R >= 250);
			}
		}
		static void ActualData(OverlayWindow w)
		{
			FpsMonitorService.LiveSample live = new FpsMonitorService.LiveSample(144.0, 6.9, 118.0, new float[6] { 136f, 140f, 144f, 138f, 141f, 144f }, Capturing: true);
			float? gpuTemp = 61f;
			float? cpuTemp = 54f;
			float? gpuClock = 2610f;
			float? gpuLoad = 78f;
			float? cpuLoad = 31f;
			float? ram = 18.2f;
			float? ramTotalGb = 32f;
			float? netDownMbps = 24.6f;
			float? netUpMbps = 1.2f;
			w.UpdateData(live, gpuTemp, cpuTemp, gpuClock, gpuLoad, null, null, cpuLoad, null, null, null, null, ram, null, null, null, ramTotalGb, null, netDownMbps, netUpMbps);
		}
		AgentSettings VisiblePrefs(int layout3 = 0)
		{
			AgentSettings agentSettings10 = Prefs(id, layout3);
			agentSettings10.UiTheme = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HE();
			agentSettings10.OverlayShowSparkline = true;
			agentSettings10.OverlayShowClock = true;
			agentSettings10.OverlayShowSession = true;
			agentSettings10.OverlayShowGpuClock = true;
			agentSettings10.OverlayShowCpuLoad = true;
			agentSettings10.OverlayShowNetDown = true;
			agentSettings10.OverlayShowNetUp = true;
			return agentSettings10;
		}
	}

	private static void Logos()
	{
		foreach (string item in (from f in HudPalette.EditionPresets.Where((HudPreset p) => !p.Edition.FullColor).SelectMany((HudPreset p) => new string[2]
			{
				p.Edition.LogoFile,
				p.Edition.WordmarkFile
			})
			where f != null
			select f).Distinct())
		{
			Bitmap bitmap3 = HudEdition.Logo(item);
			int num = 0;
			int num2 = 0;
			for (int k = 0; k < bitmap3.Height; k++)
			{
				for (int l = 0; l < bitmap3.Width; l++)
				{
					Color pixel = bitmap3.GetPixel(l, k);
					if (pixel.A == 0)
					{
						num++;
					}
					else if (pixel.R >= 250 && pixel.G >= 250 && pixel.B >= 250)
					{
						num2++;
					}
				}
			}
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdD() + item, num > 0 && num2 > 100);
		}
	}

	private static AgentSettings Prefs(string id, int layout = 0, int size = 1, int bg = 100, int fg = 100, bool alarm = false)
	{
		return new AgentSettings
		{
			UiTheme = ((id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HE() : id),
			OverlayPreset = id,
			OverlayLayoutStyle = layout,
			OverlaySize = size,
			OverlayOpacity = bg,
			OverlayContentOpacity = fg,
			OverlayShowFps = true,
			OverlayShowFrameTime = true,
			OverlayShowLow1 = true,
			OverlayShowGpuTemp = true,
			OverlayShowGpuLoad = true,
			OverlayShowCpuTemp = true,
			OverlayShowRam = true,
			OverlayShowSparkline = false,
			OverlayShowClock = false,
			OverlayShowSession = false,
			OverlayTempAlarm = alarm
		};
	}

	private static OverlayWindow Window(AgentSettings prefs, bool hot = false, float load = 78f)
	{
		OverlayWindow overlayWindow = new OverlayWindow();
		overlayWindow.SetTestDpiScale(1f);
		overlayWindow.SetTestClock(new DateTime(2026, 10, 8, 21, 47, 0), TimeSpan.FromMinutes(84.0));
		Data(overlayWindow, hot, load);
		overlayWindow.ApplyPrefs(prefs);
		return overlayWindow;
	}

	private static void Data(OverlayWindow w, bool hot, float load)
	{
		FpsMonitorService.LiveSample live = new FpsMonitorService.LiveSample(144.0, 6.9, 118.0, Array.Empty<float>(), Capturing: true);
		float? gpuTemp = (hot ? 88 : 61);
		float? cpuTemp = (hot ? 93 : 54);
		w.UpdateData(gpuLoad: load, cpuLoad: 31f, ram: 18.2f, ramTotalGb: 32f, live: live, gpuTemp: gpuTemp, cpuTemp: cpuTemp);
	}

	private static int Visible(Bitmap b)
	{
		int num = 0;
		for (int i = 0; i < b.Height; i++)
		{
			for (int j = 0; j < b.Width; j++)
			{
				if (b.GetPixel(j, i).A > 0)
				{
					num++;
				}
			}
		}
		return num;
	}

	private static void Render()
	{
		foreach (string item in HudPalette.EditionPresets.Select((HudPreset p) => p.Id))
		{
			for (int i = 0; i < 3; i++)
			{
				for (int j = 0; j < 3; j++)
				{
					string text = item + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + i + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + j;
					using OverlayWindow overlayWindow = Window(Prefs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU(), i, j));
					using OverlayWindow overlayWindow2 = Window(Prefs(item, i, j));
					using Bitmap bitmap2 = overlayWindow.RenderForTest();
					using Bitmap bitmap = overlayWindow2.RenderForTest();
					int dx = ((i == 2) ? 33 : 0);
					int dy = ((i != 2) ? 25 : 0);
					Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdd() + text, bitmap.Width == bitmap2.Width + dx && bitmap.Height == bitmap2.Height + dy);
					using RtssCapture rtssCapture = new RtssCapture(1, shadow: false);
					using RtssCapture rtssCapture2 = new RtssCapture(1, shadow: false);
					using (overlayWindow.RenderRtss(rtssCapture))
					{
						using (overlayWindow2.RenderRtss(rtssCapture2))
						{
							IEnumerable<(char, int, int)> second = rtssCapture2.Glyphs.Select(((RtssGlyph G, Color C, int X, int Y) g) => (Ch: g.G.Ch, g.X - dx, g.Y - dy));
							Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdE() + text, rtssCapture.Glyphs.Select(((RtssGlyph G, Color C, int X, int Y) g) => (Ch: g.G.Ch, X: g.X, Y: g.Y)).SequenceEqual<(char, int, int)>(second));
							Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bde() + text, bitmap.GetPixel(bitmap.Width - 1, 0).A == 0 && bitmap.GetPixel(0, bitmap.Height - 1).A == 0);
						}
					}
				}
			}
		}
		foreach (string item2 in HudPalette.EditionPresets.Select((HudPreset p) => p.Id))
		{
			using OverlayWindow overlayWindow3 = Window(Prefs(item2, 0, 1, 0, 0));
			using Bitmap b = overlayWindow3.RenderForTest();
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdF() + item2, Visible(b) == 0);
			using OverlayWindow overlayWindow4 = Window(Prefs(item2, 0, 1, 100, 0));
			using Bitmap bitmap5 = overlayWindow4.RenderForTest();
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdf() + item2, bitmap5.GetPixel(60, 40).A == byte.MaxValue);
			using OverlayWindow overlayWindow5 = Window(Prefs(item2, 0, 1, 0));
			using Bitmap bitmap6 = overlayWindow5.RenderForTest();
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdG() + item2, Visible(bitmap6) > 100 && bitmap6.GetPixel(60, 40).A == 0);
			using OverlayWindow overlayWindow6 = Window(Prefs(item2), hot: true);
			using OverlayWindow overlayWindow7 = Window(Prefs(item2, 0, 1, 100, 100, alarm: true), hot: true);
			using RtssCapture rtssCapture3 = new RtssCapture(1, shadow: false);
			using RtssCapture rtssCapture4 = new RtssCapture(1, shadow: false);
			using (overlayWindow6.RenderRtss(rtssCapture3))
			{
				using (overlayWindow7.RenderRtss(rtssCapture4))
				{
					Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdg() + item2, !rtssCapture3.Glyphs.Any(((RtssGlyph G, Color C, int X, int Y) x) => x.C.ToArgb() == HudPalette.Alarm.ToArgb()) && rtssCapture4.Glyphs.Any(((RtssGlyph G, Color C, int X, int Y) x) => x.C.ToArgb() == HudPalette.Alarm.ToArgb()));
				}
			}
		}
	}

	private static void PatternAtlas()
	{
		foreach (string item in from p in HudPalette.EditionPresets
			where p.Edition.MeterStep > 0
			select p.Id)
		{
			using OverlayWindow overlayWindow = Window(Prefs(item));
			using RtssCapture rtssCapture = new RtssCapture(1, shadow: false);
			using Bitmap bitmap = overlayWindow.RenderRtss(rtssCapture);
			Data(overlayWindow, hot: false, 42f);
			using RtssCapture rtssCapture2 = new RtssCapture(1, shadow: false);
			using Bitmap bmp = overlayWindow.RenderRtss(rtssCapture2);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdH() + item, rtssCapture.Meters.Count > 0);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdh() + item, rtssCapture.Meters.Select(((string K, Color C, int X, int Y, int W, int H) m) => m.K).SequenceEqual(rtssCapture2.Meters.Select(((string K, Color C, int X, int Y, int W, int H) m) => m.K)));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdI() + item, !rtssCapture.Meters.Select(((string K, Color C, int X, int Y, int W, int H) m) => m.W).SequenceEqual(rtssCapture2.Meters.Select(((string K, Color C, int X, int Y, int W, int H) m) => m.W)));
			RtssNeeds needs = RtssAtlas.Needed(rtssCapture, 1);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdi() + item, rtssCapture.Meters.All(((string K, Color C, int X, int Y, int W, int H) m) => needs.UsedDecos.Contains(m.K)));
			using RtssAtlas a = RtssAtlas.Build(bitmap, RtssAtlas.HashOf(bitmap), needs, rtssCapture.FontFor, 1, rtssCapture.DecoFor);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdJ() + item, RtssAtlas.HashOf(bitmap) == RtssAtlas.HashOf(bmp) && RtssAtlas.Needed(rtssCapture2, 1).CoveredBy(a));
		}
		foreach (string item2 in from p in HudPalette.EditionPresets
			where p.Edition.MeterStep == 0
			select p.Id)
		{
			using OverlayWindow overlayWindow2 = Window(Prefs(item2));
			using RtssCapture rtssCapture3 = new RtssCapture(1, shadow: false);
			using (overlayWindow2.RenderRtss(rtssCapture3))
			{
				Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdj() + item2, rtssCapture3.Meters.Count == 0 && rtssCapture3.Pieces.Count > 0);
			}
		}
	}

	private static double Difference(Bitmap a, Bitmap b, Rectangle region)
	{
		Rectangle rectangle = Rectangle.Intersect(region, new Rectangle(Point.Empty, a.Size));
		double num = 0.0;
		for (int i = rectangle.Top; i < rectangle.Bottom; i++)
		{
			for (int j = rectangle.Left; j < rectangle.Right; j++)
			{
				Color pixel = a.GetPixel(j, i);
				Color pixel2 = b.GetPixel(j, i);
				num += (double)Math.Max(Math.Abs(Flat(pixel.R, pixel.A) - Flat(pixel2.R, pixel2.A)), Math.Max(Math.Abs(Flat(pixel.G, pixel.A) - Flat(pixel2.G, pixel2.A)), Math.Abs(Flat(pixel.B, pixel.A) - Flat(pixel2.B, pixel2.A))));
			}
		}
		return num / (double)Math.Max(1, rectangle.Width * rectangle.Height);
		static int Flat(byte channel, byte alpha)
		{
			return (int)Math.Round((double)(channel * alpha) / 255.0 + 22.0 * (1.0 - (double)(int)alpha / 255.0));
		}
	}

	private static void RtssRendering()
	{
		foreach (string item in HudPalette.EditionPresets.Select((HudPreset p) => p.Id))
		{
			for (int i = 0; i < 3; i++)
			{
				int[] array = new int[2] { 1, 2 };
				for (int j = 0; j < array.Length; j++)
				{
					int zoom = array[j];
					string text = item + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + i + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdK() + zoom;
					using OverlayWindow overlayWindow = Window(Prefs(item, i, 1, 88, 75));
					using RtssCapture rtssCapture = new RtssCapture(zoom, shadow: false);
					using Bitmap bitmap = overlayWindow.RenderRtss(rtssCapture);
					using RtssAtlas rtssAtlas = RtssAtlas.Build(bitmap, RtssAtlas.HashOf(bitmap), RtssAtlas.Needed(rtssCapture, zoom), rtssCapture.FontFor, zoom, rtssCapture.DecoFor);
					string text2 = RtssHudComposer.Compose(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdk(), rtssAtlas, rtssCapture, Point.Empty, Point.Empty, zoom, overlayWindow.RtssFgAlpha);
					Bitmap emulated = RtssEmulator.Render(rtssAtlas.Image, text2, zoom, Point.Empty, bitmap.Size);
					try
					{
						Bitmap direct = overlayWindow.RenderForTest();
						try
						{
							double num = Difference(direct, emulated, new Rectangle(Point.Empty, direct.Size));
							Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdL() + text, num <= 2.2);
							if (num > 2.2)
							{
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 1);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdl());
								defaultInterpolatedStringHandler.AppendFormatted(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
								Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
							}
							if (rtssCapture.Meters.Count <= 0)
							{
								continue;
							}
							Rectangle[] source = rtssCapture.Meters.Select(((string K, Color C, int X, int Y, int W, int H) m) => new Rectangle(m.X, m.Y, m.W, m.H)).ToArray();
							double num2 = source.Average((Rectangle r) => Difference(direct, emulated, r));
							Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdM() + text, num2 <= 16.0);
							if (num2 > 16.0)
							{
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(27, 1);
								defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdm());
								defaultInterpolatedStringHandler2.AppendFormatted(num2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
								Console.WriteLine(defaultInterpolatedStringHandler2.ToStringAndClear());
							}
							rtssCapture.Meters.Clear();
							string text3 = RtssHudComposer.Compose(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdk(), rtssAtlas, rtssCapture, Point.Empty, Point.Empty, zoom, overlayWindow.RtssFgAlpha);
							Bitmap missing = RtssEmulator.Render(rtssAtlas.Image, text3, zoom, Point.Empty, bitmap.Size);
							try
							{
								Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdN() + text, source.Average((Rectangle r) => Difference(direct, missing, r)) > 16.0);
							}
							finally
							{
								if (missing != null)
								{
									((IDisposable)missing).Dispose();
								}
							}
						}
						finally
						{
							if (direct != null)
							{
								((IDisposable)direct).Dispose();
							}
						}
					}
					finally
					{
						if (emulated != null)
						{
							((IDisposable)emulated).Dispose();
						}
					}
				}
			}
		}
	}
}
