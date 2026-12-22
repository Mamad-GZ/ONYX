using ONYX.Rgb;

namespace ONYX.App.Services.Lighting.AuraDram;

internal interface IAuraDramSession
{
	AuraDramInfo[] Open();

	void Write(Rgb8[][] frames, long frameSequence);

	void Revoke();

	void Abort()
	{
		Revoke();
	}

	AuraDramClose Close();
}
