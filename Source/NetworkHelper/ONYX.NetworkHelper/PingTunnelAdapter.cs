using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32;
using ONYX.App.Services;

namespace ONYX.NetworkHelper;

internal static class PingTunnelAdapter
{
	private sealed class Setup : IPingAdapterSetup
	{
		public Task CleanupAsync()
		{
			return PingTunnelAdapter.CleanupAsync();
		}

		public Task StageDriverAsync()
		{
			return RunProcessAsync(Path.Combine(Environment.SystemDirectory, "pnputil.exe"), new string[2]
			{
				"/add-driver",
				Path.Combine(Runtime, "driver", "OemVista.inf")
			});
		}

		public void Record(string name)
		{
			PingAdapterOwnership.Record(name);
		}

		public Task CreateAsync(string name)
		{
			return RunProcessAsync(Path.Combine(Runtime, "tapctl.exe"), new string[5] { "create", "--hwid", "root\\tap0901", "--name", name });
		}

		public string? Find(string name)
		{
			return PingTunnelAdapter.Find(name);
		}
	}

	private const string HardwareId = "root\\tap0901";

	private static readonly PingAdapterPreparation Preparation = new PingAdapterPreparation(new Setup());

	private static string Runtime => Path.Combine(AppContext.BaseDirectory, "PingRuntime");

	private static string InstallRoot => Directory.GetParent(AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar))?.FullName ?? throw new IOException("install_root_missing");

	internal static bool IsExpectedDriver(string? componentId)
	{
		if (!string.Equals(componentId, "root\\tap0901", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(componentId, "tap0901", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	public static Task<string> CreateAsync(CancellationToken token = default(CancellationToken))
	{
		return Preparation.CreateAsync(token);
	}

	public static async Task CleanupAsync()
	{
		string name = PingAdapterOwnership.Read(InstallRoot);
		if (name == null)
		{
			return;
		}
		string text = Find(name);
		if (text != null)
		{
			await RunProcessAsync(Path.Combine(Runtime, "tapctl.exe"), new string[2] { "delete", text });
			if (Find(name) != null)
			{
				throw new IOException("adapter_cleanup_pending");
			}
		}
		PingAdapterOwnership.Clear(InstallRoot, name);
	}

	private static string? Find(string name)
	{
		NetworkInterface[] array = (from x in NetworkInterface.GetAllNetworkInterfaces()
			where x.Name == name
			select x).ToArray();
		if (array.Length == 0)
		{
			return null;
		}
		if (array.Length != 1 || !Guid.TryParse(array[0].Id, out var result))
		{
			throw new IOException("adapter_identity_conflict");
		}
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Class\\{4d36e972-e325-11ce-bfc1-08002be10318}");
		string[] array2 = registryKey?.GetSubKeyNames() ?? Array.Empty<string>();
		foreach (string name2 in array2)
		{
			using RegistryKey registryKey2 = registryKey.OpenSubKey(name2);
			string text = registryKey2?.GetValue("NetCfgInstanceId") as string;
			if (Guid.TryParse(text, out var result2) && result2 == result && IsExpectedDriver(registryKey2?.GetValue("ComponentId") as string))
			{
				return text;
			}
		}
		throw new IOException("adapter_driver_conflict");
	}

	private static async Task<string> RunProcessAsync(string file, string[] args)
	{
		ProcessStartInfo processStartInfo = new ProcessStartInfo(file)
		{
			UseShellExecute = false,
			CreateNoWindow = true,
			WorkingDirectory = Runtime
		};
		foreach (string item in args)
		{
			processStartInfo.ArgumentList.Add(item);
		}
		nint job = PingTunnelEngine.CreateOwnedJob();
		try
		{
			using Process process = PingTunnelEngine.StartInJob(processStartInfo, job);
			using CancellationTokenSource timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30.0));
			try
			{
				await process.WaitForExitAsync(timeout.Token);
			}
			catch
			{
				try
				{
					process.Kill(entireProcessTree: true);
					await process.WaitForExitAsync();
				}
				catch
				{
				}
				throw;
			}
			int i = process.ExitCode;
			if ((i != 0 && i != 3010) || 1 == 0)
			{
				throw new IOException("adapter_command_failed");
			}
			return "";
		}
		finally
		{
			PingTunnelEngine.CloseOwnedJob(job);
		}
	}
}
