using System.Collections.Generic;

namespace ONYX.App.Services.Lighting.AuraDram;

internal interface IAuraDevice
{
	long Identity { get; }

	string Name { get; }

	uint Type { get; }

	uint Width { get; }

	uint Height { get; }

	IReadOnlyList<IAuraLight> Lights { get; }

	void Apply();
}
