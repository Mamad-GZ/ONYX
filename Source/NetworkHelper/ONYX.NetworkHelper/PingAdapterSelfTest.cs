using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App;
using ONYX.App.Services;

namespace ONYX.NetworkHelper;

internal static class PingAdapterSelfTest
{
	public static async Task<int> RunAsync()
	{
		using WindowsIdentity identity = WindowsIdentity.GetCurrent();
		if (!new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator) || InstallationIdentity.Current.Edition != "iran" || InstallSecurity.IsBroadWritable(AppContext.BaseDirectory, out List<string> _))
		{
			return 2;
		}
		if (Process.GetProcessesByName("ONYX.NetworkHelper").Any((Process p) => p.Id != Environment.ProcessId))
		{
			return 3;
		}
		string runtime = Path.Combine(AppContext.BaseDirectory, "PingRuntime");
		if (!PingRuntimeManifest.Verify(runtime))
		{
			return 4;
		}
		string directory = null;
		int result;
		try
		{
			_ = 5;
			try
			{
				directory = PingTunnelEngine.PrivateDirectory();
				HashSet<string> before = (from n in NetworkInterface.GetAllNetworkInterfaces()
					where !n.Name.StartsWith("ONYX-Ping-", StringComparison.Ordinal)
					select n.Id).ToHashSet();
				string adapter = await PingTunnelAdapter.CreateAsync();
				string log = Path.Combine(directory, "adapter-enum.log");
				ProcessStartInfo processStartInfo = new ProcessStartInfo(Path.Combine(runtime, "openvpn.exe"))
				{
					UseShellExecute = false,
					CreateNoWindow = true,
					WorkingDirectory = runtime,
					RedirectStandardOutput = true,
					RedirectStandardError = true
				};
				string[] array = new string[3] { "--log", log, "--show-adapters" };
				foreach (string item in array)
				{
					processStartInfo.ArgumentList.Add(item);
				}
				using Process child = Process.Start(processStartInfo);
				Task<string> stdout = child.StandardOutput.ReadToEndAsync();
				Task<string> stderr = child.StandardError.ReadToEndAsync();
				using CancellationTokenSource timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10.0));
				try
				{
					await child.WaitForExitAsync(timeout.Token);
				}
				catch
				{
					try
					{
						child.Kill(entireProcessTree: true);
					}
					catch
					{
					}
					throw;
				}
				string text = await stdout;
				string text2 = await stderr;
				string text3 = ((!File.Exists(log)) ? "" : (await File.ReadAllTextAsync(log)));
				string text4 = text + text2 + text3;
				if (child.ExitCode != 0 || !text4.Contains(adapter, StringComparison.Ordinal))
				{
					throw new IOException("native_adapter_id_mismatch");
				}
				await PingTunnelAdapter.CleanupAsync();
				NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
				if (!before.IsSubsetOf(allNetworkInterfaces.Select((NetworkInterface n) => n.Id).ToHashSet()) || allNetworkInterfaces.Any((NetworkInterface n) => n.Name.StartsWith("ONYX-Ping-", StringComparison.Ordinal)))
				{
					throw new IOException("adapter_roundtrip_incomplete");
				}
				HelperLog.Info("ping adapter native selftest: PASS; create=True exact_native_id=True cleanup=True original_interfaces_preserved=True; no tunnel or routes created");
				result = 0;
			}
			catch (Exception ex)
			{
				HelperLog.Warn("ping adapter native selftest: FAIL; exception=" + ex.GetType().Name);
				result = 1;
			}
		}
		finally
		{
			try
			{
				await PingTunnelAdapter.CleanupAsync();
			}
			catch
			{
			}
			if (directory != null)
			{
				try
				{
					File.Delete(Path.Combine(directory, "adapter-enum.log"));
					Directory.Delete(directory, recursive: false);
				}
				catch
				{
				}
			}
		}
		return result;
	}
}
