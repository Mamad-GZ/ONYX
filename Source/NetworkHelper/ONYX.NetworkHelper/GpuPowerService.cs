using System;
using System.Collections.Generic;

namespace ONYX.NetworkHelper;

internal static class GpuPowerService
{
	internal sealed record SetResult(bool Ok, string Via, int AchievedPcm, string Fail);

	internal sealed record PcmState(int CurrentPcm, int MinPcm, int DefaultPcm, int MaxPcm);

	private static readonly object Gate = new object();

	private static string? _pinnedVia;

	private static uint TolMw(uint defMw)
	{
		return Math.Max(3000u, defMw / 50);
	}

	private static uint Dist(uint a, uint b)
	{
		if (a < b)
		{
			return b - a;
		}
		return a - b;
	}

	private static int ToPcm(uint mw, uint defMw)
	{
		return (int)((long)mw * 100000L / defMw);
	}

	internal static PcmState? ReadPcm(out string fail)
	{
		GpuPowerEngine.PowerState powerState = GpuPowerEngine.Read();
		if ((object)powerState != null)
		{
			fail = "";
			return new PcmState(powerState.CurrentPcm, powerState.MinPcm, powerState.DefaultPcm, powerState.MaxPcm);
		}
		NvmlPowerEngine.PowerMwState powerMwState = NvmlPowerEngine.Read(out string fail2);
		if ((object)powerMwState != null)
		{
			fail = "";
			return new PcmState(ToPcm(powerMwState.EnforcedMw, powerMwState.DefaultMw), ToPcm(powerMwState.MinMw, powerMwState.DefaultMw), 100000, ToPcm(powerMwState.MaxMw, powerMwState.DefaultMw));
		}
		fail = "nvapi: null; nvml: " + fail2;
		return null;
	}

	internal static SetResult SetVerified(int requestPcm)
	{
		lock (Gate)
		{
			GpuPowerEngine.PowerState powerState = GpuPowerEngine.Read();
			NvmlPowerEngine.PowerMwState powerMwState = NvmlPowerEngine.Read(out string fail);
			if ((object)powerState == null && (object)powerMwState == null)
			{
				return new SetResult(Ok: false, "", 0, "no power authority (nvapi: null; nvml: " + fail + ")");
			}
			int min = powerState?.MinPcm ?? ToPcm(powerMwState.MinMw, powerMwState.DefaultMw);
			int max = powerState?.MaxPcm ?? ToPcm(powerMwState.MaxMw, powerMwState.DefaultMw);
			int num = Math.Clamp(requestPcm, min, max);
			List<string> list = new List<string>();
			if ((object)powerMwState == null)
			{
				list.Add("nvml unavailable (" + fail + ")");
			}
			bool flag = (object)powerState != null;
			if (flag)
			{
				bool flag2;
				switch (_pinnedVia)
				{
				case null:
				case "nvapi-pcm":
				case "nvapi-pcm-weak":
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				flag = flag2;
			}
			if (flag)
			{
				if (GpuPowerEngine.Set(num))
				{
					if ((object)powerMwState != null)
					{
						uint num2 = (uint)(powerMwState.DefaultMw * num / 100000);
						NvmlPowerEngine.PowerMwState powerMwState2 = NvmlPowerEngine.Read(out string _);
						if ((object)powerMwState2 != null && Dist(powerMwState2.EnforcedMw, num2) <= TolMw(powerMwState.DefaultMw))
						{
							_pinnedVia = "nvapi-pcm";
							return new SetResult(Ok: true, "nvapi-pcm", ToPcm(powerMwState2.EnforcedMw, powerMwState.DefaultMw), "");
						}
						list.Add($"nvapi rc=0 but enforced {(powerMwState2?.EnforcedMw ?? 0) / 1000}W, want {num2 / 1000}W");
					}
					else
					{
						GpuPowerEngine.PowerState powerState2 = GpuPowerEngine.Read();
						if ((object)powerState2 != null && Math.Abs(powerState2.CurrentPcm - num) <= 1000)
						{
							_pinnedVia = "nvapi-pcm-weak";
							return new SetResult(Ok: true, "nvapi-pcm-weak", powerState2.CurrentPcm, "");
						}
						list.Add($"nvapi rc=0 but readback {powerState2?.CurrentPcm.ToString() ?? "null"}, want {num}");
					}
				}
				else
				{
					list.Add("nvapi SetStatus failed");
				}
			}
			flag = (object)powerMwState != null;
			if (flag)
			{
				string fail2 = _pinnedVia;
				bool flag2 = ((fail2 == null || fail2 == "nvml-mw") ? true : false);
				flag = flag2;
			}
			if (flag)
			{
				uint num3 = (uint)Math.Clamp(powerMwState.DefaultMw * num / 100000, powerMwState.MinMw, powerMwState.MaxMw);
				if (NvmlPowerEngine.Set(num3, out string fail3))
				{
					NvmlPowerEngine.PowerMwState powerMwState3 = NvmlPowerEngine.Read(out string fail4);
					if ((object)powerMwState3 != null && Dist(powerMwState3.EnforcedMw, num3) <= TolMw(powerMwState.DefaultMw))
					{
						_pinnedVia = "nvml-mw";
						return new SetResult(Ok: true, "nvml-mw", ToPcm(powerMwState3.EnforcedMw, powerMwState.DefaultMw), "");
					}
					list.Add(((object)powerMwState3 == null) ? ("nvml set rc=0 but re-read failed (" + fail4 + ")") : $"nvml set rc=0 but enforced {powerMwState3.EnforcedMw / 1000}W, target {num3 / 1000}W");
				}
				else
				{
					list.Add(fail3);
				}
			}
			else if ((object)powerMwState != null)
			{
				string fail2 = _pinnedVia;
				if (fail2 != null && !(fail2 == "nvml-mw"))
				{
					list.Add("provider pinned to " + _pinnedVia + " this session (no mid-run switch)");
				}
			}
			return new SetResult(Ok: false, "", 0, string.Join("; ", list));
		}
	}
}
