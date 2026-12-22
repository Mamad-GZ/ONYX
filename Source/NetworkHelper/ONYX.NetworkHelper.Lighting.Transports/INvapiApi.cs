namespace ONYX.NetworkHelper.Lighting.Transports;

public interface INvapiApi
{
	int Initialize();

	int EnumPhysicalGpus(nint[] handles, out int count);

	int GetPciIdentifiers(nint gpuHandle, out uint deviceId, out uint subSystemId, out uint revisionId, out uint extDeviceId);

	int I2CWriteEx(nint gpuHandle, byte[] info, byte[]? reg, byte[] data);

	int I2CReadEx(nint gpuHandle, byte[] info, byte[]? reg, byte[] data);
}
