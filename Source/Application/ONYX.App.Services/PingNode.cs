using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class PingNode
{
	[JsonPropertyName("id")]
	public long Id { get; set; }

	[JsonPropertyName("host")]
	public string Host { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("port")]
	public int Port { get; set; }

	[JsonPropertyName("transport")]
	public string Transport { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("connectable")]
	public bool Connectable { get; set; }

	[JsonPropertyName("revision")]
	public long Revision { get; set; }
}
