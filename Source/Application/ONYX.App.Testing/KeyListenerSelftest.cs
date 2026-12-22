using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class KeyListenerSelftest
{
	private readonly record struct Row(bool Ok, string Name, string Why, string Detail)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faY());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrR());
			builder.Append(Ok.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cK());
			builder.Append((object?)Name);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MO());
			builder.Append((object?)Why);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ff());
			builder.Append((object?)Detail);
			return true;
		}
	}

	private struct INPUT
	{
		public uint type;

		public InputUnion u;
	}

	[StructLayout(LayoutKind.Explicit)]
	private struct InputUnion
	{
		[FieldOffset(0)]
		public MOUSEINPUT mi;

		[FieldOffset(0)]
		public KEYBDINPUT ki;
	}

	private struct MOUSEINPUT
	{
		public int dx;

		public int dy;

		public uint mouseData;

		public uint dwFlags;

		public uint time;

		public nint dwExtraInfo;
	}

	private struct KEYBDINPUT
	{
		public ushort wVk;

		public ushort wScan;

		public uint dwFlags;

		public uint time;

		public nint dwExtraInfo;
	}

	private delegate nint HookProc(int nCode, nint wParam, nint lParam);

	private sealed class FrontWatch : IDisposable
	{
		private volatile bool _stop;

		private readonly Thread _t;

		public volatile string? Seen;

		public FrontWatch()
		{
			_t = new Thread((ThreadStart)delegate
			{
				while (!_stop)
				{
					if (Seen == null)
					{
						string text = Blocker();
						if (text != null)
						{
							Seen = text;
						}
					}
					Thread.Sleep(15);
				}
			})
			{
				IsBackground = true,
				Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBL()
			};
			_t.Start();
		}

		public void Dispose()
		{
			_stop = true;
			_t.Join(500);
		}
	}

	private readonly record struct Shot(bool Up, long Qpc, uint Tick)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBl());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBM());
			builder.Append(Up.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBm());
			builder.Append(Qpc.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBN());
			builder.Append(Tick.ToString());
			return true;
		}
	}

	private sealed class InjectionBlocked : Exception
	{
		public InjectionBlocked(int err)
			: base(Format(err))
		{
		}

		private static string Format(int err)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBn());
			defaultInterpolatedStringHandler.AppendFormatted(err);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
	}

	private const ushort TestVk = 151;

	private const int GameLateMaxMs = 120;

	private const int ControlLateMinMs = 200;

	private const int WaitFrontMs = 30000;

	private static readonly int SelfIntegrity = IntegrityOf(GetCurrentProcess());

	private static void R(List<Row> rows, string name, bool ok, string why, string detail = "")
	{
		rows.Add(new Row(ok, name, why, detail));
	}

	private static double Ms(long ticks)
	{
		return (double)ticks * 1000.0 / (double)Stopwatch.Frequency;
	}

	[DllImport("user32.dll", SetLastError = true)]
	private static extern uint SendInput(uint n, INPUT[] inputs, int size);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern nint SetWindowsHookEx(int id, HookProc proc, nint hMod, uint tid);

	[DllImport("user32.dll")]
	private static extern bool UnhookWindowsHookEx(nint h);

	[DllImport("user32.dll")]
	private static extern nint CallNextHookEx(nint h, int n, nint w, nint l);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	private static extern nint GetModuleHandle(string? name);

	[DllImport("user32.dll")]
	private static extern nint GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(nint h, out uint pid);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern nint OpenProcess(uint access, bool inherit, uint pid);

	[DllImport("kernel32.dll")]
	private static extern bool CloseHandle(nint h);

	[DllImport("kernel32.dll")]
	private static extern nint GetCurrentProcess();

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool OpenProcessToken(nint process, uint access, out nint token);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool GetTokenInformation(nint token, int cls, nint buf, int len, out int ret);

	[DllImport("advapi32.dll")]
	private static extern nint GetSidSubAuthority(nint sid, uint n);

	[DllImport("advapi32.dll")]
	private static extern nint GetSidSubAuthorityCount(nint sid);

	private static int IntegrityOf(nint process)
	{
		if (!OpenProcessToken(process, 8u, out var token))
		{
			return -1;
		}
		nint num = Marshal.AllocHGlobal(256);
		try
		{
			if (!GetTokenInformation(token, 25, num, 256, out var _))
			{
				return -1;
			}
			nint sid = Marshal.ReadIntPtr(num);
			int num2 = Marshal.ReadByte(GetSidSubAuthorityCount(sid));
			return (num2 == 0) ? (-1) : Marshal.ReadInt32(GetSidSubAuthority(sid, (uint)(num2 - 1)));
		}
		finally
		{
			Marshal.FreeHGlobal(num);
			CloseHandle(token);
		}
	}

	private static string? Blocker()
	{
		nint foregroundWindow = GetForegroundWindow();
		if (foregroundWindow == IntPtr.Zero)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZa();
		}
		GetWindowThreadProcessId(foregroundWindow, out var pid);
		nint num = OpenProcess(4096u, inherit: false, pid);
		int num2 = -1;
		if (num != IntPtr.Zero)
		{
			try
			{
				num2 = IntegrityOf(num);
			}
			finally
			{
				CloseHandle(num);
			}
		}
		if (num2 >= 0 && SelfIntegrity >= 0 && num2 <= SelfIntegrity)
		{
			return null;
		}
		string text;
		try
		{
			text = Process.GetProcessById((int)pid).ProcessName;
		}
		catch
		{
			text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZB() + pid;
		}
		if (num2 >= 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 3);
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZb());
			defaultInterpolatedStringHandler.AppendFormatted(num2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZC());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZc());
			defaultInterpolatedStringHandler.AppendFormatted(SelfIntegrity, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZC());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		return text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZD();
	}

	private static Shot Inject(bool up)
	{
		INPUT[] array = new INPUT[1];
		array[0].type = 1u;
		array[0].u.ki = new KEYBDINPUT
		{
			wVk = 151,
			dwFlags = (up ? 2u : 0u)
		};
		Shot result = new Shot(up, Stopwatch.GetTimestamp(), (uint)Environment.TickCount);
		if (SendInput(1u, array, Marshal.SizeOf<INPUT>()) != 1)
		{
			throw new InjectionBlocked(Marshal.GetLastWin32Error());
		}
		return result;
	}

	private static Thread Tapper(List<Shot> shots, int startMs, int taps, int everyMs, bool downOnly = false)
	{
		long t0 = Stopwatch.GetTimestamp();
		Thread thread = new Thread((ThreadStart)delegate
		{
			try
			{
				for (int i = 0; i < taps; i++)
				{
					SleepUntil(t0, startMs + i * everyMs);
					lock (shots)
					{
						shots.Add(Inject(up: false));
					}
					if (!downOnly)
					{
						SleepUntil(t0, startMs + i * everyMs + 40);
						lock (shots)
						{
							shots.Add(Inject(up: true));
						}
					}
				}
			}
			catch (InjectionBlocked)
			{
				lock (shots)
				{
					shots.Clear();
				}
			}
		});
		thread.IsBackground = true;
		thread.Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZd();
		thread.Start();
		return thread;
		static void SleepUntil(long from, int ms)
		{
			while (Ms(Stopwatch.GetTimestamp() - from) < (double)ms)
			{
				Thread.Sleep(1);
			}
		}
	}

	public static int Run()
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZE());
		if (Marshal.SizeOf<INPUT>() != ((IntPtr.Size == 8) ? 40 : 28))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(63, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZe());
			defaultInterpolatedStringHandler.AppendFormatted(Marshal.SizeOf<INPUT>());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZF());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			return 1;
		}
		using Mutex mutex = new Mutex(initiallyOwned: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZf());
		try
		{
			if (!mutex.WaitOne(TimeSpan.FromMinutes(2.0)))
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZG());
				return 2;
			}
		}
		catch (AbandonedMutexException)
		{
		}
		try
		{
			List<Row> list = new List<Row>();
			string text = null;
			for (int i = 1; i <= 2; i++)
			{
				Stopwatch stopwatch = Stopwatch.StartNew();
				string text2;
				while ((text2 = Blocker()) != null && stopwatch.ElapsedMilliseconds < 30000)
				{
					Thread.Sleep(250);
				}
				if (text2 != null)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(64, 2);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZg());
					defaultInterpolatedStringHandler2.AppendFormatted(30);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZH());
					defaultInterpolatedStringHandler2.AppendFormatted(text2);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti());
					Console.WriteLine(defaultInterpolatedStringHandler2.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZh());
					return 2;
				}
				using (FrontWatch frontWatch = new FrontWatch())
				{
					list = Attempt();
					text = frontWatch.Seen;
				}
				if (list.TrueForAll((Row r) => r.Ok) || text == null)
				{
					break;
				}
			}
			foreach (Row item in list)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(3, 4);
				defaultInterpolatedStringHandler3.AppendFormatted<string>(item.Ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
				defaultInterpolatedStringHandler3.AppendFormatted<string>(item.Name, -48);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler3.AppendFormatted(item.Why);
				defaultInterpolatedStringHandler3.AppendFormatted((item.Ok || item.Detail.Length == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZI() + item.Detail));
				Console.WriteLine(defaultInterpolatedStringHandler3.ToStringAndClear());
			}
			int num = list.Count((Row r) => !r.Ok);
			if (num > 0 && text != null)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZi() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZJ());
			}
			string value;
			if (num != 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(27, 1);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZj());
				defaultInterpolatedStringHandler4.AppendFormatted(num);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcJ());
				value = defaultInterpolatedStringHandler4.ToStringAndClear();
			}
			else
			{
				value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZK();
			}
			Console.WriteLine(value);
			return (num != 0) ? 1 : 0;
		}
		finally
		{
			mutex.ReleaseMutex();
		}
	}

	private static List<Row> Attempt()
	{
		List<Row> list = new List<Row>();
		try
		{
			AttemptCore(list);
		}
		catch (InjectionBlocked injectionBlocked)
		{
			R(list, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZk(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZL(), injectionBlocked.Message);
		}
		return list;
	}

	private static void AttemptCore(List<Row> rows)
	{
		ConcurrentQueue<(KeyListener.Key K, long Qpc)> heard = new ConcurrentQueue<(KeyListener.Key, long)>();
		Form ui = new Form
		{
			ShowInTaskbar = false,
			Opacity = 0.0
		};
		try
		{
			_ = ui.Handle;
			List<(KeyListener.Key K, long Qpc)> onUi = new List<(KeyListener.Key, long)>();
			using (KeyListener.Subscribe(delegate(KeyListener.Key k)
			{
				if (k.Vk != 151)
				{
					return;
				}
				long timestamp2 = Stopwatch.GetTimestamp();
				heard.Enqueue((k, timestamp2));
				try
				{
					ui.BeginInvoke(delegate
					{
						onUi.Add((k, Stopwatch.GetTimestamp()));
					});
				}
				catch
				{
				}
			}))
			{
				Stopwatch stopwatch = Stopwatch.StartNew();
				while (!KeyListener.Live && stopwatch.ElapsedMilliseconds < 3000)
				{
					Thread.Sleep(10);
				}
				R(rows, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZl(), KeyListener.Live, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				List<Shot> list = new List<Shot> { Inject(up: false) };
				Thread.Sleep(40);
				list.Add(Inject(up: true));
				stopwatch.Restart();
				while (heard.Count < 2 && stopwatch.ElapsedMilliseconds < 1000)
				{
					Thread.Sleep(5);
				}
				(KeyListener.Key K, long Qpc)[] array = heard.ToArray();
				string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZm();
				bool ok = array.Length == 2 && !array[0].Item1.Up && array[1].Item1.Up;
				string why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZN();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAJ());
				defaultInterpolatedStringHandler.AppendFormatted(array.Length);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
				defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), array.Select(((KeyListener.Key K, long Qpc) g) => g.K.Up ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cbb() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfp())));
				R(rows, name, ok, why, defaultInterpolatedStringHandler.ToStringAndClear());
				R(rows, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZn(), array.Length == 2 && array.Zip(list).All<((KeyListener.Key K, long Qpc) First, Shot Second)>((((KeyListener.Key K, long Qpc) First, Shot Second) z) => Math.Abs(HotkeyRules.Since(z.Second.Tick, z.First.K.TimeMs)) < 100), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZO(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), from z in array.Zip(list)
					select HotkeyRules.Since(z.Second.Tick, z.First.K.TimeMs) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw()));
				Application.DoEvents();
				heard.Clear();
				onUi.Clear();
				List<Shot> list2 = new List<Shot>();
				Thread thread = Tapper(list2, 100, 3, 150);
				long timestamp = Stopwatch.GetTimestamp();
				Thread.Sleep(900);
				long stuckTo = Stopwatch.GetTimestamp();
				thread.Join();
				stopwatch.Restart();
				while (onUi.Count < 6 && stopwatch.ElapsedMilliseconds < 1000)
				{
					Application.DoEvents();
					Thread.Sleep(5);
				}
				(KeyListener.Key K, long Qpc)[] array2 = heard.ToArray();
				Shot[] array3;
				lock (list2)
				{
					array3 = list2.ToArray();
				}
				double num = ((array2.Length == array3.Length && array3.Length == 6) ? array2.Zip(array3).Max<((KeyListener.Key, long), Shot)>((((KeyListener.Key K, long Qpc) First, Shot Second) z) => Ms(z.First.Qpc - z.Second.Qpc)) : double.NaN);
				string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZo();
				bool ok2 = num < 120.0;
				string why2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZP();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 3);
				defaultInterpolatedStringHandler.AppendFormatted(array2.Length);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(array3.Length);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZp());
				defaultInterpolatedStringHandler.AppendFormatted(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZQ());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
				R(rows, name2, ok2, why2, defaultInterpolatedStringHandler.ToStringAndClear());
				string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZq();
				bool ok3 = onUi.Count > 0 && onUi.All(((KeyListener.Key K, long Qpc) x) => x.Qpc >= stuckTo);
				string why3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZR();
				string detail;
				if (onUi.Count != 0)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZr());
					defaultInterpolatedStringHandler.AppendFormatted(Ms(onUi[0].Qpc - timestamp), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZQ());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZS());
					detail = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				else
				{
					detail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZs();
				}
				R(rows, name3, ok3, why3, detail);
				string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZT();
				bool ok4 = onUi.Count == 6 && onUi.Select(((KeyListener.Key K, long Qpc) x) => x.K.Up).SequenceEqual(new bool[6] { false, true, false, true, false, true }) && onUi.Zip(array3).All((((KeyListener.Key K, long Qpc) First, Shot Second) z) => Math.Abs(HotkeyRules.Since(z.Second.Tick, z.First.K.TimeMs)) < 100);
				string why4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZt();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
				defaultInterpolatedStringHandler.AppendFormatted(onUi.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZU());
				R(rows, name4, ok4, why4, defaultInterpolatedStringHandler.ToStringAndClear());
				heard.Clear();
				using Process process = Process.Start(new ProcessStartInfo(Environment.ProcessPath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acM())
				{
					RedirectStandardInput = true,
					RedirectStandardOutput = true,
					UseShellExecute = false,
					CreateNoWindow = true
				});
				try
				{
					Task<string> task = process.StandardOutput.ReadLineAsync();
					if (!task.Wait(5000) || task.Result != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKS())
					{
						R(rows, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZu(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZV(), task.IsCompleted ? (task.Result ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZv()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsG());
						return;
					}
					List<Shot> list3 = new List<Shot>();
					Thread thread2 = Tapper(list3, 100, 3, 200);
					Thread.Sleep(800);
					thread2.Join();
					HookProc hookProc = (int n, nint w, nint l) => CallNextHookEx(IntPtr.Zero, n, w, l);
					nint num2 = SetWindowsHookEx(13, hookProc, GetModuleHandle(null), 0u);
					List<Shot> list4 = new List<Shot>();
					if (num2 != IntPtr.Zero)
					{
						Thread thread3 = Tapper(list4, 100, 1, 0, downOnly: true);
						Thread.Sleep(700);
						thread3.Join();
						Application.DoEvents();
						UnhookWindowsHookEx(num2);
						GC.KeepAlive(hookProc);
					}
					list4.Add(Inject(up: true));
					Thread.Sleep(300);
					process.StandardInput.Close();
					long[] arrivals = (from l in process.StandardOutput.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
						where l.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bzA(), StringComparison.Ordinal)
						select long.Parse(l.Split(' ')[1])).ToArray();
					process.WaitForExit(5000);
					Shot[] array4 = list3.Concat(list4).ToArray();
					double[] array5 = array4.Select((Shot s, int i) => (i < arrivals.Length) ? Ms(arrivals[i] - s.Qpc) : double.NaN).ToArray();
					double num3 = ((list3.Count == 6) ? array5.Take(6).Max() : double.NaN);
					double num4 = ((list4.Count == 2 && array5.Length >= 7) ? array5[6] : double.NaN);
					string name5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZW();
					bool ok5 = arrivals.Length == array4.Length && num3 < 120.0;
					string why5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZw();
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 3);
					defaultInterpolatedStringHandler.AppendFormatted(arrivals.Length);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
					defaultInterpolatedStringHandler.AppendFormatted(array4.Length);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZX());
					defaultInterpolatedStringHandler.AppendFormatted(num3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZQ());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
					R(rows, name5, ok5, why5, defaultInterpolatedStringHandler.ToStringAndClear());
					string name6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZx();
					bool ok6 = num2 != IntPtr.Zero && num4 >= 200.0;
					string why6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZY();
					string detail2;
					if (num2 != IntPtr.Zero)
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZy());
						defaultInterpolatedStringHandler.AppendFormatted(num4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZQ());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
						detail2 = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						detail2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZZ();
					}
					R(rows, name6, ok6, why6, detail2);
				}
				finally
				{
					if (!process.HasExited)
					{
						try
						{
							process.Kill();
						}
						catch
						{
						}
					}
				}
			}
		}
		finally
		{
			if (ui != null)
			{
				((IDisposable)ui).Dispose();
			}
		}
	}

	public static int Observer()
	{
		ConcurrentQueue<long> seen = new ConcurrentQueue<long>();
		using (KeyListener.Subscribe(delegate(KeyListener.Key k)
		{
			if (k.Vk == 151)
			{
				seen.Enqueue(Stopwatch.GetTimestamp());
			}
		}))
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			while (!KeyListener.Live && stopwatch.ElapsedMilliseconds < 3000)
			{
				Thread.Sleep(10);
			}
			Console.Out.WriteLine(KeyListener.Live ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKS() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZz());
			Console.Out.Flush();
			try
			{
				Console.In.ReadToEnd();
			}
			catch
			{
			}
			foreach (long item in seen)
			{
				TextWriter @out = Console.Out;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bzA());
				defaultInterpolatedStringHandler.AppendFormatted(item);
				@out.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			Console.Out.Flush();
			return 0;
		}
	}
}
