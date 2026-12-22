using System;
using System.IO;
using System.Text;
using Microsoft.Win32;
using ONYX.Shared;

namespace ONYX.App.Services;

// Realtime companion to NvFrameLimiter: RTSS's injected hook throttles a running
// game the moment its profile limit changes, so a cap edited while the game runs
// takes effect immediately instead of at the game's next launch (the driver's
// FRL is read once at device creation.
// Profile layout is RTSS's own INI: Profiles\<exe>.cfg with [Framerate] Limit=N.
internal static class RtssFrameLimiter
{
	internal static string? InstallDir()
	{
		string[] keys = new string[2] { "SOFTWARE\\WOW6432Node\\Unwinder\\RTSS", "SOFTWARE\\Unwinder\\RTSS" };
		foreach (string name in keys)
		{
			try
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(name);
				if (registryKey?.GetValue("InstallDir") is string text && Directory.Exists(Path.Combine(text, "Profiles")))
				{
					return text;
				}
			}
			catch
			{
			}
		}
		return null;
	}

	// "live" only while RTSS is running — RTSS hooks a game at its launch, so a
	// limit written earlier is enforced live exactly for games started under it.
	internal static bool Running()
	{
		try
		{
			System.Diagnostics.Process[] ps = System.Diagnostics.Process.GetProcessesByName("RTSS");
			try
			{
				return ps.Length > 0;
			}
			finally
			{
				foreach (System.Diagnostics.Process p in ps)
				{
					p.Dispose();
				}
			}
		}
		catch
		{
			return false;
		}
	}

	// fps <= 0 removes the limit. Returns true when the profile file changed.
	public static bool SetLimit(string exe, int fps)
	{
		string text = InstallDir();
		if (text == null || exe.Length == 0 || Path.GetFileName(exe) != exe)
		{
			return false;
		}
		try
		{
			string profiles = Path.Combine(text, "Profiles");
			string path = Path.Combine(profiles, exe + ".cfg");
			string ini;
			if (File.Exists(path))
			{
				ini = Encoding.Latin1.GetString(File.ReadAllBytes(path));
			}
			else
			{
				// new profiles start from RTSS's own defaults (same as RTSS's "Add")
				string global = Path.Combine(profiles, "Global");
				ini = (File.Exists(global) ? Encoding.Latin1.GetString(File.ReadAllBytes(global)) : "");
			}
			string updated = RtssIni.Set(ini, "Framerate", "Limit", Math.Max(0, fps).ToString());
			if (updated == ini)
			{
				return false;
			}
			string tmp = path + ".pgtmp";
			File.WriteAllBytes(tmp, Encoding.Latin1.GetBytes(updated));
			File.Move(tmp, path, overwrite: true);
			return true;
		}
		catch (Exception ex)
		{
			LogService.Warn("rtss-frl: set limit " + fps + " failed for " + exe + ": " + ex.GetType().Name + " " + ex.Message);
			return false;
		}
	}
}
