namespace ONYX.Rgb;

public interface IHidFamily : IRgbFamilyInfo
{
	bool MatchesIds(ushort vid, ushort pid);

	bool AcceptsCollection(in HidCandidate c);

	HidReportPolicy IdentityPolicy(in HidCandidate c);

	IRgbDevice? Identify(HidPort port, in HidCandidate c, RgbPlatformFacts facts, RgbDriverContext ctx);
}
