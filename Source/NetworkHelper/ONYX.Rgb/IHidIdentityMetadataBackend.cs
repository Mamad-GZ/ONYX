namespace ONYX.Rgb;

public interface IHidIdentityMetadataBackend
{
	bool TryGetProductString(out string product);
}
