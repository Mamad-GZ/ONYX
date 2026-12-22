using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace ONYX.App.Services;

// ONYX's own realtime frame limiter - no secondary app, no injected DLL.
//
// The NVIDIA driver profile (NvFrameLimiter) reads its cap once at device
// creation, so a driver cap can only change at the program's next launch.
// This engine makes changes realtime: it attaches to a capped program with the
// Windows debug API, plants hardware breakpoints on that program's DXGI
// Present/Present1 entries (learned from our own DXGI swapchains) and delays
// each frame at that call, exactly like an in-process frame limiter would -
// except the limiter lives in ONYX. Cap edits are picked up on the next frame.
//
// Coverage: D3D10/11/12 programs (DXGI present paths). Anti-cheat titles and
// 32-bit programs are deliberately never attached (GameProtect: a debugger is
// tamper in their eyes) - those keep the driver cap which applies at launch.
internal static class NativeFrameLimiter
{
	internal enum FlMode
	{
		Live,
		DriverFallback
	}

	// ---------- Win32 ----------

	private const uint DBG_CONTINUE = 0x00010002;
	private const uint DBG_EXCEPTION_NOT_HANDLED = 0x80010001;
	private const uint EXCEPTION_DEBUG_EVENT = 1;
	private const uint CREATE_THREAD_DEBUG_EVENT = 2;
	private const uint CREATE_PROCESS_DEBUG_EVENT = 3;
	private const uint EXIT_THREAD_DEBUG_EVENT = 4;
	private const uint LOAD_DLL_DEBUG_EVENT = 5;
	private const uint UNLOAD_DLL_DEBUG_EVENT = 6;
	private const uint EXIT_PROCESS_DEBUG_EVENT = 9;
	private const uint EXCEPTION_BREAKPOINT = 0x80000003;
	private const uint EXCEPTION_SINGLE_STEP = 0x80000004;
	private const uint CONTEXT_ALL_AMD64 = 0x10001F;
	private const uint TH32CS_SNAPTHREAD = 0x4;
	private const uint TH32CS_SNAPMODULE = 0x8;
	private const uint TH32CS_SNAPMODULE32 = 0x10;
	private const uint THREAD_GET_CONTEXT = 0x8;
	private const uint THREAD_SET_CONTEXT = 0x10;
	private const uint THREAD_SUSPEND_RESUME = 0x2;
	private const uint TIMER_ALL_ACCESS = 0x1F0003;
	private const uint CREATE_WAITABLE_TIMER_HIGH_RESOLUTION = 0x2;

