using System.Threading.Tasks;
using ONYX.App.Services;

namespace ONYX.App.Engine;

internal static class LeverIo
{
	internal static bool ClearCoreOffset(NetworkHelperClient helper)
	{
		return helper.GpuClockSetAsync(0).GetAwaiter().GetResult();
	}

	internal static GpuRecoveryMutationResult ClearCoreOffsetForRecovery(NetworkHelperClient helper)
	{
		return helper.GpuClockSetForRecoveryAsync(0).GetAwaiter().GetResult();
	}

	internal static GpuRecoveryMutationResult SetCoreOffsetForRecovery(NetworkHelperClient helper, int deltaKhz)
	{
		return helper.GpuClockSetForRecoveryAsync(deltaKhz).GetAwaiter().GetResult();
	}

	internal static GpuRecoveryClockResult ReadCoreOffsetForRecovery(NetworkHelperClient helper)
	{
		return helper.GpuClockGetForRecoveryAsync().GetAwaiter().GetResult();
	}

	internal static Task<bool> ClearCoreOffsetAsync(NetworkHelperClient helper)
	{
		return helper.GpuClockSetAsync(0);
	}

	internal static bool LockCoreClock(NetworkHelperClient helper, int mhz)
	{
		return helper.GpuLockClockAsync(mhz).GetAwaiter().GetResult();
	}

	internal static GpuRecoveryMutationResult LockCoreClockForRecovery(NetworkHelperClient helper, int mhz)
	{
		return helper.GpuLockClockForRecoveryAsync(mhz).GetAwaiter().GetResult();
	}

	internal static Task<bool> LockCoreClockAsync(NetworkHelperClient helper, int mhz)
	{
		return helper.GpuLockClockAsync(mhz);
	}

	internal static bool UnlockCoreClock(NetworkHelperClient helper)
	{
		return helper.GpuUnlockClockAsync().GetAwaiter().GetResult();
	}

	internal static GpuRecoveryMutationResult UnlockCoreClockForRecovery(NetworkHelperClient helper)
	{
		return helper.GpuUnlockClockForRecoveryAsync().GetAwaiter().GetResult();
	}

	internal static Task<bool> UnlockCoreClockAsync(NetworkHelperClient helper)
	{
		return helper.GpuUnlockClockAsync();
	}

	internal static bool SetPowerCap(NetworkHelperClient helper, int pcm)
	{
		return helper.GpuPowerSetAsync(pcm).GetAwaiter().GetResult();
	}

	internal static GpuRecoveryMutationResult RestorePowerCapForRecovery(NetworkHelperClient helper, int pcm)
	{
		return helper.GpuPowerSetForRecoveryAsync(pcm).GetAwaiter().GetResult();
	}

	internal static Task<bool> SetPowerCapAsync(NetworkHelperClient helper, int pcm)
	{
		return helper.GpuPowerSetAsync(pcm);
	}

	internal static int? ReadPowerCapPcm(NetworkHelperClient helper)
	{
		try
		{
			var (flag, num, _, _, _) = helper.GpuPowerGetAsync().GetAwaiter().GetResult();
			return (flag && num > 0) ? new int?(num) : null;
		}
		catch
		{
			return null;
		}
	}

	internal static (bool Ok, string? Via, int Achieved, string? Fail) SetPowerCapVerified(NetworkHelperClient helper, int pcm)
	{
		return helper.GpuPowerSetExAsync(pcm).GetAwaiter().GetResult();
	}

	internal static bool SetMemOffset(NetworkHelperClient helper, int khz)
	{
		return helper.GpuMemClockSetAsync(khz).GetAwaiter().GetResult();
	}

	internal static Task<bool> SetMemOffsetAsync(NetworkHelperClient helper, int khz)
	{
		return helper.GpuMemClockSetAsync(khz);
	}

	internal static Task<bool> PinFanAsync(NetworkHelperClient helper, int pct)
	{
		return helper.GpuFanSetAsync(pct);
	}

	internal static Task<bool> ReleaseFanAsync(NetworkHelperClient helper)
	{
		return helper.GpuFanResetAsync();
	}

	internal static bool AmdResetCoreClock()
	{
		return AmdGpuService.ResetCoreClock();
	}

	internal static bool AmdResetVoltageCap()
	{
		return AmdGpuService.ResetVoltageCap();
	}

	internal static bool AmdSetVoltageDeltaMv(int deltaMv, int anchorMv)
	{
		return AmdGpuService.SetVoltageDeltaMv(deltaMv, anchorMv);
	}

	internal static bool AmdSetCoreClockDeltaMhz(int deltaMhz)
	{
		return AmdGpuService.SetCoreClockDeltaMhz(deltaMhz);
	}

	internal static bool AmdResetTune()
	{
		return AmdGpuService.ResetTune();
	}

	internal static bool AmdResetTuneExceptPower()
	{
		return AmdGpuService.ResetTuneExceptPower();
	}

	internal static bool AmdSetPowerPct(int pct)
	{
		return AmdGpuService.SetPowerPct(pct);
	}

	internal static bool AmdRestorePowerPct(int pct)
	{
		return AmdGpuService.RestorePowerPct(pct);
	}

	internal static void AmdResetWriteVerify()
	{
		AmdGpuService.ResetWriteVerifyCounters();
	}

	internal static (int Checked, int Missed) AmdWriteVerify()
	{
		return AmdGpuService.WriteVerifyCounters;
	}

	internal static bool AmdSetVramFmaxDeltaMhz(int deltaMhz)
	{
		return AmdGpuService.SetVramFmaxDeltaMhz(deltaMhz);
	}

	internal static bool AmdSetFanFlatPct(int pct)
	{
		return AmdGpuService.SetFanFlatPct(pct);
	}

	internal static bool AmdResetVram()
	{
		return AmdGpuService.ResetVram();
	}

	internal static bool AmdResetVramClock()
	{
		return AmdGpuService.ResetVramClock();
	}

	internal static bool AmdResetPower()
	{
		return AmdGpuService.ResetPower();
	}

	internal static bool AmdResetFan()
	{
		return AmdGpuService.ResetFan();
	}

	internal static string AmdSnapshotFan()
	{
		return AmdGpuService.SnapshotFan();
	}

	internal static bool AmdRestoreFan(string snapshot)
	{
		return AmdGpuService.RestoreFan(snapshot);
	}

	internal static bool AmdResetAll()
	{
		return AmdGpuService.ResetAll();
	}
}
