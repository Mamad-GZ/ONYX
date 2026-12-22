using System;
using System.Linq;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class HyperXDramModelsSuite : IRgbSelftestSuite
{
	public string Name => "hyperx-dram-models";

	public int Order => 36;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		string[] array = new string[6] { "HX432C16PB3A/8", "HX432C16PB3A/16", "HX432C16FB3A/16", "HX432C16FB3A/32", "HX432C16FB3AK2/16", "HX432C16FB3AK2/32" };
		foreach (string text in array)
		{
			t.Check("identity/exact-" + text.Replace('/', '-'), HyperXDramModels.IsCandidate(M(text)) && HyperXDramModels.SmbiosClass(Info(new SmbiosMemory[1] { M(text) })) == "hyperx_legacy_ddr4");
		}
		array = new string[5] { "HX432C16PB3/16", "HX432C16FB3/16", "KHX3200C16D4/16GX", "KF432C16BB1A/16", "HX432C16PB3A/16BAD" };
		foreach (string text2 in array)
		{
			t.Check("identity/not-legacy-rgb-" + text2.Replace('/', '-'), !HyperXDramModels.IsCandidate(M(text2)) && HyperXDramModels.SmbiosClass(Info(new SmbiosMemory[1] { M(text2) })) == null);
		}
		t.Check("identity/generation-and-form-required", !HyperXDramModels.IsCandidate(M("HX432C16PB3A/16", "Kingston", 34)) && !HyperXDramModels.IsCandidate(M("HX432C16PB3A/16", "Kingston", 26, 0)));
		t.Check("identity/conflicting-manufacturer-refused", !HyperXDramModels.IsCandidate(M("HX432C16PB3A/16", "Crucial")));
		t.Check("identity/mixed-population-not-eligible", HyperXDramModels.SmbiosClass(Info(new SmbiosMemory[2]
		{
			M("HX432C16PB3A/16"),
			M("BL8G32C16U4BL", "Crucial")
		})) == "hyperx_other");
		t.Eq("identity/deferred-reason", "identity_and_slot_evidence_needed", "identity_and_slot_evidence_needed");
		t.Check("identity/no-registered-hardware-family", !RgbFamilyRegistry.Smbus.Any((ISmbusFamily f) => f.GetType().Name.StartsWith("HyperX", StringComparison.Ordinal)));
		t.Check("identity/shared-address-remains-denied", !SmbusAllowlist.Allows(39, write: true, SmbusDimmGen.Ddr4) && !SmbusAllowlist.Allows(39, write: false, SmbusDimmGen.Ddr4) && !SmbusAllowlist.Allows(39, write: true, SmbusDimmGen.Ddr4Crucial));
		static SmbiosInfo Info(SmbiosMemory[] memory)
		{
			return new SmbiosInfo("Fixture", "Fixture", memory);
		}
		static SmbiosMemory M(string part, string manufacturer = "Kingston", int type = 26, int form = 9)
		{
			return new SmbiosMemory("DIMM_A2", manufacturer, part, type, form);
		}
	}
}