	[StructLayout(LayoutKind.Sequential)]
	private struct DEBUG_EVENT
	{
		public uint dwDebugEventCode;
		public uint dwProcessId;
		public uint dwThreadId;
		public uint _pad;   // the native union is 8-aligned: u starts at offset 16
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 160)]
		public byte[] u;
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct THREADENTRY32
	{
		public uint dwSize;
		public uint cntUsage;
		public uint th32ThreadID;
		public uint th32OwnerProcessID;
		public uint tpBasePri;
		public uint tpDeltaPri;
		public uint dwFlags;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct MODULEENTRY32W
	{
		public uint dwSize;
		public uint th32ModuleID;
		public uint th32ProcessID;
		public uint GlblcntUsage;
		public uint ProccntUsage;
		public IntPtr modBaseAddr;
		public uint modBaseSize;
		public IntPtr hModule;
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string szModule;
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string szExePath;
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct CONTEXT64
	{
		public ulong P1Home, P2Home, P3Home, P4Home, P5Home, P6Home;
		public uint ContextFlags;
		public uint MxCsr;
		public ushort SegCs, SegDs, SegEs, SegFs, SegGs, SegSs;
		public uint EFlags;
		public ulong Dr0, Dr1, Dr2, Dr3, Dr6, Dr7;
		public ulong Rax, Rcx, Rdx, Rbx, Rsp, Rbp, Rsi, Rdi, R8, R9, R10, R11, R12, R13, R14, R15, Rip;
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 512)]
		public byte[] FltSave;
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 416)]
		public byte[] VectorRegister;
		public ulong VectorControl;
		public ulong DebugControl;
		public ulong LastBranchToRip;
		public ulong LastBranchFromRip;
		public ulong LastExceptionToRip;
		public ulong LastExceptionFromRip;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct WNDCLASSEXW
	{
		public uint cbSize;
		public uint style;
		public IntPtr lpfnWndProc;
		public int cbClsExtra;
		public int cbWndExtra;
		public IntPtr hInstance;
		public IntPtr hIcon;
		public IntPtr hCursor;
		public IntPtr hbrBackground;
		public string lpszMenuName;
		public string lpszClassName;
		public IntPtr hIconSm;
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct DXGI_RATIONAL { public uint Num, Den; }
	[StructLayout(LayoutKind.Sequential)]
	private struct DXGI_MODE_DESC { public int W, H; public DXGI_RATIONAL Refresh; public int Format, Scan, Scale; }
	[StructLayout(LayoutKind.Sequential)]
	private struct DXGI_SAMPLE_DESC { public uint Count, Quality; }
	[StructLayout(LayoutKind.Sequential)]
	private struct DXGI_SWAP_CHAIN_DESC
	{
		public DXGI_MODE_DESC BufferDesc;
		public DXGI_SAMPLE_DESC Sample;
		public int Usage, Count;
		public IntPtr OutputWindow;
		public int Windowed, SwapEffect, Flags;
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool DebugActiveProcess(uint pid);
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool DebugActiveProcessStop(uint pid);
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool DebugSetProcessKillOnExit(bool kill);
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool WaitForDebugEvent(ref DEBUG_EVENT evt, uint timeoutMs);
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool ContinueDebugEvent(uint pid, uint tid, uint status);
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr OpenThread(uint access, bool inherit, uint tid);
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool GetThreadContext(IntPtr h, ref CONTEXT64 ctx);
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool SetThreadContext(IntPtr h, ref CONTEXT64 ctx);
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern uint SuspendThread(IntPtr h);
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern uint ResumeThread(IntPtr h);
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool CloseHandle(IntPtr h);
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr CreateToolhelp32Snapshot(uint flags, uint pid);
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool Thread32First(IntPtr snap, ref THREADENTRY32 te);
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool Thread32Next(IntPtr snap, ref THREADENTRY32 te);
	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool Module32FirstW(IntPtr snap, ref MODULEENTRY32W me);
	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool Module32NextW(IntPtr snap, ref MODULEENTRY32W me);
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool QueryPerformanceCounter(out long v);
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool QueryPerformanceFrequency(out long v);
	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern IntPtr CreateWaitableTimerExW(IntPtr attr, string name, uint flags, uint access);
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool SetWaitableTimer(IntPtr h, ref long due100ns, int period, IntPtr cb, IntPtr arg, bool resume);
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern uint WaitForSingleObject(IntPtr h, uint ms);
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr OpenProcess(uint access, bool inherit, uint pid);
	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern uint QueryFullProcessImageName(IntPtr p, uint flags, StringBuilder sb, ref int size);
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool IsWow64Process(IntPtr h, out bool wow64);
	[DllImport("d3d11.dll", PreserveSig = true)]
	private static extern int D3D11CreateDevice(IntPtr adapter, int driverType, IntPtr software, uint flags,
		IntPtr featureLevels, uint levels, uint sdkVersion, out IntPtr device, out int featureLevel, out IntPtr context);
	[DllImport("dxgi.dll", PreserveSig = true)]
	private static extern int CreateDXGIFactory1(ref Guid riid, out IntPtr factory);
	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern ushort RegisterClassExW(ref WNDCLASSEXW wc);
	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern IntPtr CreateWindowExW(uint ex, string cls, string name, uint style, int x, int y,
		int w, int h, IntPtr parent, IntPtr menu, IntPtr inst, IntPtr param);
	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool DestroyWindow(IntPtr h);

	private static long _qpcFreq;

	// ---------- learned DXGI present entries (rva + owning module) ----------

	private sealed class PresentEntry
	{
		public string Module = "";
		public long Rva;
	}

	private static readonly object LearnGate = new object();
	private static List<PresentEntry> _presents;
	private static bool _learnTried;
	private static WndProc _wndProcKeepAlive;

	private static bool Learned
	{
		get
		{
			lock (LearnGate)
			{
				if (_learnTried)
				{
					return _presents != null && _presents.Count > 0;
				}
				_learnTried = true;
				QueryPerformanceFrequency(out _qpcFreq);
				if (Marshal.SizeOf(typeof(DEBUG_EVENT)) != 176 || Marshal.SizeOf(typeof(CONTEXT64)) != 1232)
				{
					LogService.Warn("frl-native: struct layout mismatch - disabled");
					_presents = new List<PresentEntry>();
					return false;
				}
				try
				{
					_presents = LearnPresentEntries();
					LogService.Info("frl-native: learned " + _presents.Count + " present entries");
				}
				catch (Exception ex)
				{
					LogService.Warn("frl-native: learn failed " + ex.GetType().Name + " " + ex.Message);
					_presents = new List<PresentEntry>();
				}
				return _presents.Count > 0;
			}
		}
	}

	private static long ReadSlot(IntPtr comObj, int slot)
	{
		IntPtr vtable = Marshal.ReadIntPtr(comObj);
		return Marshal.ReadIntPtr(vtable, slot * IntPtr.Size).ToInt64();
	}

	private delegate int CreateSwapChainFn(IntPtr self, IntPtr device, ref DXGI_SWAP_CHAIN_DESC desc, out IntPtr swap);

	private static List<PresentEntry> LearnPresentEntries()
	{
		Dictionary<long, PresentEntry> found = new Dictionary<long, PresentEntry>();
		QueryPerformanceFrequency(out _qpcFreq);
		// hidden window for the throwaway swapchains (the delegate must stay
		// referenced forever - the class points at it)
		_wndProcKeepAlive = Marshal.GetDelegateForFunctionPointer(
			GetProcAddress(GetModuleHandle("user32.dll"), "DefWindowProcW"), typeof(WndProc)) as WndProc;
		WNDCLASSEXW wc = new WNDCLASSEXW();
		wc.cbSize = (uint)Marshal.SizeOf(typeof(WNDCLASSEXW));
		wc.lpfnWndProc = Marshal.GetFunctionPointerForDelegate(_wndProcKeepAlive);
		wc.lpszClassName = "OnyxFrlProbe" + Environment.ProcessId;
		if (RegisterClassExW(ref wc) == 0)
		{
			throw new InvalidOperationException("RegisterClassEx failed");
		}
		IntPtr hwnd = CreateWindowExW(0, wc.lpszClassName, "", 0x80000000 /* WS_POPUP */, 0, 0, 2, 2,
			IntPtr.Zero, IntPtr.Zero, GetModuleHandle(null), IntPtr.Zero);
		if (hwnd == IntPtr.Zero)
		{
			throw new InvalidOperationException("CreateWindow failed");
		}
		try
		{
			int hr = D3D11CreateDevice(IntPtr.Zero, 1, IntPtr.Zero, 0, IntPtr.Zero, 0, 7, out IntPtr dev, out _, out IntPtr ctx);
			if (hr != 0)
			{
				throw new InvalidOperationException("D3D11CreateDevice hr=" + hr);
			}
			Guid iid = typeof(IDXGIFactory1).GUID;
			hr = CreateDXGIFactory1(ref iid, out IntPtr fac);
			if (hr != 0)
			{
				throw new InvalidOperationException("CreateDXGIFactory1 hr=" + hr);
			}
			IDXGIFactory1 factory = (IDXGIFactory1)Marshal.GetObjectForIUnknown(fac);
			Guid iidSwap1 = typeof(IDXGISwapChain1Guid).GUID;
			foreach (int swapEffect in new int[2] { 0, 4 }) // blt + flip
			{
				DXGI_SWAP_CHAIN_DESC sd = new DXGI_SWAP_CHAIN_DESC();
				sd.BufferDesc = new DXGI_MODE_DESC { W = 2, H = 2, Refresh = new DXGI_RATIONAL { Num = 60, Den = 1 }, Format = 28 };
				sd.Sample = new DXGI_SAMPLE_DESC { Count = 1 };
				sd.Usage = 32;
				sd.Count = 2;
				sd.OutputWindow = hwnd;
				sd.Windowed = 1;
				sd.SwapEffect = swapEffect;
				if (factory.CreateSwapChain(dev, ref sd, out IntPtr swap) != 0)
				{
					continue;
				}
				AddPresent(found, ReadSlot(swap, 8));            // IDXGISwapChain::Present
				IntPtr vtable = Marshal.ReadIntPtr(swap);
				// QueryInterface for IDXGISwapChain1 -> Present1 (slot 19)
				QueryInterfaceFn qi = (QueryInterfaceFn)Marshal.GetDelegateForFunctionPointer(Marshal.ReadIntPtr(vtable, 0), typeof(QueryInterfaceFn));
				if (qi(swap, ref iidSwap1, out IntPtr swap1) == 0 && swap1 != IntPtr.Zero)
				{
					AddPresent(found, ReadSlot(swap1, 19));      // IDXGISwapChain1::Present1
					Marshal.Release(swap1);
				}
				Marshal.Release(swap);
			}
			if (ctx != IntPtr.Zero) Marshal.Release(ctx);
			if (dev != IntPtr.Zero) Marshal.Release(dev);
			if (fac != IntPtr.Zero) Marshal.Release(fac);
		}
		finally
		{
			DestroyWindow(hwnd);
		}
		// resolve each entry to module + rva in this process
		List<PresentEntry> list = new List<PresentEntry>();
		foreach (long addr in found.Keys)
		{
			foreach (MODULEENTRY32W me in SnapshotModules((uint)Environment.ProcessId))
			{
				long start = me.modBaseAddr.ToInt64();
				if (addr >= start && addr < start + me.modBaseSize)
				{
					PresentEntry pe = new PresentEntry { Module = me.szModule, Rva = addr - start };
					list.Add(pe);
					break;
				}
			}
		}
		return list;
	}

	private static void AddPresent(Dictionary<long, PresentEntry> found, long addr)
	{
		if (addr > 0)
		{
			found[addr] = null;
		}
	}

	private delegate int QueryInterfaceFn(IntPtr self, ref Guid iid, out IntPtr obj);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate IntPtr WndProc(IntPtr h, uint msg, IntPtr w, IntPtr l);

	[ComImport, Guid("770aae78-f26f-4dba-a829-253c83d1b387"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IDXGIFactory1
	{
		void _SetPrivateData();
		void _SetPrivateDataInterface();
		void _GetPrivateData();
		void _GetParent();
		void _EnumAdapters();
		void _MakeWindowAssociation();
		void _GetWindowAssociation();
		int CreateSwapChain(IntPtr device, ref DXGI_SWAP_CHAIN_DESC desc, out IntPtr swapChain);
	}

	[ComImport, Guid("790a45f7-0a48-4332-8669-d498e59d58e4")]
	private interface IDXGISwapChain1Guid { }

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern IntPtr GetModuleHandle(string name);
	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	private static extern IntPtr GetProcAddress(IntPtr module, string name);

	// ---------- tracking state ----------

	private sealed class Target
	{
		public uint Pid;
		public string Exe = "";
		public int Fps;                     // volatile in practice (int reads are atomic)
		public Thread Loop;
		public volatile bool Stop;
		public readonly DrTargets Dr = new DrTargets();
	}

	private static readonly object Gate = new object();
	private static readonly Dictionary<string, int> Want = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
	private static readonly Dictionary<string, string> Paths = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
	private static readonly Dictionary<uint, Target> Attached = new Dictionary<uint, Target>();
	private static readonly HashSet<uint> Refused = new HashSet<uint>();
	private static Thread _watcher;
	private static bool _shutDown;

	// Anti-cheat footprints: never attach to these programs (a debugger is
	// tamper in their eyes and can cost the user their account). Checked in the
	// program's own folder and in its loaded modules.
	private static readonly string[] AcMarkers =
	{
		"easyanticheat", "eac_launcher", "beservice", "beclient", "battleeye",
		"vgk", "vgc", "riotanticheat", "anticheat", "nprotect", "xigncode", "equ8"
	};

	internal static bool LooksProtected(string dir, string exe)
	{
		try
		{
			string name = Path.GetFileNameWithoutExtension(exe ?? "") ?? "";
			foreach (string m in AcMarkers)
			{
				if (name.IndexOf(m, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
			}
			if (dir != null && dir.Length > 0 && Directory.Exists(dir))
			{
				foreach (string f in Directory.EnumerateFiles(dir, "*.dll"))
				{
					string fn = Path.GetFileNameWithoutExtension(f);
					foreach (string m in AcMarkers)
					{
						if (fn.IndexOf(m, StringComparison.OrdinalIgnoreCase) >= 0)
						{
							return true;
						}
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private static bool ProcessLooksProtected(uint pid)
	{
		try
		{
			foreach (MODULEENTRY32W me in SnapshotModules(pid))
			{
				string fn = Path.GetFileNameWithoutExtension(me.szModule ?? "");
				foreach (string m in AcMarkers)
				{
					if (fn.IndexOf(m, StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return true;
					}
				}
			}
		}
		catch
		{
			// protected processes refuse module snapshots - treat as protected
			return true;
		}
		return false;
	}

	private static List<MODULEENTRY32W> SnapshotModules(uint pid)
	{
		List<MODULEENTRY32W> list = new List<MODULEENTRY32W>();
		IntPtr snap = CreateToolhelp32Snapshot(TH32CS_SNAPMODULE | TH32CS_SNAPMODULE32, pid);
		if (snap == IntPtr.Zero || snap == new IntPtr(-1))
		{
			return list;
		}
		try
		{
			MODULEENTRY32W me = new MODULEENTRY32W();
			me.dwSize = (uint)Marshal.SizeOf(typeof(MODULEENTRY32W));
			if (Module32FirstW(snap, ref me))
			{
				do
				{
					list.Add(me);
					me = new MODULEENTRY32W();
					me.dwSize = (uint)Marshal.SizeOf(typeof(MODULEENTRY32W));
				}
				while (Module32NextW(snap, ref me));
			}
		}
		finally
		{
			CloseHandle(snap);
		}
		return list;
	}

	private static bool Is64Bit(uint pid)
	{
		IntPtr h = OpenProcess(0x1000 /* QUERY_LIMITED_INFORMATION */, false, pid);
		if (h == IntPtr.Zero)
		{
			return false;
		}
		try
		{
			if (!IsWow64Process(h, out bool wow))
			{
				return false;
			}
			return !wow && Environment.Is64BitOperatingSystem;
		}
		finally
		{
			CloseHandle(h);
		}
	}

	// ---------- public API ----------

	// Register/refresh the wanted cap. Returns Live when this engine enforces it
	// (running programs are attached now, future ones on start) and
	// DriverFallback when the caller must fall back to the driver profile.
	internal static FlMode Apply(string exe, int fps, string path)
	{
		if (exe == null || exe.Length == 0)
		{
			return FlMode.DriverFallback;
		}
		if (!Learned)
		{
			return FlMode.DriverFallback;
		}
		if (FrameLockHub.IsCriticalExe(exe))
		{
			return FlMode.DriverFallback;
		}
		if (fps > 0 && LooksProtected(Path.GetDirectoryName(path ?? ""), exe))
		{
			return FlMode.DriverFallback;
		}
		lock (Gate)
		{
			_shutDown = false;
			if (fps > 0)
			{
				Want[exe] = fps;
				if (path != null && path.Length > 0)
				{
					Paths[exe] = path;
				}
			}
			else
			{
				Want.Remove(exe);
				Paths.Remove(exe);
			}
			// refresh existing attachments of this exe
			foreach (Target t in Attached.Values)
			{
				if (string.Equals(t.Exe, exe, StringComparison.OrdinalIgnoreCase))
				{
					t.Fps = fps;
				}
			}
			StartWatcherLocked();
		}
		return FlMode.Live;
	}

	internal static void Clear(string exe)
	{
		lock (Gate)
		{
			Want.Remove(exe);
			Paths.Remove(exe);
			List<uint> pids = new List<uint>();
			foreach (Target t in Attached.Values)
			{
				if (string.Equals(t.Exe, exe, StringComparison.OrdinalIgnoreCase))
				{
					pids.Add(t.Pid);
				}
			}
			foreach (uint pid in pids)
			{
				DetachLocked(pid);
			}
		}
	}

	internal static bool IsAttached(string exe)
	{
		lock (Gate)
		{
			foreach (Target t in Attached.Values)
			{
				if (string.Equals(t.Exe, exe, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}
	}

	internal static void Shutdown()
	{
		lock (Gate)
		{
			_shutDown = true;
			foreach (uint pid in new List<uint>(Attached.Keys))
			{
				DetachLocked(pid);
			}
			Want.Clear();
		}
	}

	private static void DetachLocked(uint pid)
	{
		if (Attached.TryGetValue(pid, out Target t))
		{
			Attached.Remove(pid);
			t.Stop = true;
		}
	}

	private static void StartWatcherLocked()
	{
		if (_watcher != null)
		{
			return;
		}
		_watcher = new Thread(WatchLoop)
		{
			IsBackground = true,
			Name = "ONYX-FL-watch"
		};
		_watcher.Start();
	}

	// ---------- watcher ----------

	private static void WatchLoop()
	{
		while (true)
		{
			List<KeyValuePair<string, int>> want;
			lock (Gate)
			{
				if (_shutDown)
				{
					return;
				}
				want = new List<KeyValuePair<string, int>>(Want);
				// reap finished targets
				List<uint> dead = new List<uint>();
				foreach (KeyValuePair<uint, Target> kv in Attached)
				{
					try
					{
						if (Process.GetProcessById((int)kv.Key).HasExited)
						{
							dead.Add(kv.Key);
						}
					}
					catch
					{
						dead.Add(kv.Key);
					}
				}
				foreach (uint pid in dead)
				{
					DetachLocked(pid);
				}
			}
			foreach (KeyValuePair<string, int> kv in want)
			{
				try
				{
					WatchExe(kv.Key, kv.Value);
				}
				catch (Exception ex)
				{
					LogService.Warn("frl-native: watch " + kv.Key + " " + ex.GetType().Name + " " + ex.Message);
				}
			}
			Thread.Sleep(500);
		}
	}

	private static void WatchExe(string exe, int fps)
	{
		string name = Path.GetFileNameWithoutExtension(exe);
		if (name.Length == 0)
		{
			return;
		}
		foreach (Process pr in Process.GetProcessesByName(name))
		{
			uint pid = (uint)pr.Id;
			pr.Dispose();
			bool known;
			lock (Gate)
			{
				known = Attached.ContainsKey(pid) || Refused.Contains(pid);
			}
			if (known)
			{
				continue;
			}
			if (!Is64Bit(pid) || ProcessLooksProtected(pid))
			{
				lock (Gate)
				{
					Refused.Add(pid);
				}
				LogService.Info("frl-native: not attaching to " + exe + " pid " + pid + " (32-bit or anti-cheat); driver cap covers it at launch");
				continue;
			}
			Attach(pid, exe, fps);
		}
	}

	// ---------- attach + debug loop ----------

	private static void Attach(uint pid, string exe, int fps)
	{
		// resolve the target's present entries BEFORE attaching: module snapshots
		// take the target's loader lock, which deadlocks against a debug-frozen
		// thread - never enumerate modules from inside the event loop
		List<long> addrs = ResolveTargetAddrs(pid);
		if (addrs.Count == 0)
		{
			return; // dxgi not loaded yet - the watcher polls again
		}
		Target t = new Target { Pid = pid, Exe = exe, Fps = fps };
		t.Dr.Addrs.AddRange(addrs);
		t.Loop = new Thread(() => DebugLoop(t))
		{
			IsBackground = true,
			Name = "ONYX-FL-" + pid
		};
		lock (Gate)
		{
			Attached[pid] = t;
		}
		t.Loop.Start();
	}

	private static List<long> ResolveTargetAddrs(uint pid)
	{
		List<long> addrs = new List<long>();
		foreach (MODULEENTRY32W me in SnapshotModules(pid))
		{
			foreach (PresentEntry pe in _presents)
			{
				if (string.Equals(pe.Module, me.szModule, StringComparison.OrdinalIgnoreCase))
				{
					long addr = me.modBaseAddr.ToInt64() + pe.Rva;
					if (!addrs.Contains(addr))
					{
						addrs.Add(addr);
					}
				}
			}
		}
		return addrs;
	}

	private sealed class DrTargets
	{
		public readonly List<long> Addrs = new List<long>();
	}

	private static void DebugLoop(Target t)
	{
		DrTargets dr = t.Dr;
		// the debug event queue is delivered to the thread that attaches, so
		// DebugActiveProcess must happen on this loop thread
		DebugSetProcessKillOnExit(false); // a crashing ONYX must never take the game down
		if (!DebugActiveProcess(t.Pid))
		{
			lock (Gate)
			{
				Refused.Add(t.Pid);
				Attached.Remove(t.Pid);
			}
			LogService.Warn("frl-native: DebugActiveProcess failed for " + t.Exe + " pid " + t.Pid + " err " + Marshal.GetLastWin32Error());
			return;
		}
		LogService.Info("frl-native: attached to " + t.Exe + " pid " + t.Pid + " cap=" + t.Fps + " bps=" + dr.Addrs.Count);
		IntPtr timer = CreateWaitableTimerExW(IntPtr.Zero, null, CREATE_WAITABLE_TIMER_HIGH_RESOLUTION, TIMER_ALL_ACCESS);
		long per = 0;
		long nextDue = 0;
		bool firstBp = true;
		int evtSeen = 0;
		try
		{
			while (!t.Stop)
			{
				DEBUG_EVENT evt = new DEBUG_EVENT();
				evt.u = new byte[160];
				if (!WaitForDebugEvent(ref evt, 200))
				{
					int werr = Marshal.GetLastWin32Error();
					if (werr != 121 && evtSeen++ < 5)
					{
						LogService.Warn("frl-native: WaitForDebugEvent failed err=" + werr);
					}
					continue;
				}
				uint code = evt.dwDebugEventCode;
				uint status = DBG_CONTINUE;
				try
				{
					if (code == CREATE_PROCESS_DEBUG_EVENT)
					{
						IntPtr hThread = (IntPtr)BitConverter.ToInt64(evt.u, 16);
						SetDr(hThread, dr); // main thread, frozen at this event
					}
					else if (code == CREATE_THREAD_DEBUG_EVENT)
					{
						// every existing thread arrives here at attach, and every new
						// thread before it runs - plant the breakpoints per thread
						IntPtr hThread = (IntPtr)BitConverter.ToInt64(evt.u, 0);
						SetDr(hThread, dr);
					}
					else if (code == EXCEPTION_DEBUG_EVENT)
					{
						uint exc = BitConverter.ToUInt32(evt.u, 0);
						long excAddr = (long)BitConverter.ToUInt64(evt.u, 16);
						bool ours = false;
						if (exc == EXCEPTION_SINGLE_STEP)
						{
							foreach (long a in dr.Addrs)
							{
								if (a == excAddr)
								{
									ours = true;
									break;
								}
							}
						}
						if (ours)
						{
							// frame pacing happens here, before the present runs
							int fps = t.Fps;
							if (fps > 0)
							{
								long now;
								QueryPerformanceCounter(out now);
								if (per == 0 || per != _qpcFreq / fps)
								{
									per = _qpcFreq / fps;
									nextDue = now + per;
								}
								if (now < nextDue)
								{
									SleepPrecise(timer, nextDue - now);
								}
								nextDue += per;
								QueryPerformanceCounter(out now);
								if (nextDue < now)
								{
									nextDue = now + per;
								}
							}
							// the instruction at the breakpoint must not re-fire the
							// exception when it executes - arm the resume flag
							SetResumeFlag(evt.dwThreadId);
						}
						else if (exc == EXCEPTION_BREAKPOINT && firstBp)
						{
							// the system breakpoint of a fresh attach
							firstBp = false;
						}
						else
						{
							status = DBG_EXCEPTION_NOT_HANDLED; // the program's own business
						}
					}
					else if (code == EXIT_PROCESS_DEBUG_EVENT)
					{
						break;
					}
				}
				catch (Exception ex)
				{
					LogService.Warn("frl-native: loop " + ex.GetType().Name + " " + ex.Message);
				}
				ContinueDebugEvent(evt.dwProcessId, evt.dwThreadId, status);
			}
		}
		finally
		{
			// always leave the program healthy: clear the debug registers, drain any
			// event still in flight, then detach. Order matters: a breakpoint hit
			// queued at this moment would otherwise be delivered to the program
			// with no debugger and surface as an unhandled single-step exception.
			try
			{
				LogService.Info("frl-native: detaching pid " + t.Pid);
				if (Environment.GetEnvironmentVariable("ONYX_FRL_NOCLEAR") == null)
				{
					ClearDrAllThreads(t.Pid);
				}
				DrainDebugEvents(t.Pid);
				bool ok = DebugActiveProcessStop(t.Pid);
				LogService.Info("frl-native: detached pid " + t.Pid + " ok=" + ok + " err=" + Marshal.GetLastWin32Error());
			}
			catch (Exception ex)
			{
				LogService.Warn("frl-native: detach " + ex.GetType().Name + " " + ex.Message);
			}
			if (timer != IntPtr.Zero)
			{
				CloseHandle(timer);
			}
			lock (Gate)
			{
				Attached.Remove(t.Pid);
			}
		}
	}

	private static ulong Dr7For(int count)
	{
		ulong dr7 = 0x300; // GE|LE
		for (int i = 0; i < count && i < 4; i++)
		{
			dr7 |= 1ul << (2 * i); // local enable Dr0..Dr3, execute, 1 byte
		}
		return dr7;
	}

	// EFLAGS.RF: one instruction executes without re-firing its execute
	// breakpoint - without it the exception loops forever at the same spot
	private static void SetResumeFlag(uint tid)
	{
		IntPtr h = OpenThread(THREAD_GET_CONTEXT | THREAD_SET_CONTEXT, false, tid);
		if (h == IntPtr.Zero)
		{
			return;
		}
		try
		{
			CONTEXT64 ctx = new CONTEXT64();
			ctx.ContextFlags = CONTEXT_ALL_AMD64;
			if (GetThreadContext(h, ref ctx))
			{
				ctx.EFlags |= 0x10000u;
				SetThreadContext(h, ref ctx);
			}
		}
		finally
		{
			CloseHandle(h);
		}
	}

	private static bool SetDr(IntPtr hThread, DrTargets dr)
	{
		CONTEXT64 ctx = new CONTEXT64();
		ctx.ContextFlags = CONTEXT_ALL_AMD64;
		if (!GetThreadContext(hThread, ref ctx))
		{
			return false;
		}
		ulong[] a = new ulong[4];
		for (int i = 0; i < dr.Addrs.Count && i < 4; i++)
		{
			a[i] = (ulong)dr.Addrs[i];
		}
		ctx.Dr0 = a[0];
		ctx.Dr1 = a[1];
		ctx.Dr2 = a[2];
		ctx.Dr3 = a[3];
		ctx.Dr6 = 0;
		ctx.Dr7 = Dr7For(dr.Addrs.Count);
		return SetThreadContext(hThread, ref ctx);
	}

	private static void ClearDrAllThreads(uint pid)
	{
		int okc = 0, failc = 0;
		foreach (uint tid in SnapshotThreads(pid))
		{
			IntPtr h = OpenThread(THREAD_GET_CONTEXT | THREAD_SET_CONTEXT | THREAD_SUSPEND_RESUME, false, tid);
			if (h == IntPtr.Zero)
			{
				failc++;
				continue;
			}
			try
			{
				uint sus = SuspendThread(h);
				CONTEXT64 ctx = new CONTEXT64();
				ctx.ContextFlags = CONTEXT_ALL_AMD64;
				bool got = GetThreadContext(h, ref ctx);
				bool set = false;
				if (got)
				{
					ctx.Dr0 = 0;
					ctx.Dr1 = 0;
					ctx.Dr2 = 0;
					ctx.Dr3 = 0;
					ctx.Dr6 = 0;
					ctx.Dr7 = 0;
					set = SetThreadContext(h, ref ctx);
				}
				if (got && set)
				{
					okc++;
				}
				else
				{
					failc++;
					LogService.Warn("frl-native: clear-drs tid " + tid + " sus=" + sus + " got=" + got + " set=" + set + " err=" + Marshal.GetLastWin32Error());
				}
			}
			finally
			{
				ResumeThread(h);
				CloseHandle(h);
			}
		}
		LogService.Info("frl-native: clear-drs pid " + pid + " ok=" + okc + " fail=" + failc);
	}

	// continue everything left in the queue before detaching: with the debug
	// registers already cleared a queued breakpoint hit must simply execute
	private static void DrainDebugEvents(uint pid)
	{
		for (int i = 0; i < 64; i++)
		{
			DEBUG_EVENT evt = new DEBUG_EVENT();
			evt.u = new byte[160];
			if (!WaitForDebugEvent(ref evt, 25))
			{
				break;
			}
			uint status = DBG_CONTINUE;
			if (evt.dwDebugEventCode == EXCEPTION_DEBUG_EVENT && BitConverter.ToUInt32(evt.u, 0) != EXCEPTION_SINGLE_STEP)
			{
				status = DBG_EXCEPTION_NOT_HANDLED; // real exceptions go to the program
			}
			ContinueDebugEvent(evt.dwProcessId, evt.dwThreadId, status);
		}
	}

	private static List<uint> SnapshotThreads(uint pid)
	{
		List<uint> tids = new List<uint>();
		IntPtr snap = CreateToolhelp32Snapshot(TH32CS_SNAPTHREAD, 0);
		if (snap == IntPtr.Zero || snap == new IntPtr(-1))
		{
			return tids;
		}
		try
		{
			THREADENTRY32 te = new THREADENTRY32();
			te.dwSize = (uint)Marshal.SizeOf(typeof(THREADENTRY32));
			if (Thread32First(snap, ref te))
			{
				do
				{
					if (te.th32OwnerProcessID == pid)
					{
						tids.Add(te.th32ThreadID);
					}
					te = new THREADENTRY32();
					te.dwSize = (uint)Marshal.SizeOf(typeof(THREADENTRY32));
				}
				while (Thread32Next(snap, ref te));
			}
		}
		finally
		{
			CloseHandle(snap);
		}
		return tids;
	}

	private static void SleepPrecise(IntPtr timer, long qpcDelta)
	{
		long ms100ns = -(qpcDelta * 10000000L / _qpcFreq);
		if (timer == IntPtr.Zero)
		{
			Thread.Sleep(1);
			return;
		}
		SetWaitableTimer(timer, ref ms100ns, 0, IntPtr.Zero, IntPtr.Zero, false);
		WaitForSingleObject(timer, 0xFFFFFFFF);
	}
}
