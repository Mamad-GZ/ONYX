using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace ONYX.NetworkHelper;

[SupportedOSPlatform("windows")]
internal static class RamReleaseEngine
{
	private readonly record struct Cand(uint Pid, string Base, nint Handle, long Ws0, long Priv0, long Faults0, long Cpu0);

	private readonly record struct MemStatus(long Total, long InUse, long Standby, long Free, long Modified, long PageFileSlack);

	private readonly record struct ProcRow(uint Pid, uint ParentPid, string Exe);

	private struct MEMORYSTATUSEX
	{
		public uint dwLength;

		public uint dwMemoryLoad;

		public ulong ullTotalPhys;

		public ulong ullAvailPhys;

		public ulong ullTotalPageFile;

		public ulong ullAvailPageFile;

		public ulong ullTotalVirtual;

		public ulong ullAvailVirtual;

		public ulong ullAvailExtendedVirtual;
	}

	private struct SYSTEM_MEMORY_LIST_INFORMATION
	{
		public nuint ZeroPageCount;

		public nuint FreePageCount;

		public nuint ModifiedPageCount;

		public nuint ModifiedNoWritePageCount;

		public nuint BadPageCount;

		public nuint P0;

		public nuint P1;

		public nuint P2;

		public nuint P3;

		public nuint P4;

		public nuint P5;

		public nuint P6;

		public nuint P7;

		public nuint R0;

		public nuint R1;

		public nuint R2;

		public nuint R3;

		public nuint R4;

		public nuint R5;

		public nuint R6;

		public nuint R7;

		public nuint ModifiedPageCountPageFile;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct PROCESSENTRY32W
	{
		public uint dwSize;

		public uint cntUsage;

		public uint th32ProcessID;

		public nuint th32DefaultHeapID;

		public uint th32ModuleID;

		public uint cntThreads;

		public uint th32ParentProcessID;

		public int pcPriClassBase;

		public uint dwFlags;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string szExeFile;
	}

	private struct PROCESS_MEMORY_COUNTERS
	{
		public uint cb;

		public uint PageFaultCount;

		public nuint PeakWorkingSetSize;

		public nuint WorkingSetSize;

		public nuint QuotaPeakPagedPoolUsage;

		public nuint QuotaPagedPoolUsage;

		public nuint QuotaPeakNonPagedPoolUsage;

		public nuint QuotaNonPagedPoolUsage;

		public nuint PagefileUsage;

		public nuint PeakPagefileUsage;
	}

	private struct PROCESS_MEMORY_COUNTERS_EX2
	{
		public uint cb;

		public uint PageFaultCount;

		public nuint PeakWorkingSetSize;

		public nuint WorkingSetSize;

		public nuint QuotaPeakPagedPoolUsage;

		public nuint QuotaPagedPoolUsage;

		public nuint QuotaPeakNonPagedPoolUsage;

		public nuint QuotaNonPagedPoolUsage;

		public nuint PagefileUsage;

		public nuint PeakPagefileUsage;

		public nuint PrivateUsage;

		public nuint PrivateWorkingSetSize;

		public ulong SharedCommitUsage;
	}

	private struct STORAGE_PROPERTY_QUERY
	{
		public int PropertyId;

		public int QueryType;

		public byte AdditionalParameters;
	}

	private struct DEVICE_SEEK_PENALTY_DESCRIPTOR
	{
		public uint Version;

		public uint Size;

		public byte IncursSeekPenalty;
	}

	private const long OneGiB = 1073741824L;

	private const long MinTrimWorkingSet = 16777216L;

	private const long MinReportFreed = 8388608L;

	private const int MaxReportedApps = 12;

	private const long AutoSkipAvailAbove = 17179869184L;

	private const int IdleSampleMs = 1500;

	private const double IdleMaxCpuPercent = 5.0;

	private const double IdleMaxFaultsPerSec = 50.0;

	private const long FlushMinModified = 134217728L;

	private const long PagefileMinSlack = 268435456L;

	private const int AfterPollMs = 250;

	private const int AfterMinMs = 1000;

