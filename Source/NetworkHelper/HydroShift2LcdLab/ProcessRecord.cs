namespace ONYX.HydroShift2LcdLab;

public sealed class ProcessRecord
{
	internal long CreationTime { get; set; }

	public string Name { get; set; } = "";

	public int Id { get; set; }

	public string Version { get; set; } = "";

	public bool BlocksUpload { get; set; }

	public string ConflictReason { get; set; } = "name_based_possible_writer";

	public string BinaryExeSha256 { get; set; } = "";

	public string BinaryPayloadSha256 { get; set; } = "";

	public string ImageQueryReason { get; set; } = "not_recorded";

	public int ImageQueryNativeError { get; set; }

	public string VersionReadReason { get; set; } = "not_attempted";
}
