using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class PingPackage
{
	[JsonPropertyName("id")]
	public long Id { get; set; }

	[JsonPropertyName("bytes")]
	public long Bytes { get; set; }

	[JsonPropertyName("price")]
	public long Price { get; set; }

	[JsonPropertyName("base_price")]
	public long BasePrice { get; set; }

	[JsonPropertyName("currency")]
	public string Currency { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

}
