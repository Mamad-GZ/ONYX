using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Versioning;

namespace ONYX.NetworkHelper;

[SupportedOSPlatform("windows")]
public static class FirewallRuleEngine
{
	private const int NET_FW_ACTION_BLOCK = 0;

	private const int NET_FW_RULE_DIR_OUT = 2;

	private static readonly HashSet<string> CriticalNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"svchost.exe", "services.exe", "lsass.exe", "csrss.exe", "wininit.exe", "winlogon.exe", "smss.exe", "dwm.exe", "explorer.exe", "ntoskrnl.exe",
		"conhost.exe", "system", "system.exe", "wudfhost.exe", "audiodg.exe", "msmpeng.exe", "mpcmdrun.exe", "nissrv.exe", "mpdefendercoreservice.exe", "mpdlpservice.exe",
		"securityhealthservice.exe", "smartscreen.exe", "mssense.exe"
	};

	private static string ProbeRuleName => HelperProtocol.RulePrefix + "helper_probe";

	public static bool IsNeverBlock(string path)
	{
		try
		{
			string fileName = Path.GetFileName(path);
			if (string.IsNullOrEmpty(fileName))
			{
				return true;
			}
			if (fileName.StartsWith("ONYX", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (CriticalNames.Contains(fileName))
			{
				return true;
			}
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
			if (folderPath.Length > 0)
			{
				string fullPath = Path.GetFullPath(path);
				if (fullPath.StartsWith(Path.Combine(folderPath, "System32"), StringComparison.OrdinalIgnoreCase) || fullPath.StartsWith(Path.Combine(folderPath, "SysWOW64"), StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			if (fileName.Contains("xbox", StringComparison.OrdinalIgnoreCase) || fileName.Contains("gamebar", StringComparison.OrdinalIgnoreCase) || fileName.Contains("gaminginput", StringComparison.OrdinalIgnoreCase) || fileName.Contains("gamingservices", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return false;
		}
		catch
		{
			return true;
		}
	}

	private static dynamic? CreatePolicy()
	{
		Type typeFromProgID = Type.GetTypeFromProgID("HNetCfg.FwPolicy2");
		if ((object)typeFromProgID != null)
		{
			return Activator.CreateInstance(typeFromProgID);
		}
		return null;
	}

	public static bool Probe(out string error)
	{
		error = string.Empty;
		string applicationPath = Environment.ProcessPath ?? "C:\\Windows\\System32\\notepad.exe";
		if (!TryAddBlockRule(ProbeRuleName, applicationPath, enabled: false, out error))
		{
			return false;
		}
		TryRemoveRule(ProbeRuleName, out string _);
		return true;
	}

	public static bool TryAddBlockRule(string name, string applicationPath, bool enabled, out string error)
	{
		error = string.Empty;
		try
		{
			dynamic val = CreatePolicy();
			if ((object)val == null)
			{
				error = "fw_com_unavailable";
				return false;
			}
			Type typeFromProgID = Type.GetTypeFromProgID("HNetCfg.FWRule");
			if ((object)typeFromProgID == null)
			{
				error = "fw_rule_type_unavailable";
				return false;
			}
			dynamic val2 = Activator.CreateInstance(typeFromProgID);
			val2.Name = name;
			val2.Description = "ONYX Gaming Mode — outbound block (via Network Helper)";
			val2.ApplicationName = applicationPath;
			val2.Action = 0;
			val2.Direction = 2;
			val2.Enabled = enabled;
			val2.Profiles = int.MaxValue;
			val2.Grouping = "ONYX";
			val.Rules.Add(val2);
			HelperLog.Info($"rule added name='{name}' path='{applicationPath}' dir=out action=block enabled={enabled}");
			return true;
		}
		catch (Exception ex)
		{
			error = $"hr=0x{(uint)ex.HResult:X8} {ex.Message}";
			HelperLog.Warn($"add rule FAILED name='{name}' path='{applicationPath}' {error}");
			return false;
		}
	}

	public static bool TryRemoveRule(string name, out string error)
	{
		error = string.Empty;
		try
		{
			dynamic val = CreatePolicy();
			if ((object)val == null)
			{
				error = "fw_com_unavailable";
				return false;
			}
			val.Rules.Remove(name);
			HelperLog.Info("rule removed name='" + name + "'");
			return true;
		}
		catch (Exception ex)
		{
			error = $"hr=0x{(uint)ex.HResult:X8} {ex.Message}";
			HelperLog.Warn("remove rule '" + name + "' failed: " + error);
			return false;
		}
	}

	public static int RestoreAllHelperRules()
	{
		int num = 0;
		foreach (string item in ListHelperRuleNames())
		{
			if (TryRemoveRule(item, out string _))
			{
				num++;
			}
		}
		if (num > 0)
		{
			HelperLog.Info($"restore_all removed {num} rules");
		}
		return num;
	}

	public static List<(string Name, string Path)> ListHelperRules()
	{
		List<(string, string)> list = new List<(string, string)>();
		try
		{
			dynamic val = CreatePolicy();
			if ((object)val == null)
			{
				return list;
			}
			foreach (dynamic item in val.Rules)
			{
				try
				{
					string text = (string)item.Name;
					if (text.StartsWith(HelperProtocol.RulePrefix, StringComparison.OrdinalIgnoreCase))
					{
						string text2 = ((string)item.ApplicationName) ?? string.Empty;
						if (text2.Length > 0)
						{
							list.Add((text, text2));
						}
					}
				}
				catch
				{
				}
			}
		}
		catch (Exception ex)
		{
			HelperLog.Warn("list rules with path failed: " + ex.Message);
		}
		return list;
	}

	public static List<string> ListHelperRuleNames()
	{
		List<string> list = new List<string>();
		try
		{
			dynamic val = CreatePolicy();
			if ((object)val == null)
			{
				return list;
			}
			foreach (dynamic item in val.Rules)
			{
				try
				{
					string text = (string)item.Name;
					if (text.StartsWith(HelperProtocol.RulePrefix, StringComparison.OrdinalIgnoreCase))
					{
						list.Add(text);
					}
				}
				catch
				{
				}
			}
		}
		catch (Exception ex)
		{
			HelperLog.Warn("enumerate rules failed: " + ex.Message);
		}
		return list;
	}
}
