namespace ONYX.HydroShift2LcdLab;

internal sealed class ProcessImageSnapshot
{
	internal int ProcessId;

	internal long CreationTime;

	internal string Path = "";

	internal string Reason = "process_image_unavailable";

	internal int NativeError;

	internal bool Available => Reason == "process_image_resolved";

	internal static ProcessImageSnapshot Failed(string reason, int nativeError = 0)
	{
		return new ProcessImageSnapshot
		{
			Reason = reason,
			NativeError = nativeError
		};
	}
}
