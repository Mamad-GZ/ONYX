extern alias gpu580;
extern alias gpu6900;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ONYX.App.Forms.Theme;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class GpuSafeRecovery
{
	internal const string Flag = "--gpu-safe-recovery";

	internal const string WorkerFlag = "--gpu-safe-recovery-worker";

	internal static bool Supported
	{
		get
		{
			string primaryPciId = GpuInfo.PrimaryPciId;
			if (!(primaryPciId == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgP()) && !(primaryPciId == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgp()))
			{
				if (GpuInfo.HasNvidia)
				{
					return NvidiaCalibrationRecovery.Current.HasPending;
				}
				return false;
			}
			return true;
		}
	}

	[DllImport("user32.dll")]
	private static extern int IsWindowVisible(nint window);

	internal static bool Start()
	{
		Process process = null;
		bool flag = false;
		try
		{
			using Process process2 = Process.GetCurrentProcess();
			string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgQ() + Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co());
			using EventWaitHandle eventWaitHandle = new EventWaitHandle(initialState: false, EventResetMode.ManualReset, text);
			using EventWaitHandle eventWaitHandle2 = new EventWaitHandle(initialState: false, EventResetMode.ManualReset, text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgq());
			process = Process.Start(new ProcessStartInfo(Environment.ProcessPath)
			{
				UseShellExecute = false,
				WindowStyle = ProcessWindowStyle.Normal,
				ArgumentList = 
				{
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Up(),
					process2.Id.ToString(),
					process2.StartTime.ToUniversalTime().Ticks.ToString(),
					text
				}
			});
			if (process == null || !eventWaitHandle.WaitOne(10000) || process.HasExited)
			{
				return false;
			}
			eventWaitHandle2.Set();
			flag = true;
			return true;
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgR(), ex);
			return false;
		}
		finally
		{
			if (process != null)
			{
				try
				{
					if (!flag && !process.HasExited)
					{
						process.Kill();
						process.WaitForExit(5000);
					}
				}
				catch (Exception ex2)
				{
					LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgr(), ex2);
				}
				process.Dispose();
			}
		}
	}

	internal static void RunWindow(string[] args)
	{
		if (args.Length != 4 || !int.TryParse(args[1], out var result) || !long.TryParse(args[2], out var result2) || !args[3].StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgQ(), StringComparison.Ordinal))
		{
			return;
		}
		Process parent;
		try
		{
			parent = Process.GetProcessById(result);
			if (parent.StartTime.ToUniversalTime().Ticks != result2 || !string.Equals(parent.MainModule?.FileName, Environment.ProcessPath, StringComparison.OrdinalIgnoreCase))
			{
				parent.Dispose();
				return;
			}
		}
		catch
		{
			return;
		}
		EventWaitHandle eventWaitHandle = null;
		EventWaitHandle eventWaitHandle2 = null;
		try
		{
			eventWaitHandle = EventWaitHandle.OpenExisting(args[3]);
			eventWaitHandle2 = EventWaitHandle.OpenExisting(args[3] + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgq());
		}
		catch
		{
			eventWaitHandle?.Dispose();
			parent.Dispose();
			return;
		}
		EventWaitHandle readyHandle = eventWaitHandle;
		try
		{
			EventWaitHandle acceptedHandle = eventWaitHandle2;
			try
			{
				using (parent)
				{
					Application.EnableVisualStyles();
					Form window = new Form
					{
						Text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgS(),
						Width = 620,
						Height = 300,
						Font = GcFonts.Body,
						StartPosition = FormStartPosition.CenterScreen,
						RightToLeft = RightToLeft.Yes,
						RightToLeftLayout = true,
						BackColor = Color.FromArgb(20, 20, 24),
						ForeColor = Color.White
					};
					try
					{
						Label label = new Label
						{
							Dock = DockStyle.Fill,
							Padding = new Padding(24),
							Text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgs(),
							AutoSize = false
						};
						FlowLayoutPanel flowLayoutPanel = new FlowLayoutPanel
						{
							Dock = DockStyle.Bottom,
							Height = 55
						};
						Button open = new Button
						{
							Text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgT(),
							AutoSize = true,
							Enabled = false,
							FlatStyle = FlatStyle.Flat,
							BackColor = Color.FromArgb(109, 52, 245),
							ForeColor = Color.White
						};
						Button report = new Button
						{
							Text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgt(),
							AutoSize = true,
							Enabled = false,
							FlatStyle = FlatStyle.Flat,
							BackColor = Color.FromArgb(40, 40, 48),
							ForeColor = Color.White
						};
						flowLayoutPanel.Controls.Add(open);
						flowLayoutPanel.Controls.Add(report);
						window.Controls.Add(label);
						window.Controls.Add(flowLayoutPanel);
						string run = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgU(), DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgu(), CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw() + Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()).Substring(0, 8));
						bool running = true;
						window.FormClosing += delegate(object? _, FormClosingEventArgs e)
						{
							if (running)
							{
								e.Cancel = true;
							}
						};
						open.Click += delegate
						{
							Process.Start(new ProcessStartInfo(Environment.ProcessPath)
							{
								UseShellExecute = false
							});
							window.Close();
						};
						report.Click += delegate
						{
							Process.Start(new ProcessStartInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ss(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk() + Path.GetDirectoryName(run) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk())
							{
								UseShellExecute = true
							});
						};
						window.Shown += async delegate
						{
							_ = 2;
							try
							{
								if (!window.IsHandleCreated || !window.Visible || IsWindowVisible(window.Handle) == 0)
								{
									throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gio());
								}
								readyHandle.Set();
								if (!(await Task.Run(() => acceptedHandle.WaitOne(10000))))
								{
									throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giP());
								}
								bool num = await Task.Run(() => parent.WaitForExit(90000));
								parent.Dispose();
								if (!num)
								{
									throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHB());
								}
								Directory.CreateDirectory(run);
								label.Text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gip();
								using JsonDocument jsonDocument = JsonDocument.Parse(await Task.Run(() => RunIsolatedWorker(run)));
								string @string = jsonDocument.RootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgX()).GetString();
								bool flag = ((@string == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPc() || @string == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giQ()) ? true : false);
								label.Text = (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giR() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giq() + Explain(jsonDocument.RootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgx()).GetString())));
							}
							catch (Exception ex)
							{
								try
								{
									Directory.CreateDirectory(run);
									File.WriteAllText(Path.Combine(run, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gir()), ex.ToString());
								}
								catch
								{
								}
								label.Text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giS() + Explain(ex.Message);
							}
							finally
							{
								try
								{
									ZipFile.CreateFromDirectory(run, run + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAg());
								}
								catch
								{
								}
								running = false;
								Button button = open;
								bool flag3 = (report.Enabled = true);
								bool enabled = flag3;
								button.Enabled = enabled;
							}
						};
						Application.Run(window);
					}
					finally
					{
						if (window != null)
						{
							((IDisposable)window).Dispose();
						}
					}
				}
			}
			finally
			{
				if (acceptedHandle != null)
				{
					((IDisposable)acceptedHandle).Dispose();
				}
			}
		}
		finally
		{
			if (readyHandle != null)
			{
				((IDisposable)readyHandle).Dispose();
			}
		}
	}

	private static string RunIsolatedWorker(string run)
	{
		using Process process = Process.GetCurrentProcess();
		using Process process2 = Process.Start(new ProcessStartInfo(Environment.ProcessPath)
		{
			UseShellExecute = false,
			CreateNoWindow = true,
			WindowStyle = ProcessWindowStyle.Hidden,
			ArgumentList = 
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UP(),
				process.Id.ToString(),
				process.StartTime.ToUniversalTime().Ticks.ToString(),
				run
			}
		}) ?? throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgV());
		if (!process2.WaitForExit(120000))
		{
			process2.Kill();
			if (!process2.WaitForExit(5000))
			{
				throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgv());
			}
			throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgW());
		}
		if (process2.ExitCode != 0)
		{
			string path = Path.Combine(run, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgw());
			if (File.Exists(path))
			{
				using JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(path));
				if (jsonDocument.RootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgX()).GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bky())
				{
					throw new IOException(jsonDocument.RootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgx()).GetString());
				}
			}
			throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgY());
		}
		return File.ReadAllText(Path.Combine(run, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgw()));
	}

	internal static void RunWorker(string[] args)
	{
		if (args.Length != 4 || !int.TryParse(args[1], out var result) || !long.TryParse(args[2], out var result2))
		{
			Environment.ExitCode = 2;
			return;
		}
		string fullPath;
		Process parent;
		try
		{
			fullPath = Path.GetFullPath(args[3]);
			string b = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgU());
			if (!string.Equals(Path.GetDirectoryName(fullPath), b, StringComparison.OrdinalIgnoreCase) || !Directory.Exists(fullPath))
			{
				Environment.ExitCode = 2;
				return;
			}
			parent = Process.GetProcessById(result);
			if (parent.StartTime.ToUniversalTime().Ticks != result2 || !string.Equals(parent.MainModule?.FileName, Environment.ProcessPath, StringComparison.OrdinalIgnoreCase))
			{
				parent.Dispose();
				Environment.ExitCode = 2;
				return;
			}
		}
		catch
		{
			Environment.ExitCode = 2;
			return;
		}
		using (parent)
		{
			using (new System.Threading.Timer(delegate
			{
				try
				{
					if (parent.HasExited)
					{
						Environment.Exit(3);
					}
				}
				catch
				{
					Environment.Exit(3);
				}
			}, null, 500, 500))
			{
				try
				{
					File.WriteAllText(Path.Combine(fullPath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgw()), Recover(fullPath, result));
				}
				catch (Exception ex)
				{
					try
					{
						File.WriteAllText(Path.Combine(fullPath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgy()), ex.ToString());
						File.WriteAllText(Path.Combine(fullPath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgw()), JsonSerializer.Serialize(new
						{
							Status = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bky(),
							Reason = ex.Message
						}));
					}
					catch
					{
					}
					Environment.ExitCode = 1;
				}
			}
		}
	}

	private static string Recover(string run, int coordinatorPid)
	{
		string text = GpuInfo.FreshPrimaryPciIdForRecovery();
		string data = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), InstallationIdentity.Current.FolderName);
		if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgP())
		{
			return gpu580::OnyxGpuRepair330.IntegratedRecovery.Run(data, run, coordinatorPid);
		}
		if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgp())
		{
			return gpu6900::OnyxGpuRepair330.IntegratedRecovery.Run(data, run, coordinatorPid);
		}
		if (text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGZ(), StringComparison.Ordinal))
		{
			return gpu580::OnyxGpuRepair330.IntegratedRecovery.WithLease(delegate
			{
				NvidiaCalibrationRecovery current = NvidiaCalibrationRecovery.Current;
				bool flag = current.TryRestorePendingWithBackup(Path.Combine(run, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAi()));
				if (!flag)
				{
					flag = current.RecoverCoreAfterConsent(Path.Combine(run, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAJ()));
				}
				return JsonSerializer.Serialize(new
				{
					Status = (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPc() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bky()),
					Reason = (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAK() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAj())
				});
			}, coordinatorPid);
		}
		throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgZ());
	}

	private static string Explain(string? reason)
	{
		if (reason != null && reason.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgz(), StringComparison.Ordinal))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHA() + reason.Split(':')[1] + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHa();
		}
		if (reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHB() || reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHb() || ((reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHC()) ? true : false))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHc();
		}
		if (reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgW())
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHD();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHd();
	}
}
