using System.Collections.Generic;

namespace ONYX.NetworkHelper.Lighting.Host;

internal interface IS40GIdentitySource
{
	IReadOnlyList<string> Candidates(out string result);

	IS40GIdentityIo? Open(string candidate, out string result);
}
