using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal sealed class LianLiLinkWin32 : ILianLiLink, IDisposable
{
	private readonly WinHidBackend _a;

	private readonly WinHidBackend _b;

	private readonly byte[] _inA;

	private readonly byte[] _inB;

	private LianLiLinkWin32(WinHidBackend a, WinHidBackend b)
	{
		_a = a;
		_b = b;
		_inA = new byte[Math.Max(64, a.Info.InputLen)];
		_inB = new byte[Math.Max(1024, b.Info.InputLen)];
	}

	public static LianLiOpen Open()
	{
		RgbHardwareGuard.OnConstruct("lianli");
		List<HidCandidate> all = (from c in new WinHidEnumerator().Enumerate()
			where c.Vid == 1046 && (object)LianLiModel.ByPid(c.Pid) != null
			select c).ToList();
		if (all.Count == 0)
		{
			return new LianLiOpen(null, "none", "");
		}
		LianLiModel model = LianLiModel.ByPid(all[0].Pid);
		List<HidCandidate> list = all.Where((HidCandidate c) => c.Pid == model.Pid && string.Equals(c.ContainerId, all[0].ContainerId, StringComparison.OrdinalIgnoreCase)).ToList();
		RgbLog.Once("lianli:layout:" + model.Pid.ToString("x4"), "lianli lcd hid layout " + model.Name + ": " + string.Join("; ", list.Select((HidCandidate c) => "mi=" + c.Interface + " up=" + c.UsagePage.ToString("X4") + ":" + c.Usage.ToString("X4") + " in=" + c.InputLen + " out=" + c.OutputLen)));
		HidCandidate? hidCandidate = (from c in list
			where c.OutputLen >= 1024
			orderby c.OutputLen
			select c).Cast<HidCandidate?>().FirstOrDefault();
		HidCandidate? hidCandidate2 = (from c in list
			where c.OutputLen >= 64
			orderby c.OutputLen
			select c).Cast<HidCandidate?>().FirstOrDefault();
		if (!hidCandidate.HasValue || !hidCandidate2.HasValue)
		{
			return new LianLiOpen(null, "error", "hid_layout out=" + ((list.Count != 0) ? list.Max((HidCandidate c) => c.OutputLen) : 0), model);
		}
		if (!HidPathParse.OpenAllowed(hidCandidate.Value, out string reason) || !HidPathParse.OpenAllowed(hidCandidate2.Value, out reason))
		{
			return new LianLiOpen(null, "error", "hid_refused " + reason + " up=" + hidCandidate.Value.UsagePage.ToString("X4"), model);
		}
		WinHidBackend winHidBackend = new WinHidBackend(hidCandidate.Value);
		if (!winHidBackend.IsOpen)
		{
			string why = "hid " + winHidBackend.OpenError;
			winHidBackend.Dispose();
			return new LianLiOpen(null, "error", why, model);
		}
		WinHidBackend winHidBackend2 = winHidBackend;
		if (!string.Equals(hidCandidate2.Value.Path, hidCandidate.Value.Path, StringComparison.OrdinalIgnoreCase))
		{
			winHidBackend2 = new WinHidBackend(hidCandidate2.Value);
			if (!winHidBackend2.IsOpen)
			{
				string why2 = "hid " + winHidBackend2.OpenError;
				winHidBackend2.Dispose();
				winHidBackend.Dispose();
				return new LianLiOpen(null, "error", why2, model);
			}
		}
		return new LianLiOpen(new LianLiLinkWin32(winHidBackend2, winHidBackend), "ok", "", model);
	}

	public bool Write(byte[] report)
	{
		return ((report.Length <= _a.Info.OutputLen) ? _a : _b).Write(report);
	}

	public byte[]? Read(bool big, int timeoutMs)
	{
		WinHidBackend winHidBackend = (big ? _b : _a);
		byte[] array = (big ? _inB : _inA);
		int num = winHidBackend.Read(array, Math.Max(1, timeoutMs));
		if (num <= 0)
		{
			return null;
		}
		byte[] array2 = new byte[Math.Min(num, array.Length)];
		Array.Copy(array, array2, array2.Length);
		return array2;
	}

	public void Dispose()
	{
		_b.Dispose();
		if (_a != _b)
		{
			_a.Dispose();
		}
	}
}
