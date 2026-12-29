using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using ONYX.App.Forms;
using ONYX.App.Forms.Controls;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class TrayMenuSelftest
{
	private static int _pass;

	private static int _fail;

	private static void Check(string name, object? got, object? want)
	{
		if (object.Equals(got?.ToString(), want?.ToString()))
		{
			_pass++;
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azy() + name);
			return;
		}
		_fail++;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azZ());
		defaultInterpolatedStringHandler.AppendFormatted(name);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vg());
		defaultInterpolatedStringHandler.AppendFormatted<object>(got);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAa());
		defaultInterpolatedStringHandler.AppendFormatted<object>(want);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	private static TrayMenuState St(bool canEnter = true, bool block = false, RecorderService.RecState? rec = null, double sec = 0.0, bool overlay = true, bool rgb = true)
	{
		return new TrayMenuState(canEnter, canEnter ? TrayConn.Ok : TrayConn.SignedOut, block, rec, sec, overlay, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dda(), rgb);
	}

	private static string Keys(IEnumerable<TrayEntry> es)
	{
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), es.Select((TrayEntry e) => e.Key));
	}

	private static IEnumerable<TrayEntry> All(IEnumerable<TrayEntry> es)
	{
		return es.SelectMany(delegate(TrayEntry e)
		{
			TrayEntry[] first = new TrayEntry[1] { e };
			TrayEntry[] children = e.Children;
			return first.Concat((children != null) ? All(children) : Enumerable.Empty<TrayEntry>());
		});
	}

	public static int Run()
	{
		_pass = 0;
		_fail = 0;
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DdB());
		TrayMenuState[] array = new TrayMenuState[4]
		{
			St(),
			St(canEnter: true, block: true),
			St(canEnter: false),
			St(canEnter: true, block: false, RecorderService.RecState.Recording)
		};
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		for (int i = 0; i < array.Length; i++)
		{
			TrayMenuState st = array[i];
			List<TrayEntry> source = All(TrayMenuPlan.Build(st)).ToList();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(52, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddb());
			defaultInterpolatedStringHandler.AppendFormatted(st.CanEnter);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DdC());
			defaultInterpolatedStringHandler.AppendFormatted(st.NetRestricted);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddc());
			defaultInterpolatedStringHandler.AppendFormatted(st.Rec);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			Check(defaultInterpolatedStringHandler.ToStringAndClear(), source.Any((TrayEntry e) => e.Text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYx())), false);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DdD());
			defaultInterpolatedStringHandler.AppendFormatted(st.CanEnter);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DdC());
			defaultInterpolatedStringHandler.AppendFormatted(st.NetRestricted);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddc());
			defaultInterpolatedStringHandler.AppendFormatted(st.Rec);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			Check(defaultInterpolatedStringHandler.ToStringAndClear(), source.Any((TrayEntry e) => e.Text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeW()), false);
		}
		string got = Keys(TrayMenuPlan.Build(St(canEnter: false)));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddd(), got, "header,sep,rgb,overlay,settings,sep,exit");
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dde(), TrayMenuPlan.Build(St()).Count((TrayEntry e) => e.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SL()), 0);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DdF(), TrayMenuPlan.Build(St(canEnter: true, block: false, null, 0.0, overlay: false)).Single((TrayEntry e) => e.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sl()).Switch, false);
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DdG());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddg(), Keys(TrayMenuPlan.Build(St())), "header,sep,rec,rgb,overlay,settings,folder,sep,exit");
		Check("tray/rgb-switch-on", TrayMenuPlan.Build(St(rgb: true)).Single((TrayEntry e) => e.Key == TrayMenuPlan.RgbKey).Switch, true);
		Check("tray/rgb-switch-off", TrayMenuPlan.Build(St(rgb: false)).Single((TrayEntry e) => e.Key == TrayMenuPlan.RgbKey).Switch, false);
		Check("tray/settings-is-plain-item", TrayMenuPlan.Build(St()).Single((TrayEntry e) => e.Key == TrayMenuPlan.SettingsKey).Switch, null);
		Check("tray/settings-gear-icon", TrayMenuPlan.Build(St()).Single((TrayEntry e) => e.Key == TrayMenuPlan.SettingsKey).Icon, GcMenuIcon.Settings);
		IReadOnlyList<TrayEntry> readOnlyList = TrayMenuPlan.Build(St(canEnter: true, block: true));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddh(), Keys(readOnlyList.Take(4)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DdI());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddi(), readOnlyList[2].Tone, GcMenuTone.Warn);
		array = new TrayMenuState[3]
		{
			St(),
			St(canEnter: true, block: true),
			St(canEnter: false)
		};
		foreach (TrayMenuState st2 in array)
		{
			Check("tray/no-submenu", TrayMenuPlan.Build(st2).Any((TrayEntry e) => e.Children != null), false);
		}
		TrayEntry trayEntry = TrayMenuPlan.Build(St()).Last();
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DdK();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(trayEntry.Key);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(trayEntry.Tone);
		Check(name, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddk());
		TrayEntry trayEntry2 = TrayMenuPlan.Build(St()).Single((TrayEntry e) => e.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sm());
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DdL();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
		defaultInterpolatedStringHandler.AppendFormatted(trayEntry2.Text);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		defaultInterpolatedStringHandler.AppendFormatted(trayEntry2.Hint);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		defaultInterpolatedStringHandler.AppendFormatted(trayEntry2.Icon);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		defaultInterpolatedStringHandler.AppendFormatted(trayEntry2.Enabled);
		Check(name2, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddl());
		TrayEntry trayEntry3 = TrayMenuPlan.Build(St(canEnter: true, block: false, RecorderService.RecState.Recording, 125.9)).Single((TrayEntry e) => e.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sm());
		string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DdM();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
		defaultInterpolatedStringHandler.AppendFormatted(trayEntry3.Text);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		defaultInterpolatedStringHandler.AppendFormatted(trayEntry3.Hint);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		defaultInterpolatedStringHandler.AppendFormatted(trayEntry3.Icon);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		defaultInterpolatedStringHandler.AppendFormatted(trayEntry3.Tone);
		Check(name3, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddm());
		TrayEntry trayEntry4 = TrayMenuPlan.Build(St(canEnter: true, block: false, RecorderService.RecState.Finalizing)).Single((TrayEntry e) => e.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sm());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DdN(), trayEntry4.Enabled, false);
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DdO());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddo(), TrayMenuPlan.Conn(canEnter: false, accountLoggedIn: true, irFresh: true, 0, tgFresh: true, 0), TrayConn.Ok);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DdP(), TrayMenuPlan.Conn(canEnter: true, accountLoggedIn: true, irFresh: true, 0, tgFresh: false, 9), TrayConn.Down);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddp(), TrayMenuPlan.Conn(canEnter: true, accountLoggedIn: true, irFresh: false, 3, tgFresh: true, 0), TrayConn.Ok);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DdQ(), TrayMenuPlan.Conn(canEnter: true, accountLoggedIn: true, irFresh: false, 4, tgFresh: true, 0), TrayConn.Ok);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddq(), TrayMenuPlan.Conn(canEnter: true, accountLoggedIn: false, irFresh: false, 9, tgFresh: true, 0), TrayConn.Ok);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DdR(), TrayMenuPlan.Conn(canEnter: true, accountLoggedIn: false, irFresh: true, 0, tgFresh: false, 4), TrayConn.Down);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddr(), TrayMenuPlan.StatusLine(TrayConn.Ok), ("متصل", GcMenuTone.Success));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dds(), TrayMenuPlan.StatusLine(TrayConn.SignedOut).Text, "قطع");
		Check("tray/signed-out-never-returned", TrayMenuPlan.Conn(canEnter: false, accountLoggedIn: false, irFresh: false, 9, tgFresh: false, 9), TrayConn.Down);
		Check("tray/diagnostics-removed", TrayMenuPlan.Build(St()).Any((TrayEntry e) => e.Children != null), false);
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddt());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dda(), TrayMenuPlan.HotkeyHint(1u, 71u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dda());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DdU(), TrayMenuPlan.HotkeyHint(6u, 82u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DdU());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddu(), TrayMenuPlan.HotkeyHint(1u, 0u) == null, true);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DdV(), TrayMenuPlan.Elapsed(59.99), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddv());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DdW(), TrayMenuPlan.Elapsed(3725.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddw());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DdX(), TrayMenuPlan.Elapsed(-3.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddx());
		Check("tray/palette-light-surface", GcMenu.TrayPalette("light", true).Surface, Color.FromArgb(255, 255, 255));
		Check("tray/palette-light-hover", GcMenu.TrayPalette("light", true).Hover, Color.FromArgb(230, 233, 240));
		Check("tray/palette-dark-surface", GcMenu.TrayPalette("dark", false).Surface, Color.FromArgb(18, 18, 22));
		Check("tray/palette-dark-hover", GcMenu.TrayPalette("dark", false).Hover, Color.FromArgb(27, 27, 33));
		Check("tray/palette-dark-accent", GcMenu.TrayPalette("dark", false).Violet, Color.FromArgb(103, 52, 255));
		Check("tray/palette-rog-surface", GcMenu.TrayPalette("rog", false).Surface, Color.FromArgb(17, 17, 20));
		Check("tray/palette-rog-hover", GcMenu.TrayPalette("rog", false).Hover, Color.FromArgb(23, 23, 27));
		Check("tray/palette-rog-accent", GcMenu.TrayPalette("rog", false).Violet, Color.FromArgb(255, 40, 40));
		Check("tray/palette-aorus-surface", GcMenu.TrayPalette("aorus", false).Surface, Color.FromArgb(18, 17, 16));
		Check("tray/palette-aorus-hover", GcMenu.TrayPalette("aorus", false).Hover, Color.FromArgb(28, 24, 20));
		Check("tray/palette-aorus-accent", GcMenu.TrayPalette("aorus", false).Violet, Color.FromArgb(255, 100, 0));
		Check("tray/palette-msi-surface", GcMenu.TrayPalette("msi", false).Surface, Color.FromArgb(17, 20, 25));
		Check("tray/palette-msi-hover", GcMenu.TrayPalette("msi", false).Hover, Color.FromArgb(23, 26, 32));
		Check("tray/palette-msi-accent", GcMenu.TrayPalette("msi", false).Violet, Color.FromArgb(196, 207, 223));
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DdY());
		defaultInterpolatedStringHandler.AppendFormatted(_pass);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddy());
		defaultInterpolatedStringHandler.AppendFormatted(_fail);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPf());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		return (_fail != 0) ? 1 : 0;
	}

	public static int Shot(string[] args)
	{
		string text = ((args.Length > 1) ? args[1] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DdZ());
		if (Has(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rN()))
		{
			UiLang.Set(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rN());
		}
		GcMenu.P = GcMenu.TrayPalette(null, Has(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SI()));
		TrayMenuState st = new TrayMenuState(!Has(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddz()), (!Has(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddz())) ? TrayConn.Ok : TrayConn.SignedOut, Has(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEA()), Has(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sm()) ? RecorderService.RecState.Recording : RecorderService.RecState.Idle, 134.0, OverlayOn: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dda(), RgbOn: true);
		Application.EnableVisualStyles();
		Icon appIcon = AppIconProvider.Load();
		ContextMenuStrip contextMenuStrip = GcMenu.Create();
		foreach (TrayEntry item in TrayMenuPlan.Build(st))
		{
			contextMenuStrip.Items.Add(OnyxAppContext.TrayItem(item, delegate
			{
			}, appIcon));
		}
		ToolStripMenuItem toolStripMenuItem = contextMenuStrip.Items.OfType<ToolStripMenuItem>().FirstOrDefault((ToolStripMenuItem i) => i.HasDropDownItems);
		if (Has(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEa()))
		{
			contextMenuStrip.Items.OfType<ToolStripMenuItem>().FirstOrDefault((ToolStripMenuItem i) => i.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SQ())?.Select();
		}
		using (Bitmap bitmap = Render(contextMenuStrip))
		{
			using Bitmap bitmap2 = ((Has(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEB()) && toolStripMenuItem != null) ? Render((ToolStripDropDownMenu)toolStripMenuItem.DropDown) : null);
			int num = 4;
			int width = bitmap.Width + ((bitmap2 != null) ? (bitmap2.Width + num) : 0) + 32;
			int num2 = Math.Max(bitmap.Height, bitmap2?.Height ?? 0) + 32;
			using (Bitmap bitmap3 = new Bitmap(width, num2))
			{
				using (Graphics graphics = Graphics.FromImage(bitmap3))
				{
					graphics.Clear(Has(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SI()) ? Color.FromArgb(214, 220, 236) : Color.FromArgb(34, 30, 52));
					int x = 16 + ((bitmap2 != null) ? (bitmap2.Width + num) : 0);
					graphics.DrawImage(bitmap, x, num2 - 16 - bitmap.Height);
					if (bitmap2 != null)
					{
						graphics.DrawImage(bitmap2, 16, num2 - 16 - bitmap.Height + Math.Max(0, bitmap.Height - bitmap2.Height - 60));
					}
				}
				bitmap3.Save(text, ImageFormat.Png);
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEb());
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEC());
			defaultInterpolatedStringHandler.AppendFormatted(bitmap.Width);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
			defaultInterpolatedStringHandler.AppendFormatted(bitmap.Height);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEc());
			string value;
			if (bitmap2 != null)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler2.AppendFormatted(bitmap2.Width);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
				defaultInterpolatedStringHandler2.AppendFormatted(bitmap2.Height);
				value = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			else
			{
				value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw();
			}
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DED());
			defaultInterpolatedStringHandler.AppendFormatted(contextMenuStrip.Items.Count);
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			contextMenuStrip.Dispose();
			return 0;
		}
		bool Has(string f)
		{
			return args.Skip(2).Contains(f);
		}
	}

	private static Bitmap Render(ToolStripDropDownMenu m)
	{
		m.CreateControl();
		_ = m.Handle;
		GcMenu.Style(m, GcMenu.Scale(m));
		m.PerformLayout();
		Size size = (m.Size = m.GetPreferredSize(Size.Empty));
		Size size2 = size;
		m.PerformLayout();
		Bitmap bitmap = new Bitmap(size2.Width, size2.Height);
		m.DrawToBitmap(bitmap, new Rectangle(Point.Empty, size2));
		if (Environment.GetEnvironmentVariable(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEd()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk())
		{
			foreach (ToolStripItem item in m.Items)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 5);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
				defaultInterpolatedStringHandler.AppendFormatted<string>(item.Name, -14);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEE());
				defaultInterpolatedStringHandler.AppendFormatted(item.Bounds);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEe());
				defaultInterpolatedStringHandler.AppendFormatted(item.GetPreferredSize(Size.Empty));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEC());
				defaultInterpolatedStringHandler.AppendFormatted(m.Size);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEF());
				defaultInterpolatedStringHandler.AppendFormatted(m.Padding);
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		return bitmap;
	}
}
