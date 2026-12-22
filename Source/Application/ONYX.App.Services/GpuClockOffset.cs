using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class GpuClockOffset
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int InitDelegate();

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int EnumGpusDelegate([Out] nint[] handles, out int count);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int Pstates20Delegate(nint gpu, nint data);

	public sealed record ClockState(int DeltaKhz, int MinKhz, int MaxKhz, bool Editable)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvt());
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
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvU());
			builder.Append(DeltaKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvu());
			builder.Append(MinKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvV());
			builder.Append(MaxKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvv());
			builder.Append(Editable.ToString());
			return true;
		}
	}

	private const uint FnInitialize = 22079528u;

	private const uint FnEnumPhysicalGPUs = 3853292063u;

	private const uint FnGetPstates20 = 1878528531u;

	private const uint FnSetPstates20 = 256749163u;

	private const int HeaderSize = 20;

	private const int ClockEntrySize = 44;

	private const int VoltEntrySize = 24;

	private const int PstateStride = 456;

	private const int V1Size = 7316;

	private const int V2OvSize = 84;

	private const int V2Size = 7400;

	private const int GpuDomainId = 0;

	public const int SafetyCapKhz = 300000;

	[DllImport("nvapi64.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "nvapi_QueryInterface")]
	private static extern nint QueryInterface(uint id);

	private static T? GetDelegate<T>(uint id) where T : Delegate
	{
		try
		{
			nint num = QueryInterface(id);
			return (num == IntPtr.Zero) ? null : Marshal.GetDelegateForFunctionPointer<T>(num);
		}
		catch
		{
			return null;
		}
	}

	private static nint FirstGpu()
	{
		InitDelegate @delegate = GetDelegate<InitDelegate>(22079528u);
		if (@delegate == null || @delegate() != 0)
		{
			return IntPtr.Zero;
		}
		EnumGpusDelegate delegate2 = GetDelegate<EnumGpusDelegate>(3853292063u);
		if (delegate2 == null)
		{
			return IntPtr.Zero;
		}
		nint[] array = new nint[64];
		if (delegate2(array, out var count) != 0 || count <= 0)
		{
			return IntPtr.Zero;
		}
		return array[0];
	}

	public static ClockState? Read()
	{
		try
		{
			nint num = FirstGpu();
			Pstates20Delegate @delegate = GetDelegate<Pstates20Delegate>(1878528531u);
			if (num == IntPtr.Zero || @delegate == null)
			{
				return null;
			}
			(int, uint)[] array = new(int, uint)[2]
			{
				(7400, 2u),
				(7316, 1u)
			};
			for (int i = 0; i < array.Length; i++)
			{
				(int, uint) tuple = array[i];
				int item = tuple.Item1;
				uint item2 = tuple.Item2;
				nint num2 = Marshal.AllocHGlobal(item);
				try
				{
					for (int j = 0; j < item; j += 8)
					{
						Marshal.WriteInt64(num2, Math.Min(j, item - 8), 0L);
					}
					Marshal.WriteInt32(num2, 0, (int)(item | (item2 << 16)));
					if (@delegate(num, num2) != 0)
					{
						continue;
					}
					return ParseState(num2);
				}
				finally
				{
					Marshal.FreeHGlobal(num2);
				}
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	private static ClockState? ParseState(nint buffer)
	{
		int num = Marshal.ReadInt32(buffer, 8);
		int num2 = Marshal.ReadInt32(buffer, 12);
		bool flag = ((num < 1 || num > 16) ? true : false);
		if (!flag)
		{
			flag = ((num2 < 1 || num2 > 8) ? true : false);
		}
		if (flag)
		{
			return null;
		}
		for (int i = 0; i < num; i++)
		{
			int num3 = 20 + i * 456;
			if (Marshal.ReadInt32(buffer, num3) != 0)
			{
				continue;
			}
			for (int j = 0; j < num2; j++)
			{
				int num4 = num3 + 8 + j * 44;
				if (Marshal.ReadInt32(buffer, num4) == 0)
				{
					bool editable = (Marshal.ReadInt32(buffer, num4 + 8) & 1) != 0;
					int num5 = Marshal.ReadInt32(buffer, num4 + 12);
					int num6 = Marshal.ReadInt32(buffer, num4 + 16);
					int num7 = Marshal.ReadInt32(buffer, num4 + 20);
					if (num6 > 0 || num7 < 0 || num7 > 6000000 || num6 < -6000000 || num5 < num6 || num5 > num7)
					{
						return null;
					}
					return new ClockState(num5, num6, num7, editable);
				}
			}
		}
		return null;
	}

	public static bool Set(int deltaKhz)
	{
		try
		{
			ClockState clockState = Read();
			if ((object)clockState == null || !clockState.Editable)
			{
				return false;
			}
			int val = Math.Clamp(deltaKhz, Math.Max(clockState.MinKhz, -300000), Math.Min(clockState.MaxKhz, 300000));
			nint num = FirstGpu();
			Pstates20Delegate @delegate = GetDelegate<Pstates20Delegate>(256749163u);
			if (num == IntPtr.Zero || @delegate == null)
			{
				return false;
			}
			(int, uint)[] array = new(int, uint)[2]
			{
				(7400, 2u),
				(7316, 1u)
			};
			for (int i = 0; i < array.Length; i++)
			{
				(int, uint) tuple = array[i];
				int item = tuple.Item1;
				uint item2 = tuple.Item2;
				nint num2 = Marshal.AllocHGlobal(item);
				try
				{
					for (int j = 0; j < item; j += 8)
					{
						Marshal.WriteInt64(num2, Math.Min(j, item - 8), 0L);
					}
					Marshal.WriteInt32(num2, 0, (int)(item | (item2 << 16)));
					Marshal.WriteInt32(num2, 8, 1);
					Marshal.WriteInt32(num2, 12, 1);
					int num3 = 20;
					Marshal.WriteInt32(num2, num3, 0);
					int num4 = num3 + 8;
					Marshal.WriteInt32(num2, num4, 0);
					Marshal.WriteInt32(num2, num4 + 12, val);
					if (@delegate(num, num2) == 0)
					{
						return true;
					}
				}
				finally
				{
					Marshal.FreeHGlobal(num2);
				}
			}
			return false;
		}
		catch
		{
			return false;
		}
	}
}
