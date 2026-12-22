namespace ONYX.NetworkHelper.Lighting.Transports;

public static class NvapiStatus
{
	public const int Ok = 0;

	public const int Error = -1;

	public const int NvidiaDeviceNotFound = -6;

	public const int InvalidUserPrivilege = -137;

	public const int MaxPhysicalGpus = 64;

	public const int RefusedDenied = -910001;

	public const int RefusedShape = -910002;

	public const int RefusedCeiling = -910003;

	public const int RefusedBus = -910004;

	public const int SizeOverflow = -910005;

	public const int LibraryMissing = -910006;

	public const int NoInterface = -910007;

	public const int NotInitialized = -910008;

	public const int MalformedInfo = -910009;

	public const int LatencyCutoff = -910010;

	public static bool IsAccessDenied(int status)
	{
		return status == -137;
	}

	public static bool IsTransportRefusal(int status)
	{
		return status <= -900000;
	}
}
