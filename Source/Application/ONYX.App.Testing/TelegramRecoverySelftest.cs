using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Security.Authentication;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class TelegramRecoverySelftest
{
	private sealed class DestinationProxy : IWebProxy
	{
		public Uri? Last;

		public ICredentials? Credentials { get; set; }

		public bool IsBypassed(Uri host)
		{
			return false;
		}

		public Uri GetProxy(Uri destination)
		{
			Last = destination;
			return new Uri(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fph());
		}
	}

	internal static int Run()
	{
		return RunAsync().GetAwaiter().GetResult();
	}

	private static async Task<int> RunAsync()
	{
		int failed = 0;
		int passed = 0;
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpj(), Client(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ElJ()).Timeout == Timeout.InfiniteTimeSpan);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpK(), Client(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eli()).Timeout == Timeout.InfiniteTimeSpan);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpk(), Client(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpL()).Timeout == TimeSpan.FromSeconds(20.0));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpl(), Client(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xm()).Timeout == TimeSpan.FromSeconds(20.0));
		DateTime dateTime = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		HeartbeatRecoveryKick heartbeatRecoveryKick = new HeartbeatRecoveryKick();
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpM(), heartbeatRecoveryKick.DelayMs(dateTime, dateTime, busy: false) == -1);
		heartbeatRecoveryKick.Request(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpm());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpN(), heartbeatRecoveryKick.Take(dateTime.AddSeconds(5.0), dateTime, busy: false) == null && heartbeatRecoveryKick.Pending == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpm());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpn(), heartbeatRecoveryKick.DelayMs(dateTime.AddSeconds(5.0), dateTime, busy: false) == 25000);
		for (int i = 0; i < 10000; i++)
		{
			heartbeatRecoveryKick.Request(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HI());
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpO(), heartbeatRecoveryKick.DelayMs(dateTime.AddSeconds(29.0), dateTime, busy: false) == 1000);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpo(), heartbeatRecoveryKick.Take(dateTime.AddSeconds(30.0), dateTime, busy: false) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HI() && heartbeatRecoveryKick.Take(dateTime.AddSeconds(30.0), dateTime, busy: false) == null);
		heartbeatRecoveryKick.Request(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nt());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpP(), heartbeatRecoveryKick.Take(dateTime.AddMinutes(1.0), dateTime, busy: true) == null && heartbeatRecoveryKick.DelayMs(dateTime.AddMinutes(1.0), dateTime, busy: true) == 1000);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpp(), heartbeatRecoveryKick.Take(dateTime.AddMinutes(1.0), dateTime, busy: false) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nt());
		heartbeatRecoveryKick.Request(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIJ());
		heartbeatRecoveryKick.Cancel();
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpQ(), heartbeatRecoveryKick.Take(dateTime.AddMinutes(1.0), dateTime, busy: false) == null);
		heartbeatRecoveryKick.Request(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pr());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpq(), heartbeatRecoveryKick.Take(dateTime, DateTime.MinValue, busy: false) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pr());
		heartbeatRecoveryKick.Request(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpR());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpr(), heartbeatRecoveryKick.DelayMs(dateTime.AddSeconds(30.0), dateTime.AddSeconds(29.0), busy: false) == 29000);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpS(), heartbeatRecoveryKick.DelayMs(dateTime, dateTime.AddDays(1.0), busy: false) == 30000);
		long now = 0L;
		int reads = 0;
		string snapshot = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fps();
		LocalRouteRecovery watch = new LocalRouteRecovery(delegate
		{
			reads++;
			return snapshot;
		}, () => now);
		bool flag4 = await watch.CheckAsync(failing: false);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpT(), !flag4 && reads == 0);
		flag4 = await watch.CheckAsync(failing: true);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpt(), flag4 && reads == 1);
		snapshot = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpU();
		now = 29999L;
		flag4 = await watch.CheckAsync(failing: true);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpu(), !flag4 && reads == 1);
		now = 30000L;
		flag4 = await watch.CheckAsync(failing: true);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpV(), flag4 && reads == 2);
		now = 60000L;
		flag4 = await watch.CheckAsync(failing: true);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpv(), !flag4 && reads == 3);
		snapshot = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpW();
		now = 90000L;
		flag4 = await watch.CheckAsync(failing: true);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpw(), flag4);
		snapshot = null;
		now = 120000L;
		flag4 = await watch.CheckAsync(failing: true);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpX(), !flag4);
		snapshot = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpW();
		now = 150000L;
		flag4 = await watch.CheckAsync(failing: true);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpx(), !flag4);
		flag4 = await new LocalRouteRecovery(delegate
		{
			throw new UnauthorizedAccessException();
		}, () => now).CheckAsync(failing: true);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpY(), !flag4);
		TaskCompletionSource entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		TaskCompletionSource release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		LocalRouteRecovery concurrent = new LocalRouteRecovery(delegate
		{
			entered.SetResult();
			release.Task.GetAwaiter().GetResult();
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpJ();
		}, () => now);
		Task<bool> first = concurrent.CheckAsync(failing: true);
		await entered.Task;
		bool num2 = await concurrent.CheckAsync(failing: true);
		release.SetResult();
		flag4 = !num2;
		if (flag4)
		{
			flag4 = await first;
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpy(), flag4);
		string[] array = ServerRouteService.LocalProxyRoutes(new IPEndPoint[6]
		{
			new IPEndPoint(IPAddress.IPv6Any, 7890),
			new IPEndPoint(IPAddress.IPv6Loopback, 7890),
			new IPEndPoint(IPAddress.Any, 1080),
			new IPEndPoint(IPAddress.Parse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpZ()), 7891),
			new IPEndPoint(IPAddress.Parse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpz()), 7890),
			new IPEndPoint(IPAddress.Loopback, 4444)
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQA(), array.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQa()) && array.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQB()));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQb(), !array.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQC()));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQc(), array.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQD()));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQd(), array.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQE()));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQe(), array.All((string r) => !r.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpI()) && !r.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fpi())) && array.Length == 6);
		List<List<string>> list = ServerRouteService.BuildCandidateTiers(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQa(), array);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQF(), list[0].Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu()));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQf(), list[0][0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQa() && list[0].Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz()) && list.Count == 2);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQG(), list.SelectMany((List<string> t) => t).Distinct().Count() == list.Sum((List<string> t) => t.Count));
		RefreshableSystemProxy refreshableSystemProxy = new RefreshableSystemProxy(new WebProxy(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQC()));
		Uri uri = new Uri(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQg());
		Uri proxy = refreshableSystemProxy.GetProxy(uri);
		refreshableSystemProxy.Replace(new WebProxy(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQH()));
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQh();
		int num3;
		if ((object)proxy != null && proxy.Port == 7890)
		{
			Uri proxy2 = refreshableSystemProxy.GetProxy(uri);
			num3 = (((object)proxy2 != null && proxy2.Port == 1080) ? 1 : 0);
		}
		else
		{
			num3 = 0;
		}
		Check(text2, (byte)num3 != 0);
		DestinationProxy destinationProxy = new DestinationProxy();
		refreshableSystemProxy.Replace(destinationProxy);
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQI();
		Uri proxy3 = refreshableSystemProxy.GetProxy(uri);
		Check(text3, (object)proxy3 != null && proxy3.Port == 7891 && destinationProxy.Last == uri);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQi(), !ServerRouteService.Describe(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQJ()).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIr()));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQj(), ServerRouteService.FailureCategory(new HttpRequestException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIr(), new SocketException(10061))) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQK());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQk(), ServerRouteService.FailureCategory(new HttpRequestException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIr(), new AuthenticationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIr()))) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMg());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQL(), ServerRouteService.FailureCategory(new Exception(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fIr())) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMH());
		ServerRouteService.ProbeResult[] failures = (from num in Enumerable.Range(0, 40)
			select new ServerRouteService.ProbeResult(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz(), Ok: false, num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsG())).ToArray();
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQl(), ServerRouteService.FailureSummary(failures).Length < 500 && ServerRouteService.FailureSummary(failures).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQM()));
		DiagnosticStateGate<string> diagnosticStateGate = new DiagnosticStateGate<string>();
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQm(), diagnosticStateGate.Changed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO(), 0L));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQN(), !diagnosticStateGate.Changed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO(), 3600000L));
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQn(), diagnosticStateGate.Changed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), 3600001L));
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQO());
		defaultInterpolatedStringHandler.AppendFormatted(passed);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHZ());
		defaultInterpolatedStringHandler.AppendFormatted(failed);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHz());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		return (failed != 0) ? 1 : 0;
		void Check(string text, bool flag3)
		{
			Console.WriteLine((flag3 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qt() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qs()) + text);
			if (flag3)
			{
				passed++;
			}
			else
			{
				failed++;
			}
		}
		static HttpClient Client(string action)
		{
			return ServerApiClient.SendClient(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz(), action);
		}
	}
}
