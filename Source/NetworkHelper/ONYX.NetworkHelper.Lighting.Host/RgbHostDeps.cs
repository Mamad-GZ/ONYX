using System;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

public sealed class RgbHostDeps
{
	public IRgbClock Clock { get; init; } = SystemRgbClock.Instance;

	public IHidEnumerator? HidEnumerator { get; init; }

	public Func<IHidEnumerator?>? HidFactory { get; init; }

	public IGpuI2cBackend? NvBackend { get; init; }

	public Func<IGpuI2cBackend?>? NvFactory { get; init; }

	public Func<SmbusDimmGen, ISmbusBackend?>? SmbusBackend { get; init; }

	public Func<ISmbusMutex?>? SmbusMutex { get; init; }

	public Func<ISmbusTimerScope?>? SmbusTimer { get; init; }

	public IRgbStateStore Store { get; init; }

	public IRgbPowerEvents? Power { get; init; }

	public IRgbDeviceArrival? Arrival { get; init; }

	public IRgbConflictSource? Conflicts { get; init; }

	public IRgbConflictCloser? Closer { get; init; }

	public IRgbFileOps? Files { get; init; }

	public IRgbServiceStartControl? ServiceStart { get; init; }

	public IRgbKillSwitch? Kill { get; init; }

	public IRgbCrashBreaker? Breaker { get; init; }

	public Func<SmbiosInfo>? Smbios { get; init; }

	public Func<ILianLiDongleSource?>? LianLi { get; init; }

	public Func<bool>? LianLiServicePresent { get; init; }

	public Func<Action, IDisposable?>? Every { get; init; }

	internal Func<Func<bool>, IRgbClock, Action<string>, string>? StorageIdentityRunner { get; init; }

	internal Func<IS40GIdentitySource?>? StorageControlSource { get; init; }

	internal RgbNativeIoState NativeIoState { get; init; } = RgbNativeIoState.Shared;

	internal Func<IRgbUsbRecoveryBackend>? UsbRecoveryFactory { get; init; }

	internal IHidEnumerator? CreateHid()
	{
		if (HidFactory == null)
		{
			return HidEnumerator;
		}
		return HidFactory();
	}

	internal IGpuI2cBackend? CreateNv()
	{
		if (NvFactory == null)
		{
			return NvBackend;
		}
		return NvFactory();
	}
}
