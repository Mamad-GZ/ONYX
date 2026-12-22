using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal sealed class DeepCoolLinkWin32 : IDeepCoolLink, IDisposable
{
	private readonly WinHidBackend _hid;

	private DeepCoolLinkWin32(WinHidBackend hid)
	{
		_hid = hid;
	}

	public static DeepCoolOpen Open()
	{
		RgbHardwareGuard.OnConstruct("deepcool");
		List<HidCandidate> list = (from c in new WinHidEnumerator().Enumerate()
			where c.Vid == 13875 && (object)DeepCoolModel.ByPid(c.Pid) != null
			select c).ToList();
		if (list.Count == 0)
		{
			return new DeepCoolOpen(null, "none", "");
		}
		DeepCoolModel model = DeepCoolModel.ByPid(list[0].Pid);
		List<HidCandidate> list2 = list.Where((HidCandidate c) => c.Pid == model.Pid).ToList();
		string text = Product(list2[0].Path);
		RgbLog.Once("deepcool:layout:" + model.Pid.ToString("x4"), "deepcool hid layout " + model.Name + " pid=" + model.Pid.ToString("x4") + " product '" + text + "': " + string.Join("; ", list2.Select((HidCandidate c) => "mi=" + c.Interface + " up=" + c.UsagePage.ToString("X4") + ":" + c.Usage.ToString("X4") + " in=" + c.InputLen + " out=" + c.OutputLen)));
		HidCandidate? hidCandidate = (from c in list2
			where c.OutputLen >= 64
			orderby c.OutputLen
			select c).Cast<HidCandidate?>().FirstOrDefault();
		if (!hidCandidate.HasValue)
		{
			return new DeepCoolOpen(null, "error", "hid_layout out=" + list2.Max((HidCandidate c) => c.OutputLen), model);
		}
		if (!HidPathParse.OpenAllowed(hidCandidate.Value, out string reason))
		{
			return new DeepCoolOpen(null, "error", "hid_refused " + reason + " up=" + hidCandidate.Value.UsagePage.ToString("X4"), model);
		}
		WinHidBackend winHidBackend = new WinHidBackend(hidCandidate.Value);
		if (!winHidBackend.IsOpen)
		{
			string why = "hid " + winHidBackend.OpenError;
			winHidBackend.Dispose();
			return new DeepCoolOpen(null, "error", why, model);
		}
		bool se = model.Kind == DeepCoolKind.Ak && text.Length > 0 && !text.StartsWith("AK", StringComparison.OrdinalIgnoreCase);
		return new DeepCoolOpen(new DeepCoolLinkWin32(winHidBackend), "ok", "", model, se);
	}

	public bool Write(byte[] report)
	{
		return _hid.Write(report);
	}

	public void Dispose()
	{
		_hid.Dispose();
	}

	private static string Product(string path)
	{
		using SafeFileHandle safeFileHandle = HidNative.CreateFileW(path, 0u, 3u, IntPtr.Zero, 3u, 0u, IntPtr.Zero);
		if (safeFileHandle.IsInvalid)
		{
			return "";
		}
		byte[] array = new byte[254];
		if (!HidGetProductString(safeFileHandle, array, array.Length))
		{
			return "";
		}
		string text = Encoding.Unicode.GetString(array);
		int num = text.IndexOf('\0');
		text = ((num >= 0) ? text.Substring(0, num) : text).Trim();
		return (text.All((char ch) => ch >= ' ' && ch <= '~') && text.Length <= 64) ? text : "";
	}

	[DllImport("hid.dll", EntryPoint = "HidD_GetProductString", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.U1)]
	private static extern bool HidGetProductString(SafeFileHandle device, [Out] byte[] buffer, int bufferLength);
}
