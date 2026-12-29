using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ONYX.App.Forms.Controls;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Forms;

internal static class TrayMenuPlan
{
	public const string Sep = "sep";

	public const string RgbKey = "rgb";

	public const string SettingsKey = "settings";

	public static TrayConn Conn(bool canEnter, bool accountLoggedIn, bool irFresh, int irFail, bool tgFresh, int tgFail)
	{
		if (!tgFresh)
		{
			return TrayConn.Down;
		}
		return TrayConn.Ok;
	}

	public static (string Text, GcMenuTone Tone) StatusLine(TrayConn c)
	{
		if (c == TrayConn.Ok)
		{
			return (Text: "متصل", Tone: GcMenuTone.Success);
		}
		return (Text: "قطع", Tone: GcMenuTone.Danger);
	}

	public static string? HotkeyHint(uint mod, uint vk)
	{
		if (vk != 0)
		{
			return HotkeyRules.Text(mod, vk).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dep(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
		}
		return null;
	}

	public static string Elapsed(double sec)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(Math.Max(0.0, Math.Floor(sec)));
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (!(timeSpan.TotalHours >= 1.0))
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(timeSpan.Minutes, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwG());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			defaultInterpolatedStringHandler.AppendFormatted(timeSpan.Seconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwG());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted((int)timeSpan.TotalHours);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
		defaultInterpolatedStringHandler.AppendFormatted(timeSpan.Minutes, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwG());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
		defaultInterpolatedStringHandler.AppendFormatted(timeSpan.Seconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwG());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	public static IReadOnlyList<TrayEntry> Build(TrayMenuState st)
	{
		(string Text, GcMenuTone Tone) tuple = StatusLine(st.Conn);
		string item = tuple.Text;
		GcMenuTone item2 = tuple.Tone;
		List<TrayEntry> list = new List<TrayEntry>
		{
			new TrayEntry(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sj(), item, GcMenuIcon.None, null, item2),
			new TrayEntry(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())
		};
		TrayEntry trayEntry = new TrayEntry(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dex(), GcMenuIcon.ShieldCheck);
		if (st.NetRestricted)
		{
			list.Add(trayEntry with
			{
				Tone = GcMenuTone.Warn
			});
			list.Add(new TrayEntry(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		}
		if (st.CanEnter)
		{
			List<TrayEntry> list2 = list;
			list2.Add(st.Rec switch
			{
				RecorderService.RecState.Recording => new TrayEntry(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePa(), GcMenuIcon.Stop, Elapsed(st.RecSec), GcMenuTone.Rec), 
				RecorderService.RecState.Finalizing => new TrayEntry(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePB(), GcMenuIcon.Record, null, GcMenuTone.Normal, null, 0, Enabled: false), 
				_ => new TrayEntry(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOZ(), GcMenuIcon.Record, st.RecHotkey), 
			});
		}
		list.Add(new TrayEntry(RgbKey, UiLang.IsEn ? "RGB Lighting" : "نورپردازی RGB", GcMenuIcon.Lighting, null, GcMenuTone.Normal, st.RgbOn));
		list.Add(new TrayEntry(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePb(), GcMenuIcon.Overlay, null, GcMenuTone.Normal, st.OverlayOn));
		list.Add(new TrayEntry(SettingsKey, "تنظیمات", GcMenuIcon.Settings));
		if (st.CanEnter)
		{
			list.Add(new TrayEntry(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePC(), GcMenuIcon.Folder));
		}
		if (list.Count > 0 && list[list.Count - 1].Key != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SJ())
		{
			list.Add(new TrayEntry(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		}
		list.Add(new TrayEntry(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.So(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeY(), GcMenuIcon.Power, null, GcMenuTone.Danger));
		return list;
	}
}
