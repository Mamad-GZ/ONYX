using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ONYX.App;

namespace ONYX.NetworkHelper;

public static class HelperProtocol
{
	public const int MaxRulesPerRequest = 200;

	public const int MaxRuleNameLength = 120;

	public const int MaxPathLength = 2048;

	public const int MaxRequestBytes = 524288;

	public const string OpProbe = "probe";

	public const string OpPingReduceProbe = "ping_reduce_probe";

	public const string OpPingReduceStart = "ping_reduce_start";

	public const string OpPingReduceGameProbe = "ping_reduce_game_probe";

	public const string OpPingReduceGameStart = "ping_reduce_game_start";

	public const string OpPingReduceGameStatus = "ping_reduce_game_status";

	public const string OpPingReduceGameStop = "ping_reduce_game_stop";

	public const string OpPingReduceStatus = "ping_reduce_status";

	public const string OpPingReduceStop = "ping_reduce_stop";

	public const string OpApply = "apply";

	public const string OpRemove = "remove";

	public const string OpRestoreAll = "restore_all";

	public const string OpStatus = "status";

	public const string OpServicesStop = "hw_services_stop";

	public const string OpServicesStart = "hw_services_start";

	public const string OpPurgeRam = "hw_purge_ram";

	public const string OpRamRelease = "hw_ram_release";

	public const string OpMmSet = "hw_mm_set";

	public const string OpMmRestore = "hw_mm_restore";

	public const string OpHagsGet = "hw_hags_get";

	public const string OpHagsSet = "hw_hags_set";

	public const string OpMsiGpuGet = "hw_msi_gpu_get";

	public const string OpMsiGpuSet = "hw_msi_gpu_set";

	public const string OpGpuPowerMax = "hw_gpu_power_max";

	public const string OpGpuPowerSet = "hw_gpu_power_set";

	public const string OpGpuPowerGet = "hw_gpu_power_get";

	public const string OpGpuClockGet = "hw_gpu_clock_get";

	public const string OpGpuClockSet = "hw_gpu_clock_set";

	public const string OpGpuLockSet = "hw_gpu_lock_set";

	public const string OpGpuLockReset = "hw_gpu_lock_reset";

	public const string OpGpuMemClockGet = "hw_gpu_memclock_get";

	public const string OpGpuMemClockSet = "hw_gpu_memclock_set";

	public const string OpGpuThrottleGet = "hw_gpu_throttle_get";

	public const string OpGpuFanSet = "hw_gpu_fan_set";

	public const string OpGpuFanReset = "hw_gpu_fan_reset";

	public const string OpGpuFanGet = "hw_gpu_fan_get";

	public const string OpPolicySet = "sys_policy_set";

	public const string OpPolicyRestore = "sys_policy_restore";

	public const string OpTaskDisable = "sys_task_disable";

	public const string OpTaskRestore = "sys_task_restore";

	public const string OpSvcStartDisable = "sys_svcstart_disable";

	public const string OpSvcStartRestore = "sys_svcstart_restore";

	public const string OpThirdPartyList = "sys_3p_list";

	public const string OpIfeoSet = "sys_ifeo_set";

	public const string OpIfeoRestore = "sys_ifeo_restore";

	public const string OpSvcHostMerge = "sys_svchost_merge";

	public const string OpSvcHostUnmerge = "sys_svchost_unmerge";

	public const string OpRestorePoint = "sys_restore_point";

	public const string OpRtssStatOff = "rtss_stat_off";

	public const string OpSysRestoreAll = "sys_restore_all";

	public const string OpHwSensors = "hw_sensors";

	public const string OpFpsStart = "fps_start";

	public const string OpFpsStop = "fps_stop";

	public const string OpFpsStatus = "fps_status";

	public const string OpNetUsageQuery = "net_usage_query";

	public const string OpNetUsagePurge = "net_usage_purge";

	public const string OpNetUsageLive = "net_usage_live";

	public const string OpPwrRequests = "pwr_requests";

	public const string OpPwrWakeTimers = "pwr_waketimers";

	public const string OpPwrWakeDevs = "pwr_wake_devs";

	public const string OpPwrDevWake = "pwr_dev_wake";

	public const string OpPwrWakeTaskSet = "pwr_wake_task_set";

	public const string OpPwrWakeTaskDel = "pwr_wake_task_del";

