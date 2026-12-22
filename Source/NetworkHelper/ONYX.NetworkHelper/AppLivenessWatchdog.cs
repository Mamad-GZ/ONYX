using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;

namespace ONYX.NetworkHelper;
// The helper service is started by ONYX and must not
// outlive the app. Quitting from the tray stops it explicitly, but a Task
// Manager "End task" runs no cleanup - so the service watches for ONYX.exe and
// shuts itself down once the app has been gone for a while. Starting the app
// again brings it back (NetworkHelperClient.EnsureServiceRunning).
public sealed class AppLivenessWatchdog : BackgroundService
{
    // grace period before the first verdict + consecutive misses required
    private const int StartupGraceSeconds = 30;
    private const int PollSeconds = 15;
    private const int MissesBeforeStop = 3;

    private readonly IHostApplicationLifetime _lifetime;

    public AppLivenessWatchdog(IHostApplicationLifetime lifetime)
    {
        _lifetime = lifetime;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(StartupGraceSeconds), stoppingToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            return;
        }
        int misses = 0;
        while (!stoppingToken.IsCancellationRequested)
        {
            bool appRunning = false;
            try
            {
                Process[] procs = Process.GetProcessesByName("ONYX");
                appRunning = procs.Length > 0;
                foreach (Process p in procs)
                {
                    p.Dispose();
                }
            }
            catch
            {
                appRunning = true; // on doubt, stay alive
            }
            if (appRunning)
            {
                misses = 0;
            }
            else
            {
                misses++;
                if (misses >= MissesBeforeStop)
                {
                    HelperLog.Info("app-liveness: no ONYX app running, stopping the helper service");
                    // Stop gracefully so the RGB host teardown runs: a hard
                    // Environment.Exit here used to leave the RGB crash breaker's
                    // "io_active" marker behind and every watchdog stop was counted
                    // as a crash (two within 10 min = RGB paused for 24 h).
                    _lifetime.StopApplication();
                    _ = Task.Run(async delegate
                    {
                        await Task.Delay(TimeSpan.FromSeconds(8)).ConfigureAwait(false);
                        Environment.Exit(0);
                    });
                    return;
                }
            }
            try
            {
                await Task.Delay(TimeSpan.FromSeconds(PollSeconds), stoppingToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }
}
