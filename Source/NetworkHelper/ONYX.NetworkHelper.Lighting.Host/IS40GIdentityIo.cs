using System;
using ONYX.NetworkHelper.Lighting.Transports;

namespace ONYX.NetworkHelper.Lighting.Host;

internal interface IS40GIdentityIo : IDisposable
{
	S40GReply Execute(S40GRequest request);
}
