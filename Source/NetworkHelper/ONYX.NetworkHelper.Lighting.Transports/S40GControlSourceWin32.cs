using System.Collections.Generic;
using ONYX.NetworkHelper.Lighting.Host;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal sealed class S40GControlSourceWin32 : IS40GIdentitySource
{
	private readonly S40GIdentitySourceWin32 _enumerator = new S40GIdentitySourceWin32();

	public IReadOnlyList<string> Candidates(out string result)
	{
		return _enumerator.Candidates(out result);
	}

	public IS40GIdentityIo? Open(string candidate, out string result)
	{
		if (!S40GIdentityProtocol.Candidate(candidate))
		{
			result = "candidate_refused";
			return null;
		}
		S40GIdentityIoWin32 s40GIdentityIoWin = new S40GIdentityIoWin32(candidate, rgb: true);
		string openError = s40GIdentityIoWin.OpenError;
		if (openError != null)
		{
			result = openError;
			s40GIdentityIoWin.Dispose();
			return null;
		}
		result = "opened";
		return s40GIdentityIoWin;
	}
}
