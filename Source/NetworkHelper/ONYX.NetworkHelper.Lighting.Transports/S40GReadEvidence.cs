using System;
using System.Linq;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal sealed class S40GReadEvidence
{
	private readonly byte[] _first = new byte[80];

	private readonly byte[] _second = new byte[80];

	private readonly byte[] _hits = new byte[80];

	internal S40GProfile? Profile { get; private set; }

	internal string Reason { get; private set; } = "identity_incomplete";

	internal bool Ready => (object)Profile != null;

	internal bool MayRead(ushort register)
	{
		int num = Index(register);
		if (num >= 0)
		{
			return _hits[num] < 2;
		}
		return false;
	}

	internal void Observe(ushort register, byte value)
	{
		int num = Index(register);
		if (num < 0 || _hits[num] >= 2)
		{
			Reason = "unexpected_identity_read";
			return;
		}
		if (_hits[num]++ == 0)
		{
			_first[num] = value;
		}
		else
		{
			_second[num] = value;
		}
		if (_hits.Any((byte h) => h != 2))
		{
			return;
		}
		if (!_first.AsSpan().SequenceEqual(_second))
		{
			Reason = "unstable_identity";
			return;
		}
		if (S40GProfile.Match(_first.AsSpan(0, 16), _first.AsSpan(16, 64), out S40GProfile profile, out string why))
		{
			Profile = profile;
		}
		Reason = why;
	}

	private static int Index(ushort register)
	{
		if (register < 4096 || register > 4111)
		{
			if (register < 7168 || register > 7231)
			{
				return -1;
			}
			return 16 + register - 7168;
		}
		return register - 4096;
	}
}
