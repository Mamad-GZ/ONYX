using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class RyujinDiscoverySuite : IRgbSelftestSuite
{
	public string Name => "ryujin-discovery";

	public int Order => 39;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		Guid g = Guid.Parse("6de38b4b-569d-47f4-830e-6e84b65f0b50");
		Guid guid = Guid.Parse("12345678-1234-1234-1234-123456789012");
		string a = "\\\\?\\usb#vid_0b05&pid_1aa2&mi_00#first#{" + g.ToString() + "}";
		string b = a.Replace("first", "second");
		t.Check("path/known-interface", RyujinBulkDiscovery.Matches(a, 6818));
		t.Check("path/case-and-revision", RyujinBulkDiscovery.Matches(a.Replace("&mi_00", "&rev_0100&MI_00").ToUpperInvariant(), 6818));
		t.Check("path/other-model-refused", !RyujinBulkDiscovery.Matches(a, 6536));
		t.Check("path/hid-and-other-interface-refused", !RyujinBulkDiscovery.Matches(a.Replace("usb#", "hid#"), 6818) && !RyujinBulkDiscovery.Matches(a.Replace("mi_00", "mi_01"), 6818));
		t.Check("path/prefix-collision-refused", !RyujinBulkDiscovery.Matches(a.Replace("pid_1aa2", "pid_1aa20"), 6818) && !RyujinBulkDiscovery.Matches(a.Replace("mi_00", "mi_000"), 6818));
		t.Check("path/unknown-pid-refused", !RyujinBulkDiscovery.Matches(a.Replace("1aa2", "ffff"), ushort.MaxValue));
		t.Check("guid/all-registration-values", RyujinBulkDiscovery.Guids(new string[2]
		{
			"bad",
			g.ToString()
		}, guid.ToString(), null, g.ToString()).SequenceEqual(new Guid[2] { g, guid }));
		IReadOnlyList<string> readOnlyList = RyujinBulkDiscovery.Paths(6818, new Guid[3] { g, guid, g }, (Guid id) => (id == g) ? new string[3]
		{
			a,
			a.ToUpperInvariant(),
			a.Replace("mi_00", "mi_01")
		} : new string[1] { b });
		t.Check("discovery/distinct-valid-candidates", readOnlyList.SequenceEqual(new string[2] { a, b }));
		object success = new object();
		int calls = 0;
		List<string> failures = new List<string>();
		object obj = RyujinBulkDiscovery.Open(readOnlyList, (string path) =>
		{
			calls++;
			return (!(path == a)) ? (Link: success, Error: 0, Stage: "ok") : (Link: null, Error: 2, Stage: "create_file");
		}, (int n, int code, string value) =>
		{
			failures.Add($"{n}:{code}:{value}");
		}, out int error, out string stage);
		t.Check("open/failed-first-tries-next", obj == success && calls == 2 && error == 0 && stage == "ok" && failures.SequenceEqual(new string[1] { "1:2:create_file" }));
		calls = 0;
		obj = RyujinBulkDiscovery.Open(readOnlyList, (string _) =>
		{
			calls++;
			return (Link: success, Error: 0, Stage: "ok");
		}, (int _, int _, string _) =>
		{
		}, out error, out stage);
		t.Check("open/success-stops-search", obj == success && calls == 1);
		obj = RyujinBulkDiscovery.Open(readOnlyList, (string path) => ((object? Link, int Error, string Stage))((!(path == a)) ? (Link: null, Error: 87, Stage: "winusb_initialize") : (Link: null, Error: 32, Stage: "create_file")), (int _, int _, string _) =>
		{
		}, out error, out stage);
		t.Check("open/busy-is-not-lost", obj == null && error == 32 && stage == "create_file");
		calls = 0;
		obj = RyujinBulkDiscovery.Open(Array.Empty<string>(), (string _) =>
		{
			calls++;
			return (Link: success, Error: 0, Stage: "ok");
		}, (int _, int _, string _) =>
		{
		}, out error, out stage);
		t.Check("open/no-candidate-no-access", obj == null && calls == 0 && stage == "no_bulk_interface");
	}
}
