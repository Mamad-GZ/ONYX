using System;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class PingSession
{
	[JsonPropertyName("id")]
	public string Id { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("node_id")]
	public long NodeId { get; set; }

	[JsonPropertyName("state")]
	public string State { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("policy")]
	public string Policy { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EEc();


	[JsonPropertyName("policy_revision")]
	public long PolicyRevision { get; set; }

	[JsonPropertyName("expires_at")]
	public DateTimeOffset ExpiresAt { get; set; }

	[JsonPropertyName("renew_after_seconds")]
	public int RenewAfterSeconds { get; set; }

	[JsonPropertyName("connection")]
	public PingConnection? Connection { get; set; }
}
