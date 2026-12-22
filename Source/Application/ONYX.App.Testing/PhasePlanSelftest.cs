using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ONYX.App.Engine;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class PhasePlanSelftest
{
	private static AmdRun.PhasePlan.Regime R(bool stockOk = true, bool clockOk = true, bool volt = true, bool power = true, bool floorOpen = true, bool uvAccepted = false, bool dead = false, bool bought = false, bool? cc = null, bool stockLimited = false)
	{
		return new AmdRun.PhasePlan.Regime(stockOk, clockOk, volt, power, floorOpen, uvAccepted, dead, bought, cc, stockLimited);
	}

	internal static string Plan(AmdRun.PhasePlan.Regime r)
	{
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), AmdRun.PhasePlan.Uv(r) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNS() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr(), AmdRun.PhasePlan.PairedEarly(r) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNs() : (AmdRun.PhasePlan.Paired(r) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr()), AmdRun.PhasePlan.MaxCool(r) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr(), AmdRun.PhasePlan.ClockCool(r) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnS() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr(), AmdRun.PhasePlan.PowerCool(r) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnt() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr());
	}

	internal static int Run()
	{
		int pass = 0;
		int fail = 0;
		(string, AmdRun.PhasePlan.Regime, string)[] array = new(string, AmdRun.PhasePlan.Regime, string)[15]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNT(), R(stockOk: true, clockOk: true, volt: true, power: true, floorOpen: true, uvAccepted: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNt()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNU(), R(stockOk: true, clockOk: true, volt: true, power: true, floorOpen: true, uvAccepted: true, dead: false, bought: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNu()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNV(), R(stockOk: true, clockOk: true, volt: true, power: true, floorOpen: true, uvAccepted: false, dead: false, bought: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNv()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNW(), R(stockOk: true, clockOk: true, volt: true, power: true, floorOpen: true, uvAccepted: false, dead: true, bought: false, true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNw()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNX(), R(stockOk: true, clockOk: true, volt: true, power: true, floorOpen: true, uvAccepted: false, dead: true, bought: false, false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNx()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNY(), R(stockOk: true, clockOk: true, volt: true, power: true, floorOpen: true, uvAccepted: false, dead: true, bought: true, true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNy()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNZ(), R(stockOk: true, clockOk: true, volt: true, power: false, floorOpen: true, uvAccepted: true, dead: false, bought: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNz()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CnA(), R(stockOk: true, clockOk: true, volt: true, power: true, floorOpen: false, uvAccepted: true, dead: false, bought: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNz()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cna(), R(stockOk: false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CnB()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cnb(), R(stockOk: true, clockOk: false, volt: true, power: true, floorOpen: true, uvAccepted: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CnC()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cnc(), R(stockOk: true, clockOk: false, volt: true, power: true, floorOpen: true, uvAccepted: false, dead: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CnC()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CnD(), R(stockOk: true, clockOk: false, volt: true, power: true, floorOpen: true, uvAccepted: false, dead: false, bought: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cnd()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CnE(), R(stockOk: true, clockOk: true, volt: true, power: true, floorOpen: true, uvAccepted: true, dead: false, bought: false, null, stockLimited: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNt()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cne(), R(stockOk: true, clockOk: true, volt: true, power: true, floorOpen: true, uvAccepted: true, dead: false, bought: true, null, stockLimited: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CnF()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cnf(), R(stockOk: true, clockOk: true, volt: true, power: true, floorOpen: true, uvAccepted: false, dead: true, bought: false, false, stockLimited: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNy())
		};
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CnG());
		(string, AmdRun.PhasePlan.Regime, string)[] array2 = array;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, AmdRun.PhasePlan.Regime, string) tuple = array2[i];
			string item = tuple.Item1;
			AmdRun.PhasePlan.Regime item2 = tuple.Item2;
			string item3 = tuple.Item3;
			string text3 = Plan(item2);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler.AppendFormatted<string>(text3, -44);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cng());
			defaultInterpolatedStringHandler.AppendFormatted(item);
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CnH() + item;
			bool flag2 = text3 == item3;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cnh());
			defaultInterpolatedStringHandler.AppendFormatted(text3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDy());
			defaultInterpolatedStringHandler.AppendFormatted(item3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
			Chk(text4, flag2, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		List<AmdRun.PhasePlan.Regime> all = new List<AmdRun.PhasePlan.Regime>();
		bool[] array3 = new bool[2] { false, true };
		bool?[] array4 = new bool?[3] { null, false, true };
		int num = 0;
		bool[] array5 = array3;
		foreach (bool stockOk in array5)
		{
			bool[] array6 = array3;
			foreach (bool clockOk in array6)
			{
				bool[] array7 = array3;
				foreach (bool hasVoltLever in array7)
				{
					bool[] array8 = array3;
					foreach (bool hasPowerLever in array8)
					{
						bool[] array9 = array3;
						foreach (bool powerFloorOpen in array9)
						{
							bool[] array10 = array3;
							foreach (bool uvAccepted in array10)
							{
								bool[] array11 = array3;
								foreach (bool leverDead in array11)
								{
									bool[] array12 = array3;
									foreach (bool boughtClock in array12)
									{
										bool?[] array13 = array4;
										foreach (bool? clockCoolAccepted in array13)
										{
											bool[] array14 = array3;
											foreach (bool stockLimited in array14)
											{
												num++;
												AmdRun.PhasePlan.Regime regime = new AmdRun.PhasePlan.Regime(stockOk, clockOk, hasVoltLever, hasPowerLever, powerFloorOpen, uvAccepted, leverDead, boughtClock, clockCoolAccepted, stockLimited);
												if (Reachable(regime))
												{
													all.Add(regime);
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CnI();
		bool flag3 = all.Count > 20 && all.Count < num;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 2);
		defaultInterpolatedStringHandler.AppendFormatted(all.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aez());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		Chk(text5, flag3, defaultInterpolatedStringHandler.ToStringAndClear());
		Inv(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cni(), (AmdRun.PhasePlan.Regime r) => AmdRun.PhasePlan.MaxCool(r) && AmdRun.PhasePlan.ClockCool(r), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CnJ());
		Inv(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cnj(), (AmdRun.PhasePlan.Regime r) => AmdRun.PhasePlan.Paired(r) && r.StockLimited, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CnK());
		Inv(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cnk(), (AmdRun.PhasePlan.Regime r) => r.StockLimited && ((AmdRun.PhasePlan.MaxCool(r) && !AmdRun.PhasePlan.MaxCool(r with
		{
			StockLimited = false
		})) || (AmdRun.PhasePlan.ClockCool(r) && !AmdRun.PhasePlan.ClockCool(r with
		{
			StockLimited = false
		})) || (AmdRun.PhasePlan.PowerCool(r) && !AmdRun.PhasePlan.PowerCool(r with
		{
			StockLimited = false
		})) || (AmdRun.PhasePlan.Uv(r) && !AmdRun.PhasePlan.Uv(r with
		{
			StockLimited = false
		}))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CnL());
		Inv(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cnl(), (AmdRun.PhasePlan.Regime r) => AmdRun.PhasePlan.Paired(r) && r.ClockCoolAccepted.GetValueOrDefault(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CnM());
		Inv(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cnm(), (AmdRun.PhasePlan.Regime r) => AmdRun.PhasePlan.PairedEarly(r) && !AmdRun.PhasePlan.Paired(r), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CnN());
		Inv(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cnn(), (AmdRun.PhasePlan.Regime r) => r.UvAccepted && !r.BoughtClock && (AmdRun.PhasePlan.Paired(r) || AmdRun.PhasePlan.PowerCool(r) || AmdRun.PhasePlan.ClockCool(r)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CnO());
		Inv(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cno(), (AmdRun.PhasePlan.Regime r) => r.BoughtClock && r.HasPowerLever && r.PowerFloorOpen && r.StockOk && !AmdRun.PhasePlan.PowerCool(r), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CnP());
		Inv(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cnp(), (AmdRun.PhasePlan.Regime r) => !r.StockOk && (AmdRun.PhasePlan.Uv(r) || AmdRun.PhasePlan.MaxCool(r) || AmdRun.PhasePlan.ClockCool(r) || AmdRun.PhasePlan.Paired(r) || AmdRun.PhasePlan.PowerCool(r)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CnQ());
		Inv(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cnq(), (AmdRun.PhasePlan.Regime r) => AmdRun.PhasePlan.ClockCool(r) && !r.LeverDead, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CnR());
		Inv(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cnr(), (AmdRun.PhasePlan.Regime r) => !r.ClockOk && (AmdRun.PhasePlan.MaxCool(r) || AmdRun.PhasePlan.ClockCool(r) || AmdRun.PhasePlan.Paired(r)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CnS());
		Inv(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cns(), (AmdRun.PhasePlan.Regime r) => AmdRun.PhasePlan.Paired(r) && !r.HasVoltLever, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CnT());
		Inv(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cnt(), (AmdRun.PhasePlan.Regime r) => AmdRun.PhasePlan.PowerCool(r) && (!r.HasPowerLever || !r.PowerFloorOpen), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CnU());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
		defaultInterpolatedStringHandler.AppendFormatted(all.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cnu());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendFormatted(array.Length);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CnV());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		string value;
		if (fail != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cnv());
			defaultInterpolatedStringHandler.AppendFormatted(fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJV());
			defaultInterpolatedStringHandler.AppendFormatted(pass);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJv());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CnW());
			defaultInterpolatedStringHandler.AppendFormatted(pass);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJw());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		Console.WriteLine(value);
		return (fail != 0) ? 1 : 0;
		void Chk(string text2, bool flag, string detail)
		{
			if (flag)
			{
				pass++;
			}
			else
			{
				fail++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + detail);
			}
		}
		int Count(Func<AmdRun.PhasePlan.Regime, bool> bad)
		{
			return all.Count(bad);
		}
		void Inv(string text2, Func<AmdRun.PhasePlan.Regime, bool> violated, string why)
		{
			int num7 = Count(violated);
			string text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cnw() + text2;
			bool flag4 = num7 == 0;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(33, 2);
			defaultInterpolatedStringHandler2.AppendFormatted(num7);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CnX());
			defaultInterpolatedStringHandler2.AppendFormatted(why);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cnx());
			Chk(text6, flag4, defaultInterpolatedStringHandler2.ToStringAndClear() + ((num7 > 0) ? all.First(violated).ToString() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr()));
		}
		static bool Reachable(AmdRun.PhasePlan.Regime r)
		{
			if (r.UvAccepted && (!r.StockOk || !r.HasVoltLever))
			{
				return false;
			}
			if (r.BoughtClock && (!r.StockOk || !r.HasVoltLever))
			{
				return false;
			}
			if (r.LeverDead && (!r.StockOk || !r.HasVoltLever))
			{
				return false;
			}
			if (r.LeverDead && r.UvAccepted)
			{
				return false;
			}
			if (r.ClockCoolAccepted.HasValue && (!r.LeverDead || !r.ClockOk || !r.StockOk || r.UvAccepted))
			{
				return false;
			}
			return true;
		}
	}
}
