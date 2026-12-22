using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace ONYX.App.Services;

// Built-in ONYX frame limiter. Per-application FPS caps are written directly
// into the NVIDIA display driver settings (DRS "Max Frame Rate") by
// NvFrameLimiter - no third-party tools are used or required.
public sealed class FrameLockHub
{
	private sealed class Entry
	{
		public string Exe = "";      // exe file name, lower (driver profile key)
		public string Path = "";     // last known full path ("" when unknown)
		public string Name = "";     // friendly display name
		public int Fps;              // 0 = uncapped
		public bool On = true;       // master per-app switch
		public bool Game;            // heuristic classification
		public bool Added;           // manually added by user (never auto-purged)
		public bool Live;            // realtime engine enforces this cap (else: driver at launch)
	}

	private static readonly string[] GamePathTokens =
	{
		"STEAMAPPS\\COMMON", "EPIC GAMES\\", "GOG GAMES", "GALAXY\\GAMES", "BATTLE.NET\\", "WARGAMING",
		"RIOT GAMES", "EA APPS\\", "ORIGIN GAMES", "UBISOFT\\", "MICROSOFT FLIGHT SIMULATOR",
	};

	private static readonly string[] GameNameTokens =
	{
		"CALL OF DUTY", "WARZONE", "CYBERPUNK", "WITCHER", "ELDEN RING", "GTAV", "GTAMP",
		"RED DEAD", "FORTNITE", "VALORANT", "LEAGUE OF LEGENDS", "COUNTER-STRIKE", "CS2",
		"ROCKET LEAGUE", "APEX LEGENDS", "PUBG", "DARK SOULS", "SEKIRO", "BATTLEFIELD",
		"GTA5", "BLASPHEMOUS", "MINECRAFT", "OVERWATCH", "DIABLO", "WORLDOFWARCRAFT", "WOW",
	};

