using System;
using System.IO;
using System.Security;
using System.Security.Cryptography;

namespace ONYX.HydroShift2LcdLab;

internal static class OnyxHelperPolicy
{
	internal const string TargetIdentity = "1CBE:A021";

	internal const string AuditedHelperVersion = "1.82.8.0";

	internal const string IranExeSha256 = "a36e51cc2420cd9348a3a9bea3c225b0170428c0c01bfe4f700216aec705511b";

	internal const string IranPayloadSha256 = "f8b5fc3ee71cd7a2f793f0d942ded7f27f6390b12a2debfeb8ae027627f19fde";

	internal const string IranFullExeSha256 = "9a5e06b89d89ec3a415980dd2998600a3a2ba3dc14d7bd77cf4a80e237b86df4";

	internal const string IranFullPayloadSha256 = "8f1dc6365588f411bf3dc1958b9876e9e57924f27967175938576fc87195f7d6";

	internal const string GlobalExeSha256 = "9bbf59a85734d9c8d025e13ab429bc62bf9574583fb74a2aabc7ac8cc8145c7a";

	internal const string GlobalPayloadSha256 = "341fc7601484e29f919a06d35618d32ae781c46d15dac1fd5132d35e479398db";

	private const string ExeName = "ONYX.NetworkHelper.exe";

	private const string PayloadName = "ONYX.NetworkHelper.dll";

	internal static bool IsExactHelperName(string name)
	{
		if (!Same(name, "ONYX.NetworkHelper") && !Same(name, "ONYXNetworkHelper"))
		{
			return Same(name, "ONYXGlobalNetworkHelper");
		}
		return true;
	}

	internal static OnyxHelperVerification Evaluate(string exactProcessOrServiceName, string executablePath, string targetIdentity)
	{
		OnyxHelperVerification helperVerification = EvaluateHashes(exactProcessOrServiceName, targetIdentity, "", "");
		if (helperVerification.Reason != "helper_hashes_unavailable")
		{
			return helperVerification;
		}
		if (string.IsNullOrWhiteSpace(executablePath))
		{
			return Refused("helper_path_unavailable");
		}
		try
		{
			if (!IsLocalImagePath(executablePath))
			{
				return Refused("helper_path_invalid");
			}
			string fullPath = Path.GetFullPath(executablePath);
			if (!Same(Path.GetFileName(fullPath), "ONYX.NetworkHelper.exe"))
			{
				return Refused("helper_image_name_mismatch");
			}
			string path = Path.Combine(Path.GetDirectoryName(fullPath), "ONYX.NetworkHelper.dll");
			using FileStream fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
			using FileStream fileStream2 = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
			if (fileStream.Length != 166784 || fileStream2.Length <= 0 || fileStream2.Length > 8388608)
			{
				return Refused("helper_artifact_size_unknown");
			}
			return EvaluateHashes(exactProcessOrServiceName, targetIdentity, Hash(fileStream), Hash(fileStream2));
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is SecurityException || ex is ArgumentException || ex is NotSupportedException || ex is CryptographicException)
		{
			return Refused("helper_files_unavailable");
		}
	}

	internal static OnyxHelperVerification EvaluateHashes(string exactProcessOrServiceName, string targetIdentity, string exeSha256, string payloadSha256)
	{
		OnyxHelperVerification helperVerification = new OnyxHelperVerification
		{
			ExeSha256 = (ValidHash(exeSha256) ? exeSha256.ToLowerInvariant() : ""),
			PayloadSha256 = (ValidHash(payloadSha256) ? payloadSha256.ToLowerInvariant() : "")
		};
		if (!IsExactHelperName(exactProcessOrServiceName))
		{
			helperVerification.Reason = "helper_name_unrecognized";
			return helperVerification;
		}
		if (!Same(targetIdentity, "1CBE:A021"))
		{
			helperVerification.Reason = "helper_target_not_audited";
			return helperVerification;
		}
		if (helperVerification.ExeSha256.Length == 0 || helperVerification.PayloadSha256.Length == 0)
		{
			helperVerification.Reason = "helper_hashes_unavailable";
			return helperVerification;
		}
		if (Same(helperVerification.ExeSha256, "a36e51cc2420cd9348a3a9bea3c225b0170428c0c01bfe4f700216aec705511b") && Same(helperVerification.PayloadSha256, "f8b5fc3ee71cd7a2f793f0d942ded7f27f6390b12a2debfeb8ae027627f19fde"))
		{
			helperVerification.KnownArtifact = "legacy-iran-1.17.0-helper-1.82.8-fast-20261013";
		}
		else if (Same(helperVerification.ExeSha256, "9a5e06b89d89ec3a415980dd2998600a3a2ba3dc14d7bd77cf4a80e237b86df4") && Same(helperVerification.PayloadSha256, "8f1dc6365588f411bf3dc1958b9876e9e57924f27967175938576fc87195f7d6"))
		{
			helperVerification.KnownArtifact = "legacy-iran-1.17.0-helper-1.82.8-full-20261012";
		}
		else
		{
			if (!Same(helperVerification.ExeSha256, "9bbf59a85734d9c8d025e13ab429bc62bf9574583fb74a2aabc7ac8cc8145c7a") || !Same(helperVerification.PayloadSha256, "341fc7601484e29f919a06d35618d32ae781c46d15dac1fd5132d35e479398db"))
			{
				helperVerification.Reason = "helper_artifact_not_audited";
				return helperVerification;
			}
			helperVerification.KnownArtifact = "legacy-global-1.17.0-helper-1.82.8-full-20261012";
		}
		helperVerification.AllowsTarget = true;
		helperVerification.HelperVersion = "1.82.8.0";
		helperVerification.Reason = "audited_helper_has_no_h2_lcd_transport";
		return helperVerification;
	}

	private static bool IsLocalImagePath(string path)
	{
		if (path.Length >= 4 && char.IsLetter(path[0]) && path[1] == ':' && (path[2] == '\\' || path[2] == '/') && path.IndexOf(':', 2) < 0 && path.IndexOf('"') < 0)
		{
			return path.IndexOf('\0') < 0;
		}
		return false;
	}

	private static bool ValidHash(string hash)
	{
		if (hash == null || hash.Length != 64)
		{
			return false;
		}
		foreach (char c in hash)
		{
			if ((c < '0' || c > '9') && (c < 'a' || c > 'f') && (c < 'A' || c > 'F'))
			{
				return false;
			}
		}
		return true;
	}

	private static string Hash(Stream stream)
	{
		using SHA256 sHA = SHA256.Create();
		return BitConverter.ToString(sHA.ComputeHash(stream)).Replace("-", "").ToLowerInvariant();
	}

	private static bool Same(string left, string right)
	{
		return string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
	}

	private static OnyxHelperVerification Refused(string reason)
	{
		return new OnyxHelperVerification
		{
			Reason = reason
		};
	}
}
