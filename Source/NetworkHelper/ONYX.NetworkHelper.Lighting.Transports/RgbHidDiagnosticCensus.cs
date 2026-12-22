using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal sealed class RgbHidDiagnosticCensus
{
	private sealed record Attempt(int Count, bool Complete);

	internal const int MaxPerPass = 32;

	internal const int MaxSessionDevices = 64;

	internal const int MaxAttempts = 3;

	internal const int BudgetMs = 1500;

	private readonly object _gate = new object();

	private readonly Dictionary<string, Attempt> _attempts = new Dictionary<string, Attempt>(StringComparer.Ordinal);

	private readonly HashSet<string> _emitted = new HashSet<string>(StringComparer.Ordinal);

	internal static bool TryOpenPlan(in HidPathIds ids, out RgbHidDescriptorOpenPlan plan)
	{
		plan = default;
		if (Family(ids.Vid, ids.Pid).Length == 0 || !HidPathParse.TryParse(ids.Path, out var ids2) || ids2.Vid != ids.Vid || ids2.Pid != ids.Pid || ids2.Interface != ids.Interface)
		{
			return false;
		}
		plan = new RgbHidDescriptorOpenPlan(0u, 1073741824u, 252);
		return true;
	}

	internal static string Family(ushort vid, ushort pid)
	{
		switch (vid)
		{
		case 6940:
			switch (pid)
			{
			case 3100:
			case 3101:
			case 3122:
			case 3132:
			case 3133:
			case 3134:
				return "corsair_commander_core";
			case 3114:
				return "corsair_commander_core_xt";
			}
			break;
		case 9934:
			if (pid != 418)
			{
				break;
			}
			return "asrock_polychrome_usb";
		case 3314:
			switch (pid)
			{
			case 41216:
				return "lianli_sl_v1";
			case 41219:
			case 41221:
				return "lianli_sl_v2";
			case 41472:
				return "lianli_strimer_plus";
			case 41220:
				return "lianli_al_v2";
			}
			break;
		case 1046:
			if (pid != 29585 && pid != 29589 && (uint)(pid - 29592) > 2u)
			{
				break;
			}
			return "lianli_aio_lcd";
		}
		return "";
	}

	internal static string IdentityKey(string path)
	{
		return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(path.ToUpperInvariant()))).Substring(0, 16).ToLowerInvariant();
	}

	internal static string ProductToken(string? value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return "unavailable";
		}
		StringBuilder stringBuilder = new StringBuilder(80);
		foreach (char c in value)
		{
			if (stringBuilder.Length == 80)
			{
				break;
			}
			StringBuilder stringBuilder2 = stringBuilder;
			bool flag;
			switch (c)
			{
			case '(':
			case ')':
			case '-':
			case '.':
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
			case 'A':
			case 'B':
			case 'C':
			case 'D':
			case 'E':
			case 'F':
			case 'G':
			case 'H':
			case 'I':
			case 'J':
			case 'K':
			case 'L':
			case 'M':
			case 'N':
			case 'O':
			case 'P':
			case 'Q':
			case 'R':
			case 'S':
			case 'T':
			case 'U':
			case 'V':
			case 'W':
			case 'X':
			case 'Y':
			case 'Z':
			case 'a':
			case 'b':
			case 'c':
			case 'd':
			case 'e':
			case 'f':
			case 'g':
			case 'h':
			case 'i':
			case 'j':
			case 'k':
			case 'l':
			case 'm':
			case 'n':
			case 'o':
			case 'p':
			case 'q':
			case 'r':
			case 's':
			case 't':
			case 'u':
			case 'v':
			case 'w':
			case 'x':
			case 'y':
			case 'z':
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			stringBuilder2.Append(flag ? c : '_');
		}
		return stringBuilder.ToString();
	}

	internal void Capture(IEnumerable<string> paths, Func<HidPathIds, RgbHidDescriptor> describe, Action<string> log, Func<long> now)
	{
		lock (_gate)
		{
			long num = now();
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			SortedSet<string> sortedSet = new SortedSet<string>(StringComparer.Ordinal);
			foreach (string path in paths)
			{
				if (!HidPathParse.TryParse(path, out var ids))
				{
					continue;
				}
				string text = Family(ids.Vid, ids.Pid);
				if (text.Length == 0)
				{
					continue;
				}
				string text2 = IdentityKey(ids.Path);
				if (!hashSet.Add(text2))
				{
					continue;
				}
				num2++;
				sortedSet.Add(text);
				_attempts.TryGetValue(text2, out Attempt value);
				if (((object)value != null && value.Complete) || ((object)value != null && value.Count >= 3))
				{
					num5++;
					continue;
				}
				if (num3 >= 32 || ((object)value == null && _attempts.Count >= 64) || now() - num >= 1500)
				{
					num4++;
					continue;
				}
				num3++;
				RgbHidDescriptor rgbHidDescriptor;
				try
				{
					rgbHidDescriptor = describe(ids);
				}
				catch
				{
					rgbHidDescriptor = new RgbHidDescriptor(RgbHidDescriptorStatus.ReaderFailed, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				if (rgbHidDescriptor.Status == RgbHidDescriptorStatus.Ok && (rgbHidDescriptor.Vid != ids.Vid || rgbHidDescriptor.Pid != ids.Pid))
				{
					rgbHidDescriptor = new RgbHidDescriptor(RgbHidDescriptorStatus.IdentityMismatch, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				_attempts[text2] = new Attempt((value?.Count ?? 0) + 1, rgbHidDescriptor.Status == RgbHidDescriptorStatus.Ok);
				string text3 = rgbHidDescriptor.Status switch
				{
					RgbHidDescriptorStatus.Ok => "described", 
					RgbHidDescriptorStatus.OpenFailed => "open_failed", 
					RgbHidDescriptorStatus.IdentityUnavailable => "identity_unavailable", 
					RgbHidDescriptorStatus.IdentityMismatch => "identity_mismatch", 
					_ => "reader_failed", 
				};
				string text4 = "diagnostic hid_candidate key=" + text2 + " family=" + text + " vid=" + ids.Vid.ToString("X4") + " pid=" + ids.Pid.ToString("X4") + " interface=" + ids.Interface + " result=" + text3 + " access=0 rgb_report_reads=0 rgb_report_writes=0 control_eligibility=unchanged";
				EmitOnce(line: (rgbHidDescriptor.Status != RgbHidDescriptorStatus.Ok) ? (text4 + " win32=" + rgbHidDescriptor.Error) : (text4 + " usage=" + rgbHidDescriptor.UsagePage.ToString("X4") + ":" + rgbHidDescriptor.Usage.ToString("X4") + " input=" + rgbHidDescriptor.InputLength + " output=" + rgbHidDescriptor.OutputLength + " feature=" + rgbHidDescriptor.FeatureLength + " usb_release=" + rgbHidDescriptor.UsbRelease.ToString("X4") + " firmware=not_queried product=" + ProductToken(rgbHidDescriptor.Product)), key: text2 + ":" + text3, log: log);
			}
			string text5 = ((sortedSet.Count == 0) ? "none" : string.Join(",", sortedSet));
			string key = "summary:" + num2 + ":" + num4 + ":" + _attempts.Count + ":" + text5;
			EmitOnce(key, "diagnostic hid_census known=" + num2 + " queried=" + num3 + " reused=" + num5 + " omitted=" + num4 + " session_devices=" + _attempts.Count + " families=" + text5 + " cap_per_pass=" + 32 + " cap_session=" + 64 + " budget_ms=" + 1500 + " rgb_report_reads=0 rgb_report_writes=0", log);
		}
	}

	private void EmitOnce(string key, string line, Action<string> log)
	{
		if (_emitted.Count < 512 && _emitted.Add(key))
		{
			log(line);
		}
	}
}
