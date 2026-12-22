using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class RamEligibilityEvidenceSuite : IRgbSelftestSuite
{
	private sealed class EvidenceFamily : ISmbusFamily, IRgbFamilyInfo
	{
		public int Gates;

		public int Detects;

		public RgbFamily Family => RgbFamily.EneDram;

		public bool PreGate(RgbPlatformFacts facts, out string reason)
		{
			Gates++;
			reason = "fixture reason=bad";
			return false;
		}

		public IReadOnlyList<IRgbDevice> Detect(GuardedSmbus bus, RgbPlatformFacts facts, RgbDriverContext ctx)
		{
			Detects++;
			throw new InvalidOperationException("The diagnostic must not call Detect.");
		}
	}

	public string Name => "ram-eligibility-evidence";

	public int Order => 68;

	public RgbHostKind Host => RgbHostKind.Helper;

	private static ISmbusFamily[] Families()
	{
		return new ISmbusFamily[3]
		{
			new CorsairDramFamily(),
			new EneDramFamily(),
			new PatriotDramFamily()
		};
	}

	private static RgbPlatformFacts Facts(params SmbiosMemory[] memory)
	{
		return new RgbPlatformFacts(new SmbiosInfo("Test", "Test", memory));
	}

	private static SmbiosMemory Dimm(string vendor, string part, int type = 34)
	{
		return new SmbiosMemory("A2", vendor, part, type, 9);
	}

	private static string Describe(RgbPlatformFacts facts, string admission = "before_detect")
	{
		List<string> list = new List<string>();
		new RgbRamEligibilityEvidence().Capture(Families(), facts, admission, RgbRamIdentityDiagnostic.Candidate(facts.Smbios), list.Add);
		return list.Single();
	}

	public void Run(RgbTest t)
	{
		RgbPlatformFacts rgbPlatformFacts = Facts(Dimm("TeamGroup", "FF3D532G6000HC30DC01"));
		string text = Describe(rgbPlatformFacts);
		t.Check("positive/actual-ene-gate", text.Contains("candidate_families=EneDram eligibility=supported_candidate") && text.Contains("EneDram:eligible:ok") && text.Contains("scope=smbios_pregate additional_io=0"));
		t.Check("consent/eligibility-distinct-from-admission", Describe(rgbPlatformFacts, "no_consent").Contains("admission=no_consent candidate_families=EneDram eligibility=supported_candidate"));
		string text2 = Describe(Facts(Dimm("ADATA", "AX5U5200C3816G-DCLAR")));
		t.Check("negative/adata-no-family-inferred", text2.Contains("candidate_families=none eligibility=unsupported") && text2.Contains("EneDram:excluded:no_ene") && text2.Contains("CorsairDram:excluded:no_corsair"));
		t.Check("adata/known-rgb-unsupported-diagnostic-only", text2.Contains("diagnostic_candidate=true identity_status=known_rgb_unsupported") && text2.Contains("diagnostic_model=adata_lancer_ddr5"));
		string text3 = Describe(new RgbPlatformFacts(RamIdentityDiagnosticSuite.Kingmax()));
		t.Check("positive/kingmax-exact-runtime-identity-required", text3.Contains("candidate_families=EneDram eligibility=supported_candidate") && text3.Contains("EneDram:eligible:ok") && text3.Contains("identity_status=control_candidate") && text3.Contains("scope=smbios_pregate additional_io=0"));
		t.Check("negative/kingmax-unknown-no-diagnostic", Describe(Facts(Dimm("Kingmax", "unknown"))).Contains("eligibility=unsupported diagnostic_candidate=false"));
		t.Check("negative/cras-x-preserves-real-gate-reason", Describe(Facts(Dimm("KLEVV", "KD48GU880-34A170X", 26))).Contains("EneDram:excluded:klevv_model_or_mix"));
		t.Check("cras-x/identity-needed-no-diagnostic", Describe(Facts(Dimm("KLEVV", "CRAS X", 26))).Contains("diagnostic_candidate=false identity_status=identity_needed diagnostic_model=none"));
		t.Check("positive/exact-cras-v", Describe(Facts(Dimm("KLEVV", "KD5AGU880-60A300G"))).Contains("candidate_families=EneDram eligibility=supported_candidate"));
		RgbPlatformFacts rgbPlatformFacts2 = Facts(Dimm("KLEVV", "KD48GU880-32A160X", 26));
		string text4 = Describe(rgbPlatformFacts2);
		t.Check("cras-x/exact-ddr4-ene-eligible", text4.Contains("candidate_families=EneDram eligibility=supported_candidate") && text4.Contains("EneDram:eligible:ok") && text4.Contains("identity_status=control_candidate") && text4.Contains("scope=smbios_pregate additional_io=0"));
		string text5 = Describe(Facts(Dimm("Corsair", "CMW16GX4M2E3200C16", 26), rgbPlatformFacts2.Smbios.Memory[0], Dimm("Corsair", "CMW16GX4M2E3200C16", 26), Dimm("KLEVV", "KD48GU880-32A160X", 26)));
		t.Check("cras-x/field-mix-both-existing-families-eligible", text5.Contains("candidate_families=CorsairDram,EneDram eligibility=supported_candidate") && text5.Contains("CorsairDram:eligible:ok") && text5.Contains("EneDram:eligible:ok") && text5.Contains("modules=4") && text5.Contains("additional_io=0"));
		t.Check("cras-x/consent-admission-remains-separate", Describe(rgbPlatformFacts2, "no_consent").Contains("admission=no_consent candidate_families=EneDram eligibility=supported_candidate"));
		RgbPlatformFacts[] array = new RgbPlatformFacts[4]
		{
			Facts(Dimm("KLEVV", "KD48GU880-32A160X")),
			Facts(Dimm("Kingston", "KD48GU880-32A160X", 26)),
			Facts(Dimm("KLEVV", "KD48GU880-32A160X", 26), Dimm("Corsair", "CM-FUTURE-RGB", 26)),
			Facts(Dimm("KLEVV", "KD48GU880-32A160X", 26), Dimm("Patriot", "PVS416G320C6K", 26))
		};
		for (int i = 0; i < array.Length; i++)
		{
			t.Check("cras-x/contradictory-population-ene-excluded-" + i, Describe(array[i]).Contains("EneDram:excluded:") && !Describe(array[i]).Contains("EneDram:eligible:"));
		}
		t.Check("negative/ambiguous-vendor-mix", Describe(Facts(rgbPlatformFacts.Smbios.Memory[0], Dimm("Unknown", "Unlisted-RGB"))).Contains("EneDram:excluded:mixed"));
		t.Check("negative/no-smbios-is-unknown-not-absence", Describe(Facts()).Contains("EneDram:excluded:unknown"));
		RgbRamEligibilityEvidence rgbRamEligibilityEvidence = new RgbRamEligibilityEvidence();
		List<string> list = new List<string>();
		ISmbusFamily[] families = Families();
		for (int j = 0; j < 100; j++)
		{
			rgbRamEligibilityEvidence.Capture(families, rgbPlatformFacts, "no_consent", diagnosticCandidate: false, list.Add);
		}
		rgbRamEligibilityEvidence.Capture(families, rgbPlatformFacts, "before_detect", diagnosticCandidate: false, list.Add);
		rgbRamEligibilityEvidence.Capture(families, rgbPlatformFacts, "no_consent", diagnosticCandidate: false, list.Add);
		t.Check("bounded/repeated-waits-once-transition-retained", list.Count == 2 && list[0].Contains("admission=no_consent") && list[1].Contains("admission=before_detect"));
		for (int k = 0; k < 200; k++)
		{
			rgbRamEligibilityEvidence.Capture(families, rgbPlatformFacts, "fixture_" + k, diagnosticCandidate: false, list.Add);
		}
		t.Eq("bounded/session-cap", 64, list.Count);
		EvidenceFamily evidenceFamily = new EvidenceFamily();
		list.Clear();
		new RgbRamEligibilityEvidence().Capture(new ISmbusFamily[1] { evidenceFamily }, rgbPlatformFacts, "wait\r\nprivate=path", diagnosticCandidate: false, list.Add);
		t.Check("actual-gate/no-detect-and-clean-tokens", evidenceFamily.Gates == 1 && evidenceFamily.Detects == 0 && list.Single().Contains("excluded:fixture_reason_bad") && !list.Single().Contains('\n'));
	}
}
