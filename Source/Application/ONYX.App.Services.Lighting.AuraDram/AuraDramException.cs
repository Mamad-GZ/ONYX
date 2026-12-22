using System.IO;

namespace ONYX.App.Services.Lighting.AuraDram;

internal sealed class AuraDramException : IOException
{
	internal string Stage { get; }

	internal int NativeHResult { get; }

	public AuraDramException(string stage, string message, int hresult = 0) : base(message)
	{
		Stage = stage;
		NativeHResult = hresult;
	}
}
