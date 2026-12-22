using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace ONYX.NetworkHelper;

internal static class LocalGpoEngine
{
	internal sealed record Entry(string Key, string Value, int Type, byte[] Data);

	private sealed class Prev
	{
		public int? PrevDword { get; set; }
	}

	private static readonly string GpDir = Path.Combine(Environment.SystemDirectory, "GroupPolicy");

	private static readonly string PolPath = Path.Combine(GpDir, "Machine", "Registry.pol");

	private static readonly string IniPath = Path.Combine(GpDir, "gpt.ini");

	private static readonly string LedgerPath = Path.Combine(SysBackupIo.Dir, "gpo_backup.json");

	private static readonly byte[] Header = new byte[8] { 80, 82, 101, 103, 1, 0, 0, 0 };

	private const string RegistryCse = "{35378EAC-683F-11D2-A89A-00C04FBBCFA2}";

	private const string RegistryTool = "{D02B1F72-3407-48AE-BA88-E8213C6761F1}";

	private static readonly object Gate = new object();

	private static bool _refreshRunning;

	private static bool _refreshPending;

	private static readonly Dictionary<string, long> LastDriftRepair = new Dictionary<string, long>();

	private static Dictionary<string, Prev> LoadLedger()
	{
		return SysBackupIo.LoadOrNew(LedgerPath, () => new Dictionary<string, Prev>());
	}

	private static void SaveLedger(Dictionary<string, Prev> m)
	{
		SysBackupIo.Save(LedgerPath, JsonSerializer.Serialize(m));
	}

	public static bool Holds(string id)
	{
		lock (Gate)
		{
			return LoadLedger().ContainsKey(id);
		}
	}

	public static IReadOnlyList<string> Outstanding()
	{
		lock (Gate)
		{
			return LoadLedger().Keys.ToArray();
		}
	}

