namespace ONYX.HydroShift2LcdLab;

public sealed class WriterGuidanceItem
{
	public string Key { get; set; } = "";

	public string Title { get; set; } = "";

	public string Instruction { get; set; } = "";

	public string RestartInstruction { get; set; } = "";

	public bool RequiresSupport { get; set; }
}
