using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class HidDiagnosticCensusSuite : IRgbSelftestSuite
{
	public string Name => "hid-diagnostic-census";

	public int Order => 24;

	public RgbHostKind Host => RgbHostKind.Helper;

	private static string Path(ushort vid, ushort pid, string instance = "fixture", int mi = 0)
	{
		return "\\\\?\\HID#VID_" + vid.ToString("X4") + "&PID_" + pid.ToString("X4") + "&MI_" + mi.ToString("X2") + "#" + instance + "#{4d1e55b2-f16f-11cf-88cb-001111000030}";
	}

	private static RgbHidDescriptor Good(HidPathIds ids)
	{
		return new RgbHidDescriptor(RgbHidDescriptorStatus.Ok, ids.Vid, ids.Pid, 513, 65346, 1, 97, 97, 0, "Commander CORE");
	}

	public void Run(RgbTest t)
	{
		HidPathIds ids = new HidPathIds(Path(3314, 41216, "fixture", 1), 3314, 41216, 1);
		t.Check("descriptor/read-only-overlapped-open-and-252-byte-bound", RgbHidDiagnosticCensus.TryOpenPlan(in ids, out var plan) && plan.Access == 0 && plan.Flags == 1073741824 && plan.ProductBytes == 252);
		t.Check("descriptor/serial-zero-access-open-native-admission-and-ioctl", WinHidOverlappedIo.SupportsKind(HidIoKind.GetSerialString) && 721346 == HidPathParse.CtlCode(11u, 112u, 2u, 0u));
		t.Check("descriptor/optional-serial-printable-ascii-only", WinHidEnumerator.NormalizeSerial(" 7E560012 ") == "7E560012" && WinHidEnumerator.NormalizeSerial("7E56\r\nkey=x") == "" && WinHidEnumerator.NormalizeSerial("رم") == "" && WinHidEnumerator.NormalizeSerial(null) == "" && WinHidEnumerator.NormalizeSerial(new string('x', 126)) == "");
		FakeHidIo fakeHidIo = new FakeHidIo();
		byte[] bytes = Encoding.Unicode.GetBytes(" 7E560012 \0");
		fakeHidIo.Results.Enqueue((true, bytes.Length, bytes));
		fakeHidIo.Results.Enqueue((true, 4, null));
		using (HidTransferCore hidTransferCore = new HidTransferCore(fakeHidIo, 0, 0, 0, "census:serial"))
		{
			t.Check("descriptor/serial-bounded-read-only-and-no-stale-string", hidTransferCore.TryGetSerialString(out string serial) && WinHidEnumerator.NormalizeSerial(serial) == "7E560012" && !hidTransferCore.TryGetSerialString(out string serial2) && serial2 == "" && fakeHidIo.Begins.Count == 2 && fakeHidIo.Begins.All(((HidIoKind Kind, int Length, byte[] Bytes) b) => b.Kind == HidIoKind.GetSerialString && b.Length == 252) && fakeHidIo.SetFeatures.Count == 0);
		}
		FakeHidIo fakeHidIo2 = new FakeHidIo();
		fakeHidIo2.Starts.Enqueue(HidIoStart.Pending);
		fakeHidIo2.Waits.Enqueue(item: false);
		fakeHidIo2.Waits.Enqueue(item: false);
		using (HidTransferCore hidTransferCore2 = new HidTransferCore(fakeHidIo2, 0, 0, 0, "census:serial-stuck"))
		{
			bool flag = hidTransferCore2.TryGetSerialString(out string serial3);
			hidTransferCore2.Dispose();
			t.Check("descriptor/serial-stuck-retains-memory-no-retry-or-product-read", !flag && serial3 == "" && hidTransferCore2.Stuck && !hidTransferCore2.TryGetProductString(out string _) && fakeHidIo2.Begins.Count == 1 && fakeHidIo2.Cancels == 1 && fakeHidIo2.ClosedFreeMemory == false);
		}
		int ok;
		if (!RgbHidDiagnosticCensus.TryOpenPlan(ids with
		{
			Path = "not-hid"
		}, out var plan2))
		{
			HidPathIds ids2 = ids with
			{
				Pid = 41219
			};
			if (!RgbHidDiagnosticCensus.TryOpenPlan(in ids2, out plan2))
			{
				HidPathIds ids3 = ids with
				{
					Interface = 0
				};
				if (!RgbHidDiagnosticCensus.TryOpenPlan(in ids3, out plan2))
				{
					ok = ((!RgbHidDiagnosticCensus.TryOpenPlan(new HidPathIds(Path(3314, 41218), 3314, 41218, 0), out plan2)) ? 1 : 0);
					goto IL_0367;
				}
			}
		}
		ok = 0;
		goto IL_0367;
		IL_0367:
		t.Check("descriptor/unknown-path-or-forged-identity-never-open", (byte)ok != 0);
		FakeHidIo fakeHidIo3 = new FakeHidIo();
		byte[] bytes2 = Encoding.Unicode.GetBytes("LianLi-UNI FAN-SL-v1.8\0");
		fakeHidIo3.Results.Enqueue((true, bytes2.Length, bytes2));
		using (HidTransferCore hidTransferCore3 = new HidTransferCore(fakeHidIo3, 0, 0, 0, "census:read-only"))
		{
			t.Check("descriptor/no-rgb-report-caps-or-report-probe", hidTransferCore3.TryGetProductString(out string product2) && product2 == "LianLi-UNI FAN-SL-v1.8" && !hidTransferCore3.Write(new byte[1] { 1 }) && !hidTransferCore3.SetFeature(new byte[1] { 1 }) && hidTransferCore3.GetFeature(new byte[64]) == -1 && hidTransferCore3.Read(new byte[64], 1) == -1 && fakeHidIo3.Begins.Count == 1 && fakeHidIo3.Begins[0].Kind == HidIoKind.GetProductString && fakeHidIo3.SetFeatures.Count == 0);
		}
		(ushort, ushort)[] array = new (ushort, ushort)[17]
		{
			(6940, 3100),
			(6940, 3122),
			(6940, 3101),
			(6940, 3132),
			(6940, 3133),
			(6940, 3134),
			(6940, 3114),
			(9934, 418),
			(3314, 41216),
			(3314, 41219),
			(3314, 41220),
			(3314, 41221),
			(1046, 29589),
			(1046, 29585),
			(1046, 29592),
			(1046, 29593),
			(1046, 29594)
		};
		string[] array2 = array.Select(((ushort Vid, ushort Pid) p) => Path(p.Vid, p.Pid)).ToArray();
		List<string> list = new List<string>();
		int calls = 0;
		RgbHidDiagnosticCensus rgbHidDiagnosticCensus = new RgbHidDiagnosticCensus();
		rgbHidDiagnosticCensus.Capture(array2, Read, list.Add, () => 0L);
		t.Check("positive/exact-ids-described", calls == array.Length && Enumerable.Count(list, (string l) => l.Contains("result=described")) == array.Length);
		t.Check("positive/caps-and-usb-release", list.Any((string l) => l.Contains("usage=FF42:0001 input=97 output=97 feature=0 usb_release=0201 firmware=not_queried")));
		int count = list.Count;
		rgbHidDiagnosticCensus.Capture(array2.Concat(array2), Read, list.Add, () => 0L);
		t.Check("bounds/repeated-enumeration-no-reads-or-logs", calls == array.Length && list.Count == count);
		t.Check("boundary/only-integrated-exact-control-pairs", array.Where(((ushort Vid, ushort Pid) p) => p.Vid != 1046).All(((ushort Vid, ushort Pid) p) =>
		{
			bool flag2 = HidPathParse.IsAllowedDevice(p.Vid, p.Pid);
			var (num4, _) = p;
			if (num4 != 3314)
			{
				if (num4 != 6940)
				{
					if (num4 == 9934)
					{
						ushort item = p.Pid;
						if (item == 418)
						{
							goto IL_0082;
						}
					}
				}
				else
				{
					ushort item = p.Pid;
					if ((uint)(item - 3100) <= 1u || item == 3122 || (uint)(item - 3132) <= 2u)
					{
						goto IL_0082;
					}
				}
			}
			else
			{
				ushort item = p.Pid;
				if (item == 41216 || (uint)(item - 41219) <= 2u)
				{
					goto IL_0082;
				}
			}
			bool flag3 = false;
			goto IL_0088;
			IL_0082:
			flag3 = true;
			goto IL_0088;
			IL_0088:
			return flag2 == flag3;
		}));
		t.Check("privacy/no-raw-path-or-instance", list.All((string l) => !l.Contains("fixture") && !l.Contains("\\\\?\\") && !l.Contains("serial=")));
		t.Check("privacy/token-sanitized-and-bounded", RgbHidDiagnosticCensus.ProductToken("bad\r\nkey=x\\secret") == "bad__key_x_secret" && RgbHidDiagnosticCensus.ProductToken(new string('x', 300)).Length == 80);
		int num = calls;
		rgbHidDiagnosticCensus.Capture(new string[6]
		{
			Path(6940, 7036),
			Path(9934, ushort.MaxValue),
			Path(1046, 29555),
			Path(3314, 41218),
			Path(1133, 50489),
			"not-a-hid-path"
		}, Read, list.Add, () => 0L);
		t.Check("negative/unrelated-and-unknown-pids-never-read", calls == num);
		t.Check("negative/empty-census-explicit", list.Any((string l) => l.Contains("hid_census known=0") && l.Contains("families=none")));
		List<string> list2 = new List<string>();
		new RgbHidDiagnosticCensus().Capture(new string[1] { array2[0] }, (HidPathIds _) => Good(new HidPathIds("", 1133, 1, 0)), list2.Add, () => 0L);
		t.Check("negative/attribute-path-mismatch-refused", list2.Any((string l) => l.Contains("result=identity_mismatch")) && list2.All((string l) => !l.Contains("product=")));
		RgbHidDiagnosticCensus rgbHidDiagnosticCensus2 = new RgbHidDiagnosticCensus();
		int failCalls = 0;
		List<string> list3 = new List<string>();
		for (int num2 = 0; num2 < 10; num2++)
		{
			rgbHidDiagnosticCensus2.Capture(new string[1] { array2[0] }, Fail, list3.Add, () => 0L);
		}
		t.Check("bounds/failure-retries-capped-and-deduplicated", failCalls == 3 && Enumerable.Count(list3, (string l) => l.Contains("result=open_failed")) == 1 && list3.Any((string l) => l.Contains("win32=5")));
		RgbHidDiagnosticCensus rgbHidDiagnosticCensus3 = new RgbHidDiagnosticCensus();
		List<string> list4 = new List<string>();
		rgbHidDiagnosticCensus3.Capture(new string[1] { array2[0] }, Fail, list4.Add, () => 0L);
		rgbHidDiagnosticCensus3.Capture(new string[1] { array2[0] }, Good, list4.Add, () => 0L);
		t.Check("recovery/failure-does-not-hide-later-descriptor", list4.Any((string l) => l.Contains("result=open_failed")) && list4.Any((string l) => l.Contains("result=described")));
		RgbHidDiagnosticCensus rgbHidDiagnosticCensus4 = new RgbHidDiagnosticCensus();
		string[] paths = (from i in Enumerable.Range(0, 100)
			select Path(6940, 3100, "d" + i)).ToArray();
		int capReads = 0;
		List<string> list5 = new List<string>();
		rgbHidDiagnosticCensus4.Capture(paths, Count, list5.Add, () => 0L);
		t.Check("bounds/per-pass", capReads == 32 && list5.Any((string l) => l.Contains("omitted=68")));
		for (int num3 = 0; num3 < 5; num3++)
		{
			rgbHidDiagnosticCensus4.Capture(paths, Count, list5.Add, () => 0L);
		}
		t.Check("bounds/per-session", capReads == 64);
		int timedReads = 0;
		long elapsed = 0L;
		new RgbHidDiagnosticCensus().Capture(array2, (HidPathIds ids4) =>
		{
			timedReads++;
			elapsed = 1500L;
			return Good(ids4);
		}, (string _) =>
		{
		}, () => elapsed);
		t.Check("bounds/time-budget-stops-next-descriptor", timedReads == 1);
		List<string> list6 = new List<string>();
		new RgbHidDiagnosticCensus().Capture(new string[1] { array2[0] }, (HidPathIds _) =>
		{
			throw new InvalidOperationException("private-path");
		}, list6.Add, () => 0L);
		t.Check("negative/reader-failure-does-not-leak-exception", list6.Any((string l) => l.Contains("reader_failed")) && list6.All((string l) => !l.Contains("private-path")));
		RgbHidDescriptor Count(HidPathIds ids4)
		{
			capReads++;
			return Good(ids4);
		}
		RgbHidDescriptor Fail(HidPathIds _)
		{
			failCalls++;
			return new RgbHidDescriptor(RgbHidDescriptorStatus.OpenFailed, 0, 0, 0, 0, 0, 0, 0, 0, "", 5);
		}
		RgbHidDescriptor Read(HidPathIds ids4)
		{
			calls++;
			return Good(ids4);
		}
	}
}
