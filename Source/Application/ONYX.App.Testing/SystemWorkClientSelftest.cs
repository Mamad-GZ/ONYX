using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class SystemWorkClientSelftest
{
	public static int Run()
	{
		int count = 0;
		int failures = 0;
		NetworkHelperClient.HelperResponse response = new NetworkHelperClient.HelperResponse
		{
			Ok = true,
			Rejected = 1
		};
		NetworkHelperClient networkHelperClient = new NetworkHelperClient
		{
			HarnessTransport = (string _, int? _) => response
		};
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyO(), !networkHelperClient.PolicySetAsync(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyo() }).GetAwaiter().GetResult());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyP(), !networkHelperClient.PolicyRestoreAsync(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyo() }).GetAwaiter().GetResult());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyp(), !networkHelperClient.TaskDisableAsync(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyQ() }).GetAwaiter().GetResult());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyq(), !networkHelperClient.TaskRestoreAsync(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyQ() }).GetAwaiter().GetResult());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyR(), !networkHelperClient.StartServicesAsync(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyr() }).GetAwaiter().GetResult());
		response = new NetworkHelperClient.HelperResponse
		{
			Ok = true,
			Pending = 1,
			Services = new List<string> { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyr() }
		};
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyS(), networkHelperClient.StopServicesAsync(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyr() }).GetAwaiter().GetResult()?.SequenceEqual(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyr() }) ?? false);
		response = new NetworkHelperClient.HelperResponse
		{
			Ok = true,
			Rejected = 0
		};
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cys(), networkHelperClient.TaskDisableAsync(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyQ() }).GetAwaiter().GetResult());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyT(), networkHelperClient.StartServicesAsync(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyr() }).GetAwaiter().GetResult());
		(IReadOnlyList<string>, IReadOnlyList<string>) tuple = WindowsBlockService.PlanCards(gateOpen: false, Array.Empty<string>(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afs() }, reassert: true);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyt(), tuple.Item2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afs()));
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyU());
		defaultInterpolatedStringHandler.AppendFormatted(count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPO());
		defaultInterpolatedStringHandler.AppendFormatted(failures);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		return (failures != 0) ? 1 : 0;
		void Check(string name, bool ok)
		{
			count++;
			if (!ok)
			{
				failures++;
			}
			Console.WriteLine((ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + name);
		}
	}
}
