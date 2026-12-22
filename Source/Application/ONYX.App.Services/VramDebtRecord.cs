using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed class VramDebtRecord
{
	[JsonPropertyName("v")]
	public int V { get; set; } = 1;


	[JsonPropertyName("card")]
	public string Card { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("unit")]
	public string Unit { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("confirmedRaw")]
	public int? ConfirmedRaw { get; set; }

	[JsonPropertyName("attemptRaw")]
	public int? AttemptRaw { get; set; }

	[JsonPropertyName("priorRaw")]
	public int? PriorRaw { get; set; }

	[JsonPropertyName("how")]
	public string How { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("atUtc")]
	public string AtUtc { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

}
