using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.App.Services;

public sealed class PingApiResponse
{
	[JsonPropertyName("ok")]
	public bool Ok { get; set; }

	[JsonPropertyName("error")]
	public string? Error { get; set; }

	[JsonPropertyName("edition")]
	public string? Edition { get; set; }

	[JsonPropertyName("schema_version")]
	public int SchemaVersion { get; set; }

	[JsonPropertyName("catalog_revision")]
	public long CatalogRevision { get; set; }

	[JsonPropertyName("packages")]
	public List<PingPackage> Packages { get; set; } = new List<PingPackage>();


	[JsonPropertyName("gift_rules")]
	public List<PingGift> GiftRules { get; set; } = new List<PingGift>();


	[JsonPropertyName("locations")]
	public List<PingLocation> Locations { get; set; } = new List<PingLocation>();


	[JsonPropertyName("account")]
	public PingAccount? Account { get; set; }

	[JsonPropertyName("session")]
	public PingSession? Session { get; set; }

	[JsonPropertyName("sessions")]
	public List<PingSessionRef>? Sessions { get; set; }

	[JsonPropertyName("checkout_url")]
	public string? CheckoutUrl { get; set; }

	[JsonPropertyName("currency")]
	public string? Currency { get; set; }

	[JsonPropertyName("amount")]
	public long Amount { get; set; }
}
