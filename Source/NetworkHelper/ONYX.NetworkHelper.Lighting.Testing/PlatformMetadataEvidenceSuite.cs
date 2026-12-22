using System;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class PlatformMetadataEvidenceSuite : IRgbSelftestSuite
{
	public string Name => "platform-metadata-evidence";

	public int Order => 24;

	public RgbHostKind Host => RgbHostKind.Helper;

	private static string Path(ushort vid, ushort pid, string instance = "PRIVATE_SERIAL_INSTANCE")
	{
		return "\\\\?\\HID#VID_" + vid.ToString("X4") + "&PID_" + pid.ToString("X4") + "&MI_02&Col01#" + instance + "#{4d1e55b2-f16f-11cf-88cb-001111000030}";
	}

	public void Run(RgbTest t)
	{
		HidNative.HidpCaps caps = new HidNative.HidpCaps
		{
			UsagePage = 65417,
			Usage = 204,
			InputReportByteLength = 65,
			OutputReportByteLength = 66,
			FeatureReportByteLength = 727
		};
		(string, ushort, ushort)[] array = new (string, ushort, ushort)[3]
		{
			("asus", 2821, 6575),
			("msi", 3504, 118),
			("gigabyte", 1165, 22289)
		};
		string line3;
		for (int i = 0; i < array.Length; i++)
		{
			(string, ushort, ushort) tuple = array[i];
			string item = tuple.Item1;
			ushort item2 = tuple.Item2;
			ushort item3 = tuple.Item3;
			HidPathIds ids = new HidPathIds(Path(item2, item3), item2, item3, 2);
			bool flag = WinHidEnumerator.TryDescriptorEvidence(in ids, item2, item3, 260, in caps, out string retentionKey, out string line);
			t.Check(item + "/verified-descriptor-fields-and-source", flag && line.StartsWith("diagnostic hid_descriptor key=", StringComparison.Ordinal) && line.Contains("vid=" + item2.ToString("X4") + " pid=" + item3.ToString("X4"), StringComparison.Ordinal) && line.Contains("interface=2 usage=FF89:00CC input=65 output=66 feature=727 usb_release=0104", StringComparison.Ordinal) && line.EndsWith("source=verified_os_descriptors additional_io=0 rgb_report_reads=0 rgb_report_writes=0", StringComparison.Ordinal));
			t.Check(item + "/hashed-retention-key-no-path-or-serial", retentionKey == "support/hid_descriptor:" + RgbHidDiagnosticCensus.IdentityKey(ids.Path) && !line.Contains("PRIVATE", StringComparison.Ordinal) && !line.Contains("\\", StringComparison.Ordinal) && !line.Contains("#", StringComparison.Ordinal) && !retentionKey.Contains("PRIVATE", StringComparison.Ordinal) && line.Length < 400);
			HidPathIds ids2 = ids with
			{
				Path = ids.Path.ToUpperInvariant()
			};
			t.Check(item + "/same-os-identity-stable-hash", WinHidEnumerator.TryDescriptorEvidence(in ids2, item2, item3, 260, in caps, out string retentionKey2, out string line2) && retentionKey2 == retentionKey && line2 == line);
			HidPathIds ids3 = ids with
			{
				Path = Path(item2, item3, "OTHER_PRIVATE_INSTANCE")
			};
			t.Check(item + "/separate-collection-gets-separate-key", WinHidEnumerator.TryDescriptorEvidence(in ids3, item2, item3, 260, in caps, out string retentionKey3, out line3) && retentionKey3 != retentionKey);
		}
		HidPathIds ids4 = new HidPathIds(Path(2821, 6575), 2821, 6575, 2);
		t.Check("rejected/mismatched-handle-identity", !WinHidEnumerator.TryDescriptorEvidence(in ids4, 1165, 22289, 0, in caps, out string retentionKey4, out string line4) && retentionKey4.Length == 0 && line4.Length == 0);
		t.Check("rejected/forged-path-identity", !WinHidEnumerator.TryDescriptorEvidence(ids4 with
		{
			Path = Path(1165, 22289)
		}, ids4.Vid, ids4.Pid, 0, in caps, out line3, out string line5));
		int ok;
		if (!WinHidEnumerator.TryDescriptorEvidence(ids4 with
		{
			Interface = 3
		}, ids4.Vid, ids4.Pid, 0, in caps, out line5, out line3))
		{
			HidPathIds ids5 = ids4 with
			{
				Path = "private\\path\r\n"
			};
			ok = ((!WinHidEnumerator.TryDescriptorEvidence(in ids5, ids4.Vid, ids4.Pid, 0, in caps, out line3, out line5)) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t.Check("rejected/forged-interface-and-malformed-path", (byte)ok != 0);
		HidPathIds ids6 = new HidPathIds(Path(1133, 49948), 1133, 49948, 2);
		t.Check("rejected/unrelated-vendor-never-promoted", !WinHidEnumerator.TryDescriptorEvidence(in ids6, ids6.Vid, ids6.Pid, 0, in caps, out line5, out line3));
		t.Check("observed/zero-values-remain-explicit-no-firmware-guess", WinHidEnumerator.TryDescriptorEvidence(in ids4, ids4.Vid, ids4.Pid, 0, default(HidNative.HidpCaps), out line3, out string line6) && line6.Contains("usage=0000:0000 input=0 output=0 feature=0 usb_release=0000", StringComparison.Ordinal) && !line6.Contains("firmware=", StringComparison.Ordinal));
		t.Check("census/diagnostic-only-device-critical-key", WinHidEnumerator.TryCensusEvidenceKey("diagnostic hid_candidate key=0123456789abcdef family=corsair_commander_core_xt result=described", out string key) && key == "support/hid_descriptor:census:0123456789abcdef");
		t.Check("census/same-device-new-result-updates-stable-record", WinHidEnumerator.TryCensusEvidenceKey("diagnostic hid_candidate key=0123456789abcdef family=corsair_commander_core_xt result=described".Replace("result=described", "result=open_failed", StringComparison.Ordinal), out string key2) && key2 == key);
		t.Check("census/summary-retained-separately", WinHidEnumerator.TryCensusEvidenceKey("diagnostic hid_census known=0 queried=0 omitted=0", out string key3) && key3 == "support/hid_descriptor:census:summary" && key3 != key);
		t.Check("census/normal-descriptor-separate-key", WinHidEnumerator.TryDescriptorEvidence(in ids4, ids4.Vid, ids4.Pid, 0, in caps, out string retentionKey5, out line3) && retentionKey5 != key && !retentionKey5.Contains(":census:", StringComparison.Ordinal));
		t.Check("census/untrusted-or-malformed-key-not-retained", !WinHidEnumerator.TryCensusEvidenceKey("unrelated key=0123456789abcdef", out line3) && !WinHidEnumerator.TryCensusEvidenceKey("diagnostic hid_candidate key=private/path result=described", out line3) && !WinHidEnumerator.TryCensusEvidenceKey("diagnostic hid_candidate key=0123456789abcdeg result=described", out line3) && !WinHidEnumerator.TryCensusEvidenceKey("diagnostic hid_candidate key=0123456789abcdef0 result=described", out line3) && !WinHidEnumerator.TryCensusEvidenceKey("diagnostic hid_candidate key=0123456789abcdef", out line3));
	}
}
