using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public static class TuningConflictService
{
	private static readonly (string Process, string Display, bool Blocking)[] Known = new(string, string, bool)[11]
	{
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.daR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOI(), false),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eqs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOs(), true),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eqt(), false),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Equ(), true),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eqv(), true),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eqw(), true),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqX(), true),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eqx(), false),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqY(), false),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOW(), false),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dao(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwd(), false)
	};

	private static readonly (string Process, string Display)[] OemControlCentres = new(string, string)[9]
	{
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eqy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOo()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.daW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqZ()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eqz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERA()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hE()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERb()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERb()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.daV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.daV()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.daU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.daU()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hH())
	};

	private static readonly HashSet<string> AlwaysOnSuites = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOI(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOW(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwd()
	};

	public static IReadOnlyList<string> OemRunning()
	{
		List<string> list = new List<string>();
		(string, string)[] oemControlCentres = OemControlCentres;
		for (int i = 0; i < oemControlCentres.Length; i++)
		{
			var (processName, item) = oemControlCentres[i];
			try
			{
				if (!list.Contains(item) && Process.GetProcessesByName(processName).Length != 0)
				{
					list.Add(item);
				}
			}
			catch
			{
			}
		}
		return list;
	}

	internal static IReadOnlyList<string> RelevantTo(GpuVendor primary, IReadOnlyList<string> running)
	{
		return running.Where((string r) => primary switch
		{
			GpuVendor.Nvidia => r != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOI(), 
			GpuVendor.Amd => r != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOW() && r != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwd(), 
			_ => true, 
		}).ToList();
	}

	public static bool OnlyVendorSuitesRunning()
	{
		IReadOnlyList<string> readOnlyList = Running();
		if (readOnlyList.Count > 0)
		{
			return readOnlyList.All(AlwaysOnSuites.Contains);
		}
		return false;
	}

	public static IReadOnlyList<string> Running()
	{
		List<string> list = new List<string>();
		(string, string, bool)[] known = Known;
		for (int i = 0; i < known.Length; i++)
		{
			var (processName, item, _) = known[i];
			try
			{
				if (Process.GetProcessesByName(processName).Length != 0)
				{
					list.Add(item);
				}
			}
			catch
			{
			}
		}
		return list;
	}

	public static IReadOnlyList<string> BlockingRunning()
	{
		List<string> list = new List<string>();
		(string, string, bool)[] known = Known;
		for (int i = 0; i < known.Length; i++)
		{
			(string, string, bool) tuple = known[i];
			var (processName, item, _) = tuple;
			if (!tuple.Item3)
			{
				continue;
			}
			try
			{
				if (Process.GetProcessesByName(processName).Length != 0)
				{
					list.Add(item);
				}
			}
			catch
			{
			}
		}
		return list;
	}

	public static string ReportLine()
	{
		IReadOnlyList<string> readOnlyList = Running();
		if (readOnlyList.Count != 0)
		{
			return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), readOnlyList) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqQ();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eqq();
	}

	public static string? UserHint()
	{
		IReadOnlyList<string> readOnlyList = Running();
		if (readOnlyList.Count == 0)
		{
			return null;
		}
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFR(), readOnlyList) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqR();
	}

	public static string LogSuffix()
	{
		IReadOnlyList<string> readOnlyList = Running();
		IReadOnlyList<string> readOnlyList2 = OemRunning();
		return ((readOnlyList.Count == 0) ? string.Empty : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eqr() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), readOnlyList))) + ((readOnlyList2.Count == 0) ? string.Empty : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EqS() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), readOnlyList2)));
	}
}
