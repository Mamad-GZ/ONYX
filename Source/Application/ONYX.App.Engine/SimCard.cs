namespace ONYX.App.Engine;

internal static class SimCard
{
	internal static FaultInjector Of(SimPort.Spec spec, out SimPort port)
	{
		port = new SimPort(spec);
		return new FaultInjector(new LiveCardSink(port));
	}
}
