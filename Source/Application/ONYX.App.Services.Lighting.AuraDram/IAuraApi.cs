using System;
using System.Collections.Generic;

namespace ONYX.App.Services.Lighting.AuraDram;

internal interface IAuraApi : IDisposable
{
	void Acquire();

	IReadOnlyList<IAuraDevice> EnumerateDram();

	IReadOnlyList<IAuraDevice> EnumerateAll()
	{
		return EnumerateDram();
	}

	void Release();
}
