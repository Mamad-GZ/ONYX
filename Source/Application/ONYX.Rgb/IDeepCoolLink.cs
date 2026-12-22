using System;

namespace ONYX.Rgb;

public interface IDeepCoolLink : IDisposable
{
	bool Write(byte[] report);
}
