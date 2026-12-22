using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using ONYX.App.Forms.Controls;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class RecPillSelftest
{
	private static int _fail;

	private const int GWL_EXSTYLE = -20;

	private const int WS_EX_TOPMOST = 8;

	private const int WS_EX_NOACTIVATE = 134217728;

	private static void R(string name, bool ok, string failDetail = "")
	{
		string value;
		if (!ok)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afo());
			defaultInterpolatedStringHandler.AppendFormatted<string>(name, -56);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(failDetail);
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVc() + name;
		}
		Console.WriteLine(value);
		if (!ok)
		{
			_fail++;
		}
	}

	[DllImport("user32.dll")]
	private static extern nint GetActiveWindow();

	[DllImport("user32.dll")]
	private static extern nint GetFocus();

	[DllImport("user32.dll")]
	private static extern bool IsWindowVisible(nint h);

	[DllImport("user32.dll")]
	private static extern int GetWindowLong(nint h, int idx);

	public static int Run()
	{
		RtssTestHud.NoWinFormsSyncContext();
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCF(), !RecIndicatorForm.PillAllowed(3), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCf(), RecIndicatorForm.PillAllowed(2) && RecIndicatorForm.PillAllowed(4) && RecIndicatorForm.PillAllowed(5) && RecIndicatorForm.PillAllowed(-1), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		(int Activated, int Focused, bool ActiveAfter, bool Visible, int ExStyle) tuple = ShowAndWatch(legacy: false);
		int item = tuple.Activated;
		int item2 = tuple.Focused;
		bool item3 = tuple.ActiveAfter;
		bool item4 = tuple.Visible;
		int item5 = tuple.ExStyle;
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCG();
		bool ok = item == 0 && item2 == 0 && !item3;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCg());
		defaultInterpolatedStringHandler.AppendFormatted(item);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCH());
		defaultInterpolatedStringHandler.AppendFormatted(item2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCh());
		defaultInterpolatedStringHandler.AppendFormatted(item3);
		R(name, ok, defaultInterpolatedStringHandler.ToStringAndClear());
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCI();
		bool ok2 = item4 && ((uint)item5 & 8u) != 0 && (item5 & 0x8000000) != 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCi());
		defaultInterpolatedStringHandler.AppendFormatted(item4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCJ());
		defaultInterpolatedStringHandler.AppendFormatted(item5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZC());
		R(name2, ok2, defaultInterpolatedStringHandler.ToStringAndClear());
		var (num, num2, flag, _, _) = ShowAndWatch(legacy: true);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCj(), num > 0 || num2 > 0 || flag, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCK());
		string value;
		if (_fail != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCk());
			defaultInterpolatedStringHandler.AppendFormatted(_fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCL();
		}
		Console.WriteLine(value);
		return (_fail != 0) ? 1 : 0;
	}

	private static (int Activated, int Focused, bool ActiveAfter, bool Visible, int ExStyle) ShowAndWatch(bool legacy)
	{
		using RecIndicatorForm recIndicatorForm = new RecIndicatorForm(delegate
		{
		});
		recIndicatorForm.Location = new Point(-8000, -8000);
		int activated = 0;
		int focused = 0;
		recIndicatorForm.Activated += delegate
		{
			activated++;
		};
		recIndicatorForm.GotFocus += delegate
		{
			focused++;
		};
		if (legacy)
		{
			recIndicatorForm.TopMost = true;
			recIndicatorForm.Show();
		}
		else
		{
			recIndicatorForm.ShowPassive();
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		while (stopwatch.ElapsedMilliseconds < 400)
		{
			Application.DoEvents();
			Thread.Sleep(10);
		}
		bool item = GetActiveWindow() == recIndicatorForm.Handle || GetFocus() == recIndicatorForm.Handle;
		bool item2 = IsWindowVisible(recIndicatorForm.Handle);
		int windowLong = GetWindowLong(recIndicatorForm.Handle, -20);
		recIndicatorForm.Close();
		Application.DoEvents();
		return (Activated: activated, Focused: focused, ActiveAfter: item, Visible: item2, ExStyle: windowLong);
	}
}
