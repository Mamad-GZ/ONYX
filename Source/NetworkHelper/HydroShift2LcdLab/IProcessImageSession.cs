using System;

namespace ONYX.HydroShift2LcdLab;

internal interface IProcessImageSession : IDisposable
{
	ProcessImageSnapshot Read();
}
