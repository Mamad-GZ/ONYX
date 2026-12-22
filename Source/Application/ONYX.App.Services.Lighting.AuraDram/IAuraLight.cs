namespace ONYX.App.Services.Lighting.AuraDram;

internal interface IAuraLight
{
	long Identity { get; }

	void SetChannel(int channel, byte value);
}
