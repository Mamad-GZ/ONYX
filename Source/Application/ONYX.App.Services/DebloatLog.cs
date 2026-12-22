using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public static class DebloatLog
{
	public const string Prefix = "dbl/v1";

	private static string N(double v)
	{
		return v.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui(), CultureInfo.InvariantCulture);
	}

	private static int Mb(long bytes)
	{
		return (int)(bytes >> 20);
	}

	public static string Snap(DebloatSample? s)
	{
		if (s != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIY());
			defaultInterpolatedStringHandler.AppendFormatted(s.Processes);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTH());
			defaultInterpolatedStringHandler.AppendFormatted(Mb(s.RamInUseBytes));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTh());
			defaultInterpolatedStringHandler.AppendFormatted(s.SysProcesses);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTI());
			defaultInterpolatedStringHandler.AppendFormatted(Mb(s.SysRamBytes));
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw();
	}

	public static string Sample(string when, bool on, double upMinutes, DebloatSample s)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(39, 8);
		defaultInterpolatedStringHandler.AppendFormatted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTi());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTJ());
		defaultInterpolatedStringHandler.AppendFormatted(when);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTj());
		defaultInterpolatedStringHandler.AppendFormatted(B(on));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTK());
		defaultInterpolatedStringHandler.AppendFormatted(N(upMinutes));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTk());
		defaultInterpolatedStringHandler.AppendFormatted(s.Processes);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTL());
		defaultInterpolatedStringHandler.AppendFormatted(Mb(s.RamInUseBytes));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTl());
		defaultInterpolatedStringHandler.AppendFormatted(s.SysProcesses);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTM());
		defaultInterpolatedStringHandler.AppendFormatted(Mb(s.SysRamBytes));
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	public static string Pair(DebloatSample? off, DebloatSample? on)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 3);
		defaultInterpolatedStringHandler.AppendFormatted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTi());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTm());
		defaultInterpolatedStringHandler.AppendFormatted(Snap(off));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTj());
		defaultInterpolatedStringHandler.AppendFormatted(Snap(on));
		StringBuilder stringBuilder = new StringBuilder(defaultInterpolatedStringHandler.ToStringAndClear());
		if (off != null && on != null)
		{
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(10, 2, stringBuilder2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTN());
			handler.AppendFormatted(on.Processes - off.Processes);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTn());
			handler.AppendFormatted(Mb(on.RamInUseBytes) - Mb(off.RamInUseBytes));
			StringBuilder stringBuilder3 = stringBuilder2.Append(ref handler);
			StringBuilder.AppendInterpolatedStringHandler handler2 = new StringBuilder.AppendInterpolatedStringHandler(12, 2, stringBuilder3);
			handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTO());
			handler2.AppendFormatted(on.SysProcesses - off.SysProcesses);
			handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTo());
			handler2.AppendFormatted(Mb(on.SysRamBytes) - Mb(off.SysRamBytes));
			stringBuilder3.Append(ref handler2);
		}
		return stringBuilder.ToString();
	}

	public static string Plan(DebloatState st)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(78, 12);
		defaultInterpolatedStringHandler.AppendFormatted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTi());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTP());
		defaultInterpolatedStringHandler.AppendFormatted(B(st.Merge));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTp());
		defaultInterpolatedStringHandler.AppendFormatted(B(st.Services));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTQ());
		defaultInterpolatedStringHandler.AppendFormatted(B(!st.KeepPrinter));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTq());
		defaultInterpolatedStringHandler.AppendFormatted(B(!st.KeepBluetooth));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTR());
		defaultInterpolatedStringHandler.AppendFormatted(B(!st.KeepXbox));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTr());
		defaultInterpolatedStringHandler.AppendFormatted(B(!st.KeepSearch));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTS());
		defaultInterpolatedStringHandler.AppendFormatted(B(!st.KeepPrefetch));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTs());
		defaultInterpolatedStringHandler.AppendFormatted(B(st.Sleep));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTT());
		defaultInterpolatedStringHandler.AppendFormatted(st.SleepApps.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTt());
		defaultInterpolatedStringHandler.AppendFormatted(B(st.Chores));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTU());
		defaultInterpolatedStringHandler.AppendFormatted(st.ThirdParty.Count);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	public static string Apply(bool ok, bool reboot, int svcA, int svcR, int polA, int polR, bool chore, int tpA, int tpR, int startup, long ms, IReadOnlyList<string> failed)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(61, 13);
		defaultInterpolatedStringHandler.AppendFormatted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTi());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTu());
		defaultInterpolatedStringHandler.AppendFormatted(B(ok));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTV());
		defaultInterpolatedStringHandler.AppendFormatted(B(reboot));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTp());
		defaultInterpolatedStringHandler.AppendFormatted(svcA);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(svcR);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTv());
		defaultInterpolatedStringHandler.AppendFormatted(polA);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(polR);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTt());
		defaultInterpolatedStringHandler.AppendFormatted(B(chore));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTU());
		defaultInterpolatedStringHandler.AppendFormatted(tpA);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(tpR);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTW());
		defaultInterpolatedStringHandler.AppendFormatted(startup);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTw());
		defaultInterpolatedStringHandler.AppendFormatted(ms);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTX());
		defaultInterpolatedStringHandler.AppendFormatted((failed.Count == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw() : string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), failed));
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	public static string Restore(string what, bool ok, int left)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 4);
		defaultInterpolatedStringHandler.AppendFormatted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTi());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTx());
		defaultInterpolatedStringHandler.AppendFormatted(what);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eO());
		defaultInterpolatedStringHandler.AppendFormatted(B(ok));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVK());
		defaultInterpolatedStringHandler.AppendFormatted(left);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	public static string Heal(int n, bool ok, int rejected)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 4);
		defaultInterpolatedStringHandler.AppendFormatted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTi());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTY());
		defaultInterpolatedStringHandler.AppendFormatted(n);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eO());
		defaultInterpolatedStringHandler.AppendFormatted(B(ok));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTy());
		defaultInterpolatedStringHandler.AppendFormatted(rejected);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	public static string Reassert(bool ok, bool reboot)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 3);
		defaultInterpolatedStringHandler.AppendFormatted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTi());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTZ());
		defaultInterpolatedStringHandler.AppendFormatted(B(ok));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTV());
		defaultInterpolatedStringHandler.AppendFormatted(B(reboot));
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private static string B(bool b)
	{
		if (!b)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk();
	}

	public static (string Event, Dictionary<string, string> Fields)? Parse(string line)
	{
		if (string.IsNullOrWhiteSpace(line))
		{
			return null;
		}
		int num = line.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTi(), StringComparison.Ordinal);
		if (num < 0)
		{
			return null;
		}
		string text = line;
		int num2 = num + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTi().Length;
		string[] array = text.Substring(num2, text.Length - num2).Split(' ', StringSplitOptions.RemoveEmptyEntries);
		if (array.Length == 0)
		{
			return null;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (string item in array.Skip(1))
		{
			int num3 = item.IndexOf('=');
			if (num3 > 0)
			{
				string key = item.Substring(0, num3);
				text = item;
				num2 = num3 + 1;
				dictionary[key] = text.Substring(num2, text.Length - num2);
			}
		}
		return (array[0], dictionary);
	}
}
