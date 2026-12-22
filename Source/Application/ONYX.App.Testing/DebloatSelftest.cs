using System;
using System.Runtime.CompilerServices;
using Microsoft.Win32;
using ONYX.App.Models;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class DebloatSelftest
{
	private const string Name = "ONYX_DebloatSelftest";

	private const string RunKey = "Software\\Microsoft\\Windows\\CurrentVersion\\Run";

	private const string ApprovedKey = "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run";

	public static int Run()
	{
		int fails = 0;
		try
		{
			using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCz(), writable: true))
			{
				registryKey.SetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bca());
			}
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcB(), WindowsDebloatService.RunEnabledForTest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcA()));
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcb(), WindowsDebloatService.WriteRunApprovedForTest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcA(), enabled: false));
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcC(), FirstByte() == 3);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcc(), !WindowsDebloatService.RunEnabledForTest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcA()));
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcD(), WindowsDebloatService.WriteRunApprovedForTest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcA(), enabled: true));
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcd(), FirstByte() == 2);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcE(), WindowsDebloatService.RunEnabledForTest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcA()));
			WindowsDebloatService windowsDebloatService = new WindowsDebloatService(new AgentSettingsService(new DpapiSecretProtector()));
			int num = windowsDebloatService.ServiceCount();
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bce(), windowsDebloatService.ServiceCount(keepPrinter: true, keepBluetooth: true, keepXbox: true, keepSearch: false) == num + 1);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcF(), windowsDebloatService.ServiceCount(keepPrinter: true, keepBluetooth: true, keepXbox: true, keepSearch: true, keepPrefetch: false) == num + 1);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcf(), windowsDebloatService.ServiceCount(keepPrinter: true, keepBluetooth: true, keepXbox: true, keepSearch: false, keepPrefetch: false) == num + 2);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(47, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcG());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			C(defaultInterpolatedStringHandler.ToStringAndClear(), num == 21);
			DebloatSample debloatSample = WindowsDebloatService.Sample();
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcg(), debloatSample.Processes > 20 && debloatSample.RamInUseBytes > 536870912);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcH(), debloatSample.SysProcesses > 10 && debloatSample.SysProcesses < debloatSample.Processes);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bch(), debloatSample.SysRamBytes > 104857600);
		}
		catch (Exception ex)
		{
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qx() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message, ok: false);
		}
		finally
		{
			try
			{
				using RegistryKey registryKey2 = Registry.CurrentUser.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCz(), writable: true);
				registryKey2?.DeleteValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcA(), throwOnMissingValue: false);
			}
			catch
			{
			}
			try
			{
				using RegistryKey registryKey3 = Registry.CurrentUser.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcI(), writable: true);
				registryKey3?.DeleteValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcA(), throwOnMissingValue: false);
			}
			catch
			{
			}
		}
		string value;
		if (fails != 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(23, 1);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bci());
			defaultInterpolatedStringHandler2.AppendFormatted(fails);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcJ());
			value = defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		else
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcj();
		}
		Console.WriteLine(value);
		return (fails != 0) ? 1 : 0;
		void C(string what, bool ok)
		{
			Console.WriteLine((ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qt() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qs()) + what);
			if (!ok)
			{
				fails++;
			}
		}
	}

	private static int FirstByte()
	{
		using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcI());
		return (registryKey?.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcA()) is byte[] array && array.Length != 0) ? array[0] : (-1);
	}
}
