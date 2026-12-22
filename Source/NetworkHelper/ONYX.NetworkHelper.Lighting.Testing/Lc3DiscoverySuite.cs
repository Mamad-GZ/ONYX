using System;
using System.Linq;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class Lc3DiscoverySuite : IRgbSelftestSuite
{
	public string Name => "lc3-discovery";

	public int Order => 39;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		HidCandidate c = new HidCandidate("fixture", 2821, 6991, 1, 65394, 161, 65, 65, 0, "", "");
		t.Check("hid/exact-identity-and-caps", Lc3Discovery.IsHid(in c));
		t.Check("hid/related-models-refused", new ushort[4] { 6953, 7337, 6818, 6536 }.All((ushort pid) =>
		{
			HidCandidate c4 = c with
			{
				Pid = pid
			};
			return !Lc3Discovery.IsHid(in c4);
		}));
		HidCandidate c2 = c with
		{
			Interface = 0
		};
		int ok;
		if (!Lc3Discovery.IsHid(in c2))
		{
			HidCandidate c3 = c with
			{
				UsagePage = 65280
			};
			if (!Lc3Discovery.IsHid(in c3))
			{
				ok = ((!Lc3Discovery.IsHid(c with
				{
					Usage = 1
				})) ? 1 : 0);
				goto IL_00e0;
			}
		}
		ok = 0;
		goto IL_00e0;
		IL_00e0:
		t.Check("hid/other-collection-refused", (byte)ok != 0);
		c2 = c with
		{
			InputLen = 64
		};
		int ok2;
		if (!Lc3Discovery.IsHid(in c2))
		{
			HidCandidate c3 = c with
			{
				OutputLen = 66
			};
			ok2 = ((!Lc3Discovery.IsHid(in c3)) ? 1 : 0);
		}
		else
		{
			ok2 = 0;
		}
		t.Check("hid/changed-caps-refused", (byte)ok2 != 0);
		t.Check("hid/duplicate-path-deduplicated", Lc3Discovery.SelectHid(new HidCandidate[2] { c, c }, out string state) == c && state == "ok");
		t.Check("hid/multiple-physical-targets-refused", !Lc3Discovery.SelectHid(new HidCandidate[2]
		{
			c,
			c with
			{
				Path = "other"
			}
		}, out state).HasValue && state == "ambiguous");
		t.Check("hid/descriptor-mismatch-is-not-absence", !Lc3Discovery.SelectHid(new HidCandidate[1] { c with
		{
			OutputLen = 64
		} }, out state).HasValue && state == "unsupported");
		t.Check("hid/absent", !Lc3Discovery.SelectHid(Array.Empty<HidCandidate>(), out state).HasValue && state == "none");
		string text = "\\\\?\\usb#vid_0b05&pid_1b4f&mi_00#first#{12345678-1234-1234-1234-123456789012}";
		t.Check("bulk/exact-path", Lc3Discovery.IsBulkPath(text) && Lc3Discovery.IsBulkPath(text.Replace("&mi_00", "&rev_0100&MI_00").ToUpperInvariant()));
		t.Check("bulk/path-confusion-refused", !Lc3Discovery.IsBulkPath(text.Replace("usb#", "hid#")) && !Lc3Discovery.IsBulkPath(text.Replace("1b4f", "1b29")) && !Lc3Discovery.IsBulkPath(text.Replace("mi_00", "mi_01")) && !Lc3Discovery.IsBulkPath(text.Replace("mi_00", "mi_000")) && !Lc3Discovery.IsBulkPath(text.Replace("mi_00", "mi_00&mi_00")));
		t.Check("pair/same-composite-required", Lc3Discovery.SamePhysicalDevice("USB\\VID_0B05&PID_1B4F\\physical-a", "USB\\VID_0B05&PID_1B4F\\physical-a".ToLowerInvariant()) && !Lc3Discovery.SamePhysicalDevice("USB\\VID_0B05&PID_1B4F\\physical-a", "USB\\VID_0B05&PID_1B4F\\physical-a".Replace("physical-a", "physical-b")) && !Lc3Discovery.SamePhysicalDevice("", "") && !Lc3Discovery.SamePhysicalDevice("USB\\VID_0B05&PID_1B4F\\physical-a", "USB\\VID_0B05&PID_1B4F\\physical-a".Replace("PID_1B4F", "PID_1B4F&MI_00")));
		byte[] array = new byte[18]
		{
			18, 1, 0, 0, 0, 0, 0, 0, 5, 11,
			79, 27, 0, 0, 0, 0, 0, 0
		};
		t.Check("bulk/identity-rechecked-after-open", Lc3Discovery.DeviceDescriptorMatches(array, 18u) && !Lc3Discovery.DeviceDescriptorMatches(array, 17u));
		array[10] = 41;
		t.Check("bulk/replaced-device-refused", !Lc3Discovery.DeviceDescriptorMatches(array, 18u));
		t.Check("bulk/exact-endpoints", Lc3Discovery.BulkPipeMatches(2, 2, 512, input: false) && Lc3Discovery.BulkPipeMatches(130, 2, 512, input: true) && !Lc3Discovery.BulkPipeMatches(1, 2, 512, input: false) && !Lc3Discovery.BulkPipeMatches(2, 3, 512, input: false) && !Lc3Discovery.BulkPipeMatches(2, 2, 64, input: false));
	}
}
