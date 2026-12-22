using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class AppConfig
{
	public string AgentApiUrl { get; set; } = string.Empty;


	public string AccountApiUrl { get; set; } = string.Empty;


	public int HeartbeatIntervalSeconds { get; set; } = 300;


	public string EffectiveAgentApiUrl { get; private set; } = string.Empty;


	public string EffectiveAccountApiUrl { get; private set; } = string.Empty;


	public bool IsUrlConfigured => IsRealHttpsUrl(EffectiveAgentApiUrl);

	public bool IsAccountUrlConfigured => IsRealHttpsUrl(EffectiveAccountApiUrl);

	private static bool IsRealHttpsUrl(string? url)
	{
		if (string.IsNullOrWhiteSpace(url))
		{
			return false;
		}
		if (url.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqu(), StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (Uri.TryCreate(url, UriKind.Absolute, out Uri result))
		{
			return string.Equals(result.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public static AppConfig Load()
	{
		AppConfig appConfig = new AppConfig();
		try
		{
			string path = Path.Combine(AppContext.BaseDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqV());
			if (File.Exists(path))
			{
				string json = File.ReadAllText(path);
				JsonSerializerOptions options = new JsonSerializerOptions
				{
					PropertyNameCaseInsensitive = true
				};
				AppConfig appConfig2 = JsonSerializer.Deserialize<AppConfig>(json, options);
				if (appConfig2 != null)
				{
					appConfig = appConfig2;
				}
			}
		}
		catch
		{
		}
		appConfig.EffectiveAgentApiUrl = ReleaseIdentity.Current.AgentEndpoint ?? ResolveAgainstPins(appConfig.AgentApiUrl, BuildConfig.DefaultAgentApiUrls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RU());
		appConfig.EffectiveAccountApiUrl = ReleaseIdentity.Current.AccountEndpoint ?? ResolveAgainstPins(appConfig.AccountApiUrl, BuildConfig.DefaultAccountApiUrls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RV());
		if (appConfig.HeartbeatIntervalSeconds < 60)
		{
			appConfig.HeartbeatIntervalSeconds = 60;
		}
		return appConfig;
	}

	private static string ResolveAgainstPins(string? fromSettings, IReadOnlyList<string> pins, string label)
	{
		string result = ((pins.Count > 0) ? pins[0] : string.Empty);
		string text = (fromSettings ?? string.Empty).Trim();
		if (text.Length == 0)
		{
			return result;
		}
		string text2 = null;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		foreach (string pin in pins)
		{
			if (string.Equals(text, pin, StringComparison.OrdinalIgnoreCase))
			{
				return pin;
			}
			if (Uri.TryCreate(pin, UriKind.Absolute, out Uri result2))
			{
				if (IsSameEndpointHost(text, result2, out string normalized, out string why))
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(64, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqv());
					defaultInterpolatedStringHandler.AppendFormatted(label);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqW());
					defaultInterpolatedStringHandler.AppendFormatted(result2.IdnHost);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqw());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqX());
					defaultInterpolatedStringHandler.AppendFormatted(normalized);
					LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
					return normalized;
				}
				text2 = why;
			}
		}
		Uri result3;
		string value = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), pins.Select((string p) => Uri.TryCreate(p, UriKind.Absolute, out result3) ? result3.IdnHost : p));
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(78, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqv());
		defaultInterpolatedStringHandler.AppendFormatted(label);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqx());
		defaultInterpolatedStringHandler.AppendFormatted(text2 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqY());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqy());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqZ());
		LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		return result;
	}

	public static bool IsUsableEndpoint(string? url, out string? normalized, out string why)
	{
		normalized = null;
		string text = (url ?? string.Empty).Trim();
		if (text.Length == 0)
		{
			why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJe();
			return false;
		}
		if (!Uri.TryCreate(text, UriKind.Absolute, out Uri result))
		{
			why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqz();
			return false;
		}
		if (!string.Equals(result.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
		{
			why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRA() + result.Scheme + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRa();
			return false;
		}
		if (!string.IsNullOrEmpty(result.UserInfo))
		{
			why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRB();
			return false;
		}
		if (result.AbsolutePath.Length <= 1)
		{
			why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRb();
			return false;
		}
		normalized = result.GetLeftPart(UriPartial.Path) + result.Query;
		why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		return true;
	}

	private static bool IsSameEndpointHost(string candidate, Uri pin, out string? normalized, out string why)
	{
		normalized = null;
		if (!Uri.TryCreate(candidate, UriKind.Absolute, out Uri result))
		{
			why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqz();
			return false;
		}
		if (!string.Equals(result.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
		{
			why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRA() + result.Scheme + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRa();
			return false;
		}
		if (!string.IsNullOrEmpty(result.UserInfo))
		{
			why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRB();
			return false;
		}
		if (result.Port != pin.Port)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRC());
			defaultInterpolatedStringHandler.AppendFormatted(result.Port);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRc());
			defaultInterpolatedStringHandler.AppendFormatted(pin.Port);
			why = defaultInterpolatedStringHandler.ToStringAndClear();
			return false;
		}
		if (!string.Equals(NormalizeHost(result), NormalizeHost(pin), StringComparison.OrdinalIgnoreCase))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(20, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRD());
			defaultInterpolatedStringHandler2.AppendFormatted(result.IdnHost);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRd());
			defaultInterpolatedStringHandler2.AppendFormatted(pin.IdnHost);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
			why = defaultInterpolatedStringHandler2.ToStringAndClear();
			return false;
		}
		if (result.AbsolutePath.Length <= 1)
		{
			why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRb();
			return false;
		}
		normalized = result.GetLeftPart(UriPartial.Path) + result.Query;
		why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		return true;
	}

	private static string NormalizeHost(Uri u)
	{
		return u.IdnHost.TrimEnd('.');
	}
}