	// exact exe names that are known game executables
	private static readonly HashSet<string> GameExeNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"cod.exe", "codw.exe", "cs2.exe", "csgo.exe", "gta5.exe", "gtav.exe", "tlou.exe", "tlou-ii.exe",
		"eldenring.exe", "cyberpunk2077.exe", "fortniteclient-win64-shipping.exe", "valorant.exe",
		"league of legends.exe", "vl.binaries_win64.exe", "apex_legends.exe", "pubg.exe", "tslgame.exe",
		"overwatch.exe", "diablo ii.exe", "wow.exe", "witcher3.exe", "witcher3.exe", "sekiro.exe",
		"dishonored.exe", "tomb.exe", "shadowoftomb.exe",
	};

	private static readonly HashSet<string> IgnoreExes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"explorer.exe", "svchost.exe", "csrss.exe", "wininit.exe", "services.exe", "lsass.exe",
		"dwm.exe", "winlogon.exe", "taskhostw.exe", "runtimebroker.exe", "searchui.exe",
		"searchindexer.exe", "msmpeng.exe", "nissrv.exe", "jusched.exe", "ONYX.exe",
		"ONYX.NetworkHelper.exe", "ONYX.TelegramRelay.exe", "wscript.exe",
	};

	private static readonly string[] SystemPathBits =
	{
		@"\WINDOWS\system32", @"\windows\syswow64", @"\WINDOWS\SYSTEM32", @"\PROGRAM FILES\WINDOWS",
		@"\WINDOWS\TEMP", @"$WIN",
	};

	private static readonly string[] JunkNameBits =
	{
		"unins", "setup", "install", "patch", "crash", "helper", "service", "updater",
		"redist", "vc_", "vcredist", "dotnet", "webview", "dxweb", "prereq", "eac", "bg5", "uecc",
		"easyanticheat", "battlecity", "trust", "gamepad", "launcher.exe", "unreal",
	};

	private bool _deskCleanup;

	private readonly Dictionary<string, Entry> _apps = new Dictionary<string, Entry>(StringComparer.OrdinalIgnoreCase);
	private readonly string _dir;
	private readonly string _file;
	private bool _scanning;
	private string _applyErr = "";
	private static readonly object Gate = new object();

	public FrameLockHub()
	{
		_dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ONYX");
		Directory.CreateDirectory(_dir);
		_file = Path.Combine(_dir, "frame-lock.json");
		Load();
	}

	public void Load()
	{
		try
		{
			if (!File.Exists(_file))
			{
				return;
			}
			using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(_file));
			if (doc.RootElement.TryGetProperty("apps", out JsonElement arr) && arr.ValueKind == JsonValueKind.Array)
			{
				foreach (JsonElement el in arr.EnumerateArray())
				{
					Entry e = new Entry();
					e.Exe = GetStr(el, "exe").ToLowerInvariant();
					e.Path = GetStr(el, "path");
					e.Name = GetStr(el, "name");
					e.Fps = ClampFps(GetInt(el, "fps", 0));
					e.On = GetBool(el, "on", true);
					e.Game = GetBool(el, "game", false);
					e.Added = GetBool(el, "added", false);
					if (e.Exe.Length > 0)
					{
						_apps[e.Exe] = e;
					}
				}
			}
		}
		catch
		{
		}
		// one-time cleanup: desktop (DWM) frame-lock feature removed
		if (_apps.TryGetValue("dwm.exe", out Entry dwm))
		{
			if (dwm.Fps > 0 && dwm.On)
			{
				_deskCleanup = true;
			}
			_apps.Remove("dwm.exe");
			Save();
		}
	}


	public void Save()
	{
		try
		{
			StringBuilder sb = new StringBuilder();
			sb.Append("{\"apps\":[");
			bool first = true;
			foreach (Entry e in _apps.Values)
			{
				if (!first)
				{
					sb.Append(',');
				}
				first = false;
				sb.Append("{\"exe\":").Append(JsonSerializer.Serialize(e.Exe))
					.Append(",\"path\":").Append(JsonSerializer.Serialize(e.Path))
					.Append(",\"name\":").Append(JsonSerializer.Serialize(e.Name))
					.Append(",\"fps\":").Append(e.Fps.ToString(CultureInfo.InvariantCulture))
					.Append(",\"on\":").Append(e.On ? "true" : "false")
					.Append(",\"game\":").Append(e.Game ? "true" : "false")
					.Append(",\"added\":").Append(e.Added ? "true" : "false")
										.Append('}');
			}
			sb.Append("]}");
			File.WriteAllText(_file, sb.ToString());
		}
		catch
		{
		}
	}

	// ---------- driver apply ----------

	private static int ClampFps(int fps)
	{
		if (fps <= 0)
		{
			return 0;
		}
		return Math.Min(1000, fps);
	}

	private void ApplyEntry(Entry e)
	{
		bool cap = e.Fps > 0 && e.On;
		try
		{
			// realtime first: ONYX's own pacing engine (NativeFrameLimiter) edits
			// apply on the very next frame of a running program
			if (cap && NativeFrameLimiter.Apply(e.Exe, e.Fps, e.Path) == NativeFrameLimiter.FlMode.Live)
			{
				_applyErr = "";
				e.Live = true;
				// no driver profile for live entries: the driver cap binds at the
				// program's launch and would freeze stale values on mid-run changes
				try
				{
					NvFrameLimiter.Remove(e.Exe);
				}
				catch
				{
				}
				ClearLegacyRtssLimit(e.Exe);
				return;
			}
			// not live-capable (anti-cheat / 32-bit / engine unavailable):
			// the driver profile is the cap and applies at the program's next launch
			NativeFrameLimiter.Clear(e.Exe);
			e.Live = false;
			int rc = cap ? NvFrameLimiter.Apply(e.Exe, e.Fps) : NvFrameLimiter.Remove(e.Exe);
			if (rc == 0)
			{
				_applyErr = "";
			}
			else
			{
				// surfaced in the tab via "flerr" so a refused driver write is
				// never silently shown as an active cap
				_applyErr = e.Exe + " (rc " + rc + ((NvFrameLimiter.LastError.Length > 0) ? (", " + NvFrameLimiter.LastError) : "") + ")";
				LogService.Warn("flhub: driver " + (cap ? "apply" : "remove") + " failed for " + e.Exe + " fps=" + e.Fps + " rc=" + rc + " err=" + NvFrameLimiter.LastError);
			}
			if (cap)
			{
				ClearLegacyRtssLimit(e.Exe);
			}
		}
		catch (Exception ex)
		{
			_applyErr = e.Exe + " (" + ex.GetType().Name + ")";
			LogService.Warn("flhub: driver " + (cap ? "apply" : "remove") + " threw for " + e.Exe + ": " + ex.GetType().Name + " " + ex.Message);
		}
	}

	internal static bool IsCriticalExe(string exe)
	{
		return IgnoreExes.Contains(exe);
	}

	// Cleanup only: an interim build briefly wrote RTSS profile limits. Frame
	// locking never uses any third-party tool - this just removes our leftovers.
	private static void ClearLegacyRtssLimit(string exe)
	{
		try
		{
			if (RtssFrameLimiter.SetLimit(exe, 0))
			{
				RtssHooks.UpdateProfiles();
			}
		}
		catch
		{
		}
	}

	public void ApplyStored()
	{
		if (_deskCleanup)
		{
			_deskCleanup = false;
			try
			{
				NvFrameLimiter.ApplyGlobal(0); // release any desktop cap left behind by the removed feature
			}
			catch
			{
			}
		}
		if (!NvFrameLimiter.Available())
		{
			return;
		}
		foreach (Entry e in _apps.Values)
		{
			ApplyEntry(e);
		}
	}

	// ---------- app discovery ----------

	private static string FriendlyName(string fullPath)
	{
		try
		{
			string desc = FileVersionInfo.GetVersionInfo(fullPath).FileDescription ?? "";
			if (desc.Length > 0 && !desc.Equals("Application", StringComparison.OrdinalIgnoreCase))
			{
				return desc.Trim();
			}
		}
		catch
		{
		}
		return Path.GetFileNameWithoutExtension(fullPath);
	}

	private static bool LooksLikeGame(string pathOrName)
	{
		string s = pathOrName.ToUpperInvariant();
		foreach (string t in GamePathTokens)
		{
			if (s.Contains(t.ToUpperInvariant()))
			{
				return true;
			}
		}
		foreach (string t in GameNameTokens)
		{
			if (s.Contains(t.ToUpperInvariant()))
			{
				return true;
			}
		}
		try
		{
			string fn = Path.GetFileName(pathOrName);
			if (fn.Length > 0 && GameExeNames.Contains(fn))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private static bool IsSystemPath(string path)
	{
		string s = path.ToLowerInvariant();
		foreach (string b in SystemPathBits)
		{
			if (s.Contains(b.ToLowerInvariant()))
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsJunkExe(string fileName)
	{
		string s = fileName.ToLowerInvariant();
		foreach (string b in JunkNameBits)
		{
			if (s.Contains(b))
			{
				return true;
			}
		}
		return false;
	}

	private void EnsureEntry(string exeName, string fullPath, bool fromGameLib)
	{
		exeName = exeName.ToLowerInvariant();
		if (exeName.Length == 0 || IgnoreExes.Contains(exeName) || IsJunkExe(exeName))
		{
			return;
		}
		if (fullPath.Length > 0 && IsSystemPath(fullPath))
		{
			return;
		}
		if (_apps.TryGetValue(exeName, out Entry existing))
		{
			if (existing.Path.Length == 0 && fullPath.Length > 0)
			{
				existing.Path = fullPath;
			}
			if (fromGameLib || (fullPath.Length > 0 && LooksLikeGame(fullPath)))
			{
				existing.Game = true;
			}
			return;
		}
		Entry e = new Entry
		{
			Exe = exeName,
			Path = fullPath,
			Name = fullPath.Length > 0 ? SafeName(fullPath) : Path.GetFileNameWithoutExtension(exeName),
			Game = fromGameLib || LooksLikeGame(fullPath.Length > 0 ? fullPath : exeName) || GameExeNames.Contains(exeName),
			Fps = 0,
			On = true,
			Added = false,
		};
		_apps[exeName] = e;
	}

	private static string SafeName(string fullPath)
	{
		try
		{
			return FriendlyName(fullPath);
		}
		catch
		{
			return Path.GetFileNameWithoutExtension(fullPath);
		}
	}

	private void ScanRunning()
	{
		Dictionary<string, string> byName = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (Process p in Process.GetProcesses())
		{
			try
			{
				string nm = p.ProcessName.ToLowerInvariant() + ".exe";
				if (IgnoreExes.Contains(nm))
				{
					continue;
				}
				string fp;
				try
				{
					fp = p.MainModule?.FileName ?? "";
				}
				catch
				{
					fp = "";
				}
				if (fp.Length == 0 || !File.Exists(fp) || IsSystemPath(fp))
				{
					continue;
				}
				if (p.SessionId != Process.GetCurrentProcess().SessionId)
				{
					continue;
				}
				byName[nm] = fp;
			}
			catch
			{
			}
			finally
			{
				try
				{
					p.Dispose();
				}
				catch
				{
				}
			}
		}
		foreach (KeyValuePair<string, string> kv in byName)
		{
			EnsureEntry(kv.Key, kv.Value, LooksLikeGame(kv.Value));
		}
	}

	private void ScanRegistry()
	{
		string[] subs =
		{
			@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
			@"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall",
		};
		foreach (RegistryHive hive in new[] { RegistryHive.LocalMachine, RegistryHive.CurrentUser })
		{
			foreach (string sub in subs)
			{
				try
				{
					using RegistryKey root = RegistryKey.OpenBaseKey(hive, RegistryView.Default).OpenSubKey(sub);
					if (root == null)
					{
						continue;
					}
					foreach (string name in root.GetSubKeyNames())
					{
						using RegistryKey k = root.OpenSubKey(name);
						if (k == null)
						{
							continue;
						}
						string dn = (k.GetValue("DisplayName") as string ?? "").Trim();
						if (dn.Length == 0 || dn.StartsWith("KB", StringComparison.Ordinal) || dn.Contains("Update for", StringComparison.OrdinalIgnoreCase))
						{
							continue;
						}
						string exe = ResolveUninstallExe(k, dn);
						if (exe.Length > 0)
						{
							EnsureEntry(Path.GetFileName(exe), exe, LooksLikeGame(exe) || LooksLikeGame(dn));
						}
					}
				}
				catch
				{
				}
			}
		}
	}

	private static string ResolveUninstallExe(RegistryKey k, string displayName)
	{
		string icon = (k.GetValue("DisplayIcon") as string ?? "").Trim().Trim('"');
		int comma = icon.LastIndexOf(',');
		if (comma > 2 && !icon.Substring(0, comma).Contains(":"))
		{
			icon = icon.Substring(0, comma).Trim().Trim('"');
		}
		if (icon.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && File.Exists(icon) && !IsJunkExe(Path.GetFileName(icon)))
		{
			return icon;
		}
		string il = (k.GetValue("InstallLocation") as string ?? "").Trim().Trim('"');
		if (il.Length > 0 && Directory.Exists(il))
		{
			string slug = new string((from ch in displayName.ToLowerInvariant()
				where char.IsLetterOrDigit(ch)
				select ch).ToArray());
			try
			{
				foreach (string f in Directory.EnumerateFiles(il, "*.exe", SearchOption.AllDirectories))
				{
					string fn = Path.GetFileName(f).ToLowerInvariant();
					if (IgnoreExes.Contains(fn) || IsJunkExe(fn))
					{
						continue;
					}
					if (slug.Length > 2 && fn.Contains(slug.Substring(0, Math.Min(slug.Length, 8))))
					{
						return f;
					}
				}
			}
			catch
			{
			}
		}
		return "";
	}

	// Steam / Epic / GOG / Battle.net / Riot library folders
	private void ScanGameLibraries()
	{
		HashSet<string> roots = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		try
		{
			using RegistryKey steam = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Default).OpenSubKey(@"Software\Valve\Steam");
			string steamPath = (steam?.GetValue("SteamPath") as string ?? "").Replace('/', '\\').Trim();
			if (steamPath.Length > 0 && Directory.Exists(steamPath))
			{
				roots.Add(Path.Combine(steamPath, "steamapps", "common"));
				try
				{
					using RegistryKey libs = steam.OpenSubKey("SteamAppPaths");
					if (libs != null)
					{
						foreach (string ln in libs.GetValueNames())
						{
							string lp = libs.GetValue(ln) as string ?? "";
							if (lp.Length > 0)
							{
								roots.Add(Path.Combine(lp.Replace('/', '\\'), "steamapps", "common"));
							}
						}
					}
				}
				catch
				{
				}
				// libraryfolders.vdf fallback
				try
				{
					string vdf = Path.Combine(steamPath, "steamapps", "libraryfolders.vdf");
					if (File.Exists(vdf))
					{
						foreach (string line in File.ReadAllLines(vdf))
						{
							string l = line.Trim();
							if (l.StartsWith("\"path\"", StringComparison.OrdinalIgnoreCase))
							{
								int q1 = l.IndexOf('"', l.IndexOf('"', 1) + 1);
								int q2 = l.IndexOf('"', q1 + 1);
								if (q1 > 0 && q2 > q1)
								{
									string p = l.Substring(q1 + 1, q2 - q1 - 1).Replace("\\\\", "\\").Replace('/', '\\');
									if (p.Length > 2)
									{
										roots.Add(Path.Combine(p, "steamapps", "common"));
									}
								}
							}
						}
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		string pf = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
		string pf86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
		roots.Add(Path.Combine(pf, "Epic Games"));
		roots.Add(Path.Combine(pf86, "Epic Games"));
		roots.Add(Path.Combine(pf86, "GOG Games"));
		roots.Add(Path.Combine(pf86, "GOG Galaxy", "Games"));
		roots.Add(Path.Combine(pf, "Riot Games"));
		roots.Add(Path.Combine(pf86, "Riot Games"));
		roots.Add(Path.Combine(pf, "Battle.net"));
		roots.Add(Path.Combine(pf86, "Battle.net"));
		roots.Add(Path.Combine(pf, "Wargaming.net", "Games"));
		roots.Add(Path.Combine(pf86, "Wargaming.net", "Games"));
		int dirBudget = 140;
		foreach (string rootDir in roots)
		{
			if (dirBudget <= 0)
			{
				break;
			}
			if (!Directory.Exists(rootDir))
			{
				continue;
			}
			try
			{
				foreach (string gameDir in Directory.EnumerateDirectories(rootDir))
				{
					if (dirBudget-- <= 0)
					{
						break;
					}
					string exe = PickPrimaryExe(gameDir);
					if (exe.Length > 0)
					{
						EnsureEntry(Path.GetFileName(exe), exe, true);
					}
				}
			}
			catch
			{
			}
		}
	}

	private static string PickPrimaryExe(string gameDir)
	{
		string slug = new string((from ch in Path.GetFileName(gameDir).ToLowerInvariant()
			where char.IsLetterOrDigit(ch)
			select ch).ToArray());
		List<(string Path, string Slug, long Size)> candidates = new List<(string, string, long)>();
		try
		{
			foreach (string f in Directory.EnumerateFiles(gameDir, "*.exe", SearchOption.TopDirectoryOnly))
			{
				ConsiderExe(f, candidates);
			}
			if (candidates.Count == 0)
			{
				foreach (string sub in Directory.EnumerateDirectories(gameDir))
				{
					string bn = Path.GetFileName(sub).ToLowerInvariant();
					if (bn == "bin" || bn == "win64" || bn == "win32" || bn == "x64" || bn.Contains("shipping") || bn == "launcher")
					{
						foreach (string f in Directory.EnumerateFiles(sub, "*.exe", SearchOption.TopDirectoryOnly))
						{
							ConsiderExe(f, candidates);
						}
					}
				}
			}
		}
		catch
		{
		}
		if (candidates.Count == 0)
		{
			return "";
		}
		foreach ((string p, string s, long sz) in candidates)
		{
			if (slug.Length >= 4 && (s == slug || s.StartsWith(slug.Substring(0, Math.Min(slug.Length, 10))) || slug.StartsWith(s.Substring(0, Math.Min(s.Length, 10)))))
			{
				return p;
			}
		}
		return candidates.OrderByDescending(c => c.Size).First().Path;
	}

	private static void ConsiderExe(string f, List<(string Path, string Slug, long Size)> candidates)
	{
		string fn = Path.GetFileName(f);
		if (IgnoreExes.Contains(fn) || IsJunkExe(fn))
		{
			return;
		}
		long size = 0;
		try
		{
			size = new FileInfo(f).Length;
		}
		catch
		{
		}
		if (size < 200_000)
		{
			return; // tiny stubs are almost never the game
		}
		string s = new string((from ch in fn.ToLowerInvariant()
			where char.IsLetterOrDigit(ch)
			select ch).ToArray());
		candidates.Add((f, s, size));
	}

	public void Scan()
	{
		lock (Gate)
		{
			if (_scanning)
			{
				return;
			}
			_scanning = true;
		}
		try
		{
			ScanGameLibraries();
			ScanRegistry();
			ScanRunning();
			Save();
		}
		finally
		{
			lock (Gate)
			{
				_scanning = false;
			}
		}
	}

	// ---------- commands ----------

	public string Cmd(string key, string payloadJson)
	{
		JsonElement p = default;
		bool has = false;
		try
		{
			if (payloadJson.Length > 0)
			{
				p = JsonDocument.Parse(payloadJson).RootElement;
				has = true;
			}
		}
		catch
		{
		}
		lock (Gate)
		{
			switch (key)
			{
				case "scan":
					Scan();
					break;
				case "set":
				{
					string exe = has ? GetStr(p, "exe").ToLowerInvariant() : "";
					if (exe.Length > 0 && _apps.TryGetValue(exe, out Entry e))
					{
						if (has && p.TryGetProperty("fps", out JsonElement f))
						{
							int fps = 0;
							if (f.ValueKind == JsonValueKind.Number)
							{
								fps = (int)f.GetDouble();
							}
							else if (f.ValueKind == JsonValueKind.String)
							{
								int.TryParse(f.GetString(), out fps);
							}
							e.Fps = ClampFps(fps);
						}
						if (has && p.TryGetProperty("on", out JsonElement o))
						{
							e.On = o.ValueKind == JsonValueKind.True;
						}
						ApplyEntry(e);
						Save();
					}
					break;
				}
				case "remove":
				{
					string exe = has ? GetStr(p, "exe").ToLowerInvariant() : "";
					if (exe.Length > 0 && _apps.TryGetValue(exe, out Entry e))
					{
						try
						{
							NvFrameLimiter.Remove(e.Exe);
						}
						catch
						{
						}
						ClearLegacyRtssLimit(e.Exe);
						_apps.Remove(exe);
						Save();
					}
					break;
				}
				case "addPath":
				{
					string fp = has ? GetStr(p, "path") : "";
					if (fp.Length > 0 && File.Exists(fp))
					{
						// A file the user picked explicitly must always be added: the
						// scan hygiene lists (junk-name / system-path heuristics) used
						// to silently drop the pick so the program never appeared in
						// the list. Only real system-critical executables stay excluded.
						string exe = Path.GetFileName(fp).ToLowerInvariant();
						if (exe.Length == 0 || IgnoreExes.Contains(exe))
						{
							LogService.Warn("flhub: manual add refused for '" + exe + "'");
						}
						else
						{
							if (!_apps.TryGetValue(exe, out Entry e))
							{
								e = new Entry();
								e.Exe = exe;
								_apps[exe] = e;
							}
							e.Added = true;
							e.Path = fp;
							e.Name = SafeName(fp);
							if (LooksLikeGame(fp) || GameExeNames.Contains(exe))
							{
								e.Game = true;
							}
							Save();
						}
					}
					break;
				}
				case "rename":
				{
					string exe = has ? GetStr(p, "exe").ToLowerInvariant() : "";
					string nm = has ? GetStr(p, "name") : "";
					if (exe.Length > 0 && nm.Length > 0 && _apps.TryGetValue(exe, out Entry e))
					{
						e.Name = nm.Length > 60 ? nm.Substring(0, 60) : nm;
						Save();
					}
					break;
				}
			}
		}
		return Open();
	}

	public string Open()
	{
		bool native = NvFrameLimiter.Available();
		string nvErr = native ? "" : NvFrameLimiter.LastError;
		HashSet<string> live = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		try
		{
			foreach (Process pr in Process.GetProcesses())
			{
				try
				{
					live.Add(pr.ProcessName.ToLowerInvariant() + ".exe");
				}
				catch
				{
				}
				finally
				{
					try
					{
						pr.Dispose();
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
		}
		List<Entry> ordered = _apps.Values
			.OrderByDescending(e => e.Fps > 0 && e.On)
			.ThenByDescending(e => e.Game)
			.ThenBy(e => e.Name.ToLowerInvariant())
			.Take(200)
			.ToList();
		StringBuilder sb = new StringBuilder();
		sb.Append("{\"native\":{\"available\":").Append(native ? "true" : "false")
			.Append(",\"engine\":").Append(JsonSerializer.Serialize(native ? "nvidia-drs" : "none"))
			.Append(",\"error\":").Append(JsonSerializer.Serialize(nvErr))
			.Append("},\"scanning\":").Append(_scanning ? "true" : "false")
			.Append(",\"capped\":").Append(ordered.Count(e => e.Fps > 0 && e.On).ToString(CultureInfo.InvariantCulture))
			.Append(",\"flerr\":").Append(JsonSerializer.Serialize(_applyErr))
			.Append(",\"apps\":[");
		bool first = true;
		foreach (Entry e in ordered)
		{
			if (!first)
			{
				sb.Append(',');
			}
			first = false;
			string appKey = AppKey(e);
			if (e.Path.Length > 0)
			{
				try
				{
					AppIconCacheService.Instance.EnsureIcon(appKey, e.Path);
				}
				catch
				{
				}
			}
			sb.Append("{\"exe\":").Append(JsonSerializer.Serialize(e.Exe))
				.Append(",\"path\":").Append(JsonSerializer.Serialize(e.Path))
				.Append(",\"name\":").Append(JsonSerializer.Serialize(e.Name))
				.Append(",\"fps\":").Append(e.Fps.ToString(CultureInfo.InvariantCulture))
				.Append(",\"on\":").Append(e.On ? "true" : "false")
				.Append(",\"game\":").Append(e.Game ? "true" : "false")
				.Append(",\"added\":").Append(e.Added ? "true" : "false")
				.Append(",\"live\":").Append(e.Live ? "true" : "false")
								.Append(",\"running\":").Append(live.Contains(e.Exe) ? "true" : "false")
				.Append(",\"icon\":").Append(JsonSerializer.Serialize(appKey))
				.Append('}');
		}
		sb.Append("]}");
		return sb.ToString();
	}

	private static string AppKey(Entry e)
	{
		string publisher = "";
		try
		{
			if (e.Path.Length > 0 && File.Exists(e.Path))
			{
				publisher = FileVersionInfo.GetVersionInfo(e.Path).CompanyName ?? "";
			}
		}
		catch
		{
		}
		string pub = new string((from ch in publisher.ToLowerInvariant()
			where char.IsLetterOrDigit(ch) || ch == '.'
			select ch).ToArray());
		if (pub.Length > 24)
		{
			pub = pub.Substring(0, 24);
		}
		string hash = "unknown";
		if (e.Path.Length > 0)
		{
			try
			{
				hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(e.Path.ToLowerInvariant()))).Substring(0, 16).ToLowerInvariant();
			}
			catch
			{
			}
		}
		return e.Exe + "|" + hash + "|" + pub;
	}

	private static string GetStr(JsonElement el, string name)
	{
		try
		{
			if (el.ValueKind == JsonValueKind.Object && el.TryGetProperty(name, out JsonElement v) && v.ValueKind == JsonValueKind.String)
			{
				return v.GetString() ?? "";
			}
		}
		catch
		{
		}
		return "";
	}

	private static int GetInt(JsonElement el, string name, int def)
	{
		try
		{
			if (el.TryGetProperty(name, out JsonElement v))
			{
				if (v.ValueKind == JsonValueKind.Number)
				{
					return (int)v.GetDouble();
				}
				if (v.ValueKind == JsonValueKind.String && int.TryParse(v.GetString(), out int x))
				{
					return x;
				}
			}
		}
		catch
		{
		}
		return def;
	}

	private static bool GetBool(JsonElement el, string name, bool def)
	{
		try
		{
			if (el.TryGetProperty(name, out JsonElement v))
			{
				if (v.ValueKind == JsonValueKind.True)
				{
					return true;
				}
				if (v.ValueKind == JsonValueKind.False)
				{
					return false;
				}
			}
		}
		catch
		{
		}
		return def;
	}
}
