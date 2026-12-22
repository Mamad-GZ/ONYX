using System;
using ONYX.App.Engine;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class NvidiaOwnedGpuRecovery
{
	internal static NvidiaRecoveryLevers Restore(NetworkHelperClient helper, GpuRecoveryState evidence, NvidiaRecoveryLevers levers)
	{
		try
		{
			if (evidence.Vendor != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfO() || !evidence.Matches(GpuInfo.FreshPrimaryPciIdForRecovery(), GpuTuneService.TunedVendorNow(), GpuInfo.CurrentIdentity.Known))
			{
				return levers;
			}
			GpuRecoveryClockResult read = LeverIo.ReadCoreOffsetForRecovery(helper);
			if (!read.HasResponse || read.PhysicalGpuCount.GetValueOrDefault() != 1)
			{
				return levers;
			}
			if (levers.CoreApplied)
			{
				if (!read.Ok)
				{
					return levers;
				}
				if (Math.Abs((long)read.DeltaKhz) > 1000)
				{
					if (!evidence.OwnsOffset(read.DeltaKhz))
					{
						return levers;
					}
					GpuRecoveryMutationResult gpuRecoveryMutationResult = LeverIo.ClearCoreOffsetForRecovery(helper);
					evidence.OutcomeUnknown |= gpuRecoveryMutationResult.OutcomeUnknown;
					read = LeverIo.ReadCoreOffsetForRecovery(helper);
				}
				if (CoreAtZero(read))
				{
					levers = levers with
					{
						CoreApplied = false
					};
					evidence.CoreOffsetKhz = null;
					evidence.AttemptedCoreOffsetKhz = null;
				}
			}
			if (levers.NvLocked && CoreAtZero(read))
			{
				GpuRecoveryMutationResult gpuRecoveryMutationResult2 = LeverIo.UnlockCoreClockForRecovery(helper);
				evidence.OutcomeUnknown |= gpuRecoveryMutationResult2.OutcomeUnknown;
				if (gpuRecoveryMutationResult2.Ok && !gpuRecoveryMutationResult2.OutcomeUnknown)
				{
					levers = levers with
					{
						NvLocked = false
					};
				}
			}
			if (levers.PrevPowerPcm > 0)
			{
				int prevPowerPcm = levers.PrevPowerPcm;
				(bool, int, int, int, int) result = helper.GpuPowerGetAsync().GetAwaiter().GetResult();
				if (!result.Item1)
				{
					return levers;
				}
				if (Math.Abs((long)result.Item2 - (long)prevPowerPcm) > 1000)
				{
					if (!evidence.OwnsPower(result.Item2))
					{
						return levers;
					}
					GpuRecoveryMutationResult gpuRecoveryMutationResult3 = LeverIo.RestorePowerCapForRecovery(helper, prevPowerPcm);
					evidence.OutcomeUnknown |= gpuRecoveryMutationResult3.OutcomeUnknown;
					result = helper.GpuPowerGetAsync().GetAwaiter().GetResult();
				}
				if (result.Item1 && Math.Abs((long)result.Item2 - (long)prevPowerPcm) <= 1000)
				{
					levers = levers with
					{
						PrevPowerPcm = 0
					};
					int? num2 = (evidence.AttemptedPowerCapPcm = null);
					int? powerCapPcm = num2;
					evidence.PowerCapPcm = powerCapPcm;
				}
			}
			if (levers.MemoryApplied)
			{
				GpuRecoveryClockResult result2 = helper.GpuMemClockGetForRecoveryAsync().GetAwaiter().GetResult();
				if (!result2.HasResponse || !result2.Ok || result2.PhysicalGpuCount.GetValueOrDefault() != 1)
				{
					return levers;
				}
				if (Math.Abs((long)result2.DeltaKhz) > 2000)
				{
					if (!evidence.OwnsMemory(result2.DeltaKhz))
					{
						return levers;
					}
					GpuRecoveryMutationResult result3 = helper.GpuMemClockSetForRecoveryAsync(0).GetAwaiter().GetResult();
					evidence.OutcomeUnknown |= result3.OutcomeUnknown;
					result2 = helper.GpuMemClockGetForRecoveryAsync().GetAwaiter().GetResult();
				}
				if (result2.HasResponse && result2.Ok && result2.PhysicalGpuCount.GetValueOrDefault() == 1 && Math.Abs((long)result2.DeltaKhz) <= 2000)
				{
					levers = levers with
					{
						MemoryApplied = false
					};
					int? num2 = (evidence.AttemptedMemoryOffsetKhz = null);
					int? memoryOffsetKhz = num2;
					evidence.MemoryOffsetKhz = memoryOffsetKhz;
				}
			}
		}
		catch (Exception ex)
		{
			evidence.OutcomeUnknown = true;
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EcC() + ex.GetType().Name);
		}
		return levers;
	}

	private static bool CoreAtZero(GpuRecoveryClockResult read)
	{
		if (read.HasResponse && read.Ok && read.PhysicalGpuCount.GetValueOrDefault() == 1)
		{
			return Math.Abs((long)read.DeltaKhz) <= 1000;
		}
		return false;
	}
}
