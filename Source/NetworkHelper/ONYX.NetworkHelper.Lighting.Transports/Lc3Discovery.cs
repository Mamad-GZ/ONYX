using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal static class Lc3Discovery
{
	internal const ushort Vid = 2821;

	internal const ushort Pid = 6991;

	internal const ushort Page = 65394;

	internal const ushort Usage = 161;

	internal const int ReportBytes = 65;

	internal static bool IsHid(in HidCandidate c)
	{
		if (c.Vid == 2821 && c.Pid == 6991 && c.Interface == 1 && c.UsagePage == 65394 && c.Usage == 161 && c.InputLen == 65)
		{
			return c.OutputLen == 65;
		}
		return false;
	}

	internal static HidCandidate? SelectHid(IEnumerable<HidCandidate> candidates, out string state)
	{
		HidCandidate[] array = candidates.Where((HidCandidate c) => c.Vid == 2821 && c.Pid == 6991).DistinctBy((HidCandidate c) => c.Path, StringComparer.OrdinalIgnoreCase).ToArray();
		HidCandidate[] array2 = array.Where((HidCandidate c) => IsHid(in c)).ToArray();
		string text;
		if (array2.Length > 1)
		{
			text = "ambiguous";
		}
		else if (array2.Length == 1)
		{
			text = "ok";
		}
		else
		{
			text = ((array.Length != 0) ? "unsupported" : "none");
		}
		state = text;
		if (array2.Length != 1)
		{
			return null;
		}
		return array2[0];
	}

	internal static bool IsBulkPath(string path)
	{
		if (path.Length > 512 || !path.StartsWith("\\\\?\\usb#", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		string[] array = path.Split('#');
		if (array.Length != 4 || array[2].Length == 0 || !Guid.TryParse(array[3], out var result) || result == Guid.Empty)
		{
			return false;
		}
		string[] expected = new string[3] { "vid_0b05", "pid_1b4f", "mi_00" };
		string[] tokens = array[1].Split('&');
		if (expected.All((string e) => tokens.Count((string t) => t.Equals(e, StringComparison.OrdinalIgnoreCase)) == 1))
		{
			return tokens.All((string t) => expected.Contains(t, StringComparer.OrdinalIgnoreCase) || (t.StartsWith("rev_", StringComparison.OrdinalIgnoreCase) && t.Length == 8 && t.Substring(4, t.Length - 4).All(Uri.IsHexDigit)));
		}
		return false;
	}

	internal static bool IsCompositeId(string id)
	{
		string[] array = id.Split('\\');
		if (array.Length != 3 || !array[0].Equals("USB", StringComparison.OrdinalIgnoreCase) || array[2].Length == 0)
		{
			return false;
		}
		string[] array2 = array[1].Split('&');
		if (array2.Length == 2 && array2.Contains("VID_0B05", StringComparer.OrdinalIgnoreCase))
		{
			return array2.Contains("PID_1B4F", StringComparer.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static bool SamePhysicalDevice(string hidParent, string bulkParent)
	{
		if (IsCompositeId(hidParent) && IsCompositeId(bulkParent))
		{
			return hidParent.Equals(bulkParent, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static bool DeviceDescriptorMatches(byte[] d, uint bytes)
	{
		if (bytes == 18 && d.Length >= 18 && d[0] == 18 && d[1] == 1 && d[8] == 5 && d[9] == 11 && d[10] == 79)
		{
			return d[11] == 27;
		}
		return false;
	}

	internal static bool BulkPipeMatches(byte address, int type, ushort packet, bool input)
	{
		if (type == 2 && packet == 512)
		{
			return address == (input ? 130 : 2);
		}
		return false;
	}
}
