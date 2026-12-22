using System;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal interface ICorsairCommanderCoreGuard : IDisposable
{
	bool TryEnter();

	void Exit();
}
