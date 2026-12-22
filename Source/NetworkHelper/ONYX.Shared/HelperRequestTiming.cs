using System;

namespace ONYX.Shared;

internal static class HelperRequestTiming
{
	internal static int IoBudgetMs(string op, int services, int tasks)
	{
		switch (op)
		{
		case "hw_services_stop":
		case "hw_services_start":
		case "sys_svcstart_disable":
		case "sys_svcstart_restore":
			return 10000 + Math.Clamp(services, 0, 64) * 3000;
		case "sys_task_disable":
		case "sys_task_restore":
			return 10000 + Math.Clamp(tasks, 0, 64) * 10000;
		case "sys_restore_point":
			return 65000;
		case "sys_restore_all":
			return 300000;
		case "sys_svchost_merge":
		case "sys_svchost_unmerge":
			return 30000;
		default:
			return 8000;
		}
	}

	internal static bool MayRetry(bool dispatched, int attempt)
	{
		if (!dispatched)
		{
			return attempt < 2;
		}
		return false;
	}
}
