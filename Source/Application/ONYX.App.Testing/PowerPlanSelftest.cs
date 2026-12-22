using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class PowerPlanSelftest
{
	private sealed class Fake : PowerPlanAccess.INative
	{
		internal static readonly Guid Plan = new Guid(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUe());

		internal int Calls;

		internal int Writes;

		internal int Activations;

		internal uint GetCode;

		internal uint ReadAcCode;

		internal uint WriteCode;

		internal uint ActivateCode;

		internal bool Throw;

		internal Guid Activated;

		internal Guid Subgroup;

		internal Guid Setting;

		internal (Guid, bool, uint) LastWrite;

		private void Touch()
		{
			Calls++;
			if (Throw)
			{
				throw new DllNotFoundException();
			}
		}

		public uint GetActive(out Guid scheme)
		{
			Touch();
			scheme = Plan;
			return GetCode;
		}

		public uint SetActive(Guid scheme)
		{
			Touch();
			Activations++;
			Activated = scheme;
			return ActivateCode;
		}

		public uint Read(Guid scheme, Guid subgroup, Guid setting, bool ac, out uint value)
		{
			Touch();
			value = (ac ? 1u : 2u);
			if (!ac)
			{
				return 0u;
			}
			return ReadAcCode;
		}

		public uint Write(Guid scheme, Guid subgroup, Guid setting, bool ac, uint value)
		{
			Touch();
			Writes++;
			Subgroup = subgroup;
			Setting = setting;
			LastWrite = (scheme, ac, value);
			return WriteCode;
		}
	}

	internal static int Run()
	{
		int failures = 0;
		Fake native = new Fake();
		List<string> list = new List<string>();
		bool expired = false;
		PowerPlanAccess powerPlanAccess = new PowerPlanAccess((string _) => expired, list.Add, native);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAR(), powerPlanAccess.GetActive() == Fake.Plan);
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAr();
		(int?, int?) tuple = powerPlanAccess.ReadAspm();
		Check(text2, tuple.Item1.GetValueOrDefault() == 1 && tuple.Item2.GetValueOrDefault() == 2);
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAS();
		int num;
		if (powerPlanAccess.WriteAspm(ac: true, 0))
		{
			(Guid, bool, uint) lastWrite = native.LastWrite;
			Guid plan = Fake.Plan;
			num = ((lastWrite.Item1 == plan && lastWrite.Item2 && lastWrite.Item3 == 0) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		Check(text3, (byte)num != 0);
		string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAs();
		int num2;
		if (powerPlanAccess.WriteAspm(ac: false, 2))
		{
			(Guid, bool, uint) lastWrite2 = native.LastWrite;
			Guid plan2 = Fake.Plan;
			num2 = ((lastWrite2.Item1 == plan2 && !lastWrite2.Item2 && lastWrite2.Item3 == 2) ? 1 : 0);
		}
		else
		{
			num2 = 0;
		}
		Check(text4, (byte)num2 != 0);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAT(), native.Subgroup == PowerPlanAccess.PcieSubgroup && native.Setting == PowerPlanAccess.AspmSetting);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAt(), powerPlanAccess.SetActive() && native.Activated == Fake.Plan);
		Guid guid = new Guid(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAU());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAu(), powerPlanAccess.SetActive(guid) && native.Activated == guid);
		int calls = native.Calls;
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAV(), !powerPlanAccess.WriteAspm(ac: true, -1) && native.Calls == calls);
		native.ReadAcCode = 5u;
		string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAv();
		tuple = powerPlanAccess.ReadAspm();
		Check(text5, !tuple.Item1.HasValue && tuple.Item2.GetValueOrDefault() == 2);
		native.WriteCode = 5u;
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAW(), !powerPlanAccess.WriteAspm(ac: true, 0) && list.Any((string x) => x.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCL())));
		native.ActivateCode = 2u;
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAw(), !powerPlanAccess.SetActive(guid));
		native.GetCode = 5u;
		calls = native.Writes;
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAX(), !powerPlanAccess.WriteAspm(ac: true, 0) && native.Writes == calls);
		int activations = native.Activations;
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAx(), !powerPlanAccess.SetActive() && native.Activations == activations);
		native.Throw = true;
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAY(), !powerPlanAccess.GetActive().HasValue && !powerPlanAccess.SetActive(guid));
		native.Throw = false;
		expired = true;
		calls = native.Calls;
		string text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAy();
		int num3;
		if (!powerPlanAccess.GetActive().HasValue)
		{
			tuple = powerPlanAccess.ReadAspm();
			if (!tuple.Item1.HasValue && !tuple.Item2.HasValue && !powerPlanAccess.SetActive(guid) && !powerPlanAccess.WriteAspm(ac: true, 0))
			{
				num3 = ((native.Calls == calls) ? 1 : 0);
				goto IL_0448;
			}
		}
		num3 = 0;
		goto IL_0448;
		IL_0448:
		Check(text6, (byte)num3 != 0);
		native.GetCode = 0u;
		calls = native.Writes;
		int callsAtStart = native.Calls;
		PowerPlanAccess powerPlanAccess2 = new PowerPlanAccess((string _) => native.Calls > callsAtStart, list.Add, native);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAZ(), !powerPlanAccess2.WriteAspm(ac: true, 0) && native.Writes == calls);
		return (failures != 0) ? 1 : 0;
		void Check(string text, bool flag)
		{
			Console.WriteLine((flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCl() + text);
			if (!flag)
			{
				failures++;
			}
		}
	}
}
