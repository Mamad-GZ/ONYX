using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class KeyListener
{
	internal readonly record struct Key(uint Vk, bool Up, uint TimeMs, uint Mods)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgO());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ggo());
			builder.Append(Vk.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgP());
			builder.Append(Up.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ggp());
			builder.Append(TimeMs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgQ());
			builder.Append(Mods.ToString());
			return true;
		}
	}

	private sealed class Sub : IDisposable
	{
		public readonly Action<Key> OnKey;

		public Sub(Action<Key> onKey)
		{
			OnKey = onKey;
		}

		public void Dispose()
		{
			lock (Gate)
			{
				_subs = Array.FindAll(_subs, (Sub x) => x != this);
			}
		}
	}

	private delegate nint WndProcFn(nint hwnd, uint msg, nint wParam, nint lParam);

	private struct MSG
	{
		public nint hwnd;

		public uint message;

		public nint wParam;

		public nint lParam;

		public uint time;

		public int ptX;

		public int ptY;

		public uint lPrivate;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct WNDCLASSEX
	{
		public uint cbSize;

		public uint style;

		public nint lpfnWndProc;

		public int cbClsExtra;

		public int cbWndExtra;

		public nint hInstance;

		public nint hIcon;

		public nint hCursor;

		public nint hbrBackground;

		public string? lpszMenuName;

		public string lpszClassName;

		public nint hIconSm;
	}

	private struct RAWINPUTDEVICE
	{
		public ushort usUsagePage;

		public ushort usUsage;

		public uint dwFlags;

		public nint hwndTarget;
	}

	private struct RAWINPUTHEADER
	{
		public uint dwType;

		public uint dwSize;

		public nint hDevice;

		public nint wParam;
	}

	private const uint WM_INPUT = 255u;

	private const uint WM_TIMER = 275u;

	private const uint RIDEV_INPUTSINK = 256u;

	private const uint RID_INPUT = 268435459u;

	private const uint RIM_TYPEKEYBOARD = 1u;

	private const ushort RI_KEY_BREAK = 1;

	private const int THREAD_PRIORITY_TIME_CRITICAL = 15;

	private static readonly nint HWND_MESSAGE = new IntPtr(-3);

	private const string ClassName = "ONYX.KeyListener";

	private const uint CheckMs = 30000u;

	private static readonly nuint CheckTimerId = new UIntPtr(1u);

	private static readonly object Gate = new object();

	private static volatile Sub[] _subs = Array.Empty<Sub>();

	private static Thread? _thread;

	private static volatile bool _live;

	private static bool _lossLogged;

	private static nint _hwnd;

	private static WndProcFn? _proc;

	private static readonly uint HeaderSize = (uint)Marshal.SizeOf<RAWINPUTHEADER>();

	public static bool Live => _live;

	public static IDisposable Subscribe(Action<Key> onKey)
	{
		Sub sub = new Sub(onKey);
		lock (Gate)
		{
			Sub[] subs = _subs;
			int num = 0;
			Sub[] array = new Sub[1 + subs.Length];
			ReadOnlySpan<Sub> readOnlySpan = new ReadOnlySpan<Sub>(subs);
			readOnlySpan.CopyTo(new Span<Sub>(array).Slice(num, readOnlySpan.Length));
			num += readOnlySpan.Length;
			array[num] = sub;
			num++;
			_subs = array;
			if (_thread == null)
			{
				_thread = new Thread(Run)
				{
					IsBackground = true,
					Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZj()
				};
				_thread.Start();
			}
		}
		return sub;
	}

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern ushort RegisterClassEx(ref WNDCLASSEX wc);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern nint CreateWindowEx(uint exStyle, string cls, string name, uint style, int x, int y, int w, int h, nint parent, nint menu, nint inst, nint param);

	[DllImport("user32.dll")]
	private static extern nint DefWindowProc(nint h, uint m, nint w, nint l);

	[DllImport("user32.dll")]
	private static extern int GetMessage(out MSG m, nint hwnd, uint min, uint max);

	[DllImport("user32.dll")]
	private static extern nint DispatchMessage(ref MSG m);

	[DllImport("user32.dll")]
	private static extern nuint SetTimer(nint h, nuint id, uint ms, nint fn);

	[DllImport("user32.dll")]
	private static extern int GetMessageTime();

	[DllImport("user32.dll")]
	private static extern short GetAsyncKeyState(int vk);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool RegisterRawInputDevices(RAWINPUTDEVICE[] d, uint n, uint cb);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern uint GetRegisteredRawInputDevices([Out] RAWINPUTDEVICE[]? d, ref uint n, uint cb);

	[DllImport("user32.dll")]
	private unsafe static extern uint GetRawInputData(nint hRaw, uint cmd, byte* data, ref uint size, uint headerSize);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	private static extern nint GetModuleHandle(string? name);

	[DllImport("kernel32.dll")]
	private static extern nint GetCurrentThread();

	[DllImport("kernel32.dll")]
	private static extern bool SetThreadPriority(nint h, int p);

	private static void Run()
	{
		try
		{
			try
			{
				SetThreadPriority(GetCurrentThread(), 15);
			}
			catch
			{
			}
			_proc = WndProc;
			nint moduleHandle = GetModuleHandle(null);
			WNDCLASSEX wNDCLASSEX = default(WNDCLASSEX);
			wNDCLASSEX.cbSize = (uint)Marshal.SizeOf<WNDCLASSEX>();
			wNDCLASSEX.lpfnWndProc = Marshal.GetFunctionPointerForDelegate(_proc);
			wNDCLASSEX.hInstance = moduleHandle;
			wNDCLASSEX.lpszClassName = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZK();
			WNDCLASSEX wc = wNDCLASSEX;
			if (RegisterClassEx(ref wc) == 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(88, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZk());
				defaultInterpolatedStringHandler.AppendFormatted(Marshal.GetLastWin32Error());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZL());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				return;
			}
			_hwnd = CreateWindowEx(0u, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZK(), 0u, 0, 0, 0, 0, HWND_MESSAGE, IntPtr.Zero, moduleHandle, IntPtr.Zero);
			if (_hwnd == IntPtr.Zero)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(87, 1);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZl());
				defaultInterpolatedStringHandler2.AppendFormatted(Marshal.GetLastWin32Error());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZL());
				LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear());
				return;
			}
			string message;
			if (!Register())
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(95, 1);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZM());
				defaultInterpolatedStringHandler3.AppendFormatted(Marshal.GetLastWin32Error());
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZL());
				message = defaultInterpolatedStringHandler3.ToStringAndClear();
			}
			else
			{
				message = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZm();
			}
			LogService.Info(message);
			SetTimer(_hwnd, CheckTimerId, 30000u, IntPtr.Zero);
			MSG m;
			while (GetMessage(out m, IntPtr.Zero, 0u, 0u) > 0)
			{
				DispatchMessage(ref m);
			}
		}
		catch (Exception ex)
		{
			_live = false;
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZN(), ex);
		}
	}

	private static bool Register()
	{
		return _live = RegisterRawInputDevices(new RAWINPUTDEVICE[1]
		{
			new RAWINPUTDEVICE
			{
				usUsagePage = 1,
				usUsage = 6,
				dwFlags = 256u,
				hwndTarget = _hwnd
			}
		}, 1u, (uint)Marshal.SizeOf<RAWINPUTDEVICE>());
	}

	private static bool StillOurs()
	{
		uint cb = (uint)Marshal.SizeOf<RAWINPUTDEVICE>();
		uint n = 0u;
		GetRegisteredRawInputDevices(null, ref n, cb);
		if (n == 0)
		{
			return false;
		}
		RAWINPUTDEVICE[] array = new RAWINPUTDEVICE[n];
		uint registeredRawInputDevices = GetRegisteredRawInputDevices(array, ref n, cb);
		if (registeredRawInputDevices == uint.MaxValue)
		{
			return false;
		}
		for (int i = 0; i < registeredRawInputDevices; i++)
		{
			if (array[i].usUsagePage == 1 && array[i].usUsage == 6)
			{
				if (array[i].hwndTarget == _hwnd)
				{
					return (array[i].dwFlags & 0x100) != 0;
				}
				return false;
			}
		}
		return false;
	}

	private static void Recheck()
	{
		if (StillOurs())
		{
			_live = true;
			return;
		}
		bool flag = Register();
		if (!(_lossLogged && flag))
		{
			_lossLogged = true;
			string message;
			if (!flag)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(87, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZn());
				defaultInterpolatedStringHandler.AppendFormatted(Marshal.GetLastWin32Error());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				message = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				message = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZO();
			}
			LogService.Warn(message);
		}
	}

	private static nint WndProc(nint h, uint msg, nint w, nint l)
	{
		try
		{
			switch (msg)
			{
			case 255u:
				OnInput(l);
				break;
			case 275u:
				if (w == (nint)CheckTimerId)
				{
					Recheck();
					return IntPtr.Zero;
				}
				break;
			}
		}
		catch
		{
		}
		return DefWindowProc(h, msg, w, l);
	}

	private unsafe static void OnInput(nint hRaw)
	{
		Sub[] subs = _subs;
		if (subs.Length == 0)
		{
			return;
		}
		byte* ptr = stackalloc byte[64];
		uint size = 64u;
		uint rawInputData = GetRawInputData(hRaw, 268435459u, ptr, ref size, HeaderSize);
		if (rawInputData == uint.MaxValue || rawInputData < HeaderSize + 16 || *(uint*)ptr != 1)
		{
			return;
		}
		byte* ptr2 = ptr + HeaderSize;
		uint num = *(ushort*)(ptr2 + (nint)3 * (nint)2);
		if (num == 0 || num == 255)
		{
			return;
		}
		Key obj = new Key(num, (*(ushort*)(ptr2 + 2) & 1) != 0, (uint)GetMessageTime(), ModsNow());
		Sub[] array = subs;
		foreach (Sub sub in array)
		{
			try
			{
				sub.OnKey(obj);
			}
			catch
			{
			}
		}
	}

	private static uint ModsNow()
	{
		uint num = 0u;
		if (Down(18))
		{
			num |= 1u;
		}
		if (Down(17))
		{
			num |= 2u;
		}
		if (Down(16))
		{
			num |= 4u;
		}
		if (Down(91) || Down(92))
		{
			num |= 8u;
		}
		return num;
	}

	private static bool Down(int vk)
	{
		return (GetAsyncKeyState(vk) & 0x8000) != 0;
	}
}
