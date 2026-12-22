using System.Collections.Generic;

namespace ONYX.Rgb;

public interface IHidEnumerator
{
	IReadOnlyList<HidCandidate> Enumerate();

	IHidBackend Open(in HidCandidate c);
}
