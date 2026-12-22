using System;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Hosting.WindowsServices;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

internal sealed class RgbWindowsServiceLifetime : WindowsServiceLifetime
{
	public RgbWindowsServiceLifetime(IHostEnvironment environment, IHostApplicationLifetime lifetime, ILoggerFactory loggerFactory, IOptions<HostOptions> hostOptions, IOptions<WindowsServiceLifetimeOptions> options)
		: base(environment, lifetime, loggerFactory, hostOptions, options)
	{
	}

	protected override void OnShutdown()
	{
		try
		{
			RgbHost.Shared?.Engine.ShutdownFromService();
		}
		catch (Exception ex)
		{
			RgbLog.Info("lifecycle: SCM shutdown fallback failed=" + ex.GetType().Name);
		}
		base.OnShutdown();
	}
}
