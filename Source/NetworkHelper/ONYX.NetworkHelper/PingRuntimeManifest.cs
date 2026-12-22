using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using ONYX.App.Services;

namespace ONYX.NetworkHelper;

internal static class PingRuntimeManifest
{
	private static readonly IReadOnlyDictionary<string, string> Files = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		["driver/OemVista.inf"] = "1327ab3a8c50691f04bea8e2ca356c5b604092a719e219464f8cc4b42e192de9",
		["driver/tap0901.cat"] = "ee062e5ef2743ceab10c64830e4cefe52e35cc1ece85947ac4e61ddd1c0b05f7",
		["driver/tap0901.sys"] = "581dcaace05d5c1ac9512457ff50565aca5d904d2c209bd3fc369ca4d4a0d2b1",
		["libcrypto-3-x64.dll"] = "6d2c2d210a43290020f1ce009bb7982ffff1f2c1ebbfa010d900ae1f460f1295",
		["libpkcs11-helper-1.dll"] = "0f10125b0528792db0876071cf6fd482789c23dc73b14d17a2e198501a194627",
		["libssl-3-x64.dll"] = "cb7857512908a494be0d95f627cb4fff6318794ecc659408fafa5922197ebd9d",
		["LICENSE-OpenVPN.txt"] = "bdc79e56cda498dc959e20f91620836a65c4eeff329d00de1ba2ab146baf087f",
		["openvpn.exe"] = "100c2da3996ddb0da232487cb0bbade3f8289d812370b8efddac7a29f2b45401",
		["sources/openvpn-2.6.23.tar.gz"] = "4041c709162bec1325abf5aa8cf27a255cc477c634b15ee310411c701fc40a96",
		["tapctl.exe"] = "2c8a6b46e1f5252cdef40b8a07a5af3390c3dbb9ee22f27939dff2f487842da6",
		["vcruntime140.dll"] = "c51c64dfb7c445ecf0001f69c27e13299ddcfba0780efa72b866a7487b7491c7"
	};

	public static bool Verify(string root)
	{
		try
		{
			foreach (KeyValuePair<string, string> file in Files)
			{
				FileInfo fileInfo = new FileInfo(Path.Combine(root, file.Key));
				if (!fileInfo.Exists || (fileInfo.Attributes & FileAttributes.ReparsePoint) != 0 || InstallSecurity.IsBroadWritable(fileInfo.GetAccessControl(), out List<string> reasons))
				{
					return false;
				}
				DirectoryInfo directoryInfo = fileInfo.Directory;
				while (directoryInfo != null && directoryInfo.FullName.StartsWith(root, StringComparison.OrdinalIgnoreCase))
				{
					if ((directoryInfo.Attributes & FileAttributes.ReparsePoint) != 0 || InstallSecurity.IsBroadWritable(directoryInfo.FullName, out reasons))
					{
						return false;
					}
					directoryInfo = directoryInfo.Parent;
				}
				using FileStream source = fileInfo.OpenRead();
				if (!Convert.ToHexString(SHA256.HashData(source)).Equals(file.Value, StringComparison.OrdinalIgnoreCase))
				{
					return false;
				}
			}
			return (from x in Directory.EnumerateFiles(root, "*", SearchOption.TopDirectoryOnly)
				where Path.GetExtension(x).Equals(".dll", StringComparison.OrdinalIgnoreCase) || Path.GetExtension(x).Equals(".exe", StringComparison.OrdinalIgnoreCase)
				select x).All((string x) => Files.ContainsKey(Path.GetFileName(x)));
		}
		catch
		{
			return false;
		}
	}
}
