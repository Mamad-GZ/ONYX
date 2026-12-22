namespace ONYX.NetworkHelper.Lighting.Transports;

internal interface IHidOverlappedIo
{
	HidIoStart Begin(HidIoKind kind, nint buffer, int length);

	bool Wait(int timeoutMs);

	void Cancel();

	bool Result(out int transferred);

	bool SetFeature(nint buffer, int length, out int win32Error);

	void Close(bool freeMemory);
}
