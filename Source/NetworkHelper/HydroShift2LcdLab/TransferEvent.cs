namespace ONYX.HydroShift2LcdLab;

internal sealed class TransferEvent
{
	public string Utc { get; set; }

	public string Phase { get; set; }

	public string Result { get; set; }

	public int Length { get; set; }

	public long ElapsedMilliseconds { get; set; }

	public int RepeatCount { get; set; } = 1;

	public string Sha256 { get; set; }

	public int? ReplyCommand { get; set; }

	public int? ExpectedReplyCommand { get; set; }

	public string ReplyRelation { get; set; }

	public int? ReplyValue8 { get; set; }
}
