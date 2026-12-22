using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Microsoft.Win32;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class HelperServiceDiag
{
	internal enum StartFailure
	{
		None,
		NotInstalled,
		Disabled,
		MarkedForDeletion,
		BinaryMissing,
		BinaryInvalid,
		Blocked,
		CrashedOnStart,
		AccessDenied,
		Other
	}

	public static string ServiceName => InstallationIdentity.Current.ServiceName;

	private static string ServiceKey => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvr() + ServiceName;

	internal static StartFailure Classify(int win32)
	{
		switch (win32)
		{
		case 0:
		case 1056:
			return StartFailure.None;
		case 1060:
			return StartFailure.NotInstalled;
		case 1058:
			return StartFailure.Disabled;
		case 1072:
			return StartFailure.MarkedForDeletion;
		case 2:
		case 3:
			return StartFailure.BinaryMissing;
		case 193:
		case 216:
			return StartFailure.BinaryInvalid;
		case 225:
		case 226:
		case 577:
		case 1260:
		case 4551:
			return StartFailure.Blocked;
		case 1053:
		case 1067:
			return StartFailure.CrashedOnStart;
		case 5:
			return StartFailure.AccessDenied;
		default:
			return StartFailure.Other;
		}
	}

	internal static string Token(StartFailure f)
	{
		return f switch
		{
			StartFailure.None => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), 
			StartFailure.NotInstalled => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUz(), 
			StartFailure.Disabled => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ(), 
			StartFailure.MarkedForDeletion => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.buF(), 
			StartFailure.BinaryMissing => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvS(), 
			StartFailure.BinaryInvalid => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvs(), 
			StartFailure.Blocked => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvT(), 
			StartFailure.CrashedOnStart => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvt(), 
			StartFailure.AccessDenied => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvU(), 
			_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cO(), 
		};
	}

	internal static string StartTypeName(int? start)
	{
		return start switch
		{
			null => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj(), 
			0 => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tH(), 
			1 => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu(), 
			2 => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh(), 
			3 => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pr(), 
			4 => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvV(), 
			_ => start.Value.ToString(CultureInfo.InvariantCulture), 
		};
	}

	internal static string? ExePathOf(string? imagePath)
	{
		if (string.IsNullOrWhiteSpace(imagePath))
		{
			return null;
		}
		string text = imagePath.Trim();
		if (text.StartsWith('"'))
		{
			int num = text.IndexOf('"', 1);
			if (num <= 1)
			{
				return text.Trim('"');
			}
			return text.Substring(1, num - 1);
		}
		int num2 = text.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BgN(), StringComparison.OrdinalIgnoreCase);
		if (num2 <= 0)
		{
			return text;
		}
		return text.Substring(0, num2 + 4);
	}

	internal static int? ParseScQueryExitCode(string? scQueryOutput)
	{
		if (string.IsNullOrEmpty(scQueryOutput))
		{
			return null;
		}
		Match match = Regex.Match(scQueryOutput, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvv());
		if (!match.Success || !int.TryParse(match.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var result))
		{
			return null;
		}
		return result;
	}

	internal static string? RegisteredExePath()
	{
		try
		{
			using RegistryKey? registryKey = Registry.LocalMachine.OpenSubKey(ServiceKey);
			string text = registryKey?.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddW(), null, RegistryValueOptions.DoNotExpandEnvironmentNames) as string;
			return ExePathOf((text == null) ? null : Environment.ExpandEnvironmentVariables(text));
		}
		catch
		{
			return null;
		}
	}

	internal static string DescribeConfig()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(ServiceKey);
			if (registryKey == null)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvW();
			}
			string text = registryKey.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddW(), null, RegistryValueOptions.DoNotExpandEnvironmentNames) as string;
			int? start = registryKey.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvw()) as int?;
			int? num = registryKey.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvX()) as int?;
			string text2 = ExePathOf((text == null) ? null : Environment.ExpandEnvironmentVariables(text));
			string value = ((text2 != null) ? (File.Exists(text2) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeX()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(52, 5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvx());
			defaultInterpolatedStringHandler.AppendFormatted(StartTypeName(start));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvY());
			defaultInterpolatedStringHandler.AppendFormatted(text2 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvy());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvZ());
			defaultInterpolatedStringHandler.AppendFormatted((text != null && text.TrimStart().StartsWith('"')) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfi());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvz());
			defaultInterpolatedStringHandler.AppendFormatted((num.HasValue && num.GetValueOrDefault() == 1) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfi());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		catch (Exception ex)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWa() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
		}
	}
}
