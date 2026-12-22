using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class D3dKmt
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct D3DKMT_OPENADAPTERFROMGDIDISPLAYNAME
	{
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string DeviceName;

		public uint AdapterHandle;

		public uint LuidLow;

		public int LuidHigh;

		public uint VidPnSourceId;
	}

	private struct D3DKMT_CLOSEADAPTER
	{
		public uint AdapterHandle;
	}

	private struct D3DKMT_QUERYADAPTERINFO
	{
		public uint AdapterHandle;

		public int Type;

		public nint PrivateDriverData;

		public int PrivateDriverDataSize;
	}

	private struct D3DKMT_ENUMADAPTERS2
	{
		public uint NumAdapters;

		public nint Adapters;
	}

	public sealed record HagsCaps(bool Supported, bool Enabled, bool EnabledByDefault)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftU());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSr());
			builder.Append(Supported.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lJ());
			builder.Append(Enabled.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftu());
			builder.Append(EnabledByDefault.ToString());
			return true;
		}
	}

	private const int KMTQAITYPE_WDDM_2_7_CAPS = 70;

	private const int AdapterInfoSize = 20;

	[DllImport("gdi32.dll")]
	private static extern int D3DKMTEnumAdapters2(ref D3DKMT_ENUMADAPTERS2 info);

	[DllImport("gdi32.dll")]
	private static extern int D3DKMTOpenAdapterFromGdiDisplayName(ref D3DKMT_OPENADAPTERFROMGDIDISPLAYNAME info);

	[DllImport("gdi32.dll")]
	private static extern int D3DKMTCloseAdapter(ref D3DKMT_CLOSEADAPTER info);

	[DllImport("gdi32.dll")]
	private static extern int D3DKMTQueryAdapterInfo(ref D3DKMT_QUERYADAPTERINFO info);

	public static HagsCaps? QueryHags()
	{
		HagsCaps hagsCaps = null;
		foreach (HagsCaps item in EnumerateHags())
		{
			hagsCaps = Fold(hagsCaps, item);
		}
		if ((object)hagsCaps != null)
		{
			return hagsCaps;
		}
		foreach (string item2 in CandidateDisplayNames())
		{
			HagsCaps hagsCaps2 = QueryHagsFor(item2);
			if ((object)hagsCaps2 != null)
			{
				return hagsCaps2;
			}
		}
		return null;
	}

	internal static HagsCaps Fold(HagsCaps? acc, HagsCaps next)
	{
		if ((object)acc == null)
		{
			return next;
		}
		return new HagsCaps(acc.Supported || next.Supported, (acc.Supported && acc.Enabled) || (next.Supported && next.Enabled), (acc.Supported && acc.EnabledByDefault) || (next.Supported && next.EnabledByDefault));
	}

	private static IEnumerable<HagsCaps> EnumerateHags()
	{
		uint[] array;
		try
		{
			array = EnumAdapterHandles();
		}
		catch
		{
			yield break;
		}
		uint[] array2 = array;
		uint[] array3 = array2;
		foreach (uint num in array3)
		{
			HagsCaps hagsCaps = null;
			try
			{
				hagsCaps = QueryHagsForHandle(num);
			}
			catch
			{
			}
			finally
			{
				D3DKMT_CLOSEADAPTER d3DKMT_CLOSEADAPTER = default(D3DKMT_CLOSEADAPTER);
				d3DKMT_CLOSEADAPTER.AdapterHandle = num;
				D3DKMT_CLOSEADAPTER info = d3DKMT_CLOSEADAPTER;
				D3DKMTCloseAdapter(ref info);
			}
			if ((object)hagsCaps != null)
			{
				yield return hagsCaps;
			}
		}
	}

	private static IEnumerable<string> CandidateDisplayNames()
	{
		HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		Screen[] array;
		try
		{
			array = Screen.AllScreens;
		}
		catch
		{
			array = Array.Empty<Screen>();
		}
		Screen[] array2 = array;
		Screen[] array3 = array2;
		foreach (Screen screen in array3)
		{
			if (!string.IsNullOrEmpty(screen.DeviceName) && seen.Add(screen.DeviceName))
			{
				yield return screen.DeviceName;
			}
		}
		for (int i = 1; i <= 4; i++)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftV());
			defaultInterpolatedStringHandler.AppendFormatted(i);
			string text = defaultInterpolatedStringHandler.ToStringAndClear();
			if (seen.Add(text))
			{
				yield return text;
			}
		}
	}

	private static uint[] EnumAdapterHandles()
	{
		D3DKMT_ENUMADAPTERS2 d3DKMT_ENUMADAPTERS = default(D3DKMT_ENUMADAPTERS2);
		d3DKMT_ENUMADAPTERS.NumAdapters = 0u;
		d3DKMT_ENUMADAPTERS.Adapters = IntPtr.Zero;
		D3DKMT_ENUMADAPTERS2 info = d3DKMT_ENUMADAPTERS;
		if (D3DKMTEnumAdapters2(ref info) < 0 || info.NumAdapters == 0)
		{
			return Array.Empty<uint>();
		}
		int num = (int)Math.Min(info.NumAdapters, 64u);
		nint num2 = Marshal.AllocHGlobal(num * 20);
		try
		{
			d3DKMT_ENUMADAPTERS = default(D3DKMT_ENUMADAPTERS2);
			d3DKMT_ENUMADAPTERS.NumAdapters = (uint)num;
			d3DKMT_ENUMADAPTERS.Adapters = num2;
			D3DKMT_ENUMADAPTERS2 info2 = d3DKMT_ENUMADAPTERS;
			if (D3DKMTEnumAdapters2(ref info2) < 0)
			{
				return Array.Empty<uint>();
			}
			int num3 = (int)Math.Min(info2.NumAdapters, (uint)num);
			List<uint> list = new List<uint>(num3);
			for (int i = 0; i < num3; i++)
			{
				uint num4 = (uint)Marshal.ReadInt32(num2, i * 20);
				if (num4 != 0)
				{
					list.Add(num4);
				}
			}
			return list.ToArray();
		}
		finally
		{
			Marshal.FreeHGlobal(num2);
		}
	}

	private static HagsCaps? QueryHagsFor(string displayName)
	{
		D3DKMT_OPENADAPTERFROMGDIDISPLAYNAME d3DKMT_OPENADAPTERFROMGDIDISPLAYNAME = default(D3DKMT_OPENADAPTERFROMGDIDISPLAYNAME);
		d3DKMT_OPENADAPTERFROMGDIDISPLAYNAME.DeviceName = displayName;
		D3DKMT_OPENADAPTERFROMGDIDISPLAYNAME info = d3DKMT_OPENADAPTERFROMGDIDISPLAYNAME;
		if (D3DKMTOpenAdapterFromGdiDisplayName(ref info) < 0 || info.AdapterHandle == 0)
		{
			return null;
		}
		try
		{
			return QueryHagsForHandle(info.AdapterHandle);
		}
		catch
		{
			return null;
		}
		finally
		{
			D3DKMT_CLOSEADAPTER d3DKMT_CLOSEADAPTER = default(D3DKMT_CLOSEADAPTER);
			d3DKMT_CLOSEADAPTER.AdapterHandle = info.AdapterHandle;
			D3DKMT_CLOSEADAPTER info2 = d3DKMT_CLOSEADAPTER;
			D3DKMTCloseAdapter(ref info2);
		}
	}

	private static HagsCaps? QueryHagsForHandle(uint adapter)
	{
		nint num = Marshal.AllocHGlobal(4);
		try
		{
			Marshal.WriteInt32(num, 0);
			D3DKMT_QUERYADAPTERINFO d3DKMT_QUERYADAPTERINFO = default(D3DKMT_QUERYADAPTERINFO);
			d3DKMT_QUERYADAPTERINFO.AdapterHandle = adapter;
			d3DKMT_QUERYADAPTERINFO.Type = 70;
			d3DKMT_QUERYADAPTERINFO.PrivateDriverData = num;
			d3DKMT_QUERYADAPTERINFO.PrivateDriverDataSize = 4;
			D3DKMT_QUERYADAPTERINFO info = d3DKMT_QUERYADAPTERINFO;
			if (D3DKMTQueryAdapterInfo(ref info) < 0)
			{
				return null;
			}
			uint num2 = (uint)Marshal.ReadInt32(num);
			return new HagsCaps((num2 & 1) != 0, (num2 & 2) != 0, (num2 & 4) != 0);
		}
		finally
		{
			Marshal.FreeHGlobal(num);
		}
	}
}
