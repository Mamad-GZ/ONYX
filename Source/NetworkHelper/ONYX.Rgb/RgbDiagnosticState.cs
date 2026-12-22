using System;
using System.Collections.Generic;
using System.Linq;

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
				rgbDiagnosticJournal.State("status_capture", "capture=failed current_snapshot_not_refreshed exception=" + ex.GetType().Name);
				rgbDiagnosticJournal.Evidence("support/runtime:status_capture", "status capture failed exception=" + ex.GetType().Name, failure: true);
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
			new KeyValuePair<string, string>("device_count", "count=" + (s.Devices?.Count ?? 0))
		};
		List<RgbDeviceDto> devices = s.Devices;
		if (devices != null)
		{
			for (int i = 0; i < Math.Min(devices.Count, 32); i++)
			{
				RgbDeviceDto rgbDeviceDto = devices[i];
				list.Add(new KeyValuePair<string, string>("device_" + i, "family=" + rgbDeviceDto.Family + " name=" + rgbDeviceDto.Name + " state=" + rgbDeviceDto.State + " reason=" + rgbDeviceDto.Reason + " groups=" + string.Join(",", rgbDeviceDto.Groups ?? new List<string>()) + " argb=" + string.Join(",", rgbDeviceDto.ArgbHeaders?.Take(16).Select((RgbArgbHeaderDto h) => h.H + ":" + h.Leds + "/" + h.Max) ?? Array.Empty<string>())));
			}
		}
		List<KeyValuePair<string, string>> list2 = new List<KeyValuePair<string, string>>();
		List<RgbGroupDto> groups = s.Groups;
		if (groups != null)
		{
			foreach (RgbGroupDto item in groups.Take(4))
			{
				bool flag;
				switch (item.Id)
				{
				case "mb":
				case "argb":
				case "ram":
				case "gpu":
					flag = true;
					break;
				default:
					flag = false;
					break;
				}
				string text = (flag ? item.Id : ("unknown_" + list2.Count));
				list2.Add(new KeyValuePair<string, string>("group_" + text, "state=" + item.State + " anim=" + item.Anim + " planned_fps=" + item.Fps + " count=" + item.Count));
			}
		}
		List<KeyValuePair<string, string>> list3 = new List<KeyValuePair<string, string>>();
		list3.Add(new KeyValuePair<string, string>("status", "rev=" + s.Rev + " policy=" + s.Policy + " lease=" + s.LeaseOk + " configured=" + s.Configured + " scanning=" + s.Scanning + " scanned=" + s.Scanned + " off_reason=" + s.OffReason + " block=" + s.Block + " conflicts=" + string.Join(",", s.ConflictSources ?? new List<string>())));
		RgbTransportsDto transports = s.Transports;
		if (transports != null)
		{
			list3.Add(new KeyValuePair<string, string>("transports", "hid=" + transports.Hid + " smbus=" + transports.Smbus + " nvapi=" + transports.Nvapi));
		}
		RgbRamDto ram = s.Ram;
		if (ram != null)
		{
			list3.Add(new KeyValuePair<string, string>("ram_gate", "consent=" + ram.Consent + " tripped=" + ram.Tripped + " smbios=" + ram.Smbios + " sticks=" + ram.Sticks));
		}
		list3.AddRange(list);
		list3.AddRange(list2);
		journal.ReplaceStatusSnapshot(list3);
	}
}
