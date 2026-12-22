using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.ServiceProcess;
using System.Text.Json;
using ONYX.Shared;

namespace ONYX.NetworkHelper.Testing;

internal static class SystemWorkSelftest
{
	private sealed class FakeService : HwOptEngine.IServiceControl, IDisposable
	{
		public ServiceControllerStatus State;

		public ServiceControllerStatus AfterStop;

		public ServiceControllerStatus AfterStart;

		public int Stops;

		public int Starts;

		public Action? BeforeStop;

		public ServiceControllerStatus Status => State;

		public void Stop()
		{
			BeforeStop?.Invoke();
			Stops++;
			State = AfterStop;
		}

		public void Start()
		{
			Starts++;
			State = AfterStart;
		}

		public void Refresh()
		{
		}

		public void WaitForStatus(ServiceControllerStatus status, TimeSpan timeout)
		{
			if (State != status)
			{
				throw new System.ServiceProcess.TimeoutException();
			}
		}

		public void Dispose()
		{
		}
	}

	public static int Run()
	{
		int tests = 0;
		int failures = 0;
		HashSet<string> ledger = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		FakeService svc = new FakeService
		{
			State = ServiceControllerStatus.Running,
			AfterStop = ServiceControllerStatus.StopPending
		};
		svc.BeforeStop = () =>
		{
			Check("recovery durable before Stop", ledger.Contains("wuauserv"));
		};
		List<string> list = HwOptEngine.StopServicesCore(new string[2] { "wuauserv", "wuauserv" }, out var rejected, out var pending, (string _) => svc, Outstanding, Record);
		Check("timeout is pending, not confirmed stopped", pending == 1 && list.Count == 1 && rejected == 0);
		Check("duplicate names issue one stop", svc.Stops == 1);
		Check("pending stop remains recoverable", ledger.Contains("wuauserv"));
		list = HwOptEngine.StopServicesCore(new string[1] { "wuauserv" }, out rejected, out pending, (string _) => svc, Outstanding, Record);
		Check("reassert does not repeat pending Stop", svc.Stops == 1 && pending == 1 && list.Count == 1);
		HwOptEngine.StartServicesCore(new string[1] { "wuauserv" }, out rejected, (string _) => svc, Outstanding, Settle);
		Check("StopPending cannot be reported restored", rejected == 1 && ledger.Count == 1 && svc.Starts == 0);
		svc.State = ServiceControllerStatus.Stopped;
		svc.AfterStart = ServiceControllerStatus.StartPending;
		int num = HwOptEngine.StartServicesCore(new string[1] { "wuauserv" }, out rejected, (string _) => svc, Outstanding, Settle);
		Check("StartPending retains recovery ledger", num == 0 && rejected == 1 && ledger.Count == 1);
		svc.State = ServiceControllerStatus.Running;
		HwOptEngine.StartServicesCore(new string[1] { "wuauserv" }, out rejected, (string _) => svc, Outstanding, Settle);
		Check("only Running settles ledger", rejected == 0 && ledger.Count == 0);
		svc.State = ServiceControllerStatus.Stopped;
		list = HwOptEngine.StopServicesCore(new string[1] { "wuauserv" }, out rejected, out pending, (string _) => svc, Outstanding, Record);
		Check("pre-stopped unowned service unchanged", list.Count == 0 && ledger.Count == 0);
		HwOptEngine.StartServicesCore(new string[1] { "wuauserv" }, out rejected, (string _) => svc, Outstanding, Settle);
		Check("unowned service not started", svc.Starts == 1);
		ledger.Add("wuauserv");
		HwOptEngine.StartServicesCore(new string[1] { "wuauserv" }, out rejected, (string _) =>
		{
			throw new InvalidOperationException("denied", new Win32Exception(5));
		}, Outstanding, Settle);
		Check("access denied is not missing service", rejected == 1 && ledger.Count == 1);
		HwOptEngine.StartServicesCore(new string[1] { "wuauserv" }, out rejected, (string _) =>
		{
			throw new InvalidOperationException("missing", new Win32Exception(1060));
		}, Outstanding, Settle);
		Check("actually deleted service clears recovery", rejected == 0 && ledger.Count == 0);
		svc.State = ServiceControllerStatus.Running;
		int stops = svc.Stops;
		HwOptEngine.StopServicesCore(new string[1] { "wuauserv" }, out rejected, out pending, (string _) => svc, Outstanding, (IEnumerable<string> _) =>
		{
			throw new IOException("disk full");
		});
		Check("backup failure prevents Stop", svc.Stops == stops && rejected == 1);
		HwOptEngine.StopServicesCore(new string[1] { "ONYXNetworkHelper" }, out rejected, out pending, (string _) =>
		{
			throw new Exception("must never open");
		}, Outstanding, Record);
		Check("service allowlist retained", rejected == 1);
		svc.BeforeStop = null;
		svc.AfterStop = ServiceControllerStatus.Stopped;
		list = HwOptEngine.StopServicesCore(new string[1] { "wuauserv" }, out rejected, out pending, (string _) => svc, Outstanding, Record);
		Check("confirmed Stop counted accurately", list.Count == 1 && pending == 0 && rejected == 0);
		LocalGpoEngine.Entry entry = new LocalGpoEngine.Entry("Software\\Policies\\Test", "Flag", 4, BitConverter.GetBytes(0));
		LocalGpoEngine.Entry entry2 = new LocalGpoEngine.Entry("Other", "Text", 1, new byte[4] { 97, 0, 0, 0 });
		byte[] array = LocalGpoEngine.Serialize(new LocalGpoEngine.Entry[2] { entry, entry2 });
		List<LocalGpoEngine.Entry> list2 = LocalGpoEngine.Parse(array);
		Check("policy bytes round-trip preserves unrelated records", list2 != null && LocalGpoEngine.Serialize(list2).SequenceEqual(array));
		Check("identical DWORD recognized as no-op", LocalGpoEngine.IsDword(entry, 0));
		Check("changed DWORD recognized", !LocalGpoEngine.IsDword(entry, 1));
		Check("wrong policy type cannot be treated as DWORD", !LocalGpoEngine.IsDword(entry with
		{
			Type = 1
		}, 0));
		Check("truncated policy rejected", LocalGpoEngine.Parse(array[..^1]) == null);
		string text = Path.Combine(Environment.SystemDirectory, "svchost.exe");
		Check("shared svchost eligible", SvcHostMergeEngine.Eligible(32, "\"" + text + "\" -k netsvcs"));
		Check("kernel driver excluded", !SvcHostMergeEngine.Eligible(1, text));
		Check("own-process service excluded", !SvcHostMergeEngine.Eligible(16, text));
		Check("non-svchost shared service excluded", !SvcHostMergeEngine.Eligible(32, "C:\\Other\\service.exe"));
		Check("task parser uses Settings, not trigger Enabled", SysTaskEngine.ParseEnabled("<Task><Triggers><BootTrigger><Enabled>false</Enabled></BootTrigger></Triggers><Settings><Enabled>true</Enabled></Settings></Task>") == true);
		Check("task namespace and disabled state", SysTaskEngine.ParseEnabled("<Task xmlns='urn:test'><Settings><Enabled>false</Enabled></Settings></Task>") == false);
		Check("malformed task remains unknown", !SysTaskEngine.ParseEnabled("<Task").HasValue);
		Check("task failure backoff capped", SysTaskEngine.RetrySeconds(1) == 60 && SysTaskEngine.RetrySeconds(3) == 240 && SysTaskEngine.RetrySeconds(100) == 1800);
		Check("CPU percent uses machine normalization", ProcessResourceSample.CpuPercent(1000.0, 1000.0, 8) == 12.5);
		Check("sent mutation is never retried after timeout", !HelperRequestTiming.MayRetry(dispatched: true, 1));
		Check("connection timeout can retry before dispatch", HelperRequestTiming.MayRetry(dispatched: false, 1) && !HelperRequestTiming.MayRetry(dispatched: false, 2));
		Check("SCM batch budget covers per-service waits", HelperRequestTiming.IoBudgetMs("hw_services_start", 20, 0) > 60000);
		Check("task batch budget covers query/change/verify", HelperRequestTiming.IoBudgetMs("sys_task_disable", 0, 21) > 189000);
		string json = JsonSerializer.Serialize(new HelperResponse
		{
			Ok = true,
			Services = new List<string> { "wuauserv" },
			Applied = 0,
			Pending = 1
		}, HelperJsonContext.Default.HelperResponse);
		HelperResponse? helperResponse = JsonSerializer.Deserialize(json, HelperJsonContext.Default.HelperResponse);
		Check("pending survives actual wire serializer", helperResponse != null && helperResponse.Pending == 1);
		HelperRequest helperRequest = new HelperRequest
		{
			Op = "hw_services_stop",
			RequestId = new string('a', 32)
		};
		string json2 = JsonSerializer.Serialize(helperRequest, HelperJsonContext.Default.HelperRequest);
		Check("correlation survives actual wire serializer", JsonSerializer.Deserialize(json2, HelperJsonContext.Default.HelperRequest)?.RequestId == helperRequest.RequestId);
		List<HwOptAdvancedEngine.MsiBackupEntry> list3 = new List<HwOptAdvancedEngine.MsiBackupEntry>();
		HwOptAdvancedEngine.RememberMsi(list3, "gpu-one", 0);
		HwOptAdvancedEngine.RememberMsi(list3, "GPU-ONE", 1);
		HwOptAdvancedEngine.RememberMsi(list3, "gpu-two", null);
		Check("MSI retoggle preserves per-device original and absent state", list3.Count == 2 && list3[0].Prev == 0 && !list3[1].Prev.HasValue);
		string path = Path.Combine(Path.GetTempPath(), "ONYX-hags-test-" + Guid.NewGuid().ToString("N") + ".json");
		try
		{
			HwOptAdvancedEngine.PreserveOriginalDword(path, null);
			HwOptAdvancedEngine.PreserveOriginalDword(path, 2);
			Check("HAGS retoggle preserves driver-default original", !JsonSerializer.Deserialize<int?>(File.ReadAllText(path)).HasValue);
			File.WriteAllText(path, "broken{");
			bool flag = false;
			try
			{
				HwOptAdvancedEngine.PreserveOriginalDword(path, 1);
			}
			catch (JsonException)
			{
				flag = true;
			}
			Check("corrupt HAGS backup blocks mutation rather than overwriting evidence", flag && File.ReadAllText(path) == "broken{");
			flag = false;
			try
			{
				SysBackupIo.LoadOrNew(path, () => new List<string>());
			}
			catch (JsonException)
			{
				flag = true;
			}
			Check("corrupt recovery ledger cannot become an empty original", flag && File.ReadAllText(path) == "broken{");
		}
		finally
		{
			File.Delete(path);
		}
		Console.WriteLine($"system-work-selftest: tests={tests} failed={failures}");
		return (failures != 0) ? 1 : 0;
		void Check(string name, bool ok)
		{
			tests++;
			if (!ok)
			{
				failures++;
			}
			Console.WriteLine((ok ? "PASS" : "FAIL") + " " + name);
		}
		IReadOnlyList<string> Outstanding()
		{
			return ledger.ToArray();
		}
		void Record(IEnumerable<string> names)
		{
			foreach (string name in names)
			{
				ledger.Add(name);
			}
		}
		void Settle(IEnumerable<string> names)
		{
			foreach (string name2 in names)
			{
				ledger.Remove(name2);
			}
		}
	}
}
