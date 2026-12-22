using System;
using System.Diagnostics;
using System.IO;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class ServiceRegistration
{
	internal static string ImagePath(string executable)
	{
		if (string.IsNullOrWhiteSpace(executable) || !Path.IsPathFullyQualified(executable) || executable.IndexOfAny(new char[4] { '"', '\r', '\n', '\0' }) >= 0)
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMM());
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk() + Path.GetFullPath(executable) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk();
	}

	internal static ProcessStartInfo Configure(string scExe, string operation, string service, string executable, string displayName)
	{
		if (!(operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMm()) && !(operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iQ()))
		{
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMN());
		}
		ProcessStartInfo processStartInfo = new ProcessStartInfo(scExe)
		{
			UseShellExecute = false,
			CreateNoWindow = true,
			WindowStyle = ProcessWindowStyle.Hidden
		};
		string[] array = new string[8]
		{
			operation,
			service,
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMn(),
			ImagePath(executable),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvx(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMO(),
			displayName
		};
		foreach (string item in array)
		{
			processStartInfo.ArgumentList.Add(item);
		}
		return processStartInfo;
	}

	internal static bool Matches(string? registered, string executable)
	{
		return string.Equals(registered?.Trim(), ImagePath(executable), StringComparison.OrdinalIgnoreCase);
	}
}