	public const string OpPwrWakeTaskList = "pwr_wake_task_list";

	public const string OpPwrAllowWake = "pwr_allow_wake";

	public const string OpPwrBootEntries = "pwr_boot_entries";

	public const string OpPwrRebootFw = "pwr_reboot_fw";

	public const string OpPwrBootOnce = "pwr_boot_once";

	public const string OpPwrSafeboot = "pwr_safeboot";

	public const string OpPingStabStatus = "pingstab_status";

	public const string OpRgbStatus = "rgb_status";

	public const string OpRgbApply = "rgb_apply";

	public const string OpRgbLifecycle = "rgb_lifecycle";

	public const string OpRgbRescan = "rgb_rescan";

	public const string OpRgbRamConsent = "rgb_ram_consent";

	public const string OpRgbRamRoute = "rgb_ram_route";

	public const string OpRgbConflictClose = "rgb_conflict_close";

	public const string OpRgbConflictBlock = "rgb_conflict_block";

	public const string OpRgbLcd = "rgb_lcd";

	public const string OpRgbTlLcd = "rgb_tl_lcd";

	public const string ErrRgbUnavailable = "rgb_unavailable";

	public static readonly IReadOnlySet<string> StoppableServices = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"SysMain", "WSearch", "Spooler", "DiagTrack", "wuauserv", "DoSvc", "BITS", "UsoSvc", "WaaSMedicSvc", "WerSvc",
		"DPS", "lfsvc", "OneSyncSvc", "CDPSvc", "WpnService", "InstallService", "MapsBroker"
	};

	public static readonly IReadOnlySet<string> PolicyIds = new HashSet<string>(StringComparer.Ordinal)
	{
		"wu.noauto", "wu.nonet", "wu.nodrv", "wu.medicoff", "drv.searchorder", "tel.notel", "cloud.noonedrive", "push.notoast", "store.noauto", "wid.nonews",
		"bg.deny", "do.mode0", "svc.merge", "edge.nobg", "edge.noboost", "copilot.off"
	};

	public static string PipeName => InstallationIdentity.Current.PipeName;

	public static string RulePrefix => InstallationIdentity.Current.FirewallPrefix;

	public static int TierForRange(string? range)
	{
		return range switch
		{
			"day" => 0, 
			"week" => 1, 
			"month" => 2, 
			"all" => 2, 
			_ => 1, 
		};
	}

	public static int TierForCustom(long fromUnix, long toUnix, long nowUnix)
	{
		double num = (double)(nowUnix - fromUnix) / 86400.0;
		double num2 = (double)(toUnix - fromUnix) / 86400.0;
		if (num <= 6.0 && num2 <= 2.0)
		{
			return 0;
		}
		if (num <= 88.0 && num2 <= 31.0)
		{
			return 1;
		}
		return 2;
	}

	public static bool IsReadOnlyOp(string? op)
	{
		switch (op)
		{
		case "hw_gpu_fan_get":
		case "hw_msi_gpu_get":
		case "hw_gpu_clock_get":
		case "hw_gpu_power_get":
		case "hw_gpu_memclock_get":
		case "hw_gpu_throttle_get":
		case "probe":
		case "status":
		case "hw_hags_get":
		case "hw_sensors":
			return true;
		default:
			return false;
		}
	}

	public static bool IsChattyPollOp(string? op)
	{
		switch (op)
		{
		case "fps_status":
		case "hw_sensors":
		case "rgb_status":
		case "ping_reduce_status":
		case "ping_reduce_game_status":
		case "pingstab_status":
		case "status":
		case "net_usage_live":
			return true;
		default:
			return false;
		}
	}

	public static bool IsSuccessSilentOp(string? op)
	{
		bool flag = IsChattyPollOp(op);
		if (!flag)
		{
			bool flag2;
			switch (op)
			{
			case "rgb_apply":
			case "rgb_lcd":
			case "rgb_tl_lcd":
				flag2 = true;
				break;
			default:
				flag2 = false;
				break;
			}
			flag = flag2;
		}
		return flag;
	}

	public static bool IsSteadyFailure(string? op, string? error)
	{
		bool flag = error == "rgb_unavailable";
		if (flag)
		{
			bool flag2 = ((op == "rgb_status" || op == "rgb_apply") ? true : false);
			flag = flag2;
		}
		return flag;
	}

	public static bool IsValidOp(string? op)
	{
		switch (op)
		{
		case "apply":
		case "probe":
		case "remove":
		case "status":
		case "sys_3p_list":
		case "hw_hags_set":
		case "restore_all":
		case "hw_hags_get":
		case "ping_reduce_probe":
		case "ping_reduce_start":
		case "hw_services_start":
		case "hw_gpu_lock_reset":
		case "sys_restore_point":
		case "sys_svchost_merge":
		case "pwr_wake_task_set":
		case "pwr_wake_task_del":
		case "ping_reduce_status":
		case "sys_policy_restore":
		case "pwr_wake_task_list":
		case "rgb_conflict_close":
		case "rgb_conflict_block":
		case "ping_reduce_stop":
		case "hw_services_stop":
		case "hw_gpu_power_max":
		case "hw_gpu_power_set":
		case "hw_gpu_power_get":
		case "hw_gpu_clock_get":
		case "hw_gpu_clock_set":
		case "hw_gpu_fan_reset":
		case "sys_task_disable":
		case "sys_task_restore":
		case "sys_ifeo_restore":
		case "pwr_boot_entries":
		case "ping_reduce_game_probe":
		case "ping_reduce_game_start":
		case "hw_purge_ram":
		case "sys_ifeo_set":
		case "pwr_requests":
		case "pwr_dev_wake":
		case "pwr_safeboot":
		case "hw_ram_release":
		case "hw_msi_gpu_get":
		case "hw_msi_gpu_set":
		case "hw_gpu_fan_set":
		case "hw_gpu_fan_get":
		case "sys_policy_set":
		case "net_usage_live":
		case "pwr_waketimers":
		case "pwr_allow_wake":
		case "fps_start":
		case "hw_mm_set":
		case "rgb_apply":
		case "hw_mm_restore":
		case "pwr_wake_devs":
		case "pwr_reboot_fw":
		case "pwr_boot_once":
		case "rtss_stat_off":
		case "rgb_lifecycle":
		case "rgb_ram_route":
		case "hw_gpu_lock_set":
		case "sys_restore_all":
		case "net_usage_query":
		case "net_usage_purge":
		case "pingstab_status":
		case "rgb_ram_consent":
		case "sys_svchost_unmerge":
		case "hw_gpu_memclock_get":
		case "hw_gpu_memclock_set":
		case "hw_gpu_throttle_get":
		case "sys_svcstart_disable":
		case "sys_svcstart_restore":
		case "hw_sensors":
		case "fps_status":
		case "rgb_status":
		case "rgb_rescan":
		case "rgb_tl_lcd":
		case "ping_reduce_game_status":
		case "ping_reduce_game_stop":
		case "fps_stop":
		case "rgb_lcd":
			return true;
		default:
			return false;
		}
	}

	public static bool IsValidPolicyId(string? id)
	{
		if (id != null)
		{
			return PolicyIds.Contains(id);
		}
		return false;
	}

	public static bool IsStoppableService(string? name)
	{
		if (!string.IsNullOrWhiteSpace(name))
		{
			return StoppableServices.Contains(name.Trim());
		}
		return false;
	}

	public static bool IsValidRuleName(string? name)
	{
		if (string.IsNullOrEmpty(name) || name.Length > 120)
		{
			return false;
		}
		if (!name.StartsWith(RulePrefix, StringComparison.Ordinal))
		{
			return false;
		}
		foreach (char c in name)
		{
			bool flag = char.IsAsciiLetterOrDigit(c);
			if (!flag)
			{
				bool flag2 = ((c == '-' || c == '.' || c == '_') ? true : false);
				flag = flag2;
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsValidExePath(string? path)
	{
		if (string.IsNullOrWhiteSpace(path) || path.Length > 2048)
		{
			return false;
		}
		if (path.Any(char.IsControl))
		{
			return false;
		}
		try
		{
			if (!Path.IsPathFullyQualified(path))
			{
				return false;
			}
			if (path.StartsWith("\\\\", StringComparison.Ordinal))
			{
				return false;
			}
			return string.Equals(Path.GetExtension(path), ".exe", StringComparison.OrdinalIgnoreCase);
		}
		catch
		{
			return false;
		}
	}
}
