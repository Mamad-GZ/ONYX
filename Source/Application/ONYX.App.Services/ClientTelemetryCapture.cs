using System;
using System.Globalization;
using ONYX.App.Models;

namespace ONYX.App.Services;

internal static class ClientTelemetryCapture
{
	internal static ClientTelemetryPayload? TryCapture(bool isGlobal)
	{
		if (!isGlobal)
		{
			return null;
		}
		try
		{
			return Capture(DateTimeOffset.UtcNow, TimeZoneInfo.Local, CultureInfo.CurrentUICulture);
		}
		catch
		{
			return null;
		}
	}

	internal static ClientTelemetryPayload Capture(DateTimeOffset instant, TimeZoneInfo zone, CultureInfo culture)
	{
		string text = (zone.HasIanaId ? zone.Id : null);
		if (text == null && TimeZoneInfo.TryConvertWindowsIdToIanaId(zone.Id, out string ianaId))
		{
			text = ianaId;
		}
		string timezoneWindows = (zone.HasIanaId ? null : zone.Id);
		string language = (string.IsNullOrWhiteSpace(culture.Name) ? null : culture.Name);
		return new ClientTelemetryPayload(text, timezoneWindows, checked((int)zone.GetUtcOffset(instant).TotalMinutes), instant.ToUnixTimeMilliseconds(), language);
	}
}
