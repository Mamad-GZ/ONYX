using System;
using System.Collections.Generic;
using System.Linq;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public static class RgbDiagnosticState
{
	public static void Capture(RgbStatusDto s)
	{
		RgbDiagnosticJournal rgbDiagnosticJournal = RgbLog.JournalForTest ?? RgbDiagnosticJournal.Current;
		if (rgbDiagnosticJournal == null)
		{
			return;
		}
		try
		{
			CaptureCore(s, rgbDiagnosticJournal);
		}
		catch (Exception ex)
		{
			try
			{
				rgbDiagnosticJournal.State(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jb() + ex.GetType().Name);
				rgbDiagnosticJournal.Evidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jc() + ex.GetType().Name, failure: true);
			}
			catch
			{
			}
		}
	}

	private static void CaptureCore(RgbStatusDto s, RgbDiagnosticJournal journal)
	{
		List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>
		{
			new KeyValuePair<string, string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jd() + (s.Devices?.Count ?? 0))
		};
		List<RgbDeviceDto> devices = s.Devices;
		if (devices != null)
		{
			for (int i = 0; i < Math.Min(devices.Count, 32); i++)
			{
				RgbDeviceDto rgbDeviceDto = devices[i];
				list.Add(new KeyValuePair<string, string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ja() + i, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JE() + rgbDeviceDto.Family + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Je() + rgbDeviceDto.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JF() + rgbDeviceDto.State + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.em() + rgbDeviceDto.Reason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jf() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), rgbDeviceDto.Groups ?? new List<string>()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jg() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), (from h in (rgbDeviceDto.ArgbHeaders ?? new List<RgbArgbHeaderDto>()).Take(16)
					select h.H + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + h.Leds + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + h.Max) ?? Array.Empty<string>())));
			}
		}
		List<KeyValuePair<string, string>> list2 = new List<KeyValuePair<string, string>>();
		List<RgbGroupDto> groups = s.Groups;
		if (groups != null)
		{
			foreach (RgbGroupDto item in groups.Take(4))
			{
				string id = item.Id;
				string text = ((id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JH() || id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jh() || id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI() || ((id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji()) ? true : false)) ? item.Id : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JJ() + list2.Count));
				list2.Add(new KeyValuePair<string, string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JB() + text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jj() + item.State + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JK() + item.Anim + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jk() + item.Fps + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JL() + item.Count));
			}
		}
		List<KeyValuePair<string, string>> list3 = new List<KeyValuePair<string, string>>();
		list3.Add(new KeyValuePair<string, string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jl() + s.Rev + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JM() + s.Policy + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jm() + s.LeaseOk + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JN() + s.Configured + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jn() + s.Scanning + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JO() + s.Scanned + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jo() + s.OffReason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JP() + s.Block + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jp() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), s.ConflictSources ?? new List<string>())));
		RgbTransportsDto transports = s.Transports;
		if (transports != null)
		{
			list3.Add(new KeyValuePair<string, string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JQ() + transports.Hid + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jq() + transports.Smbus + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JR() + transports.Nvapi));
		}
		RgbRamDto ram = s.Ram;
		if (ram != null)
		{
			list3.Add(new KeyValuePair<string, string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Jr() + ram.Consent + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JS() + ram.Tripped + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Js() + ram.Smbios + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JT() + ram.Sticks));
		}
		list3.AddRange(list);
		list3.AddRange(list2);
		journal.ReplaceStatusSnapshot(list3);
	}
}
