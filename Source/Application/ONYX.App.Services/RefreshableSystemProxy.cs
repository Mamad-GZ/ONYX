using System;
using System.Net;
using System.Threading;

namespace ONYX.App.Services;

internal sealed class RefreshableSystemProxy : IWebProxy
{
	private IWebProxy _current;

	public ICredentials? Credentials
	{
		get
		{
			return Volatile.Read(ref _current).Credentials;
		}
		set
		{
			Volatile.Read(ref _current).Credentials = value;
		}
	}

	internal RefreshableSystemProxy(IWebProxy initial)
	{
		_current = initial;
	}

	internal void Replace(IWebProxy next)
	{
		Interlocked.Exchange(ref _current, next);
	}

	public Uri? GetProxy(Uri destination)
	{
		return Volatile.Read(ref _current).GetProxy(destination);
	}

	public bool IsBypassed(Uri host)
	{
		return Volatile.Read(ref _current).IsBypassed(host);
	}
}
