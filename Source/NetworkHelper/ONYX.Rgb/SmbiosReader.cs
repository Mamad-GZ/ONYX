using System;
using System.Runtime.InteropServices;

namespace ONYX.Rgb;

public static class SmbiosReader
{
	private const uint Rsmb = 1381190978u;

	[DllImport("kernel32.dll", SetLastError = true)]
	[DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
	private static extern uint GetSystemFirmwareTable(uint firmwareTableProviderSignature, uint firmwareTableId, [Out] byte[]? firmwareTableBuffer, uint bufferSize);

	public static SmbiosInfo Read()
	{
		RgbHardwareGuard.OnConstruct("SmbiosReader");
		try
		{
			uint systemFirmwareTable = GetSystemFirmwareTable(1381190978u, 0u, null, 0u);
			if (systemFirmwareTable == 0 || systemFirmwareTable > 1048576)
			{
				RgbLog.Once("smbios:size", "smbios: table unavailable size=" + systemFirmwareTable);
				return SmbiosInfo.Empty;
			}
			byte[] array = new byte[systemFirmwareTable];
			uint systemFirmwareTable2 = GetSystemFirmwareTable(1381190978u, 0u, array, systemFirmwareTable);
			if (systemFirmwareTable2 == 0 || systemFirmwareTable2 > systemFirmwareTable)
			{
				RgbLog.Once("smbios:read", "smbios: read failed got=" + systemFirmwareTable2);
				return SmbiosInfo.Empty;
			}
			return SmbiosParser.Parse(array.AsSpan(0, (int)systemFirmwareTable2));
		}
		catch (Exception ex) when (!(ex is RgbHardwareGuardException))
		{
			RgbLog.Once("smbios:ex", "smbios: " + ex.GetType().Name);
			return SmbiosInfo.Empty;
		}
	}
}
