using System;
using System.Collections.Generic;
using System.Linq;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal sealed class WinUsbLianLiSource : ILianLiDongleSource
{
	public static readonly Guid InterfaceGuid = new Guid("1D4B2365-4749-48EA-B38A-7C6FDDDD7E26");

	private const int MaxListChars = 65536;

	public bool IsPresent()
	{
		IReadOnlyList<string> source = ListInterfaces();
		if (source.Any((string p) => p.Contains("vid_0416&pid_8040", StringComparison.OrdinalIgnoreCase)))
		{
			return source.Any((string p) => p.Contains("vid_0416&pid_8041", StringComparison.OrdinalIgnoreCase));
		}
		return false;
	}

	public bool TryOpen(out IUsbPipe? tx, out IUsbPipe? rx, out string why)
	{
		tx = (rx = null);
		string text = null;
		string text2 = null;
		foreach (string item in ListInterfaces())
		{
			string text3 = item.ToLowerInvariant();
			if (text3.Contains("vid_0416&pid_8040"))
			{
				text = item;
			}
			else if (text3.Contains("vid_0416&pid_8041"))
			{
				text2 = item;
			}
		}
		if (text == null || text2 == null)
		{
			why = "none";
			return false;
		}
		WinUsbPipe winUsbPipe = WinUsbPipe.Open(text, out string why2);
		if (winUsbPipe == null)
		{
			why = "tx " + why2;
			return false;
		}
		WinUsbPipe winUsbPipe2 = WinUsbPipe.Open(text2, out string why3);
		if (winUsbPipe2 == null)
		{
			winUsbPipe.Dispose();
			why = "rx " + why3;
			return false;
		}
		tx = winUsbPipe;
		rx = winUsbPipe2;
		why = "";
		return true;
	}

	private static IReadOnlyList<string> ListInterfaces()
	{
		Guid interfaceClassGuid = InterfaceGuid;
		for (int i = 0; i < 3; i++)
		{
			if (HidNative.CM_Get_Device_Interface_List_SizeW(out var length, ref interfaceClassGuid, null, 0) != 0 || length <= 1 || length > 65536)
			{
				return Array.Empty<string>();
			}
			char[] array = new char[length];
			switch (HidNative.CM_Get_Device_Interface_ListW(ref interfaceClassGuid, null, array, length, 0))
			{
			case 0:
				return HidPathParse.SplitMultiSz(array);
			default:
				return Array.Empty<string>();
			case 26:
				break;
			}
		}
		return Array.Empty<string>();
	}
}
