namespace ONYX.HydroShift2LcdLab;

public sealed class OnyxHelperVerification
{
	public bool AllowsTarget { get; internal set; }

	public string ExeSha256 { get; internal set; } = "";

	public string PayloadSha256 { get; internal set; } = "";

	public string Reason { get; internal set; } = "";

	public string HelperVersion { get; internal set; } = "";

	public string KnownArtifact { get; internal set; } = "";
}
