using System;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public static class SmbiosReader
{
	private const uint Rsmb = 1381190978u;

	[DllImport("kernel32.dll", SetLastError = true)]
	[DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
	private static extern uint GetSystemFirmwareTable(uint firmwareTableProviderSignature, uint firmwareTableId, [Out] byte[]? firmwareTableBuffer, uint bufferSize);

	public static SmbiosInfo Read()
	{
		RgbHardwareGuard.OnConstruct(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lk());
		try
		{
			uint systemFirmwareTable = GetSystemFirmwareTable(1381190978u, 0u, null, 0u);
			if (systemFirmwareTable == 0 || systemFirmwareTable > 1048576)
			{
				RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ll() + systemFirmwareTable);
				return SmbiosInfo.Empty;
			}
			byte[] array = new byte[systemFirmwareTable];
			uint systemFirmwareTable2 = GetSystemFirmwareTable(1381190978u, 0u, array, systemFirmwareTable);
			if (systemFirmwareTable2 == 0 || systemFirmwareTable2 > systemFirmwareTable)
			{
				RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lm() + systemFirmwareTable2);
				return SmbiosInfo.Empty;
			}
			return SmbiosParser.Parse(array.AsSpan(0, (int)systemFirmwareTable2));
		}
		catch (Exception ex) when (!(ex is RgbHardwareGuardException))
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ln() + ex.GetType().Name);
			return SmbiosInfo.Empty;
		}
	}
}
