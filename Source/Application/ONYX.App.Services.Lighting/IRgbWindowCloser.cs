using System.Collections.Generic;

namespace ONYX.App.Services.Lighting;

public interface IRgbWindowCloser
{
	int RequestClose(IReadOnlyList<string> imageNames);

	bool AnyAlive(IReadOnlyList<string> imageNames);

	bool AnyRunningAnySession(IReadOnlyList<string> imageNames)
	{
		return false;
	}
}
