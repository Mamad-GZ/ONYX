using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using System.Windows.Forms;
using Vortice;
using Vortice.DXGI;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

[SupportedOSPlatform("windows")]
public static class MonitorEnum
{
	public sealed record MonInfo(int Adapter, int Output, int Width, int Height, int X, int Y, bool Primary, bool NvidiaAdapter = false, int RefreshHz = 0, bool AmdAdapter = false)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHg());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHH());
			builder.Append(Adapter.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LW());
			builder.Append(Output.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHh());
			builder.Append(Width.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eys());
			builder.Append(Height.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.li());
			builder.Append(X.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LP());
			builder.Append(Y.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHI());
			builder.Append(Primary.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHi());
			builder.Append(NvidiaAdapter.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHJ());
			builder.Append(RefreshHz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHj());
			builder.Append(AmdAdapter.ToString());
			return true;
		}
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct DEVMODE
	{
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string dmDeviceName;

		public ushort dmSpecVersion;

		public ushort dmDriverVersion;

		public ushort dmSize;

		public ushort dmDriverExtra;

		public uint dmFields;

		public int dmPositionX;

		public int dmPositionY;

		public uint dmDisplayOrientation;

		public uint dmDisplayFixedOutput;

		public short dmColor;

		public short dmDuplex;

		public short dmYResolution;

		public short dmTTOption;

		public short dmCollate;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string dmFormName;

		public ushort dmLogPixels;

		public uint dmBitsPerPel;

		public uint dmPelsWidth;

		public uint dmPelsHeight;

		public uint dmDisplayFlags;

		public uint dmDisplayFrequency;

		public uint dmICMMethod;

		public uint dmICMIntent;

		public uint dmMediaType;

		public uint dmDitherType;

		public uint dmReserved1;

		public uint dmReserved2;

		public uint dmPanningWidth;

		public uint dmPanningHeight;
	}

	private const int EnumCurrentSettings = -1;

	public static int RefreshOf(string? deviceName)
	{
		if (string.IsNullOrEmpty(deviceName))
		{
			return 0;
		}
		try
		{
			DEVMODE dEVMODE = default(DEVMODE);
			dEVMODE.dmSize = (ushort)Marshal.SizeOf<DEVMODE>();
			DEVMODE devMode = dEVMODE;
			if (!EnumDisplaySettings(deviceName, -1, ref devMode))
			{
				return 0;
			}
			return (int)((devMode.dmDisplayFrequency > 1) ? devMode.dmDisplayFrequency : 0);
		}
		catch
		{
			return 0;
		}
	}

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool EnumDisplaySettings(string deviceName, int modeNum, ref DEVMODE devMode);

	public static List<MonInfo> List()
	{
		List<MonInfo> list = FromDxgi();
		if (list.Count <= 0)
		{
			return FromScreens();
		}
		return list;
	}

	private static List<MonInfo> FromDxgi()
	{
		List<MonInfo> list = new List<MonInfo>();
		try
		{
			using IDXGIFactory1 iDXGIFactory = DXGI.CreateDXGIFactory1<IDXGIFactory1>();
			IDXGIAdapter1 adapterOut;
			for (uint num = 0u; iDXGIFactory.EnumAdapters1(num, out adapterOut).Success; num++)
			{
				using (adapterOut)
				{
					bool nvidiaAdapter = false;
					bool amdAdapter = false;
					try
					{
						uint vendorId = adapterOut.Description1.VendorId;
						nvidiaAdapter = vendorId == 4318;
						amdAdapter = vendorId == 4098;
					}
					catch
					{
					}
					IDXGIOutput outputOut;
					for (uint num2 = 0u; adapterOut.EnumOutputs(num2, out outputOut).Success; num2++)
					{
						using (outputOut)
						{
							try
							{
								OutputDescription description = outputOut.Description;
								RawRect desktopCoordinates = description.DesktopCoordinates;
								int num3 = desktopCoordinates.Right - desktopCoordinates.Left;
								int num4 = desktopCoordinates.Bottom - desktopCoordinates.Top;
								if (num3 > 0 && num4 > 0)
								{
									list.Add(new MonInfo((int)num, (int)num2, num3, num4, desktopCoordinates.Left, desktopCoordinates.Top, desktopCoordinates.Left == 0 && desktopCoordinates.Top == 0, nvidiaAdapter, RefreshOf(description.DeviceName), amdAdapter));
								}
							}
							catch
							{
							}
						}
					}
				}
			}
			return list;
		}
		catch
		{
			return new List<MonInfo>();
		}
	}

	private static List<MonInfo> FromScreens()
	{
		List<MonInfo> list = new List<MonInfo>();
		try
		{
			Screen[] allScreens = Screen.AllScreens;
			for (int i = 0; i < allScreens.Length; i++)
			{
				Rectangle bounds = allScreens[i].Bounds;
				list.Add(new MonInfo(0, i, bounds.Width, bounds.Height, bounds.X, bounds.Y, allScreens[i].Primary, NvidiaAdapter: false, RefreshOf(allScreens[i].DeviceName)));
			}
		}
		catch
		{
		}
		return list;
	}
}
