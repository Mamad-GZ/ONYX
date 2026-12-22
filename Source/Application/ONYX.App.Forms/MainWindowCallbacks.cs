using System;
using ONYX.App.Services;
using System.Threading.Tasks;

namespace ONYX.App.Forms;

public sealed class MainWindowCallbacks
{
	internal Action? ExitForGpuRecovery { get; init; }

	public Func<Task>? FpsSelfTest { get; init; }

	public Func<Task>? NetworkSelfTest { get; init; }

	internal Func<Task<ResultReport>>? FpsSelfTestReport { get; init; }

	internal Func<Task<ResultReport>>? NetworkSelfTestReport { get; init; }

	public Action? CopyErrorReport { get; init; }

	public Func<bool, Task>? CheckForUpdate { get; init; }

	public Action? InstallUpdate { get; init; }

	public Action<string>? Notify { get; init; }

	public Func<Task>? NetworkEmergencyRestore { get; init; }


	// returns the FanControlHub created by the minimized-startup init (or null);
	// the MainWindow takes ownership instead of building a second hub
	public Func<FanControlHub?>? TakeOverFanStartupHub { get; init; }
}
