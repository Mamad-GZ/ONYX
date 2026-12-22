using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed class PowerPlanAccess
{
	internal interface INative
	{
		uint GetActive(out Guid scheme);

		uint SetActive(Guid scheme);

		uint Read(Guid scheme, Guid subgroup, Guid setting, bool ac, out uint value);

		uint Write(Guid scheme, Guid subgroup, Guid setting, bool ac, uint value);
	}

	private sealed class Win32 : INative
	{
		public uint GetActive(out Guid scheme)
		{
			scheme = default(Guid);
			nint scheme2 = IntPtr.Zero;
			try
			{
				uint num = PowerGetActiveScheme(IntPtr.Zero, out scheme2);
				if (num != 0)
				{
					return num;
				}
				if (scheme2 == IntPtr.Zero)
				{
					return 13u;
				}
				scheme = Marshal.PtrToStructure<Guid>(scheme2);
				return 0u;
			}
			finally
			{
				if (scheme2 != IntPtr.Zero)
				{
					LocalFree(scheme2);
				}
			}
		}

		public uint SetActive(Guid scheme)
		{
			return PowerSetActiveScheme(IntPtr.Zero, ref scheme);
		}

		public uint Read(Guid scheme, Guid subgroup, Guid setting, bool ac, out uint value)
		{
			if (!ac)
			{
				return PowerReadDCValueIndex(IntPtr.Zero, ref scheme, ref subgroup, ref setting, out value);
			}
			return PowerReadACValueIndex(IntPtr.Zero, ref scheme, ref subgroup, ref setting, out value);
		}

		public uint Write(Guid scheme, Guid subgroup, Guid setting, bool ac, uint value)
		{
			if (!ac)
			{
				return PowerWriteDCValueIndex(IntPtr.Zero, ref scheme, ref subgroup, ref setting, value);
			}
			return PowerWriteACValueIndex(IntPtr.Zero, ref scheme, ref subgroup, ref setting, value);
		}

		[DllImport("powrprof.dll", ExactSpelling = true)]
		private static extern uint PowerGetActiveScheme(nint root, out nint scheme);

		[DllImport("powrprof.dll", ExactSpelling = true)]
		private static extern uint PowerSetActiveScheme(nint root, ref Guid scheme);

		[DllImport("powrprof.dll", ExactSpelling = true)]
		private static extern uint PowerReadACValueIndex(nint root, ref Guid scheme, ref Guid subgroup, ref Guid setting, out uint value);

		[DllImport("powrprof.dll", ExactSpelling = true)]
		private static extern uint PowerReadDCValueIndex(nint root, ref Guid scheme, ref Guid subgroup, ref Guid setting, out uint value);

		[DllImport("powrprof.dll", ExactSpelling = true)]
		private static extern uint PowerWriteACValueIndex(nint root, ref Guid scheme, ref Guid subgroup, ref Guid setting, uint value);

		[DllImport("powrprof.dll", ExactSpelling = true)]
		private static extern uint PowerWriteDCValueIndex(nint root, ref Guid scheme, ref Guid subgroup, ref Guid setting, uint value);

		[DllImport("kernel32.dll", ExactSpelling = true)]
		private static extern nint LocalFree(nint memory);
	}

	internal static readonly Guid PcieSubgroup = new Guid(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfX());

	internal static readonly Guid AspmSetting = new Guid(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efx());

	private readonly INative _native;

	private readonly Func<string, bool> _expired;

	private readonly Action<string> _warn;

	internal PowerPlanAccess(Func<string, bool> expired, Action<string> warn, INative? native = null)
	{
		INative native2 = native ?? new Win32();
		_native = native2;
		_expired = expired;
		_warn = warn;
	}

	internal Guid? GetActive()
	{
		Guid scheme = default(Guid);
		if (!Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfU(), () => _native.GetActive(out scheme)))
		{
			return null;
		}
		return scheme;
	}

	internal bool SetActive(Guid? scheme = null)
	{
		Guid? guid = scheme ?? GetActive();
		if (guid.HasValue)
		{
			Guid id = guid.GetValueOrDefault();
			return Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efu(), () => _native.SetActive(id));
		}
		return false;
	}

	internal (int? Ac, int? Dc) ReadAspm()
	{
		Guid? active = GetActive();
		Guid scheme;
		if (active.HasValue)
		{
			scheme = active.GetValueOrDefault();
			return (Ac: Read(ac: true), Dc: Read(ac: false));
		}
		return (Ac: null, Dc: null);
		int? Read(bool ac)
		{
			uint value = 0u;
			if (!Call(ac ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gkl() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkL(), () => _native.Read(scheme, PcieSubgroup, AspmSetting, ac, out value)) || value > int.MaxValue)
			{
				return null;
			}
			return (int)value;
		}
	}

	internal bool WriteAspm(bool ac, int value)
	{
		if (value >= 0)
		{
			Guid? active = GetActive();
			if (active.HasValue)
			{
				Guid scheme = active.GetValueOrDefault();
				return Call(ac ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfV(), () => _native.Write(scheme, PcieSubgroup, AspmSetting, ac, (uint)value));
			}
		}
		return false;
	}

	private bool Call(string step, Func<uint> operation)
	{
		if (_expired(step))
		{
			return false;
		}
		try
		{
			uint num = operation();
			if (num == 0)
			{
				return true;
			}
			Action<string> warn = _warn;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfW());
			defaultInterpolatedStringHandler.AppendFormatted(step);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efw());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			warn(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		catch (Exception ex)
		{
			Action<string> warn2 = _warn;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(17, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfW());
			defaultInterpolatedStringHandler2.AppendFormatted(step);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNp());
			defaultInterpolatedStringHandler2.AppendFormatted(ex.GetType().Name);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			warn2(defaultInterpolatedStringHandler2.ToStringAndClear());
		}
		return false;
	}
}