	public static bool Set(string id, string subKey, string valueName, int dword)
	{
		lock (Gate)
		{
			try
			{
				List<Entry> list = ReadPol();
				if (list == null)
				{
					HelperLog.Warn("gpo: Registry.pol did not parse cleanly; left untouched");
					return false;
				}
				Dictionary<string, Prev> dictionary = LoadLedger();
				int num = list.FindIndex((Entry e) => Same(e, subKey, valueName));
				if (num >= 0 && IsDword(list[num], dword))
				{
					using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(subKey))
					{
						bool num2 = registryKey?.GetValue(valueName) is int num3 && num3 == dword;
						LastDriftRepair.TryGetValue(id, out var value);
						if (!num2 && (!LastDriftRepair.ContainsKey(id) || Environment.TickCount64 - value >= 600000))
						{
							LastDriftRepair[id] = Environment.TickCount64;
							BumpGptIni();
							FireRefresh();
							HelperLog.Warn("gpo drift: id=" + id + " policy_file_unchanged=true registry_not_seated=true refresh_queued=true repair_cooldown_s=600");
						}
						return true;
					}
				}
				if (num >= 0 && (list[num].Type != 4 || list[num].Data.Length != 4))
				{
					HelperLog.Warn("gpo set refused: " + id + " existing policy is not DWORD");
					return false;
				}
				if (!dictionary.ContainsKey(id))
				{
					dictionary[id] = new Prev
					{
						PrevDword = ((num >= 0 && list[num].Type == 4 && list[num].Data.Length == 4) ? new int?(BitConverter.ToInt32(list[num].Data)) : ((int?)null))
					};
					SaveLedger(dictionary);
				}
				Entry fresh = new Entry(subKey, valueName, 4, BitConverter.GetBytes(dword));
				if (num >= 0)
				{
					list[num] = fresh;
				}
				else
				{
					list.Add(fresh);
				}
				WritePol(list);
				BumpGptIni();
				List<Entry> list2 = ReadPol();
				if (list2 == null || !list2.Any((Entry e) => Same(e, subKey, valueName) && e.Data.SequenceEqual(fresh.Data)))
				{
					HelperLog.Warn("gpo set verify failed " + id);
					return false;
				}
				FireRefresh();
				LastDriftRepair[id] = Environment.TickCount64;
				HelperLog.Info($"gpo set: {id} seated in Registry.pol ({list.Count} entries), refresh queued; OS application not yet confirmed");
				return true;
			}
			catch (Exception ex)
			{
				HelperLog.Warn("gpo set failed " + id + ": " + ex.Message);
				return false;
			}
		}
	}

	public static bool Restore(string id, string subKey, string valueName)
	{
		lock (Gate)
		{
			try
			{
				Dictionary<string, Prev> dictionary = LoadLedger();
				if (!dictionary.TryGetValue(id, out var value))
				{
					return true;
				}
				List<Entry> list = ReadPol();
				if (list == null)
				{
					HelperLog.Warn("gpo: Registry.pol did not parse cleanly; restore skipped");
					return false;
				}
				int num = list.FindIndex((Entry e) => Same(e, subKey, valueName));
				int? prevDword = value.PrevDword;
				if (prevDword.HasValue)
				{
					int valueOrDefault = prevDword.GetValueOrDefault();
					Entry entry = new Entry(subKey, valueName, 4, BitConverter.GetBytes(valueOrDefault));
					if (num >= 0)
					{
						list[num] = entry;
					}
					else
					{
						list.Add(entry);
					}
				}
				else if (num >= 0)
				{
					list.RemoveAt(num);
				}
				if (num >= 0 || value.PrevDword.HasValue)
				{
					WritePol(list);
					BumpGptIni();
					FireRefresh();
				}
				List<Entry> list2 = ReadPol();
				if (list2 != null)
				{
					prevDword = value.PrevDword;
					bool flag;
					if (prevDword.HasValue)
					{
						int expected = prevDword.GetValueOrDefault();
						flag = !list2.Any((Entry e) => Same(e, subKey, valueName) && IsDword(e, expected));
					}
					else
					{
						flag = list2.Any((Entry e) => Same(e, subKey, valueName));
					}
					if (!flag)
					{
						dictionary.Remove(id);
						LastDriftRepair.Remove(id);
						SaveLedger(dictionary);
						HelperLog.Info($"gpo restore: {id} → {value.PrevDword?.ToString() ?? "removed"}; policy file restored, OS application asynchronous");
						return true;
					}
				}
				HelperLog.Warn("gpo restore verification failed id=" + id + "; ledger retained");
				return false;
			}
			catch (Exception ex)
			{
				HelperLog.Warn("gpo restore failed " + id + ": " + ex.Message);
				return false;
			}
		}
	}

	private static bool Same(Entry e, string key, string value)
	{
		if (e.Key.Equals(key, StringComparison.OrdinalIgnoreCase))
		{
			return e.Value.Equals(value, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static bool IsDword(Entry e, int value)
	{
		if (e.Type == 4 && e.Data.Length == 4)
		{
			return BitConverter.ToInt32(e.Data) == value;
		}
		return false;
	}

	private static List<Entry>? ReadPol()
	{
		if (!File.Exists(PolPath))
		{
			return new List<Entry>();
		}
		return Parse(File.ReadAllBytes(PolPath));
	}

	internal static List<Entry>? Parse(byte[] b)
	{
		if (b.Length < 8 || !b.AsSpan(0, 8).SequenceEqual(Header))
		{
			return null;
		}
		List<Entry> list = new List<Entry>();
		int p = 8;
		while (p < b.Length)
		{
			if (!Ch('['))
			{
				return null;
			}
			string text = Str();
			if (text == null || !Ch(';'))
			{
				return null;
			}
			string text2 = Str();
			if (text2 == null || !Ch(';'))
			{
				return null;
			}
			int? num = I();
			if (!num.HasValue || !Ch(';'))
			{
				return null;
			}
			int? num2 = I();
			if (!num2.HasValue || num2 < 0 || !Ch(';') || p + num2 > b.Length)
			{
				return null;
			}
			byte[] data = b.AsSpan(p, num2.Value).ToArray();
			p += num2.Value;
			if (!Ch(']'))
			{
				return null;
			}
			list.Add(new Entry(text, text2, num.Value, data));
		}
		return list;
		bool Ch(char c)
		{
			if (p + 2 > b.Length || b[p] != (byte)c || b[p + 1] != 0)
			{
				return false;
			}
			p += 2;
			return true;
		}
		int? I()
		{
			if (p + 4 > b.Length)
			{
				return null;
			}
			int value = BitConverter.ToInt32(b, p);
			p += 4;
			return value;
		}
		string? Str()
		{
			int num3 = p;
			for (; p + 2 <= b.Length; p += 2)
			{
				if (b[p] == 0 && b[p + 1] == 0)
				{
					string result = Encoding.Unicode.GetString(b, num3, p - num3);
					p += 2;
					return result;
				}
			}
			return null;
		}
	}

	internal static byte[] Serialize(IReadOnlyList<Entry> entries)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter w = new BinaryWriter(memoryStream);
		try
		{
			w.Write(Header);
			foreach (Entry entry in entries)
			{
				S("[");
				S(entry.Key + "\0");
				S(";");
				S(entry.Value + "\0");
				S(";");
				w.Write(entry.Type);
				S(";");
				w.Write(entry.Data.Length);
				S(";");
				w.Write(entry.Data);
				S("]");
			}
			w.Flush();
			return memoryStream.ToArray();
		}
		finally
		{
			if (w != null)
			{
				((IDisposable)w).Dispose();
			}
		}
		void S(string s)
		{
			w.Write(Encoding.Unicode.GetBytes(s));
		}
	}

	private static void WritePol(IReadOnlyList<Entry> entries)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(PolPath));
		string text = PolPath + ".pgtmp";
		File.WriteAllBytes(text, Serialize(entries));
		File.Move(text, PolPath, overwrite: true);
	}

	private static void BumpGptIni()
	{
		string text = (File.Exists(IniPath) ? File.ReadAllText(IniPath) : "[General]\r\nVersion=0\r\n");
		List<string> lines = text.Replace("\r\n", "\n").Split('\n').ToList();
		int num = lines.FindIndex((string l) => l.StartsWith("Version=", StringComparison.OrdinalIgnoreCase));
		int num2;
		if (num >= 0)
		{
			string text2 = lines[num];
			if (int.TryParse(text2.Substring(8, text2.Length - 8).Trim(), out var result))
			{
				num2 = result;
				goto IL_00a8;
			}
		}
		num2 = 0;
		goto IL_00a8;
		IL_00a8:
		int num3 = num2;
		int num4 = (num3 & -65536) | (((num3 & 0xFFFF) + 1) & 0xFFFF);
		if (num >= 0)
		{
			lines[num] = "Version=" + num4;
		}
		else
		{
			lines.Add("Version=" + num4);
		}
		int num5 = lines.FindIndex((string l) => l.StartsWith("gPCMachineExtensionNames=", StringComparison.OrdinalIgnoreCase));
		if (num5 < 0)
		{
			lines.Insert(Math.Max(1, num), "gPCMachineExtensionNames=[{35378EAC-683F-11D2-A89A-00C04FBBCFA2}{D02B1F72-3407-48AE-BA88-E8213C6761F1}]");
		}
		else if (!lines[num5].Contains("{35378EAC-683F-11D2-A89A-00C04FBBCFA2}", StringComparison.OrdinalIgnoreCase))
		{
			lines[num5] += "[{35378EAC-683F-11D2-A89A-00C04FBBCFA2}{D02B1F72-3407-48AE-BA88-E8213C6761F1}]";
		}
		File.WriteAllText(IniPath, string.Join("\r\n", lines.Where((string l, int i) => l.Length > 0 || i < lines.Count - 1)) + "\r\n");
	}

	private static void FireRefresh()
	{
		_refreshPending = true;
		if (_refreshRunning)
		{
			return;
		}
		_refreshRunning = true;
		Task.Run(async () =>
		{
			while (true)
			{
				await Task.Delay(1500).ConfigureAwait(continueOnCapturedContext: false);
				lock (Gate)
				{
					_refreshPending = false;
				}
				Stopwatch sw = Stopwatch.StartNew();
				try
				{
					using Process p = Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "gpupdate.exe"), "/target:computer /wait:-1")
					{
						CreateNoWindow = true,
						UseShellExecute = false
					});
					if (p == null)
					{
						throw new InvalidOperationException("process not started");
					}
					Task finished = p.WaitForExitAsync();
					if (await Task.WhenAny(finished, Task.Delay(60000)).ConfigureAwait(continueOnCapturedContext: false) != finished)
					{
						HelperLog.Warn($"gpo refresh slow: pid={p.Id} elapsed_ms={sw.ElapsedMilliseconds}; another refresh will not overlap");
					}
					await finished.ConfigureAwait(continueOnCapturedContext: false);
					HelperLog.Info($"gpo refresh: exit={p.ExitCode} elapsed_ms={sw.ElapsedMilliseconds} force=false");
				}
				catch (Exception ex)
				{
					HelperLog.Warn($"gpo refresh failed: elapsed_ms={sw.ElapsedMilliseconds} error={ex.Message}; next Windows policy refresh may apply it");
				}
				lock (Gate)
				{
					if (!_refreshPending)
					{
						_refreshRunning = false;
						break;
					}
				}
			}
		});
	}
}
