using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security;
using System.Security.Cryptography;
using Microsoft.Win32;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting.AuraDram;

internal static class AuraSdkImage
{
	internal const string Sha256 = "0a94593c8c7f4e1af99abed0afe2803a6d615318ebe96d85529eb232f6a8b0af";

	internal static bool LocalPath(string path)
	{
		if (path.Length > 3 && char.IsLetter(path[0]) && path[1] == ':' && (path[2] == '\\' || path[2] == '/') && !path.Any(char.IsControl))
		{
			return Path.IsPathFullyQualified(path);
		}
		return false;
	}

	internal static FileStream Pin(string path)
	{
		if (!LocalPath(path) || !string.Equals(Path.GetFileName(path), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eaP(), StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eap());
		}
		FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
		try
		{
			long length = fileStream.Length;
			if (length < 1 || length > 4000000 || false || !string.Equals(Convert.ToHexString(SHA256.HashData(fileStream)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eaQ(), StringComparison.OrdinalIgnoreCase))
			{
				throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eaq());
			}
			fileStream.Position = 0L;
			return fileStream;
		}
		catch
		{
			fileStream.Dispose();
			throw;
		}
	}

	internal static string Resolve(IEnumerable<string>? candidates = null)
	{
		if (!Environment.Is64BitProcess)
		{
			throw new FileNotFoundException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eaR());
		}
		if (candidates == null)
		{
			candidates = Candidates();
		}
		foreach (string candidate in candidates)
		{
			if (!LocalPath(candidate))
			{
				continue;
			}
			try
			{
				using (Pin(candidate))
				{
					return candidate;
				}
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException) ? 1 : 0) != 0)
			{
			}
		}
		throw new FileNotFoundException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ear());
	}

	private static IEnumerable<string> Candidates()
	{
		yield return Path.Combine(AppContext.BaseDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eaP());
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		try
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.ClassesRoot, RegistryView.Registry64);
			using RegistryKey registryKey2 = registryKey.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSD() + AuraComApi.ClassId.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSd());
			text = Environment.ExpandEnvironmentVariables(((registryKey2?.GetValue(null) as string) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Trim('"'));
		}
		catch (SecurityException)
		{
		}
		yield return text;
	}
}
