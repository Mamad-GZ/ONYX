using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using LibreHardwareMonitor.Hardware;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class IntelGclStartupGuard
{
	private static readonly Lazy<bool> Prepared = new Lazy<bool>(Prepare);

	internal static void EnsureBeforeOpen()
	{
		_ = Prepared.Value;
	}

	internal static bool RequiresGuard(Version? version)
	{
		return version == new Version(1, 2, 291, 0);
	}

	private static bool Prepare()
	{
		string text = Path.Combine(Environment.SystemDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyX());
		if (!File.Exists(text))
		{
			return false;
		}
		FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(text);
		Version version = new Version(versionInfo.FileMajorPart, versionInfo.FileMinorPart, versionInfo.FileBuildPart, versionInfo.FilePrivatePart);
		if (!RequiresGuard(version))
		{
			return false;
		}
		Install(typeof(Computer).Assembly);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(65, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyx());
		defaultInterpolatedStringHandler.AppendFormatted(version);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyY());
		return true;
	}

	internal static void Install(Assembly providerAssembly)
	{
		NativeLibrary.SetDllImportResolver(providerAssembly, (string name, Assembly _, DllImportSearchPath? _) => Resolve(name));
	}

	internal static nint Resolve(string name)
	{
		if (string.Equals(name, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyX(), StringComparison.OrdinalIgnoreCase))
		{
			throw new DllNotFoundException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyy());
		}
		return IntPtr.Zero;
	}
}
