using ONYX.App.Models;

namespace ONYX.App.Engine;

internal static class AlertDefaults
{
	internal const int Version = 1;

	internal static bool ApplyOnce(AgentSettings s)
	{
		if (s.AlertDefaultsV >= 1)
		{
			return false;
		}
		s.AlertDefaultsV = 1;
		s.AlertGpuOn = false;
		s.AlertGpuHotspotOn = false;
		s.AlertGpuVramOn = false;
		s.AlertCpuOn = false;
		s.AlertRamOn = false;
		s.AlertWindowsNotifyOn = false;
		foreach (DiskAlertRule diskAlert in s.DiskAlerts)
		{
			diskAlert.Enabled = false;
		}
		return true;
	}
}
