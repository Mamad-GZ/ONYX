using System.Security.Principal;

namespace ONYX.App.Services;

internal static class ProcessElevation
{
	private static readonly bool _elevated = Compute();

	public static bool IsElevated => _elevated;

	private static bool Compute()
	{
		try
		{
			using WindowsIdentity ntIdentity = WindowsIdentity.GetCurrent();
			return new WindowsPrincipal(ntIdentity).IsInRole(WindowsBuiltInRole.Administrator);
		}
		catch
		{
			return false;
		}
	}
}