	private const int AfterMaxMs = 3000;

	private const int FollowUpMs = 10000;

	private const double RegrowSkipRatio = 0.6;

	private const int DedupeWindowMs = 5000;

	private static readonly object Gate = new object();

	private static RamReleaseDto? _last;

	private static string _lastSig = string.Empty;

	private static long _lastTick;

	private static readonly HashSet<string> Protected = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"System", "Registry", "Secure System", "Memory Compression", "smss", "csrss", "wininit", "winlogon", "services", "lsass",
		"LsaIso", "svchost", "dwm", "explorer", "fontdrvhost", "sihost", "ctfmon", "TextInputHost", "ShellExperienceHost", "StartMenuExperienceHost",
		"SearchHost", "SearchApp", "SearchIndexer", "RuntimeBroker", "ApplicationFrameHost", "taskhostw", "dllhost", "conhost", "WmiPrvSE", "SecurityHealthSystray",
		"SecurityHealthService", "MsMpEng", "NisSrv", "audiodg", "AggregatorHost", "CrossDeviceService", "spoolsv", "nvcontainer", "NVDisplay.Container", "NVIDIA Overlay",
		"NVIDIA Share", "NVIDIA Web Helper", "nvsphelper64", "RadeonSoftware", "AMDRSServ", "AMDRSSrcExt", "amdow", "atieclxx", "atiesrxx", "IntelGraphicsSoftware",
		"igfxEM", "igfxCUIService", "GameOverlayUI", "EOSOverlayRenderer", "EpicOnlineServices", "ONYX", "ONYX.NetworkHelper", "ffmpeg", "PresentMon", "PresentMon64",
		"obs64", "obs32", "Streamlabs OBS", "XSplit.Core", "GameBarFTServer", "AnyDesk", "TeamViewer", "RustDesk", "parsecd"
	};

	private static readonly string[] ProtectedPrefixes = new string[16]
	{
		"EasyAntiCheat", "BEService", "BattlEye", "BEDaisy", "FACEIT", "vgc", "vgtray", "vgk", "PnkBstr", "SGuard",
		"xigncode", "GameGuard", "nProtect", "ACE-", "AntiCheat", "EAAntiCheat"
	};

	private static readonly string[] RealtimePrefixes = new string[21]
	{
		"SteelSeries", "Sonar", "Voicemeeter", "Nahimic", "Razer", "Rz", "lghub", "LGHUB", "Logi", "Corsair",
		"iCUE", "Medal", "Bandicam", "Fraps", "Action", "Elgato", "WaveLink", "WavesSvc", "Radeon", "AMD",
		"Intel"
	};

