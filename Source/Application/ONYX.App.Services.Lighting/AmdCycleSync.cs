using System;
using ONYX.Rgb;
using ONYX.Rgb.Drivers;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

internal static class AmdCycleSync
{
	internal const int Fps = 4;

	internal const int IntervalMs = 250;

	private static readonly RgbDevicePlan FreePlan = new RgbDevicePlan
	{
		Kind = RgbOutputKind.Frame,
		Fps = 4,
		Anim = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lR(),
		DutyPct = 25
	};

	private static readonly RgbDevicePlan PremiumPlan = new RgbDevicePlan
	{
		Kind = RgbOutputKind.Frame,
		Fps = 4,
		Anim = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lR(),
		DutyPct = 25,
		Premium = true
	};

	internal static bool Supports(IRgbDevice device)
	{
		if (device is MsiGpuDevice && device.Port is GpuI2cTarget gpuI2cTarget && gpuI2cTarget.Row.Bus == GpuBusType.Amd && gpuI2cTarget.Row.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EB())
		{
			return GpuAllowlist.Contains(gpuI2cTarget.Row);
		}
		return false;
	}

	internal static bool SceneEligible(RgbScene scene, bool premium)
	{
		if (scene.GroupOn(RgbGroup.Gpu))
		{
			if ((object)scene.Power == null && !HasPremium(scene, premium))
			{
				if (scene.LookFor(RgbGroup.Gpu).Fx != 0)
				{
					return !IndependentNative(scene);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	internal static bool IndependentNative(RgbScene scene)
	{
		bool flag = scene.Looks.ContainsKey(RgbWireNames.Group(RgbGroup.Gpu));
		if (flag)
		{
			FreeFx fx = scene.LookFor(RgbGroup.Gpu).Fx;
			flag = ((fx == FreeFx.Breath || fx == FreeFx.Cycle) && !scene.LookFor(RgbGroup.Gpu).UsesRainbow);
		}
		return flag;
	}

	internal static long NextDue(long started, long completed)
	{
		return completed + Math.Max(250L, Math.Max(0L, completed - started) * 4);
	}

	internal static int WaitMs(long now, long due)
	{
		return (int)Math.Clamp(due - now, 1L, 250L);
	}

	internal static bool HasPremium(RgbScene scene, bool premium)
	{
		if (premium && (object)scene.PremDef(scene.PremActive) != null)
		{
			return scene.PremOn(RgbGroup.Gpu);
		}
		return false;
	}

	internal static RgbDevicePlan PlanFor(RgbScene scene, bool premium)
	{
		if (!HasPremium(scene, premium))
		{
			return FreePlan;
		}
		return PremiumPlan;
	}
}
