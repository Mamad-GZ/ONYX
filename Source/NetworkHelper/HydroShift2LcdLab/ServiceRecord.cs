namespace ONYX.HydroShift2LcdLab;

public sealed class ServiceRecord
{
	public string Name { get; set; } = "";

	public string DisplayName { get; set; } = "";

	public string Status { get; set; } = "";

	public bool BlocksUpload { get; set; }

	public string ConflictReason { get; set; } = "name_based_possible_writer";

	public string BinaryExeSha256 { get; set; } = "";

	public string BinaryPayloadSha256 { get; set; } = "";
}
