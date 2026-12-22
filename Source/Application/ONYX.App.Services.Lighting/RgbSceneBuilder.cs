using System;
using ONYX.App.Models;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public static class RgbSceneBuilder
{
	public static RgbSceneDto ForHelper(RgbSettings s, DateTime utcNow)
	{
		RgbScene rgbScene = SceneOf(s);
		DateTime dateTime = DateTime.SpecifyKind(utcNow, DateTimeKind.Utc);
		long premUntil = ToUnix(dateTime.AddDays(7.0));
		RgbSceneDto rgbSceneDto = rgbScene.WithPremUntil(premUntil).ToDto();
		rgbSceneDto.Rev = 0L;
		return rgbSceneDto;
	}

	public static RgbScene SceneOf(RgbSettings? s)
	{
		RgbSceneDto rgbSceneDto = s?.Scene;
		if (rgbSceneDto == null)
		{
			return RgbScene.Default;
		}
		if (RgbSceneValidator.TryParse(new RgbSceneDto
		{
			V = rgbSceneDto.V,
			Rev = 0L,
			On = rgbSceneDto.On,
			SleepOff = rgbSceneDto.SleepOff,
			Looks = rgbSceneDto.Looks,
			DevOn = rgbSceneDto.DevOn,
			Prem = rgbSceneDto.Prem,
			PremUntilUnix = 0L,
			Smooth = rgbSceneDto.Smooth,
			ArgbLeds = rgbSceneDto.ArgbLeds,
			ArgbSegments = rgbSceneDto.ArgbSegments,
			DevOpt = rgbSceneDto.DevOpt,
			Mine = rgbSceneDto.Mine,
			PowerFx = rgbSceneDto.PowerFx,
			SystemPower = rgbSceneDto.SystemPower
		}, DateTime.UnixEpoch, out var scene, out var reason))
		{
			return scene;
		}
		RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExJ() + reason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exj());
		return RgbScene.Default;
	}

	public static RgbSceneDto ForSettings(RgbScene scene)
	{
		RgbSceneDto rgbSceneDto = scene.WithRev(0L).WithPremUntil(0L).ToDto();
		rgbSceneDto.Rev = 0L;
		rgbSceneDto.PremUntilUnix = 0L;
		return rgbSceneDto;
	}

	private static long ToUnix(DateTime utc)
	{
		return new DateTimeOffset(DateTime.SpecifyKind(utc, DateTimeKind.Utc)).ToUnixTimeSeconds();
	}
}
