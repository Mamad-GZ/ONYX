namespace ONYX.Rgb;

public interface IHidIdentityMetadataPolicy
{
	bool AcceptsProductString(in HidCandidate candidate, string product);
}
