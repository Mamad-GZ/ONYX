namespace ONYX.Rgb;

public interface IGpuFamily : IRgbFamilyInfo
{
	bool Handles(GpuAllowRow row);

	bool Identify(GpuIdentityChannel ch, GpuAllowRow row, RgbDriverContext ctx, out object? facts);

	IRgbDevice Bind(GpuI2cTarget target, GpuAllowRow row, object? facts, RgbDriverContext ctx);
}
