using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public static class LegacyReset
{
	private static readonly Version Boundary = new Version(1, 5, 0);

	private static readonly HashSet<string> Keep = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZw(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwJ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRF(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTI(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQz(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZX()
	};

	public static bool ShouldReset(string? lastRunVersion, string? currentVersion, bool hasLegacyState)
	{
		if (!hasLegacyState)
		{
			return false;
		}
		if (!Version.TryParse(currentVersion, out Version result) || result < Boundary)
		{
			return false;
		}
		if (string.IsNullOrWhiteSpace(lastRunVersion))
		{
			return true;
		}
		if (Version.TryParse(lastRunVersion, out Version result2))
		{
			return result2 < Boundary;
		}
		return true;
	}

	public static bool HasLegacyState(bool isPaired, long telegramId, bool hasAccountFile)
	{
		if (!isPaired && telegramId == 0L)
		{
			return false;
		}
		return true;
	}

	public static void RunIfNeeded(AgentSettingsService settings)
	{
		try
		{
			AgentSettings settings2 = settings.Settings;
			bool hasAccountFile = (object)DeviceTokenStore.Load() != null;
			bool hasLegacyState = HasLegacyState(settings2.IsPaired, settings2.TelegramId, hasAccountFile);
			if (!ShouldReset(settings2.LastRunVersion, AppInfo.ExactVersion, hasLegacyState))
			{
				StampVersion(settings);
			}
			else
			{
				Apply(settings, (settings2.LastRunVersion.Length > 0) ? settings2.LastRunVersion : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZP());
			}
		}
		catch (Exception ex)
		{
			LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZp(), ex);
		}
	}

	public static void Apply(AgentSettingsService settings, string cameFrom)
	{
		try
		{
			_ = settings.Settings;
			bool flag = DeviceTokenStore.Load()?.Complete ?? false;
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZQ() + cameFrom + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZq() + (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZr() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZR()));
			if (!settings.ResetToDefaults())
			{
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZS());
				return;
			}
			settings.Settings.LastRunVersion = AppInfo.ExactVersion;
			settings.Save();
			WipeGeneratedState();
			if (!flag)
			{
				DeviceTokenStore.Clear();
			}
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZs() + (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd()));
		}
		catch (Exception ex)
		{
			LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZp(), ex);
		}
	}

	private static void WipeGeneratedState()
	{
		WipeGeneratedState(MachineProfilePaths.Current);
	}

	internal static void WipeGeneratedState(MachineProfilePaths profile)
	{
		string[] files;
		try
		{
			string roamingDirectory = profile.RoamingDirectory;
			if (Directory.Exists(roamingDirectory))
			{
				files = Directory.GetFiles(roamingDirectory);
				foreach (string f in files)
				{
					if (!Keep.Contains(Path.GetFileName(f)) && !Keep.Any((string k) => Path.GetFileName(f).StartsWith(k + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtX(), StringComparison.OrdinalIgnoreCase)))
					{
						try
						{
							File.Delete(f);
						}
						catch (Exception ex)
						{
							LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZt() + Path.GetFileName(f), ex);
						}
					}
				}
			}
		}
		catch (Exception ex2)
		{
			LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZU(), ex2);
		}
		string localDirectory = profile.LocalDirectory;
		files = new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZu(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZV(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZv()
		};
		foreach (string text in files)
		{
			try
			{
				string path = Path.Combine(localDirectory, text);
				if (File.Exists(path))
				{
					File.Delete(path);
				}
			}
			catch (Exception ex3)
			{
				LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZt() + text, ex3);
			}
		}
		try
		{
			string path2 = Path.Combine(localDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ry());
			if (Directory.Exists(path2))
			{
				Directory.Delete(path2, recursive: true);
			}
		}
		catch (Exception ex4)
		{
			LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZW(), ex4);
		}
	}

	private static void StampVersion(AgentSettingsService settings)
	{
		string exactVersion = AppInfo.ExactVersion;
		if (exactVersion != null && !(settings.Settings.LastRunVersion == exactVersion))
		{
			settings.Settings.LastRunVersion = exactVersion;
			settings.Save();
		}
	}
}