	private static readonly HashSet<string> NoDescendSeeds = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "explorer", "services", "svchost", "wininit", "winlogon", "userinit", "smss", "csrss", "System" };

	private static readonly string RegrowPath = Path.Combine(SysBackupIo.Dir, "ram_regrow.json");

	private static readonly object RegrowGate = new object();

	private const int SystemMemoryListInformation = 80;

	private const uint TH32CS_SNAPPROCESS = 2u;

	private const uint PROCESS_QUERY_LIMITED_INFORMATION = 4096u;

	private const uint PROCESS_SET_QUOTA = 256u;

	private const int ERROR_ACCESS_DENIED = 5;

	private const uint FILE_SHARE_READ = 1u;

	private const uint FILE_SHARE_WRITE = 2u;

	private const uint OPEN_EXISTING = 3u;

	private const uint IOCTL_STORAGE_QUERY_PROPERTY = 2954240u;

	private const int StorageDeviceSeekPenaltyProperty = 7;

	internal static bool ShouldSkipAuto(long total, long inUse)
	{
		if (total > 0)
		{
			return total - inUse >= 17179869184L;
		}
		return false;
	}

	public static RamReleaseDto Release(IReadOnlyList<int>? excludePids, IReadOnlyList<int>? flatPids, IReadOnlyList<string>? excludeNames, bool manual, string? nonce = null)
	{
		lock (Gate)
		{
			string text = Signature(excludeNames, manual, nonce);
			if (_last != null && _lastSig == text && Environment.TickCount64 - _lastTick < 5000)
			{
				HelperLog.Info("ram: identical release requested again within 5s — returning the previous result");
				return _last;
			}
			Stopwatch stopwatch = Stopwatch.StartNew();
			RamReleaseDto ramReleaseDto = new RamReleaseDto
			{
				Nonce = (nonce ?? string.Empty)
			};
			MemStatus memStatus = ReadStatus();
			ramReleaseDto.Total = memStatus.Total;
			ramReleaseDto.StandbyBefore = memStatus.Standby;
			ramReleaseDto.FreeBefore = memStatus.Free;
			ramReleaseDto.ModifiedBefore = memStatus.Modified;
			bool? flag = SystemDriveHasSeekPenalty();
			bool flag2 = memStatus.PageFileSlack >= 268435456;
			if (!manual && ShouldSkipAuto(memStatus.Total, memStatus.InUse))
			{
				long before = (ramReleaseDto.After = memStatus.InUse);
				ramReleaseDto.Before = before;
				ramReleaseDto.Note = "not-needed";
				ramReleaseDto.Ms = (int)stopwatch.ElapsedMilliseconds;
				HelperLog.Info($"ram: session release skipped — available {Mb(memStatus.Total - memStatus.InUse)} MB (≥ {Mb(17179869184L)} MB); free {Mb(memStatus.Free)} MB, standby {Mb(memStatus.Standby)} MB");
				return ramReleaseDto;
			}
			string error;
			string value;
			if (memStatus.Total > 0 && memStatus.Standby > 1073741824 && flag != true && (double)(memStatus.Total - memStatus.InUse) / (double)memStatus.Total < 0.15)
			{
				bool flag3 = HwOptEngine.PurgeLowPriorityStandbyList(out error);
				MemStatus memStatus2 = ReadStatus();
				if (memStatus2.Free >= 0 && memStatus2.Free < 1073741824)
				{
					ramReleaseDto.Purged = HwOptEngine.PurgeStandbyList(out error);
					value = (ramReleaseDto.Purged ? "ok(full)" : "failed");
				}
				else
				{
					ramReleaseDto.Purged = flag3;
					value = (flag3 ? "ok(low-priority)" : "failed");
				}
			}
			else if (memStatus.Standby < 0)
			{
				value = "unavailable(list-read-failed)";
			}
			else
			{
				value = ((flag == true) ? "skipped-hdd" : "not-needed");
			}
			List<ProcRow> list = Snapshot();
			HashSet<uint> hashSet = new HashSet<uint>
			{
				0u,
				4u,
				(uint)Environment.ProcessId
			};
			if (excludePids != null)
			{
				foreach (int excludePid in excludePids)
				{
					if (excludePid > 0)
					{
						hashSet.Add((uint)excludePid);
					}
				}
			}
			HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			if (excludeNames != null)
			{
				foreach (string excludeName in excludeNames)
				{
					string text2 = BaseName(excludeName);
					if (text2.Length > 0)
					{
						hashSet2.Add(text2);
					}
				}
			}
			foreach (ProcRow item in list)
			{
				if (hashSet2.Contains(BaseName(item.Exe)))
				{
					hashSet.Add(item.Pid);
				}
			}
			AddDescendants(list, hashSet);
			if (flatPids != null)
			{
				foreach (int flatPid in flatPids)
				{
					if (flatPid > 0)
					{
						hashSet.Add((uint)flatPid);
					}
				}
			}
			Dictionary<string, List<double>> regrow = LoadRegrow();
			List<Cand> list2 = new List<Cand>();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			foreach (ProcRow item2 in list)
			{
				if (hashSet.Contains(item2.Pid))
				{
					num++;
					continue;
				}
				string text3 = BaseName(item2.Exe);
				if (text3.Length == 0 || hashSet2.Contains(text3) || Protected.Contains(text3) || HasProtectedPrefix(text3))
				{
					num2++;
					continue;
				}
				if (!ProcessIdToSessionId(item2.Pid, out var sessionId) || sessionId == 0)
				{
					num2++;
					continue;
				}
				if (!manual && ShouldSkipRegrower(regrow, text3))
				{
					num5++;
					continue;
				}
				nint num8 = OpenProcess(4352u, inheritHandle: false, item2.Pid);
				if (num8 == IntPtr.Zero)
				{
					if (Marshal.GetLastWin32Error() == 5)
					{
						num6++;
					}
					else
					{
						num7++;
					}
					continue;
				}
				bool flag4 = false;
				try
				{
					if (!SameImage(num8, text3))
					{
						num++;
						continue;
					}
					if (!ReadMem(num8, out var ws, out var privWs, out var faults))
					{
						num7++;
						continue;
					}
					if (Math.Max(ws, privWs) < 16777216)
					{
						num3++;
						continue;
					}
					list2.Add(new Cand(item2.Pid, text3, num8, ws, privWs, faults, CpuTime100ns(num8)));
					flag4 = true;
				}
				finally
				{
					if (!flag4)
					{
						CloseHandle(num8);
					}
				}
			}
			if (list2.Count > 0)
			{
				Thread.Sleep(1500);
			}
			double num9 = 1.5;
			int num10 = Math.Max(1, Environment.ProcessorCount);
			ramReleaseDto.Before = ReadStatus().InUse;
			Dictionary<string, long> dictionary = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
			List<(uint, string, long)> list3 = new List<(uint, string, long)>();
			List<string> list4 = new List<string>();
			int num11 = 0;
			foreach (Cand item3 in list2)
			{
				try
				{
					if (!ReadMem(item3.Handle, out var ws2, out var privWs2, out var faults2))
					{
						num7++;
						continue;
					}
					long num12 = CpuTime100ns(item3.Handle);
					double num13 = (double)(faults2 - item3.Faults0) / num9;
					if ((double)(num12 - item3.Cpu0) / 10000.0 / (num9 * 1000.0) / (double)num10 * 100.0 > 5.0 || num13 > 50.0)
					{
						num4++;
						if (list4.Count < 8 && !list4.Contains(item3.Base))
						{
							list4.Add(item3.Base);
						}
					}
					else if (!EmptyWorkingSet(item3.Handle))
					{
						num7++;
					}
					else
					{
						ReadMem(item3.Handle, out var ws3, out var privWs3, out var _);
						long num14 = ((privWs2 > 0 && privWs3 >= 0) ? Math.Max(0L, privWs2 - privWs3) : Math.Max(0L, ws2 - ws3));
						num11++;
						dictionary[item3.Base] = (dictionary.TryGetValue(item3.Base, out var value2) ? (value2 + num14) : num14);
						list3.Add((item3.Pid, item3.Base, ws2));
					}
				}
				finally
				{
					CloseHandle(item3.Handle);
				}
			}
			MemStatus memStatus3 = ReadStatus();
			string value3;
			if ((num11 > 0 && memStatus3.Modified >= 134217728 && flag != true) & flag2)
			{
				ramReleaseDto.Flushed = HwOptEngine.FlushModifiedList(out error);
				value3 = (ramReleaseDto.Flushed ? $"ok({Mb(memStatus3.Modified)} MB)" : "failed");
			}
			else if (num11 != 0)
			{
				if (memStatus3.Modified < 0)
				{
					value3 = "unavailable";
				}
				else if (flag == true)
				{
					value3 = "skipped-hdd";
				}
				else
				{
					value3 = ((!flag2) ? "skipped-no-pagefile" : "not-needed");
				}
			}
			else
			{
				value3 = "nothing-trimmed";
			}
			long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
			long num15 = long.MaxValue;
			int num16 = 0;
			MemStatus memStatus4 = memStatus3;
			long num17;
			do
			{
				Thread.Sleep(250);
				memStatus4 = ReadStatus();
				if (memStatus4.InUse < num15 - 4194304)
				{
					num15 = memStatus4.InUse;
					num16 = 0;
				}
				else
				{
					num16++;
				}
				num17 = stopwatch.ElapsedMilliseconds - elapsedMilliseconds;
			}
			while (num17 < 3000 && (num17 < 1000 || num16 < 2));
			ramReleaseDto.After = Math.Min(num15, memStatus4.InUse);
			ramReleaseDto.StandbyAfter = memStatus4.Standby;
			ramReleaseDto.FreeAfter = memStatus4.Free;
			ramReleaseDto.ModifiedAfter = memStatus4.Modified;
			ramReleaseDto.Trimmed = num11;
			ramReleaseDto.SkippedExcluded = num;
			ramReleaseDto.SkippedProtected = num2;
			ramReleaseDto.SkippedSmall = num3;
			ramReleaseDto.SkippedActive = num4;
			ramReleaseDto.SkippedRegrow = num5;
			ramReleaseDto.Denied = num6;
			ramReleaseDto.Skipped = num + num2 + num3 + num4 + num5;
			ramReleaseDto.Failed = num7;
			ramReleaseDto.Ms = (int)stopwatch.ElapsedMilliseconds;
			ramReleaseDto.Apps = (from kv in (from kv in dictionary
					where kv.Value >= 8388608
					orderby kv.Value descending
					select kv).Take(12)
				select new RamAppDto
				{
					Name = kv.Key,
					Freed = kv.Value
				}).ToList();
			HelperLog.Info($"ram: {(manual ? "manual" : "session")} release — in-use {Mb(ramReleaseDto.Before)}→{Mb(ramReleaseDto.After)} MB of {Mb(ramReleaseDto.Total)} (trimmed={num11} excluded={num} protected={num2} small={num3} active={num4}{((list4.Count > 0) ? ("[" + string.Join(",", list4) + "]") : "")} regrow={num5} denied={num6} failed={num7}; standby {Mb(memStatus.Standby)}→{Mb(memStatus4.Standby)} MB, free {Mb(memStatus.Free)}→{Mb(memStatus4.Free)} MB, modified {Mb(memStatus3.Modified)}→{Mb(memStatus4.Modified)} MB; purge={value}, flush={value3}; {ramReleaseDto.Ms}ms)");
			_last = ramReleaseDto;
			_lastSig = text;
			_lastTick = Environment.TickCount64;
			if (list3.Count > 0)
			{
				(uint Pid, string Base, long WsBefore)[] rows = list3.ToArray();
				long inUseDrop = ramReleaseDto.Before - ramReleaseDto.After;
				Task.Run(async () =>
				{
					try
					{
						await Task.Delay(10000).ConfigureAwait(continueOnCapturedContext: false);
						FollowUp(rows, inUseDrop);
					}
					catch (Exception ex)
					{
						HelperLog.Warn("ram: follow-up failed " + ex.GetType().Name);
					}
				});
			}
			return ramReleaseDto;
		}
	}

	private static string Signature(IReadOnlyList<string>? names, bool manual, string? nonce)
	{
		return string.Join(",", (names ?? Array.Empty<string>()).Select(BaseName).OrderBy((string x) => x, StringComparer.OrdinalIgnoreCase)) + "|" + (manual ? "m" : "s") + "|" + (nonce ?? string.Empty);
	}

	private static long Mb(long b)
	{
		return b >> 20;
	}

	private static string BaseName(string? exe)
	{
		string text = (exe ?? string.Empty).Trim();
		if (text.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
		{
			string text2 = text;
			text = text2.Substring(0, text2.Length - 4);
		}
		return text;
	}

	private static bool HasProtectedPrefix(string b)
	{
		string[] protectedPrefixes = ProtectedPrefixes;
		foreach (string value in protectedPrefixes)
		{
			if (b.StartsWith(value, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		protectedPrefixes = RealtimePrefixes;
		foreach (string value2 in protectedPrefixes)
		{
			if (b.StartsWith(value2, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private static bool SameImage(nint h, string snapshotBase)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			uint size = (uint)stringBuilder.Capacity;
			if (!QueryFullProcessImageNameW(h, 0u, stringBuilder, ref size))
			{
				return false;
			}
			return string.Equals(BaseName(Path.GetFileName(stringBuilder.ToString(0, (int)size))), snapshotBase, StringComparison.OrdinalIgnoreCase);
		}
		catch
		{
			return false;
		}
	}

	private static Dictionary<string, List<double>> LoadRegrow()
	{
		lock (RegrowGate)
		{
			try
			{
				if (!File.Exists(RegrowPath))
				{
					return new Dictionary<string, List<double>>(StringComparer.OrdinalIgnoreCase);
				}
				Dictionary<string, List<double>> dictionary = JsonSerializer.Deserialize(File.ReadAllText(RegrowPath), HelperJsonContext.Default.DictionaryStringListDouble);
				return (dictionary == null) ? new Dictionary<string, List<double>>(StringComparer.OrdinalIgnoreCase) : new Dictionary<string, List<double>>(dictionary, StringComparer.OrdinalIgnoreCase);
			}
			catch
			{
				return new Dictionary<string, List<double>>(StringComparer.OrdinalIgnoreCase);
			}
		}
	}

	private static void SaveRegrow(Dictionary<string, List<double>> d)
	{
		lock (RegrowGate)
		{
			try
			{
				SysBackupIo.Save(RegrowPath, JsonSerializer.Serialize(d, HelperJsonContext.Default.DictionaryStringListDouble));
			}
			catch (Exception ex)
			{
				HelperLog.Warn("ram: regrow memory not saved: " + ex.Message);
			}
		}
	}

	private static bool ShouldSkipRegrower(Dictionary<string, List<double>> regrow, string b)
	{
		if (regrow.TryGetValue(b, out List<double> value) && value.Count >= 2)
		{
			List<double> list = value;
			if (list[list.Count - 1] >= 0.6)
			{
				List<double> list2 = value;
				return list2[list2.Count - 2] >= 0.6;
			}
		}
		return false;
	}

	private static void FollowUp((uint Pid, string Base, long WsBefore)[] rows, long inUseDrop)
	{
		Dictionary<string, (long, long)> dictionary = new Dictionary<string, (long, long)>(StringComparer.OrdinalIgnoreCase);
		for (int i = 0; i < rows.Length; i++)
		{
			(uint, string, long) tuple = rows[i];
			nint num = OpenProcess(4096u, inheritHandle: false, tuple.Item1);
			if (num == IntPtr.Zero)
			{
				continue;
			}
			try
			{
				if (SameImage(num, tuple.Item2) && ReadMem(num, out var ws, out var _, out var _))
				{
					(long, long) tuple2 = (dictionary.TryGetValue(tuple.Item2, out var value) ? value : (0L, 0L));
					dictionary[tuple.Item2] = (tuple2.Item1 + tuple.Item3, tuple2.Item2 + ws);
				}
			}
			finally
			{
				CloseHandle(num);
			}
		}
		if (dictionary.Count == 0)
		{
			return;
		}
		Dictionary<string, List<double>> dictionary2 = LoadRegrow();
		long num2 = 0L;
		long num3 = 0L;
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, (long, long)> item in dictionary.OrderByDescending((KeyValuePair<string, (long before, long now)> kv) => kv.Value.before))
		{
			num2 += item.Value.Item1;
			num3 += item.Value.Item2;
			double num4 = ((item.Value.Item1 > 0) ? Math.Min(1.0, (double)item.Value.Item2 / (double)item.Value.Item1) : 0.0);
			if (!dictionary2.TryGetValue(item.Key, out var value2))
			{
				value2 = (dictionary2[item.Key] = new List<double>());
			}
			value2.Add(Math.Round(num4, 2));
			if (value2.Count > 3)
			{
				value2.RemoveRange(0, value2.Count - 3);
			}
			if (list.Count < 10)
			{
				list.Add($"{item.Key} {(int)(num4 * 100.0)}%");
			}
		}
		SaveRegrow(dictionary2);
		MemStatus memStatus = ReadStatus();
		HelperLog.Info($"ram: +10s — trimmed apps hold {Mb(num3)} of {Mb(num2)} MB again ({string.Join(", ", list)}); in-use now {Mb(memStatus.InUse)} MB (release drop was {Mb(inUseDrop)} MB)");
	}

	private static MemStatus ReadStatus()
	{
		MEMORYSTATUSEX buffer = new MEMORYSTATUSEX
		{
			dwLength = (uint)Marshal.SizeOf<MEMORYSTATUSEX>()
		};
		long total = 0L;
		long inUse = 0L;
		long pageFileSlack = 0L;
		if (GlobalMemoryStatusEx(ref buffer))
		{
			total = (long)buffer.ullTotalPhys;
			inUse = (long)(buffer.ullTotalPhys - buffer.ullAvailPhys);
			pageFileSlack = (long)(buffer.ullTotalPageFile - buffer.ullTotalPhys);
		}
		long standby = -1L;
		long free = -1L;
		long modified = -1L;
		try
		{
			HwOptEngine.EnablePrivilege("SeProfileSingleProcessPrivilege");
			SYSTEM_MEMORY_LIST_INFORMATION info = default;
			int length = Marshal.SizeOf<SYSTEM_MEMORY_LIST_INFORMATION>();
			if (NtQuerySystemInformation(80, ref info, length, out var _) == 0)
			{
				int systemPageSize = Environment.SystemPageSize;
				free = ((long)info.ZeroPageCount + (long)info.FreePageCount) * systemPageSize;
				standby = ((long)info.P0 + (long)info.P1 + (long)info.P2 + (long)info.P3 + (long)info.P4 + (long)info.P5 + (long)info.P6 + (long)info.P7) * systemPageSize;
				modified = ((long)info.ModifiedPageCount + (long)info.ModifiedNoWritePageCount) * systemPageSize;
			}
		}
		catch
		{
		}
		return new MemStatus(total, inUse, standby, free, modified, pageFileSlack);
	}

	private static bool ReadMem(nint h, out long ws, out long privWs, out long faults)
	{
		ws = 0L;
		privWs = -1L;
		faults = 0L;
		PROCESS_MEMORY_COUNTERS_EX2 counters = new PROCESS_MEMORY_COUNTERS_EX2
		{
			cb = (uint)Marshal.SizeOf<PROCESS_MEMORY_COUNTERS_EX2>()
		};
		if (GetProcessMemoryInfoEx2(h, out counters, counters.cb))
		{
			ws = (long)counters.WorkingSetSize;
			privWs = (long)counters.PrivateWorkingSetSize;
			faults = counters.PageFaultCount;
			return true;
		}
		PROCESS_MEMORY_COUNTERS counters2 = new PROCESS_MEMORY_COUNTERS
		{
			cb = (uint)Marshal.SizeOf<PROCESS_MEMORY_COUNTERS>()
		};
		if (!GetProcessMemoryInfo(h, out counters2, counters2.cb))
		{
			return false;
		}
		ws = (long)counters2.WorkingSetSize;
		faults = counters2.PageFaultCount;
		return true;
	}

	private static long CpuTime100ns(nint h)
	{
		if (!GetProcessTimes(h, out var _, out var _, out var kernel, out var user))
		{
			return 0L;
		}
		return kernel + user;
	}

	private static List<ProcRow> Snapshot()
	{
		List<ProcRow> list = new List<ProcRow>(512);
		nint num = CreateToolhelp32Snapshot(2u, 0u);
		if (num == IntPtr.Zero || num == new IntPtr(-1))
		{
			return list;
		}
		try
		{
			PROCESSENTRY32W entry = new PROCESSENTRY32W
			{
				dwSize = (uint)Marshal.SizeOf<PROCESSENTRY32W>()
			};
			if (!Process32FirstW(num, ref entry))
			{
				return list;
			}
			do
			{
				list.Add(new ProcRow(entry.th32ProcessID, entry.th32ParentProcessID, entry.szExeFile ?? string.Empty));
			}
			while (Process32NextW(num, ref entry));
			return list;
		}
		finally
		{
			CloseHandle(num);
		}
	}

	private static void AddDescendants(List<ProcRow> procs, HashSet<uint> excluded)
	{
		Dictionary<uint, List<uint>> dictionary = new Dictionary<uint, List<uint>>();
		HashSet<uint> hashSet = new HashSet<uint>();
		foreach (ProcRow proc in procs)
		{
			if (!dictionary.TryGetValue(proc.ParentPid, out var value))
			{
				value = (dictionary[proc.ParentPid] = new List<uint>());
			}
			value.Add(proc.Pid);
			if (NoDescendSeeds.Contains(BaseName(proc.Exe)))
			{
				hashSet.Add(proc.Pid);
			}
		}
		Queue<uint> queue = new Queue<uint>(excluded.Where((uint pid) => pid != 0 && pid != 4));
		while (queue.Count > 0)
		{
			uint num = queue.Dequeue();
			if (hashSet.Contains(num) || !dictionary.TryGetValue(num, out var value2))
			{
				continue;
			}
			foreach (uint item in value2)
			{
				if (excluded.Add(item))
				{
					queue.Enqueue(item);
				}
			}
		}
	}

	private static bool? SystemDriveHasSeekPenalty()
	{
		try
		{
			string text = (Path.GetPathRoot(Environment.SystemDirectory) ?? "C:\\").TrimEnd('\\');
			nint num = CreateFileW("\\\\.\\" + text, 0u, 3u, IntPtr.Zero, 3u, 0u, IntPtr.Zero);
			if (num == new IntPtr(-1))
			{
				return null;
			}
			try
			{
				STORAGE_PROPERTY_QUERY input = new STORAGE_PROPERTY_QUERY
				{
					PropertyId = 7,
					QueryType = 0
				};
				DEVICE_SEEK_PENALTY_DESCRIPTOR output = default;
				if (!DeviceIoControl(num, 2954240u, ref input, (uint)Marshal.SizeOf<STORAGE_PROPERTY_QUERY>(), ref output, (uint)Marshal.SizeOf<DEVICE_SEEK_PENALTY_DESCRIPTOR>(), out var _, IntPtr.Zero))
				{
					return null;
				}
				return output.IncursSeekPenalty != 0;
			}
			finally
			{
				CloseHandle(num);
			}
		}
		catch
		{
			return null;
		}
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX buffer);

	[DllImport("ntdll.dll")]
	private static extern int NtQuerySystemInformation(int infoClass, ref SYSTEM_MEMORY_LIST_INFORMATION info, int length, out int returnLength);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern nint CreateToolhelp32Snapshot(uint flags, uint pid);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool Process32FirstW(nint snapshot, ref PROCESSENTRY32W entry);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool Process32NextW(nint snapshot, ref PROCESSENTRY32W entry);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern nint OpenProcess(uint access, bool inheritHandle, uint pid);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool ProcessIdToSessionId(uint pid, out uint sessionId);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool QueryFullProcessImageNameW(nint process, uint flags, StringBuilder exeName, ref uint size);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool GetProcessTimes(nint process, out long creation, out long exit, out long kernel, out long user);

	[DllImport("psapi.dll", SetLastError = true)]
	private static extern bool GetProcessMemoryInfo(nint process, out PROCESS_MEMORY_COUNTERS counters, uint size);

	[DllImport("psapi.dll", EntryPoint = "GetProcessMemoryInfo", SetLastError = true)]
	private static extern bool GetProcessMemoryInfoEx2(nint process, out PROCESS_MEMORY_COUNTERS_EX2 counters, uint size);

	[DllImport("psapi.dll", SetLastError = true)]
	private static extern bool EmptyWorkingSet(nint process);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool CloseHandle(nint handle);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern nint CreateFileW(string path, uint access, uint share, nint security, uint disposition, uint flags, nint template);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool DeviceIoControl(nint device, uint code, ref STORAGE_PROPERTY_QUERY input, uint inputSize, ref DEVICE_SEEK_PENALTY_DESCRIPTOR output, uint outputSize, out uint returned, nint overlapped);
}
