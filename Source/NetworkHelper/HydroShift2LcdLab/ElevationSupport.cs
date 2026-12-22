using System.Security.Principal;

namespace ONYX.HydroShift2LcdLab;

internal static class ElevationSupport
{
	internal static bool IsElevated()
	{
		using WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent();
		return new WindowsPrincipal(windowsIdentity).IsInRole(WindowsBuiltInRole.Administrator) || (windowsIdentity.User?.IsWellKnown(WellKnownSidType.LocalSystemSid) ?? false);
	}
}
