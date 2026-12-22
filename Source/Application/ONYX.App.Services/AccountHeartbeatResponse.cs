using System.Text.Json.Serialization;
using ONYX.App.Models;

namespace ONYX.App.Services;

public sealed class AccountHeartbeatResponse : SimpleResponse
{
	[JsonPropertyName("server_utc")]
	public string? ServerUtc { get; set; }

	[JsonPropertyName("reason")]
	public string? Reason { get; set; }

	[JsonPropertyName("telegram_service")]
	public string? TelegramService { get; set; }

	[JsonPropertyName("token_expires_in_days")]
	public int? TokenExpiresInDays { get; set; }

	[JsonPropertyName("next_poll_seconds")]
	public int? NextPollSeconds { get; set; }

	[JsonPropertyName("banner_stats_ok")]
	public int? BannerStatsOk { get; set; }

	[JsonPropertyName("banners")]
	public BannerBundleDto? Banners { get; set; }

	[JsonPropertyName("fingerprint_ok")]
	public int? FingerprintOk { get; set; }

	[JsonPropertyName("ping_device_gift_fingerprint_required")]
	public int? PingDeviceGiftFingerprintRequired { get; set; }

	[JsonPropertyName("gpu_board")]
	public string? GpuBoard { get; set; }
}
