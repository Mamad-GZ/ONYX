using System;

namespace ONYX.App.Services;

public static class AppActions
{
	public static Action? RetryConnections { get; set; }

	public static Action? KickTelegramLeg { get; set; }

	public static Action? TelegramPaired { get; set; }

	public static Action? OpenLogin { get; set; }

	public static Action? VerifyPairing { get; set; }

	public static Action? ReloadForGpuIdentity { get; set; }

	public static Func<string?>? GpuReloadBlocker { get; set; }
}
