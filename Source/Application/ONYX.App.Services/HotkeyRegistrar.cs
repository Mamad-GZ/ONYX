using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed class HotkeyRegistrar : NativeWindow, IDisposable
{
	internal readonly record struct Slot(string Name, Func<(uint Mod, uint Vk)> Get, Action Fire)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGq());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBa());
			builder.Append((object?)Name);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGR());
			builder.Append(Get);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGr());
			builder.Append(Fire);
			return true;
		}
	}

	private const int WM_HOTKEY = 786;

	private const uint MOD_NOREPEAT = 16384u;

	private const uint ModBits = 15u;

	private readonly Slot[] _slots;

	private readonly (uint Mod, uint Vk)[] _bound;

	private readonly bool[] _failLogged;

	private bool _suspended;

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool RegisterHotKey(nint hWnd, int id, uint mods, uint vk);

	[DllImport("user32.dll")]
	private static extern bool UnregisterHotKey(nint hWnd, int id);

	[DllImport("user32.dll")]
	private static extern int GetMessageTime();

	internal static uint MessageTime()
	{
		return (uint)GetMessageTime();
	}

	public HotkeyRegistrar(Slot[] slots)
	{
		_slots = slots;
		_bound = new(uint, uint)[slots.Length];
		_failLogged = new bool[slots.Length];
		CreateHandle(new CreateParams());
		Sync();
	}

	public void Sync()
	{
		if (base.Handle == IntPtr.Zero)
		{
			return;
		}
		for (int i = 0; i < _slots.Length; i++)
		{
			(uint, uint) tuple = (_suspended ? (0u, 0u) : _slots[i].Get());
			tuple.Item1 &= 15u;
			(uint, uint) tuple2 = tuple;
			(uint, uint) tuple3 = _bound[i];
			if (tuple2.Item1 == tuple3.Item1 && tuple2.Item2 == tuple3.Item2)
			{
				continue;
			}
			if (_bound[i].Vk != 0)
			{
				try
				{
					UnregisterHotKey(base.Handle, i);
				}
				catch
				{
				}
			}
			_bound[i] = (Mod: 0u, Vk: 0u);
			if (tuple.Item2 != 0)
			{
				if (RegisterHotKey(base.Handle, i, tuple.Item1 | 0x4000u, tuple.Item2))
				{
					_bound[i] = tuple;
					_failLogged[i] = false;
				}
				else if (!_failLogged[i])
				{
					_failLogged[i] = true;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(112, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWv());
					defaultInterpolatedStringHandler.AppendFormatted(_slots[i].Name);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWW());
					defaultInterpolatedStringHandler.AppendFormatted(HotkeyRules.Text(tuple.Item1, tuple.Item2));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWw());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWX());
					defaultInterpolatedStringHandler.AppendFormatted(Marshal.GetLastWin32Error());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWx());
					LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
		}
	}

	public void SetSuspended(bool v)
	{
		if (_suspended != v)
		{
			_suspended = v;
			Sync();
		}
	}

	protected override void WndProc(ref Message m)
	{
		if (m.Msg == 786)
		{
			int num = ((IntPtr)m.WParam).ToInt32();
			if (num >= 0 && num < _slots.Length)
			{
				try
				{
					_slots[num].Fire();
					return;
				}
				catch
				{
					return;
				}
			}
		}
		base.WndProc(ref m);
	}

	public void Dispose()
	{
		if (base.Handle != IntPtr.Zero)
		{
			for (int i = 0; i < _bound.Length; i++)
			{
				if (_bound[i].Vk != 0)
				{
					try
					{
						UnregisterHotKey(base.Handle, i);
					}
					catch
					{
					}
				}
			}
		}
		Array.Clear(_bound);
		try
		{
			DestroyHandle();
		}
		catch
		{
		}
	}
}
