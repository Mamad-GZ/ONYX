namespace ONYX.App.Models;

public enum ApiFailKind
{
	Unknown,
	NotConfigured,
	Dns,
	Proxy,
	Tls,
	TlsBlocked,
	Network,
	Timeout,
	BadResponse,
	NoRoute
}
