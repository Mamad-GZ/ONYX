using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ONYX.App.Engine;
using ONYX.App.Forms;
using ONYX.App.Models;
using ONYX.App.Services;
using ONYX.App.Testing;
using ONYX.Rgb;
using ONYX.Rgb.Testing;
using ONYX.Shared;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App;

internal static class Program
{
	private static readonly string[] StartupFlags = new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TW() };

	private const string LongPathRelaunchEnv = "ONYX_LONGPATH_RELAUNCH";

	internal const string GpuRelaunchEnv = "ONYX_RELAUNCH";

	internal const string GpuRelaunchSigEnv = "ONYX_RELAUNCH_SIG";

	internal const string GpuRelaunchDebloatEnv = "ONYX_RELAUNCH_DEBLOAT";

	private const int AttachParentProcess = -1;

	private const int StdOutputHandle = -11;

	[ThreadStatic]
	private static bool _reenter;

	private static string MutexName => InstallationIdentity.Current.AppMutex;

	private static string ShowUiEventName => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UO();

	private static string UninstallExitEventName => MutexName + "-uninstall-exit";

	internal static string UninstallRestoreResultPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), InstallationIdentity.Current.FolderName, "uninstall-restore-result.txt");

	private static AccountApiClient HarnessAccountApi()
	{
		return new AccountApiClient(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uj());
	}

	internal static bool IsUnhandledCliFlag(string[] args)
	{
		if (args.Length >= 1 && args[0].StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nf(), StringComparison.Ordinal))
		{
			return !StartupFlags.Contains<string>(args[0], StringComparer.OrdinalIgnoreCase);
		}
		return false;
	}

	private static bool RelaunchFromLongPathIfShort(string[] args)
	{
		try
		{
			bool flag = Environment.GetEnvironmentVariable(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UK()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk();
			if (flag)
			{
				Environment.SetEnvironmentVariable(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UK(), null);
			}
			string processPath = Environment.ProcessPath;
			if (string.IsNullOrEmpty(processPath) || processPath.IndexOf('~') < 0)
			{
				return false;
			}
			if (flag)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UL() + processPath + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ul());
				return false;
			}
			string text = StartupService.LongPath(processPath);
			if (string.Equals(text, processPath, StringComparison.OrdinalIgnoreCase) || !File.Exists(text))
			{
				return false;
			}
			ProcessStartInfo processStartInfo = new ProcessStartInfo(text)
			{
				UseShellExecute = false,
				WorkingDirectory = (Path.GetDirectoryName(text) ?? string.Empty)
			};
			foreach (string item in args)
			{
				processStartInfo.ArgumentList.Add(item);
			}
			processStartInfo.Environment[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UK()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(97, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UM());
			defaultInterpolatedStringHandler.AppendFormatted(processPath);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Um());
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UN());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			Process.Start(processStartInfo)?.Dispose();
			return true;
		}
		catch (Exception ex)
		{
			try
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Un() + ex.Message);
			}
			catch
			{
			}
			return false;
		}
	}

	[DllImport("kernel32.dll")]
	private static extern bool AttachConsole(int dwProcessId);

	[DllImport("kernel32.dll")]
	private static extern nint GetStdHandle(int nStdHandle);

	private static void TryAttachParentConsole()
	{
		try
		{
			nint stdHandle = GetStdHandle(-11);
			if (stdHandle == IntPtr.Zero || stdHandle == new IntPtr(-1))
			{
				AttachConsole(-1);
			}
		}
		catch
		{
		}
	}

	private static void Say(string tag, string message)
	{
		try
		{
			LogService.Info("[" + tag + "] " + message);
		}
		catch
		{
		}
	}

	private static void InstallAppDirectoryAssemblyResolver()
	{
		try
		{
			AssemblyLoadContext.Default.Resolving += delegate(AssemblyLoadContext ctx, AssemblyName requested)
			{
				string name = requested.Name;
				string text2;
				try
				{
					if (!string.IsNullOrEmpty(name))
					{
						string text = Path.Combine(AppContext.BaseDirectory, name + ".dll");
						if (File.Exists(text))
						{
							try
							{
								return ctx.LoadFromAssemblyPath(text);
							}
							catch (Exception ex)
							{
								text2 = "app-local " + text + " failed: " + ex.GetType().Name + ": " + ex.Message;
							}
						}
						else
						{
							text2 = "no app-local file for " + name;
						}
					}
					else
					{
						text2 = "requested assembly has no simple name";
					}
				}
				catch (Exception ex2)
				{
					text2 = "probe failed: " + ex2.GetType().Name + ": " + ex2.Message;
				}
				try
				{
					foreach (Assembly assembly2 in ctx.Assemblies)
					{
						if (string.Equals(assembly2.GetName().Name, name, StringComparison.OrdinalIgnoreCase))
						{
							Say("resolver", text2 + "; falling back to already-loaded " + assembly2.FullName);
							return assembly2;
						}
					}
				}
				catch (Exception ex3)
				{
					text2 = text2 + "; enumeration failed: " + ex3.GetType().Name;
				}
				if (!string.IsNullOrEmpty(name) && !_reenter)
				{
					try
					{
						_reenter = true;
						Assembly assembly = ctx.LoadFromAssemblyName(new AssemblyName(name));
						if (assembly != null)
						{
							Say("resolver", text2 + "; fell back to framework " + assembly.FullName + " @ " + assembly.Location);
							return assembly;
						}
					}
					catch (Exception ex4)
					{
						text2 = text2 + "; simple-name resolve failed: " + ex4.GetType().Name + ": " + ex4.Message;
					}
					finally
					{
						_reenter = false;
					}
				}
				Say("resolver", text2 + "; no fallback -> not found");
				return (Assembly?)null;
			};
		}
		catch
		{
		}
	}

	private static int RequestUninstallExit()
	{
		if (!Mutex.TryOpenExisting(MutexName, out Mutex? appMutex) || appMutex == null)
		{
			return 0;
		}
		using (appMutex)
		{
			try
			{
				if (File.Exists(UninstallRestoreResultPath))
				{
					File.Delete(UninstallRestoreResultPath);
				}
			}
			catch (Exception ex)
			{
				LogService.Warn("uninstall-exit: could not clear stale restore result: " + ex.GetType().Name + " " + ex.Message);
				return 1;
			}
			try
			{
				using EventWaitHandle eventWaitHandle = new EventWaitHandle(initialState: false, EventResetMode.ManualReset, UninstallExitEventName);
				eventWaitHandle.Set();
			}
			catch (Exception ex2)
			{
				LogService.Warn("uninstall-exit: shutdown signal failed: " + ex2.GetType().Name + " " + ex2.Message);
				return 1;
			}
			bool flag;
			try
			{
				flag = appMutex.WaitOne(TimeSpan.FromSeconds(45.0));
			}
			catch (AbandonedMutexException)
			{
				flag = true;
			}
			catch (Exception ex3)
			{
				LogService.Warn("uninstall-exit: waiting for ONYX failed: " + ex3.GetType().Name + " " + ex3.Message);
				return 2;
			}
			if (!flag)
			{
				LogService.Warn("uninstall-exit: ONYX did not finish its cleanup within 45s");
				return 2;
			}
			try
			{
				appMutex.ReleaseMutex();
			}
			catch
			{
			}
			string text = string.Empty;
			try
			{
				if (File.Exists(UninstallRestoreResultPath))
				{
					text = File.ReadAllText(UninstallRestoreResultPath);
				}
			}
			catch (Exception ex4)
			{
				LogService.Warn("uninstall-exit: could not read restore result: " + ex4.GetType().Name + " " + ex4.Message);
				return 3;
			}
			try
			{
				if (File.Exists(UninstallRestoreResultPath))
				{
					File.Delete(UninstallRestoreResultPath);
				}
			}
			catch
			{
			}
			if (text.StartsWith("ok", StringComparison.Ordinal))
			{
				return 0;
			}
			LogService.Warn("uninstall-exit: hardware restore incomplete: " + (text.Length > 0 ? text : "no result recorded"));
			return 3;
		}
	}

	[STAThread]
	private static void Main(string[] args)
	{
		InstallAppDirectoryAssemblyResolver();
		if (args.Length >= 1 && args[0] == "--uninstall-exit")
		{
			Environment.Exit(RequestUninstallExit());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UP())
		{
			GpuSafeRecovery.RunWorker(args);
		}
		else if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Up())
		{
			GpuSafeRecovery.RunWindow(args);
		}
		else if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UQ())
		{
			Environment.ExitCode = 64;
		}
		else if (args.Length >= 1 && args[0].Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uq(), StringComparison.OrdinalIgnoreCase))
		{
			Environment.Exit(AmdIoHost.Run(args));
		}
		else if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UR())
		{
			Environment.Exit(NvmlHost.Run(args));
		}
		else
		{
			MainCore(args);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void MainCore(string[] args)
	{
		if (args.Length >= 1)
		{
			TryAttachParentConsole();
			try
			{
				Console.OutputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
			}
			catch
			{
			}
			try
			{
				Console.SetOut(new StreamWriter(Console.OpenStandardOutput(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false))
				{
					AutoFlush = true
				});
			}
			catch
			{
			}
			if (args[0].StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nf(), StringComparison.Ordinal) && args[0].EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ur(), StringComparison.Ordinal) && args[0] != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.US())
			{
				LogService.DivertToSelftestFile = true;
			}
		}
		if (args.Length == 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Us())
		{
			Environment.Exit(SystemWorkClientSelftest.Run());
			return;
		}
		int k;
		if (args.Length >= 2 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UT())
		{
			ApplicationConfiguration.Initialize();
			string text99 = args[1];
			float result;
			float scale = ((args.Length >= 3 && float.TryParse(args[2], NumberStyles.Float, CultureInfo.InvariantCulture, out result)) ? result : 1f);
			Directory.CreateDirectory(text99);
			(string, SaveToastWindow.ToastState, double, string)[] array = new(string, SaveToastWindow.ToastState, double, string)[5]
			{
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ut(), SaveToastWindow.ToastState.Saving, 0.08, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UU()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uu(), SaveToastWindow.ToastState.Saving, 0.47, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UV()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uv(), SaveToastWindow.ToastState.Saving, 0.88, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UW()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uw(), SaveToastWindow.ToastState.Done, 1.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UX()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ux(), SaveToastWindow.ToastState.Failed, 0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UY())
			};
			for (k = 0; k < array.Length; k++)
			{
				(string, SaveToastWindow.ToastState, double, string) tuple90 = array[k];
				using Bitmap bitmap = SaveToastWindow.Draw(tuple90.Item2, tuple90.Item3, tuple90.Item4, scale);
				string text100 = Path.Combine(text99, tuple90.Item1 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uy());
				bitmap.Save(text100, ImageFormat.Png);
				Console.WriteLine(text100);
			}
			return;
		}
		DefaultInterpolatedStringHandler handler;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UZ())
		{
			ApplicationConfiguration.Initialize();
			foreach (MonitorEnum.MonInfo item97 in MonitorEnum.List())
			{
				handler = new DefaultInterpolatedStringHandler(60, 9);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uz());
				handler.AppendFormatted(item97.Adapter);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uA());
				handler.AppendFormatted(item97.Output);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				handler.AppendFormatted(item97.Width);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
				handler.AppendFormatted(item97.Height);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uB());
				handler.AppendFormatted(item97.X);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
				handler.AppendFormatted(item97.Y);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ub());
				handler.AppendFormatted(item97.Primary);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uC());
				handler.AppendFormatted(item97.NvidiaAdapter);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uc());
				handler.AppendFormatted(item97.AmdAdapter);
				Console.WriteLine(handler.ToStringAndClear());
			}
			MonitorEnum.MonInfo monInfo = MonitorEnum.List().FirstOrDefault((MonitorEnum.MonInfo m) => m.Adapter == 0);
			bool flag58 = monInfo?.NvidiaAdapter ?? false;
			handler = new DefaultInterpolatedStringHandler(47, 2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uD());
			handler.AppendFormatted(flag58);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ud());
			handler.AppendFormatted(monInfo?.AmdAdapter ?? false);
			Console.WriteLine(handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uE());
			Console.WriteLine(flag58 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uF() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ue());
			return;
		}
		bool flag59;
		if (args.Length >= 2 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uf())
		{
			ApplicationConfiguration.Initialize();
			flag59 = args.Length >= 3;
			if (flag59)
			{
				string text101 = args[2];
				flag59 = ((text101 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uG() || text101 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ug()) ? true : false);
			}
			string text102 = (flag59 ? args[2] : null);
			Rectangle rectangle4 = Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080);
			nint hmon = ScreenshotService.MonitorAt(rectangle4.X + rectangle4.Width / 2, rectangle4.Y + rectangle4.Height / 2);
			handler = new DefaultInterpolatedStringHandler(39, 2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uH());
			handler.AppendFormatted(text102 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uI());
			handler.AppendFormatted(ScreenshotService.SdrWhiteNits(hmon), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uJ());
			Console.WriteLine(handler.ToStringAndClear());
			for (int num201 = 1; num201 <= 2; num201++)
			{
				ScreenshotService.Result result2 = ScreenshotService.Capture(hmon, args[1], null, text102);
				handler = new DefaultInterpolatedStringHandler(42, 8);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uj());
				handler.AppendFormatted(num201);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eO());
				handler.AppendFormatted(result2.Ok);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uK());
				handler.AppendFormatted(result2.Backend);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				handler.AppendFormatted(result2.Width);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
				handler.AppendFormatted(result2.Height);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uk());
				handler.AppendFormatted(result2.Float16);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uL());
				handler.AppendFormatted(result2.GrabMs);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ul());
				handler.AppendFormatted(result2.SaveMs);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uM());
				string text103 = handler.ToStringAndClear();
				string text104;
				if (!result2.Float16)
				{
					text104 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				}
				else
				{
					handler = new DefaultInterpolatedStringHandler(17, 2);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uI());
					handler.AppendFormatted(result2.SdrWhiteNits, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.um());
					handler.AppendFormatted(result2.WhiteL, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN());
					text104 = handler.ToStringAndClear();
				}
				Console.WriteLine(text103 + text104);
				if (result2.Error != null)
				{
					Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.un() + result2.Error);
				}
				if (!result2.Ok || result2.Path == null)
				{
					continue;
				}
				using Bitmap bitmap2 = new Bitmap(result2.Path);
				int num202 = 0;
				int num203 = 0;
				for (int num204 = 3; num204 < bitmap2.Height; num204 += 32)
				{
					for (int num205 = 3; num205 < bitmap2.Width; num205 += 32)
					{
						Color pixel = bitmap2.GetPixel(num205, num204);
						num202++;
						if (pixel.R + pixel.G + pixel.B > 24)
						{
							num203++;
						}
					}
				}
				bool flag60 = bitmap2.Width == result2.Width && bitmap2.Height == result2.Height && bitmap2.PixelFormat == PixelFormat.Format24bppRgb;
				handler = new DefaultInterpolatedStringHandler(36, 6);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uO());
				handler.AppendFormatted(Path.GetFileName(result2.Path));
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				handler.AppendFormatted((double)new FileInfo(result2.Path).Length / 1048576.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uP());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.up());
				handler.AppendFormatted(bitmap2.Width);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
				handler.AppendFormatted(bitmap2.Height);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				handler.AppendFormatted(bitmap2.PixelFormat);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uQ());
				handler.AppendFormatted(100.0 * (double)num203 / (double)Math.Max(1, num202), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uq());
				Console.WriteLine(handler.ToStringAndClear() + ((flag60 && num203 > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ur() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uR()));
			}
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uS())
		{
			try
			{
				AgentSettingsService agentSettingsService = new AgentSettingsService(new DpapiSecretProtector());
				agentSettingsService.Load();
				WindowsDebloatService.RestoreUserSide(agentSettingsService);
				return;
			}
			catch
			{
				return;
			}
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.us())
		{
			Environment.Exit(DebloatSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uT())
		{
			Environment.Exit(TrimSelftest.Run(args));
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ut())
		{
			Environment.Exit(ReplayJoinSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uU())
		{
			Environment.Exit(RecPillSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uu())
		{
			Environment.Exit(WakeDiagSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uV())
		{
			Environment.Exit(TdrWatchSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uv())
		{
			double result3;
			TimeSpan timeSpan3 = TimeSpan.FromHours((args.Length >= 2 && double.TryParse(args[1], NumberStyles.Float, CultureInfo.InvariantCulture, out result3)) ? result3 : 24.0);
			Console.WriteLine(TdrWatchService.Summarize(TdrWatchService.Read(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uW(), PathType.LogName, DateTime.UtcNow - timeSpan3, 64), timeSpan3));
			if (args.Length >= 3 && DateTime.TryParse(args[2], CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result4))
			{
				Console.WriteLine(RunMarkerService.ReadSystemCrashRecordFor(result4, DateTime.UtcNow, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uW()));
			}
			Environment.Exit(0);
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uw())
		{
			Console.WriteLine(JsonSerializer.Serialize(WakeDiagnosticsService.BuildLive((args.Length >= 2 && int.TryParse(args[1], out var result5)) ? result5 : 7), new JsonSerializerOptions
			{
				WriteIndented = true,
				Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
			}));
			Environment.Exit(0);
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uX())
		{
			Environment.Exit(ScreenshotSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ux())
		{
			Environment.Exit(WebcamE2e.Run(args));
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uY())
		{
			Environment.Exit(WebcamSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uy())
		{
			Environment.Exit(HighlightWebcamSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uZ())
		{
			Environment.Exit(WebcamPreviewSelftest.Run());
			return;
		}
		if (args.Length >= 2 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uz())
		{
			ApplicationConfiguration.Initialize();
			string text105 = args[1];
			int result6;
			int num206 = ((args.Length >= 3 && int.TryParse(args[2], out result6)) ? Math.Clamp(result6, 2, 60) : 6);
			handler = new DefaultInterpolatedStringHandler(16, 1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VA());
			handler.AppendFormatted(WgcCaptureService.Supported);
			Console.WriteLine(handler.ToStringAndClear());
			if (!WgcCaptureService.Supported)
			{
				return;
			}
			FfmpegProvisioner.FfmpegStatus ffmpegStatus = new FfmpegProvisioner().Probe();
			if (ffmpegStatus.Path == null)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Va());
				return;
			}
			Rectangle rectangle5 = Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080);
			using WgcCaptureService wgcCaptureService = new WgcCaptureService(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VB() + Environment.ProcessId);
			if (!wgcCaptureService.Start(rectangle5.X + rectangle5.Width / 2, rectangle5.Y + rectangle5.Height / 2, 60))
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vb() + wgcCaptureService.LastError);
				return;
			}
			handler = new DefaultInterpolatedStringHandler(15, 3);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VC());
			handler.AppendFormatted(wgcCaptureService.Width);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
			handler.AppendFormatted(wgcCaptureService.Height);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vc());
			handler.AppendFormatted(wgcCaptureService.PipePath);
			Console.WriteLine(handler.ToStringAndClear());
			string? obj22 = HwEncoder.PickHardware(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VD(), ffmpegStatus.Encoders) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd();
			string value78 = HwEncoder.VideoCq(obj22, 28, HwEncoder.Effort.Balanced, live: true);
			string value79 = (obj22.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VE()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VF() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ve());
			string text106 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vf();
			handler = new DefaultInterpolatedStringHandler(59, 2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VG());
			handler.AppendFormatted(wgcCaptureService.Width);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
			handler.AppendFormatted(wgcCaptureService.Height);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vg());
			string text107 = handler.ToStringAndClear();
			handler = new DefaultInterpolatedStringHandler(34, 3);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VH());
			handler.AppendFormatted(wgcCaptureService.PipePath);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vh());
			handler.AppendFormatted(value79);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
			handler.AppendFormatted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VI());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vi());
			string text108 = handler.ToStringAndClear();
			handler = new DefaultInterpolatedStringHandler(25, 3);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VJ());
			handler.AppendFormatted(value78);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vj());
			handler.AppendFormatted(num206);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VK());
			handler.AppendFormatted(text105);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
			string text109 = text106 + text107 + text108 + handler.ToStringAndClear();
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VL() + text109);
			int result7 = FfmpegRunner.RunAsync(ffmpegStatus.Path, text109, (num206 + 25) * 1000).GetAwaiter().GetResult();
			handler = new DefaultInterpolatedStringHandler(28, 3);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vl());
			handler.AppendFormatted(result7);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VM());
			handler.AppendFormatted(File.Exists(text105) ? (new FileInfo(text105).Length / 1024 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VN()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vm());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vn());
			handler.AppendFormatted(wgcCaptureService.LastError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
			Console.WriteLine(handler.ToStringAndClear());
			return;
		}
		string dir;
		string ff;
		Rectangle mon;
		Rectangle card;
		if (args.Length >= 2 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VO())
		{
			ApplicationConfiguration.Initialize();
			LogService.DivertToSelftestFile = true;
			dir = args[1];
			Directory.CreateDirectory(dir);
			ff = new FfmpegProvisioner().Probe().Path;
			if (ff == null)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Va());
				return;
			}
			SaveToastWindow.TestForcePlain = args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vo());
			mon = Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080);
			using SaveToastWindow saveToastWindow = new SaveToastWindow();
			_ = saveToastWindow.Handle;
			handler = new DefaultInterpolatedStringHandler(25, 2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VP());
			handler.AppendFormatted(SaveToastWindow.TestForcePlain ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VQ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vp());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vq());
			handler.AppendFormatted(saveToastWindow.HiddenFromCapture);
			Console.WriteLine(handler.ToStringAndClear());
			saveToastWindow.Show(mon, SaveToastWindow.ToastState.Saving, 0.47, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UV(), 2f);
			card = saveToastWindow.Bounds;
			nint num207 = ScreenshotService.MonitorAt(mon.X + mon.Width / 2, mon.Y + mon.Height / 2);
			(string, string)[] obj23 = new(string, string)[2]
			{
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vr()),
				default((string, string))
			};
			string item39 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VS();
			handler = new DefaultInterpolatedStringHandler(58, 1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vs());
			handler.AppendFormatted((ulong)num207);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VT());
			obj23[1] = (item39, handler.ToStringAndClear());
			List<(string, string, string, string)> list39 = new List<(string, string, string, string)>();
			(string, string)[] array2 = obj23;
			for (k = 0; k < array2.Length; k++)
			{
				var (text110, value80) = array2[k];
				saveToastWindow.SetCaptureHidden(on: true);
				Application.DoEvents();
				Thread.Sleep(500);
				string item40 = Grab(text110, value80, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vt());
				saveToastWindow.SetCaptureHidden(on: false);
				Application.DoEvents();
				Thread.Sleep(500);
				string item41 = Grab(text110, value80, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VU());
				saveToastWindow.HideNow();
				Application.DoEvents();
				Thread.Sleep(500);
				string item42 = Grab(text110, value80, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vu());
				saveToastWindow.Show(mon, SaveToastWindow.ToastState.Saving, 0.47, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UV(), 2f);
				list39.Add((text110, item40, item41, item42));
			}
			saveToastWindow.HideNow();
			bool flag61 = true;
			foreach (var (text111, text112, text113, text114) in list39)
			{
				if (text112.Length == 0 || text113.Length == 0 || text114.Length == 0)
				{
					Console.WriteLine(text111 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VV());
					flag61 = false;
					continue;
				}
				(double Diff, double Luma) tuple93 = Compare(text113, text114);
				double item43 = tuple93.Diff;
				double item44 = tuple93.Luma;
				double item45 = Compare(text112, text114).Diff;
				bool flag62 = item43 > 12.0 && item45 < 6.0;
				flag61 = flag61 && flag62;
				handler = new DefaultInterpolatedStringHandler(53, 5);
				handler.AppendFormatted(text111);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vv());
				handler.AppendFormatted(card);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VW());
				handler.AppendFormatted(item43, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vw());
				handler.AppendFormatted(item45, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VX());
				handler.AppendFormatted(item44, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
				Console.WriteLine(handler.ToStringAndClear() + (flag62 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY()) + ((item44 < 20.0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VZ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
			}
			Console.WriteLine(flag61 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vz());
			Environment.ExitCode = ((!flag61) ? 1 : 0);
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.va())
		{
			(bool Ok, List<string> Lines) tuple94 = AmdOdn.SelfTest();
			var (flag63, _) = tuple94;
			foreach (string item98 in tuple94.Lines)
			{
				Console.WriteLine(item98);
			}
			Environment.ExitCode = ((!flag63) ? 1 : 0);
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vB())
		{
			Console.WriteLine(GpuBenchmark.ScoreMpxPerSec(TimeSpan.FromSeconds((args.Length >= 2 && int.TryParse(args[1], out var result8)) ? Math.Clamp(result8, 1, 60) : 8)).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb(), CultureInfo.InvariantCulture));
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vC())
		{
			bool flag64 = args.Length >= 3 && args[2] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vc();
			int result9;
			int num208 = ((args.Length >= 2 && int.TryParse(args[1], out result9)) ? Math.Clamp(result9, 1, flag64 ? 120 : 60) : 8);
			GpuBenchmark.ClaimCpuForSubmission();
			double num209;
			string text115;
			if (flag64)
			{
				(num209, text115) = GpuBenchmark.ScoreAndHashLightCovered(TimeSpan.FromSeconds(num208));
			}
			else if (args.Length >= 3 && args[2] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vD())
			{
				(num209, text115) = GpuBenchmark.ScoreAndHashBurst(TimeSpan.FromSeconds(num208));
			}
			else if (args.Length < 3 || !(args[2] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SI()))
			{
				(num209, text115) = GpuBenchmark.ScoreAndHash(TimeSpan.FromSeconds(num208));
			}
			else
			{
				(num209, text115) = GpuBenchmark.ScoreAndHashLight(TimeSpan.FromSeconds(num208));
			}
			if (flag64 && GpuBenchmark.LastLightCoverageUnavailable.Length > 0)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vd() + GpuBenchmark.LastLightCoverageUnavailable.Replace('\r', ' ').Replace('\n', ' '));
				return;
			}
			LightWorkTrace lightWorkTrace = (flag64 ? GpuBenchmark.LastLightWorkTrace : null);
			Console.WriteLine(num209.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb(), CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PZ() + text115 + (((object)lightWorkTrace == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PZ() + JsonSerializer.Serialize(lightWorkTrace))));
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vE())
		{
			(bool Ok, string Why) tuple100 = GpuIdentityWatch.AdlReadyProbe((args.Length >= 2) ? args[1] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			var (flag65, _) = tuple100;
			Console.WriteLine(tuple100.Why);
			Environment.Exit((!flag65) ? 1 : 0);
			return;
		}
		if (args.Length >= 2 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ve())
		{
			try
			{
				Console.OutputEncoding = Encoding.UTF8;
			}
			catch
			{
			}
			string text116 = ((args.Length >= 3) ? args[2] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			byte[] array3;
			try
			{
				array3 = File.ReadAllBytes(args[1]);
			}
			catch (Exception ex)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vF() + ex.Message);
				Environment.Exit(2);
				return;
			}
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vf());
			handler = new DefaultInterpolatedStringHandler(21, 2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vG());
			handler.AppendFormatted(args[1]);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vg());
			handler.AppendFormatted(array3.Length);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vH());
			Console.WriteLine(handler.ToStringAndClear());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vh() + AppInfo.Version + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vI() + ((text116 != null && text116.Length > 0) ? text116 : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vi()));
			string evidence;
			(int, TuneRecipeService.Values)? tuple102 = TuneRecipeService.ParseForTest(array3, text116, out evidence);
			string text117 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vJ();
			string text118;
			if (tuple102.HasValue)
			{
				handler = new DefaultInterpolatedStringHandler(3, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vj());
				handler.AppendFormatted(tuple102.Value.Item1);
				text118 = handler.ToStringAndClear();
			}
			else
			{
				text118 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vK() + evidence;
			}
			Console.WriteLine(text117 + text118);
			if (!tuple102.HasValue)
			{
				Environment.Exit(3);
				return;
			}
			TuneRecipeService.Values item46 = tuple102.GetValueOrDefault().Item2;
			EngineTuningFactory.From(item46);
			handler = new DefaultInterpolatedStringHandler(55, 5);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vk());
			handler.AppendFormatted(item46.EngineV2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vl());
			handler.AppendFormatted(item46.TuneEnabled ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vM());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vm());
			handler.AppendFormatted(item46.MaxLevel);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vN());
			handler.AppendFormatted(item46.HardCapKhz / 1000);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vn());
			handler.AppendFormatted(item46.Source);
			Console.WriteLine(handler.ToStringAndClear());
			handler = new DefaultInterpolatedStringHandler(33, 3);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vO());
			handler.AppendFormatted(item46.TuneEnabled ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vP() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vo());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vp());
			handler.AppendFormatted(item46.MemOcEnabled ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vP() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vQ());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vm());
			handler.AppendFormatted(item46.MaxLevel);
			Console.WriteLine(handler.ToStringAndClear());
			string notice = item46.Notice;
			if (notice != null && notice.Length > 0)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vq() + notice);
			}
			Environment.Exit(0);
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vR())
		{
			AppConfig appConfig = AppConfig.Load();
			try
			{
				Console.OutputEncoding = Encoding.UTF8;
			}
			catch
			{
			}
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vr());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vh() + AppInfo.Version);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vS() + appConfig.EffectiveAccountApiUrl);
			(string, string)? tuple103 = LogAlertService.AccountIdentity();
			if (!tuple103.HasValue)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vs());
				Environment.Exit(2);
				return;
			}
			handler = new DefaultInterpolatedStringHandler(25, 2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vT());
			handler.AppendFormatted(tuple103.Value.Item1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vt());
			string item47 = tuple103.Value.Item2;
			string value81;
			if (item47 == null || item47.Length <= 0)
			{
				value81 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vm();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vU());
				defaultInterpolatedStringHandler.AppendFormatted(item47.Length);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vu());
				value81 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			handler.AppendFormatted(value81);
			Console.WriteLine(handler.ToStringAndClear());
			string primarySignature = GpuInfo.PrimarySignature;
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vV() + primarySignature);
			ApiResult<TuneRecipeResponse> result10 = new AccountApiClient(appConfig.EffectiveAccountApiUrl).TuneRecipeAsync(new TuneRecipeRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vv(), tuple103.Value.Item1, tuple103.Value.Item2, AppInfo.Version, primarySignature, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())).GetAwaiter().GetResult();
			string text119 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vW();
			string text120 = ((result10 != null && result10.TransportOk) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vw());
			string text121;
			if (result10 == null || result10.TransportOk)
			{
				text121 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			else
			{
				handler = new DefaultInterpolatedStringHandler(15, 2);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vx());
				handler.AppendFormatted(result10.FailKind);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nM());
				handler.AppendFormatted(result10.FailDetail);
				text121 = handler.ToStringAndClear();
			}
			Console.WriteLine(text119 + text120 + text121);
			if (result10 == null || !result10.TransportOk)
			{
				Environment.Exit(3);
				return;
			}
			if (result10.Data == null)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vY());
				Environment.Exit(4);
				return;
			}
			handler = new DefaultInterpolatedStringHandler(37, 4);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vy());
			handler.AppendFormatted(result10.Data.Ok);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vZ());
			handler.AppendFormatted(result10.Data.Status);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vz());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WA());
			string recipeB = result10.Data.RecipeB64;
			string value82;
			if (recipeB == null || recipeB.Length <= 0)
			{
				value82 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vm();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(6, 1);
				defaultInterpolatedStringHandler2.AppendFormatted(recipeB.Length);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wa());
				value82 = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			handler.AppendFormatted(value82);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WB());
			string sigB4 = result10.Data.SigB64;
			string value83;
			if (sigB4 == null || sigB4.Length <= 0)
			{
				value83 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vm();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(6, 1);
				defaultInterpolatedStringHandler3.AppendFormatted(sigB4.Length);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wa());
				value83 = defaultInterpolatedStringHandler3.ToStringAndClear();
			}
			handler.AppendFormatted(value83);
			Console.WriteLine(handler.ToStringAndClear());
			string recipeB2 = result10.Data.RecipeB64;
			if (recipeB2 == null || recipeB2.Length <= 0)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wb());
				Environment.Exit(5);
				return;
			}
			byte[] raw;
			try
			{
				raw = Convert.FromBase64String(recipeB2);
			}
			catch
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WC());
				Environment.Exit(6);
				return;
			}
			string evidence2;
			(int, TuneRecipeService.Values)? tuple104 = TuneRecipeService.ParseForTest(raw, primarySignature, out evidence2);
			string text122 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vJ();
			string text123;
			if (tuple104.HasValue)
			{
				handler = new DefaultInterpolatedStringHandler(3, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vj());
				handler.AppendFormatted(tuple104.Value.Item1);
				text123 = handler.ToStringAndClear();
			}
			else
			{
				text123 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vK() + evidence2;
			}
			Console.WriteLine(text122 + text123);
			if (tuple104.HasValue)
			{
				TuneRecipeService.Values item48 = tuple104.GetValueOrDefault().Item2;
				handler = new DefaultInterpolatedStringHandler(62, 6);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wc());
				handler.AppendFormatted(item48.TuneEnabled ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vM());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vp());
				handler.AppendFormatted(item48.MemOcEnabled ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vM());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vm());
				handler.AppendFormatted(item48.MaxLevel);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WD());
				handler.AppendFormatted(item48.EngineV2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wd());
				handler.AppendFormatted(item48.HardCapKhz / 1000);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.We());
				handler.AppendFormatted(item48.Source);
				Console.WriteLine(handler.ToStringAndClear());
				handler = new DefaultInterpolatedStringHandler(33, 3);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vO());
				handler.AppendFormatted(item48.TuneEnabled ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vP() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vo());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vp());
				handler.AppendFormatted(item48.MemOcEnabled ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vP() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vQ());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vm());
				handler.AppendFormatted(item48.MaxLevel);
				Console.WriteLine(handler.ToStringAndClear());
				string notice2 = item48.Notice;
				if (notice2 != null && notice2.Length > 0)
				{
					Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vq() + notice2);
				}
			}
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WF() + ((!tuple104.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WG() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wf()));
			Environment.Exit((!tuple104.HasValue) ? 7 : 0);
			return;
		}
		if (args.Length >= 2 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wg())
		{
			AppConfig appConfig2 = AppConfig.Load();
			string text124 = ((args.Length >= 3) ? args[2] : appConfig2.EffectiveAccountApiUrl);
			ServerApiClient serverApiClient = new ServerApiClient(text124);
			string deviceUuid = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WH() + Environment.MachineName.ToLowerInvariant();
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vS() + text124);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wh() + ServerRouteService.Describe(ServerRouteService.CurrentFor(new Uri(text124))));
			JsonSerializerOptions options = new JsonSerializerOptions
			{
				WriteIndented = false
			};
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WI() + JsonSerializer.Serialize(new AccountLoginStartRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wi(), args[1], ForceSms: false), options));
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WJ() + JsonSerializer.Serialize(new AccountSignupNameRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wj(), deviceUuid, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WL()), options));
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wl() + JsonSerializer.Serialize(new AccountSignupMethodRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WM(), deviceUuid, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wm()), options));
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WN() + JsonSerializer.Serialize(new AccountSignupPasswordRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wn(), deviceUuid, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WO()), options));
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wo() + JsonSerializer.Serialize(new AccountTokenRefreshRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WP(), deviceUuid, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WK()), options));
			if (args.Length >= 4)
			{
				AccountStateResponse accountStateResponse = JsonSerializer.Deserialize<AccountStateResponse>(File.Exists(args[3]) ? File.ReadAllText(args[3], Encoding.UTF8) : args[3]);
				handler = new DefaultInterpolatedStringHandler(71, 6);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wp());
				handler.AppendFormatted(accountStateResponse?.Ok);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WQ());
				handler.AppendFormatted(accountStateResponse?.NextStep ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wq());
				handler.AppendFormatted((accountStateResponse?.Token ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Length);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WR());
				handler.AppendFormatted(accountStateResponse?.User?.CallName ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wr());
				handler.AppendFormatted(accountStateResponse?.ExpiresAt);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WS());
				handler.AppendFormatted(accountStateResponse?.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
				Console.WriteLine(handler.ToStringAndClear());
			}
			if (args.Any((string a3) => string.Equals(a3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyB(), StringComparison.OrdinalIgnoreCase)))
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ws() + args[1] + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WT());
				ApiResult<AccountLoginStartResponse> result11 = serverApiClient.AccountLoginStartAsync(new AccountLoginStartRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wi(), args[1], ForceSms: false)).GetAwaiter().GetResult();
				handler = new DefaultInterpolatedStringHandler(60, 6);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wt());
				handler.AppendFormatted(result11.TransportOk);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WU());
				handler.AppendFormatted(result11.FailKind);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wu());
				handler.AppendFormatted(result11.Data?.Ok);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WV());
				handler.AppendFormatted(result11.Data?.HasPassword);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wv());
				handler.AppendFormatted(result11.Data?.CodeLen);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WS());
				handler.AppendFormatted(result11.Data?.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
				Console.WriteLine(handler.ToStringAndClear());
			}
			else
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WW());
			}
			ApiResult<AccountStateResponse> result12 = serverApiClient.AccountTokenRefreshAsync(new AccountTokenRefreshRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WP(), deviceUuid, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ww())).GetAwaiter().GetResult();
			handler = new DefaultInterpolatedStringHandler(45, 2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WX());
			handler.AppendFormatted(result12.Data?.Ok);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WS());
			handler.AppendFormatted(result12.Data?.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wx());
			Console.WriteLine(handler.ToStringAndClear());
			DeviceTokenStore.Saved saved = DeviceTokenStore.Load();
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WY() + (((object)saved == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WZ() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wy() + saved.DeviceUuid + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Je() + (saved.CallName ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw()))));
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wz())
		{
			Environment.Exit(AudioSnapshotSelftest.Run());
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wA())
		{
			Environment.Exit(PowerQueueSelftest.Run());
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wa())
		{
			Environment.Exit(PowerPlanSelftest.Run());
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wB())
		{
			Environment.Exit(InstallAclSelftest.Run());
		}
		if (args.Length >= 1 && (args[0] == "--selftest-updates" || args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wb()))
		{
			Environment.Exit(GitHubUpdateSelftest.Run(args.Length >= 2 ? args[1] : null));
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wc())
		{
			Environment.Exit(TrayMenuSelftest.Run());
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wD())
		{
			Environment.Exit(TrayMenuSelftest.Shot(args));
		}
		int lrPass;
		int lrFail;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wd())
		{
			lrPass = 0;
			lrFail = 0;
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wE());
			LrCheck(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.we(), LegacyReset.ShouldReset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wF(), Legacy(paired: false, 0L, acct: false)), want: false);
			LrCheck(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wf(), LegacyReset.ShouldReset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wF(), Legacy(paired: false, 0L, acct: true)), want: false);
			LrCheck(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wG(), LegacyReset.ShouldReset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wg(), Legacy(paired: true, 12345L, acct: true)), want: false);
			LrCheck(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wH(), LegacyReset.ShouldReset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wh(), Legacy(paired: true, 12345L, acct: false)), want: false);
			LrCheck(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wI(), LegacyReset.ShouldReset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wF(), Legacy(paired: false, 0L, acct: true)), want: false);
			LrCheck(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wi(), LegacyReset.ShouldReset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wF(), Legacy(paired: false, 0L, acct: false)), want: false);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wJ());
			LrCheck(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wj(), LegacyReset.ShouldReset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wF(), Legacy(paired: true, 0L, acct: false)), want: true);
			LrCheck(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wK(), LegacyReset.ShouldReset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wF(), Legacy(paired: true, 999L, acct: false)), want: true);
			LrCheck(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wL(), LegacyReset.ShouldReset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wF(), Legacy(paired: true, 0L, acct: false)), want: true);
			LrCheck(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wM(), LegacyReset.ShouldReset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wF(), Legacy(paired: true, 0L, acct: false)), want: true);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wm());
			LrCheck(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wN(), LegacyReset.ShouldReset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wF(), Legacy(paired: true, 0L, acct: false)), want: false);
			LrCheck(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wn(), LegacyReset.ShouldReset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wF(), Legacy(paired: true, 0L, acct: false)), want: true);
			LrCheck(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wo(), LegacyReset.ShouldReset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wP(), Legacy(paired: true, 0L, acct: false)), want: false);
			LrCheck(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wp(), LegacyReset.ShouldReset(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), null, Legacy(paired: true, 0L, acct: false)), want: false);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wQ());
			LrCheck(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wq(), OnyxAppContext.ShouldSignOut(everLoggedIn: false, loggedIn: false), want: false);
			LrCheck(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wR(), OnyxAppContext.ShouldSignOut(everLoggedIn: false, loggedIn: true), want: false);
			LrCheck(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wr(), OnyxAppContext.ShouldSignOut(everLoggedIn: true, loggedIn: true), want: false);
			LrCheck(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wS(), OnyxAppContext.ShouldSignOut(everLoggedIn: true, loggedIn: false), want: true);
			Console.WriteLine(new string('=', 56));
			handler = new DefaultInterpolatedStringHandler(20, 2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ws());
			handler.AppendFormatted(lrPass);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wT());
			handler.AppendFormatted(lrFail);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wt());
			Console.WriteLine(handler.ToStringAndClear());
			Environment.ExitCode = ((lrFail != 0) ? 1 : 0);
			return;
		}
		int p35;
		int f;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wU())
		{
			p35 = 0;
			f = 0;
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wu());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wV(), IsUnhandledCliFlag(Array.Empty<string>()), want: false);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wv(), IsUnhandledCliFlag(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TW() }), want: false);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wW(), IsUnhandledCliFlag(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ww() }), want: false);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wX(), IsUnhandledCliFlag(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wx() }), want: false);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wY(), IsUnhandledCliFlag(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wy() }), want: false);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wZ(), IsUnhandledCliFlag(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wz() }), want: false);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XA());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xa(), IsUnhandledCliFlag(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XB() }), want: true);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xb(), IsUnhandledCliFlag(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XC() }), want: true);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xc(), IsUnhandledCliFlag(new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XB(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TW()
			}), want: true);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XD());
			handler = new DefaultInterpolatedStringHandler(20, 2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ws());
			handler.AppendFormatted(p35);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wT());
			handler.AppendFormatted(f);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wt());
			Console.WriteLine(handler.ToStringAndClear());
			Environment.Exit((f != 0) ? 1 : 0);
		}
		int ePass;
		int eFail;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xd())
		{
			ePass = 0;
			eFail = 0;
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XE());
			EC(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xe(), ServerEndpointService.ShouldAdvanceOnTransport(ApiFailKind.Dns, searchExhausted: true, isCurrentHost: true));
			EC(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XF(), !ServerEndpointService.ShouldAdvanceOnTransport(ApiFailKind.Timeout, searchExhausted: true, isCurrentHost: true));
			EC(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xf(), !ServerEndpointService.ShouldAdvanceOnTransport(ApiFailKind.NotConfigured, searchExhausted: true, isCurrentHost: true));
			EC(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XG(), !ServerEndpointService.ShouldAdvanceOnTransport(ApiFailKind.Dns, searchExhausted: false, isCurrentHost: true));
			EC(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xg(), !ServerEndpointService.ShouldAdvanceOnTransport(ApiFailKind.Dns, searchExhausted: true, isCurrentHost: false));
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XH());
			EC(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xh(), !ServerEndpointService.ShouldAdvanceOnNotOurs(1));
			EC(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XI(), !ServerEndpointService.ShouldAdvanceOnNotOurs(2));
			EC(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xi(), ServerEndpointService.ShouldAdvanceOnNotOurs(3));
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XJ());
			ServerEndpointService.SeedLegForTest(ApiRole.Account, new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xj(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XK()
			}, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			EC(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xk(), Host(ApiRole.Account) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XL());
			ServerEndpointService.NoteNotOurServer(ApiRole.Account, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XL());
			ServerEndpointService.NoteNotOurServer(ApiRole.Account, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XL());
			EC(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xl(), Host(ApiRole.Account) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XL());
			ServerEndpointService.NoteNotOurServer(ApiRole.Account, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XL());
			EC(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XM(), Host(ApiRole.Account) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xm());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XN());
			ServerEndpointService.NoteNotOurServer(ApiRole.Account, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XL());
			ServerEndpointService.NoteNotOurServer(ApiRole.Account, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XL());
			ServerEndpointService.NoteNotOurServer(ApiRole.Account, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XL());
			EC(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xn(), Host(ApiRole.Account) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xm());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XO());
			ServerEndpointService.SeedLegForTest(ApiRole.Agent, new string[3]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xj(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XK(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xo()
			}, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			ServerEndpointService.SeedLegForTest(ApiRole.Account, new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xj(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XK()
			}, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			for (int num210 = 0; num210 < 3; num210++)
			{
				ServerEndpointService.NoteNotOurServer(ApiRole.Agent, Host(ApiRole.Agent));
			}
			EC(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XP(), Host(ApiRole.Agent) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xm());
			EC(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xp(), Host(ApiRole.Account) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XL());
			for (int num211 = 0; num211 < 3; num211++)
			{
				ServerEndpointService.NoteNotOurServer(ApiRole.Agent, Host(ApiRole.Agent));
			}
			EC(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XQ(), Host(ApiRole.Agent) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xq());
			for (int num212 = 0; num212 < 3; num212++)
			{
				ServerEndpointService.NoteNotOurServer(ApiRole.Agent, Host(ApiRole.Agent));
			}
			EC(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XR(), Host(ApiRole.Agent) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XL());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xr());
			ServerEndpointService.SeedLegForTest(ApiRole.Account, new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xj() }, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			for (int num213 = 0; num213 < 6; num213++)
			{
				ServerEndpointService.NoteNotOurServer(ApiRole.Account, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XL());
			}
			EC(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XS(), Host(ApiRole.Account) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XL());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xs());
			ServerEndpointService.SeedLegForTest(ApiRole.Account, new string[3]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xj(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XK(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xo()
			}, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xo());
			for (int num214 = 0; num214 < 3; num214++)
			{
				ServerEndpointService.NoteNotOurServer(ApiRole.Account, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XL());
			}
			EC(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XT(), Host(ApiRole.Account) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xq());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XD());
			handler = new DefaultInterpolatedStringHandler(32, 2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xt());
			handler.AppendFormatted(ePass);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wT());
			handler.AppendFormatted(eFail);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wt());
			Console.WriteLine(handler.ToStringAndClear());
			Environment.Exit((eFail != 0) ? 1 : 0);
		}
		int pass2;
		int fail;
		string why19;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XU())
		{
			pass2 = 0;
			fail = 0;
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xu());
			ApiResult<AccountHeartbeatResponse> res = ApiResult<AccountHeartbeatResponse>.Fail(ApiFailKind.Dns);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XV(), AccountSyncService.Decide(res).Decision, AccountSyncService.BeatDecision.Skip);
			ApiResult<AccountHeartbeatResponse> res2 = ApiResult<AccountHeartbeatResponse>.Success(new AccountHeartbeatResponse
			{
				Ok = false,
				Error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xv()
			});
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XW(), AccountSyncService.Decide(res2).Decision, AccountSyncService.BeatDecision.Skip);
			ApiResult<AccountHeartbeatResponse> res3 = ApiResult<AccountHeartbeatResponse>.Success(new AccountHeartbeatResponse
			{
				Ok = false,
				Error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tP()
			});
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xw(), AccountSyncService.Decide(res3).Decision, AccountSyncService.BeatDecision.AuthLost);
			AccountSyncService.BeatOutcome beatOutcome = AccountSyncService.Decide(ApiResult<AccountHeartbeatResponse>.Success(new AccountHeartbeatResponse
			{
				Ok = true
			}));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XX(), beatOutcome.Decision, AccountSyncService.BeatDecision.Apply);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.XZ());
			DateTime dateTime = new DateTime(2026, 8, 17, 12, 0, 0, DateTimeKind.Utc);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Xz(), LegState.EffectiveService(null, null, dateTime), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xA(), LegState.EffectiveService(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xa(), dateTime, dateTime), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xB(), LegState.EffectiveService(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd(), dateTime.AddDays(-1.0), dateTime), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xb(), LegState.EffectiveService(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd(), dateTime.AddDays(-15.0), dateTime), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xC(), LegState.EffectiveService(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd(), dateTime.AddDays(2.0), dateTime), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xc(), LegState.EffectiveService(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv(), null, dateTime), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xD());
			ApiBreaker apiBreaker = new ApiBreaker(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xd());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xE(), apiBreaker.Step, 0);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xe(), apiBreaker.Allow(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xF()), true);
			for (int num215 = 0; num215 < 3; num215++)
			{
				apiBreaker.NoteFailure();
			}
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xf(), apiBreaker.Step, 1);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xG(), apiBreaker.Allow(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xF()), true);
			for (int num216 = 0; num216 < 6; num216++)
			{
				apiBreaker.NoteFailure();
			}
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xg(), apiBreaker.Step, 3);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xH(), apiBreaker.Allow(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xF()), false);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xh(), apiBreaker.Allow(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xI()), true);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xi(), apiBreaker.Allow(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xJ()), true);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xj(), apiBreaker.Allow(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xK()), true);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xk(), apiBreaker.Allow(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wi()), true);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xL(), apiBreaker.Allow(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xl()), true);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xM(), apiBreaker.Allow(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xm()), true);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xN(), apiBreaker.Allow(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xm()), false);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xn(), apiBreaker.IntervalHintMs(300000), 900000);
			apiBreaker.Rearm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xd());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xO(), apiBreaker.Step, 0);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xo(), apiBreaker.Allow(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xm()), true);
			apiBreaker.NoteFailure();
			apiBreaker.NoteFailure();
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xP(), apiBreaker.IntervalHintMs(300000), 30000);
			apiBreaker.NoteSuccess();
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xp(), apiBreaker.IntervalHintMs(300000), 300000);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xQ());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xq(), AppConfig.IsUsableEndpoint(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), out string normalized, out why19), false);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xR(), AppConfig.IsUsableEndpoint(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xr(), out why19, out normalized), false);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xS(), AppConfig.IsUsableEndpoint(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xs(), out normalized, out why19), false);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xT(), AppConfig.IsUsableEndpoint(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xt(), out why19, out normalized), false);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xU(), AppConfig.IsUsableEndpoint(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xu(), out normalized, out why19), true);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xV());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xv(), GitHubUpdates.IsNetworkError(new ObjectDisposedException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xW())), true);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xw(), GitHubUpdates.IsNetworkError(new TaskCanceledException()), true);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xX(), GitHubUpdates.IsNetworkError(new HttpRequestException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xx())), true);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xY(), GitHubUpdates.IsNetworkError(new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xy())), false);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xZ(), GitHubUpdates.IsNetworkError(new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xz())), true);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.YA());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ya(), AccountSyncService.BaseFromServer(null), 300000);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.YB(), AccountSyncService.BaseFromServer(0), 300000);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Yb(), AccountSyncService.BaseFromServer(-5), 300000);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.YC(), AccountSyncService.BaseFromServer(60), 60000);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Yc(), AccountSyncService.BaseFromServer(60) < 180000, true);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.YD(), AccountSyncService.BaseFromServer(3), 3000);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Yd(), AccountSyncService.BaseFromServer(1), 2000);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.YE(), AccountSyncService.BaseFromServer(100000), 900000);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ye());
			using JsonDocument jsonDocument = JsonDocument.Parse(JsonSerializer.Serialize(new ReplayInitRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Yi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.YJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Yj(), 123L)));
			string text125 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.YL();
			JsonElement value84 = jsonDocument.RootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Yl());
			Check(text125, value84.GetString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.YK());
			string text126 = JsonSerializer.Serialize(new ReplayInitRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Yi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.YJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Yj(), 123L));
			Console.WriteLine(new string('=', 56));
			handler = new DefaultInterpolatedStringHandler(20, 2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ws());
			handler.AppendFormatted(pass2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wT());
			handler.AppendFormatted(fail);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wt());
			Console.WriteLine(handler.ToStringAndClear());
			Environment.ExitCode = ((fail != 0) ? 1 : 0);
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Yo())
		{
			ServerEndpointService.Initialize(AppConfig.Load());
			string text127 = ServerEndpointService.CurrentUrl(ApiRole.Account);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vS() + text127);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.YP() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), ServerEndpointService.Endpoints(ApiRole.Account).Select(ServerEndpointService.HostOf)));
			if (Uri.TryCreate(text127, UriKind.Absolute, out Uri result13))
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wh() + ServerRouteService.Describe(ServerRouteService.CurrentFor(result13)));
			}
			DeviceTokenStore.Saved saved2 = DeviceTokenStore.Load();
			if ((object)saved2 == null || !saved2.Complete)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Yp());
				Environment.ExitCode = 2;
				return;
			}
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.YQ() + saved2.DeviceUuid + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Je() + (saved2.CallName ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw()));
			ApiResult<AccountHeartbeatResponse> result14 = new AccountApiClient(text127).AccountHeartbeatAsync(new HeartbeatRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xm(), saved2.DeviceUuid, saved2.Token, AppInfo.Version)).GetAwaiter().GetResult();
			handler = new DefaultInterpolatedStringHandler(38, 4);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Yq());
			handler.AppendFormatted(result14.TransportOk);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WU());
			handler.AppendFormatted(result14.FailKind);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wu());
			handler.AppendFormatted(result14.Data?.Ok);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WS());
			handler.AppendFormatted(result14.Data?.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
			Console.WriteLine(handler.ToStringAndClear());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Yu() + (result14.Data?.TelegramService ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.YV()));
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Yv() + (result14.Data?.TokenExpiresInDays?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw()));
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.YW() + (result14.Data?.NextPollSeconds?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw()));
			AccountSyncService.BeatOutcome o = AccountSyncService.Decide(result14);
			handler = new DefaultInterpolatedStringHandler(15, 2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Yw());
			handler.AppendFormatted(AccountSyncService.DescribeDecision(o));
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.YX());
			handler.AppendFormatted(o.Why);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
			Console.WriteLine(handler.ToStringAndClear());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Yx());
			Environment.ExitCode = ((o.Decision != AccountSyncService.BeatDecision.Apply) ? 1 : 0);
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.YY())
		{
			Environment.Exit(UiLangSelftest.Run());
		}
		int pass3;
		int fail2;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.YZ())
		{
			pass3 = 0;
			fail2 = 0;
			FakeAccountApi fakeAccountApi = new FakeAccountApi();
			List<DeviceTokenStore.Saved> sealed_ = new List<DeviceTokenStore.Saved>();
			AccountLoginFlow accountLoginFlow = new AccountLoginFlow(fakeAccountApi, () => new AccountLoginFlow.DeviceIdentity(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyc()), delegate(DeviceTokenStore.Saved rec)
			{
				sealed_.Add(rec);
				return true;
			});
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Yz());
			AccountLoginFlow.View result15 = accountLoginFlow.HandleAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ya(), null, null).GetAwaiter().GetResult();
			Check2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yB(), result15.ViewName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yA());
			Check2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yb(), result15.Error.Length > 0, true);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yC());
			fakeAccountApi.HasPassword = false;
			result15 = accountLoginFlow.HandleAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yc(), null, null).GetAwaiter().GetResult();
			Check2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yD(), result15.ViewName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yd());
			Check2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yE(), result15.Phone, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ye());
			Check2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yF(), result15.CodeLen, 5);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yf());
			fakeAccountApi.HasPassword = true;
			fakeAccountApi.StartCalls = 0;
			Check2(got: accountLoginFlow.HandleAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yc(), null, null).GetAwaiter().GetResult()
				.ViewName, name: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yD(), want: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yG());
			Check2(got: accountLoginFlow.HandleAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wm(), null, null).GetAwaiter().GetResult()
				.ViewName, name: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yg(), want: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wm());
			Check2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yH(), fakeAccountApi.StartCalls, 1);
			Check2(got: accountLoginFlow.HandleAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yh(), null, null).GetAwaiter().GetResult()
				.ViewName, name: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yI(), want: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yd());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yi());
			fakeAccountApi.NextStep = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw();
			Check2(got: accountLoginFlow.HandleAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yJ(), null, null).GetAwaiter().GetResult()
				.ViewName, name: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yj(), want: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw());
			fakeAccountApi.NextStep = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yK();
			Check2(got: accountLoginFlow.HandleAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw(), null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WL()).GetAwaiter().GetResult()
				.ViewName, name: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yk(), want: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yK());
			fakeAccountApi.NextStep = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wm();
			Check2(got: accountLoginFlow.HandleAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wm(), null, null).GetAwaiter().GetResult()
				.ViewName, name: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yL(), want: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yl());
			fakeAccountApi.NextStep = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yM();
			result15 = accountLoginFlow.HandleAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yl(), null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WO()).GetAwaiter().GetResult();
			Check2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ym(), result15.ViewName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yM());
			Check2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yN(), result15.CallName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wk());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yn());
			fakeAccountApi.FailWith = null;
			fakeAccountApi.NoRoute = false;
			fakeAccountApi.HasPassword = false;
			fakeAccountApi.ThrottleRetryAfter = 42;
			fakeAccountApi.StartCalls = 0;
			result15 = accountLoginFlow.HandleAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yc(), null, null).GetAwaiter().GetResult();
			Check2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yO(), result15.ViewName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yd());
			Check2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yo(), result15.ResendIn, 42);
			Check2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yP(), fakeAccountApi.StartCalls, 1);
			Check2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yp(), result15.Error.Length > 0, true);
			fakeAccountApi.ThrottleRetryAfter = 0;
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yQ());
			fakeAccountApi.FailWith = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yq();
			Check2(got: accountLoginFlow.HandleAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yJ(), null, null).GetAwaiter().GetResult()
				.ViewName, name: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yD(), want: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yR());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yr());
			fakeAccountApi.FailWith = null;
			fakeAccountApi.NoRoute = true;
			result15 = accountLoginFlow.HandleAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yJ(), null, null).GetAwaiter().GetResult();
			Check2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yD(), result15.ViewName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yd());
			Check2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yS(), result15.Error.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ys()), true);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yT());
			fakeAccountApi.NoRoute = false;
			fakeAccountApi.FailWith = null;
			fakeAccountApi.HasPassword = false;
			AccountLoginFlow accountLoginFlow2 = new AccountLoginFlow(fakeAccountApi, () => new AccountLoginFlow.DeviceIdentity(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyc()), delegate(DeviceTokenStore.Saved rec)
			{
				sealed_.Add(rec);
				return true;
			});
			sealed_.Clear();
			fakeAccountApi.NextStep = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw();
			accountLoginFlow2.HandleAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yc(), null, null).GetAwaiter().GetResult();
			accountLoginFlow2.HandleAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yJ(), null, null).GetAwaiter().GetResult();
			string name167 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yt();
			int num217;
			if (sealed_.Count > 0)
			{
				List<DeviceTokenStore.Saved> list40 = sealed_;
				num217 = ((!list40[list40.Count - 1].Complete) ? 1 : 0);
			}
			else
			{
				num217 = 0;
			}
			Check2(name167, (byte)num217 != 0, true);
			fakeAccountApi.NextStep = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yM();
			accountLoginFlow2.HandleAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw(), null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yU()).GetAwaiter().GetResult();
			string name168 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yu();
			List<DeviceTokenStore.Saved> list41 = sealed_;
			Check2(name168, list41[list41.Count - 1].Complete, true);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yV());
			AccountLoginFlow accountLoginFlow3 = new AccountLoginFlow(fakeAccountApi, () => new AccountLoginFlow.DeviceIdentity(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyc()), delegate(DeviceTokenStore.Saved rec)
			{
				sealed_.Add(rec);
				return true;
			});
			fakeAccountApi.HasPassword = false;
			fakeAccountApi.TimeoutStartOnce = true;
			fakeAccountApi.StartCalls = 0;
			result15 = accountLoginFlow3.HandleAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yc(), null, null).GetAwaiter().GetResult();
			Check2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yv(), result15.ViewName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yd());
			Check2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yW(), fakeAccountApi.StartCalls, 2);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yw());
			AccountLoginFlow accountLoginFlow4 = new AccountLoginFlow(fakeAccountApi, () => new AccountLoginFlow.DeviceIdentity(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyc()), delegate(DeviceTokenStore.Saved rec)
			{
				sealed_.Add(rec);
				return true;
			});
			fakeAccountApi.HasPassword = false;
			fakeAccountApi.TimeoutStartAlways = true;
			fakeAccountApi.StartCalls = 0;
			result15 = accountLoginFlow4.HandleAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yc(), null, null).GetAwaiter().GetResult();
			Check2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yX(), result15.ViewName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yd());
			Check2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yx(), result15.Uncertain, true);
			Check2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yY(), fakeAccountApi.StartCalls, 2);
			Check2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yy(), result15.ResendIn > 0, true);
			fakeAccountApi.TimeoutStartAlways = false;
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yZ());
			AccountLoginFlow accountLoginFlow5 = new AccountLoginFlow(fakeAccountApi, () => new AccountLoginFlow.DeviceIdentity(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ji(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyc()), delegate(DeviceTokenStore.Saved rec)
			{
				sealed_.Add(rec);
				return true;
			});
			fakeAccountApi.NoRoute = false;
			fakeAccountApi.FailWith = null;
			fakeAccountApi.HasPassword = false;
			fakeAccountApi.StartCalls = 0;
			sealed_.Clear();
			fakeAccountApi.NextStep = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yz();
			accountLoginFlow5.HandleAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yc(), null, null).GetAwaiter().GetResult();
			Check2(got: accountLoginFlow5.HandleAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yJ(), null, null).GetAwaiter().GetResult()
				.ViewName, name: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZA(), want: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uc());
			string name169 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Za();
			int num218;
			if (sealed_.Count > 0)
			{
				List<DeviceTokenStore.Saved> list42 = sealed_;
				num218 = ((!list42[list42.Count - 1].Complete) ? 1 : 0);
			}
			else
			{
				num218 = 0;
			}
			Check2(name169, (byte)num218 != 0, true);
			Check2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZB(), fakeAccountApi.LastVerify?.Steps ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yz());
			fakeAccountApi.FailWith = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZC();
			fakeAccountApi.FailMessage = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zc();
			result15 = accountLoginFlow5.HandleAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZD(), null, null).GetAwaiter().GetResult();
			Check2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zd(), result15.ViewName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uc());
			Check2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZE(), result15.Error, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zc());
			fakeAccountApi.FailWith = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kg();
			fakeAccountApi.FailMessage = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zf();
			result15 = accountLoginFlow5.HandleAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZD(), null, null).GetAwaiter().GetResult();
			string name170 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZG();
			handler = new DefaultInterpolatedStringHandler(1, 2);
			handler.AppendFormatted(result15.ViewName);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			handler.AppendFormatted(result15.Error.Length > 0);
			Check2(name170, handler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zg());
			fakeAccountApi.FailWith = null;
			fakeAccountApi.NoRoute = true;
			result15 = accountLoginFlow5.HandleAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZH(), null, null).GetAwaiter().GetResult();
			string name171 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zh();
			handler = new DefaultInterpolatedStringHandler(1, 2);
			handler.AppendFormatted(result15.ViewName);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			handler.AppendFormatted(result15.Error.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ys()));
			Check2(name171, handler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zg());
			fakeAccountApi.NoRoute = false;
			fakeAccountApi.FailWith = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZI();
			fakeAccountApi.FailMessage = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zi();
			result15 = accountLoginFlow5.HandleAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZH(), null, null).GetAwaiter().GetResult();
			Check2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZJ(), result15.ViewName + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + result15.Error, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zj());
			fakeAccountApi.FailWith = null;
			fakeAccountApi.FailMessage = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZK();
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zk());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zo());
			fakeAccountApi.HasPassword = true;
			fakeAccountApi.NextStep = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yM();
			accountLoginFlow5.HandleAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yc(), null, null).GetAwaiter().GetResult();
			accountLoginFlow5.HandleAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wm(), null, null).GetAwaiter().GetResult();
			accountLoginFlow5.HandleAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WO(), null, null).GetAwaiter().GetResult();
			Check2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZP(), fakeAccountApi.LastPassword?.Steps ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yz());
			fakeAccountApi.HasPassword = false;
			fakeAccountApi.NextStep = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zp();
			result15 = accountLoginFlow5.HandleAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yJ(), null, null).GetAwaiter().GetResult();
			Check2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZQ(), result15.ViewName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yM());
			string name173 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zq();
			List<DeviceTokenStore.Saved> list44 = sealed_;
			Check2(name173, list44[list44.Count - 1].Complete, true);
			fakeAccountApi.NextStep = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yM();
			Console.WriteLine(new string('=', 56));
			handler = new DefaultInterpolatedStringHandler(20, 2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ws());
			handler.AppendFormatted(pass3);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wT());
			handler.AppendFormatted(fail2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wt());
			Console.WriteLine(handler.ToStringAndClear());
			Environment.ExitCode = ((fail2 != 0) ? 1 : 0);
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZR())
		{
			ServerEndpointService.Initialize(AppConfig.Load());
			Uri result16;
			Uri uri = ((args.Length >= 2 && Uri.TryCreate(args[1], UriKind.Absolute, out result16)) ? result16 : null);
			(ApiRole, string)[] array4 = (((object)uri != null) ? new(ApiRole, string)[1] { (ApiRole.None, uri.AbsoluteUri) } : new(ApiRole, string)[2]
			{
				(ApiRole.Agent, ServerEndpointService.CurrentUrl(ApiRole.Agent)),
				(ApiRole.Account, ServerEndpointService.CurrentUrl(ApiRole.Account))
			});
			for (k = 0; k < array4.Length; k++)
			{
				(ApiRole, string) tuple105 = array4[k];
				var (apiRole, _) = tuple105;
				if (!Uri.TryCreate(tuple105.Item2, UriKind.Absolute, out Uri result17))
				{
					continue;
				}
				Console.WriteLine(new string('=', 72));
				handler = new DefaultInterpolatedStringHandler(11, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zr());
				handler.AppendFormatted(apiRole);
				Console.WriteLine(handler.ToStringAndClear());
				handler = new DefaultInterpolatedStringHandler(11, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vS());
				handler.AppendFormatted(result17);
				Console.WriteLine(handler.ToStringAndClear());
				if (apiRole != 0)
				{
					Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.YP() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), ServerEndpointService.Endpoints(apiRole).Select(ServerEndpointService.HostOf)));
				}
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZS() + ServerRouteService.Describe(ServerRouteService.CurrentFor(result17)));
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zs());
				foreach (ServerRouteService.ProbeResult item99 in ServerRouteService.DiagnoseAsync(result17, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZT()).GetAwaiter().GetResult())
				{
					handler = new DefaultInterpolatedStringHandler(8, 4);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
					handler.AppendFormatted(item99.Ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZU() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zt());
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					handler.AppendFormatted<string>(ServerRouteService.Describe(item99.Route), -28);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					handler.AppendFormatted(item99.Ms, 6);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zu());
					handler.AppendFormatted(item99.Note);
					Console.WriteLine(handler.ToStringAndClear());
				}
				string result18 = ServerRouteService.SearchAsync(result17, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZT()).GetAwaiter().GetResult();
				Console.WriteLine((result18 == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zv() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZV() + ServerRouteService.Describe(result18)));
				bool transportOk;
				ApiFailKind failKind;
				string value86;
				if (apiRole == ApiRole.Account)
				{
					ApiResult<AccountStateResponse> result19 = new AccountApiClient(result17.AbsoluteUri).AccountTokenRefreshAsync(new AccountTokenRefreshRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ww())).GetAwaiter().GetResult();
					transportOk = result19.TransportOk;
					failKind = result19.FailKind;
					handler = new DefaultInterpolatedStringHandler(33, 2);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wu());
					handler.AppendFormatted(result19.Data?.Ok);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WS());
					handler.AppendFormatted(result19.Data?.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zw());
					value86 = handler.ToStringAndClear();
				}
				else
				{
					ApiResult<ClaimStatusResponse> result20 = new AgentApiClient(result17.AbsoluteUri).ClaimStatusAsync(new ClaimCodeRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZW(), AppInfo.Version)).GetAwaiter().GetResult();
					transportOk = result20.TransportOk;
					failKind = result20.FailKind;
					value86 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZY() + (result20.Data?.Status ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
				}
				handler = new DefaultInterpolatedStringHandler(37, 4);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zy());
				handler.AppendFormatted(transportOk);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WU());
				handler.AppendFormatted(failKind);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				handler.AppendFormatted(value86);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZZ());
				handler.AppendFormatted(ServerRouteService.Describe(ServerRouteService.CurrentFor(result17)));
				Console.WriteLine(handler.ToStringAndClear());
			}
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zz())
		{
			AppConfig appConfig3 = AppConfig.Load();
			ServerEndpointService.Initialize(appConfig3);
			WebView2Runtime.Detection detection = WebView2Runtime.Detect();
			handler = new DefaultInterpolatedStringHandler(26, 2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zA());
			handler.AppendFormatted(detection.State);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.za());
			handler.AppendFormatted(detection.Version ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
			Console.WriteLine(handler.ToStringAndClear());
			Uri result21;
			Uri uri2 = ((args.Length >= 2 && Uri.TryCreate(args[1], UriKind.Absolute, out result21)) ? result21 : null);
			IReadOnlyList<string> readOnlyList = (((object)uri2 != null) ? new string[1] { uri2.AbsoluteUri } : WebView2Runtime.InfoEndpoints(appConfig3.EffectiveAccountApiUrl, appConfig3.EffectiveAgentApiUrl));
			IReadOnlyList<string> readOnlyList2 = readOnlyList;
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zB());
			foreach (string item100 in readOnlyList2)
			{
				Uri result22;
				string value87 = (Uri.TryCreate(item100, UriKind.Absolute, out result22) ? ServerRouteService.Describe(ServerRouteService.CurrentFor(result22)) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
				handler = new DefaultInterpolatedStringHandler(14, 2);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zb());
				handler.AppendFormatted(item100);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zC());
				handler.AppendFormatted(value87);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
				Console.WriteLine(handler.ToStringAndClear());
			}
			string result23 = WebView2Runtime.FetchRuntimeUrlAsync(readOnlyList2, delegate(string text97)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zb() + text97);
			}).GetAwaiter().GetResult();
			if (result23 == null)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zc());
				return;
			}
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zD() + result23);
			(bool Ok, int Status, long? Length) result24 = WebView2Runtime.ProbeDownloadableAsync(result23).GetAwaiter().GetResult();
			bool item49 = result24.Ok;
			int item50 = result24.Status;
			long? item51 = result24.Length;
			handler = new DefaultInterpolatedStringHandler(23, 3);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zd());
			handler.AppendFormatted(item49 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZU() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zE());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ze());
			handler.AppendFormatted(item50);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DS());
			handler.AppendFormatted((!item51.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj() : item51.GetValueOrDefault().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zF()));
			Console.WriteLine(handler.ToStringAndClear());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zf())
		{
			Environment.Exit((!MainWindow.RecFoldersProbe()) ? 1 : 0);
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zG())
		{
			Environment.Exit((!RecorderService.DirProbe()) ? 1 : 0);
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zg())
		{
			Environment.Exit((!FfmpegProvisioner.ZeroCopyProbeCli(args.Skip(1))) ? 1 : 0);
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zH())
		{
			try
			{
				ApplicationConfiguration.Initialize();
			}
			catch
			{
			}
			Environment.Exit((!FfmpegProvisioner.RecPathProbe()) ? 1 : 0);
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zh())
		{
			Environment.Exit((!MainWindow.MicProbe(args.Skip(1))) ? 1 : 0);
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zI())
		{
			Environment.Exit((!HwEncoder.EncProbe()) ? 1 : 0);
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zi())
		{
			try
			{
				ApplicationConfiguration.Initialize();
			}
			catch
			{
			}
			Environment.Exit((!MainWindow.FpsCapProbe()) ? 1 : 0);
			return;
		}
		int num219;
		string[] array5;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zJ())
		{
			bool flag66 = args.Any((string a3) => string.Equals(a3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyD(), StringComparison.OrdinalIgnoreCase));
			ServerEndpointService.Initialize(AppConfig.Load());
			string text128 = ServerEndpointService.CurrentUrl(ApiRole.Account);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vS() + text128);
			DeviceTokenStore.Saved saved3 = DeviceTokenStore.Load();
			if ((object)saved3 == null || !saved3.Complete)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Yp());
				Environment.ExitCode = 2;
				return;
			}
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.YQ() + saved3.DeviceUuid + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Je() + (saved3.CallName ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw()));
			AgentSettingsService agentSettingsService2 = new AgentSettingsService(new DpapiSecretProtector());
			agentSettingsService2.Load();
			HealthMonitorService healthMonitorService = new HealthMonitorService(agentSettingsService2, new ServerApiClient(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uj()));
			healthMonitorService.Start();
			GameTrackerService tracker = new GameTrackerService(agentSettingsService2, HarnessAccountApi(), new PerfHistoryService());
			GpuFanCurveService fan = new GpuFanCurveService(healthMonitorService, agentSettingsService2);
			Thread.Sleep(2500);
			(string, byte[])? extra = null;
			try
			{
				string result25 = HardwareReport.BuildAsync(healthMonitorService, tracker, fan).GetAwaiter().GetResult();
				if (!string.IsNullOrWhiteSpace(result25))
				{
					extra = (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zj(), Encoding.UTF8.GetBytes(result25));
				}
			}
			catch (Exception ex2)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zK() + ex2.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			}
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zk() + ((!extra.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw() : (extra.Value.Item2.Length + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oE())));
			string text129 = LogAlertService.BuildLogPackageBase64(extra);
			if (text129 == null)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zL());
				Environment.ExitCode = 1;
				return;
			}
			int value88 = 0;
			List<string> list45 = new List<string>();
			try
			{
				using MemoryStream stream = new MemoryStream(Convert.FromBase64String(text129));
				using GZipStream gZipStream = new GZipStream(stream, CompressionMode.Decompress);
				using MemoryStream memoryStream = new MemoryStream();
				gZipStream.CopyTo(memoryStream);
				string @string = Encoding.UTF8.GetString(memoryStream.ToArray());
				value88 = memoryStream.ToArray().Length;
				array5 = @string.Split('\n');
				for (k = 0; k < array5.Length; k++)
				{
					string text130 = array5[k].Trim();
					if (text130.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zl(), StringComparison.Ordinal) && text130.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zM(), StringComparison.Ordinal))
					{
						why19 = text130;
						list45.Add(why19.Substring(4, why19.Length - 4 - 4));
					}
				}
			}
			catch (Exception ex3)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zm() + ex3.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			}
			handler = new DefaultInterpolatedStringHandler(48, 3);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zN());
			handler.AppendFormatted(text129.Length);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zn());
			handler.AppendFormatted(Convert.FromBase64String(text129).Length);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zO());
			handler.AppendFormatted(value88);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oE());
			Console.WriteLine(handler.ToStringAndClear());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zo() + ((list45.Count == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zP() : string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), list45)));
			handler = new DefaultInterpolatedStringHandler(39, 2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zp());
			handler.AppendFormatted((text129.Length <= 4194304) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zQ());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zq());
			handler.AppendFormatted(4194304);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zR());
			Console.WriteLine(handler.ToStringAndClear());
			if (!flag66)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zr());
				Environment.ExitCode = ((text129.Length > 4194304 || list45.Count <= 0) ? 1 : 0);
				return;
			}
			ApiResult<SimpleResponse> result26 = new AccountApiClient(text128).BugReportAsync(new BugReportRequest(Text: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zS() + DateTime.Now.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zs(), CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zT(), Action: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zt(), DeviceUuid: saved3.DeviceUuid, DeviceToken: saved3.Token, AppVersion: AppInfo.Version, ImageBase64: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), ImageName: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Category: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zU(), LogGzipBase64: text129)).GetAwaiter().GetResult();
			handler = new DefaultInterpolatedStringHandler(40, 4);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zu());
			handler.AppendFormatted(result26.TransportOk);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eO());
			handler.AppendFormatted(result26.Data?.Ok);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZY());
			handler.AppendFormatted(result26.Data?.Status ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WS());
			handler.AppendFormatted(result26.Data?.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
			Console.WriteLine(handler.ToStringAndClear());
			if (result26 != null && result26.TransportOk)
			{
				SimpleResponse data = result26.Data;
				if (data != null)
				{
					num219 = (data.Ok ? 1 : 0);
					goto IL_24d18;
				}
			}
			num219 = 0;
			goto IL_24d18;
		}
		string[] array6;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zV())
		{
			AgentSettingsService agentSettingsService3 = new AgentSettingsService(new DpapiSecretProtector());
			agentSettingsService3.Load();
			ServerApiClient api = new ServerApiClient(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uj());
			HealthMonitorService healthMonitorService2 = new HealthMonitorService(agentSettingsService3, api);
			healthMonitorService2.Start();
			GameTrackerService tracker2 = new GameTrackerService(agentSettingsService3, HarnessAccountApi(), new PerfHistoryService());
			GpuFanCurveService fan2 = new GpuFanCurveService(healthMonitorService2, agentSettingsService3);
			AmdGpuService.CanWrite(force: true);
			Thread.Sleep(2500);
			string result27 = HardwareReport.BuildAsync(healthMonitorService2, tracker2, fan2).GetAwaiter().GetResult();
			Console.WriteLine(result27);
			array5 = result27.Split('\n');
			array6 = array5;
			foreach (string text132 in array6)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zv() + text132.TrimEnd('\r'));
			}
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zW())
		{
			AgentSettingsService agentSettingsService4 = new AgentSettingsService(new DpapiSecretProtector());
			agentSettingsService4.Load();
			ServerApiClient api2 = new ServerApiClient(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uj());
			GameTrackerService gameTrackerService = new GameTrackerService(agentSettingsService4, HarnessAccountApi(), new PerfHistoryService());
			string text133 = new NetworkEnforcementService(agentSettingsService4, api2).BuildBlockRuleReport(gameTrackerService.NeverBlockExesForPersistedSession(), GameTrackerService.DiagnosticWatchExes(), gameTrackerService.PeekSessionFile());
			Console.WriteLine(text133);
			array5 = text133.Split('\n');
			array6 = array5;
			foreach (string text134 in array6)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zw() + text134.TrimEnd('\r'));
			}
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zX())
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zx());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.US())
		{
			int result28;
			int runs = ((args.Length >= 2 && int.TryParse(args[1], out result28)) ? result28 : 5);
			AgentSettingsService agentSettingsService5 = new AgentSettingsService(new DpapiSecretProtector());
			agentSettingsService5.Load();
			ServerApiClient api3 = new ServerApiClient(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uj());
			HealthMonitorService health = new HealthMonitorService(agentSettingsService5, api3);
			health.Start();
			GameTrackerService gameTracker = new GameTrackerService(agentSettingsService5, HarnessAccountApi(), new PerfHistoryService());
			GpuTuneService obj29 = new GpuTuneService(agentSettingsService5, gameTracker)
			{
				FanCurve = new GpuFanCurveService(health, agentSettingsService5),
				LiveGpuRead = () => health.ReadGpuLive()
			};
			Thread.Sleep(2500);
			string result29 = obj29.SelfTestAsync(runs).GetAwaiter().GetResult();
			Console.WriteLine(result29);
			array5 = result29.Split('\n');
			array6 = array5;
			foreach (string text135 in array6)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zy() + text135.TrimEnd('\r'));
			}
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zZ())
		{
			AgentSettingsService agentSettingsService6 = new AgentSettingsService(new DpapiSecretProtector());
			agentSettingsService6.Load();
			new ServerApiClient(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uj());
			GameTrackerService gameTracker2 = new GameTrackerService(agentSettingsService6, HarnessAccountApi(), new PerfHistoryService());
			GpuTuneService gpuTuneService = new GpuTuneService(agentSettingsService6, gameTracker2);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zz());
			string text136 = null;
			try
			{
				text136 = gpuTuneService.BlockReasonAsync().GetAwaiter().GetResult();
			}
			catch (Exception ex4)
			{
				text136 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAA() + ex4.GetType().Name;
			}
			Console.WriteLine((text136 == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAB() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAa() + text136));
			Console.WriteLine();
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAb());
			foreach (string item101 in gpuTuneService.CapMatrix.Describe())
			{
				Console.WriteLine(item101);
			}
			Console.WriteLine();
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAC());
			IReadOnlyList<string> readOnlyList3 = TuningConflictService.Running();
			Console.WriteLine((readOnlyList3.Count == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zP() : string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), readOnlyList3));
			return;
		}
		int sFails;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAc())
		{
			sFails = 0;
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAD());
			FpsMonitorService fpsMonitorService = new FpsMonitorService();
			fpsMonitorService.FeedSteadyForTest(4.166666666666667, 3000);
			float[] sparkline = fpsMonitorService.GetLiveSample().Sparkline;
			string value89 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAd();
			bool flag67 = sparkline.Length >= 12 && sparkline.All((float num198) => Math.Abs(num198 - 240f) < 0.5f);
			handler = new DefaultInterpolatedStringHandler(43, 3);
			handler.AppendFormatted(sparkline.Length);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAE());
			handler.AppendFormatted((sparkline.Length != 0) ? sparkline.Min() : 0f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAe());
			handler.AppendFormatted((sparkline.Length != 0) ? sparkline.Max() : 0f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAF());
			S(value89, flag67, handler.ToStringAndClear());
			fpsMonitorService.ResetLiveBuffers();
			fpsMonitorService.FeedSteadyForTest(4.166666666666667, 720);
			fpsMonitorService.FeedSteadyForTest(16.666666666666668, 180);
			float[] sparkline2 = fpsMonitorService.GetLiveSample().Sparkline;
			string value90 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAf();
			bool flag68 = sparkline2.Length >= 4 && Math.Abs(sparkline2[0] - 240f) < 1f && Math.Abs(sparkline2[^1] - 60f) < 1f && sparkline2.All((float num198) => num198 >= 59.5f && num198 <= 240.5f);
			handler = new DefaultInterpolatedStringHandler(28, 4);
			handler.AppendFormatted(sparkline2.Length);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAG());
			handler.AppendFormatted((sparkline2.Length != 0) ? sparkline2[0] : 0f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAg());
			handler.AppendFormatted((sparkline2.Length != 0) ? sparkline2[^1] : 0f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAH());
			handler.AppendFormatted((sparkline2.Length != 0) ? sparkline2.Max() : 0f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			S(value90, flag68, handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAh());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAI());
			Color green = Color.FromArgb(255, 78, 227, 170);
			Color color = Color.FromArgb(255, 140, 224, 181);
			Color color2 = Color.FromArgb(255, 255, 198, 89);
			float ceil = 0f;
			int anchorHz = -1;
			float num221 = OverlayWindow.SparkCeilingFor(Rep(240f, 24), 240, ref ceil, ref anchorHz);
			string value91 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAi();
			bool flag69 = Math.Abs(num221 - 300f) < 0.01f;
			handler = new DefaultInterpolatedStringHandler(34, 1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAJ());
			handler.AppendFormatted(num221, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAj());
			S(value91, flag69, handler.ToStringAndClear());
			float[] array7 = Rep(240f, 24);
			array7[12] = 360f;
			float num222 = OverlayWindow.SparkCeilingFor(array7, 240, ref ceil, ref anchorHz);
			string value92 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAK();
			bool flag70 = Math.Abs(num222 - 300f) < 0.01f;
			handler = new DefaultInterpolatedStringHandler(46, 1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAJ());
			handler.AppendFormatted(num222, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAk());
			S(value92, flag70, handler.ToStringAndClear());
			S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAL(), array7.All((float fps) => OverlayWindow.SparkColorFor(fps, 240f) == green), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAl());
			S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAM(), OverlayWindow.SparkColorFor(120f, 240f) == color2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAm());
			S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAN(), OverlayWindow.SparkColorFor(200f, 240f) == color, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAn());
			S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAO(), OverlayWindow.SparkColorFor(240f, 240f) == green, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAo());
			float ceil2 = 0f;
			int anchorHz2 = -1;
			float num223 = OverlayWindow.SparkCeilingFor(Rep(400f, 24), 240, ref ceil2, ref anchorHz2);
			string value93 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAP();
			bool flag71 = num223 >= 480f;
			handler = new DefaultInterpolatedStringHandler(37, 1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAJ());
			handler.AppendFormatted(num223, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAp());
			S(value93, flag71, handler.ToStringAndClear());
			float num224 = OverlayWindow.SparkCeilingFor(Rep(240f, 24), 240, ref ceil2, ref anchorHz2);
			string value94 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAQ();
			bool flag72 = Math.Abs(num224 - 360f) < 0.01f;
			handler = new DefaultInterpolatedStringHandler(73, 1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAJ());
			handler.AppendFormatted(num224, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAq());
			S(value94, flag72, handler.ToStringAndClear());
			float ceil3 = 0f;
			int anchorHz3 = -1;
			float num225 = OverlayWindow.SparkCeilingFor(Rep(144f, 24), 144, ref ceil3, ref anchorHz3);
			string value95 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAR();
			bool flag73 = Math.Abs(num225 - 180f) < 0.01f;
			handler = new DefaultInterpolatedStringHandler(4, 1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAJ());
			handler.AppendFormatted(num225, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			S(value95, flag73, handler.ToStringAndClear());
			S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAr(), OverlayWindow.SparkColorFor(144f, 144f) == green, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			float num226 = OverlayWindow.SparkCeilingFor(Rep(60f, 24), 60, ref ceil3, ref anchorHz3);
			string value96 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAS();
			bool flag74 = Math.Abs(num226 - 90f) < 0.01f;
			handler = new DefaultInterpolatedStringHandler(33, 1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAJ());
			handler.AppendFormatted(num226, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAs());
			S(value96, flag74, handler.ToStringAndClear());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAT());
			double[] array8 = new double[2] { 240.0, 60.0 };
			foreach (double num227 in array8)
			{
				FpsMonitorService fpsMonitorService2 = new FpsMonitorService();
				fpsMonitorService2.FeedSteadyForTest(1000.0 / num227, (int)(num227 * 60.0));
				(int, double) tuple107 = fpsMonitorService2.LiveWindowForTest();
				handler = new DefaultInterpolatedStringHandler(23, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAt());
				handler.AppendFormatted(num227, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SN());
				string value97 = handler.ToStringAndClear();
				bool flag75 = Math.Abs(tuple107.Item2 - 10000.0) < 200.0;
				handler = new DefaultInterpolatedStringHandler(47, 2);
				handler.AppendFormatted(tuple107.Item1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAU());
				handler.AppendFormatted(tuple107.Item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAu());
				S(value97, flag75, handler.ToStringAndClear());
			}
			FpsMonitorService fpsMonitorService3 = new FpsMonitorService();
			fpsMonitorService3.FeedSteadyForTest(50.0, 1200);
			(int, double) tuple108 = fpsMonitorService3.LiveWindowForTest();
			string value98 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAV();
			bool flag76 = tuple108.Item1 == 200 && Math.Abs(tuple108.Item2 - 10000.0) < 1.0;
			handler = new DefaultInterpolatedStringHandler(51, 2);
			handler.AppendFormatted(tuple108.Item1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAU());
			handler.AppendFormatted(tuple108.Item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAv());
			S(value98, flag76, handler.ToStringAndClear());
			FpsMonitorService fpsMonitorService4 = new FpsMonitorService();
			fpsMonitorService4.FeedSteadyForTest(4.166666666666667, 2400);
			double valueOrDefault = fpsMonitorService4.GetLiveSample().Low1Fps.GetValueOrDefault();
			fpsMonitorService4.FeedSteadyForTest(20.0, 60);
			double valueOrDefault2 = fpsMonitorService4.GetLiveSample().Low1Fps.GetValueOrDefault();
			fpsMonitorService4.FeedSteadyForTest(4.166666666666667, 2400);
			double valueOrDefault3 = fpsMonitorService4.GetLiveSample().Low1Fps.GetValueOrDefault();
			string value99 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAW();
			bool flag77 = valueOrDefault2 < valueOrDefault * 0.5;
			handler = new DefaultInterpolatedStringHandler(14, 2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAw());
			handler.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAX());
			handler.AppendFormatted(valueOrDefault2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			S(value99, flag77, handler.ToStringAndClear());
			string value100 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAx();
			bool flag78 = Math.Abs(valueOrDefault3 - valueOrDefault) < 1.0;
			handler = new DefaultInterpolatedStringHandler(31, 2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAY());
			handler.AppendFormatted(valueOrDefault2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAy());
			handler.AppendFormatted(valueOrDefault3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAZ());
			S(value100, flag78, handler.ToStringAndClear());
			float cur6 = 0f;
			float num228 = Pct(7f, ref cur6);
			float num229 = Pct(9f, ref cur6);
			float num230 = Pct(10.1f, ref cur6);
			string value101 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAz();
			bool flag79 = num229 > num228 && num230 > num229;
			handler = new DefaultInterpolatedStringHandler(50, 3);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaA());
			handler.AppendFormatted(num228, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaa());
			handler.AppendFormatted(num229, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaB());
			handler.AppendFormatted(num230, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aab());
			S(value101, flag79, handler.ToStringAndClear());
			float cur7 = 0f;
			float num231 = Pct(19f, ref cur7);
			string value102 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaC();
			bool flag80 = num231 >= 90f;
			handler = new DefaultInterpolatedStringHandler(10, 1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aac());
			handler.AppendFormatted(num231, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaD());
			S(value102, flag80, handler.ToStringAndClear());
			float num232 = Pct(21f, ref cur7);
			string value103 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aad();
			bool flag81 = num232 < 50f;
			handler = new DefaultInterpolatedStringHandler(10, 1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaE());
			handler.AppendFormatted(num232, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaD());
			S(value103, flag81, handler.ToStringAndClear());
			float[] second = new float[6] { 20f, 50f, 100f, 200f, 500f, 1000f };
			S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aae(), OverlayWindow.NetBrackets.SequenceEqual(second), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL(), OverlayWindow.NetBrackets));
			float cur8 = 0f;
			OverlayWindow.NetCeiling(20.5f, ref cur8);
			OverlayWindow.NetCeiling(19.8f, ref cur8);
			string value104 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaF();
			bool flag82 = Math.Abs(cur8 - 50f) < 0.01f;
			handler = new DefaultInterpolatedStringHandler(6, 1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaf());
			handler.AppendFormatted(cur8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			S(value104, flag82, handler.ToStringAndClear());
			OverlayWindow.NetCeiling(19f, ref cur8);
			string value105 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaG();
			bool flag83 = Math.Abs(cur8 - 20f) < 0.01f;
			handler = new DefaultInterpolatedStringHandler(6, 1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaf());
			handler.AppendFormatted(cur8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			S(value105, flag83, handler.ToStringAndClear());
			float cur9 = 0f;
			string value106 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aag();
			bool flag84 = Math.Abs(OverlayWindow.NetCeiling(1400f, ref cur9) - 1000f) < 0.01f;
			handler = new DefaultInterpolatedStringHandler(15, 1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaH());
			handler.AppendFormatted(cur9, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			S(value106, flag84, handler.ToStringAndClear());
			string value107;
			if (sFails != 0)
			{
				handler = new DefaultInterpolatedStringHandler(31, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aah());
				handler.AppendFormatted(sFails);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
				value107 = handler.ToStringAndClear();
			}
			else
			{
				value107 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aai();
			}
			Console.WriteLine(value107);
			Environment.Exit((sFails != 0) ? 1 : 0);
			return;
		}
		int suFails;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaJ())
		{
			suFails = 0;
			PerfHistoryService perfHistoryService = new PerfHistoryService();
			perfHistoryService.SeedForTest(new PerfSessionDto[4]
			{
				Rec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaK(), 3600, uploaded: true),
				Rec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aak(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaL(), 1800),
				Rec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aal(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaM(), 6000),
				Rec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aam(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaN(), 900)
			});
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aan());
			List<PerfSessionDto> list46 = perfHistoryService.PendingUpload(10);
			U(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaO(), list46.Count, 3L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aao());
			UB(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaP(), list46[0].GameName == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aak(), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aap() + list46[0].GameName);
			UB(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaQ(), perfHistoryService.HasPendingUpload(), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaq());
			List<PerfSessionDto> sent = list46.Take(2).ToList();
			U(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaR(), perfHistoryService.MarkUploaded(sent), 2L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			List<PerfSessionDto> list47 = perfHistoryService.PendingUpload(10);
			U(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aar(), list47.Count, 1L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			UB(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaS(), list47[0].GameName == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aam(), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aas() + list47[0].GameName);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaT());
			U(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aat(), perfHistoryService.MarkUploaded(sent), 0L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaU());
			U(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aau(), perfHistoryService.MarkUploaded(list47), 1L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			UB(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaV(), perfHistoryService.HasPendingUpload(), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aav());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaW());
			SessionReportRequest value108 = new SessionReportRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aax(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aay(), new SessionWireDto[1]
			{
				new SessionWireDto
				{
					Game = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aal(),
					StartedAt = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaM(),
					DurationSeconds = 6000,
					AvgFps = 141.0,
					Low1Fps = 94.0,
					Low01Fps = 71.0,
					AvgFrameMs = 7.1,
					P99FrameMs = 14.8,
					StutterCount = 3,
					GamingMode = 1
				}
			});
			JsonSerializerOptions options2 = new JsonSerializerOptions
			{
				PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
				DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
			};
			string text137 = JsonSerializer.Serialize(value108, options2);
			array5 = new string[11]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaZ(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaz(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBA(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBa(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBB(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBb(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBC(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBc(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBD(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBd(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBE()
			};
			array6 = array5;
			foreach (string text138 in array6)
			{
				UB(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBe() + text138.Trim('"'), text137.Contains(text138 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU()), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			UB(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBF(), text137.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBf()), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBG() + text137);
			string value109;
			if (suFails != 0)
			{
				handler = new DefaultInterpolatedStringHandler(35, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBg());
				handler.AppendFormatted(suFails);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
				value109 = handler.ToStringAndClear();
			}
			else
			{
				value109 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBH();
			}
			Console.WriteLine(value109);
			Environment.Exit((suFails != 0) ? 1 : 0);
			return;
		}
		int tpFails;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBh())
		{
			tpFails = 0;
			DateTime nowLocal = DateTime.Now.Date.AddHours(1.5);
			DateTime date = nowLocal.Date;
			string text139 = PerfHistoryService.RangeSinceUtc(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBI(), nowLocal);
			string sinceUtc2 = PerfHistoryService.RangeSinceUtc(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBi(), nowLocal);
			string sinceUtc3 = PerfHistoryService.RangeSinceUtc(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE(), nowLocal);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBJ());
			DateTime? dateTime2 = PerfHistoryService.ParseSince(text139);
			string value110 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBj();
			bool flag85 = dateTime2.HasValue && dateTime2.Value.ToLocalTime() == date;
			string value111;
			if (!dateTime2.HasValue || !(dateTime2.Value.ToLocalTime() == date))
			{
				IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
				handler = new DefaultInterpolatedStringHandler(9, 2, invariantCulture);
				handler.AppendFormatted(text139);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBK());
				handler.AppendFormatted(dateTime2?.ToLocalTime(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBk());
				value111 = string.Create(invariantCulture, ref handler);
			}
			else
			{
				value111 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBL();
			}
			B(value110, flag85, want: true, value111);
			B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBl(), !PerfHistoryService.ParseSince(sinceUtc3).HasValue, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBM());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBm());
			List<PerfSessionDto> sessions2 = new List<PerfSessionDto>
			{
				Sess(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aak(), date.AddMinutes(-10.0), 41.0),
				Sess(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aak(), date.AddMinutes(31.0), 59.0)
			};
			T(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBN(), TpMin(sessions2, text139), 90L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBn());
			T(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBO(), TpMin(sessions2, sinceUtc3), 100L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBo());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBP());
			List<PerfSessionDto> list48 = new List<PerfSessionDto> { Sess(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBp(), date.AddMinutes(31.0), 59.0) };
			T(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBQ(), TpMin(list48, text139), 59L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBq());
			List<PerfSessionDto> sessions3 = new List<PerfSessionDto> { Sess(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBp(), date, 30.0) };
			T(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBR(), TpMin(sessions3, text139), 30L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBr());
			List<PerfSessionDto> list49 = new List<PerfSessionDto> { Sess(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBp(), date.AddHours(-4.0), 60.0) };
			T(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBS(), TpMin(list49, text139), 0L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBs());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBT());
			List<PerfSessionDto> list50 = new List<PerfSessionDto> { Sess(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBp(), date.AddMinutes(-10.0), 100.0) };
			T(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBt(), TpMin(list50, text139), 90L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBU());
			T(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBu(), TpMin(list50, sinceUtc3), 100L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBV());
			List<PerfSessionDto> sessions4 = new List<PerfSessionDto> { Sess(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBp(), date.AddDays(-7.0).AddHours(-1.0), 120.0) };
			T(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBv(), TpMin(sessions4, sinceUtc2), 60L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBW());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBw());
			string sinceUtc4 = PerfHistoryService.RangeSinceUtc(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBI(), nowLocal.AddDays(-1.0));
			long num233 = TpMin(sessions2, text139);
			long num234 = TpMin(sessions2, sinceUtc4) - num233;
			T(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBX(), num234, 10L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBx());
			T(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBY(), num233 + num234, TpMin(sessions2, sinceUtc3), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBy());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBZ());
			DateTime? fromUtc = PerfHistoryService.ParseSince(text139);
			B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBz(), PerfHistoryService.OverlapsRange(list50[0], fromUtc), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abA());
			B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aba(), PerfHistoryService.OverlapsRange(list49[0], fromUtc), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abB());
			B(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abb(), PerfHistoryService.OverlapsRange(list48[0], fromUtc), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abC());
			string value112;
			if (tpFails != 0)
			{
				handler = new DefaultInterpolatedStringHandler(30, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abc());
				handler.AppendFormatted(tpFails);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
				value112 = handler.ToStringAndClear();
			}
			else
			{
				value112 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abD();
			}
			Console.WriteLine(value112);
			Environment.Exit((tpFails != 0) ? 1 : 0);
			return;
		}
		int iFails;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abd())
		{
			iFails = 0;
			I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abE(), GpuTuneService.VoltageLeverInverted(1125f, 1150f, 1332f, 1240f, 76.2), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abe());
			I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abF(), GpuTuneService.VoltageLeverInverted(1087f, 1137f, 1309f, 1366f, 67.4), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abf());
			I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abG(), GpuTuneService.VoltageLeverInverted(1168f, 1137f, 1309f, 1366f, 67.4), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abg());
			I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abH(), GpuTuneService.VoltageLeverInverted(1000f, 1120f, 1300f, 1300f, 67.4), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abh());
			I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abI(), GpuTuneService.VoltageLeverInverted(1100f, 1050f, 1300f, 1305f, 67.4), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abi());
			I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abJ(), GpuTuneService.VoltageLeverInverted(null, 1150f, null, 1240f, 67.4), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abj());
			Func<float?, float?, float?, float?, double, bool> func28 = GpuTuneService.VoltageLeverBoughtClock;
			I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abK(), func28(330f, 330f, 2772f, 2946f, 1.0), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abk(), !func28(281f, 205f, 2453f, 2413f, 1.0), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abL(), !func28(144f, 36f, 1308f, 1366f, 1.0), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abl(), !func28(300f, 300f, 2700f, 2700f, 1.0), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abM(), !func28(300f, 200f, 2700f, 2900f, 1.0), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abm(), !func28(null, 330f, 2772f, 2946f, 1.0) && !func28(330f, null, 2772f, 2946f, 1.0) && !func28(330f, 330f, null, 2946f, 1.0) && !func28(330f, 330f, 2772f, null, 1.0), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abN(), func28(300f, 290f, 2700f, 2900f, 20.0), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			bool voltageRose;
			bool flag86 = GpuTuneService.VoltageLeverInverted(1125f, 1125f, 1332f, 1240f, 76.2, out voltageRose);
			I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abn(), flag86, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abO());
			I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abo(), voltageRose, want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abP());
			bool voltageRose2;
			bool flag87 = GpuTuneService.VoltageLeverInverted(956f, 1093f, 1332f, 1330f, 76.2, out voltageRose2);
			I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abp(), flag87, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abQ());
			I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abq(), voltageRose2, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abR());
			bool voltageRose3;
			bool flag88 = GpuTuneService.VoltageLeverInverted(1000f, 990f, 1332f, 1330f, 76.2, out voltageRose3);
			I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abr(), flag88, want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abS());
			I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abs(), voltageRose3, want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abT());
			string value113;
			if (iFails != 0)
			{
				handler = new DefaultInterpolatedStringHandler(31, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abt());
				handler.AppendFormatted(iFails);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
				value113 = handler.ToStringAndClear();
			}
			else
			{
				value113 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abU();
			}
			Console.WriteLine(value113);
			Environment.Exit((iFails != 0) ? 1 : 0);
			return;
		}
		int cFails;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abu())
		{
			cFails = 0;
			RunMarkerService.PreviousOutcome outcome8 = RunMarkerService.PreviousOutcome.Died;
			RunMarkerService.PreviousOutcome outcome9 = RunMarkerService.PreviousOutcome.WindowsShutdown;
			RunMarkerService.PreviousOutcome outcome10 = RunMarkerService.PreviousOutcome.Upgraded;
			RunMarkerService.PreviousOutcome outcome11 = RunMarkerService.PreviousOutcome.IntentionalRestart;
			RunMarkerService.PreviousOutcome outcome12 = RunMarkerService.PreviousOutcome.Clean;
			RunMarkerService.PreviousOutcome outcome13 = RunMarkerService.PreviousOutcome.Unknown;
			C2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abV(), CountsAsStrike(outcome8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ir()), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abv());
			C2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abW(), CountsAsStrike(outcome9, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ir()), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abw());
			C2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abX(), CountsAsStrike(outcome10, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ir()), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abx());
			C2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abY(), CountsAsStrike(outcome11, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ir()), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aby());
			C2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abZ(), CountsAsStrike(outcome12, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ir()), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.abz());
			C2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCA(), CountsAsStrike(outcome13, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ir()), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCa());
			C2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCB(), CountsAsStrike(outcome8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCb());
			Func<string, string, GpuTuneService.CalibValidity> func29 = GpuTuneService.JudgeCalibration;
			C2S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCC(), func29(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCD()).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCE());
			C2S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCe(), func29(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCc()).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCf());
			C2S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCG(), func29(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCH()).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCh());
			C2S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCI(), func29(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCi()).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCj());
			C2S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCK(), func29(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCk()).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCL());
			C2S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCl(), func29(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCc()).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCm());
			C2S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCN(), func29(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCc()).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCn());
			C2S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCO(), func29(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCP()).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCp());
			CrashmemT146Rows();
			string value114;
			if (cFails != 0)
			{
				handler = new DefaultInterpolatedStringHandler(30, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCQ());
				handler.AppendFormatted(cFails);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
				value114 = handler.ToStringAndClear();
			}
			else
			{
				value114 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCq();
			}
			Console.WriteLine(value114);
			Environment.Exit((cFails != 0) ? 1 : 0);
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCR())
		{
			Environment.Exit(LiveMarkerSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCr())
		{
			Environment.Exit(CrashStrikeSelftest.Run());
			return;
		}
		int bFails;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCS())
		{
			bFails = 0;
			B2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCs(), Verdict(99, 60.0, 63.0, 75.0, 85.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCt());
			B2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCU(), Verdict(99, 60.0, 66.0, 75.0, 85.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCV());
			B2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCv(), Verdict(98, 165.0, 170.0, 320.0, 85.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCW());
			B2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCw(), Verdict(3, 0.0, 0.0, 320.0, 85.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCx());
			B2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCY(), Verdict(2, 12.0, 12.0, 320.0, 85.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCy());
			B2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCZ(), Verdict(99, 0.0, 0.0, 0.0, 85.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCz());
			B2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acA(), Verdict(100, 0.0, 0.0, 320.0, 85.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aca());
			B2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acB(), Verdict(100, 0.0, 0.0, 0.0, 85.0, powerReadable: false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acC());
			B2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acc(), Verdict(null, 160.0, 168.0, 320.0, 85.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acD());
			string value115;
			if (bFails != 0)
			{
				handler = new DefaultInterpolatedStringHandler(33, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acd());
				handler.AppendFormatted(bFails);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
				value115 = handler.ToStringAndClear();
			}
			else
			{
				value115 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acE();
			}
			Console.WriteLine(value115);
			Environment.Exit((bFails != 0) ? 1 : 0);
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ace())
		{
			Environment.Exit(MemReplay.Run(args.Skip(1).ToArray()));
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acF())
		{
			Environment.Exit(ObfuscarSkiplist.Run(args.Skip(1).ToArray()));
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acf())
		{
			Environment.Exit(EnergySelftest.Run(args.Skip(1).ToArray()));
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acG())
		{
			Environment.Exit(UiWireSelftest.Run(args.Skip(1).ToArray()));
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acg())
		{
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acH())
		{
			Environment.Exit(WireKeysSelftest.Run(args.Skip(1).ToArray()));
			return;
		}
				if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acI())
		{
			Environment.Exit(RgbSelftestRunner.RunAll(RgbHostKind.App, Console.Out));
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aci())
		{
			Environment.Exit(LogFormats.Run(args.Skip(1).ToArray()));
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acJ())
		{
			Environment.Exit(PortReport.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acj())
		{
			Environment.Exit(GpuTempAlertSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ack())
		{
			Environment.Exit(OverlayHeaderSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acL())
		{
			Environment.Exit(GcFontsSelftest.Run(args));
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acl())
		{
			Environment.Exit(KeyListenerSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acM())
		{
			Environment.Exit(KeyListenerSelftest.Observer());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acm())
		{
			Environment.Exit(OverlayInputSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acN())
		{
			Environment.Exit(OverlayCustomizeSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acn())
		{
			Environment.Exit(OverlaySparkCeilSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acO())
		{
			Environment.Exit(RtssOsdSelftest.Run());
			return;
		}
		if (args.Length >= 3 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aco())
		{
			Environment.Exit(RtssDemo.Run(args));
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acP())
		{
			Environment.Exit(EditionHudSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acp())
		{
			Environment.Exit(RtssHudSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acQ())
		{
			Environment.Exit(OverlayCustomPosSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acq())
		{
			Environment.Exit(NetBarSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acR())
		{
			Environment.Exit(ForeignOffsetTextSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acr())
		{
			Environment.Exit(AmdVoltAnchorSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acS())
		{
			Environment.Exit(SubGateSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acs())
		{
			Environment.Exit(FpsAccuracySelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acT())
		{
			Environment.Exit(FpsLiveStallSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.act())
		{
			Environment.Exit(FpsNoRowsSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acU())
		{
			Environment.Exit(UserFolderRetargetSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acu())
		{
			Environment.Exit(RecStallSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acV())
		{
			Environment.Exit(TelegramRecoverySelftest.Run());
			return;
		}
				if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acW())
		{
			Environment.Exit(HelperStartSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acw())
		{
			Environment.Exit(SensorPathSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acX())
		{
			Environment.Exit(CpuCadenceSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acx())
		{
			Environment.Exit(HwReportSensorsSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acY())
		{
			Environment.Exit(ShadowRun.Run(args.Skip(1).ToArray()));
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acy())
		{
			Environment.Exit(AmdTapeSelftest.Run((args.Length >= 2) ? args[1] : null));
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acZ())
		{
			Environment.Exit(ShadowSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acz())
		{
			Environment.Exit(CompareSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDA())
		{
			if (Array.IndexOf(args, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDa()) > 0)
			{
				CrashDumpSelftest.KeepBundlePath = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDB());
			}
			Environment.Exit(CrashDumpSelftest.Run(args.Length >= 2 && args[1] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDb(), (args.Length >= 3) ? args[2] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDC()));
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDc())
		{
			CrashDumpSelftest.CrashChild((args.Length >= 2) ? args[1] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDC());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDD())
		{
			Environment.Exit(FieldReplaySelftest.Run((args.Length >= 2) ? args[1] : null));
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDd())
		{
			Environment.Exit(PhasePlanSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDE())
		{
			Environment.Exit(JournalSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDe())
		{
			Environment.Exit(AmdPortSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDF())
		{
			Environment.Exit(MemPortSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDf())
		{
			Environment.Exit(AmdIoSelfTest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDG())
		{
			Environment.Exit(MeasurementFailureSuite.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDg())
		{
			Environment.Exit(WorkerContract.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDH())
		{
			Environment.Exit(WasapiQpcProbe.Run(args));
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDh())
		{
			Environment.Exit(AvSyncSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDI())
		{
			Environment.Exit(RecArgsSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDi())
		{
			Environment.Exit(AudioChainSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDJ())
		{
			ApplicationConfiguration.Initialize();
			Environment.Exit(AvSyncProbe.Run(args.Skip(1).ToArray()));
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDj())
		{
			ApplicationConfiguration.Initialize();
			Environment.Exit(ReplayProbe.Run(args.Skip(1).ToArray()));
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDK())
		{
			int result30;
			int num235 = ((args.Length >= 2 && int.TryParse(args[1], out result30)) ? Math.Clamp(result30, 5, 600) : 30);
			string text140 = ((args.Length >= 3 && File.Exists(args[2])) ? args[2] : new FfmpegProvisioner().Probe().Path);
			if (string.IsNullOrEmpty(text140))
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDk());
				Environment.Exit(2);
				return;
			}
			using AudioCaptureService audioCaptureService = new AudioCaptureService(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDL());
			if (!audioCaptureService.Start(sys: true, mic: false).sysOk)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDl());
				Environment.Exit(1);
				return;
			}
			using Process process = Process.Start(new ProcessStartInfo(text140, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDM() + audioCaptureService.SysPipeName + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDm())
			{
				UseShellExecute = false,
				CreateNoWindow = true
			});
			handler = new DefaultInterpolatedStringHandler(66, 1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDN());
			handler.AppendFormatted(num235);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDn());
			Console.WriteLine(handler.ToStringAndClear());
			int num236 = (args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDO()) ? 3 : (-1));
			if (num236 > 0)
			{
				handler = new DefaultInterpolatedStringHandler(54, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDo());
				handler.AppendFormatted(num236);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDP());
				Console.WriteLine(handler.ToStringAndClear());
			}
			for (int num237 = 0; num237 < num235; num237++)
			{
				Thread.Sleep(1000);
				if (num237 == num236)
				{
					audioCaptureService.ForceRebind();
				}
				double num238 = audioCaptureService.SecondsSinceSignal();
				(string Endpoint, int Binds) loopbackBinding = audioCaptureService.LoopbackBinding;
				string item52 = loopbackBinding.Endpoint;
				int item53 = loopbackBinding.Binds;
				handler = new DefaultInterpolatedStringHandler(47, 6);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDp());
				handler.AppendFormatted(num237 + 1, 3);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDQ());
				handler.AppendFormatted((num238 <= 1.5) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDq());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDr());
				handler.AppendFormatted(double.IsInfinity(num238) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDS() : (num238.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV()));
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDs());
				handler.AppendFormatted(audioCaptureService.LoopbackDown ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDt() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDT());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDU());
				handler.AppendFormatted(item52);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDu());
				handler.AppendFormatted(item53);
				Console.WriteLine(handler.ToStringAndClear());
			}
			try
			{
				if (process != null && !process.HasExited)
				{
					process.Kill();
				}
			}
			catch
			{
			}
			Environment.Exit(0);
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDV())
		{
			string text141 = ((args.Length >= 2 && File.Exists(args[1])) ? args[1] : new FfmpegProvisioner().Probe().Path);
			if (string.IsNullOrEmpty(text141))
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDv());
				Environment.Exit(2);
				return;
			}
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDW() + RecorderService.HighlightDir);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VL() + text141);
			int result31 = ReplayBufferService.SweepPartFilesAsync(text141).GetAwaiter().GetResult();
			handler = new DefaultInterpolatedStringHandler(22, 1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDw());
			handler.AppendFormatted(result31);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDX());
			Console.WriteLine(handler.ToStringAndClear());
			Environment.Exit(0);
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDx())
		{
			Environment.Exit(PlanSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDY())
		{
			Environment.Exit(EngineReplay.Run(args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDy())));
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDZ())
		{
			Environment.Exit(GpuProfileRegressionSelftest.Run());
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDz())
		{
			string[] roots = (from text97 in args.Skip(1)
				where text97 != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDy()
				select text97).ToArray();
			Environment.Exit(args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDy()) ? (TapeReplay.Run(roots) | TapeReplay.RunMutants(roots)) : TapeReplay.Run(roots));
			return;
		}
		int rFails;
		Dictionary<string, int> rCats;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adA())
		{
			List<string> list51 = args.Skip(1).ToList();
			if (list51.Count == 0)
			{
				for (DirectoryInfo directoryInfo = new DirectoryInfo(AppContext.BaseDirectory); directoryInfo != null; directoryInfo = directoryInfo.Parent)
				{
					string text142 = Path.Combine(directoryInfo.FullName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ada());
					if (Directory.Exists(text142))
					{
						list51.Add(text142);
						break;
					}
				}
			}
			List<string> list52 = new List<string>();
			foreach (string item102 in list51)
			{
				try
				{
					if (File.Exists(item102))
					{
						list52.Add(item102);
					}
					else if (Directory.Exists(item102))
					{
						list52.AddRange(from text97 in Directory.EnumerateFiles(item102, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adB(), SearchOption.AllDirectories)
							where text97.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxe(), StringComparison.OrdinalIgnoreCase) || text97.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fye(), StringComparison.OrdinalIgnoreCase)
							select text97);
					}
				}
				catch (Exception ex5)
				{
					handler = new DefaultInterpolatedStringHandler(23, 2);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adb());
					handler.AppendFormatted(item102);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adC());
					handler.AppendFormatted(ex5.GetType().Name);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					Console.WriteLine(handler.ToStringAndClear());
				}
			}
			list52 = list52.Select(Path.GetFullPath).Distinct<string>(StringComparer.OrdinalIgnoreCase).ToList();
			if (list52.Count == 0)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adc());
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adD());
				Environment.Exit(3);
				return;
			}
			Regex regex = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.add());
			Regex regex2 = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adE());
			Regex regex3 = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ade());
			Regex regex4 = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adF());
			Regex rxCeil = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adf());
			Regex rxUvProbe = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adG());
			Regex rxUvShallow = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adg());
			Regex rxUvApplied = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adH());
			Regex rxStockMv = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adh());
			Regex rxUvAppliedMv = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adI());
			Regex rxDv = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adi());
			Regex rxFan = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adJ());
			Regex rxBurn = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adj());
			Regex rxPower = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adK());
			rFails = 0;
			int num239 = 0;
			int num240 = 0;
			int num241 = 0;
			int num242 = 0;
			int num243 = 0;
			int num244 = 0;
			int num245 = 0;
			int num246 = 0;
			int num247 = 0;
			int num248 = 0;
			int num249 = 0;
			int num250 = 0;
			int num251 = 0;
			int num252 = 0;
			int num253 = 0;
			int num254 = 0;
			int num255 = 0;
			Regex rxAmdLastGood = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adk());
			Regex rxAmdLadder = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adL());
			Regex rxAmdStockRef = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adl());
			Regex rxAmdAnchorCap = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adM());
			Regex rxAmdInvariant = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adm());
			int num256 = 0;
			int num257 = 0;
			int num258 = 0;
			int num259 = 0;
			int num260 = 0;
			List<string> list53 = new List<string>();
			List<string> list54 = new List<string>();
			List<string> list55 = new List<string>();
			List<string> list56 = new List<string>();
			Dictionary<string, (string, string, string)> dictionary = new Dictionary<string, (string, string, string)>(StringComparer.OrdinalIgnoreCase) { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adN()] = (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ado()) };
			Dictionary<string, (string, string, string, bool)> dictionary2 = new Dictionary<string, (string, string, string, bool)>(StringComparer.OrdinalIgnoreCase)
			{
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adP()] = (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adQ(), false),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adq()] = (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adr(), true),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adS()] = (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ads(), true)
			};
			List<(string, string)> list57 = new List<(string, string)>();
			int num261 = 0;
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			int num262 = 0;
			int num263 = 0;
			Regex rxInvariant = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adT());
			HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			List<(string, string, string, string)> list58 = new List<(string, string, string, string)>();
			rCats = new Dictionary<string, int>(StringComparer.Ordinal);
			List<string> list59 = new List<string>();
			foreach (string item103 in list52.OrderBy((string x) => x))
			{
				string[] array9;
				try
				{
					array9 = ReadLog(item103);
				}
				catch (Exception ex6)
				{
					handler = new DefaultInterpolatedStringHandler(20, 2);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adt());
					handler.AppendFormatted(Path.GetFileName(item103));
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
					handler.AppendFormatted(ex6.GetType().Name);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					Console.WriteLine(handler.ToStringAndClear());
					continue;
				}
				num239++;
				int num264 = RowTotal();
				if (array9.Any((string l) => l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyF())))
				{
					num262++;
				}
				if (array9.Any((string l) => l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPA())))
				{
					num263++;
				}
				List<string> list60 = (from x in (from m in array9.SelectMany((string l) => rxInvariant.Matches(l).Cast<Match>())
						select m.Groups[1].Value).Distinct()
					orderby x
					select x).ToList();
				if (list60.Count > 0)
				{
					list57.Add((Path.GetFileName(item103), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list60)));
				}
				else
				{
					hashSet.Add(Path.GetFileName(item103));
				}
				string fileName = Path.GetFileName(item103);
				bool flag89 = array9.Any((string l) => rxAmdStockRef.IsMatch(l));
				if (flag89)
				{
					num256++;
				}
				int num265 = 0;
				foreach (Match item104 in array9.SelectMany((string l) => rxAmdLastGood.Matches(l).Cast<Match>()))
				{
					if (array9.Any((string l) => rxAmdAnchorCap.IsMatch(l)))
					{
						num260++;
						continue;
					}
					int num266 = int.Parse(item104.Groups[1].Value);
					string value116 = item104.Groups[2].Value;
					int num267 = int.Parse(item104.Groups[3].Value);
					int num268 = (item104.Groups[4].Success ? int.Parse(item104.Groups[4].Value) : 3);
					int num269 = int.Parse(item104.Groups[5].Value);
					(int, int) tuple109 = GpuTuneService.AmdUvCapFor(num266, value116 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adU(), 15, num268);
					int num270 = num268;
					if (tuple109.Item1 != num269 || tuple109.Item2 != num267)
					{
						int[] array10 = new int[2] { 2, 1 };
						foreach (int num271 in array10)
						{
							(int, int) tuple110 = GpuTuneService.AmdUvCapFor(num266, value116 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adU(), 15, num271);
							if (tuple110.Item1 == num269 && tuple110.Item2 == num267)
							{
								tuple109 = tuple110;
								num270 = num271;
								num259++;
								break;
							}
						}
					}
					num257++;
					num265++;
					string text143 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adu() + fileName;
					bool pass4 = tuple109.Item1 == num269 && tuple109.Item2 == num267;
					string value117;
					if (tuple109.Item1 != num269 || tuple109.Item2 != num267)
					{
						handler = new DefaultInterpolatedStringHandler(90, 6);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adV());
						handler.AppendFormatted(tuple109.Item2);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adv());
						handler.AppendFormatted(tuple109.Item1);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adW());
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adw());
						handler.AppendFormatted(num267);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adv());
						handler.AppendFormatted(num269);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adX());
						handler.AppendFormatted(num266);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adx());
						handler.AppendFormatted(value116);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
						value117 = handler.ToStringAndClear();
					}
					else
					{
						handler = new DefaultInterpolatedStringHandler(38, 4);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adY());
						handler.AppendFormatted(num266);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ady());
						handler.AppendFormatted(value116);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adZ());
						handler.AppendFormatted(tuple109.Item2);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adv());
						handler.AppendFormatted(tuple109.Item1);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
						string text144 = handler.ToStringAndClear();
						string text145;
						if (num270 == num268)
						{
							text145 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
						}
						else
						{
							handler = new DefaultInterpolatedStringHandler(27, 1);
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEA());
							handler.AppendFormatted(num270);
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
							text145 = handler.ToStringAndClear();
						}
						value117 = text144 + text145;
					}
					R(text143, pass4, value117);
					int item54 = GpuTuneService.AmdUvCapFor(num266, value116 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adU(), 15, 3).CapMv;
					int item55 = GpuTuneService.AmdUvCapFor(num266, value116 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adU(), 15, 2).CapMv;
					int item56 = GpuTuneService.AmdUvCapFor(num266, value116 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adU(), 15, 1).CapMv;
					bool num272 = item54 <= item55 && item55 <= item56 && item56 <= 0;
					num257++;
					num265++;
					string text146 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEa() + fileName;
					bool pass5 = num272;
					string value118;
					if (!num272)
					{
						handler = new DefaultInterpolatedStringHandler(39, 4);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEB());
						handler.AppendFormatted(item54);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
						handler.AppendFormatted(item55);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
						handler.AppendFormatted(item56);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEb());
						handler.AppendFormatted(num266);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
						value118 = handler.ToStringAndClear();
					}
					else
					{
						handler = new DefaultInterpolatedStringHandler(13, 3);
						handler.AppendFormatted(item54);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
						handler.AppendFormatted(item55);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
						handler.AppendFormatted(item56);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEC());
						value118 = handler.ToStringAndClear();
					}
					R(text146, pass5, value118);
					if (num272 && (item54 == item55 || item55 == item56))
					{
						num258++;
						handler = new DefaultInterpolatedStringHandler(23, 5);
						handler.AppendFormatted(fileName);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEc());
						handler.AppendFormatted(num266);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aED());
						handler.AppendFormatted(item54);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
						handler.AppendFormatted(item55);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
						handler.AppendFormatted(item56);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEd());
						list55.Add(handler.ToStringAndClear());
					}
				}
				foreach (Match item105 in array9.SelectMany((string l) => rxAmdLadder.Matches(l).Cast<Match>()))
				{
					int value119 = int.Parse(item105.Groups[1].Value);
					int value120 = int.Parse(item105.Groups[3].Value);
					int num273 = int.Parse(item105.Groups[4].Value);
					num257++;
					num265++;
					string text147 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEE() + fileName;
					bool pass6 = num273 > 0;
					string value121;
					if (num273 <= 0)
					{
						handler = new DefaultInterpolatedStringHandler(57, 2);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEe());
						handler.AppendFormatted(value119);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEF());
						handler.AppendFormatted(value120);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEf());
						value121 = handler.ToStringAndClear();
					}
					else
					{
						handler = new DefaultInterpolatedStringHandler(35, 3);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEG());
						handler.AppendFormatted(value119);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEg());
						handler.AppendFormatted(value120);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEH());
						handler.AppendFormatted(num273);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
						value121 = handler.ToStringAndClear();
					}
					R(text147, pass6, value121);
				}
				foreach (Match item106 in array9.SelectMany((string l) => rxAmdInvariant.Matches(l).Cast<Match>()))
				{
					num257++;
					num265++;
					string value122 = item106.Groups[1].Value;
					(string, string, string, bool) value123;
					bool num274 = dictionary2.TryGetValue(fileName, out value123) && string.Equals(value123.Item1.Trim(), value122, StringComparison.Ordinal);
					string text148 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEh() + fileName;
					bool pass7 = num274;
					string value124;
					if (!num274)
					{
						value124 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEI() + value122 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEi();
					}
					else
					{
						handler = new DefaultInterpolatedStringHandler(64, 3);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEJ());
						handler.AppendFormatted(value122);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEj());
						handler.AppendFormatted(value123.Item4 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEk() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEK());
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
						handler.AppendFormatted(value123.Item3);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
						value124 = handler.ToStringAndClear();
					}
					R(text148, pass7, value124);
				}
				if (flag89 && num265 == 0)
				{
					if (array9.Any((string l) => rxAmdLastGood.IsMatch(l) || rxAmdLadder.IsMatch(l)))
					{
						list53.Add(Path.GetFileName(item103));
					}
					else
					{
						list54.Add(Path.GetFileName(item103));
					}
				}
				for (int num275 = 0; num275 < array9.Length; num275++)
				{
					Match match = regex.Match(array9[num275]);
					if (!match.Success)
					{
						continue;
					}
					num244++;
					int num276 = int.Parse(match.Groups[1].Value) * 1000;
					int num277 = int.Parse(match.Groups[2].Value) * 1000;
					string value125 = match.Groups[3].Value;
					Match match2 = regex2.Match(value125);
					Match match3 = regex3.Match(value125);
					Match match4 = regex4.Match(value125);
					int num278 = (match2.Success ? (int.Parse(match2.Groups[1].Value) * 1000) : (match3.Success ? (int.Parse(match3.Groups[1].Value) * 1000) : 0));
					int fatalKhz3 = (match4.Success ? (int.Parse(match4.Groups[1].Value) * 1000) : (match2.Success ? num278 : 0));
					int num279 = 0;
					int num280 = 0;
					int num281 = 0;
					int[] array10 = new int[3] { 3, 2, 1 };
					foreach (int num282 in array10)
					{
						int num283 = GpuTuneService.ApplySafetyMargin(num276, num278, match2.Success, fatalKhz3, num282);
						if (num282 == 3)
						{
							num279 = num283;
						}
						if (num283 == num277 && num280 == 0)
						{
							num280 = num282;
						}
						if (num283 > 0 && num283 <= num277 && num283 > num281)
						{
							num281 = num283;
						}
					}
					if ((uint)(num280 - 1) <= 1u)
					{
						num250++;
					}
					if (num281 > 0)
					{
						num279 = num281;
					}
					bool num284 = ((num277 <= 0) ? (num279 <= 0) : (num279 > 0 && num279 <= num277));
					if (num277 <= 0)
					{
						num251++;
					}
					if (num284 && num277 > 0 && num279 < num277)
					{
						num247++;
					}
					string text149 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEL() + fileName;
					bool pass8 = num284;
					string value126;
					if (num277 > 0)
					{
						if (num279 != num277)
						{
							if (num279 <= 0 || num279 >= num277)
							{
								if (num279 > 0)
								{
									handler = new DefaultInterpolatedStringHandler(51, 2);
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEl());
									handler.AppendFormatted(num279 / 1000);
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEM());
									handler.AppendFormatted(num277 / 1000);
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
									value126 = handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEm();
								}
								else
								{
									handler = new DefaultInterpolatedStringHandler(67, 1);
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEN());
									handler.AppendFormatted(num277 / 1000);
									handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEn());
									value126 = handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEO();
								}
							}
							else
							{
								handler = new DefaultInterpolatedStringHandler(46, 3);
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
								handler.AppendFormatted(num277 / 1000);
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEo());
								handler.AppendFormatted(num279 / 1000);
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEP());
								handler.AppendFormatted((num277 - num279) / 1000);
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEp());
								value126 = handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEQ();
							}
						}
						else
						{
							handler = new DefaultInterpolatedStringHandler(28, 3);
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
							handler.AppendFormatted(num276 / 1000);
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEo());
							handler.AppendFormatted(num277 / 1000);
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEq());
							string value127 = (match2.Success ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEs() : ((!match3.Success) ? (match4.Success ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEr() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aER()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aES()));
							handler.AppendFormatted(value127);
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
							value126 = handler.ToStringAndClear();
						}
					}
					else if (num279 > 0)
					{
						handler = new DefaultInterpolatedStringHandler(82, 1);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aET());
						handler.AppendFormatted(num279 / 1000);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEt());
						value126 = handler.ToStringAndClear();
					}
					else
					{
						handler = new DefaultInterpolatedStringHandler(53, 1);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
						handler.AppendFormatted(num276 / 1000);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEU());
						value126 = handler.ToStringAndClear();
					}
					R(text149, pass8, value126);
				}
				foreach (Match item107 in array9.SelectMany((string l) => rxCeil.Matches(l).Cast<Match>()))
				{
					num245++;
					int num285 = int.Parse(item107.Groups[1].Value) * 1000;
					int num286 = int.Parse(item107.Groups[2].Value) * 1000;
					int num287 = Math.Max(0, num286 - 45000);
					int num288 = GpuTuneService.UvDeepeningCeilingKhz((num285 >= num287) ? num285 : num287, num286, 3);
					if (num288 < num285)
					{
						num246++;
					}
					string text150 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEu() + fileName;
					bool pass9 = num288 <= num285;
					string value128;
					if (num288 != num285)
					{
						handler = new DefaultInterpolatedStringHandler(50, 2);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEV());
						handler.AppendFormatted(num288 / 1000);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEv());
						handler.AppendFormatted(num285 / 1000);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
						value128 = handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEW();
					}
					else
					{
						handler = new DefaultInterpolatedStringHandler(33, 2);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
						handler.AppendFormatted(num285 / 1000);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEw());
						handler.AppendFormatted(num286 / 1000);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
						value128 = handler.ToStringAndClear();
					}
					R(text150, pass9, value128);
				}
				List<(int, int)> list61 = (from m in array9.SelectMany((string l) => rxUvProbe.Matches(l).Cast<Match>().Concat(rxUvShallow.Matches(l).Cast<Match>())
						.Concat(rxUvAppliedMv.Matches(l).Cast<Match>()))
					select (Khz: int.Parse(m.Groups[1].Value) * 1000, Mv: int.Parse(m.Groups[2].Value)) into tuple89
					group tuple89 by tuple89.Khz into g
					select g.First() into tuple89
					orderby tuple89.Khz
					select tuple89).ToList();
				Match match5 = array9.Select((string l) => rxUvApplied.Match(l)).LastOrDefault((Match m) => m.Success);
				if (list61.Count < 2 || match5 == null || !match5.Success)
				{
					if (array9.Any((string l) => l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyf()) && (l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyG()) || l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyg()))))
					{
						num252++;
						handler = new DefaultInterpolatedStringHandler(11, 2);
						handler.AppendFormatted(fileName);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
						handler.AppendFormatted(list61.Count);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEX());
						list56.Add(handler.ToStringAndClear() + ((match5 != null && match5.Success) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEx()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					}
				}
				else
				{
					num248++;
					int shippedUv = int.Parse(match5.Groups[1].Value) * 1000;
					Match match6 = array9.Select((string l) => rxStockMv.Match(l)).FirstOrDefault((Match m) => m.Success);
					int num289 = list61.Max<(int, int)>(((int Khz, int Mv) tuple89) => tuple89.Mv);
					int result32;
					int refMv = ((match6 != null && match6.Success && int.TryParse(match6.Groups[1].Value, out result32)) ? Math.Max(result32, num289 + 1) : (num289 + 1));
					string curve = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PZ(), list61.Where<(int, int)>(((int Khz, int Mv) tuple89) => refMv - tuple89.Mv > 0).Select<(int, int), string>(delegate((int Khz, int Mv) tuple89)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler74 = new DefaultInterpolatedStringHandler(1, 2);
						defaultInterpolatedStringHandler74.AppendFormatted(tuple89.Khz);
						defaultInterpolatedStringHandler74.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
						defaultInterpolatedStringHandler74.AppendFormatted(refMv - tuple89.Mv);
						return defaultInterpolatedStringHandler74.ToStringAndClear();
					}));
					Match match7 = array9.Select((string l) => rxDv.Match(l)).FirstOrDefault((Match m) => m.Success);
					double result33;
					int floor = ((match7 != null && match7.Success && double.TryParse(match7.Groups[1].Value.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out result33)) ? ((int)Math.Ceiling(result33)) : 0);
					int coreBase = shippedUv;
					(int, int, int, int, int) tuple111 = LadderOracle.DeriveLevelValues(3, coreBase, shippedUv, 0, curve, isOverdriveN: false, 0, 0, floor);
					(int, int, int, int, int) tuple112 = LadderOracle.DeriveLevelValues(2, coreBase, shippedUv, 0, curve, isOverdriveN: false, 0, 0, floor);
					(int, int, int, int, int) tuple113 = LadderOracle.DeriveLevelValues(1, coreBase, shippedUv, 0, curve, isOverdriveN: false, 0, 0, floor);
					int? value129 = LadderOracle.CurveDropAt(curve, tuple111.Item2);
					int? value130 = LadderOracle.CurveDropAt(curve, tuple112.Item2);
					int? value131 = LadderOracle.CurveDropAt(curve, tuple113.Item2);
					List<GpuTuneService.TuneViolation> source = GpuTuneService.CheckInvariants(new GpuTuneService.TuneSnapshot(IsOverdriveN: false, coreBase, shippedUv, 0, curve, floor, 0, FanPinHeld: true, 0f, 0f));
					bool flag90 = !source.Any((GpuTuneService.TuneViolation x) => x.Rule == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXJ());
					bool flag91 = !source.Any((GpuTuneService.TuneViolation x) => x.Rule == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adp());
					R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEY() + fileName, flag90 == value129.HasValue && flag91 == (value130.HasValue && value131.HasValue), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEy());
					(int, int, int, int, int)[] array11 = new int[3] { 3, 2, 1 }.Select((int l) => GpuTuneService.DeriveLevelValues(l, coreBase, shippedUv, 0, curve, isOverdriveN: false, 0, 0, floor)).ToArray();
					(int, int, int, int, int)[] array12 = new int[3] { 3, 2, 1 }.Select((int l) => LadderOracle.DeriveLevelValues(l, coreBase, shippedUv, 0, curve, isOverdriveN: false, 0, 0, floor)).ToArray();
					bool num290 = array11.SequenceEqual(array12);
					string text151 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEZ() + fileName;
					bool pass10 = num290;
					string value132;
					if (!num290)
					{
						value132 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEz() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), array11.Select(delegate((int CoreKhz, int UvOffKhz, int AmdUvMv, int McLockMhz, int McOffKhz) tuple89)
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler73 = new DefaultInterpolatedStringHandler(3, 2);
							defaultInterpolatedStringHandler73.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cx());
							defaultInterpolatedStringHandler73.AppendFormatted(tuple89.CoreKhz / 1000);
							defaultInterpolatedStringHandler73.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
							defaultInterpolatedStringHandler73.AppendFormatted(tuple89.UvOffKhz / 1000);
							defaultInterpolatedStringHandler73.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
							return defaultInterpolatedStringHandler73.ToStringAndClear();
						})) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeA() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), array12.Select(delegate((int CoreKhz, int UvOffKhz, int AmdUvMv, int McLockMhz, int McOffKhz) tuple89)
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler72 = new DefaultInterpolatedStringHandler(3, 2);
							defaultInterpolatedStringHandler72.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cx());
							defaultInterpolatedStringHandler72.AppendFormatted(tuple89.CoreKhz / 1000);
							defaultInterpolatedStringHandler72.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
							defaultInterpolatedStringHandler72.AppendFormatted(tuple89.UvOffKhz / 1000);
							defaultInterpolatedStringHandler72.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
							return defaultInterpolatedStringHandler72.ToStringAndClear();
						})) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aea();
					}
					else
					{
						handler = new DefaultInterpolatedStringHandler(59, 3);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeB());
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
						handler.AppendFormatted(array11[0].Item1 / 1000);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
						handler.AppendFormatted(array11[1].Item1 / 1000);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
						handler.AppendFormatted(array11[2].Item1 / 1000);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
						value132 = handler.ToStringAndClear();
					}
					R(text151, pass10, value132);
					bool flag92 = array9.Any((string l) => l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyH()));
					if (!value129.HasValue)
					{
						num253++;
					}
					string text152 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeC() + fileName;
					bool hasValue = value129.HasValue;
					string value133;
					if (!value129.HasValue)
					{
						handler = new DefaultInterpolatedStringHandler(124, 2);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aec());
						handler.AppendFormatted(tuple111.Item2 / 1000);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeD());
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aed());
						handler.AppendFormatted(list61.Count);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeE());
						value133 = handler.ToStringAndClear();
					}
					else
					{
						handler = new DefaultInterpolatedStringHandler(55, 2);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aee());
						handler.AppendFormatted(value129);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeF());
						handler.AppendFormatted(tuple111.Item2 / 1000);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
						value133 = handler.ToStringAndClear();
					}
					R(text152, hasValue, value133);
					if (!value130.HasValue || !value131.HasValue)
					{
						if (flag92)
						{
							handler = new DefaultInterpolatedStringHandler(18, 4);
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aef());
							handler.AppendFormatted(tuple112.Item2 / 1000);
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeG());
							string value134;
							if (value130.HasValue)
							{
								int valueOrDefault4 = value130.GetValueOrDefault();
								value134 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw() + valueOrDefault4 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz();
							}
							else
							{
								value134 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeg();
							}
							handler.AppendFormatted(value134);
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeH());
							handler.AppendFormatted(tuple113.Item2 / 1000);
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeG());
							string value135;
							if (value131.HasValue)
							{
								int valueOrDefault5 = value131.GetValueOrDefault();
								value135 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw() + valueOrDefault5 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz();
							}
							else
							{
								value135 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeg();
							}
							handler.AppendFormatted(value135);
							string text153 = handler.ToStringAndClear();
							if (dictionary.TryGetValue(fileName, out var value136) && value136.Item1 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adn())
							{
								list58.Add((fileName, text153, value136.Item2, value136.Item3));
							}
							else
							{
								num254++;
								R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeh() + fileName, pass: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeI() + text153 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aei());
							}
						}
						else
						{
							num255++;
							handler = new DefaultInterpolatedStringHandler(60, 1);
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeJ());
							handler.AppendFormatted<string>(fileName, -40);
							handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aej());
							Console.WriteLine(handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeK());
						}
					}
					else
					{
						hashSet2.Add(fileName);
						string text154 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeh() + fileName;
						handler = new DefaultInterpolatedStringHandler(49, 2);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aek());
						handler.AppendFormatted(value130);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeL());
						handler.AppendFormatted(value131);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
						R(text154, pass: true, handler.ToStringAndClear());
					}
					bool num291 = tuple111.Item2 >= tuple112.Item2 && tuple112.Item2 >= tuple113.Item2 && tuple113.Item2 > 0 && tuple111.Item1 >= tuple112.Item1 && tuple112.Item1 >= tuple113.Item1 && tuple113.Item1 > 0;
					string text155 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ael() + fileName;
					bool pass11 = num291;
					string value137;
					if (!num291)
					{
						handler = new DefaultInterpolatedStringHandler(61, 6);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeM());
						handler.AppendFormatted(tuple111.Item2 / 1000);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
						handler.AppendFormatted(tuple112.Item2 / 1000);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
						handler.AppendFormatted(tuple113.Item2 / 1000);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aem());
						handler.AppendFormatted(tuple111.Item1 / 1000);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
						handler.AppendFormatted(tuple112.Item1 / 1000);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
						handler.AppendFormatted(tuple113.Item1 / 1000);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
						value137 = handler.ToStringAndClear();
					}
					else
					{
						handler = new DefaultInterpolatedStringHandler(55, 8);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeN());
						handler.AppendFormatted(tuple111.Item2 / 1000);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
						handler.AppendFormatted(tuple112.Item2 / 1000);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
						handler.AppendFormatted(tuple113.Item2 / 1000);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aen());
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeO());
						handler.AppendFormatted(tuple111.Item1 / 1000);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
						handler.AppendFormatted(tuple112.Item1 / 1000);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
						handler.AppendFormatted(tuple113.Item1 / 1000);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
						handler.AppendFormatted(list61.Count);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeP());
						handler.AppendFormatted(floor);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEd());
						value137 = handler.ToStringAndClear();
					}
					R(text155, pass11, value137);
					if (value129.HasValue)
					{
						int valueOrDefault6 = value129.GetValueOrDefault();
						if (value130.HasValue)
						{
							int valueOrDefault7 = value130.GetValueOrDefault();
							if (floor > 0 && valueOrDefault6 - valueOrDefault7 < floor)
							{
								num249++;
								handler = new DefaultInterpolatedStringHandler(103, 3);
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aep());
								handler.AppendFormatted<string>(fileName, -44);
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeQ());
								handler.AppendFormatted(valueOrDefault6 - valueOrDefault7);
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeq());
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeR());
								handler.AppendFormatted(floor);
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aer());
								Console.WriteLine(handler.ToStringAndClear());
							}
						}
					}
				}
				if (!array9.Any((string l) => l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyh())))
				{
					num242++;
					continue;
				}
				List<float?> list62 = array9.SelectMany((string l) => ((IEnumerable<Match>)rxFan.Matches(l)).Select((Func<Match, float?>)((Match m) => float.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture)))).ToList();
				if (list62.Count > 0)
				{
					num240++;
					bool num292 = list62.Any((float? num198) => num198.HasValue);
					bool flag93 = list62.Any((float? num198) => num198.HasValue && num198.GetValueOrDefault() > 0f);
					if (num292 && !flag93)
					{
						num243++;
					}
					string text156 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeS() + fileName;
					bool pass12 = num292;
					string value138;
					if (!flag93)
					{
						handler = new DefaultInterpolatedStringHandler(61, 1);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aes());
						handler.AppendFormatted(list62.Count);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeT());
						value138 = handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aet();
					}
					else
					{
						value138 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeU();
					}
					R(text156, pass12, value138);
				}
				bool flag94 = array9.Any((string l) => rxPower.IsMatch(l) && !l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyR()));
				foreach (Match item108 in array9.SelectMany((string l) => rxBurn.Matches(l).Cast<Match>()))
				{
					num241++;
					double num293 = double.Parse(item108.Groups[1].Value, CultureInfo.InvariantCulture);
					double num294 = double.Parse(item108.Groups[2].Value, CultureInfo.InvariantCulture);
					int? value139 = ((item108.Groups[3].Value.Length > 0) ? new int?(int.Parse(item108.Groups[3].Value)) : null);
					bool flag95 = flag94 || num293 > 0.0 || num294 > 0.0;
					bool num295 = (!value139.HasValue || value139.GetValueOrDefault() >= 90) && (!flag95 || (num294 > 0.0 && (num293 <= 0.0 || num294 >= num293 * 0.9)));
					bool flag96 = (!value139.HasValue || value139.GetValueOrDefault() >= 90) && num294 > 0.0 && (num293 <= 0.0 || num294 >= num293 * 0.9);
					if (num295 && !flag96)
					{
						num243++;
					}
					string text157 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeu() + fileName;
					bool pass13 = num295;
					string value140;
					if (!flag96)
					{
						handler = new DefaultInterpolatedStringHandler(35, 4);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeV());
						handler.AppendFormatted(num293, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aev());
						handler.AppendFormatted(num294, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeW());
						handler.AppendFormatted(value139);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aew());
						handler.AppendFormatted(flag95 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeX());
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti());
						value140 = handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aex();
					}
					else
					{
						handler = new DefaultInterpolatedStringHandler(28, 3);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeY());
						handler.AppendFormatted(num293, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aev());
						handler.AppendFormatted(num294, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeW());
						handler.AppendFormatted(value139);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aey());
						value140 = handler.ToStringAndClear();
					}
					R(text157, pass13, value140);
				}
				if (RowTotal() == num264)
				{
					list59.Add(Path.GetFileName(item103));
				}
			}
			if (list59.Count > 0)
			{
				handler = new DefaultInterpolatedStringHandler(50, 2);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeZ());
				handler.AppendFormatted(list59.Count);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aez());
				handler.AppendFormatted(num239);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFA());
				Console.WriteLine(handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFa());
				foreach (string item109 in list59.Take(15))
				{
					Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFB() + item109);
				}
				if (list59.Count > 15)
				{
					handler = new DefaultInterpolatedStringHandler(18, 1);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFb());
					handler.AppendFormatted(list59.Count - 15);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFC());
					Console.WriteLine(handler.ToStringAndClear());
				}
			}
			else
			{
				handler = new DefaultInterpolatedStringHandler(54, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFc());
				handler.AppendFormatted(num239);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFD());
				Console.WriteLine(handler.ToStringAndClear());
			}
			foreach (var item110 in list58)
			{
				string item57 = item110.Item1;
				string item58 = item110.Item2;
				string item59 = item110.Item3;
				string item60 = item110.Item4;
				bool num296 = string.Equals(item58.Trim(), item59.Trim(), StringComparison.Ordinal);
				if (!num296)
				{
					num254++;
				}
				string text158 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeh() + item57;
				bool pass14 = num296;
				string value141;
				if (!num296)
				{
					handler = new DefaultInterpolatedStringHandler(136, 2);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFd());
					handler.AppendFormatted(item59);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFE());
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cx());
					handler.AppendFormatted(item58);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFe());
					value141 = handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFF();
				}
				else
				{
					handler = new DefaultInterpolatedStringHandler(153, 2);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFf());
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cx());
					handler.AppendFormatted(item59);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFG());
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFg());
					handler.AppendFormatted(item60);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					value141 = handler.ToStringAndClear();
				}
				R(text158, pass14, value141);
			}
			foreach (var (text159, text160) in list57)
			{
				if (dictionary2.TryGetValue(text159, out var value142) && text160.Contains(value142.Item1))
				{
					bool num297 = string.Equals(text160.Trim(), value142.Item2.Trim(), StringComparison.Ordinal);
					if (num297 && value142.Item4)
					{
						num261++;
					}
					string text161 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFH() + text159;
					bool pass15 = num297;
					string value143;
					if (!num297)
					{
						handler = new DefaultInterpolatedStringHandler(57, 2);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFh());
						handler.AppendFormatted(value142.Item2);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFI());
						handler.AppendFormatted(text160);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFi());
						value143 = handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFJ();
					}
					else
					{
						handler = new DefaultInterpolatedStringHandler(92, 3);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFj());
						handler.AppendFormatted(text160);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFK());
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFk());
						handler.AppendFormatted(value142.Item4 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEk() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEK());
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
						handler.AppendFormatted(value142.Item3);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
						value143 = handler.ToStringAndClear();
					}
					R(text161, pass15, value143);
				}
				else
				{
					R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFH() + text159, pass: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFL() + text160 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFl());
				}
			}
			handler = new DefaultInterpolatedStringHandler(48, 2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFM());
			handler.AppendFormatted(num256);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFm());
			handler.AppendFormatted(num257);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFN());
			string text162 = handler.ToStringAndClear();
			string text163;
			if (num260 <= 0)
			{
				text163 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			else
			{
				handler = new DefaultInterpolatedStringHandler(55, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rS());
				handler.AppendFormatted(num260);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFn());
				text163 = handler.ToStringAndClear();
			}
			string text164;
			if (num259 <= 0)
			{
				text164 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			else
			{
				handler = new DefaultInterpolatedStringHandler(27, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rS());
				handler.AppendFormatted(num259);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFO());
				text164 = handler.ToStringAndClear();
			}
			Console.WriteLine(text162 + text163 + text164 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFo());
			foreach (string item111 in list53)
			{
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFP() + item111, pass: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFp());
			}
			if (list54.Count > 0)
			{
				handler = new DefaultInterpolatedStringHandler(51, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFQ());
				handler.AppendFormatted(list54.Count);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFq());
				Console.WriteLine(handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFR());
				foreach (string item112 in list54)
				{
					Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFB() + item112);
				}
			}
			if (num258 > 0)
			{
				handler = new DefaultInterpolatedStringHandler(68, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFQ());
				handler.AppendFormatted(num258);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFr());
				Console.WriteLine(handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFS());
				foreach (string item113 in list55.Take(8))
				{
					Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFB() + item113);
				}
			}
			handler = new DefaultInterpolatedStringHandler(65, 1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFs());
			handler.AppendFormatted(num263);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFT());
			Console.WriteLine(handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFt());
			handler = new DefaultInterpolatedStringHandler(58, 1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFQ());
			handler.AppendFormatted(list57.Count);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFU());
			Console.WriteLine(handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFu());
			handler = new DefaultInterpolatedStringHandler(145, 7);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFV());
			handler.AppendFormatted(num239);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFv());
			handler.AppendFormatted(num244);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFW());
			handler.AppendFormatted(num245);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFw());
			handler.AppendFormatted(num248);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFX());
			handler.AppendFormatted(num240);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFx());
			handler.AppendFormatted(num241);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFY());
			handler.AppendFormatted(num242);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFy());
			Console.WriteLine(handler.ToStringAndClear());
			if (num252 > 0)
			{
				handler = new DefaultInterpolatedStringHandler(66, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFQ());
				handler.AppendFormatted(num252);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFZ());
				Console.WriteLine(handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFz());
				foreach (string item114 in list56.Take(20))
				{
					Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFB() + item114);
				}
				if (list56.Count > 20)
				{
					handler = new DefaultInterpolatedStringHandler(18, 1);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFb());
					handler.AppendFormatted(list56.Count - 20);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFC());
					Console.WriteLine(handler.ToStringAndClear());
				}
			}
			if (num251 > 0)
			{
				handler = new DefaultInterpolatedStringHandler(68, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFQ());
				handler.AppendFormatted(num251);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afA());
				Console.WriteLine(handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afa());
			}
			if (num253 > 0)
			{
				handler = new DefaultInterpolatedStringHandler(66, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeZ());
				handler.AppendFormatted(num253);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afB());
				Console.WriteLine(handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afb());
			}
			if (num254 > 0)
			{
				handler = new DefaultInterpolatedStringHandler(68, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeZ());
				handler.AppendFormatted(num254);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afC());
				Console.WriteLine(handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afc());
			}
			if (num255 > 0)
			{
				handler = new DefaultInterpolatedStringHandler(66, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFQ());
				handler.AppendFormatted(num255);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afD());
				Console.WriteLine(handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afd());
			}
			if (num246 > 0)
			{
				handler = new DefaultInterpolatedStringHandler(67, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFQ());
				handler.AppendFormatted(num246);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afE());
				Console.WriteLine(handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afe());
			}
			if (num249 > 0)
			{
				handler = new DefaultInterpolatedStringHandler(68, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFQ());
				handler.AppendFormatted(num249);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afF());
				Console.WriteLine(handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aff());
			}
			if (num250 > 0)
			{
				handler = new DefaultInterpolatedStringHandler(76, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFQ());
				handler.AppendFormatted(num250);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afG());
				Console.WriteLine(handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afg());
			}
			if (num247 > 0)
			{
				handler = new DefaultInterpolatedStringHandler(68, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFQ());
				handler.AppendFormatted(num247);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afH());
				Console.WriteLine(handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afh());
			}
			string value144;
			if (num243 <= 0)
			{
				value144 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afI();
			}
			else
			{
				handler = new DefaultInterpolatedStringHandler(75, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFQ());
				handler.AppendFormatted(num243);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afi());
				value144 = handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afJ();
			}
			Console.WriteLine(value144);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afj());
			foreach (KeyValuePair<string, int> item115 in rCats.OrderBy((KeyValuePair<string, int> keyValuePair) => keyValuePair.Key))
			{
				handler = new DefaultInterpolatedStringHandler(6, 2);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afK());
				handler.AppendFormatted<string>(item115.Key, -30);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				handler.AppendFormatted(item115.Value);
				Console.WriteLine(handler.ToStringAndClear());
			}
			array5 = new string[9]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afk(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afL(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afl(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afM(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adn(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afm(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afN(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afn(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afO()
			};
			array6 = array5;
			foreach (string text165 in array6)
			{
				if (!rCats.ContainsKey(text165))
				{
					rFails++;
					handler = new DefaultInterpolatedStringHandler(66, 1);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afo());
					handler.AppendFormatted<string>(text165, -52);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afP());
					Console.WriteLine(handler.ToStringAndClear());
				}
			}
			string value145;
			if (rFails != 0)
			{
				handler = new DefaultInterpolatedStringHandler(92, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afp());
				handler.AppendFormatted(rFails);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afQ());
				value145 = handler.ToStringAndClear();
			}
			else
			{
				string text166 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afq();
				string text167;
				if (num261 <= 0)
				{
					text167 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				}
				else
				{
					handler = new DefaultInterpolatedStringHandler(58, 1);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afR());
					handler.AppendFormatted(num261);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afr());
					text167 = handler.ToStringAndClear();
				}
				value145 = text166 + text167;
			}
			Console.WriteLine(value145);
			Environment.Exit((rFails != 0) ? 1 : 0);
			return;
		}
		int wFails;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afS())
		{
			wFails = 0;
			string[] array13 = new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afs() };
			string[] array14 = Array.Empty<string>();
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afT());
			P(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aft(), gateOpen: false, array13, array14, reassert: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afU());
			P(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afu(), gateOpen: false, array13, array14, reassert: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afV());
			W(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afv(), WindowsBlockService.ShouldEnforceCards(gamingEnabled: true, inGame: false, alwaysOn: false), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afW());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afw());
			P(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afX(), gateOpen: true, array13, array14, reassert: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afx());
			P(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afY(), gateOpen: false, array13, array13, reassert: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afy());
			P(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afZ(), gateOpen: false, array13, array13, reassert: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afz());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGA());
			W(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGa(), WindowsBlockService.ShouldEnforceCards(gamingEnabled: true, inGame: false, alwaysOn: true), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGB());
			P(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGb(), gateOpen: true, array13, array14, reassert: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGC());
			W(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGc(), WindowsBlockService.ShouldEnforceCards(gamingEnabled: false, inGame: true, alwaysOn: true), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGD());
			W(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGd(), WindowsBlockService.ShouldEnforceCards(gamingEnabled: false, inGame: true, alwaysOn: false), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGE());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGe());
			P(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGF(), gateOpen: false, array13, array13, reassert: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGf());
			P(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGG(), gateOpen: true, array13, array13, reassert: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGg());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGH());
			P(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGh(), gateOpen: true, array13, array13, reassert: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGI());
			P(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGi(), gateOpen: true, array13, array13, reassert: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGJ());
			P(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGj(), gateOpen: true, array14, array13, reassert: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGK());
			P(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGk(), gateOpen: true, array14, array14, reassert: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGL());
			string value146;
			if (wFails != 0)
			{
				handler = new DefaultInterpolatedStringHandler(30, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGl());
				handler.AppendFormatted(wFails);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
				value146 = handler.ToStringAndClear();
			}
			else
			{
				value146 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGM();
			}
			Console.WriteLine(value146);
			Environment.Exit((wFails != 0) ? 1 : 0);
			return;
		}
		int sFails2;
		string value147;
		int num298;
		(int, int)? tuple115;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGm())
		{
			sFails2 = 0;
			value147 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGN();
			tuple115 = FanScanRules.ProbePair(68.0, 56.0, 86);
			if (tuple115.HasValue)
			{
				(int, int) valueOrDefault8 = tuple115.GetValueOrDefault();
				if (valueOrDefault8.Item1 == 30)
				{
					num298 = ((valueOrDefault8.Item2 == 90) ? 1 : 0);
					goto IL_202c5;
				}
			}
			num298 = 0;
			goto IL_202c5;
		}
		int fFails;
		Func<string, List<(int, int)>> func30;
		List<(int, int)> list63;
		string value148;
		int num299;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahS())
		{
			fFails = 0;
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahs(), Readable(70f), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahT());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aht(), Readable(50f), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahU());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahu(), Readable(38f), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahV());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahv(), Readable(null), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahW());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahw(), Readable(0f), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahX());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahx(), Readable(7f), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahY());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahy(), GpuFanCurveService.FanStartOffered(isAmd: true, isOverdriveN: true), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahZ());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahz(), GpuFanCurveService.FanStartOffered(isAmd: true, isOverdriveN: false), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIA());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIa(), GpuFanCurveService.FanStartOffered(isAmd: false, isOverdriveN: false), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIB());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIb(), GpuFanCurveService.FanStartOffered(isAmd: false, isOverdriveN: true), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIC());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIc(), GpuFanCurveService.FanOfferedForPage(isAmd: true, null), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aID());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aId(), GpuFanCurveService.FanOfferedForPage(isAmd: true, true), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIE());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIe(), GpuFanCurveService.FanOfferedForPage(isAmd: true, false), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIF());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIf(), GpuFanCurveService.FanOfferedForVendor(GpuVendor.Intel), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIG());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIg(), GpuFanCurveService.FanOfferedForVendor(GpuVendor.Unknown), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIH());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIh(), GpuFanCurveService.FanOfferedForVendor(GpuVendor.Nvidia), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aII());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIi(), GpuFanCurveService.FanOfferedForVendor(GpuVendor.Amd), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIJ());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIj(), GpuFanCurveService.StructurallyUnsupported(controlSupported: false, amdWriteBlocked: false, fanOwnedByVendorTool: false), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIK());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIk(), GpuFanCurveService.StructurallyUnsupported(controlSupported: false, amdWriteBlocked: true, fanOwnedByVendorTool: false), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIL());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIl(), GpuFanCurveService.StructurallyUnsupported(controlSupported: false, amdWriteBlocked: false, fanOwnedByVendorTool: true), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIM());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIm(), GpuFanCurveService.StructurallyUnsupported(controlSupported: true, amdWriteBlocked: false, fanOwnedByVendorTool: false), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIN());
			func30 = AmdGpuService.ParseFanSnapshot;
			string arg = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIn();
			list63 = func30(arg);
			value148 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIO();
			if (list63 != null && list63.Count == 11)
			{
				(int, int) tuple116 = list63[0];
				if (tuple116.Item1 == 15 && tuple116.Item2 == 1)
				{
					tuple116 = list63[list63.Count - 1];
					num299 = ((tuple116.Item1 == 28 && tuple116.Item2 == 79) ? 1 : 0);
					goto IL_1f4bb;
				}
			}
			num299 = 0;
			goto IL_1f4bb;
		}
		int bFails2;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIT())
		{
			bFails2 = 0;
			R2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIt(), Blocks(52L, 350, 3379L), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIU());
			R2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIu(), Blocks(52L, 350, 1400L), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIV());
			R2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIv(), Blocks(52L, 290, 650L), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIW());
			R2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIw(), Blocks(52L, 350, 650L), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIX());
			R2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIx(), Blocks(52L, 350, 500L), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIY());
			R2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIy(), Blocks(1200L, 350, 3300L), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIZ());
			R2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIz(), Blocks(825L, 350, 3300L), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiA());
			R2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aia(), Blocks(826L, 350, 3300L), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiB());
			R2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aib(), Blocks(52L, 350, 0L), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiC());
			R2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aic(), Blocks(1500L, 350, 1000L), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiD());
			string value149;
			if (bFails2 != 0)
			{
				handler = new DefaultInterpolatedStringHandler(28, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aid());
				handler.AppendFormatted(bFails2);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
				value149 = handler.ToStringAndClear();
			}
			else
			{
				value149 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiE();
			}
			Console.WriteLine(value149);
			Environment.Exit((bFails2 != 0) ? 1 : 0);
			return;
		}
		int vFails;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aie())
		{
			vFails = 0;
			V(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiF(), BoundaryUnknown(180000, 240000, 60000, 480000), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aif());
			V(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiG(), BoundaryUnknown(480000, 480000, 60000, 480000), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aig());
			V(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiH(), BoundaryUnknown(0, 60000, 60000, 480000), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aih());
			N(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiI(), ApplyOrDrop(153000, 2.4), 153000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aii());
			N(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiJ(), ApplyOrDrop(153000, -1.4), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aij());
			N(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiK(), ApplyOrDrop(153000, 0.3), 153000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aik());
			N(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiL(), ApplyOrDrop(153000, -0.4), 153000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ail());
			string value150;
			if (vFails != 0)
			{
				handler = new DefaultInterpolatedStringHandler(30, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiM());
				handler.AppendFormatted(vFails);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
				value150 = handler.ToStringAndClear();
			}
			else
			{
				value150 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aim();
			}
			Console.WriteLine(value150);
			Environment.Exit((vFails != 0) ? 1 : 0);
			return;
		}
		int gFails;
		string[] sys;
		Func<string, bool> exists;
		Dictionary<string, UserGameLibrary.FolderShape> shapes;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiN())
		{
			gFails = 0;
			sys = new string[7]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ain(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiO(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aio(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiP(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aip(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiQ(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiq()
			};
			HashSet<string> real = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiR(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.air(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiS(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiQ(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiq(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ain(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aio(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ais(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiT(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ait(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiU(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiu(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiV()
			};
			exists = (string item38) => real.Contains(item38);
			shapes = new Dictionary<string, UserGameLibrary.FolderShape>(StringComparer.OrdinalIgnoreCase)
			{
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiR()] = new UserGameLibrary.FolderShape(4, HasExe: true, HasGameInternals: false),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.air()] = new UserGameLibrary.FolderShape(3, HasExe: true, HasGameInternals: false),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ais()] = new UserGameLibrary.FolderShape(1, HasExe: false, HasGameInternals: true),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiV()] = new UserGameLibrary.FolderShape(6, HasExe: false, HasGameInternals: true),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiT()] = new UserGameLibrary.FolderShape(12, HasExe: false, HasGameInternals: false),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiS()] = new UserGameLibrary.FolderShape(6, HasExe: false, HasGameInternals: false),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ait()] = new UserGameLibrary.FolderShape(3, HasExe: false, HasGameInternals: false),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiU()] = new UserGameLibrary.FolderShape(5, HasExe: false, HasGameInternals: false),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiu()] = new UserGameLibrary.FolderShape(3, HasExe: false, HasGameInternals: false)
			};
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiv(), Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiR(), Array.Empty<string>()) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiW());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiw(), Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiX(), Array.Empty<string>()) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aix());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiY(), Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.air(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiR() }) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiy());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiZ(), Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ais(), Array.Empty<string>()) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiz());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJA(), Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJa(), Array.Empty<string>()) != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJB());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJb(), Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJC(), Array.Empty<string>()) != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJc());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJD(), Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ain(), Array.Empty<string>()) != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJd());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJE(), Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aio(), Array.Empty<string>()) != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJe());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJF(), Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiq(), Array.Empty<string>()) != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJf());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJG(), Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiQ(), Array.Empty<string>()) != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJg());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJH(), Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJh(), Array.Empty<string>()) != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJI());
			string text168 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJi();
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJJ(), Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiT(), Array.Empty<string>()) == text168, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJj());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJK(), Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiS(), Array.Empty<string>()) == text168, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJk());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJL(), Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ait(), Array.Empty<string>()) == text168, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJl());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJM(), Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiU(), Array.Empty<string>()) == text168, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJm());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJN(), Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiR(), Array.Empty<string>()) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJn());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJO(), Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ais(), Array.Empty<string>()) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJo());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJP(), Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiV(), Array.Empty<string>()) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJp());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJQ(), Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiu(), Array.Empty<string>()) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJq());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJR(), Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.air(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.air() }) != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJr());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJS(), Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJs(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.air() }) != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJT());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJt(), Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiR(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiS() }) != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJU());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJu(), Reject(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiS(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.air() }) != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJV());
			List<UserGameFolder> games = new List<UserGameFolder>
			{
				new UserGameFolder
				{
					Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJv(),
					Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJW(),
					Path = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiR()
				},
				new UserGameFolder
				{
					Id = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJw(),
					Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJX(),
					Path = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.air()
				}
			};
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJx(), UserGameLibrary.Find(games, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJY())?.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJy());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJZ(), UserGameLibrary.Find(games, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJz())?.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajA());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aja(), UserGameLibrary.Find(games, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajB())?.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajb());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajC(), UserGameLibrary.Find(games, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajc()) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajD());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajd(), UserGameLibrary.Find(games, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajE()) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aje());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajF(), UserGameLibrary.Find(new List<UserGameFolder>(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJY()) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajf());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajG(), UserGameLibrary.Find(games, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajg());
			G2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajH(), UserGameLibrary.SuggestName(UserGameLibrary.Normalize(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aiX())) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajh());
			string value151;
			if (gFails != 0)
			{
				handler = new DefaultInterpolatedStringHandler(32, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajI());
				handler.AppendFormatted(gFails);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
				value151 = handler.ToStringAndClear();
			}
			else
			{
				value151 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aji();
			}
			Console.WriteLine(value151);
			Environment.Exit((gFails != 0) ? 1 : 0);
			return;
		}
		if (args.Length >= 2 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajJ())
		{
			string text169 = args[1];
			int result34 = 0;
			int result35 = 1;
			string text170 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			float num300 = 96f;
			bool flag97 = false;
			float num301 = 1f;
			bool overlayShowFps3 = true;
			bool flag98 = true;
			string text171 = null;
			string text172 = null;
			string text173 = null;
			string text174 = null;
			string text175 = null;
			string text176 = null;
			bool flag99 = true;
			bool flag100 = false;
			bool flag101 = false;
			int num302 = 88;
			int num303 = 100;
			bool overlayTextShadow = true;
			float result36 = 24.6f;
			float result37 = 1.2f;
			for (int num304 = 2; num304 < args.Length - 1; num304++)
			{
				if (args[num304] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajj())
				{
					int.TryParse(args[num304 + 1], out result34);
				}
				if (args[num304] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajK())
				{
					int.TryParse(args[num304 + 1], out result35);
				}
				if (args[num304] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajk())
				{
					text170 = args[num304 + 1];
				}
				if (args[num304] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajL())
				{
					flag97 = args[num304 + 1] != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs();
				}
				if (args[num304] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajl())
				{
					overlayShowFps3 = args[num304 + 1] != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs();
				}
				if (args[num304] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajM())
				{
					float.TryParse(args[num304 + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out result36);
				}
				if (args[num304] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajm())
				{
					float.TryParse(args[num304 + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out result37);
				}
				if (args[num304] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajN())
				{
					flag98 = args[num304 + 1] != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs();
				}
				if (args[num304] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajn())
				{
					text171 = args[num304 + 1];
				}
				if (args[num304] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajO())
				{
					text172 = args[num304 + 1];
				}
				if (args[num304] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajo())
				{
					flag99 = args[num304 + 1] != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs();
				}
				if (args[num304] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajP())
				{
					flag100 = args[num304 + 1] != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs();
				}
				if (args[num304] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acY())
				{
					overlayTextShadow = args[num304 + 1] != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs();
				}
				if (args[num304] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajp())
				{
					flag101 = args[num304 + 1] != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs();
				}
				if (args[num304] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajQ() && int.TryParse(args[num304 + 1], out var result38))
				{
					num302 = Math.Clamp(result38, 0, 100);
				}
				if (args[num304] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajq() && int.TryParse(args[num304 + 1], out var result39))
				{
					num303 = Math.Clamp(result39, 0, 100);
				}
				if (args[num304] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajR())
				{
					text173 = args[num304 + 1];
				}
				if (args[num304] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajr())
				{
					text174 = args[num304 + 1];
				}
				if (args[num304] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajS())
				{
					text175 = args[num304 + 1];
				}
				if (args[num304] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajs())
				{
					text176 = args[num304 + 1];
				}
				if (args[num304] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajT() && float.TryParse(args[num304 + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result40) && result40 >= 0.5f && result40 <= 3f)
				{
					num301 = result40;
				}
				if (args[num304] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajt() && float.TryParse(args[num304 + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result41) && result41 >= 48f && result41 <= 960f)
				{
					num300 = result41;
				}
			}
			OverlayWindow.RenderDpi = num300;
			AgentSettings st = new AgentSettings
			{
				OverlayShowFps = overlayShowFps3,
				OverlayShowFrameTime = flag98,
				OverlayShowLow1 = flag98,
				OverlayShowSparkline = flag98,
				OverlayShowGpuTemp = true,
				OverlayShowGpuLoad = true,
				OverlayShowGpuClock = true,
				OverlayShowCpuTemp = true,
				OverlayShowCpuLoad = true,
				OverlayShowRam = true,
				OverlayShowNetDown = true,
				OverlayShowNetUp = true,
				OverlayGraphLine = true,
				OverlayLayoutStyle = result34,
				OverlaySize = result35,
				OverlayOpacity = num302,
				OverlayContentOpacity = num303,
				OverlayPreset = (text172 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU()),
				OverlayShowGroupNames = flag99,
				OverlayTempAlarm = flag100,
				UiTheme = (UiThemes.IsEdition(text172) ? text172 : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HE()),
				OverlayTextShadow = overlayTextShadow
			};
			if (text175 != null)
			{
				st.OverlayColumns = (from c in text175.Split('|')
					select c.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList()).ToList();
			}
			if (text176 != null)
			{
				st.OverlayRowOrder = text176.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
			}
			if (flag97)
			{
				st.OverlayShowGpuHotspot = true;
				st.OverlayShowGpuFanRpm = true;
				st.OverlayShowGpuMemClock = true;
				st.OverlayShowVramTemp = true;
				st.OverlayShowVram = true;
				st.OverlayShowGpuPower = true;
				st.OverlayShowCpuPower = true;
				st.OverlayShowCpuClock = true;
				st.OverlayShowNetDown = false;
				st.OverlayShowNetUp = false;
			}
			(string Key, Action<AgentSettings, bool> Set, Func<AgentSettings, bool> Get)[] array15 = new(string Key, Action<AgentSettings, bool> Set, Func<AgentSettings, bool> Get)[24]
			{
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SN(), delegate(AgentSettings agentSettings3, bool overlayShowFps2)
				{
					agentSettings3.OverlayShowFps = overlayShowFps2;
				}, (AgentSettings agentSettings3) => agentSettings3.OverlayShowFps),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aju(), delegate(AgentSettings agentSettings3, bool overlayShowFrameTime)
				{
					agentSettings3.OverlayShowFrameTime = overlayShowFrameTime;
				}, (AgentSettings agentSettings3) => agentSettings3.OverlayShowFrameTime),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajV(), delegate(AgentSettings agentSettings3, bool overlayShowLow)
				{
					agentSettings3.OverlayShowLow1 = overlayShowLow;
				}, (AgentSettings agentSettings3) => agentSettings3.OverlayShowLow1),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajv(), delegate(AgentSettings agentSettings3, bool overlayShowSparkline)
				{
					agentSettings3.OverlayShowSparkline = overlayShowSparkline;
				}, (AgentSettings agentSettings3) => agentSettings3.OverlayShowSparkline),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajW(), delegate(AgentSettings agentSettings3, bool overlayShowGpuTemp)
				{
					agentSettings3.OverlayShowGpuTemp = overlayShowGpuTemp;
				}, (AgentSettings agentSettings3) => agentSettings3.OverlayShowGpuTemp),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajw(), delegate(AgentSettings agentSettings3, bool overlayShowGpuHotspot)
				{
					agentSettings3.OverlayShowGpuHotspot = overlayShowGpuHotspot;
				}, (AgentSettings agentSettings3) => agentSettings3.OverlayShowGpuHotspot),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajX(), delegate(AgentSettings agentSettings3, bool overlayShowGpuLoad)
				{
					agentSettings3.OverlayShowGpuLoad = overlayShowGpuLoad;
				}, (AgentSettings agentSettings3) => agentSettings3.OverlayShowGpuLoad),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajx(), delegate(AgentSettings agentSettings3, bool overlayShowGpuClock)
				{
					agentSettings3.OverlayShowGpuClock = overlayShowGpuClock;
				}, (AgentSettings agentSettings3) => agentSettings3.OverlayShowGpuClock),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajY(), delegate(AgentSettings agentSettings3, bool overlayShowGpuMemClock)
				{
					agentSettings3.OverlayShowGpuMemClock = overlayShowGpuMemClock;
				}, (AgentSettings agentSettings3) => agentSettings3.OverlayShowGpuMemClock),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajy(), delegate(AgentSettings agentSettings3, bool overlayShowGpuFan)
				{
					agentSettings3.OverlayShowGpuFan = overlayShowGpuFan;
				}, (AgentSettings agentSettings3) => agentSettings3.OverlayShowGpuFan),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajZ(), delegate(AgentSettings agentSettings3, bool overlayShowGpuFanRpm)
				{
					agentSettings3.OverlayShowGpuFanRpm = overlayShowGpuFanRpm;
				}, (AgentSettings agentSettings3) => agentSettings3.OverlayShowGpuFanRpm),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajz(), delegate(AgentSettings agentSettings3, bool overlayShowGpuPower)
				{
					agentSettings3.OverlayShowGpuPower = overlayShowGpuPower;
				}, (AgentSettings agentSettings3) => agentSettings3.OverlayShowGpuPower),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKA(), delegate(AgentSettings agentSettings3, bool overlayShowGpuVolt)
				{
					agentSettings3.OverlayShowGpuVolt = overlayShowGpuVolt;
				}, (AgentSettings agentSettings3) => agentSettings3.OverlayShowGpuVolt),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa(), delegate(AgentSettings agentSettings3, bool overlayShowVram)
				{
					agentSettings3.OverlayShowVram = overlayShowVram;
				}, (AgentSettings agentSettings3) => agentSettings3.OverlayShowVram),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKB(), delegate(AgentSettings agentSettings3, bool overlayShowVramTemp)
				{
					agentSettings3.OverlayShowVramTemp = overlayShowVramTemp;
				}, (AgentSettings agentSettings3) => agentSettings3.OverlayShowVramTemp),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKb(), delegate(AgentSettings agentSettings3, bool overlayShowCpuTemp)
				{
					agentSettings3.OverlayShowCpuTemp = overlayShowCpuTemp;
				}, (AgentSettings agentSettings3) => agentSettings3.OverlayShowCpuTemp),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKC(), delegate(AgentSettings agentSettings3, bool overlayShowCpuLoad)
				{
					agentSettings3.OverlayShowCpuLoad = overlayShowCpuLoad;
				}, (AgentSettings agentSettings3) => agentSettings3.OverlayShowCpuLoad),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKc(), delegate(AgentSettings agentSettings3, bool overlayShowCpuClock)
				{
					agentSettings3.OverlayShowCpuClock = overlayShowCpuClock;
				}, (AgentSettings agentSettings3) => agentSettings3.OverlayShowCpuClock),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKD(), delegate(AgentSettings agentSettings3, bool overlayShowCpuPower)
				{
					agentSettings3.OverlayShowCpuPower = overlayShowCpuPower;
				}, (AgentSettings agentSettings3) => agentSettings3.OverlayShowCpuPower),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI(), delegate(AgentSettings agentSettings3, bool overlayShowRam)
				{
					agentSettings3.OverlayShowRam = overlayShowRam;
				}, (AgentSettings agentSettings3) => agentSettings3.OverlayShowRam),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKd(), delegate(AgentSettings agentSettings3, bool overlayShowNetDown)
				{
					agentSettings3.OverlayShowNetDown = overlayShowNetDown;
				}, (AgentSettings agentSettings3) => agentSettings3.OverlayShowNetDown),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKE(), delegate(AgentSettings agentSettings3, bool overlayShowNetUp)
				{
					agentSettings3.OverlayShowNetUp = overlayShowNetUp;
				}, (AgentSettings agentSettings3) => agentSettings3.OverlayShowNetUp),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKe(), delegate(AgentSettings agentSettings3, bool overlayShowClock)
				{
					agentSettings3.OverlayShowClock = overlayShowClock;
				}, (AgentSettings agentSettings3) => agentSettings3.OverlayShowClock),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKF(), delegate(AgentSettings agentSettings3, bool overlayShowSession)
				{
					agentSettings3.OverlayShowSession = overlayShowSession;
				}, (AgentSettings agentSettings3) => agentSettings3.OverlayShowSession)
			};
			if (text171 != null)
			{
				string text177 = text171.Trim();
				bool flag102 = string.Equals(text177, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE(), StringComparison.OrdinalIgnoreCase);
				bool flag103 = string.Equals(text177, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), StringComparison.OrdinalIgnoreCase);
				(string Key, Action<AgentSettings, bool> Set, Func<AgentSettings, bool> Get)[] array16 = array15;
				for (k = 0; k < array16.Length; k++)
				{
					array16[k].Item2(st, flag102);
				}
				if (!flag102 && !flag103)
				{
					array5 = text177.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
					array6 = array5;
					foreach (string text178 in array6)
					{
						string i = text178.ToLowerInvariant();
						int num305 = Array.FindIndex(array15, ((string Key, Action<AgentSettings, bool> Set, Func<AgentSettings, bool> Get) m) => m.Key == i);
						if (num305 < 0)
						{
							Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKf() + text178 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKG());
							Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKg() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), array15.Select(((string Key, Action<AgentSettings, bool> Set, Func<AgentSettings, bool> Get) m) => m.Key)));
							Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKH());
							Environment.ExitCode = 2;
							return;
						}
						array15[num305].Item2(st, arg2: true);
					}
				}
			}
			bool flag104 = flag97 || text171 != null;
			using OverlayWindow overlayWindow = new OverlayWindow();
			if (Math.Abs(num301 - 1f) > 0.001f)
			{
				overlayWindow.SetTestDpiScale(num301);
			}
			overlayWindow.ApplyPrefs(st);
			if (text173 != null && TimeSpan.TryParseExact(text173, new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKh(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rj()
			}, CultureInfo.InvariantCulture, out var result42))
			{
				TimeSpan? session = null;
				string[] array17 = (text174 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Split(':');
				k = array17.Length;
				if ((uint)(k - 1) <= 1u && int.TryParse(array17[0], out var result43))
				{
					session = TimeSpan.FromMinutes(result43) + ((array17.Length == 2 && int.TryParse(array17[1], out var result44)) ? TimeSpan.FromSeconds(result44) : TimeSpan.Zero);
				}
				overlayWindow.SetTestClock(DateTime.Today + result42, session);
			}
			float[] array18 = new float[24];
			for (int num306 = 0; num306 < array18.Length; num306++)
			{
				array18[num306] = 120f + (float)(num306 % 7) * 9f;
			}
			why19 = ((text170 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKI()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKj() : ((!(text170 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKi())) ? ((!(text170 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKJ())) ? null : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKk()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKK()));
			string text179 = why19;
			FpsMonitorService.LiveSample live = ((text179 == null) ? new FpsMonitorService.LiveSample(144.0, 6.9, 118.0, array18, Capturing: true) : new FpsMonitorService.LiveSample(null, null, null, Array.Empty<float>(), Capturing: false, text179));
			float? gpuTemp = (flag101 ? 88 : 61);
			float? cpuTemp = (flag101 ? 93 : 54);
			float? gpuClock = 2610f;
			float? gpuLoad = 78f;
			float? num307 = 31f;
			float? ram = 18.2f;
			float? ramTotalGb = 32f;
			float? netDownMbps = result36;
			float? netUpMbps = result37;
			float? gpuHotspot = (flag104 ? new float?(flag101 ? 101 : 74) : null);
			float? gpuFanRpm = (flag104 ? new float?(1420f) : null);
			float? num308 = (flag104 ? new float?(2518f) : null);
			float? gpuVramTemp = (flag104 ? new float?(flag101 ? 96 : 68) : null);
			float? num309 = (flag104 ? new float?(9840f) : null);
			float? num310 = (flag104 ? new float?(297f) : null);
			overlayWindow.UpdateData(gpuFan: flag104 ? new float?(46f) : null, vram: num309, cpuLoad: num307, gpuMemClock: num308, gpuPower: num310, gpuVolt: flag104 ? new float?(0.912f) : null, live: live, gpuTemp: gpuTemp, cpuTemp: cpuTemp, gpuClock: gpuClock, gpuLoad: gpuLoad, cpuPower: flag104 ? new float?(84f) : null, cpuClock: flag104 ? new float?(5350f) : null, ram: ram, gpuHotspot: gpuHotspot, gpuFanRpm: gpuFanRpm, gpuVramTemp: gpuVramTemp, ramTotalGb: ramTotalGb, netDownMbps: netDownMbps, netUpMbps: netUpMbps);
			using Bitmap bitmap3 = overlayWindow.RenderForTest();
			bitmap3.Save(text169, ImageFormat.Png);
			string text180 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), from m in array15
				where m.Get(st)
				select m.Key);
			handler = new DefaultInterpolatedStringHandler(88, 14);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKL());
			handler.AppendFormatted(text169);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
			handler.AppendFormatted(bitmap3.Width);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
			handler.AppendFormatted(bitmap3.Height);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKl());
			handler.AppendFormatted(result34);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKM());
			handler.AppendFormatted(result35);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKm());
			handler.AppendFormatted(num300);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKN());
			handler.AppendFormatted(num301);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKn());
			handler.AppendFormatted((text180.Length == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw() : text180);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKO());
			handler.AppendFormatted(st.OverlayPreset);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKo());
			handler.AppendFormatted(num302);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKP());
			handler.AppendFormatted(num303);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKp());
			handler.AppendFormatted(flag99 ? 1 : 0);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKQ());
			handler.AppendFormatted(flag100 ? 1 : 0);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKq());
			handler.AppendFormatted(flag101 ? 1 : 0);
			Console.WriteLine(handler.ToStringAndClear());
			return;
		}
		int fails;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKR())
		{
			try
			{
				Console.OutputEncoding = Encoding.UTF8;
			}
			catch
			{
			}
			string json = ((args.Length > 1 && args[1] != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw()) ? File.ReadAllText(args[1]) : Console.In.ReadToEnd());
			fails = 0;
			try
			{
				NetworkHelperClient.HelperResponse helperResponse = JsonSerializer.Deserialize<NetworkHelperClient.HelperResponse>(json);
				if (helperResponse == null)
				{
					Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKr());
					Environment.ExitCode = 1;
					return;
				}
				T2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), helperResponse.Ok, helperResponse.Ok.ToString());
				T2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKS(), helperResponse.LiveSlotSec > 0, helperResponse.LiveSlotSec.ToString());
				T2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKs(), helperResponse.LiveRateSec > 0, helperResponse.LiveRateSec.ToString());
				string value152 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKT();
				List<NetworkHelperClient.NetUsageLiveRow> live2 = helperResponse.Live;
				T2(value152, live2 != null && live2.Count > 0, (helperResponse.Live?.Count ?? 0).ToString());
				NetworkHelperClient.NetUsageLiveRow netUsageLiveRow = helperResponse.Live?.FirstOrDefault();
				if (netUsageLiveRow == null)
				{
					Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKt());
					Environment.ExitCode = 1;
					return;
				}
				T2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKU(), netUsageLiveRow.Key.Length > 0, netUsageLiveRow.Key);
				T2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw(), netUsageLiveRow.Name.Length > 0, netUsageLiveRow.Name);
				T2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKu(), netUsageLiveRow.Exe.Length > 0, netUsageLiveRow.Exe);
				T2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKV(), netUsageLiveRow.Via.Length > 0, netUsageLiveRow.Via);
				T2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKv(), netUsageLiveRow.Down10 > 0, netUsageLiveRow.Down10.ToString());
				T2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKW(), netUsageLiveRow.Up10 > 0, netUsageLiveRow.Up10.ToString());
				T2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKw(), netUsageLiveRow.Down60 > 0, netUsageLiveRow.Down60.ToString());
				T2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKX(), netUsageLiveRow.Up60 > 0, netUsageLiveRow.Up60.ToString());
				string value153 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajv();
				long[] spark = netUsageLiveRow.Spark;
				bool flag105 = spark != null && spark.Length != 0;
				long[]? spark2 = netUsageLiveRow.Spark;
				T2(value153, flag105, ((spark2 != null) ? spark2.Length : 0).ToString());
			}
			catch (Exception ex7)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afo() + ex7.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex7.Message);
				fails++;
			}
			string value154;
			if (fails != 0)
			{
				handler = new DefaultInterpolatedStringHandler(22, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKx());
				handler.AppendFormatted(fails);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qc());
				value154 = handler.ToStringAndClear();
			}
			else
			{
				value154 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKY();
			}
			Console.WriteLine(value154);
			Environment.ExitCode = ((fails != 0) ? 1 : 0);
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKy())
		{
			try
			{
				Console.OutputEncoding = Encoding.UTF8;
			}
			catch
			{
			}
			NetworkHelperClient.HelperResponse result45 = new NetworkHelperClient().NetUsageLiveAsync().GetAwaiter().GetResult();
			if (result45 == null)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKZ());
				Environment.ExitCode = 1;
				return;
			}
			if (!result45.Ok)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKz() + result45.Error);
				why19 = result45.Error;
				Console.WriteLine((why19 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akA() || ((why19 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nu()) ? true : false)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akB() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aka());
				Environment.ExitCode = 1;
				return;
			}
			List<NetworkHelperClient.NetUsageLiveRow> list64 = result45.Live ?? new List<NetworkHelperClient.NetUsageLiveRow>();
			handler = new DefaultInterpolatedStringHandler(30, 3);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akb());
			handler.AppendFormatted(result45.LiveSlotSec);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akC());
			handler.AppendFormatted(result45.LiveRateSec);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akc());
			handler.AppendFormatted(list64.Count);
			Console.WriteLine(handler.ToStringAndClear());
			if (list64.Count == 0)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akD());
			}
			double num311 = 0.0;
			double num312 = 0.0;
			foreach (NetworkHelperClient.NetUsageLiveRow item116 in list64.OrderByDescending((NetworkHelperClient.NetUsageLiveRow x) => x.Down10 + x.Up10))
			{
				if (item116.Via.Length == 0)
				{
					num311 += (double)item116.Down10;
					num312 += (double)item116.Up10;
				}
				double value155 = (double)(item116.Down10 + item116.Up10) * 8.0 / 1000000.0 / (double)Math.Max(1, result45.LiveRateSec);
				string value156 = ((item116.Via.Length > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akd() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				int value157 = item116.Spark?.Count((long x) => x > 0) ?? 0;
				handler = new DefaultInterpolatedStringHandler(34, 6);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
				handler.AppendFormatted(value155, 7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ake());
				handler.AppendFormatted((double)item116.Down60 / 1024.0, 8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akF());
				handler.AppendFormatted((double)item116.Up60 / 1024.0, 7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akf());
				handler.AppendFormatted(value157, 2);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
				handler.AppendFormatted(item116.Name);
				handler.AppendFormatted(value156);
				Console.WriteLine(handler.ToStringAndClear());
			}
			int num313 = Math.Max(1, result45.LiveRateSec);
			handler = new DefaultInterpolatedStringHandler(41, 2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akG());
			handler.AppendFormatted(num311 * 8.0 / 1000000.0 / (double)num313, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akF());
			handler.AppendFormatted(num312 * 8.0 / 1000000.0 / (double)num313, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akg());
			Console.WriteLine(handler.ToStringAndClear());
			Environment.ExitCode = 0;
			return;
		}
		DateTime today;
		int fails2;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akH())
		{
			try
			{
				Console.OutputEncoding = Encoding.UTF8;
			}
			catch
			{
			}
			today = new DateTime(2026, 8, 18);
			fails2 = 0;
			T3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akh(), !G3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa(), new DateTime(2026, 8, 11)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akI());
			T3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aki(), !G3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa(), today.AddDays(-1.0)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akJ());
			T3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akj(), !G3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa(), DateTime.MinValue), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akK());
			T3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akk(), G3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa(), today), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akL());
			T3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akl(), G3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa(), today.AddDays(1.0)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akM());
			T3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akm(), G3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa(), today.AddHours(13.0)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akN());
			array5 = new string[4]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akn(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBi(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akO(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE()
			};
			array6 = array5;
			foreach (string text181 in array6)
			{
				T3(text181 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ako(), G3(text181, DateTime.MinValue), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akP());
			}
			string value158;
			if (fails2 != 0)
			{
				handler = new DefaultInterpolatedStringHandler(29, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akp());
				handler.AppendFormatted(fails2);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qc());
				value158 = handler.ToStringAndClear();
			}
			else
			{
				value158 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akQ();
			}
			Console.WriteLine(value158);
			Environment.ExitCode = ((fails2 != 0) ? 1 : 0);
			return;
		}
		int mFails;
		Rectangle A2;
		Rectangle B5;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akq())
		{
			mFails = 0;
			A2 = new Rectangle(0, 0, 1920, 1040);
			B5 = new Rectangle(1920, 0, 2560, 1400);
			Size hud = new Size(340, 190);
			M(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akR(), OverlayWindow.PickWorkArea(customMode: false, new Point(2200, 300), hud, ScreenAt, () => B5), B5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akr());
			M(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akS(), OverlayWindow.PickWorkArea(customMode: false, new Point(2200, 300), hud, ScreenAt, () => A2), A2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aks());
			M(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akT(), OverlayWindow.PickWorkArea(customMode: true, new Point(2200, 300), hud, ScreenAt, () => A2), B5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akt());
			M(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akU(), OverlayWindow.PickWorkArea(customMode: true, new Point(200, 300), hud, ScreenAt, () => B5), A2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aku());
			M(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akV(), OverlayWindow.PickWorkArea(customMode: true, new Point(1820, 300), hud, ScreenAt, () => A2), B5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akv());
			M(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akW(), OverlayWindow.PickWorkArea(customMode: true, new Point(1620, 300), hud, ScreenAt, () => B5), A2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akw());
			M(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akX(), OverlayWindow.PickWorkArea(customMode: true, new Point(-1, -1), hud, ScreenAt, () => B5), B5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akx());
			string value159;
			if (mFails != 0)
			{
				handler = new DefaultInterpolatedStringHandler(32, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akY());
				handler.AppendFormatted(mFails);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
				value159 = handler.ToStringAndClear();
			}
			else
			{
				value159 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aky();
			}
			Console.WriteLine(value159);
			Environment.Exit((mFails != 0) ? 1 : 0);
			return;
		}
		int hFails;
		string value163;
		int num314;
		(uint, uint) tuple121;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akZ())
		{
			hFails = 0;
			var (dictionary3, list65) = HotkeyRules.Resolve(new Dictionary<string, HotkeyRules.Binding>
			{
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sl()] = B3(1u, 79u),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akz()] = B3(1u, 80u),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq()] = B3(1u, 71u),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA()] = B3(1u, 83u)
			});
			H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLa(), list65.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLB());
			H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLb(), dictionary3[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq()] == B3(1u, 71u) && dictionary3[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA()] == B3(1u, 83u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLC());
			Dictionary<string, HotkeyRules.Binding> current41 = new Dictionary<string, HotkeyRules.Binding>
			{
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sl()] = B3(6u, 49u),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akz()] = B3(1u, 50u),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq()] = B3(1u, 75u),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA()] = B3(4u, 51u)
			};
			H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLc(), HotkeyRules.Resolve(current41).Repairs.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLD());
			Dictionary<string, HotkeyRules.Binding> current42 = new Dictionary<string, HotkeyRules.Binding>
			{
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sl()] = B3(1u, 79u),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akz()] = B3(0u, 0u),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq()] = B3(0u, 0u),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA()] = B3(1u, 83u)
			};
			H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLd(), HotkeyRules.Resolve(current42).Repairs.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLE());
			var (dictionary4, list66) = HotkeyRules.Resolve(new Dictionary<string, HotkeyRules.Binding>
			{
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sl()] = B3(1u, 79u),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akz()] = B3(1u, 80u),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq()] = B3(1u, 75u),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA()] = B3(1u, 79u)
			});
			H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLe(), list66.Count == 1 && list66[0].Slot == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLF());
			H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLf(), dictionary4[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA()] == B3(1u, 83u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLG());
			H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLg(), dictionary4[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sl()] == B3(1u, 79u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLH());
			H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLh(), dictionary4[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq()] == B3(1u, 75u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLI());
			var (dictionary5, list67) = HotkeyRules.Resolve(new Dictionary<string, HotkeyRules.Binding>
			{
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sl()] = B3(1u, 79u),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akz()] = B3(1u, 80u),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq()] = B3(1u, 83u),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA()] = B3(1u, 79u)
			});
			H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLi(), list67.Count == 1 && list67[0].Disabled && dictionary5[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA()].Vk == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLJ());
			var (dictionary6, list68) = HotkeyRules.Resolve(new Dictionary<string, HotkeyRules.Binding>
			{
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sl()] = B3(1u, 79u),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akz()] = B3(1u, 79u),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq()] = B3(1u, 79u),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA()] = B3(1u, 83u)
			});
			H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLj(), list68.Count == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLK());
			H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLk(), dictionary6[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akz()] == B3(1u, 80u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLL());
			H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLl(), dictionary6[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq()] == B3(1u, 71u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLM());
			H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLm(), HotkeyRules.Resolve(dictionary6).Repairs.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLN());
			H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLn(), HotkeyRules.ForeignOwner(1u, 82u) != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLO());
			H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLo(), HotkeyRules.ForeignOwner(1u, 71u) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLP());
			H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLp(), HotkeyRules.Priority.All(delegate(string sl)
			{
				var (mod2, vk2) = HotkeyRules.Default(sl);
				return HotkeyRules.ForeignOwner(mod2, vk2) == null;
			}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLQ());
			H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLq(), HotkeyRules.ForeignOwner(1u, 75u) != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLR());
			H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLr(), HotkeyRules.ForeignOwner(1u, 0u) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLS());
			Dictionary<string, HotkeyRules.Binding> current43 = new Dictionary<string, HotkeyRules.Binding>
			{
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sl()] = B3(1u, 79u),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akz()] = B3(1u, 80u),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq()] = B3(1u, 71u),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA()] = B3(1u, 83u),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLs()] = B3(1u, 74u)
			};
			H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLT(), HotkeyRules.Resolve(current43).Repairs.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLt());
			string value160 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLU();
			tuple121 = HotkeyRules.Default(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLs());
			H(value160, tuple121.Item1 == 1 && tuple121.Item2 == 74, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLu());
			var (dictionary7, list69) = HotkeyRules.Resolve(new Dictionary<string, HotkeyRules.Binding>
			{
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sl()] = B3(1u, 79u),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akz()] = B3(1u, 80u),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq()] = B3(1u, 74u),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA()] = B3(1u, 83u),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLs()] = B3(1u, 74u)
			});
			H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLV(), list69.Count == 1 && list69[0].Slot == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLs() && list69[0].Disabled && dictionary7[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq()] == B3(1u, 74u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLv());
			H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLW(), HotkeyRules.FirstOfTwoPaths(10000000L, long.MinValue), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLw());
			H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLX(), !HotkeyRules.FirstOfTwoPaths(10000016L, 10000000L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLx());
			H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLY(), HotkeyRules.FirstOfTwoPaths(10000301L, 10000000L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLy());
			H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLZ(), !HotkeyRules.FirstOfTwoPaths(10000300L, 10000000L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLz());
			string value161 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alA();
			tuple121 = HotkeyRules.Effective(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA(), onyxUnlocked: false, 1u, 83u);
			H(value161, tuple121.Item1 == 0 && tuple121.Item2 == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ala());
			string value162 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alB();
			tuple121 = HotkeyRules.Effective(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA(), onyxUnlocked: true, 1u, 83u);
			H(value162, tuple121.Item1 == 1 && tuple121.Item2 == 83, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alb());
			value163 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alC();
			tuple121 = HotkeyRules.Effective(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq(), onyxUnlocked: false, 1u, 71u);
			if (tuple121.Item1 == 1 && tuple121.Item2 == 71)
			{
				tuple121 = HotkeyRules.Effective(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLs(), onyxUnlocked: false, 1u, 74u);
				if (tuple121.Item1 == 1 && tuple121.Item2 == 74)
				{
					tuple121 = HotkeyRules.Effective(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sl(), onyxUnlocked: false, 1u, 79u);
					num314 = ((tuple121.Item1 == 1 && tuple121.Item2 == 79) ? 1 : 0);
					goto IL_2378a;
				}
			}
			num314 = 0;
			goto IL_2378a;
		}
		int dFails;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMI())
		{
			dFails = 0;
			GameTrackerService.GfxVerdict verdict2 = GameTrackerService.GfxVerdict.Yes;
			GameTrackerService.GfxVerdict verdict3 = GameTrackerService.GfxVerdict.No;
			GameTrackerService.GfxVerdict verdict4 = GameTrackerService.GfxVerdict.Unknown;
			D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMi(), verdict3, 1.0, want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMJ());
			D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMj(), verdict3, 0.85, want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMK());
			D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMk(), verdict4, 0.55, want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aML());
			D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMl(), verdict2, 0.1, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMM());
			D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMm(), verdict4, 1.0, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMN());
			D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMn(), verdict4, 0.92, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMO());
			D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMo(), verdict4, 0.7, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMP());
			D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMp(), verdict4, 0.699, want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMQ());
			D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMq(), verdict2, 0.8, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMR());
			Func<bool, int, bool, string, GameTrackerService.Liveness> func31 = (bool opened, int err, bool exited, string? img) => GameTrackerService.JudgeLiveness(opened, err, exited, img, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyJ());
			L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMr(), func31(arg1: false, 5, arg3: false, null), GameTrackerService.Liveness.Alive, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMS());
			L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMs(), func31(arg1: false, 87, arg3: false, null), GameTrackerService.Liveness.Gone, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMT());
			L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMt(), func31(arg1: false, 1455, arg3: false, null), GameTrackerService.Liveness.Unknown, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMU());
			L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMu(), func31(arg1: true, 0, arg3: true, null), GameTrackerService.Liveness.Gone, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMV());
			L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMv(), func31(arg1: true, 0, arg3: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMW()), GameTrackerService.Liveness.Alive, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMw());
			L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMX(), func31(arg1: true, 0, arg3: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMx()), GameTrackerService.Liveness.Reused, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMY());
			L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMy(), func31(arg1: true, 0, arg3: false, null), GameTrackerService.Liveness.Alive, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMZ());
			using (Process process2 = Process.GetCurrentProcess())
			{
				L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMz(), GameTrackerService.ProbeHeurProcess(process2.Id, process2.ProcessName).state, GameTrackerService.Liveness.Alive, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amA());
				L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ama(), GameTrackerService.ProbeHeurProcess(process2.Id, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amB()).state, GameTrackerService.Liveness.Reused, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amb());
			}
			int id;
			using (Process process3 = Process.Start(new ProcessStartInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amc())
			{
				UseShellExecute = false,
				CreateNoWindow = true
			}))
			{
				id = process3.Id;
				process3.WaitForExit(10000);
			}
			L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amD(), GameTrackerService.ProbeHeurProcess(id, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amd()).state, GameTrackerService.Liveness.Gone, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amE());
			Process process4 = Process.GetProcessesByName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ame()).FirstOrDefault();
			if (process4 != null)
			{
				(GameTrackerService.Liveness, int) tuple123 = GameTrackerService.ProbeHeurProcess(process4.Id, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ame());
				L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amF(), tuple123.Item1, GameTrackerService.Liveness.Alive, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amf());
			}
			string value164;
			if (dFails != 0)
			{
				handler = new DefaultInterpolatedStringHandler(32, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amG());
				handler.AppendFormatted(dFails);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
				value164 = handler.ToStringAndClear();
			}
			else
			{
				value164 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amg();
			}
			Console.WriteLine(value164);
			Environment.Exit((dFails != 0) ? 1 : 0);
			return;
		}
		int fFails2;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amH())
		{
			fFails2 = 0;
			F(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amI(), wantOk: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ami(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amJ());
			F(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amK(), wantOk: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amL());
			F(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aml(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amM(), wantOk: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amm());
			F(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amn(), wantOk: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amo());
			F(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amp(), wantOk: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amQ());
			string value165;
			if (fFails2 != 0)
			{
				handler = new DefaultInterpolatedStringHandler(28, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amq());
				handler.AppendFormatted(fFails2);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
				value165 = handler.ToStringAndClear();
			}
			else
			{
				value165 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amR();
			}
			Console.WriteLine(value165);
			Environment.Exit((fFails2 != 0) ? 1 : 0);
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amr())
		{
			Environment.Exit(NvmlHostSelftest.Run());
			return;
		}
		if (args.Length >= 2 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amS() && int.TryParse(args[1], out var result46))
		{
			LogService.DivertToSelftestFile = true;
			Environment.Exit(NvmlHostSelftest.LiveWatch(result46, args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ams())));
			return;
		}
		int rFails2;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amT())
		{
			rFails2 = 0;
			P2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amV());
			P2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amU().Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amw()), null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amX());
			P2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amx(), string.Concat(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amU(), string.Concat(Enumerable.Repeat(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amY(), 12))), string.Concat(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amu(), string.Concat(Enumerable.Repeat(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amy(), 8)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amZ()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amz());
			P2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNb());
			P2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNC(), null, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNc());
			R3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aND(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNd(), RunMarkerService.PreviousOutcome.Died, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNe());
			R3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNf(), RunMarkerService.PreviousOutcome.WindowsShutdown, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNG());
			R3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNH(), RunMarkerService.PreviousOutcome.Died, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNI());
			R3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNJ(), RunMarkerService.PreviousOutcome.Died, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNj());
			R3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNk(), RunMarkerService.PreviousOutcome.Died, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNl());
			R3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNm(), RunMarkerService.PreviousOutcome.Unknown, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNN());
			R3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), RunMarkerService.PreviousOutcome.Clean, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNO());
			R3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNP(), RunMarkerService.PreviousOutcome.Upgraded, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNp());
			R3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNq(), RunMarkerService.PreviousOutcome.IntentionalRestart, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNR());
			R3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNS(), RunMarkerService.PreviousOutcome.WindowsShutdown, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNT());
			R3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNU(), RunMarkerService.PreviousOutcome.Died, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNV());
			R3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNW(), RunMarkerService.PreviousOutcome.WindowsShutdown, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNw());
			R3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNx(), RunMarkerService.PreviousOutcome.WindowsShutdown, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNY());
			string value166 = DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy(), CultureInfo.InvariantCulture);
			DateTime dateTime3 = new DateTime(2026, 9, 10, 11, 48, 2, DateTimeKind.Utc);
			string text182 = RunMarkerService.MarkerLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNZ(), 20168, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNz(), dateTime3.AddHours(-1.0), dateTime3.AddSeconds(31.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.So(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), dateTime3);
			int num315 = text182.Split('|').Length;
			if (num315 != 8)
			{
				rFails2++;
				handler = new DefaultInterpolatedStringHandler(49, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anA());
				handler.AppendFormatted(num315);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ana());
				Console.WriteLine(handler.ToStringAndClear());
			}
			else
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anB());
			}
			R3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anb(), text182, RunMarkerService.PreviousOutcome.WindowsShutdown, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anC());
			string text183 = RunMarkerService.MarkerLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNZ(), 20168, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNz(), dateTime3.AddHours(-1.0), dateTime3.AddHours(4.0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), dateTime3);
			R3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anD(), text183, RunMarkerService.PreviousOutcome.Died, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.and());
			string text184 = RunMarkerService.MarkerLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anE(), 20168, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNz(), dateTime3.AddHours(-1.0), dateTime3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), null);
			R3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ane(), text184, RunMarkerService.PreviousOutcome.Died, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anF());
			string value167 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anf();
			handler = new DefaultInterpolatedStringHandler(30, 3);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anG());
			handler.AppendFormatted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ang());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			handler.AppendFormatted(value166);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anH());
			handler.AppendFormatted(value166);
			R3(value167, handler.ToStringAndClear(), RunMarkerService.PreviousOutcome.WindowsShutdown, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anh());
			R3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ani(), RunMarkerService.PreviousOutcome.Died, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anJ());
			TimeSpan shutdownGrace = RunMarkerService.ShutdownGrace;
			S2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anj(), TimeSpan.Zero, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anK());
			S2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ank(), TimeSpan.FromSeconds(31.0), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anL());
			S2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anl(), shutdownGrace, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anM());
			S2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anm(), shutdownGrace + TimeSpan.FromSeconds(1.0), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anN());
			S2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ann(), TimeSpan.FromHours(4.0), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anO());
			S2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ano(), TimeSpan.FromHours(-2.0), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anP());
			S2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anp(), TimeSpan.Zero, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anQ());
			if (!RunMarkerService.ShutdownClaimHolds(null, DateTime.UtcNow))
			{
				rFails2++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anq());
			}
			else
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anR());
			}
			if (!RunMarkerService.ShutdownClaimHolds(DateTime.UtcNow, null))
			{
				rFails2++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anr());
			}
			else
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anS());
			}
			if (shutdownGrace != TimeSpan.FromMinutes(10.0))
			{
				rFails2++;
				handler = new DefaultInterpolatedStringHandler(43, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ans());
				handler.AppendFormatted(shutdownGrace);
				Console.WriteLine(handler.ToStringAndClear());
			}
			else
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anT());
			}
			string value168 = RunMarkerService.ExeStamp();
			string value169 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ant();
			handler = new DefaultInterpolatedStringHandler(23, 3);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anU());
			handler.AppendFormatted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ang());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			handler.AppendFormatted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anu());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anV());
			handler.AppendFormatted(value168);
			R3(value169, handler.ToStringAndClear(), RunMarkerService.PreviousOutcome.Died, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anv());
			R3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anw(), RunMarkerService.PreviousOutcome.Upgraded, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anx());
			R3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNJ(), RunMarkerService.PreviousOutcome.Died, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.any());
			R3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anz(), RunMarkerService.PreviousOutcome.Died, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOA());
			R3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOB(), RunMarkerService.PreviousOutcome.Upgraded, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOb());
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			try
			{
				Thread.CurrentThread.CurrentCulture = new CultureInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOC());
				bool flag106 = 2.5.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui()) != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOc();
				if (!flag106)
				{
					rFails2++;
				}
				handler = new DefaultInterpolatedStringHandler(3, 2);
				handler.AppendFormatted<string>(flag106 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
				handler.AppendFormatted<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOD(), -28);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				Console.WriteLine(handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOd());
				R3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOe(), RunMarkerService.PreviousOutcome.Died, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOf());
				R3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNd(), RunMarkerService.PreviousOutcome.Died, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOH());
			}
			finally
			{
				Thread.CurrentThread.CurrentCulture = currentCulture;
			}
			string value170;
			if (rFails2 != 0)
			{
				handler = new DefaultInterpolatedStringHandler(31, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOh());
				handler.AppendFormatted(rFails2);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
				value170 = handler.ToStringAndClear();
			}
			else
			{
				value170 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOI();
			}
			Console.WriteLine(value170);
			Environment.Exit((rFails2 != 0) ? 1 : 0);
			return;
		}
		int pFails;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOi())
		{
			pFails = 0;
			P3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOJ(), GpuInfo.PickPrimary(new GpuInfo.AdapterCandidate[1] { A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOj(), 4318u, 16.0, 16.0) }), GpuVendor.Nvidia, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOK());
			P3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOk(), GpuInfo.PickPrimary(new GpuInfo.AdapterCandidate[1] { A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOL(), 4098u, 12.0, 16.0) }), GpuVendor.Amd, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOl());
			P3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOM(), GpuInfo.PickPrimary(new GpuInfo.AdapterCandidate[2]
			{
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOm(), 4098u, 0.5, 16.0),
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aON(), 4318u, 8.0, 16.0)
			}), GpuVendor.Nvidia, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOn());
			P3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOO(), GpuInfo.PickPrimary(new GpuInfo.AdapterCandidate[2]
			{
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOo(), 4318u, 8.0, 16.0),
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOP(), 4098u, 0.5, 16.0)
			}), GpuVendor.Nvidia, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOp());
			P3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOQ(), GpuInfo.PickPrimary(new GpuInfo.AdapterCandidate[2]
			{
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOq(), 32902u, 0.125, 16.0),
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOR(), 4318u, 8.0, 16.0)
			}), GpuVendor.Nvidia, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOr());
			P3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOS(), GpuInfo.PickPrimary(new GpuInfo.AdapterCandidate[1] { A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOm(), 4098u, 0.5, 16.0) }), GpuVendor.Amd, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOs());
			P3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOT(), GpuInfo.PickPrimary(new GpuInfo.AdapterCandidate[2]
			{
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOt(), 5140u, 8.0, 8.0, sw: true),
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOU(), 4098u, 8.0, 16.0)
			}), GpuVendor.Amd, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOu());
			P3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOV(), GpuInfo.PickPrimary(new GpuInfo.AdapterCandidate[2]
			{
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOv(), 4318u, 2.0, 8.0),
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOL(), 4098u, 12.0, 16.0)
			}), GpuVendor.Amd, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOW());
			I2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOw(), GpuInfo.PickPrimaryIndex(new GpuInfo.AdapterCandidate[2]
			{
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOX(), 32902u, 0.125, 8.0),
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOx(), 4318u, 4.0, 8.0)
			}), 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOY());
			I2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOy(), GpuInfo.PickPrimaryIndex(new GpuInfo.AdapterCandidate[2]
			{
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOq(), 32902u, 0.125, 8.0),
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOZ(), 4318u, 6.0, 8.0)
			}), 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOz());
			I2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoA(), GpuInfo.PickPrimaryIndex(new GpuInfo.AdapterCandidate[2]
			{
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOm(), 4098u, 0.5, 16.0),
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aON(), 4318u, 8.0, 16.0)
			}), 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoa());
			S3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoB(), NA(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aob()) == NA(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoC()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoc());
			S3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoD(), NA(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOm()) != NA(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aod()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoE());
			S3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoe(), NA(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() && NA(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zb()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoF());
			S3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aof(), NA(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoG()) == NA(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aog()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoH());
			S3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoh(), NA(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOm()) != NA(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoI()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoi());
			S3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoJ(), NA(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoG()) != NA(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoj()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoK());
			I2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aok(), GpuInfo.PickPrimaryIndex(new GpuInfo.AdapterCandidate[1] { A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOj(), 4318u, 16.0, 16.0) }), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoL());
			I2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aol(), GpuInfo.PickPrimaryIndex(new GpuInfo.AdapterCandidate[2]
			{
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOo(), 4318u, 8.0, 16.0),
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOP(), 4098u, 0.5, 16.0)
			}), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOp());
			I2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoM(), GpuInfo.PickPrimaryIndex(new GpuInfo.AdapterCandidate[2]
			{
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOt(), 5140u, 8.0, 8.0, sw: true),
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOU(), 4098u, 8.0, 16.0)
			}), 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aom());
			I2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoN(), GpuInfo.PickPrimaryIndex(new GpuInfo.AdapterCandidate[2]
			{
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOv(), 4318u, 2.0, 8.0),
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOL(), 4098u, 12.0, 16.0)
			}), 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aon());
			I2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoO(), GpuInfo.PickPrimaryIndex(new GpuInfo.AdapterCandidate[1] { A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOm(), 4098u, 0.5, 16.0) }), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoo());
			I2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoP(), GpuInfo.PickPrimaryIndex(Array.Empty<GpuInfo.AdapterCandidate>()), -1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aop());
			I2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoQ(), GpuInfo.CountUsable(new GpuInfo.AdapterCandidate[1] { A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOj(), 4318u, 16.0, 16.0) }), 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoq());
			I2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoR(), GpuInfo.CountUsable(new GpuInfo.AdapterCandidate[2]
			{
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aor(), 4318u, 12.0, 16.0),
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOt(), 5140u, 0.0, 8.0, sw: true)
			}), 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoS());
			I2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aos(), GpuInfo.CountUsable(new GpuInfo.AdapterCandidate[2]
			{
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOX(), 32902u, 0.125, 8.0),
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOx(), 4318u, 4.0, 8.0)
			}), 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoT());
			SA(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aot(), HealthMonitorService.PickSensorAdapter(new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOm(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoU()
			}, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoU()), 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aou());
			SA(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoV(), HealthMonitorService.PickSensorAdapter(new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoU(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOm()
			}, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoU()), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aov());
			SA(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoW(), HealthMonitorService.PickSensorAdapter(new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOm(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aow()
			}, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoX()), 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aox());
			SA(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoY(), HealthMonitorService.PickSensorAdapter(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoy() }, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoy()), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoZ());
			SA(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoz(), HealthMonitorService.PickSensorAdapter(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoy() }, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPA()), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPa());
			SA(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPB(), HealthMonitorService.PickSensorAdapter(new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOm(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoU()
			}, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), -1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPb());
			SA(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPC(), HealthMonitorService.PickSensorAdapter(Array.Empty<string>(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoU()), -1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPc());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPD(), GpuInfo.PickDashboardName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPd(), new GpuInfo.AdapterCandidate[2]
			{
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOm(), 4098u, 0.5, 16.0),
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPE(), 4318u, 16.0, 16.0)
			}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPe());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPF(), GpuInfo.PickDashboardName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPf(), new GpuInfo.AdapterCandidate[2]
			{
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPG(), 4098u, 0.5, 16.0),
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPg(), 4318u, 12.0, 16.0)
			}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPH());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPh(), GpuInfo.PickDashboardName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPI(), new GpuInfo.AdapterCandidate[2]
			{
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOm(), 4098u, 0.5, 16.0),
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoU(), 4098u, 16.0, 16.0)
			}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPi());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPJ(), GpuInfo.PickDashboardName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPj(), new GpuInfo.AdapterCandidate[2]
			{
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOX(), 32902u, 0.125, 8.0),
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPK(), 4318u, 4.0, 8.0)
			}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOp());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPk(), GpuInfo.PickDashboardName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPL(), new GpuInfo.AdapterCandidate[1] { A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPL(), 4098u, 8.0, 16.0) }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoL());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPl(), GpuInfo.PickDashboardName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOm(), new GpuInfo.AdapterCandidate[1] { A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOm(), 4098u, 0.5, 16.0) }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPM());
			GpuInfo.AdapterCandidate[] adapters = Array.Empty<GpuInfo.AdapterCandidate>();
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPm(), GpuInfo.PickDashboardName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPd(), adapters), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPN());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPn(), GpuInfo.PickDashboardName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPO(), adapters), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPP());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPp(), GpuInfo.PickDashboardName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPQ(), adapters), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPR());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPr(), GpuInfo.PickDashboardName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPS(), adapters), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPT());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPt(), GpuInfo.PickDashboardName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOm(), adapters), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPU());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPu(), GpuInfo.PickDashboardName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPd(), new GpuInfo.AdapterCandidate[1] { A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOt(), 5140u, 0.0, 8.0, sw: true) }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPV());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPv(), GpuInfo.PickDashboardName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), adapters), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPW());
			GpuInfo.AdapterCandidate adapterCandidate = A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoy(), 4318u, 16.0, 16.0)with
			{
				DeviceId = 11269u,
				SubsystemId = 1098978392u
			};
			GpuInfo.AdapterCandidate adapterCandidate2 = A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPw(), 32902u, 0.125, 16.0)with
			{
				DeviceId = 32103u,
				SubsystemId = 2297368643u
			};
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPX(), GpuInfo.PciIdOf(adapterCandidate), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPY());
			GpuInfo.AdapterCandidate[] array19 = new GpuInfo.AdapterCandidate[2] { adapterCandidate2, adapterCandidate };
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPy(), GpuInfo.PciIdOf(array19[GpuInfo.PickPrimaryIndex(array19)]), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPZ());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPz(), GpuInfo.PciIdOf(A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOt(), 5140u, 0.0, 8.0, sw: true)with
			{
				DeviceId = 140u,
				SubsystemId = 0u
			}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apA());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apa(), GpuInfo.PciIdOf(adapterCandidate with
			{
				SubsystemId = 0u
			}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apB());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apb(), GpuInfo.PrimaryPciIdOf(adapters), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apC());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apc(), GpuInfo.ShortChip(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoy()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apD());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apd(), GpuInfo.ShortChip(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPL()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apE());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ape(), GpuInfo.ShortChip(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoU()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apf());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apG(), GpuInfo.ShortChip(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPq()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apH());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aph(), GpuInfo.ShortChip(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apI()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.api(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apJ());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apj(), GpuInfo.ShortChip(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apK()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apL());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apl(), GpuInfo.ShortChip(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apM()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apm());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apN(), GpuInfo.ShortChip(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apn()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apo(), Nb(AccountSyncService.NextGpuBoard(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apP())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.app());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apQ(), Nb(AccountSyncService.NextGpuBoard(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apP())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apR());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apr(), Nb(AccountSyncService.NextGpuBoard(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aps())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aps(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apT());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apt(), Nb(AccountSyncService.NextGpuBoard(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aps(), null)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apU());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apu(), Nb(AccountSyncService.NextGpuBoard(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aps(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apV());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apv(), Nb(AccountSyncService.NextGpuBoard(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), new string('x', 121))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apW());
			DN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apw(), Nb(AccountSyncService.NextGpuBoard(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apX())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO());
			PrimaryT146Rows();
			string value171;
			if (pFails != 0)
			{
				handler = new DefaultInterpolatedStringHandler(29, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apx());
				handler.AppendFormatted(pFails);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
				value171 = handler.ToStringAndClear();
			}
			else
			{
				value171 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apY();
			}
			Console.WriteLine(value171);
			Environment.Exit((pFails != 0) ? 1 : 0);
			return;
		}
		int gFails2;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apy())
		{
			gFails2 = 0;
			CultureInfo currentCulture2 = Thread.CurrentThread.CurrentCulture;
			try
			{
				Thread.CurrentThread.CurrentCulture = new CultureInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOC());
				int designWidthCss = RegistrationForm.DesignWidthCss;
				string value172 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apZ();
				handler = new DefaultInterpolatedStringHandler(0, 1);
				handler.AppendFormatted(RegistrationForm.ParsePageScale(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apz()).GetValueOrDefault() == 1.5);
				G4(value172, handler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQa());
				string value173 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQB();
				handler = new DefaultInterpolatedStringHandler(0, 1);
				handler.AppendFormatted(RegistrationForm.ParsePageScale(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk()).GetValueOrDefault() == 1.0);
				G4(value173, handler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQb());
				string value174 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQC();
				handler = new DefaultInterpolatedStringHandler(0, 4);
				handler.AppendFormatted(!RegistrationForm.ParsePageScale(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xa()).HasValue);
				handler.AppendFormatted(!RegistrationForm.ParsePageScale(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()).HasValue);
				handler.AppendFormatted(!RegistrationForm.ParsePageScale(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQc()).HasValue);
				handler.AppendFormatted(!RegistrationForm.ParsePageScale(null).HasValue);
				G4(value174, handler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQd());
				Size size = RegistrationForm.ScaledSize(designWidthCss, 443, 1.0);
				Size size2 = RegistrationForm.ScaledSize(designWidthCss, 443, 1.5);
				string value175 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQE();
				handler = new DefaultInterpolatedStringHandler(1, 2);
				handler.AppendFormatted(size.Width);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
				handler.AppendFormatted(size.Height);
				G4(value175, handler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQF());
				string value176 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQf();
				handler = new DefaultInterpolatedStringHandler(1, 2);
				handler.AppendFormatted(size2.Width);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
				handler.AppendFormatted(size2.Height);
				G4(value176, handler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQg());
				int value177 = size2.Height - 443;
				string value178 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQH();
				handler = new DefaultInterpolatedStringHandler(0, 1);
				handler.AppendFormatted(value177);
				G4(value178, handler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQI());
				string value179 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQi();
				handler = new DefaultInterpolatedStringHandler(0, 1);
				handler.AppendFormatted(Math.Round((double)size2.Width / 1.5));
				G4(value179, handler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQj());
			}
			finally
			{
				Thread.CurrentThread.CurrentCulture = currentCulture2;
			}
			string value180;
			if (gFails2 != 0)
			{
				handler = new DefaultInterpolatedStringHandler(31, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQK());
				handler.AppendFormatted(gFails2);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
				value180 = handler.ToStringAndClear();
			}
			else
			{
				value180 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQk();
			}
			Console.WriteLine(value180);
			Environment.Exit((gFails2 != 0) ? 1 : 0);
			return;
		}
		int lFails;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQL())
		{
			lFails = 0;
			CultureInfo currentCulture3 = Thread.CurrentThread.CurrentCulture;
			try
			{
				CultureInfo cultureInfo = new CultureInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOC());
				cultureInfo.DateTimeFormat.Calendar = new PersianCalendar();
				Thread.CurrentThread.CurrentCulture = cultureInfo;
				L2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQl(), LogService.ToLogStamp(new DateTime(2026, 8, 7, 13, 5, 0, DateTimeKind.Utc)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQm());
				L2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQN(), string.Format(CultureInfo.InvariantCulture, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQn(), 0.0011), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQo());
				L2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQP(), Encoding.UTF8.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQp()).Length.ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQq());
				DateTime dateTime4 = new DateTime(2026, 9, 4, 11, 35, 0, DateTimeKind.Utc);
				DateTime nowUtc = new DateTime(2026, 9, 4, 15, 0, 0, DateTimeKind.Utc);
				L2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQR(), HardwareReport.CalibStamp(dateTime4.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy()), nowUtc, anyStored: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQS());
				L2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQs(), HardwareReport.CalibStamp(dateTime4.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy()), nowUtc, anyStored: false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQt());
				L2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQU(), HardwareReport.CalibStamp(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), nowUtc, anyStored: false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQV());
				AgentSettings s = new AgentSettings();
				AgentSettings s2 = new AgentSettings
				{
					GpuTuneAmdUvDeltaMv = -90
				};
				AgentSettings s3 = new AgentSettings
				{
					GpuTuneEffLockMhz = 2820
				};
				string text185 = MainWindow.UvReportSummaryCore(new AgentSettings
				{
					GpuTuneAmdCoolDeltaMhz = -500,
					GpuTuneUvDeltaMv = 22,
					GpuTunePowerStockW = 303f,
					GpuTunePowerEffW = 282f,
					GpuTuneTempStockC = 48f,
					GpuTuneTempEffC = 53f,
					GpuTuneMode = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd()
				});
				string value181 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQv();
				handler = new DefaultInterpolatedStringHandler(0, 1);
				handler.AppendFormatted(text185.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQW(), StringComparison.Ordinal));
				L2(value181, handler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQw());
				string value182 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQX();
				handler = new DefaultInterpolatedStringHandler(0, 1);
				handler.AppendFormatted(text185.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQx(), StringComparison.Ordinal));
				L2(value182, handler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQy());
				string value183 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQZ();
				handler = new DefaultInterpolatedStringHandler(0, 1);
				handler.AppendFormatted(text185.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQz(), StringComparison.Ordinal));
				L2(value183, handler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqA());
				string text186 = MainWindow.UvReportSummaryCore(new AgentSettings
				{
					GpuTuneAmdUvDeltaMv = -90,
					GpuTuneMode = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqa()
				});
				string value184 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqB();
				handler = new DefaultInterpolatedStringHandler(0, 1);
				handler.AppendFormatted(text186.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQx(), StringComparison.Ordinal) && text186.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqb(), StringComparison.Ordinal));
				L2(value184, handler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqC());
				AgentSettings s4 = new AgentSettings
				{
					GpuTuneAmdCoolPowerPct = -30
				};
				string value185 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqc();
				handler = new DefaultInterpolatedStringHandler(0, 1);
				handler.AppendFormatted(HardwareReport.AnyProfileStored(s4, isAmd: true));
				L2(value185, handler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqD());
				string value186 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqd();
				handler = new DefaultInterpolatedStringHandler(0, 3);
				handler.AppendFormatted(HardwareReport.AnyProfileStored(s, isAmd: true));
				handler.AppendFormatted(HardwareReport.AnyProfileStored(s2, isAmd: true));
				handler.AppendFormatted(HardwareReport.AnyProfileStored(s3, isAmd: false));
				L2(value186, handler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqe());
			}
			finally
			{
				Thread.CurrentThread.CurrentCulture = currentCulture3;
			}
			string value187;
			if (lFails != 0)
			{
				handler = new DefaultInterpolatedStringHandler(28, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqF());
				handler.AppendFormatted(lFails);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
				value187 = handler.ToStringAndClear();
			}
			else
			{
				value187 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqf();
			}
			Console.WriteLine(value187);
			Environment.Exit((lFails != 0) ? 1 : 0);
			return;
		}
		int mFails2;
		AgentSettings agentSettings4;
		(int, string, bool, int[], int?) tuple124;
		string value188;
		int num316;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqG())
		{
			mFails2 = 0;
			M2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqg(), GpuTuneService.ApplySafetyMargin(135000, 150000, failedWasHang: true), 90000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqH());
			M2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqh(), GpuTuneService.ApplySafetyMargin(135000, 150000, failedWasHang: false), 105000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqI());
			M2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqi(), GpuTuneService.ApplySafetyMargin(300000, 0, failedWasHang: false), 270000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqJ());
			M2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqj(), GpuTuneService.ApplySafetyMargin(270000, 0, failedWasHang: false, 300000), 240000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqK());
			M2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqk(), GpuTuneService.ApplySafetyMargin(135000, 150000, failedWasHang: true, 450000), 90000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqL());
			M2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aql(), GpuTuneService.ApplySafetyMargin(15000, 30000, failedWasHang: true), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqM());
			M2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqm(), GpuTuneService.ApplySafetyMargin(0, 30000, failedWasHang: true), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqN());
			M2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqn(), GpuTuneService.ApplySafetyMargin(60000, 0, failedWasHang: false, 15000), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqO());
			M2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqo(), GpuTuneService.ApplySafetyMargin(285000, 300000, failedWasHang: true, 300000), 240000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqP());
			M2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqp(), GpuTuneService.UvDeepeningCeilingKhz(450000, 210000), 165000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqQ());
			M2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqq(), GpuTuneService.UvDeepeningCeilingKhz(450000, 0), 450000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqR());
			M2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqr(), GpuTuneService.UvDeepeningCeilingKhz(210000, 450000), 210000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqS());
			M2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqs(), GpuTuneService.UvDeepeningCeilingKhz(450000, 30000), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqT());
			int[] oursDeltas = Array.Empty<int>();
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqt(), GpuTuneService.LeverIsForeign(-1, 5, oursDeltas), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqU());
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqu(), GpuTuneService.LeverIsForeign(69, 5, oursDeltas), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqV());
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqv(), GpuTuneService.LeverIsForeign(69, 5, new int[1] { 69 }), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqW());
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqw(), GpuTuneService.LeverIsForeign(254, 2, new int[1] { 255 }), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqX());
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqx(), GpuTuneService.LeverIsForeign(0, 5, oursDeltas), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqY());
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqy(), GpuTuneService.LeverIsForeign(6, 5, oursDeltas), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqZ());
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqz(), GpuTuneService.LeverIsForeign(254000, 50000, new int[2] { 255000, 0 }), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRA());
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRa(), GpuTuneService.LeverIsForeign(90000, 50000, new int[2]), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRB());
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRb(), GpuTuneService.LeverIsForeign(104000, 15000, new int[2] { 105000, 0 }), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRC());
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRc(), GpuTuneService.LeverIsForeign(200000, 15000, new int[2] { 105000, 0 }), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRD());
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRd(), GpuTuneService.LeverIsForeign(0, 15000, new int[2]), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRE());
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRe(), GpuTuneService.LeverIsForeign(60000, 15000, new int[2]), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRF());
			J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRf(), GpuTuneService.JudgeAmdLever(2371, 2549, isOffset: false, 15, 2371, new int[3] { 0, -173, 0 }), GpuTuneService.LeverOwnership.Ours, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRG());
			J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRg(), GpuTuneService.JudgeAmdLever(2371, 2549, isOffset: false, 15, null, new int[3] { 0, -173, 0 }), GpuTuneService.LeverOwnership.Ours, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRH());
			J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRh(), GpuTuneService.JudgeAmdLever(2371, 2549, isOffset: false, 2, null, new int[3] { 0, -173, 0 }), GpuTuneService.LeverOwnership.Foreign, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRI());
			J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRi(), GpuTuneService.JudgeAmdLever(2500, 2289, isOffset: false, 15, 2500, new int[3] { 270, 0, 0 }), GpuTuneService.LeverOwnership.Ours, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRJ());
			J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRj(), GpuTuneService.JudgeAmdLever(2500, 2289, isOffset: false, 15, null, new int[3] { 270, 0, 0 }), GpuTuneService.LeverOwnership.Foreign, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRK());
			J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRk(), GpuTuneService.JudgeAmdLever(2569, 2564, isOffset: false, 15, null, oursDeltas), GpuTuneService.LeverOwnership.Clean, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRL());
			J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRl(), GpuTuneService.JudgeAmdLever(2569, 2559, isOffset: false, 15, null, oursDeltas), GpuTuneService.LeverOwnership.Clean, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRM());
			J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRm(), GpuTuneService.JudgeAmdLever(2400, 2289, isOffset: false, 15, null, oursDeltas), GpuTuneService.LeverOwnership.Foreign, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRN());
			J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRn(), GpuTuneService.JudgeAmdLever(2400, 2289, isOffset: false, 15, 2500, oursDeltas), GpuTuneService.LeverOwnership.Foreign, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRO());
			J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRo(), GpuTuneService.JudgeAmdLever(-500, 0, isOffset: true, 15, -500, oursDeltas), GpuTuneService.LeverOwnership.Ours, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRP());
			J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRp(), GpuTuneService.JudgeAmdLever(1080, 1200, isOffset: false, 10, 1080, new int[1]), GpuTuneService.LeverOwnership.Ours, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRQ());
			agentSettings4 = new AgentSettings
			{
				GpuTuneAmdCoolPowerPct = -30
			};
			(int Id, string Fa, bool Blocking, int[] Ours, int? Tol)[] source2 = GpuTuneService.AmdPreflightLevers(agentSettings4, isOverdriveN: true, odnPowerStockKnown: true);
			(int, string, bool, int[], int?)[] source3 = GpuTuneService.AmdPreflightLevers(agentSettings4, isOverdriveN: false, odnPowerStockKnown: true);
			tuple124 = source2.FirstOrDefault(((int Id, string Fa, bool Blocking, int[] Ours, int? Tol) l) => l.Id == 9);
			value188 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRq();
			if (tuple124.Item2 != null && tuple124.Item3)
			{
				int? item61 = tuple124.Item5;
				k = 0;
				if (item61 == k && tuple124.Item4.Length == 0 && !source3.Any(((int Id, string Fa, bool Blocking, int[] Ours, int? Tol) l) => l.Id == 9) && source3.Select(((int Id, string Fa, bool Blocking, int[] Ours, int? Tol) l) => l.Id).SequenceEqual(new int[3] { 0, 8, 37 }))
				{
					num316 = ((from l in source2.Take(3)
						select (Id: l.Id, Blocking: l.Blocking, Tol: l.Tol)).SequenceEqual<(int, bool, int?)>(source3.Select(((int Id, string Fa, bool Blocking, int[] Ours, int? Tol) l) => (Id: l.Id, Blocking: l.Blocking, Tol: l.Tol))) ? 1 : 0);
					goto IL_1f57b;
				}
			}
			num316 = 0;
			goto IL_1f57b;
		}
		int vFails2;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atW())
		{
			vFails2 = 0;
			GpuTuneService.TuneLevel tuneLevel = GpuTuneService.TuneLevel.SiliconLottery;
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atw());
			Func<int, int, bool, int, int, int> func32 = GpuTuneService.ApplySafetyMargin;
			Func<int, int, int, int> func33 = (int m, int fatalKhz2, int l) => GpuTuneService.UvDeepeningCeilingKhz(m, fatalKhz2, l);
			Func<int, int, int, int, int> func34 = GpuTuneService.UvDeepeningCeilingKhz;
			E(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqg(), func32(135000, 150000, arg3: true, 0, 0), func32(135000, 150000, arg3: true, 0, (int)tuneLevel), 90000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atX());
			E(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqh(), func32(135000, 150000, arg3: false, 0, 0), func32(135000, 150000, arg3: false, 0, (int)tuneLevel), 105000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atx());
			E(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqi(), func32(300000, 0, arg3: false, 0, 0), func32(300000, 0, arg3: false, 0, (int)tuneLevel), 270000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atY());
			E(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqj(), func32(270000, 0, arg3: false, 300000, 0), func32(270000, 0, arg3: false, 300000, (int)tuneLevel), 240000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aty());
			E(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqk(), func32(135000, 150000, arg3: true, 450000, 0), func32(135000, 150000, arg3: true, 450000, (int)tuneLevel), 90000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atZ());
			E(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aql(), func32(15000, 30000, arg3: true, 0, 0), func32(15000, 30000, arg3: true, 0, (int)tuneLevel), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqM());
			E(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqm(), func32(0, 30000, arg3: true, 0, 0), func32(0, 30000, arg3: true, 0, (int)tuneLevel), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqN());
			E(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqn(), func32(60000, 0, arg3: false, 15000, 0), func32(60000, 0, arg3: false, 15000, (int)tuneLevel), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atz());
			E(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqo(), func32(285000, 300000, arg3: true, 300000, 0), func32(285000, 300000, arg3: true, 300000, (int)tuneLevel), 240000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUA());
			E(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqp(), func33(450000, 210000, 0), func33(450000, 210000, (int)tuneLevel), 165000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUa());
			E(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqq(), func33(450000, 0, 0), func33(450000, 0, (int)tuneLevel), 450000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUB());
			E(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqr(), func33(210000, 450000, 0), func33(210000, 450000, (int)tuneLevel), 210000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUb());
			E(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aqs(), func33(450000, 30000, 0), func33(450000, 30000, (int)tuneLevel), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUC());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUc(), func34(450000, 0, 0, 360000), 330000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUD());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUd(), func34(450000, 360000, 0, 360000), 315000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUE());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUe(), func34(450000, 0, 0, 0), 450000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUF());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUf());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUG(), func32(135000, 150000, arg3: true, 0, 2), 45000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUg());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUH(), func32(135000, 150000, arg3: true, 0, 1), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUh());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUI(), func32(300000, 0, arg3: false, 0, 2), 225000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUi());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUJ(), func32(300000, 0, arg3: false, 0, 1), 180000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUj());
			Func<int, int, int, int> func35 = GpuTuneService.AmdCoreMarginMhz;
			E(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUK(), func35(90, 0, 0), func35(90, 0, (int)tuneLevel), 60, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUk());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUL(), func35(90, 0, 2), 15, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUl());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUM(), func35(90, 0, 1), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUm());
			Func<int, int, int, int> func36 = GpuTuneService.LevelClockValueKhz;
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUN(), func36(2, 30000, 5000), 15000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUn());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUO(), func36(1, 30000, 5000), 5000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUo());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUP(), func36(2, 240000, 0), 180000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUp());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUQ(), func36(1, 10000, 5000), 5000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUq());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUR(), func35(30, 0, 0), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUr());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUS(), func35(15, 0, 0), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUs());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUT(), func35(0, 0, 0), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUt());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUU(), func35(60, 120, (int)tuneLevel), 30, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUu());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUV(), func35(60, 120, 0), 30, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUv());
			Func<int, int, int, int> func37 = GpuTuneService.UvDeepeningMarginKhz;
			E(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUW(), func37(225000, 150000, 0), func37(225000, 150000, (int)tuneLevel), 195000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUw());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUX(), func37(225000, 150000, 2), 150000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUx());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUY(), func37(225000, 150000, 1), 150000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUy());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUZ(), func37(160000, 150000, 1), 150000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aUz());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auA(), func37(150000, 150000, 1), 150000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aua());
			Func<int, bool, int, int, (int, int)> func38 = GpuTuneService.AmdUvCapFor;
			E(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auB(), func38(-120, arg2: false, 15, 0).Item1, func38(-120, arg2: false, 15, (int)tuneLevel).Item1, -90, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aub());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auC(), func38(-120, arg2: false, 15, 2).Item1, -75, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auc());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auD(), func38(-120, arg2: false, 15, 1).Item1, -60, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aud());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auE(), func38(-120, arg2: false, 15, 1).Item2, 60, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aue());
			E(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auF(), func38(-90, arg2: true, 15, 0).Item1, func38(-90, arg2: true, 15, (int)tuneLevel).Item1, -90, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auf());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auG(), func38(-90, arg2: true, 15, 1).Item1, -60, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aug());
			E(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auH(), func38(-15, arg2: false, 15, 0).Item1, func38(-15, arg2: false, 15, (int)tuneLevel).Item1, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auh());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auI(), func38(0, arg2: false, 15, 0).Item1, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aui());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auJ());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auj(), func32(400000, 0, arg3: false, 100000, 3), 55000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auK());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auk(), func32(400000, 0, arg3: false, 100000, 2), 10000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auL());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aul(), func32(400000, 0, arg3: false, 100000, 1), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auM());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aum(), func32(400000, 0, arg3: false, 100000, 3) < 100000 && func32(400000, 0, arg3: false, 100000, 2) < 100000 && func32(400000, 0, arg3: false, 100000, 1) < 100000, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auN());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aun(), func35(90, 90, (int)tuneLevel), 45, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auO());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auo(), func35(90, 90, 0), 45, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auP());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aup(), func33(450000, 210000, 2), 120000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auQ());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auq(), func33(450000, 210000, 1), 75000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auR());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aur());
			Func<float?, float?, bool> func39 = GpuTuneService.UvCapAboveAdaptive;
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auS(), func39(1087f, 1093f), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aus());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auT(), func39(1087f, 1075f), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aut());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auU(), func39(1087f, 1062f), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auu());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auV(), func39(1087f, 1087f), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auv());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auW(), func39(null, 1093f), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auw());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auX(), func39(1087f, null), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aux());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auY());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auy(), TuneEngine.ScanHitFlat(3), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auZ());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.auz(), TuneEngine.ScanHitFlat(2), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVA());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVa(), TuneEngine.ScanHitFlat(4), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVB());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVb(), TuneEngine.ScanFlatLimit, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVC());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVc());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVD(), TuneEngine.WalkDownReachKhz, 240000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVd());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVE(), TuneEngine.WalkDownMaxSteps * 15000, TuneEngine.WalkDownReachKhz, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVe());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVF());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVf(), 15000, 15000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVG());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVg(), 15000, 15000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVH());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVh());
			Func<string, int, float?> func40 = GpuTuneService.UvCurveMeasuredMv;
			V2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVI(), func40(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVi(), -60), 1093f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVJ());
			V2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVj(), func40(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVi(), -90), 1062f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVK());
			V2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVk(), func40(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVi(), 0), null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVL());
			V2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVl(), func40(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), -60), null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVM());
			V2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVm(), func40(null, -60), null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVN());
			V2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVn(), func40(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVO(), -60), null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVo());
			V2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVP(), func40(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVp(), -60), null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVQ());
			CultureInfo currentCulture4 = Thread.CurrentThread.CurrentCulture;
			try
			{
				Thread.CurrentThread.CurrentCulture = new CultureInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOC());
				V2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVq(), func40(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVi(), -60), 1093f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVR());
				V2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVr(), func40(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVS(), -60), 1093.5f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVs());
			}
			finally
			{
				Thread.CurrentThread.CurrentCulture = currentCulture4;
			}
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVT());
			Func<int, bool, bool> func41 = GpuTuneService.AmdEngineTableWriteAllowed;
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVt(), func41(1, arg2: true), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVU());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVu(), func41(1, arg2: false), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVV());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVv(), func41(2, arg2: true), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVW());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVw(), func41(3, arg2: true), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVX());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVx(), func41(0, arg2: true), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVY());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVy(), func41(9, arg2: true), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVZ());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aVz(), func41(-5, arg2: true), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avA());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ava());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avB(), func39(1087f, 1062f), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avb());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avC(), func39(1087f, 1093f), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avc());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avD(), func39(956f, 1093f), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avd());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avE(), func39(1050f, 980f), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ave());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avF(), func39(null, null), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avf());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avG());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avg(), func32(450000, 0, arg3: false, 0, 1), 330000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avH());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avh(), func32(Math.Min(450000, 270000), 0, arg3: false, 0, 1), 150000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avI());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avi(), func32(Math.Min(240000, 270000), 0, arg3: false, 0, 3), 210000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avJ());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avj());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avK(), 3, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avk());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avL(), func32(300000, 0, arg3: false, 0, 3) - func32(300000, 0, arg3: false, 0, 2), 45000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avl());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avM(), func32(300000, 0, arg3: false, 0, 3) - func32(300000, 0, arg3: false, 0, 1), 90000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avm());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avN(), func35(300, 0, 3) - func35(300, 0, 2), 45, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avn());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avO());
			Func<int, int, int> func42 = GpuTuneService.EffectiveLevel;
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avo(), func42(3, 0), 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avP());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avp(), func42(0, 0), 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avQ());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avq(), func42(3, 2), 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avR());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avr(), func42(1, 2), 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avS());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avs(), func42(3, 1), 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avT());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avt(), func42(2, 2), 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avU());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avu(), func42(3, 9), 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avV());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avv(), func42(3, -1), 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avW());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avw(), func42(0, 1), 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avX());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avx(), TuneRecipeService.Builtin.MaxLevel, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avY());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avy());
			Func<string, int, int?> func43 = (string? c, int l) => GpuTuneService.NvUvOffsetForLevel(c, l);
			Func<string, int, int, int, int?> func44 = GpuTuneService.NvUvOffsetForLevel;
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avZ(), func43(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avz(), 3).HasValue, want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWA());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWa(), func43(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avz(), 2).GetValueOrDefault(-1), 240000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWB());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWb(), func43(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avz(), 1).GetValueOrDefault(-1), 180000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWC());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWc(), func43(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avz(), 0).HasValue, want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWD());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWd(), func43(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 2).HasValue, want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWE());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWe(), func43(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWF(), 2).HasValue, want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWf());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWG(), func43(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWg(), 2).GetValueOrDefault(-1), 120000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWH());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWh(), func44(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWg(), 2, 120000, 0).GetValueOrDefault(-1), 90000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWI());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWi(), func44(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWg(), 1, 120000, 0).GetValueOrDefault(-1), 60000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWJ());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWj(), func44(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avz(), 2, 300000, 33).GetValueOrDefault(-1), 180000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWK());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWk(), func44(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWL(), 2, 30000, 0).GetValueOrDefault(-1), 30000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWl());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWM());
			Func<int, int, int, int, string, bool, (int, int, int, int, int)> func45 = (int lv, int c, int u, int l3AmdUvMv, string? cv, bool odn) => ((int, int, int, int, int))GpuTuneService.DeriveLevelValues(lv, c, u, l3AmdUvMv, cv, odn);
			Func<int, int, int, int, string, bool, int, int, (int, int, int, int, int)> func46 = (int lv, int c, int u, int l3AmdUvMv, string? cv, bool odn, int mcl, int mco) => ((int, int, int, int, int))GpuTuneService.DeriveLevelValues(lv, c, u, l3AmdUvMv, cv, odn, mcl, mco);
			string value189 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWm();
			(int, int, int, int, int) tuple125 = func45(3, 240000, 330000, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avz(), arg6: false);
			B4(value189, tuple125.Item1 == 240000 && tuple125.Item2 == 330000 && tuple125.Item3 == 0 && tuple125.Item4 == 0 && tuple125.Item5 == 0, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWN());
			string value190 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWn();
			tuple125 = func45(2, 240000, 330000, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avz(), arg6: false);
			B4(value190, tuple125.Item1 == 180000 && tuple125.Item2 == 240000 && tuple125.Item3 == 0 && tuple125.Item4 == 0 && tuple125.Item5 == 0, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWO());
			string value191 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWo();
			tuple125 = func45(1, 240000, 330000, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avz(), arg6: false);
			B4(value191, tuple125.Item1 == 135000 && tuple125.Item2 == 180000 && tuple125.Item3 == 0 && tuple125.Item4 == 0 && tuple125.Item5 == 0, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWP());
			string value192 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWp();
			tuple125 = func45(2, 240000, 330000, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), arg6: false);
			B4(value192, tuple125.Item1 == 180000 && tuple125.Item2 == 255000 && tuple125.Item3 == 0 && tuple125.Item4 == 0 && tuple125.Item5 == 0, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWQ());
			string value193 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWq();
			tuple125 = func45(2, 240000, 0, -90, null, arg6: false);
			B4(value193, tuple125.Item1 == 180000 && tuple125.Item2 == 0 && tuple125.Item3 == -75 && tuple125.Item4 == 0 && tuple125.Item5 == 0, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWR());
			string value194 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWr();
			tuple125 = func45(1, 240000, 0, -90, null, arg6: false);
			B4(value194, tuple125.Item1 == 135000 && tuple125.Item2 == 0 && tuple125.Item3 == -60 && tuple125.Item4 == 0 && tuple125.Item5 == 0, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWS());
			string value195 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWs();
			tuple125 = func45(2, 240000, 0, -90, null, arg6: true);
			B4(value195, tuple125.Item1 == 180000 && tuple125.Item2 == 0 && tuple125.Item3 == -90 && tuple125.Item4 == 0 && tuple125.Item5 == 0, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWT());
			string value196 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWt();
			tuple125 = func45(1, 240000, 0, -90, null, arg6: true);
			B4(value196, tuple125.Item1 == 0 && tuple125.Item2 == 0 && tuple125.Item3 == 0 && tuple125.Item4 == 0 && tuple125.Item5 == 0, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWU());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWu(), func45(1, 60000, 0, 0, null, arg6: false).Item1, 15000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWV());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWv(), func45(1, 15000, 0, 0, null, arg6: false).Item1, 15000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWW());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWw(), func45(1, 390000, 0, 0, null, arg6: false).Item1 < func45(2, 390000, 0, 0, null, arg6: false).Item1 && func45(2, 390000, 0, 0, null, arg6: false).Item1 < 390000, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWX());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWx(), func45(2, 390000, 0, 0, null, arg6: false).Item1 <= 345000 && func45(1, 390000, 0, 0, null, arg6: false).Item1 <= 300000, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWY());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWy(), func45(2, 135000, 0, 0, null, arg6: false).Item1 <= 105000, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWZ());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aWz(), func45(2, 300000, 0, 0, null, arg6: false).Item1 <= 255000, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awA());
			string value197 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awa();
			tuple125 = func46(3, 240000, 330000, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avz(), arg6: false, 1800, 330000);
			B4(value197, tuple125.Item1 == 240000 && tuple125.Item2 == 330000 && tuple125.Item3 == 0 && tuple125.Item4 == 1800 && tuple125.Item5 == 330000, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awB());
			string value198 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awb();
			tuple125 = func46(2, 240000, 330000, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avz(), arg6: false, 1800, 330000);
			B4(value198, tuple125.Item1 == 180000 && tuple125.Item2 == 240000 && tuple125.Item3 == 0 && tuple125.Item4 == 1725 && tuple125.Item5 == 255000, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awC());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awc(), func46(1, 240000, 330000, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avz(), arg6: false, 1800, 330000).Item4 == 1665 && func46(1, 240000, 330000, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avz(), arg6: false, 1800, 330000).Item5 == 195000, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awD());
			string value199 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awd();
			tuple125 = func46(1, 240000, 330000, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avz(), arg6: false, 0, 0);
			B4(value199, tuple125.Item1 == 135000 && tuple125.Item2 == 180000 && tuple125.Item3 == 0 && tuple125.Item4 == 0 && tuple125.Item5 == 0, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awE());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awe(), func45(3, 0, 0, -60, null, arg6: false).Item3 == -60 && func45(2, 0, 0, -60, null, arg6: false).Item3 == -45 && func45(1, 0, 0, -60, null, arg6: false).Item3 == -30, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awF());
			Func<string, int, int?> func47 = GpuTuneService.CurveDropAt;
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awf(), func47(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avz(), 240000).GetValueOrDefault(-1), 110, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awG());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awg(), func47(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.avz(), 195000).HasValue, want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awH());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awh(), func47(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awI(), 240000).HasValue, want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awi());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awJ());
			Func<int, GpuTuneService.TuneLevel> func48 = GpuTuneService.NormalizeLevel;
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awj(), (int)func48(0), 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awK());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awk(), 3, 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awL());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awl(), (int)func48(3), 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awM());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awm(), (int)func48(2), 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awN());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awn(), (int)func48(1), 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awO());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awo(), (int)func48(9), 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awP());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awp(), (int)func48(-5), 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awQ());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awq(), GpuTuneService.LevelExtraUnits(3), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awR());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awr(), GpuTuneService.LevelExtraUnits(2), 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awS());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aws(), GpuTuneService.LevelExtraUnits(1), 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awT());
			Func<int, bool> func49 = (int r) => GpuTuneService.UvWalkDownSatisfied(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXH(), r, 13);
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awt(), GpuTuneService.UvDeepeningMarginKhz(255000, 225000, 3), 225000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awU());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awu(), func49(255000), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awV());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awv(), func49(225000), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awW());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aww(), GpuTuneService.UvWalkDownSatisfied(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awX(), 225000, 13), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awx());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awY(), GpuTuneService.UvWalkDownSatisfied(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awy(), 225000, 13), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awZ());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.awz(), GpuTuneService.UvWalkDownSatisfied(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXA(), 225000, 13), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXa());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXB(), GpuTuneService.UvWalkDownSatisfied(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 225000, 13), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXb());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXC(), GpuTuneService.UvWalkDownNeeded(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 210000, 7), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXc());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXD(), GpuTuneService.UvWalkDownNeeded(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXd(), 210000, 7), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXE());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXe(), GpuTuneService.UvWalkDownNeeded(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXF(), 300000, 0), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXf());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXG(), GpuTuneService.UvWalkDownNeeded(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 30000, 7), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXg());
			Func<string, int, int, bool, float, float, List<GpuTuneService.TuneViolation>> func50 = (string curveNv, int l3Uv, int uvMvFloor, bool pin, float sf, float ef) => GpuTuneService.CheckInvariants(new GpuTuneService.TuneSnapshot(IsOverdriveN: false, l3Uv, l3Uv, 0, curveNv, uvMvFloor, 0, pin, sf, ef));
			Func<List<GpuTuneService.TuneViolation>, string, bool> func51 = (List<GpuTuneService.TuneViolation> vs, string rule) => vs.Any((GpuTuneService.TuneViolation x) => x.Rule == rule);
			List<GpuTuneService.TuneViolation> arg2 = func50(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXH(), 225000, 13, arg4: true, 0f, 0f);
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXh(), func51(arg2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adp()), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXI());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXi(), func51(arg2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXJ()), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXj());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXK(), func51(func50(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXk(), 345000, 0, arg4: true, 0f, 0f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXJ()), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXL());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXl(), func50(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXF(), 300000, 0, arg4: true, 0f, 0f).Count, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXM());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXm(), func51(func50(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXF(), 300000, 0, arg4: false, 70f, 50f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adR()), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXN());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXn(), func51(func50(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXF(), 300000, 0, arg4: true, 70f, 50f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adR()), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXO());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXo(), func51(func50(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXF(), 300000, 0, arg4: false, 70f, 68f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adR()), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXP());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXp(), func50(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 300000, 0, arg4: true, 0f, 0f).Count, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXQ());
			Func<int, int, (int, int, int, int, int)> func52 = (int lv, int l3) => ((int, int, int, int, int))GpuTuneService.DeriveLevelValues(lv, l3, 0, 0, null, isOverdriveN: false);
			string value200 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXq();
			tuple125 = func52(1, 30000);
			(int, int, int, int, int) tuple126 = func52(2, 30000);
			B4(value200, tuple125.Item1 == tuple126.Item1 && tuple125.Item2 == tuple126.Item2 && tuple125.Item3 == tuple126.Item3 && tuple125.Item4 == tuple126.Item4 && tuple125.Item5 == tuple126.Item5, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXR());
			string value201 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXr();
			tuple126 = func52(1, 300000);
			tuple125 = func52(2, 300000);
			B4(value201, tuple126.Item1 == tuple125.Item1 && tuple126.Item2 == tuple125.Item2 && tuple126.Item3 == tuple125.Item3 && tuple126.Item4 == tuple125.Item4 && tuple126.Item5 == tuple125.Item5, want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXS());
			string value202 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXs();
			tuple125 = func52(1, 45000);
			tuple126 = func52(2, 45000);
			B4(value202, tuple125.Item1 == tuple126.Item1 && tuple125.Item2 == tuple126.Item2 && tuple125.Item3 == tuple126.Item3 && tuple125.Item4 == tuple126.Item4 && tuple125.Item5 == tuple126.Item5, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXT());
			N2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXt(), func52(1, 30000).Item1, 15000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXU());
			AgentSettings s5 = LvFix(1, 210000, 0, odn: true, amd: true);
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXu(), HardwareReport.AnyProfileStored(s5, isAmd: true), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXV());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXv(), HardwareReport.LevelDerivedToNothing(s5, isAmd: true), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXW());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXw(), HardwareReport.LevelNilOcOnly(s5, isAmd: true), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXX());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXx(), HardwareReport.LevelDerivedToNothing(LvFix(2, 210000, 0, odn: true, amd: true), isAmd: true), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXY());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXy(), HardwareReport.LevelDerivedToNothing(LvFix(3, 210000, 0, odn: true, amd: true), isAmd: true), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXZ());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXz(), HardwareReport.LevelDerivedToNothing(LvFix(3, 210000, 0, odn: true, amd: true, 3, 1), isAmd: true), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axA());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axa(), HardwareReport.LevelDerivedToNothing(LvFix(1, 210000, 0, odn: false, amd: true), isAmd: true), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axB());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axb(), HardwareReport.LevelDerivedToNothing(LvFix(1, 0, -30, odn: false, amd: true), isAmd: true), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axC());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axc(), HardwareReport.LevelDerivedToNothing(LvFix(1, 30000, 0, odn: false, amd: false, 3, 0, 30000), isAmd: false), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axD());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axd(), HardwareReport.LevelDerivedToNothing(LvFix(1, 0, 0, odn: true, amd: true), isAmd: true), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axE());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axe(), HardwareReport.LevelDerivedToNothing(LvFix(1, 210000, 0, odn: true, amd: true, 0), isAmd: true), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axF());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axf(), HardwareReport.LevelDerivedToNothing(LvFix(1, 210000, 0, odn: true, amd: true, 3, 0, 0, -50), isAmd: true), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axG());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axg(), HardwareReport.LevelDerivedToNothing(LvFix(3, 210000, 0, odn: true, amd: true, 3, 0, 0, 0, clearActives: true), isAmd: true), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axH());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axh(), HardwareReport.LevelDerivedToNothing(LvFix(2, 210000, 0, odn: true, amd: true, 3, 0, 0, 0, clearActives: true), isAmd: true), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axI());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axi(), HardwareReport.LotteryBaseStored(new AgentSettings
			{
				GpuTuneL3AmdUvMv = -30
			}), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axJ());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axj(), HardwareReport.LevelDerivedToNothing(LvFix(1, 210000, -30, odn: true, amd: true, 3, 0, 0, 0, clearActives: true, false), isAmd: true) && !HardwareReport.LevelNilOcOnly(LvFix(1, 210000, -30, odn: true, amd: true, 3, 0, 0, 0, clearActives: true, false), isAmd: true), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axK());
			B4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axk(), HardwareReport.LotteryBaseStored(LvFix(1, 0, 0, odn: true, amd: true)) || !HardwareReport.LotteryBaseStored(LvFix(1, 0, 0, odn: false, amd: false, 3, 0, 15000)), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axL());
			string value203;
			if (vFails2 != 0)
			{
				handler = new DefaultInterpolatedStringHandler(27, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axl());
				handler.AppendFormatted(vFails2);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
				value203 = handler.ToStringAndClear();
			}
			else
			{
				value203 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axM();
			}
			Console.WriteLine(value203);
			Environment.Exit((vFails2 != 0) ? 1 : 0);
			return;
		}
		int rFails3;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axm())
		{
			rFails3 = 0;
			using RSA rSA = RSA.Create(2048);
			string pub = rSA.ToXmlString(includePrivateParameters: false);
			string text187 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axN();
			byte[] bytes = Encoding.UTF8.GetBytes(text187);
			string text188 = Convert.ToBase64String(rSA.SignData(bytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axn(), TuneRecipeService.ArmEnforce(armRequested: true, already: false));
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axO(), !TuneRecipeService.ArmEnforce(armRequested: false, already: false));
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axo(), TuneRecipeService.ArmEnforce(armRequested: false, already: true));
			(int, TuneRecipeService.Values)? tuple127 = TuneRecipeService.ParseForTest(Encoding.UTF8.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axP()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axp(), out why19);
			string value204 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axQ();
			int num317;
			if (tuple127.HasValue)
			{
				TuneRecipeService.Values item62 = tuple127.GetValueOrDefault().Item2;
				if ((object)item62 != null)
				{
					num317 = ((!item62.EnforceArm) ? 1 : 0);
					goto IL_1a021;
				}
			}
			num317 = 0;
			goto IL_1a021;
			IL_19bc5:
			string value205;
			int num318;
			Check3(value205, (byte)num318 != 0);
			(int, TuneRecipeService.Values)? tuple128 = TuneRecipeService.ParseForTest(bytes, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axz(), out why19);
			string value206 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYA();
			int num319;
			if (tuple128.HasValue)
			{
				TuneRecipeService.Values item63 = tuple128.GetValueOrDefault().Item2;
				if ((object)item63 != null && !item63.TuneEnabled)
				{
					num319 = ((item63.Notice == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYa()) ? 1 : 0);
					goto IL_1a1c5;
				}
			}
			num319 = 0;
			goto IL_1a1c5;
			IL_19c65:
			string value207;
			int num320;
			Check3(value207, (byte)num320 != 0);
			string evidence3;
			(int, TuneRecipeService.Values)? tuple129 = TuneRecipeService.ParseForTest(Encoding.UTF8.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYU()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYQ(), out evidence3);
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYu(), !tuple129.HasValue && evidence3.Length > 0);
			string string2 = Encoding.UTF8.GetString(bytes);
			byte[] bytes2 = Encoding.UTF8.GetBytes(string2);
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYV(), !TuneRecipeService.VerifyWithKey(bytes2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), pub));
			using (RSA rSA2 = RSA.Create(2048))
			{
				string sigB5 = Convert.ToBase64String(rSA2.SignData(bytes2, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));
				Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYv(), !TuneRecipeService.VerifyWithKey(bytes2, sigB5, pub));
			}
			TuneRecipeService.Values builtin;
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYW(), !builtin.EngineV2);
			string b = Convert.ToBase64String(bytes);
			Func<byte[], string, bool> verify = (byte[] d2, string sigB3) => TuneRecipeService.VerifyWithKey(d2, sigB3, pub);
			(string, string) tuple130 = TuneRecipeService.CacheTelemetry(b, text188, verify);
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYw(), tuple130.Item1 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYX());
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYx(), tuple130.Item2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL());
			(string, string) tuple131 = TuneRecipeService.CacheTelemetry(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), verify);
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYY(), tuple131.Item1 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYy() && tuple131.Item2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL());
			(string, string) tuple132 = TuneRecipeService.CacheTelemetry(b, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYZ(), verify);
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYz(), tuple132.Item1.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYy(), StringComparison.Ordinal) && tuple132.Item2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL());
			byte[] array20;
			(string, string) tuple133 = TuneRecipeService.CacheTelemetry(Convert.ToBase64String(array20), text188, verify);
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayA(), tuple133.Item1.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYy(), StringComparison.Ordinal) && tuple133.Item2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL());
			string value208;
			if (rFails3 != 0)
			{
				handler = new DefaultInterpolatedStringHandler(28, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aya());
				handler.AppendFormatted(rFails3);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
				value208 = handler.ToStringAndClear();
			}
			else
			{
				value208 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayB();
			}
			Console.WriteLine(value208);
			Environment.Exit((rFails3 != 0) ? 1 : 0);
			return;
			IL_1a98d:
			string value209;
			int num321;
			Check3(value209, (byte)num321 != 0);
			string value210 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYr();
			(int, TuneRecipeService.Values)? tuple134;
			int num322;
			if (tuple134.HasValue)
			{
				TuneRecipeService.Values item64 = tuple134.GetValueOrDefault().Item2;
				if ((object)item64 != null)
				{
					num322 = ((!item64.EngineV2) ? 1 : 0);
					goto IL_1a0b3;
				}
			}
			num322 = 0;
			goto IL_1a0b3;
			IL_1a021:
			Check3(value204, (byte)num317 != 0);
			(int, TuneRecipeService.Values)? tuple135 = TuneRecipeService.ParseForTest(Encoding.UTF8.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axq()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axp(), out why19);
			string value211 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axR();
			int num323;
			if (tuple135.HasValue)
			{
				TuneRecipeService.Values item65 = tuple135.GetValueOrDefault().Item2;
				if ((object)item65 != null)
				{
					num323 = (item65.EnforceArm ? 1 : 0);
					goto IL_1a4e7;
				}
			}
			num323 = 0;
			goto IL_1a4e7;
			IL_1a850:
			string value212;
			int num324;
			Check3(value212, (byte)num324 != 0);
			Func<int, TuneRecipeService.Values, int> func53;
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYn(), func53(1, builtin) == 1);
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYO(), func53(2, builtin) == 2);
			(int, TuneRecipeService.Values)? tuple136;
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYo(), func53(1, tuple136.Value.Item2) == 3);
			(int, TuneRecipeService.Values)? tuple137;
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYP(), func53(3, tuple137.Value.Item2) == 2);
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYp(), func53(0, builtin) == 0);
			(int, TuneRecipeService.Values)? tuple138 = TuneRecipeService.ParseForTest(bytes, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYQ(), out why19);
			string value213 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYq();
			int num325;
			if (tuple138.HasValue)
			{
				TuneRecipeService.Values item66 = tuple138.GetValueOrDefault().Item2;
				if ((object)item66 != null)
				{
					num325 = (item66.EngineV2 ? 1 : 0);
					goto IL_1ac1e;
				}
			}
			num325 = 0;
			goto IL_1ac1e;
			IL_1a13c:
			string value214;
			int num326;
			Check3(value214, (byte)num326 != 0);
			tuple137 = TuneRecipeService.ParseForTest(bytes, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYJ(), out why19);
			string value215 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYj();
			int num327;
			if (tuple137.HasValue)
			{
				TuneRecipeService.Values item67 = tuple137.GetValueOrDefault().Item2;
				if ((object)item67 != null)
				{
					num327 = ((item67.MaxLevel == 2) ? 1 : 0);
					goto IL_1a7c7;
				}
			}
			num327 = 0;
			goto IL_1a7c7;
			IL_1a1c5:
			Check3(value206, (byte)num319 != 0);
			TuneRecipeService.Values item68 = tuple128.Value.Item2;
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYB(), TuneRecipeService.DisabledToPersist(stored: true, TuneRecipeService.Builtin, mem: false) && TuneRecipeService.DisabledToPersist(stored: true, TuneRecipeService.Builtin, mem: true));
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYb(), TuneRecipeService.DisabledToPersist(stored: false, item68, mem: false));
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYC(), !TuneRecipeService.DisabledToPersist(stored: true, TuneRecipeService.Builtin with
			{
				FromServer = true
			}, mem: false));
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYc(), Cap(150000) == 150000);
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYD(), Cap(900000) == 450000);
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYd(), Cap(0) == 450000);
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYE(), Ceil(ans: false, 0, 150000) == 150000);
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYe(), Ceil(ans: false, 0, 0) == ClockScanRules.FallbackCeilingKhz);
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYF(), Ceil(ans: true, 300000, 150000) == 150000);
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYf(), Ceil(ans: true, 300000, 900000) == 300000 && Ceil(ans: false, 0, 900000) == ClockScanRules.FallbackCeilingKhz);
			List<Type> list70 = (from t in typeof(TuneRecipeResponse).Assembly.GetTypes()
				where t.Namespace == typeof(TuneRecipeResponse).Namespace && t.Name.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyl(), StringComparison.Ordinal) && (object)t.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBR()) != null
				select t).ToList();
			List<string> list71 = (from t in list70
				where (object)t.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyM()) == null || (object)t.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fym()) == null
				select t.Name).ToList();
			handler = new DefaultInterpolatedStringHandler(53, 1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYG());
			handler.AppendFormatted(list70.Count);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYg());
			Check3(handler.ToStringAndClear(), list70.Count >= 5 && list71.Count == 0);
			if (list71.Count > 0)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYH() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list71));
			}
			tuple136 = TuneRecipeService.ParseForTest(bytes, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYh(), out why19);
			string value216 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYI();
			int num328;
			if (tuple136.HasValue)
			{
				TuneRecipeService.Values item69 = tuple136.GetValueOrDefault().Item2;
				if ((object)item69 != null && item69.HardCapKhz == 450000)
				{
					num328 = ((item69.AmdUvMaxDropMv == 120) ? 1 : 0);
					goto IL_1ab20;
				}
			}
			num328 = 0;
			goto IL_1ab20;
			IL_1a4e7:
			Check3(value211, (byte)num323 != 0);
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axr(), !TuneRecipeService.ArmEnforce(armRequested: true, already: false) || TuneRecipeService.DecideFallback(transportOk: true, hasTrustedCache: true, enforced: true) != TuneRecipeService.RecipeFallback.Closed);
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axS(), TuneRecipeService.DecideFallback(transportOk: true, hasTrustedCache: true, enforced: true) == TuneRecipeService.RecipeFallback.Cached);
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axs(), TuneRecipeService.DecideFallback(transportOk: true, hasTrustedCache: false, enforced: true) == TuneRecipeService.RecipeFallback.Closed);
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axT(), TuneRecipeService.DecideFallback(transportOk: true, hasTrustedCache: true, enforced: false) == TuneRecipeService.RecipeFallback.Cached);
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axt(), TuneRecipeService.DecideFallback(transportOk: true, hasTrustedCache: false, enforced: false) == TuneRecipeService.RecipeFallback.Builtin);
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axU(), TuneRecipeService.DecideFallback(transportOk: true, hasTrustedCache: true, enforced: true) != TuneRecipeService.RecipeFallback.Closed && TuneRecipeService.DecideFallback(transportOk: true, hasTrustedCache: true, enforced: false) != TuneRecipeService.RecipeFallback.Closed);
			(bool, bool)[] array21 = new(bool, bool)[4]
			{
				(true, true),
				(true, false),
				(false, true),
				(false, false)
			};
			for (k = 0; k < array21.Length; k++)
			{
				(bool, bool) tuple139 = array21[k];
				bool item70 = tuple139.Item1;
				bool item71 = tuple139.Item2;
				handler = new DefaultInterpolatedStringHandler(40, 2);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axu());
				handler.AppendFormatted(item70);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axV());
				handler.AppendFormatted(item71);
				Check3(handler.ToStringAndClear(), TuneRecipeService.DecideFallback(transportOk: false, item70, item71) == TuneRecipeService.RecipeFallback.Closed);
			}
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axv(), TuneRecipeService.DecideFallback(transportOk: true, hasTrustedCache: true, enforced: true) == TuneRecipeService.RecipeFallback.Cached && TuneRecipeService.DecideFallback(transportOk: true, hasTrustedCache: false, enforced: false) == TuneRecipeService.RecipeFallback.Builtin);
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axW(), TuneRecipeService.VerifyWithKey(bytes, text188, pub));
			array20 = (byte[])bytes.Clone();
			array20[^1] ^= 1;
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axw(), !TuneRecipeService.VerifyWithKey(array20, text188, pub));
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axX(), !TuneRecipeService.VerifyWithKey(bytes, text188, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
			tuple134 = TuneRecipeService.ParseForTest(bytes, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axx(), out why19);
			string value217 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axY();
			int num329;
			if (tuple134.HasValue)
			{
				TuneRecipeService.Values item72 = tuple134.GetValueOrDefault().Item2;
				if ((object)item72 != null && item72.HardCapKhz == 200000)
				{
					num329 = ((item72.TimeoutStrikes == 1) ? 1 : 0);
					goto IL_1ab91;
				}
			}
			num329 = 0;
			goto IL_1ab91;
			IL_1a7c7:
			Check3(value215, (byte)num327 != 0);
			(int, TuneRecipeService.Values)? tuple140 = TuneRecipeService.ParseForTest(bytes, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axx(), out why19);
			string value218 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYK();
			int num330;
			if (tuple140.HasValue)
			{
				TuneRecipeService.Values item73 = tuple140.GetValueOrDefault().Item2;
				if ((object)item73 != null)
				{
					num330 = ((item73.MaxLevel == 3) ? 1 : 0);
					goto IL_1a9fe;
				}
			}
			num330 = 0;
			goto IL_1a9fe;
			IL_1a0b3:
			Check3(value210, (byte)num322 != 0);
			(int, TuneRecipeService.Values)? tuple141 = TuneRecipeService.ParseForTest(bytes, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYS(), out why19);
			string value219 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYs();
			int num331;
			if (tuple141.HasValue)
			{
				TuneRecipeService.Values item74 = tuple141.GetValueOrDefault().Item2;
				if ((object)item74 != null)
				{
					num331 = ((!item74.EngineV2) ? 1 : 0);
					goto IL_19f98;
				}
			}
			num331 = 0;
			goto IL_19f98;
			IL_1ac1e:
			Check3(value213, (byte)num325 != 0);
			value209 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYR();
			if (tuple137.HasValue)
			{
				TuneRecipeService.Values item75 = tuple137.GetValueOrDefault().Item2;
				if ((object)item75 != null)
				{
					num321 = ((!item75.EngineV2) ? 1 : 0);
					goto IL_1a98d;
				}
			}
			num321 = 0;
			goto IL_1a98d;
			IL_1a9fe:
			Check3(value218, (byte)num330 != 0);
			string s6 = text187.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYL());
			string evidence4;
			(int, TuneRecipeService.Values)? tuple142 = TuneRecipeService.ParseForTest(Encoding.UTF8.GetBytes(s6), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axx(), out evidence4);
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYl(), !tuple142.HasValue && evidence4.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYM()));
			builtin = TuneRecipeService.Builtin;
			func53 = TuneRecipeService.CeilingToPersist;
			Check3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYm(), !builtin.FromServer);
			value212 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYN();
			if (tuple137.HasValue)
			{
				TuneRecipeService.Values item76 = tuple137.GetValueOrDefault().Item2;
				if ((object)item76 != null)
				{
					num324 = (item76.FromServer ? 1 : 0);
					goto IL_1a850;
				}
			}
			num324 = 0;
			goto IL_1a850;
			IL_1ab20:
			Check3(value216, (byte)num328 != 0);
			value214 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYi();
			if (tuple136.HasValue)
			{
				TuneRecipeService.Values item77 = tuple136.GetValueOrDefault().Item2;
				if ((object)item77 != null)
				{
					num326 = ((item77.MaxLevel == 3) ? 1 : 0);
					goto IL_1a13c;
				}
			}
			num326 = 0;
			goto IL_1a13c;
			IL_1ab91:
			Check3(value217, (byte)num329 != 0);
			(int, TuneRecipeService.Values)? tuple143 = TuneRecipeService.ParseForTest(bytes, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axy(), out why19);
			value205 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.axZ();
			if (tuple143.HasValue)
			{
				TuneRecipeService.Values item78 = tuple143.GetValueOrDefault().Item2;
				if ((object)item78 != null)
				{
					num318 = ((item78.HardCapKhz == 450000) ? 1 : 0);
					goto IL_19bc5;
				}
			}
			num318 = 0;
			goto IL_19bc5;
			IL_19f98:
			Check3(value219, (byte)num331 != 0);
			(int, TuneRecipeService.Values)? tuple144 = TuneRecipeService.ParseForTest(bytes, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYT(), out why19);
			value207 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aYt();
			if (tuple144.HasValue)
			{
				TuneRecipeService.Values item79 = tuple144.GetValueOrDefault().Item2;
				if ((object)item79 != null)
				{
					num320 = ((!item79.EngineV2) ? 1 : 0);
					goto IL_19c65;
				}
			}
			num320 = 0;
			goto IL_19c65;
		}
		int fails3;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayb())
		{
			(string, GpuTuneService.TuneJudgeInput, string, string)[] obj34 = new(string, GpuTuneService.TuneJudgeInput, string, string)[9]
			{
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayC(), new GpuTuneService.TuneJudgeInput(IsAmd: true, 0, 0, -90, 0, -7.0, 86f, 100f, 70f, 73f, 3.0, 1.2, MaxCoolSaved: false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayD()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayd(), new GpuTuneService.TuneJudgeInput(IsAmd: false, 150000, 0, 0, 0, 0.0, null, null, null, null, 3.0, 1.2, MaxCoolSaved: false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayE()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aye(), new GpuTuneService.TuneJudgeInput(IsAmd: true, 0, 0, -75, 0, 0.5, 304f, 303f, 52f, 53f, 3.0, 1.2, MaxCoolSaved: false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayF()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayf(), new GpuTuneService.TuneJudgeInput(IsAmd: false, 0, 130, 0, 2820, 0.0, 230f, 181f, 64f, 58f, 3.0, 1.2, MaxCoolSaved: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayc()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayG(), new GpuTuneService.TuneJudgeInput(IsAmd: true, 0, 0, -90, 0, 6.9, 303f, 304f, 86f, 86f, 3.0, 1.2, MaxCoolSaved: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayc()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayg(), new GpuTuneService.TuneJudgeInput(IsAmd: false, 135000, 0, 0, 0, 0.0, 154f, 128f, 67f, 61f, 3.0, 1.2, MaxCoolSaved: false, 85000), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayc()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayH(), new GpuTuneService.TuneJudgeInput(IsAmd: false, 0, 0, 0, 0, 0.0, 154f, 153f, 67f, 67f, 3.0, 1.2, MaxCoolSaved: false, 95000), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayF()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayh(), new GpuTuneService.TuneJudgeInput(IsAmd: true, 0, 0, 0, 0, -6.5, 144f, 126f, 77f, 71f, 3.0, 1.2, MaxCoolSaved: false, 0, -95), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayc()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayi(), new GpuTuneService.TuneJudgeInput(IsAmd: true, 0, 0, 0, 0, -0.3, 144f, 143f, 77f, 77f, 3.0, 1.2, MaxCoolSaved: false, 0, -95), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayF())
			};
			fails3 = 0;
			(string, GpuTuneService.TuneJudgeInput, string, string)[] array22 = obj34;
			for (k = 0; k < array22.Length; k++)
			{
				(string, GpuTuneService.TuneJudgeInput, string, string) tuple145 = array22[k];
				(string Outcome, string? Note) tuple146 = GpuTuneService.JudgeOutcome(tuple145.Item2);
				string item80 = tuple146.Outcome;
				string item81 = tuple146.Note;
				bool flag107 = item80 == tuple145.Item4 && (tuple145.Item3.Length == 0 || item80 != tuple145.Item3);
				if (!flag107)
				{
					fails3++;
				}
				handler = new DefaultInterpolatedStringHandler(23, 5);
				handler.AppendFormatted<string>(flag107 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
				handler.AppendFormatted<string>(tuple145.Item1, -22);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayJ());
				handler.AppendFormatted(item80);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayK());
				handler.AppendFormatted(tuple145.Item4);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
				handler.AppendFormatted((item81 == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayk() + item81 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj()));
				Console.WriteLine(handler.ToStringAndClear());
			}
			MB(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayL(), GpuTuneService.MaxCoolBasis(null, null, 147f, 58.2f), (P: 147f, T: 58.2f, B: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayl()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayM());
			MB(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aym(), GpuTuneService.MaxCoolBasis(109f, 54f, 147f, 58.2f), (P: 109f, T: 54f, B: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayN());
			MB(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayn(), GpuTuneService.MaxCoolBasis(null, 54f, 147f, 58.2f), (P: null, T: 54f, B: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayO());
			MB(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayo(), GpuTuneService.MaxCoolBasis(109f, null, 147f, 58.2f), (P: 109f, T: null, B: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayP());
			MB(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayp(), GpuTuneService.MaxCoolBasis(null, null, null, null), (P: null, T: null, B: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayl()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayQ());
			string value220;
			if (fails3 != 0)
			{
				handler = new DefaultInterpolatedStringHandler(29, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayq());
				handler.AppendFormatted(fails3);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
				value220 = handler.ToStringAndClear();
			}
			else
			{
				value220 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayR();
			}
			Console.WriteLine(value220);
			Environment.Exit((fails3 != 0) ? 1 : 0);
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayr())
		{
			(string, GpuTuneService.PowerCapDecisionInput, int)[] obj35 = new(string, GpuTuneService.PowerCapDecisionInput, int)[6]
			{
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayS(), new GpuTuneService.PowerCapDecisionInput(BenchUsable: true, 1314.0, 1371.0, 1.018, FanAuthority: false, 50), 0),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ays(), new GpuTuneService.PowerCapDecisionInput(BenchUsable: true, 1314.0, 1371.0, 1.018, FanAuthority: true, 50), 50),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayT(), new GpuTuneService.PowerCapDecisionInput(BenchUsable: true, 1357.0, 1371.0, 1.018, FanAuthority: true, 50), 0),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayt(), new GpuTuneService.PowerCapDecisionInput(BenchUsable: false, 0.0, 1371.0, 1.018, FanAuthority: true, 50), 50),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayU(), new GpuTuneService.PowerCapDecisionInput(BenchUsable: true, 1000.0, 1371.0, 1.018, FanAuthority: true, 115), 15),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayu(), new GpuTuneService.PowerCapDecisionInput(BenchUsable: true, 1000.0, 1371.0, 1.018, FanAuthority: true, 0), 0)
			};
			int num332 = 0;
			(string, GpuTuneService.PowerCapDecisionInput, int)[] array23 = obj35;
			for (k = 0; k < array23.Length; k++)
			{
				(string, GpuTuneService.PowerCapDecisionInput, int) tuple147 = array23[k];
				int num333 = GpuTuneService.DecidePerfPowerPct(tuple147.Item2);
				bool flag108 = num333 == tuple147.Item3;
				if (!flag108)
				{
					num332++;
				}
				handler = new DefaultInterpolatedStringHandler(13, 4);
				handler.AppendFormatted<string>(flag108 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
				handler.AppendFormatted<string>(tuple147.Item1, -26);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayV());
				handler.AppendFormatted(num333);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayv());
				handler.AppendFormatted(tuple147.Item3);
				Console.WriteLine(handler.ToStringAndClear());
			}
			string value221;
			if (num332 != 0)
			{
				handler = new DefaultInterpolatedStringHandler(30, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayW());
				handler.AppendFormatted(num332);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
				value221 = handler.ToStringAndClear();
			}
			else
			{
				value221 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayw();
			}
			Console.WriteLine(value221);
			Environment.Exit((num332 != 0) ? 1 : 0);
			return;
		}
		HealthMonitorService health2;
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayX())
		{
			AgentSettingsService agentSettingsService7 = new AgentSettingsService(new DpapiSecretProtector());
			agentSettingsService7.Load();
			ServerApiClient api4 = new ServerApiClient(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uj());
			health2 = new HealthMonitorService(agentSettingsService7, api4);
			health2.Start();
			GameTrackerService gameTracker3 = new GameTrackerService(agentSettingsService7, HarnessAccountApi(), new PerfHistoryService());
			GpuTuneService gpuTuneService2 = new GpuTuneService(agentSettingsService7, gameTracker3)
			{
				FanCurve = new GpuFanCurveService(health2, agentSettingsService7),
				LiveGpuRead = () => health2.ReadGpuLive()
			};
			Thread.Sleep(2500);
			string result47 = gpuTuneService2.BlockReasonAsync().GetAwaiter().GetResult();
			if (result47 != null)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayx() + result47);
				return;
			}
			string last = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			Progress<string> progress = new Progress<string>(delegate(string t)
			{
				int num481 = t.IndexOf('|');
				string text224;
				if (num481 <= 0 || !t.StartsWith('@'))
				{
					text224 = t;
				}
				else
				{
					int num482 = num481 + 1;
					text224 = t.Substring(num482, t.Length - num482);
				}
				string text225 = text224;
				if (!(text225 == last))
				{
					last = text225;
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyS() + text225);
				}
			});
			GpuTuneService.TuneResult result48 = gpuTuneService2.RunAsync(progress, () => KickAndRead(() => health2.LastGpuTempC), default(CancellationToken), () => KickAndRead(() => health2.LastGpuPowerW), () => KickAndRead(() => health2.LastGpuClockMhz), () => KickAndRead(() => health2.LastGpuThermalMaxC)).GetAwaiter().GetResult();
			AgentSettings settings = agentSettingsService7.Settings;
			string value222;
			if ((object)result48 != null)
			{
				handler = new DefaultInterpolatedStringHandler(155, 14);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayY());
				handler.AppendFormatted(result48.StableOffsetKhz / 1000);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayy());
				handler.AppendFormatted(result48.BaselineMpxs, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayZ());
				handler.AppendFormatted(result48.TunedMpxs, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
				handler.AppendFormatted((result48.BaselineMpxs > 0.0) ? ((result48.TunedMpxs - result48.BaselineMpxs) / result48.BaselineMpxs * 100.0) : 0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayz());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZA());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZa());
				handler.AppendFormatted(result48.TempStockC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZB());
				handler.AppendFormatted(result48.TempEffC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZb());
				handler.AppendFormatted(result48.PowerStockW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZB());
				handler.AppendFormatted(result48.PowerEffW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZc());
				handler.AppendFormatted((settings.GpuTuneMaxCoolLockMhz > 0 || settings.GpuTuneAmdMaxCoolDeltaMhz < 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZd() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZD());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZE());
				handler.AppendFormatted(settings.GpuNoiseScorePct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZe());
				handler.AppendFormatted(settings.GpuNoisePowerW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZF());
				handler.AppendFormatted(settings.GpuNoiseTempC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZf());
				handler.AppendFormatted(settings.GpuNoiseMvQuantum, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZG());
				handler.AppendFormatted(settings.GpuNoiseTempQuantum, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZg());
				value222 = handler.ToStringAndClear();
			}
			else
			{
				string text189 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZH();
				string lastStopNote = gpuTuneService2.LastStopNote;
				value222 = text189 + ((lastStopNote != null) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZh() + lastStopNote) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			Console.WriteLine(value222);
			return;
		}
		if (args.Length >= 2 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZI())
		{
			string[] array24 = File.ReadAllLines(args[1]);
			Dictionary<string, int> dictionary8 = new Dictionary<string, int>();
			int num334 = 0;
			int num335 = 0;
			array5 = array24;
			for (k = 0; k < array5.Length; k++)
			{
				string text190 = array5[k];
				string text191 = ((!text190.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZi())) ? (text190.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZJ()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZj() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NC()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZK());
				if (!(text191 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NC()))
				{
					num335++;
					string text192;
					if (text190.Length <= 32)
					{
						text192 = text190;
					}
					else
					{
						why19 = text190;
						int num336 = text190.IndexOf(']') + 2;
						text192 = why19.Substring(num336, why19.Length - num336);
					}
					string message3 = text192;
					if (!LogService.IsContinuationRecord(message3) && LogAlertService.IsImportant(text191, message3))
					{
						num334++;
						string key12 = LogAlertService.Signature(message3);
						dictionary8[key12] = dictionary8.GetValueOrDefault(key12) + 1;
					}
				}
			}
			handler = new DefaultInterpolatedStringHandler(110, 4);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZk());
			handler.AppendFormatted(array24.Length);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZL());
			handler.AppendFormatted(num335);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZl());
			handler.AppendFormatted(num334);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZM());
			handler.AppendFormatted(dictionary8.Count);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZm());
			Console.WriteLine(handler.ToStringAndClear());
			{
				foreach (KeyValuePair<string, int> item117 in dictionary8.OrderByDescending((KeyValuePair<string, int> kv) => kv.Value))
				{
					item117.Deconstruct(out why19, out k);
					string value223 = why19;
					int value224 = k;
					handler = new DefaultInterpolatedStringHandler(4, 2);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZN());
					handler.AppendFormatted(value224, -3);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					handler.AppendFormatted(value223);
					Console.WriteLine(handler.ToStringAndClear());
				}
				return;
			}
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZn())
		{
			if (args.Length >= 3 && args[1] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zU())
			{
				GpuBurnLoad.RunOne(new GpuBurnLoad.BurnConfig(Math.Clamp(Arg(3, 2048), 256, 4096), Math.Clamp(Arg(4, 8), 1, 32), Math.Clamp(Arg(5, 384), 1, 8192), Math.Clamp(Arg(6, 2), 0, 16), Arg(7, 0) != 0), TimeSpan.FromSeconds(Math.Clamp(Arg(2, 20), 1, 300)), CancellationToken.None);
			}
			else
			{
				GpuBurnLoad.Run(TimeSpan.FromSeconds((args.Length >= 2 && int.TryParse(args[1], out var result49)) ? Math.Clamp(result49, 1, 1020) : 60), CancellationToken.None);
			}
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZO())
		{
			int result50;
			int num337 = ((args.Length >= 2 && int.TryParse(args[1], out result50)) ? Math.Clamp(result50, 1, 1020) : 10);
			string text193 = ((args.Length >= 3) ? args[2] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SO());
			VramBenchmark.VramResult vramResult = VramBenchmark.Run(TimeSpan.FromSeconds(num337), 2654435769u, text193 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZo(), text193.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZP()), text193 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZp());
			Console.WriteLine(vramResult.GbPerSec.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb(), CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PZ() + vramResult.Errors + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PZ() + (vramResult.Ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZQ()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZq() + vramResult.FlippedBits + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZR() + vramResult.SingleBit + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZr() + vramResult.AddrLike);
			return;
		}
		if (args.Length >= 2 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZS())
		{
			NetworkHelperClient networkHelperClient = new NetworkHelperClient();
			int result51;
			if (args[1] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZs())
			{
				var (flag109, value225, value226, value227, flag110, text194) = networkHelperClient.GpuMemClockGetAsync().GetAwaiter().GetResult();
				string value228;
				if (!flag109)
				{
					value228 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZT() + ((text194 == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZt() + text194));
				}
				else
				{
					handler = new DefaultInterpolatedStringHandler(3, 4);
					handler.AppendFormatted(value225);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					handler.AppendFormatted(value226);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					handler.AppendFormatted(value227);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					handler.AppendFormatted(flag110 ? 1 : 0);
					value228 = handler.ToStringAndClear();
				}
				Console.WriteLine(value228);
			}
			else if (args[1] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU() && args.Length >= 3 && int.TryParse(args[2], out result51))
			{
				Console.WriteLine(networkHelperClient.GpuMemClockSetAsync(result51).GetAwaiter().GetResult() ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZu());
			}
			else
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZu());
			}
			return;
		}
		if (args.Length >= 2 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZV())
		{
			NetworkHelperClient networkHelperClient2 = new NetworkHelperClient();
			int result53;
			if (args[1] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU() && args.Length >= 3 && int.TryParse(args[2], out var result52))
			{
				Console.WriteLine(networkHelperClient2.GpuLockClockAsync(result52).GetAwaiter().GetResult() ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZu());
			}
			else if (args[1] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZv())
			{
				Console.WriteLine(networkHelperClient2.GpuUnlockClockAsync().GetAwaiter().GetResult() ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZu());
			}
			else if (args[1] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kC() && args.Length >= 3 && int.TryParse(args[2], out result53))
			{
				Console.WriteLine(networkHelperClient2.GpuClockSetAsync(result53).GetAwaiter().GetResult() ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZu());
			}
			else
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZu());
			}
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZW())
		{
			Environment.Exit(FanLoopSelftest.Run(args.Skip(1).ToArray()));
			return;
		}
		string scenario;
		if (args.Length >= 3 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZw())
		{
			string text195 = args[1];
			scenario = args[2];
			if (text195 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZX())
			{
				foreach (string item118 in GpuFanCurveService.SimulateTarget(T4(2, 65.0), T4(3, 71.0), T4(4, -0.18), 55.0, loadShiftAt: T4(5, -1.0), loadShiftC: T4(6, 0.0), steps: (int)T4(7, 120.0)))
				{
					Console.WriteLine(item118);
				}
				return;
			}
			{
				foreach (string item119 in GpuFanCurveService.Simulate(text195, Series(), D2(3, 40.0), D2(4, 44.0), D2(5, 71.0), (!(scenario == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx())) ? 1200 : 0))
				{
					Console.WriteLine(item119);
				}
				return;
			}
		}
		if (args.Length >= 2 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZY())
		{
			if (args[1] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZy())
			{
				double num338 = E2(2, 68.0);
				double num339 = E2(3, 88.0);
				double num340 = E2(4, 40.0);
				double num341 = E2(5, 28.0);
				double num342 = E2(6, 0.0);
				int num343 = (int)E2(7, 1.0);
				double num344 = 0.55;
				double num345 = 0.0;
				double num346 = 0.0;
				double value229 = 0.0;
				for (int num347 = 0; num347 < num343; num347++)
				{
					List<double> list72 = new List<double>();
					Random random = new Random(1000 + num347 * 977);
					for (double num348 = 0.0; num348 < num341; num348 += num344)
					{
						double num349 = num339 + (num338 - num339) * Math.Exp((0.0 - num348) / num340);
						if (num342 > 0.0)
						{
							num349 += (random.NextDouble() - 0.5) * 2.0 * num342;
						}
						list72.Add(Math.Round(num349));
					}
					double num350 = Math.Abs(GpuFanCurveService.ExtrapolateEquilibrium(list72, list72[list72.Count - 1]) - num339);
					if (num350 > num345)
					{
						num345 = num350;
					}
					num346 += num350;
					value229 = Math.Abs(list72[list72.Count - 1] - num339);
				}
				handler = new DefaultInterpolatedStringHandler(57, 7);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZZ());
				handler.AppendFormatted(num339, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZz());
				handler.AppendFormatted(num340, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azA());
				handler.AppendFormatted(num342, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aza());
				handler.AppendFormatted(num343);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azB());
				handler.AppendFormatted(num346 / (double)num343, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azb());
				handler.AppendFormatted(num345, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azC());
				handler.AppendFormatted(value229, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				Console.WriteLine(handler.ToStringAndClear());
			}
			else if (args[1] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azc())
			{
				string text196 = ((args.Length >= 3) ? args[2] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU());
				double num351 = D3(3, 40.0);
				double num352 = D3(4, num351 + 4.0);
				double num353 = D3(5, 71.0);
				GpuFanCurveService.FanProfileSpec spec = GpuFanCurveService.Spec(text196);
				GpuFanCurveService.ScanAnchors a4 = new GpuFanCurveService.ScanAnchors(num351, num352, num353, -0.18);
				GpuFanCurveService.FanZones fanZones6 = GpuFanCurveService.BuildZones(spec, a4);
				handler = new DefaultInterpolatedStringHandler(29, 4);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azD());
				handler.AppendFormatted(text196);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahm());
				handler.AppendFormatted(num351);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azd());
				handler.AppendFormatted(num352);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahN());
				handler.AppendFormatted(num353);
				Console.WriteLine(handler.ToStringAndClear());
				handler = new DefaultInterpolatedStringHandler(57, 6);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azE());
				handler.AppendFormatted(fanZones6.FanStop);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aze());
				handler.AppendFormatted(fanZones6.StopC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azF());
				handler.AppendFormatted(fanZones6.StartC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azf());
				handler.AppendFormatted(fanZones6.HoldEndC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azG());
				handler.AppendFormatted(fanZones6.RecoverEndC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azg());
				handler.AppendFormatted(fanZones6.MinPct);
				Console.WriteLine(handler.ToStringAndClear());
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azH() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), fanZones6.Points.Select(delegate((double t, double p) tuple89)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler71 = new DefaultInterpolatedStringHandler(3, 2);
					defaultInterpolatedStringHandler71.AppendFormatted(tuple89.t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
					defaultInterpolatedStringHandler71.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyN());
					defaultInterpolatedStringHandler71.AppendFormatted(tuple89.p, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler71.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
					return defaultInterpolatedStringHandler71.ToStringAndClear();
				})));
				StringBuilder stringBuilder = new StringBuilder(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azh());
				for (int num354 = 35; num354 <= 90; num354 += 5)
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder.AppendInterpolatedStringHandler handler2 = new StringBuilder.AppendInterpolatedStringHandler(5, 2, stringBuilder2);
					handler2.AppendFormatted(num354);
					handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azI());
					handler2.AppendFormatted(GpuFanCurveService.EvalCurve(fanZones6.Points, num354));
					handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azi());
					stringBuilder2.Append(ref handler2);
				}
				Console.WriteLine(stringBuilder.ToString());
			}
			else
			{
				NetworkHelperClient networkHelperClient3 = new NetworkHelperClient();
				int result55;
				if (args[1] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZs())
				{
					int? result54 = networkHelperClient3.GpuFanGetAsync().GetAwaiter().GetResult();
					Console.WriteLine((!result54.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZT() : result54.GetValueOrDefault().ToString());
				}
				else if (args[1] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU() && args.Length >= 3 && int.TryParse(args[2], out result55))
				{
					Console.WriteLine(networkHelperClient3.GpuFanSetAsync(result55).GetAwaiter().GetResult() ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZu());
				}
				else if (args[1] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZv())
				{
					Console.WriteLine(networkHelperClient3.GpuFanResetAsync().GetAwaiter().GetResult() ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZu());
				}
				else
				{
					Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZu());
				}
			}
			return;
		}
		if (args.Length >= 1 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azJ())
		{
			AgentSettingsService agentSettingsService8 = new AgentSettingsService(new DpapiSecretProtector());
			agentSettingsService8.Load();
			GpuTuneService gpuTuneService3 = new GpuTuneService(agentSettingsService8, null);
			Progress<string> progress2 = new Progress<string>(delegate(string m)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cx() + DateTime.Now.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtR()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFi() + m);
			});
			if (args.Length >= 2 && args[1] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azj())
			{
				int result56;
				int minutes = ((args.Length >= 3 && int.TryParse(args[2], out result56)) ? result56 : 10);
				bool? result57 = gpuTuneService3.RunMemValidateAsync(minutes, progress2).GetAwaiter().GetResult();
				string text197 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azK();
				string text198 = ((!result57.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : (result57.Value ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azL() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azk()));
				Console.WriteLine(text197 + text198);
			}
			else
			{
				int? result58 = gpuTuneService3.RunMemOcAsync(progress2).GetAwaiter().GetResult();
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azl() + (result58.HasValue ? (result58.Value / 1000 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke()));
			}
			return;
		}
		if (args.Length >= 2 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azM())
		{
			bool boosted = args[1] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv();
			int result59;
			int divisor = ((args.Length < 3 || !int.TryParse(args[2], out result59)) ? 1 : result59);
			Console.WriteLine(BenchWorkloads.RunPassCli(boosted, divisor));
			return;
		}
		if (args.Length >= 2 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azm())
		{
			int result60;
			if (args[1] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZs())
			{
				GpuClockOffset.ClockState clockState = GpuClockOffset.Read();
				string value230;
				if ((object)clockState != null)
				{
					handler = new DefaultInterpolatedStringHandler(3, 4);
					handler.AppendFormatted(clockState.DeltaKhz);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					handler.AppendFormatted(clockState.MinKhz);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					handler.AppendFormatted(clockState.MaxKhz);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					handler.AppendFormatted(clockState.Editable ? 1 : 0);
					value230 = handler.ToStringAndClear();
				}
				else
				{
					value230 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZT();
				}
				Console.WriteLine(value230);
			}
			else if (args[1] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU() && args.Length >= 3 && int.TryParse(args[2], out result60))
			{
				Console.WriteLine(GpuClockOffset.Set(result60) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZu());
			}
			else
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZu());
			}
			return;
		}
		if (args.Length >= 2 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azN())
		{
			int result61;
			if (args[1] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZs())
			{
				GpuPowerLimit.PowerState powerState = GpuPowerLimit.Read();
				string value231;
				if ((object)powerState != null)
				{
					handler = new DefaultInterpolatedStringHandler(4, 5);
					handler.AppendFormatted(powerState.CurrentPcm);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					handler.AppendFormatted(powerState.MinPcm);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					handler.AppendFormatted(powerState.DefaultPcm);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					handler.AppendFormatted(powerState.MaxPcm);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					handler.AppendFormatted(powerState.PolicyId);
					value231 = handler.ToStringAndClear();
				}
				else
				{
					value231 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZT();
				}
				Console.WriteLine(value231);
			}
			else if (args[1] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azn())
			{
				NvmlHostClient.WaitForSample(3000);
				double? num355 = NvmlQuery.PowerLimitW();
				double? num356 = NvmlQuery.PowerDrawW();
				int? num357 = NvmlQuery.UtilPct();
				string value232;
				if (num355.HasValue || num356.HasValue)
				{
					handler = new DefaultInterpolatedStringHandler(18, 3);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azO());
					handler.AppendFormatted(num355?.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZT());
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azo());
					handler.AppendFormatted(num356?.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZT());
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azP());
					handler.AppendFormatted(num357?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZT());
					value232 = handler.ToStringAndClear();
				}
				else
				{
					value232 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZT();
				}
				Console.WriteLine(value232);
			}
			else if (args[1] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZU() && args.Length >= 3 && int.TryParse(args[2], out result61))
			{
				Console.WriteLine(GpuPowerLimit.Set(result61) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZu());
			}
			else
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZu());
			}
			return;
		}
		if (args.Length >= 2 && args[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azp())
		{
			bool repair = args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azQ());
			flag59 = (uint)WebView2Runtime.ApplyLocalFile(args[1], repair, delegate(string m)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyn() + m);
			}) <= 2u;
			Environment.Exit((!flag59) ? 1 : 0);
		}
		if (IsUnhandledCliFlag(args))
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azq() + args[0]);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azR());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azr());
			handler = new DefaultInterpolatedStringHandler(48, 2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azS());
			handler.AppendFormatted(AppInfo.Version);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azs());
			handler.AppendFormatted(Assembly.GetExecutingAssembly().GetName().Version);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rS());
			Console.WriteLine(handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azT());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azt() + AppContext.BaseDirectory);
			Environment.Exit(2);
		}
		if (RelaunchFromLongPathIfShort(args))
		{
			return;
		}
		bool flag111 = Environment.GetEnvironmentVariable(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Tw()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rM();
		string predecessorSig = Environment.GetEnvironmentVariable(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TX()) ?? string.Empty;
		if (flag111)
		{
			string environmentVariable = Environment.GetEnvironmentVariable(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Tx());
			why19 = ((!(environmentVariable == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rh())) ? ((!(environmentVariable == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azU())) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azU()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rh());
			GpuIdentityWatch.CarriedDebloatPopup = why19;
			Environment.SetEnvironmentVariable(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Tw(), null);
			Environment.SetEnvironmentVariable(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TX(), null);
			Environment.SetEnvironmentVariable(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Tx(), null);
		}
		bool createdNew = true;
		using (InstallationIdentity.Current.IsGlobal ? new Mutex(initiallyOwned: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ty(), out createdNew) : null)
		{
			if (!createdNew)
			{
				MessageBox.Show(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tv());
				return;
			}
			bool createdNew2;
			using Mutex mutex = new Mutex(initiallyOwned: true, MutexName, out createdNew2);
			if (!createdNew2 && flag111)
			{
				try
				{
					createdNew2 = mutex.WaitOne(TimeSpan.FromSeconds(90.0));
				}
				catch (AbandonedMutexException)
				{
					createdNew2 = true;
				}
				LogService.Info(createdNew2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azV());
			}
			GpuIdentityWatch.StartedByRestart = flag111;
			GpuIdentityWatch.PredecessorSig = predecessorSig;
			EventWaitHandle showUi = new EventWaitHandle(initialState: false, EventResetMode.AutoReset, ShowUiEventName);
			if (!createdNew2)
			{
				try
				{
					showUi.Set();
				}
				catch
				{
				}
				showUi.Dispose();
				return;
			}
			ApplicationConfiguration.Initialize();
			Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
			Application.ThreadException += delegate(object _, ThreadExceptionEventArgs e)
			{
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyO(), e.Exception);
			};
			AppDomain.CurrentDomain.UnhandledException += delegate(object _, UnhandledExceptionEventArgs e)
			{
				if (e.ExceptionObject is Exception ex11)
				{
					LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyo() + e.IsTerminating + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh(), ex11);
				}
				else
				{
					LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyo() + e.IsTerminating + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkZ() + e.ExceptionObject);
				}
			};
			TaskScheduler.UnobservedTaskException += delegate(object? _, UnobservedTaskExceptionEventArgs e)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyP() + e.Exception.GetBaseException().GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + e.Exception.GetBaseException().Message);
				e.SetObserved();
			};
			using (new RuntimeDiagnostics(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azW(), delegate(string message2)
			{
				LogService.Info(message2);
			}))
			{
				// startup recovery gate: if the last update was interrupted
				// mid-apply, ONYX must not start normally - launch the updater in
				// recovery-only mode instead (it restores the previous version and
					// relaunches ONYX). No pending transaction -> zero impact.
				if (OnyxAppContext.RunStartupRecoveryGate())
				{
					showUi.Dispose();
					GC.KeepAlive(mutex);
					return;
				}
				OnyxAppContext context = new OnyxAppContext(args);
				EventWaitHandle uninstallExit = new EventWaitHandle(initialState: false, EventResetMode.ManualReset, UninstallExitEventName);
				Thread uninstallThread = new Thread((ThreadStart)delegate
				{
					try
					{
						uninstallExit.WaitOne();
						context.SignalUninstallExit();
					}
					catch
					{
					}
				});
				uninstallThread.IsBackground = true;
				uninstallThread.Name = "ONYX.UninstallExit";
				uninstallThread.Start();
				Thread thread = new Thread((ThreadStart)delegate
				{
					while (true)
					{
						try
						{
							showUi.WaitOne();
							context.SignalShowUi();
						}
						catch
						{
							break;
						}
					}
				});
				thread.IsBackground = true;
				thread.Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azw();
				thread.Start();
				using System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer
				{
					Interval = 1000
				};
				long lastUiPulse = Environment.TickCount64;
				timer.Tick += delegate
				{
					long tickCount2 = Environment.TickCount64;
					long num480 = tickCount2 - lastUiPulse;
					lastUiPulse = tickCount2;
					if (num480 >= 3000)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler70 = new DefaultInterpolatedStringHandler(88, 2);
						defaultInterpolatedStringHandler70.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyp());
						defaultInterpolatedStringHandler70.AppendFormatted(num480);
						defaultInterpolatedStringHandler70.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyQ());
						defaultInterpolatedStringHandler70.AppendFormatted(tickCount2);
						defaultInterpolatedStringHandler70.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyq());
						LogService.Warn(defaultInterpolatedStringHandler70.ToStringAndClear());
					}
				};
				timer.Start();
				Application.Run(context);
				uninstallExit.Dispose();
				showUi.Dispose();
				GC.KeepAlive(mutex);
				return;
			}
		}
		IL_1dc8c:
		string value233;
		int num358;
		S4(value233, (byte)num358 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHC());
		string value234 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHc();
		(int, int)? tuple149 = FanScanRules.ProbePair(84.0, 67.4, 86);
		int num359;
		if (tuple149.HasValue)
		{
			(int, int) valueOrDefault9 = tuple149.GetValueOrDefault();
			if (valueOrDefault9.Item1 == 67 && !FanScanRules.StallStepUp(valueOrDefault9.Item1, valueOrDefault9.Item2, 67.4, 0).HasValue)
			{
				tuple149 = FanScanRules.StallStepUp(valueOrDefault9.Item1 - 10, valueOrDefault9.Item2, 67.4, 0);
				flag59 = tuple149.HasValue;
				if (!flag59)
				{
					num359 = 0;
				}
				else if (!flag59)
				{
					num359 = 1;
				}
				else
				{
					(int, int) valueOrDefault10 = tuple149.GetValueOrDefault();
					num359 = ((valueOrDefault10.Item1 == 67 && valueOrDefault10.Item2 == 100) ? 1 : 0);
				}
				goto IL_258d3;
			}
		}
		num359 = 0;
		goto IL_258d3;
		IL_265cd:
		string value235;
		int num360;
		S4(value235, (byte)num360 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGz());
		string value236 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agA();
		tuple115 = FanScanRules.ProbePair(78.0, 85.0, 86);
		int num361;
		if (tuple115.HasValue)
		{
			(int, int) valueOrDefault11 = tuple115.GetValueOrDefault();
			if (valueOrDefault11.Item1 == 75 && valueOrDefault11.Item2 == 100 && !FanScanRules.ProbePair(78.0, 86.0, 86).HasValue)
			{
				num361 = ((!FanScanRules.ProbePair(78.1, 86.0, 86).HasValue) ? 1 : 0);
				goto IL_259c2;
			}
		}
		num361 = 0;
		goto IL_259c2;
		IL_1e099:
		handler = new DefaultInterpolatedStringHandler(49, 4);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asM());
		handler.AppendFormatted(AmdGpuService.ForgetToleranceOf(9, isOverdriveN: true, 2));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asm());
		(int, string, bool, int[], int?) tuple150;
		handler.AppendFormatted(tuple150.Item5);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asN());
		handler.AppendFormatted(AmdGpuService.ForgetToleranceOf(9, isOverdriveN: false, 2));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asn());
		handler.AppendFormatted(AmdGpuService.ForgetToleranceOf(0, isOverdriveN: true, 15));
		string value237;
		int num362;
		F2(value237, (byte)num362 != 0, want: true, handler.ToStringAndClear());
		HardwareOptimizationService.AmdPerfPowerCap amdPerfPowerCap = PerfCapOf(50, level: true, odn: true);
		string value238 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asO();
		bool got2 = amdPerfPowerCap == HardwareOptimizationService.AmdPerfPowerCap.StoredCapNotRaisedOnOverdriveN;
		handler = new DefaultInterpolatedStringHandler(79, 1);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aso());
		handler.AppendFormatted(amdPerfPowerCap);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asP());
		F2(value238, got2, want: true, handler.ToStringAndClear());
		HardwareOptimizationService.AmdPerfPowerCap amdPerfPowerCap2 = PerfCapOf(10, level: true, odn: false);
		string value239 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asp();
		bool got3 = amdPerfPowerCap2 == HardwareOptimizationService.AmdPerfPowerCap.Raise;
		handler = new DefaultInterpolatedStringHandler(70, 1);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asQ());
		handler.AppendFormatted(amdPerfPowerCap2);
		F2(value239, got3, want: true, handler.ToStringAndClear());
		HardwareOptimizationService.AmdPerfPowerCap amdPerfPowerCap3 = PerfCapOf(0, level: true, odn: true);
		HardwareOptimizationService.AmdPerfPowerCap amdPerfPowerCap4 = PerfCapOf(0, level: true, odn: false);
		string value240 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asq();
		bool got4 = amdPerfPowerCap3 == HardwareOptimizationService.AmdPerfPowerCap.Stock && amdPerfPowerCap4 == HardwareOptimizationService.AmdPerfPowerCap.Stock;
		handler = new DefaultInterpolatedStringHandler(50, 2);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asR());
		handler.AppendFormatted(amdPerfPowerCap3);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asr());
		handler.AppendFormatted(amdPerfPowerCap4);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asS());
		F2(value240, got4, want: true, handler.ToStringAndClear());
		HardwareOptimizationService.AmdPerfPowerCap amdPerfPowerCap5 = PerfCapOf(50, level: false, odn: true);
		HardwareOptimizationService.AmdPerfPowerCap amdPerfPowerCap6 = PerfCapOf(10, level: false, odn: false);
		string value241 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ass();
		bool got5 = amdPerfPowerCap5 == HardwareOptimizationService.AmdPerfPowerCap.Stock && amdPerfPowerCap6 == HardwareOptimizationService.AmdPerfPowerCap.Stock;
		handler = new DefaultInterpolatedStringHandler(61, 2);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asT());
		handler.AppendFormatted(amdPerfPowerCap5);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asr());
		handler.AppendFormatted(amdPerfPowerCap6);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ast());
		F2(value241, got5, want: true, handler.ToStringAndClear());
		bool flag112 = HardwareOptimizationService.AmdStoredPerfResultIsStale(50, isOverdriveN: true);
		bool flag113 = HardwareOptimizationService.AmdStoredPerfResultIsStale(10, isOverdriveN: false);
		bool flag114 = HardwareOptimizationService.AmdStoredPerfResultIsStale(0, isOverdriveN: true);
		string value242 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asU();
		bool got6 = flag112 && !flag113 && !flag114;
		handler = new DefaultInterpolatedStringHandler(64, 3);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asu());
		handler.AppendFormatted(flag112);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asV());
		handler.AppendFormatted(flag113);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asv());
		handler.AppendFormatted(flag114);
		F2(value242, got6, want: true, handler.ToStringAndClear());
		AgentSettings agentSettings5 = new AgentSettings
		{
			GpuTunePerfPlPct = 50,
			GpuTuneTunedMpxs = 108.5,
			GpuTunePerfPowerW = 161f,
			GpuTunePerfHotC = 81f,
			GpuTunePerfFanPct = 74f,
			GpuTuneBaselineMpxs = 100.4000015258789,
			GpuTunePowerStockW = 118f,
			GpuTuneOffsetKhz = 60000,
			GpuTuneAmdUvDeltaMv = -60,
			GpuTuneAmdPerfWithUv = true
		};
		double num363 = (agentSettings5.GpuTuneTunedMpxs / agentSettings5.GpuTuneBaselineMpxs - 1.0) * 100.0;
		float num364 = agentSettings5.GpuTunePerfPowerW - agentSettings5.GpuTunePowerStockW;
		AgentSettingsProjection.ClearStalePerfMeasurement(agentSettings5);
		string value243 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asW();
		bool got7 = agentSettings5.GpuTunePerfPlPct == 0 && agentSettings5.GpuTuneTunedMpxs == 0.0 && agentSettings5.GpuTunePerfPowerW == 0f && agentSettings5.GpuTunePerfHotC == 0f && agentSettings5.GpuTunePerfFanPct == 0f && agentSettings5.GpuTuneOffsetKhz == 60000 && agentSettings5.GpuTuneAmdUvDeltaMv == -60 && agentSettings5.GpuTuneAmdPerfWithUv && agentSettings5.GpuTuneBaselineMpxs == 100.4000015258789 && agentSettings5.GpuTunePowerStockW == 118f && PerfCapOf(agentSettings5.GpuTunePerfPlPct, level: true, odn: true) == HardwareOptimizationService.AmdPerfPowerCap.Stock;
		handler = new DefaultInterpolatedStringHandler(84, 9);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asw());
		handler.AppendFormatted(agentSettings5.GpuTunePerfPlPct);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asX());
		handler.AppendFormatted(agentSettings5.GpuTuneTunedMpxs);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asx());
		handler.AppendFormatted(agentSettings5.GpuTunePerfPowerW);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asY());
		handler.AppendFormatted(agentSettings5.GpuTunePerfHotC);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asy());
		handler.AppendFormatted(agentSettings5.GpuTunePerfFanPct);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asZ());
		handler.AppendFormatted(agentSettings5.GpuTuneOffsetKhz / 1000);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asz());
		handler.AppendFormatted(agentSettings5.GpuTuneAmdUvDeltaMv);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTA());
		handler.AppendFormatted(agentSettings5.GpuTuneBaselineMpxs);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTa());
		handler.AppendFormatted(agentSettings5.GpuTunePowerStockW);
		F2(value243, got7, want: true, handler.ToStringAndClear());
		bool flag115 = agentSettings5.GpuTuneBaselineMpxs > 0.0 && agentSettings5.GpuTuneTunedMpxs > 0.0;
		double num365 = (flag115 ? ((agentSettings5.GpuTuneTunedMpxs / agentSettings5.GpuTuneBaselineMpxs - 1.0) * 100.0) : 0.0);
		float? num366 = ((agentSettings5.GpuTunePowerStockW > 0f && agentSettings5.GpuTunePerfPowerW > 0f) ? new float?(agentSettings5.GpuTunePerfPowerW - agentSettings5.GpuTunePowerStockW) : null);
		string value244 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTB();
		bool got8 = !flag115 && num365 == 0.0 && !num366.HasValue && num363 > 8.0 && num364 == 43f;
		handler = new DefaultInterpolatedStringHandler(51, 5);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTb());
		handler.AppendFormatted(num363, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTC());
		handler.AppendFormatted(num364);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTc());
		handler.AppendFormatted(flag115);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTD());
		handler.AppendFormatted(num365);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTC());
		handler.AppendFormatted((!num366.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTd() : num366.ToString());
		F2(value244, got8, want: true, handler.ToStringAndClear());
		string tempPath = Path.GetTempPath();
		handler = new DefaultInterpolatedStringHandler(15, 1);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTE());
		handler.AppendFormatted(Environment.ProcessId);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRZ());
		string text199 = Path.Combine(tempPath, handler.ToStringAndClear());
		try
		{
			AmdLeverLedger.PathOverride = text199;
			AmdLeverLedger.Reload();
			AmdLeverLedger.Note(0, 2371);
			AmdLeverLedger.Note(37, 1080);
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTe(), AmdLeverLedger.Noted(0).GetValueOrDefault() == 2371 && AmdLeverLedger.Noted(37).GetValueOrDefault() == 1080, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTF());
			AmdLeverLedger.Reload();
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTf(), AmdLeverLedger.Noted(0).GetValueOrDefault() == 2371, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTG());
			AmdLeverLedger.Forget(0);
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTg(), !AmdLeverLedger.Noted(0).HasValue && AmdLeverLedger.Noted(37).GetValueOrDefault() == 1080, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTH());
		}
		finally
		{
			AmdLeverLedger.PathOverride = null;
			AmdLeverLedger.Reload();
			try
			{
				File.Delete(text199);
			}
			catch
			{
			}
		}
		string tempPath2 = Path.GetTempPath();
		handler = new DefaultInterpolatedStringHandler(16, 1);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTh());
		handler.AppendFormatted(Environment.ProcessId);
		string text200 = Path.Combine(tempPath2, handler.ToStringAndClear());
		string text201 = Path.Combine(text200, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTI());
		try
		{
			if (Directory.Exists(text200))
			{
				Directory.Delete(text200, recursive: true);
			}
			Directory.CreateDirectory(text200);
			byte[] array25 = new byte[4096];
			File.WriteAllBytes(text201, array25);
			AmdLeverLedger.PathOverride = text201;
			AmdLeverLedger.Reload();
			AmdLeverLedger.Note(0, 2371);
			string[] array26 = DurableFile.SetAsideCopies(text201);
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTi(), array26.Length == 1 && File.ReadAllBytes(array26[0]).SequenceEqual(array25) && File.ReadAllText(text201) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTJ(), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTj());
			string text202 = Path.Combine(text200, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTI());
			Directory.CreateDirectory(Path.GetDirectoryName(text202));
			File.WriteAllText(text202, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTk());
			AmdLeverLedger.PathOverride = text202;
			AmdLeverLedger.Reload();
			int? num367 = AmdLeverLedger.Noted(0);
			string text203 = Path.Combine(text200, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTI());
			Directory.CreateDirectory(Path.GetDirectoryName(text203));
			File.WriteAllText(text203, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTl());
			AmdLeverLedger.PathOverride = text203;
			AmdLeverLedger.Reload();
			AmdLeverLedger.Noted(0);
			int num368 = DurableFile.SetAsideCopies(text202).Length;
			int num369 = DurableFile.SetAsideCopies(text203).Length;
			string value245 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTM();
			bool got9 = !num367.HasValue && num368 == 0 && File.ReadAllText(text202) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTk() && num369 == 1;
			handler = new DefaultInterpolatedStringHandler(80, 2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTm());
			handler.AppendFormatted(num368);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTN());
			handler.AppendFormatted(num369);
			F2(value245, got9, want: true, handler.ToStringAndClear());
			AmdLeverLedger.PathOverride = text201;
			AmdLeverLedger.Reload();
			string text204 = (AmdLeverLedger.PathOverride = Path.Combine(Path.Combine(text200, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTn()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTI()));
			AmdLeverLedger.Reload();
			AmdLeverLedger.Note(0, 2371);
			AmdLeverLedger.Reload();
			int num370;
			if (File.Exists(text204) && File.ReadAllText(text204) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTJ() && AmdLeverLedger.Noted(0).GetValueOrDefault() == 2371)
			{
				string text205 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd();
				k = Environment.ProcessId;
				num370 = ((!File.Exists(text204 + text205 + k + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU())) ? 1 : 0);
			}
			else
			{
				num370 = 0;
			}
			bool flag116 = (byte)num370 != 0;
			bool flag117 = false;
			try
			{
				File.WriteAllText(Path.Combine(text200, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTI()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTJ());
			}
			catch (DirectoryNotFoundException)
			{
				flag117 = true;
			}
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTo(), flag116 && flag117, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTP());
			AmdLeverLedger.PathOverride = text201;
			AmdLeverLedger.Reload();
			string text206 = Path.Combine(text200, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTp());
			for (int num371 = 0; num371 < 5; num371++)
			{
				File.WriteAllText(text206, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua() + num371);
				DurableFile.SetAside(text206, new DateTime(2026, 9, 15, 10, 0, num371, DateTimeKind.Utc));
			}
			string[] array27 = DurableFile.SetAsideCopies(text206);
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTQ(), array27.Length == 3 && File.ReadAllText(array27[0]) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MU() && File.ReadAllText(array27[2]) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER(), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTq());
		}
		finally
		{
			AmdLeverLedger.PathOverride = null;
			AmdLeverLedger.Reload();
			try
			{
				Directory.Delete(text200, recursive: true);
			}
			catch
			{
			}
		}
		D4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTR(), VramDebt.Judge(null, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTr(), 2050, 15, out k), VramDebtVerdict.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTs());
		F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTT(), got: true, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTt());
		D4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTU(), VramDebt.Judge(2702, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTr(), 2702, 15, out k), VramDebtVerdict.Owed, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTu());
		D4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTV(), VramDebt.Judge(2702, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTr(), 2708, 15, out k), VramDebtVerdict.Owed, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTv());
		D4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTW(), VramDebt.Judge(2702, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTr(), 2050, 15, out k), VramDebtVerdict.Settled, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTw());
		D4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTX(), VramDebt.Judge(2702, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTr(), null, 15, out k), VramDebtVerdict.Unreadable, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTx());
		D4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTY(), VramDebt.Judge(2702, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTr(), 2702, 15, out k), VramDebtVerdict.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTy());
		D4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTZ(), VramDebt.Judge(2702, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atA(), 2702, 15, out k), VramDebtVerdict.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ata());
		D4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atB(), VramDebt.Judge(2702, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTr(), 2702, 15, out k), VramDebtVerdict.Owed, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atb());
		D4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atC(), VramDebt.Judge(null, 2138, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTr(), 2138, 15, out k), VramDebtVerdict.Owed, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atc());
		int owedRaw;
		VramDebtVerdict vramDebtVerdict2 = VramDebt.Judge(2702, 2138, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTr(), 2702, 15, out owedRaw);
		D4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atD(), vramDebtVerdict2, VramDebtVerdict.Owed, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atd());
		F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atE(), owedRaw == 2702, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ate());
		D4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atF(), VramDebt.Judge(200000, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atA(), 200000, 2000, out k), VramDebtVerdict.Owed, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atf());
		D4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atG(), VramDebt.Judge(null, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atA(), 500000, 2000, out k), VramDebtVerdict.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atg());
		S5(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atH(), GpuTuneService.PickStockMemKhz(14001000, 405f), 14001000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atI());
		S5(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ati(), GpuTuneService.PickStockMemKhz(null, 405f), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atj());
		S5(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atK(), GpuTuneService.PickStockMemKhz(null, 14001f), 14001000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atL());
		S5(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atl(), GpuTuneService.PickStockMemKhz(null, null), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atm());
		S5(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atN(), GpuTuneService.PickStockMemKhz(2000000, 300f), 2000000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atn());
		F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atO(), GpuTuneService.ProbeReadbackAccepted(0, 15000, 15000), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ato());
		F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atP(), GpuTuneService.ProbeReadbackAccepted(0, 15000, 13000), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atp());
		F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atQ(), GpuTuneService.ProbeReadbackAccepted(0, 15000, 0), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atq());
		F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atR(), GpuTuneService.ProbeReadbackAccepted(0, 50000, 48000), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atr());
		F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atS(), GpuTuneService.ProbeReadbackAccepted(0, 50000, 0), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ats());
		F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atT(), GpuTuneService.ProbeReadbackAccepted(15000, 0, 1000), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.att());
		F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atU(), GpuTuneService.ProbeReadbackAccepted(0, 0, 0), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atu());
		MarginT146Rows();
		string value246;
		if (mFails2 != 0)
		{
			handler = new DefaultInterpolatedStringHandler(28, 1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atV());
			handler.AppendFormatted(mFails2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value246 = handler.ToStringAndClear();
		}
		else
		{
			value246 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atv();
		}
		Console.WriteLine(value246);
		Environment.Exit((mFails2 != 0) ? 1 : 0);
		return;
		IL_21b15:
		handler = new DefaultInterpolatedStringHandler(164, 7);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSs());
		GpuTuneService.AmdPreflightPlan amdPreflightPlan3;
		handler.AppendFormatted(PfVerdict(amdPreflightPlan3, 9));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aST());
		int num372;
		handler.AppendFormatted(num372);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSt());
		GpuTuneService.AmdPreflightPlan amdPreflightPlan4;
		handler.AppendFormatted(PfVerdict(amdPreflightPlan4, 9));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSU());
		int num373;
		handler.AppendFormatted(num373);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TK());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSu());
		GpuTuneService.AmdPreflightPlan amdPreflightPlan5;
		handler.AppendFormatted(PfVerdict(amdPreflightPlan5, 9));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSV());
		int num374;
		handler.AppendFormatted(num374);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSv());
		GpuTuneService.AmdPreflightPlan amdPreflightPlan6;
		handler.AppendFormatted(PfVerdict(amdPreflightPlan6, 9));
		string value247;
		int num375;
		F2(value247, (byte)num375 != 0, want: true, handler.ToStringAndClear());
		bool num376 = GpuTuneService.MemRunFlag(inProgressLatched: true, memFlag: false);
		(bool, bool) tuple151 = GpuTuneService.MemRunExitFlags(coreLatchedBeforeRun: true, memLatchedBeforeRun: false);
		AgentSettings pfSettings = new AgentSettings
		{
			GpuTuneInProgress = tuple151.Item1,
			GpuTuneInProgressMem = tuple151.Item2
		};
		Dictionary<int, int> pfCard;
		Dictionary<int, int> pfLedger;
		IReadOnlyCollection<string> pfArmed;
		bool pfPowUnread;
		List<GpuTuneService.AmdPreflightJudged> pfJudged;
		PfCard(1366, 2000, -50);
		pfLedger[9] = -50;
		GpuTuneService.AmdPreflightPlan amdPreflightPlan7 = PfPress();
		int num377 = pfCard[9];
		pfSettings = new AgentSettings
		{
			GpuTuneInProgress = false,
			GpuTuneInProgressMem = false
		};
		PfCard(1366, 2000, -50);
		pfLedger[9] = -50;
		GpuTuneService.AmdPreflightPlan amdPreflightPlan8 = PfPress();
		int num378 = pfCard[9];
		pfSettings = new AgentSettings();
		string value248 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSW();
		int num379;
		GpuTuneService.AmdPreflightJudged? block;
		if (!num376)
		{
			(bool, bool) tuple152 = tuple151;
			if (tuple152.Item1 && !tuple152.Item2 && PfVerdict(amdPreflightPlan7, 9) == GpuTuneService.LeverOwnership.Ours && !amdPreflightPlan7.Block.HasValue && num377 == 0 && PfVerdict(amdPreflightPlan8, 9) == GpuTuneService.LeverOwnership.Foreign)
			{
				block = amdPreflightPlan8.Block;
				if (block.HasValue)
				{
					GpuTuneService.AmdPreflightJudged valueOrDefault12 = block.GetValueOrDefault();
					if (valueOrDefault12.Id == 9 && valueOrDefault12.Cur == -50)
					{
						num379 = ((num378 == -50) ? 1 : 0);
						goto IL_24757;
					}
				}
			}
		}
		num379 = 0;
		goto IL_24757;
		IL_25f2e:
		string value249;
		int num380;
		S4(value249, (byte)num380 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGw());
		string value250 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGX();
		tuple115 = FanScanRules.ProbePair(67.0, 77.0, 86);
		int num381;
		if (tuple115.HasValue)
		{
			(int, int) valueOrDefault13 = tuple115.GetValueOrDefault();
			if (valueOrDefault13.Item1 == 49 && valueOrDefault13.Item2 == 100)
			{
				tuple115 = FanScanRules.ProbePair(68.0, 56.0, 86);
				if (tuple115.HasValue)
				{
					valueOrDefault13 = tuple115.GetValueOrDefault();
					if (valueOrDefault13.Item1 == 30)
					{
						num381 = ((valueOrDefault13.Item2 == 90) ? 1 : 0);
						goto IL_20b34;
					}
				}
				num381 = 0;
				goto IL_20b34;
			}
		}
		num381 = 0;
		goto IL_20b34;
		IL_23c97:
		string value251;
		int num382;
		S4(value251, (byte)num382 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agm());
		FanProbePinSelftest.Rows(S4);
		List<(long AtMs, double? Pct, double? Rpm)> list73 = Tr(delegate(long t)
		{
			(int, int) tuple194 = ((t < 3000) ? (40, 900) : (0, 0));
			return ((double? Pct, double? Rpm))(Pct: tuple194.Item1, Rpm: tuple194.Item2);
		});
		long num383 = FirstStall(list73, pctFallback: true);
		List<(long, double)> list74 = list73.Select(((long AtMs, double? Pct, double? Rpm) x) => (AtMs: x.AtMs, x.Pct.GetValueOrDefault())).ToList();
		long num384 = -1L;
		for (int num385 = 1; num385 <= list74.Count; num385++)
		{
			if (GpuFanCurveService.ProbeFanHeld(30, list74.Take(num385).ToList()) == false)
			{
				num384 = list74[num385 - 1].Item1;
				break;
			}
		}
		List<(long, double?, double?)> list75 = Tr((long _) => ((double? Pct, double? Rpm))(Pct: 30.0, Rpm: 700.0));
		string value252 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agN();
		bool ok2 = num383 > 0 && num383 <= 9200 && FirstStall(list75, pctFallback: true) < 0;
		handler = new DefaultInterpolatedStringHandler(113, 3);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agn());
		handler.AppendFormatted((double)num383 / 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agO());
		handler.AppendFormatted((double)num384 / 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ago());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agP());
		handler.AppendFormatted(190);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agp());
		S4(value252, ok2, handler.ToStringAndClear());
		S4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agQ(), FirstStall(Tr((long _) => ((double? Pct, double? Rpm))(Pct: 30.0, Rpm: 0.0)), pctFallback: true) > 0 && FirstStall(Tr((long _) => ((double? Pct, double? Rpm))(Pct: 30.0, Rpm: 0.0)), pctFallback: false) > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agq());
		S4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agR(), FirstStall(Tr((long _) => ((double? Pct, double? Rpm))(Pct: 0.0, Rpm: 1248.0)), pctFallback: true) < 0 && FirstStall(Tr((long _) => ((double? Pct, double? Rpm))(Pct: 0.0, Rpm: 1248.0)), pctFallback: false) < 0 && FirstStall(Tr((long _) => ((double? Pct, double? Rpm))(Pct: 0.0, Rpm: null)), pctFallback: true) > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agr());
		string value253 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agS();
		bool ok3 = FirstStall(Tr((long _) => ((double? Pct, double? Rpm))(Pct: 22.0, Rpm: null)), pctFallback: true) < 0 && FirstStall(Tr((long _) => ((double? Pct, double? Rpm))(Pct: 4.0, Rpm: null)), pctFallback: true) > 0;
		handler = new DefaultInterpolatedStringHandler(115, 2);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ags());
		handler.AppendFormatted(5);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agT());
		handler.AppendFormatted(10);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agt());
		S4(value253, ok3, handler.ToStringAndClear());
		string value254 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agU();
		bool ok4 = FirstStall(Tr(delegate(long t)
		{
			(int, int) tuple193 = ((t >= 5000 && t < 8000) ? (0, 0) : (30, 700));
			return ((double? Pct, double? Rpm))(Pct: tuple193.Item1, Rpm: tuple193.Item2);
		}), pctFallback: true) < 0 && FirstStall(Tr(delegate(long t)
		{
			(int, int) tuple192 = ((t >= 5000 && t < 10500) ? (0, 0) : (30, 700));
			return ((double? Pct, double? Rpm))(Pct: tuple192.Item1, Rpm: tuple192.Item2);
		}), pctFallback: true) > 0;
		handler = new DefaultInterpolatedStringHandler(100, 1);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agu());
		handler.AppendFormatted(4);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agV());
		S4(value254, ok4, handler.ToStringAndClear());
		string value255 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agv();
		bool ok5 = FirstStall(Tr(delegate(long t)
		{
			(int, int) tuple191 = ((t < 4500) ? (0, 0) : (30, 700));
			return ((double? Pct, double? Rpm))(Pct: tuple191.Item1, Rpm: tuple191.Item2);
		}), pctFallback: true) < 0 && FirstStall(Tr(delegate(long t)
		{
			(int, int) tuple190 = ((t < 7800) ? (0, 0) : (30, 700));
			return ((double? Pct, double? Rpm))(Pct: tuple190.Item1, Rpm: tuple190.Item2);
		}), pctFallback: true) > 0;
		string text207 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agW();
		handler = new DefaultInterpolatedStringHandler(61, 2);
		handler.AppendFormatted(3);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agw());
		handler.AppendFormatted(4);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agX());
		S4(value255, ok5, text207 + handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agx());
		S4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agY(), !FanScanRules.ProbeFanStalled(Tr((long _) => ((double? Pct, double? Rpm))(Pct: null, Rpm: null)), pctFallback: true).HasValue && !FanScanRules.ProbeFanStalled(Tr((long _) => ((double? Pct, double? Rpm))(Pct: 0.0, Rpm: null)), pctFallback: false).HasValue && FanScanRules.ProbeFanStalled(Tr((long t) => ((double? Pct, double? Rpm))((t < 20000) ? (Pct: 0.0, Rpm: 0.0) : (Pct: (double?)null, Rpm: (double?)null))), pctFallback: true).GetValueOrDefault() && FanScanRules.ProbeFanStalled(Tr((long t) => ((double? Pct, double? Rpm))((t >= 5000 && t < 7000) ? (Pct: 0.0, Rpm: 0.0) : (Pct: (double?)null, Rpm: (double?)null))), pctFallback: true) == false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agy());
		List<(long, double?, double?)> samples = new List<(long, double?, double?)>
		{
			(5000L, 0.0, 0.0),
			(6100L, 0.0, 0.0),
			(30000L, null, null),
			(31000L, 0.0, 0.0)
		};
		List<(long, double?, double?)> samples2 = new List<(long, double?, double?)>
		{
			(5000L, 0.0, 0.0),
			(6100L, 0.0, 0.0),
			(31000L, 0.0, 0.0)
		};
		S4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agZ(), FanScanRules.ProbeFanStalled(samples, pctFallback: true) == false && FanScanRules.ProbeFanStalled(samples2, pctFallback: true).GetValueOrDefault(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agz());
		List<(int, int)> list76 = new List<(int, int)>();
		(int, int) tuple153 = (30, 90);
		for (int num386 = 0; num386 < 10; num386++)
		{
			tuple149 = FanScanRules.StallStepUp(tuple153.Item1, tuple153.Item2, 67.0, num386);
			if (!tuple149.HasValue)
			{
				break;
			}
			(int, int) valueOrDefault14 = tuple149.GetValueOrDefault();
			list76.Add(valueOrDefault14);
			tuple153 = valueOrDefault14;
		}
		S4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHA(), list76.SequenceEqual(new(int, int)[3]
		{
			(40, 90),
			(50, 90),
			(60, 90)
		}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHa() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx(), list76.Select(delegate((int, int) x)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler69 = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler69.AppendFormatted(x.Item1);
			defaultInterpolatedStringHandler69.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler69.AppendFormatted(x.Item2);
			return defaultInterpolatedStringHandler69.ToStringAndClear();
		})) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHB());
		value233 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHb();
		tuple149 = FanScanRules.StallStepUp(30, 90, 35.0, 0);
		flag59 = tuple149.HasValue;
		if (flag59)
		{
			if (flag59)
			{
				(int, int) valueOrDefault15 = tuple149.GetValueOrDefault();
				if (valueOrDefault15.Item1 != 35 || valueOrDefault15.Item2 != 90)
				{
					goto IL_23c8f;
				}
			}
			num358 = ((!FanScanRules.StallStepUp(35, 90, 35.0, 1).HasValue) ? 1 : 0);
			goto IL_1dc8c;
		}
		goto IL_23c8f;
		IL_20eb0:
		int num387 = 0;
		goto IL_21d7e;
		IL_259c2:
		S4(value236, (byte)num361 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aga());
		int num388 = 0;
		int num389 = 0;
		int num390 = 0;
		int num391 = 0;
		for (double num392 = 40.0; num392 <= 78.0; num392 += 0.1)
		{
			for (int num393 = 70; num393 <= 100; num393++)
			{
				if (86.0 - num392 < 8.0)
				{
					continue;
				}
				num388++;
				int num394 = 84;
				double oL = num392;
				int oF = num393;
				tuple115 = FanScanRules.ProbePair(num392, num393, 86);
				if (tuple115.HasValue)
				{
					(int, int) valueOrDefault16 = tuple115.GetValueOrDefault();
					(int, int) tuple154 = valueOrDefault16;
					if (tuple154.Item1 != 30 || tuple154.Item2 != 90)
					{
						num389++;
					}
					if (OwnEq(valueOrDefault16.Item1) > (double)num394 + 1E-06)
					{
						num391++;
					}
					else if (valueOrDefault16.Item1 > 30 && OwnEq(valueOrDefault16.Item1 - 1) <= (double)num394 - 1E-06)
					{
						num391++;
					}
					else if (valueOrDefault16.Item2 - valueOrDefault16.Item1 < 25)
					{
						num391++;
					}
				}
				else
				{
					num390++;
				}
				double OwnEq(int pct)
				{
					return oL + 0.6 * (double)(oF - pct);
				}
			}
		}
		string value256 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agB();
		bool ok6 = num391 == 0 && num389 > 1000 && num388 - num389 - num390 > 1000;
		handler = new DefaultInterpolatedStringHandler(61, 5);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agb());
		handler.AppendFormatted(num388);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agC());
		handler.AppendFormatted(num389);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agc());
		handler.AppendFormatted(num388 - num389 - num390);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agD());
		handler.AppendFormatted(num390);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agd());
		handler.AppendFormatted(num391);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGt());
		S4(value256, ok6, handler.ToStringAndClear());
		S4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agE(), !FanScanRules.ProbePair(80.0, 99.0, 86).HasValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.age());
		S4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agF(), !FanScanRules.ProbePair(84.0, 94.0, 86).HasValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agf());
		string value257 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agG();
		tuple115 = FanScanRules.ProbePair(71.1, 98.0, 92, 23.0);
		int num395;
		if (tuple115.HasValue)
		{
			(int, int) valueOrDefault17 = tuple115.GetValueOrDefault();
			if (valueOrDefault17.Item1 == 67 && valueOrDefault17.Item2 == 100)
			{
				tuple115 = FanScanRules.ProbePair(69.9, 98.0, 92, 31.0);
				if (tuple115.HasValue)
				{
					valueOrDefault17 = tuple115.GetValueOrDefault();
					if (valueOrDefault17.Item1 == 65 && valueOrDefault17.Item2 == 100)
					{
						tuple115 = FanScanRules.ProbePair(60.0, 99.0, 86);
						if (tuple115.HasValue)
						{
							valueOrDefault17 = tuple115.GetValueOrDefault();
							if (valueOrDefault17.Item1 == 59 && valueOrDefault17.Item2 == 100)
							{
								num395 = ((!FanScanRules.ProbePair(80.0, 99.0, 86).HasValue) ? 1 : 0);
								goto IL_233bf;
							}
						}
					}
				}
			}
		}
		num395 = 0;
		goto IL_233bf;
		IL_232bc:
		string value258;
		int num396;
		S4(value258, (byte)num396 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGu());
		string value259 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGV();
		tuple115 = FanScanRules.ProbePair(68.0, 78.0, 86);
		int num397;
		if (tuple115.HasValue)
		{
			(int, int) valueOrDefault18 = tuple115.GetValueOrDefault();
			if (valueOrDefault18.Item1 == 52 && valueOrDefault18.Item2 == 100)
			{
				tuple115 = FanScanRules.ProbePair(68.0, 56.0, 86);
				if (tuple115.HasValue)
				{
					valueOrDefault18 = tuple115.GetValueOrDefault();
					if (valueOrDefault18.Item1 == 30)
					{
						num397 = ((valueOrDefault18.Item2 == 90) ? 1 : 0);
						goto IL_24e36;
					}
				}
				num397 = 0;
				goto IL_24e36;
			}
		}
		num397 = 0;
		goto IL_24e36;
		IL_1df4a:
		handler = new DefaultInterpolatedStringHandler(76, 5);
		GpuTuneService.AmdPreflightPlan amdPreflightPlan9;
		handler.AppendFormatted(PfIds(amdPreflightPlan9));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arw());
		(GpuTuneService.LeverOwnership, bool, bool)[] array28;
		handler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), array28));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arX());
		GpuTuneService.AmdPreflightReset amdPreflightReset;
		handler.AppendFormatted(amdPreflightReset);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arl());
		handler.AppendFormatted(pfCard[0]);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arM());
		handler.AppendFormatted(pfCard[9]);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arx());
		string value260;
		int num398;
		F2(value260, (byte)num398 != 0, want: true, handler.ToStringAndClear());
		PfCard(1435, 2000, -50);
		GpuTuneService.AmdPreflightPlan amdPreflightPlan10 = PfPress();
		string value261 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arY();
		block = amdPreflightPlan10.Block;
		int num399;
		if (block.HasValue)
		{
			GpuTuneService.AmdPreflightJudged valueOrDefault19 = block.GetValueOrDefault();
			if (valueOrDefault19.Id == 9 && valueOrDefault19.Cur == -50 && amdPreflightPlan10.Ours.Count == 0 && pfCard[0] == 1435)
			{
				num399 = ((pfCard[9] == -50) ? 1 : 0);
				goto IL_24f49;
			}
		}
		num399 = 0;
		goto IL_24f49;
		IL_214e8:
		handler = new DefaultInterpolatedStringHandler(24, 3);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arr());
		GpuTuneService.AmdPreflightPlan amdPreflightPlan11;
		handler.AppendFormatted(PfIds(amdPreflightPlan11));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arS());
		GpuTuneService.AmdPreflightPlan amdPreflightPlan12;
		handler.AppendFormatted(PfIds(amdPreflightPlan12));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ars());
		GpuTuneService.AmdPreflightPlan amdPreflightPlan13;
		handler.AppendFormatted(PfIds(amdPreflightPlan13));
		string value262;
		int num400;
		F2(value262, (byte)num400 != 0, want: true, handler.ToStringAndClear());
		pfSettings = new AgentSettings
		{
			GpuTuneOffsetKhz = 69000
		};
		PfCard(1435, 2000, -20);
		GpuTuneService.AmdPreflightPlan amdPreflightPlan14 = PfPress(memRun: true);
		GpuTuneService.AmdPreflightReset amdPreflightReset2 = GpuTuneService.AmdPreflightResetScope(new int[1], memRun: true, odnPowerUnknown: false);
		GpuTuneService.AmdPreflightReset amdPreflightReset3 = GpuTuneService.AmdPreflightResetScope(new int[1], memRun: false, odnPowerUnknown: false);
		GpuTuneService.AmdPreflightReset amdPreflightReset4 = GpuTuneService.AmdPreflightResetScope(new int[2] { 0, 9 }, memRun: true, odnPowerUnknown: false);
		GpuTuneService.AmdPreflightReset amdPreflightReset5 = GpuTuneService.AmdPreflightResetScope(new int[1] { 8 }, memRun: true, odnPowerUnknown: false);
		string value263 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arT();
		bool got10 = !amdPreflightPlan14.Block.HasValue && amdPreflightPlan14.Ours.Count == 1 && amdPreflightPlan14.Ours[0].Lever.Id == 0 && pfCard[0] == 1366 && pfCard[9] == -20 && amdPreflightReset2 == GpuTuneService.AmdPreflightReset.TuneWithoutPower && amdPreflightReset3 == GpuTuneService.AmdPreflightReset.Tune && amdPreflightReset4 == GpuTuneService.AmdPreflightReset.Tune && amdPreflightReset5 == GpuTuneService.AmdPreflightReset.VramClockOnly;
		handler = new DefaultInterpolatedStringHandler(52, 7);
		handler.AppendFormatted(PfIds(amdPreflightPlan14));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.art());
		handler.AppendFormatted(pfCard[0]);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arM());
		handler.AppendFormatted(pfCard[9]);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arU());
		handler.AppendFormatted(amdPreflightReset2);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aru());
		handler.AppendFormatted(amdPreflightReset3);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arV());
		handler.AppendFormatted(amdPreflightReset4);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arv());
		handler.AppendFormatted(amdPreflightReset5);
		F2(value263, got10, want: true, handler.ToStringAndClear());
		pfSettings = new AgentSettings();
		pfSettings = new AgentSettings
		{
			GpuTuneOffsetKhz = 69000
		};
		PfCard(1435, 2000, -50);
		pfPowUnread = true;
		amdPreflightPlan9 = PfPress();
		array28 = pfJudged.Where(delegate(GpuTuneService.AmdPreflightJudged j)
		{
			GpuTuneService.AmdPreflightJudged amdPreflightJudged2 = j;
			return amdPreflightJudged2.Id == 9;
		}).Select(delegate(GpuTuneService.AmdPreflightJudged j)
		{
			GpuTuneService.AmdPreflightJudged amdPreflightJudged = j;
			GpuTuneService.LeverOwnership verdict6 = amdPreflightJudged.Verdict;
			amdPreflightJudged = j;
			bool blocks = amdPreflightJudged.Blocks;
			amdPreflightJudged = j;
			return (Verdict: verdict6, Blocks: blocks, ResetIfOurs: amdPreflightJudged.ResetIfOurs);
		}).ToArray();
		amdPreflightReset = GpuTuneService.AmdPreflightResetScope(new int[1], memRun: false, GpuTuneService.AmdOdnPowerUnknown(pfJudged));
		value260 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arW();
		if (!amdPreflightPlan9.Block.HasValue && amdPreflightPlan9.Ours.Count == 1 && amdPreflightPlan9.Ours[0].Lever.Id == 0 && array28.Length == 1)
		{
			(GpuTuneService.LeverOwnership, bool, bool) tuple155 = array28[0];
			if (tuple155.Item1 == GpuTuneService.LeverOwnership.Unknown && !tuple155.Item2 && !tuple155.Item3 && amdPreflightReset == GpuTuneService.AmdPreflightReset.TuneWithoutPower && pfCard[0] == 1366)
			{
				num398 = ((pfCard[9] == -50) ? 1 : 0);
				goto IL_1df4a;
			}
		}
		num398 = 0;
		goto IL_1df4a;
		IL_1f4bb:
		handler = new DefaultInterpolatedStringHandler(0, 1);
		handler.AppendFormatted(list63?.Count);
		G(value148, (byte)num299 != 0, want: true, handler.ToStringAndClear());
		string value264 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIo();
		int num401;
		if (list63 != null)
		{
			(int, int) tuple156 = list63[1];
			if (tuple156.Item1 == 19 && tuple156.Item2 == 30)
			{
				tuple156 = list63[2];
				num401 = ((tuple156.Item1 == 20 && tuple156.Item2 == 15) ? 1 : 0);
				goto IL_1f389;
			}
		}
		num401 = 0;
		goto IL_1f389;
		IL_24e36:
		S4(value259, (byte)num397 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGv());
		value249 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGW();
		tuple115 = FanScanRules.ProbePair(67.7, 77.0, 86);
		if (tuple115.HasValue)
		{
			(int, int) valueOrDefault20 = tuple115.GetValueOrDefault();
			if (valueOrDefault20.Item1 == 50 && valueOrDefault20.Item2 == 100)
			{
				tuple115 = FanScanRules.ProbePair(68.0, 56.0, 86);
				if (tuple115.HasValue)
				{
					valueOrDefault20 = tuple115.GetValueOrDefault();
					if (valueOrDefault20.Item1 == 30)
					{
						num380 = ((valueOrDefault20.Item2 == 90) ? 1 : 0);
						goto IL_25f2e;
					}
				}
				num380 = 0;
				goto IL_25f2e;
			}
		}
		num380 = 0;
		goto IL_25f2e;
		IL_211ef:
		string value265;
		int num402;
		S4(value265, (byte)num402 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agh());
		int num403 = 0;
		int num404 = 0;
		for (double num405 = 40.0; num405 <= 78.0; num405 += 0.5)
		{
			for (int num406 = 70; num406 < 95; num406++)
			{
				double[] array8 = new double[3] { 1.0, 5.0, 12.0 };
				foreach (double value266 in array8)
				{
					num404++;
					tuple115 = FanScanRules.ProbePair(num405, num406, 86, value266);
					tuple149 = FanScanRules.ProbePair(num405, num406, 86);
					flag59 = tuple115.HasValue;
					if (flag59 != tuple149.HasValue)
					{
						continue;
					}
					if (flag59)
					{
						(int, int) valueOrDefault21 = tuple115.GetValueOrDefault();
						(int, int) valueOrDefault22 = tuple149.GetValueOrDefault();
						if (valueOrDefault21.Item1 != valueOrDefault22.Item1 || valueOrDefault21.Item2 != valueOrDefault22.Item2)
						{
							continue;
						}
					}
					num403++;
				}
			}
		}
		string value267 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agI();
		bool ok7 = num403 == num404 && num404 > 5000;
		handler = new DefaultInterpolatedStringHandler(94, 2);
		handler.AppendFormatted(num403);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aez());
		handler.AppendFormatted(num404);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agi());
		S4(value267, ok7, handler.ToStringAndClear());
		string value268 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agJ();
		int num407;
		if (!FanScanRules.ProbePair(58.6, 100.0, 92, 10.0).HasValue && !FanScanRules.ProbePair(68.9, 100.0, 92, 11.0).HasValue)
		{
			tuple149 = FanScanRules.ProbePair(58.6, 100.0, 92);
			if (tuple149.HasValue)
			{
				(int, int) valueOrDefault23 = tuple149.GetValueOrDefault();
				if (valueOrDefault23.Item1 == 48)
				{
					num407 = ((valueOrDefault23.Item2 == 100) ? 1 : 0);
					goto IL_23153;
				}
			}
			num407 = 0;
		}
		else
		{
			num407 = 0;
		}
		goto IL_23153;
		IL_21d7e:
		handler = new DefaultInterpolatedStringHandler(50, 1);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHF());
		handler.AppendFormatted(25);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHf());
		string value269;
		S4(value269, (byte)num387 != 0, handler.ToStringAndClear());
		int num408 = 0;
		int num409 = 0;
		for (double num410 = 40.0; num410 <= 84.0; num410 += 2.0)
		{
			for (double num411 = 20.0; num411 <= 100.0; num411 += 3.0)
			{
				tuple149 = FanScanRules.ProbePair(num410, num411, 86);
				if (!tuple149.HasValue)
				{
					continue;
				}
				(int, int) tuple157 = tuple149.GetValueOrDefault();
				int num412 = 0;
				while (true)
				{
					tuple149 = FanScanRules.StallStepUp(tuple157.Item1, tuple157.Item2, num411, num412);
					if (!tuple149.HasValue)
					{
						break;
					}
					(int, int) valueOrDefault24 = tuple149.GetValueOrDefault();
					num409++;
					if (valueOrDefault24.Item1 <= tuple157.Item1 || valueOrDefault24.Item2 - valueOrDefault24.Item1 < 25 || valueOrDefault24.Item2 > 100 || (double)valueOrDefault24.Item1 > Math.Ceiling(num411))
					{
						num408++;
					}
					tuple157 = valueOrDefault24;
					num412++;
					if (num412 > 3)
					{
						num408++;
						break;
					}
				}
			}
		}
		string value270 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHG();
		bool ok8 = num408 == 0 && num409 > 100;
		handler = new DefaultInterpolatedStringHandler(130, 4);
		handler.AppendFormatted(num409);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHg());
		handler.AppendFormatted(25);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHH());
		handler.AppendFormatted(3);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHh());
		handler.AppendFormatted(num408);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHI());
		S4(value270, ok8, handler.ToStringAndClear());
		(int ProbeMs, int SettleCapMs) probeTimingMs = GpuFanCurveService.ProbeTimingMs;
		int item82 = probeTimingMs.ProbeMs;
		int item83 = probeTimingMs.SettleCapMs;
		(int AutoMs, double KickSec, int KickPct) probeRetryTiming = GpuFanCurveService.ProbeRetryTiming;
		int item84 = probeRetryTiming.AutoMs;
		double item85 = probeRetryTiming.KickSec;
		double num413 = FanScanRules.WorstScanSeconds(GpuFanCurveService.RampAndPowerSecForTest, item84, item82, item83, item85, NetworkHelperClient.WorstCallSec);
		string value271 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHi();
		bool ok9 = num413 <= (double)GpuFanCurveService.BurnSecondsForTest && num413 > 260.0;
		handler = new DefaultInterpolatedStringHandler(67, 4);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHJ());
		handler.AppendFormatted(num413, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHj());
		handler.AppendFormatted(3);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHK());
		handler.AppendFormatted(NetworkHelperClient.WorstCallSec, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHk());
		handler.AppendFormatted(GpuFanCurveService.BurnSecondsForTest);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHL());
		S4(value271, ok9, handler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHl());
		long num414 = (long)(item85 * 1000.0) + item83 + 1000;
		long num415 = (long)(item85 * 1000.0) + 2L * (long)item83 + 1000;
		string value272 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHM();
		bool ok10 = num414 < 45000 && num415 >= 45000;
		handler = new DefaultInterpolatedStringHandler(109, 5);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHm());
		handler.AppendFormatted(item85, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHN());
		handler.AppendFormatted(item83 / 1000);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHn());
		handler.AppendFormatted((double)num414 / 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHO());
		handler.AppendFormatted(45);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHo());
		handler.AppendFormatted((double)num415 / 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHP());
		S4(value272, ok10, handler.ToStringAndClear());
		S4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHp(), Nx(40, 49, 0, spun: true) == 40 && Nx(40, 35, 0, spun: true) == 35 && Nx(40, 30, 0, spun: true) == 0 && Nx(40, 30, 0, spun: false) == 40 && Nx(40, 35, 0, spun: false) == 40 && Nx(0, 57, 0, spun: true) == 0 && Nx(0, 30, 0, spun: false) == 0 && Nx(0, 40, 1, spun: false) == 40 && Nx(50, 40, 2, spun: true) == 40 && Nx(60, 40, 1, spun: false) == 60 && Nx(60, 40, 1, spun: true) == 40, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHQ());
		S4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHq(), GpuFanCurveService.CardNameOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHR()) == GpuFanCurveService.CardNameOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHr()) && GpuFanCurveService.CardNameOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHS()) != GpuFanCurveService.CardNameOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHs()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHT());
		int num416 = 0;
		int num417 = 0;
		int num418 = 0;
		int num419 = 0;
		(double, double, double, double)[] array29 = new(double, double, double, double)[4]
		{
			(35.0, 40.0, 62.0, -0.2),
			(40.0, 44.0, 72.0, -0.3),
			(48.0, 55.0, 80.0, -0.12),
			(30.0, 33.0, 58.0, -0.45)
		};
		array5 = new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu()
		};
		array6 = array5;
		foreach (string profile in array6)
		{
			(double, double, double, double)[] array30 = array29;
			for (int num420 = 0; num420 < array30.Length; num420++)
			{
				(double, double, double, double) tuple158 = array30[num420];
				double item86 = tuple158.Item1;
				double item87 = tuple158.Item2;
				double item88 = tuple158.Item3;
				double item89 = tuple158.Item4;
				GpuFanCurveService.FanZones fanZones7 = GpuFanCurveService.BuildZones(GpuFanCurveService.Spec(profile), GpuFanCurveService.ScanAnchorsForTest(item86, item87, item88, item89));
				for (int num421 = 0; num421 <= 100; num421 += 5)
				{
					GpuFanCurveService.FanZones fanZones8 = GpuFanCurveService.FloorZones(fanZones7, num421);
					for (int num422 = 1; num422 < fanZones8.Points.Length; num422++)
					{
						if (fanZones8.Points[num422].t <= fanZones8.Points[num422 - 1].t)
						{
							num418++;
						}
					}
					for (double num423 = fanZones7.StartC; num423 <= 90.0; num423 += 0.25)
					{
						num417++;
						int num424 = Math.Abs(GpuFanCurveService.EvalCurve(fanZones8.Points, num423) - Loop(fanZones7, num421, num423));
						if (num424 > 1)
						{
							num416++;
						}
						else if (num424 == 1)
						{
							num419++;
						}
					}
				}
			}
		}
		GpuFanCurveService.ScanAnchors a5 = GpuFanCurveService.ScanAnchorsForTest(40.0, 44.0, 72.0, -0.3);
		GpuFanCurveService.FanProfileSpec fanProfileSpec = GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt());
		GpuFanCurveService.FanZones fanZones9 = GpuFanCurveService.BuildZones(fanProfileSpec, a5);
		GpuFanCurveService.FanZones fanZones10 = GpuFanCurveService.BuildZones(fanProfileSpec with
		{
			PminPct = 55,
			PholdPct = Math.Max(fanProfileSpec.PholdPct, 55)
		}, a5);
		int num425 = 0;
		int num426 = 0;
		for (double num427 = fanZones9.StartC; num427 <= 90.0; num427 += 0.25)
		{
			int num428 = Math.Abs(GpuFanCurveService.EvalCurve(fanZones10.Points, num427) - Loop(fanZones9, 55, num427));
			if (num428 > 1)
			{
				num425++;
			}
			num426 = Math.Max(num426, num428);
		}
		GpuFanCurveService.FanZones fanZones11 = GpuFanCurveService.BuildZones(GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu()), a5);
		string value273 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHV();
		bool ok11 = num416 == 0 && num418 == 0 && num417 > 10000 && num425 > 0 && GpuFanCurveService.FloorZones(fanZones9, 50).MinPct == 50 && GpuFanCurveService.FloorZones(fanZones11, 40).Equals(fanZones11);
		handler = new DefaultInterpolatedStringHandler(307, 6);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHv());
		handler.AppendFormatted(num417);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHW());
		handler.AppendFormatted(num416);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHw());
		handler.AppendFormatted(num419);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHX());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHx());
		handler.AppendFormatted(num418);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHY());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHy());
		handler.AppendFormatted(num425);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHZ());
		handler.AppendFormatted(num426);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHz());
		S4(value273, ok11, handler.ToStringAndClear());
		S4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahA(), GpuFanCurveService.FloorDuty(0, 40) == 40 && GpuFanCurveService.FloorDuty(45, 40) == 45 && GpuFanCurveService.FloorDuty(0, 0) == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aha());
		S4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahB(), GpuFanCurveService.CapTargetToRange(67.0, 76.0, 83.0) == 67.0 && GpuFanCurveService.CapTargetToRange(90.0, 76.0, 83.0) == 83.0 && GpuFanCurveService.CapTargetToRange(0.0, 76.0, 83.0) == 0.0 && GpuFanCurveService.CapTargetToRange(67.0, 0.0, 0.0) == 67.0 && GpuFanCurveService.CapTargetToRange(80.0, 76.0, 83.0) == 80.0 && Math.Clamp(67.0, 76.0, 83.0) == 76.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahb());
		FanScanCeilingSelftest.Rows(S4);
		FanScanRules.AbortKind[] source4 = (FanScanRules.AbortKind[])Enum.GetValues(typeof(FanScanRules.AbortKind));
		string[] array31 = source4.Select(FanScanRules.UserHeadline).ToArray();
		S4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahC(), source4.Where((FanScanRules.AbortKind kind) => FanScanRules.UserHeadline(kind).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwm(), StringComparison.Ordinal)).SequenceEqual(new FanScanRules.AbortKind[1] { FanScanRules.AbortKind.DriverRefused }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahc());
		string value274 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahD();
		bool ok12 = array31.Distinct().Count() == array31.Length - 1;
		handler = new DefaultInterpolatedStringHandler(46, 2);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahd());
		handler.AppendFormatted(array31.Length);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahE());
		handler.AppendFormatted(array31.Distinct().Count());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahe());
		S4(value274, ok12, handler.ToStringAndClear());
		S4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahF(), !source4.Any((FanScanRules.AbortKind kind) => new string[6]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyI(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zU(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EOW(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyi(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dl(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKA()
		}.Any((string x) => FanScanRules.UserHeadline(kind).Contains(x, StringComparison.OrdinalIgnoreCase))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahf());
		S4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahG(), FanScanRules.UserHeadline(FanScanRules.AbortKind.CardTooHot).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahg(), StringComparison.Ordinal) && FanScanRules.UserHeadline(FanScanRules.AbortKind.FanAlreadyMaxed).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahH(), StringComparison.Ordinal), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahh());
		string value275 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahI();
		handler = new DefaultInterpolatedStringHandler(21, 1);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahi());
		handler.AppendFormatted(85);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		S4(value275, ok: true, handler.ToStringAndClear());
		GpuFanCurveService.FanZones z = GpuFanCurveService.BuildZones(GpuFanCurveService.Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt()), GpuFanCurveService.ScanAnchorsForTest(40.0, 44.0, 78.0, -0.2));
		int num429 = 85;
		string value276 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahJ();
		bool ok13 = 84.0 < (double)num429 && GpuFanCurveService.ZoneOf(z, num429 - 1) == 2 && GpuFanCurveService.ZoneOf(z, num429) == 3 && z.RecoverEndC < (double)(num429 - 1);
		handler = new DefaultInterpolatedStringHandler(66, 7);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahj());
		handler.AppendFormatted(82.0);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahK());
		handler.AppendFormatted(num429);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahk());
		handler.AppendFormatted(num429 - 1);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahL());
		handler.AppendFormatted(GpuFanCurveService.ZoneOf(z, num429 - 1));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahl());
		handler.AppendFormatted(num429);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahL());
		handler.AppendFormatted(GpuFanCurveService.ZoneOf(z, num429));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahM());
		handler.AppendFormatted(z.RecoverEndC);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		S4(value276, ok13, handler.ToStringAndClear());
		int num430 = 0;
		int num431 = 0;
		string text208 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		array5 = new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu()
		};
		array6 = array5;
		foreach (string text209 in array6)
		{
			for (double num432 = 30.0; num432 <= 60.0; num432 += 2.0)
			{
				for (double num433 = num432 + 5.0; num433 <= 86.0; num433 += 1.0)
				{
					(double, double)[] array32 = GpuFanCurveService.BuildCurve(text209, num432, num433);
					num431++;
					for (int num434 = 1; num434 < array32.Length; num434++)
					{
						if (array32[num434].Item1 <= array32[num434 - 1].Item1)
						{
							num430++;
							if (text208.Length == 0)
							{
								handler = new DefaultInterpolatedStringHandler(16, 5);
								handler.AppendFormatted(text209);
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahm());
								handler.AppendFormatted(num432, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahN());
								handler.AppendFormatted(num433, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
								handler.AppendFormatted(array32[num434 - 1].Item1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
								handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahn());
								handler.AppendFormatted(array32[num434].Item1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
								text208 = handler.ToStringAndClear();
							}
						}
					}
				}
			}
		}
		string value277 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahO();
		bool ok14 = num430 == 0 && num431 > 1000;
		string value278;
		if (num430 != 0)
		{
			handler = new DefaultInterpolatedStringHandler(15, 2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahd());
			handler.AppendFormatted(num430);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aho());
			handler.AppendFormatted(text208);
			value278 = handler.ToStringAndClear();
		}
		else
		{
			handler = new DefaultInterpolatedStringHandler(29, 1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agb());
			handler.AppendFormatted(num431);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahP());
			value278 = handler.ToStringAndClear();
		}
		S4(value277, ok14, value278);
		int num435 = 0;
		array5 = new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHU(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu()
		};
		array6 = array5;
		foreach (string profile2 in array6)
		{
			for (double num436 = 50.0; num436 <= 86.0; num436 += 1.0)
			{
				if (GpuFanCurveService.BuildCurve(profile2, 40.0, num436).Any(((double t, double p) x) => x.t > 85.0))
				{
					num435++;
				}
			}
		}
		string value279 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahp();
		bool ok15 = num435 == 0;
		string value280;
		if (num435 != 0)
		{
			handler = new DefaultInterpolatedStringHandler(22, 1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahd());
			handler.AppendFormatted(num435);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahQ());
			value280 = handler.ToStringAndClear();
		}
		else
		{
			value280 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahq();
		}
		S4(value279, ok15, value280);
		string value281;
		if (sFails2 != 0)
		{
			handler = new DefaultInterpolatedStringHandler(29, 1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahR());
			handler.AppendFormatted(sFails2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value281 = handler.ToStringAndClear();
		}
		else
		{
			value281 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahr();
		}
		Console.WriteLine(value281);
		Environment.Exit((sFails2 != 0) ? 1 : 0);
		return;
		IL_202c5:
		S4(value147, (byte)num298 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGn());
		string value282 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGO();
		tuple115 = FanScanRules.ProbePair(74.6, 56.0, 86);
		int num437;
		if (tuple115.HasValue)
		{
			(int, int) valueOrDefault25 = tuple115.GetValueOrDefault();
			if (valueOrDefault25.Item1 == 30)
			{
				num437 = ((valueOrDefault25.Item2 == 90) ? 1 : 0);
				goto IL_2322d;
			}
		}
		num437 = 0;
		goto IL_2322d;
		IL_24757:
		handler = new DefaultInterpolatedStringHandler(158, 4);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSw());
		handler.AppendFormatted(PfVerdict(amdPreflightPlan7, 9));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSV());
		handler.AppendFormatted(num377);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSX());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSx());
		handler.AppendFormatted(PfVerdict(amdPreflightPlan8, 9));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSU());
		handler.AppendFormatted(num378);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSY());
		F2(value248, (byte)num379 != 0, want: true, handler.ToStringAndClear());
		pfSettings = new AgentSettings
		{
			GpuTuneInProgress = true
		};
		PfCard(1435, 2100, -35);
		pfCard[37] = 1100;
		bool num438 = CrashSweep();
		(int, int, int, int) tuple159 = (pfCard[0], pfCard[8], pfCard[37], pfCard[9]);
		PfCard(1435, 2100, -25);
		pfCard[37] = 1100;
		pfLedger[9] = -25;
		bool flag118 = CrashSweep();
		int num439 = pfCard[9];
		PfCard(1435, 2100, -35);
		pfCard[37] = 1100;
		pfLedger[9] = -25;
		bool flag119 = CrashSweep();
		int num440 = pfCard[9];
		pfSettings = new AgentSettings();
		bool flag120 = GpuTuneService.AmdCrashSweepResetsPower(pfSettings, isOverdriveN: true, PfRange(9), -25, -25, 0, coolRunWasCutShort: false);
		bool flag121 = GpuTuneService.AmdCrashSweepResetsPower(pfSettings, isOverdriveN: false, PfRange(9), null, -35, 0, coolRunWasCutShort: true);
		bool flag122 = GpuTuneService.AmdCrashSweepResetsPower(pfSettings, isOverdriveN: true, null, null, -35, 0, coolRunWasCutShort: true);
		string value283 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSy();
		int num441;
		if (!num438)
		{
			(int, int, int, int) tuple160 = tuple159;
			num441 = ((tuple160.Item1 == 1366 && tuple160.Item2 == 2000 && tuple160.Item3 == 1150 && tuple160.Item4 == -35) ? 1 : 0);
		}
		else
		{
			num441 = 0;
		}
		bool got11 = ((uint)num441 & (flag118 ? 1u : 0u)) != 0 && num439 == 0 && !flag119 && num440 == -35 && !flag120 && flag121 && flag122;
		handler = new DefaultInterpolatedStringHandler(256, 9);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSZ());
		handler.AppendFormatted(tuple159.Item4);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSz());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
		handler.AppendFormatted(tuple159.Item1);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		handler.AppendFormatted(tuple159.Item2);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		handler.AppendFormatted(tuple159.Item3);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asA());
		handler.AppendFormatted(num439);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asB());
		handler.AppendFormatted(num440);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asb());
		handler.AppendFormatted(flag120);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asC());
		handler.AppendFormatted(flag121);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asc());
		handler.AppendFormatted(flag122);
		F2(value283, got11, want: true, handler.ToStringAndClear());
		int[] weWrite;
		(int, bool) tuple161 = HardwareOptimizationService.AmdCoolPowerRestorePlan(-20, -30, -20, 0, isOverdriveN: true, odnPowerStockKnown: true, weWrite);
		(int, bool) tuple162 = HardwareOptimizationService.AmdCoolPowerRestorePlan(50, -30, 50, 0, isOverdriveN: true, odnPowerStockKnown: true, weWrite);
		(int, bool) tuple163 = HardwareOptimizationService.AmdCoolPowerRestorePlan(-20, -30, -20, 0, isOverdriveN: false, odnPowerStockKnown: false, weWrite);
		int[] weWriteCalm;
		(int, bool) tuple164 = HardwareOptimizationService.AmdCoolPowerRestorePlan(-50, -30, -50, 0, isOverdriveN: true, odnPowerStockKnown: true, weWriteCalm);
		(int, bool) tuple165 = HardwareOptimizationService.AmdCoolPowerRestorePlan(-25, -30, -25, 0, isOverdriveN: true, odnPowerStockKnown: true, weWriteCalm);
		(int, bool) tuple166 = HardwareOptimizationService.AmdCoolPowerRestorePlan(-50, -30, -50, 0, isOverdriveN: true, odnPowerStockKnown: true, weWrite);
		string value284 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asD();
		(int, bool) tuple167 = tuple161;
		int num442;
		if (tuple167.Item1 == 80000 && !tuple167.Item2)
		{
			tuple167 = tuple162;
			if (tuple167.Item1 == 0 && tuple167.Item2)
			{
				tuple167 = tuple163;
				if (tuple167.Item1 == 0 && tuple167.Item2)
				{
					tuple167 = tuple164;
					if (tuple167.Item1 == 50000 && !tuple167.Item2)
					{
						tuple167 = tuple165;
						if (tuple167.Item1 == 75000 && !tuple167.Item2)
						{
							tuple167 = tuple166;
							num442 = ((tuple167.Item1 == 0 && tuple167.Item2) ? 1 : 0);
							goto IL_20eb8;
						}
					}
				}
			}
		}
		num442 = 0;
		goto IL_20eb8;
		IL_23153:
		S4(value268, (byte)num407 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agj());
		string value285 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agK();
		int num443;
		if (!FanScanRules.ProbePair(78.0, 97.0, 86).HasValue)
		{
			tuple149 = FanScanRules.ProbePair(70.0, 97.0, 86);
			if (tuple149.HasValue)
			{
				(int, int) valueOrDefault26 = tuple149.GetValueOrDefault();
				if (valueOrDefault26.Item1 == 74)
				{
					num443 = ((valueOrDefault26.Item2 == 100) ? 1 : 0);
					goto IL_20d3a;
				}
			}
			num443 = 0;
		}
		else
		{
			num443 = 0;
		}
		goto IL_20d3a;
		IL_2378a:
		H(value163, (byte)num314 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alc());
		string value286 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alD();
		tuple121 = HotkeyRules.Effective(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA(), onyxUnlocked: true, 6u, 75u);
		H(value286, tuple121.Item1 == 6 && tuple121.Item2 == 75, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ald());
		string value287 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alE();
		tuple121 = HotkeyRules.Effective(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLA(), onyxUnlocked: true, 0u, 0u);
		H(value287, tuple121.Item1 == 0 && tuple121.Item2 == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ale());
		H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alF(), HotkeyRules.FirstOfTwoPaths(10000900L, 10000000L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alf());
		H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alG(), HotkeyRules.IsTwin(1000016u, 1000000u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alg());
		H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alH(), HotkeyRules.IsTwin(1000000u, 1000016u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alh());
		H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alI(), !HotkeyRules.IsTwin(1000000u, null), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ali());
		H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alJ(), !HotkeyRules.IsTwin(1000501u, 1000000u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aLy());
		H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alj(), HotkeyRules.IsTwin(1000500u, 1000000u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alK());
		H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alk(), HotkeyRules.IsTwin(5u, 4294967285u) && HotkeyRules.Since(4294967285u, 5u) == 16, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alL());
		bool held2 = false;
		uint lastDownMs = 0u;
		H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.all(), HotkeyRules.FreshPress(ref held2, ref lastDownMs, 1000000u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alM());
		H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alm(), !HotkeyRules.FreshPress(ref held2, ref lastDownMs, 1000500u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alN());
		H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aln(), !HotkeyRules.FreshPress(ref held2, ref lastDownMs, 1000533u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alO());
		int num444 = 1;
		for (uint num445 = 1000566u; num445 < 1003000; num445 += 33)
		{
			if (HotkeyRules.FreshPress(ref held2, ref lastDownMs, num445))
			{
				num444++;
			}
		}
		string value288 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alo();
		bool flag123 = num444 == 1;
		handler = new DefaultInterpolatedStringHandler(33, 1);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alP());
		handler.AppendFormatted(num444);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alp());
		H(value288, flag123, handler.ToStringAndClear());
		held2 = false;
		H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alQ(), HotkeyRules.FreshPress(ref held2, ref lastDownMs, 1003200u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alq());
		H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alR(), HotkeyRules.FreshPress(ref held2, ref lastDownMs, 1004301u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alr());
		H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alS(), HotkeyRules.StopTooSoon(1000016u, 1000000u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.als());
		H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alT(), HotkeyRules.StopTooSoon(1001999u, 1000000u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alt());
		H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alU(), !HotkeyRules.StopTooSoon(1002000u, 1000000u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alu());
		H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alV(), !HotkeyRules.StopTooSoon(1000016u, null), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alv());
		H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alW(), !HotkeyRules.StopTooSoon(1000000u, 1005000u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alw());
		H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alX(), HotkeyRules.Priority.All((string sl) => HotkeyRules.HasCtrlOrAlt(HotkeyRules.Default(sl).Mod)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alx());
		H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alY(), HotkeyRules.HasCtrlOrAlt(1u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aly());
		H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alZ(), HotkeyRules.HasCtrlOrAlt(2u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.alz());
		H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMA(), HotkeyRules.HasCtrlOrAlt(6u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMa());
		H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMB(), !HotkeyRules.HasCtrlOrAlt(0u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMb());
		H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMC(), !HotkeyRules.HasCtrlOrAlt(4u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMc());
		H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMD(), !HotkeyRules.HasCtrlOrAlt(8u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMd());
		H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aME(), HotkeyRules.NeedsCtrlOrAlt(0u, 145u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMe());
		H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMF(), !HotkeyRules.NeedsCtrlOrAlt(1u, 79u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMf());
		H(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMG(), !HotkeyRules.NeedsCtrlOrAlt(0u, 0u), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMg());
		string value289;
		if (hFails != 0)
		{
			handler = new DefaultInterpolatedStringHandler(28, 1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMH());
			handler.AppendFormatted(hFails);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value289 = handler.ToStringAndClear();
		}
		else
		{
			value289 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aMh();
		}
		Console.WriteLine(value289);
		Environment.Exit((hFails != 0) ? 1 : 0);
		return;
		IL_26039:
		string value290;
		int num446;
		S4(value290, (byte)num446 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGr());
		int num447 = 0;
		int num448 = 0;
		for (double num449 = 60.0; num449 <= 85.9; num449 += 0.1)
		{
			for (int num450 = 5; num450 <= 94; num450++)
			{
				tuple115 = FanScanRules.ProbePair(num449, num450, 86);
				if (!tuple115.HasValue)
				{
					continue;
				}
				(int, int) valueOrDefault27 = tuple115.GetValueOrDefault();
				if (!(86.0 - num449 >= 8.0))
				{
					num448++;
					if (valueOrDefault27.Item1 < num450)
					{
						num447++;
					}
				}
			}
		}
		string value291 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGS();
		bool ok16 = num447 == 0 && num448 > 1000;
		handler = new DefaultInterpolatedStringHandler(34, 2);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGs());
		handler.AppendFormatted(num448);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGT());
		handler.AppendFormatted(num447);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGt());
		S4(value291, ok16, handler.ToStringAndClear());
		value258 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGU();
		tuple115 = FanScanRules.ProbePair(71.0, 83.0, 86);
		if (tuple115.HasValue)
		{
			(int, int) valueOrDefault28 = tuple115.GetValueOrDefault();
			if (valueOrDefault28.Item1 == 62 && valueOrDefault28.Item2 == 100)
			{
				tuple115 = FanScanRules.ProbePair(68.0, 56.0, 86);
				if (tuple115.HasValue)
				{
					valueOrDefault28 = tuple115.GetValueOrDefault();
					if (valueOrDefault28.Item1 == 30)
					{
						num396 = ((valueOrDefault28.Item2 == 90) ? 1 : 0);
						goto IL_232bc;
					}
				}
				num396 = 0;
				goto IL_232bc;
			}
		}
		num396 = 0;
		goto IL_232bc;
		IL_20eb8:
		handler = new DefaultInterpolatedStringHandler(172, 6);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asd());
		handler.AppendFormatted(tuple161);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asE());
		handler.AppendFormatted(tuple162);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ase());
		handler.AppendFormatted(tuple163);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asF());
		handler.AppendFormatted(tuple164);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asf());
		handler.AppendFormatted(tuple165);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asG());
		handler.AppendFormatted(tuple166);
		F2(value284, (byte)num442 != 0, want: true, handler.ToStringAndClear());
		(int, bool) tuple168 = HardwareOptimizationService.AmdCoolPowerRestorePlan(null, -30, null, 0, isOverdriveN: true, odnPowerStockKnown: true, weWrite);
		(int, bool) tuple169 = HardwareOptimizationService.AmdCoolPowerRestorePlan(null, -30, null, 0, isOverdriveN: true, odnPowerStockKnown: false, weWrite);
		(int, bool) tuple170 = HardwareOptimizationService.AmdCoolPowerRestorePlan(null, -30, null, 0, isOverdriveN: false, odnPowerStockKnown: false, weWrite);
		(int, bool) tuple171 = HardwareOptimizationService.AmdCoolPowerRestorePlan(0, -30, null, 0, isOverdriveN: true, odnPowerStockKnown: true, weWrite);
		(int, bool) tuple172 = HardwareOptimizationService.AmdCoolPowerRestorePlan(null, -30, null, 80000, isOverdriveN: true, odnPowerStockKnown: true, weWrite);
		string value292 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asg();
		tuple167 = tuple168;
		int num451;
		if (tuple167.Item1 == 0 && tuple167.Item2)
		{
			tuple167 = tuple169;
			if (tuple167.Item1 == 0 && !tuple167.Item2)
			{
				tuple167 = tuple170;
				if (tuple167.Item1 == 0 && tuple167.Item2)
				{
					tuple167 = tuple171;
					if (tuple167.Item1 == 0 && tuple167.Item2)
					{
						tuple167 = tuple172;
						num451 = ((tuple167.Item1 == 80000 && !tuple167.Item2) ? 1 : 0);
						goto IL_262c6;
					}
				}
			}
		}
		num451 = 0;
		goto IL_262c6;
		IL_262c6:
		handler = new DefaultInterpolatedStringHandler(242, 5);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asH());
		handler.AppendFormatted(tuple168);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ash());
		handler.AppendFormatted(tuple169);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asI());
		handler.AppendFormatted(tuple170);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asi());
		handler.AppendFormatted(tuple171);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asJ());
		handler.AppendFormatted(tuple172);
		F2(value292, (byte)num451 != 0, want: true, handler.ToStringAndClear());
		PfCard(1366, 2000, -20);
		GpuTuneService.AmdPreflightPlan amdPreflightPlan15 = PfPress(memRun: false, readOnly: false, stockKnown: false);
		GpuTuneService.AmdPreflightPlan amdPreflightPlan16 = PfPress(memRun: false, readOnly: false, stockKnown: false);
		(int, string, bool, int[], int?)[] source5 = GpuTuneService.AmdPreflightLevers(new AgentSettings(), isOverdriveN: true, odnPowerStockKnown: false);
		PfCard(1366, 2000, -20);
		GpuTuneService.AmdPreflightPlan amdPreflightPlan17 = PfPress();
		string value293 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asj();
		int num452;
		if (!amdPreflightPlan15.Block.HasValue && !amdPreflightPlan16.Block.HasValue && amdPreflightPlan15.Ours.Count == 0 && amdPreflightPlan16.Ours.Count == 0 && amdPreflightPlan16.Armed.Length == 0 && !source5.Any(((int Id, string Fa, bool Blocking, int[] Ours, int? Tol) l) => l.Id == 9))
		{
			block = amdPreflightPlan17.Block;
			num452 = ((block.HasValue && block.GetValueOrDefault().Id == 9) ? 1 : 0);
		}
		else
		{
			num452 = 0;
		}
		handler = new DefaultInterpolatedStringHandler(41, 3);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asK());
		handler.AppendFormatted(PfIds(amdPreflightPlan15));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ask());
		handler.AppendFormatted(PfIds(amdPreflightPlan16));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asL());
		handler.AppendFormatted(PfIds(amdPreflightPlan17));
		F2(value293, (byte)num452 != 0, want: true, handler.ToStringAndClear());
		tuple150 = GpuTuneService.AmdPreflightLevers(new AgentSettings(), isOverdriveN: true, odnPowerStockKnown: true).First(((int Id, string Fa, bool Blocking, int[] Ours, int? Tol) l) => l.Id == 9);
		value237 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asl();
		if (AmdGpuService.ForgetToleranceOf(9, isOverdriveN: true, 2) == 0)
		{
			int? item90 = tuple150.Item5;
			k = 0;
			if (item90 == k && AmdGpuService.ForgetToleranceOf(9, isOverdriveN: false, 2) == 2)
			{
				num362 = ((AmdGpuService.ForgetToleranceOf(0, isOverdriveN: true, 15) == 15) ? 1 : 0);
				goto IL_1e099;
			}
		}
		num362 = 0;
		goto IL_1e099;
		IL_1f389:
		G(value264, (byte)num401 != 0, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIP(), func30(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIp()) == null, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIQ(), func30(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIq()) == null, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIR(), func30(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) == null && func30(null) == null && func30(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zb()) == null, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIr(), list63?.Exists(((int Id, int Val) x) => x.Id == 15) ?? false, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		FangateT146Rows();
		string value294;
		if (fFails != 0)
		{
			handler = new DefaultInterpolatedStringHandler(29, 1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIS());
			handler.AppendFormatted(fFails);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value294 = handler.ToStringAndClear();
		}
		else
		{
			value294 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aIs();
		}
		Console.WriteLine(value294);
		Environment.Exit((fFails != 0) ? 1 : 0);
		return;
		IL_1f57b:
		F2(value188, (byte)num316 != 0, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRR());
		int valueOrDefault29 = tuple124.Item5.GetValueOrDefault(2);
		int[] oursDeltas2 = tuple124.Item4 ?? Array.Empty<int>();
		J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRr(), GpuTuneService.JudgeAmdLever(-20, 0, isOffset: true, valueOrDefault29, null, oursDeltas2), GpuTuneService.LeverOwnership.Foreign, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRS());
		J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRs(), GpuTuneService.JudgeAmdLever(20, 0, isOffset: true, valueOrDefault29, null, oursDeltas2), GpuTuneService.LeverOwnership.Foreign, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRT());
		J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRt(), GpuTuneService.JudgeAmdLever(50, 0, isOffset: true, valueOrDefault29, null, oursDeltas2), GpuTuneService.LeverOwnership.Foreign, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRU());
		J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRu(), GpuTuneService.JudgeAmdLever(0, 0, isOffset: true, valueOrDefault29, null, oursDeltas2), GpuTuneService.LeverOwnership.Clean, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRV());
		J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRv(), GpuTuneService.JudgeAmdLever(1, 0, isOffset: true, valueOrDefault29, null, oursDeltas2), GpuTuneService.LeverOwnership.Foreign, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRW());
		J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRw(), GpuTuneService.JudgeAmdLever(-20, 0, isOffset: true, valueOrDefault29, -20, oursDeltas2), GpuTuneService.LeverOwnership.Ours, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRX());
		J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRx(), GpuTuneService.JudgeAmdLever(50, 0, isOffset: true, valueOrDefault29, null, new int[2] { agentSettings4.GpuTuneAmdCoolPowerPct, 50 }), GpuTuneService.LeverOwnership.Ours, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRY());
		string tempPath3 = Path.GetTempPath();
		handler = new DefaultInterpolatedStringHandler(21, 1);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRy());
		handler.AppendFormatted(Environment.ProcessId);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRZ());
		string text210 = Path.Combine(tempPath3, handler.ToStringAndClear());
		try
		{
			AmdLeverLedger.PathOverride = text210;
			AmdLeverLedger.Reload();
			int card2 = -20;
			NotingWrite(50);
			bool flag124 = AmdGpuService.RestoreRawCore(9, -20, DriverWrite, () => card2, 0);
			J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aRz(), GpuTuneService.JudgeAmdLever(card2, 0, isOffset: true, 0, AmdLeverLedger.Noted(9), Array.Empty<int>()), GpuTuneService.LeverOwnership.Foreign, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arA());
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ara(), flag124 && card2 == -20 && !AmdLeverLedger.Noted(9).HasValue, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arB());
			AmdLeverLedger.Forget(9);
			card2 = -20;
			NotingWrite(50);
			bool flag125 = AmdGpuService.RestoreRawCore(9, -20, delegate
			{
				card2 = -19;
				return true;
			}, () => card2, 0);
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arb(), flag125 && AmdLeverLedger.Noted(9).GetValueOrDefault() == 50, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arC());
			AmdLeverLedger.Forget(9);
			NotingWrite(50);
			AmdGpuService.RestoreRawCore(9, -20, DriverWrite, () => (int?)null, 0);
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arc(), AmdLeverLedger.Noted(9).GetValueOrDefault() == 50, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arD());
			AmdLeverLedger.Forget(9);
			card2 = -20;
			NotingWrite(50);
			NotingWrite(-20);
			J(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ard(), GpuTuneService.JudgeAmdLever(card2, 0, isOffset: true, 0, AmdLeverLedger.Noted(9), Array.Empty<int>()), GpuTuneService.LeverOwnership.Ours, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arE());
			AmdLeverLedger.Forget(9);
			card2 = -20;
			int num453 = 0;
			int value295 = card2;
			int? notedRaw = AmdLeverLedger.Noted(9);
			NotingWrite(-30);
			(int PrevPcm, bool ResetAtExit) tuple173 = HardwareOptimizationService.AmdCoolPowerRestorePlan(value295, -30, notedRaw, 0, isOverdriveN: false, odnPowerStockKnown: false, Array.Empty<int>());
			var (num454, _) = tuple173;
			if (tuple173.ResetAtExit)
			{
				card2 = 0;
				num453++;
			}
			if (num454 > 0)
			{
				AmdGpuService.RestoreRawCore(9, num454 / 1000 - 100, DriverWrite, () => card2, 0);
			}
			string value296 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.are();
			bool got12 = card2 == -20 && num453 == 0 && num454 == 80000;
			handler = new DefaultInterpolatedStringHandler(46, 3);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arF());
			handler.AppendFormatted(card2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arf());
			handler.AppendFormatted(num453);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arG());
			handler.AppendFormatted(num454);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			F2(value296, got12, want: true, handler.ToStringAndClear());
			int[] ourPowerValues = Array.Empty<int>();
			(int, bool) tuple175 = HardwareOptimizationService.AmdCoolPowerRestorePlan(0, -30, null, 0, isOverdriveN: false, odnPowerStockKnown: false, ourPowerValues);
			(int, bool) tuple176 = HardwareOptimizationService.AmdCoolPowerRestorePlan(null, -30, null, 0, isOverdriveN: false, odnPowerStockKnown: false, ourPowerValues);
			(int, bool) tuple177 = HardwareOptimizationService.AmdCoolPowerRestorePlan(-30, -30, null, 0, isOverdriveN: false, odnPowerStockKnown: false, ourPowerValues);
			(int, bool) tuple178 = HardwareOptimizationService.AmdCoolPowerRestorePlan(-25, -30, -25, 0, isOverdriveN: false, odnPowerStockKnown: false, ourPowerValues);
			(int, bool) tuple179 = HardwareOptimizationService.AmdCoolPowerRestorePlan(-30, -30, -30, 80000, isOverdriveN: false, odnPowerStockKnown: false, ourPowerValues);
			string value297 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arg();
			tuple167 = tuple175;
			int num455;
			if (tuple167.Item1 == 0 && tuple167.Item2)
			{
				tuple167 = tuple176;
				if (tuple167.Item1 == 0 && tuple167.Item2)
				{
					tuple167 = tuple177;
					if (tuple167.Item1 == 0 && tuple167.Item2)
					{
						tuple167 = tuple178;
						if (tuple167.Item1 == 0 && tuple167.Item2)
						{
							tuple167 = tuple179;
							num455 = ((tuple167.Item1 == 80000 && !tuple167.Item2) ? 1 : 0);
							goto IL_1fca2;
						}
					}
				}
			}
			num455 = 0;
			goto IL_1fca2;
			IL_1fca2:
			handler = new DefaultInterpolatedStringHandler(58, 5);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arH());
			handler.AppendFormatted(tuple175);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arh());
			handler.AppendFormatted(tuple176);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arI());
			handler.AppendFormatted(tuple177);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ari());
			handler.AppendFormatted(tuple178);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arJ());
			handler.AppendFormatted(tuple179);
			F2(value297, (byte)num455 != 0, want: true, handler.ToStringAndClear());
			bool DriverWrite(int num198)
			{
				card2 = num198;
				return true;
			}
			bool NotingWrite(int num198)
			{
				card2 = num198;
				AmdLeverLedger.Note(9, num198);
				return true;
			}
		}
		finally
		{
			AmdLeverLedger.PathOverride = null;
			AmdLeverLedger.Reload();
			try
			{
				File.Delete(text210);
			}
			catch
			{
			}
		}
		pfCard = new Dictionary<int, int>();
		pfLedger = new Dictionary<int, int>();
		pfArmed = (IReadOnlyCollection<string>)(object)Array.Empty<string>();
		pfSettings = new AgentSettings();
		pfPowUnread = false;
		pfJudged = new List<GpuTuneService.AmdPreflightJudged>();
		PfCard(1435, 2000, 50);
		GpuTuneService.AmdPreflightPlan amdPreflightPlan18 = PfPress();
		GpuTuneService.AmdPreflightPlan amdPreflightPlan19 = PfPress();
		GpuTuneService.AmdPreflightPlan amdPreflightPlan20 = PfPress();
		string value298 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arj();
		block = amdPreflightPlan18.Block;
		bool got13 = block.HasValue && block.GetValueOrDefault().Id == 0 && amdPreflightPlan18.Armed.Length == 2 && amdPreflightPlan18.Ours.Count == 0 && !amdPreflightPlan19.Block.HasValue && amdPreflightPlan19.Ours.Count == 2 && amdPreflightPlan19.Ours.All(((GpuTuneService.AmdPreflightJudged Lever, bool Consented) tuple89) => tuple89.Consented) && amdPreflightPlan19.Ours.Any(((GpuTuneService.AmdPreflightJudged Lever, bool Consented) tuple89) => tuple89.Lever.Id == 0) && amdPreflightPlan19.Ours.Any(((GpuTuneService.AmdPreflightJudged Lever, bool Consented) tuple89) => tuple89.Lever.Id == 9) && !amdPreflightPlan20.Block.HasValue && amdPreflightPlan20.Ours.Count == 0 && amdPreflightPlan20.Armed.Length == 0 && pfCard[0] == 1366 && pfCard[9] == 0;
		handler = new DefaultInterpolatedStringHandler(32, 5);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arK());
		handler.AppendFormatted(PfIds(amdPreflightPlan18));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ark());
		handler.AppendFormatted(PfIds(amdPreflightPlan19));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arL());
		handler.AppendFormatted(PfIds(amdPreflightPlan20));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arl());
		handler.AppendFormatted(pfCard[0]);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arM());
		handler.AppendFormatted(pfCard[9]);
		F2(value298, got13, want: true, handler.ToStringAndClear());
		PfCard(1435, 2000, 50);
		string[] array33 = new string[1];
		handler = new DefaultInterpolatedStringHandler(5, 1);
		handler.AppendFormatted(0);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arm());
		array33[0] = handler.ToStringAndClear();
		pfArmed = (IReadOnlyCollection<string>)(object)array33;
		GpuTuneService.AmdPreflightPlan amdPreflightPlan21 = PfPress();
		string value299 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arN();
		block = amdPreflightPlan21.Block;
		F2(value299, block.HasValue && block.GetValueOrDefault().Id == 9 && amdPreflightPlan21.Ours.Count == 0, want: true, PfIds(amdPreflightPlan21));
		PfCard(1366, 2100, -20);
		GpuTuneService.AmdPreflightPlan amdPreflightPlan22 = PfPress();
		GpuTuneService.AmdPreflightPlan amdPreflightPlan23 = PfPress();
		string value300 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arn();
		block = amdPreflightPlan22.Block;
		F2(value300, block.HasValue && block.GetValueOrDefault().Id == 8 && !amdPreflightPlan23.Block.HasValue && amdPreflightPlan23.Ours.Count == 2 && amdPreflightPlan23.Ours.All(((GpuTuneService.AmdPreflightJudged Lever, bool Consented) tuple89) => tuple89.Consented) && pfCard[8] == 2000 && pfCard[9] == 0, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arK() + PfIds(amdPreflightPlan22) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ark() + PfIds(amdPreflightPlan23));
		PfCard(1435, 2000, 50);
		GpuTuneService.AmdPreflightPlan amdPreflightPlan24 = PfPress();
		pfCard[9] = 40;
		GpuTuneService.AmdPreflightPlan amdPreflightPlan25 = PfPress();
		GpuTuneService.AmdPreflightPlan amdPreflightPlan26 = PfPress();
		string value301 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arO();
		block = amdPreflightPlan24.Block;
		int num456;
		if (block.HasValue && block.GetValueOrDefault().Id == 0)
		{
			block = amdPreflightPlan25.Block;
			if (block.HasValue)
			{
				GpuTuneService.AmdPreflightJudged valueOrDefault30 = block.GetValueOrDefault();
				if (valueOrDefault30.Id == 9 && valueOrDefault30.Cur == 40 && amdPreflightPlan25.Ours.Count == 0 && !amdPreflightPlan26.Block.HasValue && amdPreflightPlan26.Ours.Count == 2)
				{
					num456 = (amdPreflightPlan26.Ours.All(((GpuTuneService.AmdPreflightJudged Lever, bool Consented) tuple89) => tuple89.Consented) ? 1 : 0);
					goto IL_1ddce;
				}
			}
		}
		num456 = 0;
		goto IL_1ddce;
		IL_20c37:
		string value302;
		int num457;
		S4(value302, (byte)num457 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGp());
		string value303 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGQ();
		tuple115 = FanScanRules.ProbePair(60.0, 56.0, 86);
		int num458;
		if (tuple115.HasValue)
		{
			(int, int) valueOrDefault31 = tuple115.GetValueOrDefault();
			if (valueOrDefault31.Item1 == 30 && valueOrDefault31.Item2 == 90)
			{
				tuple115 = FanScanRules.ProbePair(83.7, 56.0, 86);
				if (tuple115.HasValue)
				{
					valueOrDefault31 = tuple115.GetValueOrDefault();
					if (valueOrDefault31.Item1 == 30)
					{
						num458 = ((valueOrDefault31.Item2 == 90) ? 1 : 0);
						goto IL_26700;
					}
				}
				num458 = 0;
				goto IL_26700;
			}
		}
		int num459 = 0;
		goto IL_218a0;
		IL_24d18:
		Environment.ExitCode = ((num219 == 0) ? 1 : 0);
		return;
		IL_233bf:
		S4(value257, (byte)num395 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agg());
		value265 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agH();
		tuple115 = FanScanRules.ProbePair(75.9, 85.0, 86, 6.299999999999997);
		if (tuple115.HasValue)
		{
			(int, int) valueOrDefault32 = tuple115.GetValueOrDefault();
			if (valueOrDefault32.Item1 == 72 && valueOrDefault32.Item2 == 100)
			{
				tuple115 = FanScanRules.ProbePair(73.1, 92.0, 86, 11.099999999999994);
				if (tuple115.HasValue)
				{
					valueOrDefault32 = tuple115.GetValueOrDefault();
					if (valueOrDefault32.Item1 == 74 && valueOrDefault32.Item2 == 100)
					{
						tuple115 = FanScanRules.ProbePair(66.7, 82.0, 86, 5.400000000000006);
						if (tuple115.HasValue)
						{
							valueOrDefault32 = tuple115.GetValueOrDefault();
							if (valueOrDefault32.Item1 == 54 && valueOrDefault32.Item2 == 100)
							{
								tuple115 = FanScanRules.ProbePair(60.0, 96.0, 92, 20.0);
								if (tuple115.HasValue)
								{
									valueOrDefault32 = tuple115.GetValueOrDefault();
									if (valueOrDefault32.Item1 == 66 && valueOrDefault32.Item2 == 100)
									{
										tuple115 = FanScanRules.ProbePair(60.0, 96.0, 92);
										if (tuple115.HasValue)
										{
											valueOrDefault32 = tuple115.GetValueOrDefault();
											if (valueOrDefault32.Item1 == 46 && valueOrDefault32.Item2 == 100)
											{
												tuple115 = FanScanRules.ProbePair(60.9, 95.0, 92, 30.0);
												if (tuple115.HasValue)
												{
													valueOrDefault32 = tuple115.GetValueOrDefault();
													if (valueOrDefault32.Item1 == 49 && valueOrDefault32.Item2 == 100)
													{
														tuple115 = FanScanRules.ProbePair(60.9, 95.0, 92);
														if (tuple115.HasValue)
														{
															valueOrDefault32 = tuple115.GetValueOrDefault();
															if (valueOrDefault32.Item1 == 47 && valueOrDefault32.Item2 == 100 && !FanScanRules.ProbePair(58.6, 97.0, 92, 10.0).HasValue)
															{
																tuple115 = FanScanRules.ProbePair(58.6, 97.0, 92);
																if (tuple115.HasValue)
																{
																	valueOrDefault32 = tuple115.GetValueOrDefault();
																	if (valueOrDefault32.Item1 == 45)
																	{
																		num402 = ((valueOrDefault32.Item2 == 100) ? 1 : 0);
																		goto IL_211ef;
																	}
																}
																num402 = 0;
																goto IL_211ef;
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		num402 = 0;
		goto IL_211ef;
		IL_2322d:
		S4(value282, (byte)num437 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGo());
		value302 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGP();
		tuple115 = FanScanRules.ProbePair(83.7, 56.0, 86);
		if (tuple115.HasValue)
		{
			(int, int) valueOrDefault33 = tuple115.GetValueOrDefault();
			if (valueOrDefault33.Item1 == 56)
			{
				num457 = ((valueOrDefault33.Item2 == 100) ? 1 : 0);
				goto IL_20c37;
			}
		}
		num457 = 0;
		goto IL_20c37;
		IL_24f49:
		handler = new DefaultInterpolatedStringHandler(15, 3);
		handler.AppendFormatted(PfIds(amdPreflightPlan10));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.art());
		handler.AppendFormatted(pfCard[0]);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arM());
		handler.AppendFormatted(pfCard[9]);
		F2(value261, (byte)num399 != 0, want: true, handler.ToStringAndClear());
		pfSettings = new AgentSettings();
		F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ary(), GpuTuneService.AmdOdnPowerUnknown(isOverdriveN: true, hasPowerLever: true, powerStockKnown: true, null) && !GpuTuneService.AmdOdnPowerUnknown(isOverdriveN: true, hasPowerLever: true, powerStockKnown: true, -50) && !GpuTuneService.AmdOdnPowerUnknown(isOverdriveN: false, hasPowerLever: true, powerStockKnown: true, null) && !GpuTuneService.AmdOdnPowerUnknown(isOverdriveN: true, hasPowerLever: false, powerStockKnown: true, null) && !GpuTuneService.AmdOdnPowerUnknown(isOverdriveN: true, hasPowerLever: true, powerStockKnown: false, null) && GpuTuneService.AmdPreflightResetScope(new int[1], memRun: false, odnPowerUnknown: true) == GpuTuneService.AmdPreflightReset.TuneWithoutPower && GpuTuneService.AmdPreflightResetScope(new int[1], memRun: false, odnPowerUnknown: false) == GpuTuneService.AmdPreflightReset.Tune && GpuTuneService.AmdPreflightResetScope(new int[1] { 8 }, memRun: false, odnPowerUnknown: true) == GpuTuneService.AmdPreflightReset.VramClockOnly, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arZ());
		F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arz(), GpuTuneService.AmdCoreRunBlockedByUnknownPower(GpuTuneService.AmdOdnPowerUnknown(isOverdriveN: true, hasPowerLever: true, powerStockKnown: true, null), memRun: false) && !GpuTuneService.AmdCoreRunBlockedByUnknownPower(GpuTuneService.AmdOdnPowerUnknown(isOverdriveN: true, hasPowerLever: true, powerStockKnown: true, -50), memRun: false) && !GpuTuneService.AmdCoreRunBlockedByUnknownPower(GpuTuneService.AmdOdnPowerUnknown(isOverdriveN: false, hasPowerLever: true, powerStockKnown: true, null), memRun: false) && !GpuTuneService.AmdCoreRunBlockedByUnknownPower(GpuTuneService.AmdOdnPowerUnknown(isOverdriveN: true, hasPowerLever: false, powerStockKnown: true, null), memRun: false) && !GpuTuneService.AmdCoreRunBlockedByUnknownPower(GpuTuneService.AmdOdnPowerUnknown(isOverdriveN: true, hasPowerLever: true, powerStockKnown: true, null), memRun: true) && GpuTuneService.AmdLeverNotSeatedNote(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSA(), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSa());
		F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSB(), !GpuTuneService.AmdCoreRunBlockedByUnknownPower(GpuTuneService.AmdOdnPowerUnknown(isOverdriveN: true, hasPowerLever: true, powerStockKnown: false, null), memRun: false) && GpuTuneService.AmdCoreRunBlockedByUnknownPower(GpuTuneService.AmdOdnPowerUnknown(isOverdriveN: true, hasPowerLever: true, powerStockKnown: true, null), memRun: false) && !GpuTuneService.AmdPreflightLevers(new AgentSettings(), isOverdriveN: true, odnPowerStockKnown: false).Any(((int Id, string Fa, bool Blocking, int[] Ours, int? Tol) l) => l.Id == 9) && GpuTuneService.AmdPreflightLevers(new AgentSettings(), isOverdriveN: true, odnPowerStockKnown: true).Any(((int Id, string Fa, bool Blocking, int[] Ours, int? Tol) l) => l.Id == 9), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSb());
		F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSC(), GpuTuneService.AmdRunResetIncludesPower(odnPowerUnknown: false, null) && GpuTuneService.AmdRunResetIncludesPower(odnPowerUnknown: false, -50) && !GpuTuneService.AmdRunResetIncludesPower(odnPowerUnknown: true, null) && GpuTuneService.AmdRunResetIncludesPower(odnPowerUnknown: true, -50) && GpuTuneService.AmdRunResetIncludesPower(odnPowerUnknown: true, 50) && !GpuTuneService.AmdRunResetIncludesPower(odnPowerUnknown: true, 0), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSc());
		F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSD(), !GpuTuneService.AmdResetWritesPower(isOverdriveN: true, odnPowerStockKnown: false) && GpuTuneService.AmdResetWritesPower(isOverdriveN: true, odnPowerStockKnown: true) && GpuTuneService.AmdResetWritesPower(isOverdriveN: false, odnPowerStockKnown: false) && GpuTuneService.AmdRunPowerMarkAfterReset(-50, resetSeated: true, resetWritesPower: false).GetValueOrDefault() == -50 && !GpuTuneService.AmdRunPowerMarkAfterReset(-50, resetSeated: true, resetWritesPower: true).HasValue && GpuTuneService.AmdRunPowerMarkAfterReset(-50, resetSeated: false, resetWritesPower: true).GetValueOrDefault() == -50 && !GpuTuneService.AmdRunPowerMarkAfterReset(null, resetSeated: true, resetWritesPower: true).HasValue, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSd());
		F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSE(), GpuTuneService.AmdRunPowerFloorPct(-50, GpuTuneService.AmdResetWritesPower(isOverdriveN: true, odnPowerStockKnown: false)) == 0 && AmdPowerCoolPhase.Ladder(0).Length == 0 && AmdPairedPhase.SoftPowerPin(0) == 0 && !AmdRun.PhasePlan.PowerCool(new AmdRun.PhasePlan.Regime(StockOk: true, ClockOk: true, HasVoltLever: true, HasPowerLever: true, PowerFloorOpen: false, UvAccepted: false, LeverDead: true, BoughtClock: false, false)) && GpuTuneService.AmdRunPowerFloorPct(-50, GpuTuneService.AmdResetWritesPower(isOverdriveN: true, odnPowerStockKnown: true)) == -50 && GpuTuneService.AmdRunPowerFloorPct(-50, GpuTuneService.AmdResetWritesPower(isOverdriveN: false, odnPowerStockKnown: false)) == -50 && GpuTuneService.AmdRunPowerFloorPct(null, resetWritesPower: true) == 0 && AmdPowerCoolPhase.Ladder(-50).SequenceEqual(new int[3] { -50, -25, -12 }) && AmdPairedPhase.SoftPowerPin(-50) == -10 && AmdRun.PhasePlan.PowerCool(new AmdRun.PhasePlan.Regime(StockOk: true, ClockOk: true, HasVoltLever: true, HasPowerLever: true, PowerFloorOpen: true, UvAccepted: false, LeverDead: true, BoughtClock: false, false)), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSe());
		GpuTuneService.AmdRunExitReset amdRunExitReset = GpuTuneService.AmdRunExitResetPlan(cardUntouchedThisRun: true, resetMayWritePower: false);
		GpuTuneService.AmdRunExitReset amdRunExitReset2 = GpuTuneService.AmdRunExitResetPlan(cardUntouchedThisRun: false, resetMayWritePower: true);
		GpuTuneService.AmdRunExitReset amdRunExitReset3 = GpuTuneService.AmdRunExitResetPlan(cardUntouchedThisRun: false, resetMayWritePower: false);
		string value304 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSF();
		bool got14 = amdRunExitReset == new GpuTuneService.AmdRunExitReset(CoreClock: false, VoltageCap: false, Power: false) && amdRunExitReset2 == new GpuTuneService.AmdRunExitReset(CoreClock: true, VoltageCap: true, Power: true) && amdRunExitReset3 == new GpuTuneService.AmdRunExitReset(CoreClock: true, VoltageCap: true, Power: false);
		handler = new DefaultInterpolatedStringHandler(146, 3);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSf());
		handler.AppendFormatted(amdRunExitReset);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSG());
		handler.AppendFormatted(amdRunExitReset2);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSg());
		handler.AppendFormatted(amdRunExitReset3);
		F2(value304, got14, want: true, handler.ToStringAndClear());
		F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSH(), AmdCombinedPhase.FactoryPowerBaseVerdict(null, 1366, 30) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSh() && AmdCombinedPhase.FactoryPowerBaseVerdict(1282f, 1366, 30) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSI() && AmdCombinedPhase.FactoryPowerBaseVerdict(1365f, 1366, 30) == null && AmdCombinedPhase.FactoryPowerBaseVerdict(1366f, 1366, 30) == null && AmdCombinedPhase.FactoryPowerBaseVerdict(836f, 0, 30) == null, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSi());
		F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSJ(), !AmdCombinedPhase.StepClockRose(null, 1366f, 30, 30) && !AmdCombinedPhase.StepClockRose(1395f, null, 30, 30) && AmdCombinedPhase.StepClockRose(1395f, 1366f, 30, 30) && !AmdCombinedPhase.StepClockRose(1366f, 1366f, 30, 30) && AmdCombinedPhase.StepClockRose(1382f, 1366f, 30, 30), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSj());
		pfSettings = new AgentSettings
		{
			GpuTuneOffsetKhz = 69000
		};
		PfCard(1435, 2000, -50);
		pfPowUnread = true;
		GpuTuneService.AmdPreflightPlan amdPreflightPlan27 = PfPress(memRun: true);
		string value305 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSK();
		bool got15 = !amdPreflightPlan27.Block.HasValue && amdPreflightPlan27.Ours.Count == 1 && amdPreflightPlan27.Ours[0].Lever.Id == 0 && pfCard[0] == 1366 && pfCard[9] == -50;
		handler = new DefaultInterpolatedStringHandler(72, 3);
		handler.AppendFormatted(PfIds(amdPreflightPlan27));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.art());
		handler.AppendFormatted(pfCard[0]);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arM());
		handler.AppendFormatted(pfCard[9]);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSk());
		F2(value305, got15, want: true, handler.ToStringAndClear());
		pfSettings = new AgentSettings();
		PfCard(1366, 2000, -20);
		pfLedger[9] = -20;
		GpuTuneService.AmdPreflightPlan amdPreflightPlan28 = PfPress();
		string value306 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSL();
		block = amdPreflightPlan28.Block;
		GpuTuneService.LeverOwnership leverOwnership2;
		if (block.HasValue)
		{
			GpuTuneService.AmdPreflightJudged valueOrDefault34 = block.GetValueOrDefault();
			if (valueOrDefault34.Id == 9)
			{
				leverOwnership2 = valueOrDefault34.Verdict;
				goto IL_20354;
			}
		}
		leverOwnership2 = amdPreflightPlan28.Ours.Where(delegate((GpuTuneService.AmdPreflightJudged Lever, bool Consented) tuple89)
		{
			(GpuTuneService.AmdPreflightJudged, bool) tuple189 = tuple89;
			return tuple189.Item1.Id == 9;
		}).Select(delegate((GpuTuneService.AmdPreflightJudged Lever, bool Consented) tuple89)
		{
			(GpuTuneService.AmdPreflightJudged, bool) tuple188 = tuple89;
			return tuple188.Item1.Verdict;
		}).DefaultIfEmpty(GpuTuneService.LeverOwnership.Clean)
			.First();
		goto IL_20354;
		IL_20d3a:
		S4(value285, (byte)num443 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agk());
		string value307 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agL();
		tuple149 = FanScanRules.ProbePair(84.0, null, 86);
		int num460;
		if (tuple149.HasValue)
		{
			(int, int) valueOrDefault35 = tuple149.GetValueOrDefault();
			if (valueOrDefault35.Item1 == 60 && valueOrDefault35.Item2 == 100)
			{
				tuple149 = FanScanRules.ProbePair(84.0, 0.0, 86);
				if (tuple149.HasValue)
				{
					valueOrDefault35 = tuple149.GetValueOrDefault();
					if (valueOrDefault35.Item1 == 60 && valueOrDefault35.Item2 == 100)
					{
						tuple149 = FanScanRules.ProbePair(84.0, 140.0, 86);
						if (tuple149.HasValue)
						{
							valueOrDefault35 = tuple149.GetValueOrDefault();
							if (valueOrDefault35.Item1 == 60)
							{
								num460 = ((valueOrDefault35.Item2 == 100) ? 1 : 0);
								goto IL_210ec;
							}
						}
						num460 = 0;
						goto IL_210ec;
					}
				}
			}
		}
		num460 = 0;
		goto IL_210ec;
		IL_210ec:
		S4(value307, (byte)num460 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agl());
		value251 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.agM();
		tuple149 = FanScanRules.ProbePair(84.0, 56.0, 92);
		if (tuple149.HasValue)
		{
			(int, int) valueOrDefault36 = tuple149.GetValueOrDefault();
			if (valueOrDefault36.Item1 == 30 && valueOrDefault36.Item2 == 90)
			{
				tuple149 = FanScanRules.ProbePair(84.0, 56.0, 86);
				if (tuple149.HasValue)
				{
					valueOrDefault36 = tuple149.GetValueOrDefault();
					if (valueOrDefault36.Item1 == 56)
					{
						num382 = ((valueOrDefault36.Item2 == 100) ? 1 : 0);
						goto IL_23c97;
					}
				}
				num382 = 0;
				goto IL_23c97;
			}
		}
		num382 = 0;
		goto IL_23c97;
		IL_24d23:
		string value308;
		int num461;
		S4(value308, (byte)num461 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGy());
		value235 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGZ();
		tuple115 = FanScanRules.ProbePair(56.0, 72.0, 86);
		if (tuple115.HasValue)
		{
			(int, int) valueOrDefault37 = tuple115.GetValueOrDefault();
			if (valueOrDefault37.Item1 == 30 && valueOrDefault37.Item2 == 90)
			{
				tuple115 = FanScanRules.ProbePair(56.0, 83.0, 86);
				if (tuple115.HasValue)
				{
					valueOrDefault37 = tuple115.GetValueOrDefault();
					if (valueOrDefault37.Item1 == 37)
					{
						num360 = ((valueOrDefault37.Item2 == 100) ? 1 : 0);
						goto IL_265cd;
					}
				}
				num360 = 0;
				goto IL_265cd;
			}
		}
		num360 = 0;
		goto IL_265cd;
		IL_26700:
		num459 = ((num458 == 0) ? 1 : 0);
		goto IL_218a0;
		IL_20354:
		handler = new DefaultInterpolatedStringHandler(105, 2);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSl());
		handler.AppendFormatted(PfIds(amdPreflightPlan28));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arM());
		handler.AppendFormatted(pfCard[9]);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		J(value306, leverOwnership2, GpuTuneService.LeverOwnership.Foreign, handler.ToStringAndClear());
		PfCard(1366, 2000, 50);
		pfLedger[9] = 50;
		GpuTuneService.AmdPreflightPlan amdPreflightPlan29 = PfPress();
		string value309 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSM();
		GpuTuneService.LeverOwnership leverOwnership3 = amdPreflightPlan29.Ours.Where(delegate((GpuTuneService.AmdPreflightJudged Lever, bool Consented) tuple89)
		{
			(GpuTuneService.AmdPreflightJudged, bool) tuple187 = tuple89;
			return tuple187.Item1.Id == 9 && !tuple89.Consented;
		}).Select(delegate((GpuTuneService.AmdPreflightJudged Lever, bool Consented) tuple89)
		{
			(GpuTuneService.AmdPreflightJudged, bool) tuple186 = tuple89;
			return tuple186.Item1.Verdict;
		}).DefaultIfEmpty(GpuTuneService.LeverOwnership.Clean)
			.First();
		handler = new DefaultInterpolatedStringHandler(105, 2);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSm());
		handler.AppendFormatted(PfIds(amdPreflightPlan29));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arM());
		handler.AppendFormatted(pfCard[9]);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		J(value309, leverOwnership3, GpuTuneService.LeverOwnership.Ours, handler.ToStringAndClear());
		weWrite = GpuTuneService.AmdPowerValuesWeWrite(new AgentSettings
		{
			GpuTuneAmdCoolPowerPct = -30
		}, 50, -50, coolRunWasCutShort: true);
		F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSN(), weWrite.OrderBy((int x) => x).SequenceEqual(new int[5] { -50, -30, -25, -12, 50 }) && !GpuTuneService.AmdPowerLedgerProof(-20, isOverdriveN: true, (IReadOnlyCollection<int>)(object)weWrite).HasValue && GpuTuneService.AmdPowerLedgerProof(50, isOverdriveN: true, (IReadOnlyCollection<int>)(object)weWrite).GetValueOrDefault() == 50 && GpuTuneService.AmdPowerLedgerProof(-30, isOverdriveN: true, (IReadOnlyCollection<int>)(object)weWrite).GetValueOrDefault() == -30 && GpuTuneService.AmdPowerLedgerProof(-20, isOverdriveN: false, (IReadOnlyCollection<int>)(object)weWrite).GetValueOrDefault() == -20 && !GpuTuneService.AmdPowerLedgerProof(null, isOverdriveN: true, (IReadOnlyCollection<int>)(object)weWrite).HasValue, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSn() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), weWrite) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSO());
		int[] array34 = AmdPowerCoolPhase.Ladder(-50);
		int[] array35 = GpuTuneService.AmdPowerValuesWeWrite(new AgentSettings(), 50, 0, coolRunWasCutShort: true);
		int[] array36 = GpuTuneService.AmdPowerValuesWeWrite(new AgentSettings(), 50, -30, coolRunWasCutShort: true);
		weWriteCalm = GpuTuneService.AmdPowerValuesWeWrite(new AgentSettings
		{
			GpuTuneAmdCoolPowerPct = -30
		}, 50, -50, coolRunWasCutShort: false);
		string value310 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSo();
		bool got16 = array34.SequenceEqual(new int[3] { -50, -25, -12 }) && array34.All((int r) => weWrite.Contains(r)) && GpuTuneService.AmdPowerLedgerProof(-25, isOverdriveN: true, (IReadOnlyCollection<int>)(object)weWrite).GetValueOrDefault() == -25 && GpuTuneService.AmdPowerLedgerProof(-12, isOverdriveN: true, (IReadOnlyCollection<int>)(object)weWrite).GetValueOrDefault() == -12 && !GpuTuneService.AmdPowerLedgerProof(null, isOverdriveN: true, (IReadOnlyCollection<int>)(object)weWrite).HasValue && array35.OrderBy((int x) => x).SequenceEqual(new int[1] { 50 }) && array36.OrderBy((int x) => x).SequenceEqual(new int[4] { -30, -15, -7, 50 }) && weWriteCalm.OrderBy((int x) => x).SequenceEqual(new int[2] { -30, 50 }) && array34.All((int r) => !GpuTuneService.AmdPowerLedgerProof(r, isOverdriveN: true, (IReadOnlyCollection<int>)(object)weWriteCalm).HasValue) && GpuTuneService.AmdCoolLadderRungs(coolRunWasCutShort: false, -50).Length == 0 && GpuTuneService.AmdCoolLadderRungs(coolRunWasCutShort: true, -50).SequenceEqual(array34) && GpuTuneService.AmdCoolLadderRungs(coolRunWasCutShort: true, null).Length == 0 && GpuTuneService.AmdCoolLadderMayBeStranded(tuneInProgress: true, tuneInProgressMem: false) && !GpuTuneService.AmdCoolLadderMayBeStranded(tuneInProgress: true, tuneInProgressMem: true) && !GpuTuneService.AmdCoolLadderMayBeStranded(tuneInProgress: false, tuneInProgressMem: false);
		handler = new DefaultInterpolatedStringHandler(139, 5);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSP());
		handler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), array34));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSp());
		handler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), weWrite));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSQ());
		handler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), array35));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSq());
		handler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), array36));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSR());
		handler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), weWriteCalm));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSr());
		F2(value310, got16, want: true, handler.ToStringAndClear());
		PfCard(1366, 2000, -50);
		pfLedger[9] = -50;
		amdPreflightPlan3 = PfPress();
		GpuTuneService.AmdPreflightPlan amdPreflightPlan30 = PfPress();
		num372 = pfCard[9];
		PfCard(1366, 2000, -25);
		pfLedger[9] = -25;
		amdPreflightPlan4 = PfPress();
		num373 = pfCard[9];
		pfSettings = new AgentSettings
		{
			GpuTuneInProgress = true
		};
		PfCard(1366, 2000, -50);
		pfLedger[9] = -50;
		amdPreflightPlan5 = PfPress();
		num374 = pfCard[9];
		pfSettings = new AgentSettings
		{
			GpuTuneInProgressMem = true,
			GpuTuneInProgress = true
		};
		PfCard(1366, 2000, -50);
		pfLedger[9] = -50;
		amdPreflightPlan6 = PfPress();
		pfSettings = new AgentSettings();
		value247 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSS();
		if (PfVerdict(amdPreflightPlan3, 9) == GpuTuneService.LeverOwnership.Foreign)
		{
			block = amdPreflightPlan3.Block;
			if (block.HasValue && block.GetValueOrDefault().Id == 9 && PfVerdict(amdPreflightPlan4, 9) == GpuTuneService.LeverOwnership.Foreign && num373 == -25 && amdPreflightPlan30.Ours.Any(((GpuTuneService.AmdPreflightJudged Lever, bool Consented) tuple89) => tuple89.Lever.Id == 9 && tuple89.Consented) && num372 == 0 && PfVerdict(amdPreflightPlan5, 9) == GpuTuneService.LeverOwnership.Ours && !amdPreflightPlan5.Block.HasValue && num374 == 0)
			{
				num375 = ((PfVerdict(amdPreflightPlan6, 9) == GpuTuneService.LeverOwnership.Foreign) ? 1 : 0);
				goto IL_21b15;
			}
		}
		num375 = 0;
		goto IL_21b15;
		IL_20b34:
		S4(value250, (byte)num381 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGx());
		value308 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGY();
		tuple115 = FanScanRules.ProbePair(71.0, 69.9, 86);
		if (tuple115.HasValue)
		{
			(int, int) valueOrDefault38 = tuple115.GetValueOrDefault();
			if (valueOrDefault38.Item1 == 30 && valueOrDefault38.Item2 == 90)
			{
				tuple115 = FanScanRules.ProbePair(71.0, 70.0, 86);
				if (tuple115.HasValue)
				{
					valueOrDefault38 = tuple115.GetValueOrDefault();
					if (valueOrDefault38.Item1 == 49)
					{
						num461 = ((valueOrDefault38.Item2 == 100) ? 1 : 0);
						goto IL_24d23;
					}
				}
				num461 = 0;
				goto IL_24d23;
			}
		}
		num461 = 0;
		goto IL_24d23;
		IL_218a0:
		S4(value303, (byte)num459 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGq());
		value290 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aGR();
		tuple115 = FanScanRules.ProbePair(78.0, 56.0, 86);
		if (tuple115.HasValue)
		{
			(int, int) valueOrDefault39 = tuple115.GetValueOrDefault();
			if (valueOrDefault39.Item1 == 30 && valueOrDefault39.Item2 == 90)
			{
				tuple115 = FanScanRules.ProbePair(78.1, 56.0, 86);
				if (tuple115.HasValue)
				{
					valueOrDefault39 = tuple115.GetValueOrDefault();
					if (valueOrDefault39.Item1 == 56)
					{
						num446 = ((valueOrDefault39.Item2 == 100) ? 1 : 0);
						goto IL_26039;
					}
				}
				num446 = 0;
				goto IL_26039;
			}
		}
		num446 = 0;
		goto IL_26039;
		IL_258d3:
		S4(value234, (byte)num359 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHD());
		S4(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHd(), GpuFanCurveService.RetryKickPct(40) == 60 && GpuFanCurveService.RetryKickPct(57) == 67 && GpuFanCurveService.RetryKickPct(95) == 100 && GpuFanCurveService.ProbeRetryTiming.KickPct < 67, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHE());
		value269 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHe();
		tuple149 = FanScanRules.StallStepUp(60, 80, 90.0, 0);
		flag59 = tuple149.HasValue;
		if (!flag59)
		{
			goto IL_20eb0;
		}
		if (flag59)
		{
			(int, int) valueOrDefault40 = tuple149.GetValueOrDefault();
			if (valueOrDefault40.Item1 != 70 || valueOrDefault40.Item2 != 100)
			{
				goto IL_20eb0;
			}
		}
		num387 = ((!FanScanRules.StallStepUp(70, 100, null, 0).HasValue) ? 1 : 0);
		goto IL_21d7e;
		IL_219a3:
		handler = new DefaultInterpolatedStringHandler(31, 3);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arp());
		GpuTuneService.AmdPreflightPlan amdPreflightPlan31;
		handler.AppendFormatted(PfIds(amdPreflightPlan31));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arQ());
		GpuTuneService.AmdPreflightPlan amdPreflightPlan32;
		handler.AppendFormatted(PfIds(amdPreflightPlan32));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arq());
		GpuTuneService.AmdPreflightPlan amdPreflightPlan33;
		handler.AppendFormatted(PfIds(amdPreflightPlan33));
		string value311;
		int num462;
		F2(value311, (byte)num462 != 0, want: true, handler.ToStringAndClear());
		PfCard(1435, 2000, 0);
		amdPreflightPlan11 = PfPress();
		amdPreflightPlan12 = PfPress(memRun: true);
		amdPreflightPlan13 = PfPress();
		value262 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arR();
		block = amdPreflightPlan11.Block;
		if (block.HasValue && block.GetValueOrDefault().Id == 0 && !amdPreflightPlan12.Block.HasValue)
		{
			string[] armed = amdPreflightPlan12.Armed;
			handler = new DefaultInterpolatedStringHandler(5, 1);
			handler.AppendFormatted(0);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arm());
			if (armed.Contains(handler.ToStringAndClear()) && !amdPreflightPlan13.Block.HasValue && amdPreflightPlan13.Ours.Count == 1)
			{
				num400 = (amdPreflightPlan13.Ours[0].Consented ? 1 : 0);
				goto IL_214e8;
			}
		}
		num400 = 0;
		goto IL_214e8;
		IL_1ddce:
		handler = new DefaultInterpolatedStringHandler(26, 3);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arK());
		handler.AppendFormatted(PfIds(amdPreflightPlan24));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aro());
		handler.AppendFormatted(PfIds(amdPreflightPlan25));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arL());
		handler.AppendFormatted(PfIds(amdPreflightPlan26));
		F2(value301, (byte)num456 != 0, want: true, handler.ToStringAndClear());
		PfCard(1435, 2000, 50);
		amdPreflightPlan31 = PfPress(memRun: false, readOnly: true);
		amdPreflightPlan32 = PfPress(memRun: false, readOnly: true);
		amdPreflightPlan33 = PfPress();
		value311 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.arP();
		block = amdPreflightPlan31.Block;
		if (block.HasValue && block.GetValueOrDefault().Id == 0)
		{
			block = amdPreflightPlan32.Block;
			if (block.HasValue && block.GetValueOrDefault().Id == 0 && amdPreflightPlan31.Armed.Length == 0 && amdPreflightPlan32.Armed.Length == 0)
			{
				block = amdPreflightPlan33.Block;
				if (block.HasValue && block.GetValueOrDefault().Id == 0 && pfCard[0] == 1435)
				{
					num462 = ((pfCard[9] == 50) ? 1 : 0);
					goto IL_219a3;
				}
			}
		}
		num462 = 0;
		goto IL_219a3;
		IL_23c8f:
		num358 = 0;
		goto IL_1dc8c;
		static GpuInfo.AdapterCandidate A(string description, uint ven, double dedGb, double sharedGb, bool sw = false)
		{
			return new GpuInfo.AdapterCandidate(description, ven, (ulong)(dedGb * 1024.0 * 1024.0 * 1024.0), (ulong)(sharedGb * 1024.0 * 1024.0 * 1024.0), sw, 0u, 0u, 0L);
		}
		static bool Applicable(bool held, bool isAmd = false, int amdUv = 0, bool recipeKill = false)
		{
			return HardwareOptimizationService.GpuTuneApplicableCore(suite: true, held, recipeKill, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), isAmd, isAmd, !isAmd, 0, (!isAmd) ? 1950 : 0, 0, amdUv);
		}
		static int ApplyOrDrop(int finalOff, double gain)
		{
			if (!(gain <= -1.0))
			{
				return finalOff;
			}
			return 0;
		}
		int Arg(int num198, int def)
		{
			if (args.Length <= num198 || !int.TryParse(args[num198], out var result68))
			{
				return def;
			}
			return result68;
		}
		void B(string value76, bool flag57, bool want, string value77)
		{
			bool flag170 = flag57 == want;
			if (!flag170)
			{
				tpFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler60 = new DefaultInterpolatedStringHandler(14, 5);
			defaultInterpolatedStringHandler60.AppendFormatted<string>(flag170 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler60.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler60.AppendFormatted<string>(value76, -40);
			defaultInterpolatedStringHandler60.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler60.AppendFormatted(flag57, -6);
			defaultInterpolatedStringHandler60.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler60.AppendFormatted(want, -6);
			defaultInterpolatedStringHandler60.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler60.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler60.ToStringAndClear());
		}
		void B2(string value76, string text97, string want, string value77)
		{
			bool flag165 = text97 == want;
			if (!flag165)
			{
				bFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler51 = new DefaultInterpolatedStringHandler(14, 5);
			defaultInterpolatedStringHandler51.AppendFormatted<string>(flag165 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler51.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler51.AppendFormatted<string>(value76, -28);
			defaultInterpolatedStringHandler51.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler51.AppendFormatted<string>(text97, -18);
			defaultInterpolatedStringHandler51.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler51.AppendFormatted<string>(want, -18);
			defaultInterpolatedStringHandler51.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler51.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler51.ToStringAndClear());
		}
		static HotkeyRules.Binding B3(uint mod, uint vk)
		{
			return new HotkeyRules.Binding(mod, vk);
		}
		void B4(string value76, bool flag57, bool want, string value77)
		{
			bool flag134 = flag57 == want;
			if (!flag134)
			{
				vFails2++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler17 = new DefaultInterpolatedStringHandler(22, 5);
			defaultInterpolatedStringHandler17.AppendFormatted<string>(flag134 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler17.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler17.AppendFormatted<string>(value76, -32);
			defaultInterpolatedStringHandler17.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler17.AppendFormatted(flag57, -5);
			defaultInterpolatedStringHandler17.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGo());
			defaultInterpolatedStringHandler17.AppendFormatted(want, -5);
			defaultInterpolatedStringHandler17.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qL());
			defaultInterpolatedStringHandler17.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler17.ToStringAndClear());
		}
		static bool Blocks(long capMb, int engineMb, long availMb)
		{
			return ReplayBufferService.RamGateBlocks(capMb * 1048576, engineMb, availMb * 1048576);
		}
		static bool BoundaryUnknown(int lastClean, int lastTried, int step, int sweepMax)
		{
			if (lastClean > 0 && lastClean == lastTried)
			{
				return lastTried + step > sweepMax;
			}
			return false;
		}
		void C(string text97, bool flag56, bool want)
		{
			if (flag56 == want)
			{
				p35++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azy() + text97);
			}
			else
			{
				f++;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler66 = new DefaultInterpolatedStringHandler(15, 3);
				defaultInterpolatedStringHandler66.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azZ());
				defaultInterpolatedStringHandler66.AppendFormatted(text97);
				defaultInterpolatedStringHandler66.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vg());
				defaultInterpolatedStringHandler66.AppendFormatted(flag56);
				defaultInterpolatedStringHandler66.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAa());
				defaultInterpolatedStringHandler66.AppendFormatted(want);
				defaultInterpolatedStringHandler66.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				Console.WriteLine(defaultInterpolatedStringHandler66.ToStringAndClear());
			}
		}
		void C2(string value76, bool flag57, bool want, string value77)
		{
			bool flag167 = flag57 == want;
			if (!flag167)
			{
				cFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler57 = new DefaultInterpolatedStringHandler(14, 5);
			defaultInterpolatedStringHandler57.AppendFormatted<string>(flag167 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler57.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler57.AppendFormatted<string>(value76, -30);
			defaultInterpolatedStringHandler57.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler57.AppendFormatted(flag57, -5);
			defaultInterpolatedStringHandler57.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler57.AppendFormatted(want, -5);
			defaultInterpolatedStringHandler57.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler57.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler57.ToStringAndClear());
		}
		void C2S(string value76, string text97, string want, string value77)
		{
			bool flag166 = text97 == want;
			if (!flag166)
			{
				cFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler56 = new DefaultInterpolatedStringHandler(14, 5);
			defaultInterpolatedStringHandler56.AppendFormatted<string>(flag166 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler56.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler56.AppendFormatted<string>(value76, -38);
			defaultInterpolatedStringHandler56.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler56.AppendFormatted<string>(text97, -16);
			defaultInterpolatedStringHandler56.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler56.AppendFormatted<string>(want, -16);
			defaultInterpolatedStringHandler56.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler56.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler56.ToStringAndClear());
		}
		void CJ(string name166, string stored, string currentSig, bool known, string? validated, string want, string wantWhy, string why18)
		{
			GpuTuneService.CalibJudgement calibJudgement = GpuTuneService.JudgeCalibrationWhy(stored, currentSig, known, validated);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler52 = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler52.AppendFormatted(calibJudgement.Verdict);
			defaultInterpolatedStringHandler52.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler52.AppendFormatted(calibJudgement.Why);
			C2S(name166, defaultInterpolatedStringHandler52.ToStringAndClear(), want + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + wantWhy, why18);
		}
		static int Cap(int recipeKhz)
		{
			return ClockScanRules.SafetyCap(recipeKhz);
		}
		static int Ceil(bool ans, int drv, int rec)
		{
			return ClockScanRules.Ceiling(ans, drv, rec);
		}
		void Check(string text97, object? obj18, object? want)
		{
			if (object.Equals(obj18?.ToString(), want?.ToString()))
			{
				pass2++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azy() + text97);
			}
			else
			{
				fail++;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler65 = new DefaultInterpolatedStringHandler(15, 3);
				defaultInterpolatedStringHandler65.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azZ());
				defaultInterpolatedStringHandler65.AppendFormatted(text97);
				defaultInterpolatedStringHandler65.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vg());
				defaultInterpolatedStringHandler65.AppendFormatted<object>(obj18);
				defaultInterpolatedStringHandler65.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAa());
				defaultInterpolatedStringHandler65.AppendFormatted<object>(want);
				defaultInterpolatedStringHandler65.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				Console.WriteLine(defaultInterpolatedStringHandler65.ToStringAndClear());
			}
		}
		void Check2(string name, object got, object want)
		{
			if (object.Equals(got?.ToString(), want?.ToString()))
			{
				pass3++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azy() + name);
			}
			else
			{
				fail2++;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler64 = new DefaultInterpolatedStringHandler(15, 3);
				defaultInterpolatedStringHandler64.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azZ());
				defaultInterpolatedStringHandler64.AppendFormatted(name);
				defaultInterpolatedStringHandler64.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vg());
				defaultInterpolatedStringHandler64.AppendFormatted<object>(got);
				defaultInterpolatedStringHandler64.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAa());
				defaultInterpolatedStringHandler64.AppendFormatted<object>(want);
				defaultInterpolatedStringHandler64.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				Console.WriteLine(defaultInterpolatedStringHandler64.ToStringAndClear());
			}
		}
		void Check3(string value76, bool flag56)
		{
			if (!flag56)
			{
				rFails3++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler15 = new DefaultInterpolatedStringHandler(2, 2);
			defaultInterpolatedStringHandler15.AppendFormatted<string>(flag56 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler15.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler15.AppendFormatted(value76);
			Console.WriteLine(defaultInterpolatedStringHandler15.ToStringAndClear());
		}
		(double Diff, double Luma) Compare(string filename, string filename2)
		{
			using Bitmap bitmap4 = new Bitmap(filename);
			using Bitmap bitmap5 = new Bitmap(filename2);
			double num475 = 0.0;
			double num476 = 0.0;
			int num477 = 0;
			for (int num478 = card.Top - mon.Top + 8; num478 < Math.Min(card.Bottom - mon.Top - 8, bitmap4.Height); num478 += 3)
			{
				for (int num479 = card.Left - mon.Left + 8; num479 < Math.Min(card.Right - mon.Left - 8, bitmap4.Width); num479 += 3)
				{
					Color pixel2 = bitmap4.GetPixel(num479, num478);
					Color pixel3 = bitmap5.GetPixel(num479, num478);
					num475 += (double)(Math.Abs(pixel2.R - pixel3.R) + Math.Abs(pixel2.G - pixel3.G) + Math.Abs(pixel2.B - pixel3.B));
					num476 += (double)(pixel3.R + pixel3.G + pixel3.B);
					num477++;
				}
			}
			return (num477 > 0) ? (Diff: num475 / (double)num477, Luma: num476 / (double)num477 / 3.0) : (Diff: 0.0, Luma: 0.0);
		}
		static bool CountsAsStrike(RunMarkerService.PreviousOutcome outcome7, string liveProfile)
		{
			return GpuTuneService.JudgeCrashStrike(liveProfile, new GpuTuneService.PreviousDeath(outcome7, RunMarkerService.MachineDeath.Unknown, 0L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())) == GpuTuneService.StrikeVerdict.Strike;
		}
		bool CrashSweep()
		{
			int value312;
			int value313;
			bool flag126 = GpuTuneService.AmdCrashSweepResetsPower(pfSettings, isOverdriveN: true, PfRange(9), pfLedger.TryGetValue(9, out value312) ? new int?(value312) : null, pfCard.TryGetValue(9, out value313) ? new int?(value313) : null, 0, GpuTuneService.AmdCoolLadderMayBeStranded(pfSettings.GpuTuneInProgress, pfSettings.GpuTuneInProgressMem));
			int[] array37 = (flag126 ? new int[4] { 0, 8, 37, 9 } : new int[3] { 0, 8, 37 });
			foreach (int num464 in array37)
			{
				pfCard[num464] = PfRange(num464).Default;
			}
			return flag126;
		}
		void CrashmemT146Rows()
		{
			CJ(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAD(), known: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAF());
			CJ(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAg(), known: false, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAH());
			CJ(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAi(), known: false, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAJ());
			CJ(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAk(), known: false, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAL());
			CJ(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAD(), known: false, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAM());
			CJ(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAN(), known: true, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAO());
			CJ(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAc(), known: true, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAP());
			CJ(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAq(), known: true, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAr());
			CJ(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAT(), known: true, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAt());
			CJ(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAV(), known: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAW());
			CJ(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAV(), known: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAx());
			CJ(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAV(), known: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAz());
			CJ(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAV(), known: true, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Baa());
			CJ(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bab(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaC(), known: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bac(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bad());
			CJ(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bae(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaF(), known: true, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Baf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaG());
			CJ(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bag(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bah(), known: true, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bai());
			CJ(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Baj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaK(), known: true, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Baf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bak());
			CJ(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Baj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Baj(), known: true, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bal());
			List<(string Host, string Want, string Got)> source9 = new(string, string, string, string)[26]
			{
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bam(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCJ()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ban(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bao(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCJ()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Baj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCd()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bap(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Baq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCJ()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Baj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCd()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bar(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bas(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCM()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bat(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAE()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAE()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCd()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bau(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAE()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAE()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bav(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bae(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCd()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Baw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAE()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bax(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bay(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCM()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCM()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Baz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAE()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCM()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAE()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAE()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCM()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAE()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCd()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCM()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCM()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAE()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bab(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCM())
			}.Select(((string Host, string Stored, string Cur, string Want) tuple89) => (Host: tuple89.Host, Want: tuple89.Want, Got: GpuTuneService.JudgeCalibrationWhy(tuple89.Stored, tuple89.Cur, GpuIdentity.Known(tuple89.Cur), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyd()).Verdict.ToString())).ToList();
			List<string> list81 = source9.Where<(string, string, string)>(((string Host, string Want, string Got) tuple89) => tuple89.Got != tuple89.Want).Select<(string, string, string), string>(delegate((string Host, string Want, string Got) tuple89)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler55 = new DefaultInterpolatedStringHandler(2, 3);
				defaultInterpolatedStringHandler55.AppendFormatted(tuple89.Host);
				defaultInterpolatedStringHandler55.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
				defaultInterpolatedStringHandler55.AppendFormatted(tuple89.Got);
				defaultInterpolatedStringHandler55.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyE());
				defaultInterpolatedStringHandler55.AppendFormatted(tuple89.Want);
				return defaultInterpolatedStringHandler55.ToStringAndClear();
			}).ToList();
			string text221 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), (from tuple89 in source9
				group tuple89 by tuple89.Got).OrderBy<IGrouping<string, (string, string, string)>, string>((IGrouping<string, (string Host, string Want, string Got)> g) => g.Key, StringComparer.Ordinal).Select(delegate(IGrouping<string, (string Host, string Want, string Got)> g)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler54 = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler54.AppendFormatted(g.Key);
				defaultInterpolatedStringHandler54.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz());
				defaultInterpolatedStringHandler54.AppendFormatted(g.Count());
				return defaultInterpolatedStringHandler54.ToStringAndClear();
			}));
			C2S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBI(), (list81.Count == 0) ? text221 : string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list81), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBJ());
			string[] array45 = new string[104]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBj(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBK(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBk(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBL(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBl(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBM(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBm(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBN(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBn(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBO(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBo(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBP(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBp(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBQ(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBq(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBR(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBr(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBS(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBs(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBT(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBt(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBU(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBu(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBV(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBv(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBW(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBw(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBX(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBx(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBY(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBy(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBZ(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBz(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbA(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bba(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbB(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbb(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbC(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbc(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbD(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbd(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbE(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbe(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbF(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbf(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbG(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbg(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbH(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbh(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbI(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbi(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbJ(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbj(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbK(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbk(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbL(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbl(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbM(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbm(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbN(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbn(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbO(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbo(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbP(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbp(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbQ(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbq(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbR(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbr(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbS(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbs(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbT(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbt(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbU(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbu(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbV(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbv(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbW(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbw(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbX(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbx(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbY(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bby(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbZ(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbz(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCA(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCa(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCB(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCb(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCC(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCc(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCD(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCd(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCE(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCe(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCF(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCf(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCG(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCg(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCH(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCh(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCI(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCi()
			};
			List<string> values = array45.Where((string n) => !GpuIdentity.Known(n)).ToList();
			string value320 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCJ();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler53 = new DefaultInterpolatedStringHandler(18, 2);
			defaultInterpolatedStringHandler53.AppendFormatted(array45.Length);
			defaultInterpolatedStringHandler53.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCj());
			defaultInterpolatedStringHandler53.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCK(), values));
			defaultInterpolatedStringHandler53.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
			C2S(value320, defaultInterpolatedStringHandler53.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCL());
		}
		void D(string value76, GameTrackerService.GfxVerdict verdict, double cover, bool want, string value77)
		{
			bool flag156 = GameTrackerService.AcceptWindowed(verdict, cover);
			bool flag157 = flag156 == want;
			if (!flag157)
			{
				dFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler39 = new DefaultInterpolatedStringHandler(14, 5);
			defaultInterpolatedStringHandler39.AppendFormatted<string>(flag157 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler39.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler39.AppendFormatted<string>(value76, -30);
			defaultInterpolatedStringHandler39.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler39.AppendFormatted(flag156, -6);
			defaultInterpolatedStringHandler39.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler39.AppendFormatted(want, -6);
			defaultInterpolatedStringHandler39.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler39.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler39.ToStringAndClear());
		}
		double D2(int num198, double def)
		{
			if (args.Length <= num198 || !double.TryParse(args[num198], NumberStyles.Float, CultureInfo.InvariantCulture, out var result65))
			{
				return def;
			}
			return result65;
		}
		double D3(int num198, double def)
		{
			if (args.Length <= num198 || !double.TryParse(args[num198], NumberStyles.Float, CultureInfo.InvariantCulture, out var result63))
			{
				return def;
			}
			return result63;
		}
		void D4(string value76, VramDebtVerdict vramDebtVerdict, VramDebtVerdict want, string value77)
		{
			bool flag128 = vramDebtVerdict == want;
			if (!flag128)
			{
				mFails2++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler8 = new DefaultInterpolatedStringHandler(15, 5);
			defaultInterpolatedStringHandler8.AppendFormatted<string>(flag128 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler8.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler8.AppendFormatted<string>(value76, -38);
			defaultInterpolatedStringHandler8.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler8.AppendFormatted(vramDebtVerdict, -11);
			defaultInterpolatedStringHandler8.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler8.AppendFormatted(want, -11);
			defaultInterpolatedStringHandler8.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler8.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler8.ToStringAndClear());
		}
		void DN(string value76, string text97, string want, string value77)
		{
			bool flag146 = text97 == want;
			if (!flag146)
			{
				pFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler29 = new DefaultInterpolatedStringHandler(18, 5);
			defaultInterpolatedStringHandler29.AppendFormatted<string>(flag146 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler29.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler29.AppendFormatted<string>(value76, -26);
			defaultInterpolatedStringHandler29.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDY());
			defaultInterpolatedStringHandler29.AppendFormatted(text97);
			defaultInterpolatedStringHandler29.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDy());
			defaultInterpolatedStringHandler29.AppendFormatted(want);
			defaultInterpolatedStringHandler29.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vz());
			defaultInterpolatedStringHandler29.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler29.ToStringAndClear());
		}
		void E(string value76, int atDefault, int atLevel3, int shippedToday, string value77)
		{
			bool flag136 = atLevel3 == shippedToday && Math.Abs(atDefault) <= Math.Abs(shippedToday);
			if (!flag136)
			{
				vFails2++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler19 = new DefaultInterpolatedStringHandler(29, 6);
			defaultInterpolatedStringHandler19.AppendFormatted<string>(flag136 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler19.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler19.AppendFormatted<string>(value76, -32);
			defaultInterpolatedStringHandler19.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGp());
			defaultInterpolatedStringHandler19.AppendFormatted(atDefault, 8);
			defaultInterpolatedStringHandler19.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler19.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGQ());
			defaultInterpolatedStringHandler19.AppendFormatted(atLevel3, 8);
			defaultInterpolatedStringHandler19.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGq());
			defaultInterpolatedStringHandler19.AppendFormatted(shippedToday, 8);
			defaultInterpolatedStringHandler19.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zb());
			defaultInterpolatedStringHandler19.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler19.ToStringAndClear());
		}
		double E2(int num198, double def)
		{
			if (args.Length <= num198 || !double.TryParse(args[num198], NumberStyles.Float, CultureInfo.InvariantCulture, out var result64))
			{
				return def;
			}
			return result64;
		}
		void EC(string text97, bool flag56)
		{
			if (flag56)
			{
				ePass++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azy() + text97);
			}
			else
			{
				eFail++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azZ() + text97);
			}
		}
		void F(string value76, string line, bool wantOk, string wantVal, string value77)
		{
			string[] array44 = FpsMonitorService.StripEtwStatus(line).Split(',');
			string text218 = ((array44.Length > 8) ? array44[8] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDU());
			double result69;
			bool flag153 = double.TryParse(text218, NumberStyles.Float, CultureInfo.InvariantCulture, out result69) && result69 > 0.0;
			bool flag154 = flag153 == wantOk && (wantVal.Length == 0 || text218.StartsWith(wantVal, StringComparison.Ordinal));
			if (!flag154)
			{
				fFails2++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler37 = new DefaultInterpolatedStringHandler(21, 5);
			defaultInterpolatedStringHandler37.AppendFormatted<string>(flag154 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler37.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler37.AppendFormatted<string>(value76, -26);
			defaultInterpolatedStringHandler37.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDu());
			defaultInterpolatedStringHandler37.AppendFormatted(flag153, -5);
			defaultInterpolatedStringHandler37.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDV());
			defaultInterpolatedStringHandler37.AppendFormatted((text218.Length > 22) ? (text218.Substring(0, 22) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDv()) : text218);
			defaultInterpolatedStringHandler37.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDW());
			defaultInterpolatedStringHandler37.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler37.ToStringAndClear());
		}
		void F2(string value76, bool got, bool want, string value77)
		{
			bool flag130 = got == want;
			if (!flag130)
			{
				mFails2++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler12 = new DefaultInterpolatedStringHandler(19, 5);
			defaultInterpolatedStringHandler12.AppendFormatted<string>(flag130 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler12.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler12.AppendFormatted<string>(value76, -26);
			defaultInterpolatedStringHandler12.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler12.AppendFormatted(got, -5);
			defaultInterpolatedStringHandler12.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler12.AppendFormatted(want, -5);
			defaultInterpolatedStringHandler12.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qL());
			defaultInterpolatedStringHandler12.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler12.ToStringAndClear());
		}
		void FangateT146Rows()
		{
			List<(string Host, string Want, string Got)> source6 = new(string, string, string, string)[53]
			{
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ban(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCq()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bby(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCW()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bby(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bca(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bcb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bcc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bcd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bce(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bcf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bcg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bch(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCW()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bci(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bcj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bby(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bck(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bby(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bcl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bcm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bcn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bco(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bcp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bcq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bcq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bcr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bcs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bcq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bct(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bcu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bcv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bcw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bcx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bcy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCW()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bcz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCW()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bby(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bcq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCW()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo()),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo())
			}.Select(((string Host, string Stored, string Cur, string Want) tuple89) => (Host: tuple89.Host, Want: tuple89.Want, Got: GpuIdentity.JudgeFanScan(tuple89.Stored, tuple89.Cur, GpuIdentity.Known(tuple89.Cur)).Act.ToString())).ToList();
			List<string> list77 = source6.Where<(string, string, string)>(((string Host, string Want, string Got) tuple89) => tuple89.Got != tuple89.Want).Select<(string, string, string), string>(delegate((string Host, string Want, string Got) tuple89)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(2, 3);
				defaultInterpolatedStringHandler4.AppendFormatted(tuple89.Host);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
				defaultInterpolatedStringHandler4.AppendFormatted(tuple89.Got);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyE());
				defaultInterpolatedStringHandler4.AppendFormatted(tuple89.Want);
				return defaultInterpolatedStringHandler4.ToStringAndClear();
			}).ToList();
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDh() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), from g in (from tuple89 in source6
					group tuple89 by tuple89.Got).OrderBy<IGrouping<string, (string, string, string)>, string>((IGrouping<string, (string Host, string Want, string Got)> g) => g.Key, StringComparer.Ordinal)
				select g.Key + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz() + g.Count()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY(), list77.Count == 0, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDI() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list77));
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDi(), Fs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcI(), known: false) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCW(), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDJ());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDj(), Fs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bcy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), known: false) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCW(), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDK());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDk(), Fs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbq(), known: true) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCo(), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDL());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDl(), Fs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCQ(), known: true) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCq(), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDM());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDm(), Fs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBO(), known: true) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCq(), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDN());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDn(), Fs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDo(), known: true) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCW(), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDP());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDp(), GpuFanCurveService.FloorsBelongToAnotherCard(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCQ(), currentKnown: true), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDQ());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDq(), GpuFanCurveService.FloorsBelongToAnotherCard(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bbq(), currentKnown: true), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDR());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDr(), GpuFanCurveService.FloorsBelongToAnotherCard(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BbO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BcI(), currentKnown: false), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDS());
			G(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDs(), GpuFanCurveService.FloorsBelongToAnotherCard(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDo(), currentKnown: true), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDT());
		}
		static long FirstStall(List<(long AtMs, double? Pct, double? Rpm)> list38, bool pctFallback)
		{
			for (int num465 = 1; num465 <= list38.Count; num465++)
			{
				if (FanScanRules.ProbeFanStalled(list38.Take(num465).ToList(), pctFallback).GetValueOrDefault())
				{
					return list38[num465 - 1].AtMs;
				}
			}
			return -1L;
		}
		static string Fs(string stored, string current22, bool known)
		{
			return GpuIdentity.JudgeFanScan(stored, current22, known).Act.ToString();
		}
		void G(string value76, bool flag57, bool want, string value77)
		{
			bool flag162 = flag57 == want;
			if (!flag162)
			{
				fFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler47 = new DefaultInterpolatedStringHandler(14, 5);
			defaultInterpolatedStringHandler47.AppendFormatted<string>(flag162 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler47.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler47.AppendFormatted<string>(value76, -28);
			defaultInterpolatedStringHandler47.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler47.AppendFormatted(flag57, -5);
			defaultInterpolatedStringHandler47.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler47.AppendFormatted(want, -5);
			defaultInterpolatedStringHandler47.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler47.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler47.ToStringAndClear());
		}
		void G2(string value76, bool flag56, string value77)
		{
			if (!flag56)
			{
				gFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler43 = new DefaultInterpolatedStringHandler(3, 3);
			defaultInterpolatedStringHandler43.AppendFormatted<string>(flag56 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler43.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler43.AppendFormatted<string>(value76, -34);
			defaultInterpolatedStringHandler43.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler43.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler43.ToStringAndClear());
		}
		bool G3(string range, DateTime to)
		{
			return MainWindow.RangeHasNow(range, to, today);
		}
		void G4(string value76, string text97, string want, string value77)
		{
			bool flag138 = text97 == want;
			if (!flag138)
			{
				gFails2++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler21 = new DefaultInterpolatedStringHandler(20, 5);
			defaultInterpolatedStringHandler21.AppendFormatted<string>(flag138 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler21.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler21.AppendFormatted<string>(value76, -34);
			defaultInterpolatedStringHandler21.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDY());
			defaultInterpolatedStringHandler21.AppendFormatted(text97);
			defaultInterpolatedStringHandler21.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDy());
			defaultInterpolatedStringHandler21.AppendFormatted(want);
			defaultInterpolatedStringHandler21.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDW());
			defaultInterpolatedStringHandler21.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler21.ToStringAndClear());
		}
		string Grab(string src, string value76, string text98)
		{
			string text222 = Path.Combine(dir, src + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw() + text98 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uy());
			try
			{
				File.Delete(text222);
			}
			catch
			{
			}
			string ffmpegExe = ff;
			string text223 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azX();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler68 = new DefaultInterpolatedStringHandler(66, 2);
			defaultInterpolatedStringHandler68.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azx());
			defaultInterpolatedStringHandler68.AppendFormatted(value76);
			defaultInterpolatedStringHandler68.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azY());
			defaultInterpolatedStringHandler68.AppendFormatted(text222);
			defaultInterpolatedStringHandler68.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
			FfmpegRunner.RunAsync(ffmpegExe, text223 + defaultInterpolatedStringHandler68.ToStringAndClear(), 15000).GetAwaiter().GetResult();
			if (!File.Exists(text222))
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			return text222;
		}
		void H(string value76, bool flag56, string value77)
		{
			if (!flag56)
			{
				hFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler10 = new DefaultInterpolatedStringHandler(3, 3);
			defaultInterpolatedStringHandler10.AppendFormatted<string>(flag56 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler10.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler10.AppendFormatted<string>(value76, -30);
			defaultInterpolatedStringHandler10.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler10.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler10.ToStringAndClear());
		}
		static string Host(ApiRole r)
		{
			return ServerEndpointService.HostOf(ServerEndpointService.CurrentUrl(r));
		}
		void I(string value76, bool flag57, bool want, string value77)
		{
			bool flag168 = flag57 == want;
			if (!flag168)
			{
				iFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler58 = new DefaultInterpolatedStringHandler(14, 5);
			defaultInterpolatedStringHandler58.AppendFormatted<string>(flag168 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler58.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler58.AppendFormatted<string>(value76, -30);
			defaultInterpolatedStringHandler58.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler58.AppendFormatted(flag57, -5);
			defaultInterpolatedStringHandler58.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler58.AppendFormatted(want, -5);
			defaultInterpolatedStringHandler58.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler58.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler58.ToStringAndClear());
		}
		void I2(string value76, int num198, int want, string value77)
		{
			bool flag148 = num198 == want;
			if (!flag148)
			{
				pFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler32 = new DefaultInterpolatedStringHandler(14, 5);
			defaultInterpolatedStringHandler32.AppendFormatted<string>(flag148 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler32.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler32.AppendFormatted<string>(value76, -26);
			defaultInterpolatedStringHandler32.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler32.AppendFormatted(num198, -8);
			defaultInterpolatedStringHandler32.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler32.AppendFormatted(want, -8);
			defaultInterpolatedStringHandler32.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler32.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler32.ToStringAndClear());
		}
		void IDN(string value76, GpuInfo.Identity identity, string want, string value77)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler26 = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler26.AppendFormatted(identity.State);
			defaultInterpolatedStringHandler26.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			defaultInterpolatedStringHandler26.AppendFormatted(identity.Signature);
			string text215 = defaultInterpolatedStringHandler26.ToStringAndClear();
			bool flag143 = text215 == want;
			if (!flag143)
			{
				pFails++;
			}
			defaultInterpolatedStringHandler26 = new DefaultInterpolatedStringHandler(18, 5);
			defaultInterpolatedStringHandler26.AppendFormatted<string>(flag143 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler26.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler26.AppendFormatted<string>(value76, -26);
			defaultInterpolatedStringHandler26.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDY());
			defaultInterpolatedStringHandler26.AppendFormatted(text215);
			defaultInterpolatedStringHandler26.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDy());
			defaultInterpolatedStringHandler26.AppendFormatted(want);
			defaultInterpolatedStringHandler26.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vz());
			defaultInterpolatedStringHandler26.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler26.ToStringAndClear());
		}
		void J(string value76, GpuTuneService.LeverOwnership leverOwnership, GpuTuneService.LeverOwnership want, string value77)
		{
			bool flag129 = leverOwnership == want;
			if (!flag129)
			{
				mFails2++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler11 = new DefaultInterpolatedStringHandler(15, 5);
			defaultInterpolatedStringHandler11.AppendFormatted<string>(flag129 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler11.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler11.AppendFormatted<string>(value76, -30);
			defaultInterpolatedStringHandler11.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler11.AppendFormatted(leverOwnership, -8);
			defaultInterpolatedStringHandler11.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler11.AppendFormatted(want, -8);
			defaultInterpolatedStringHandler11.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler11.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler11.ToStringAndClear());
		}
		float? KickAndRead(Func<float?> read)
		{
			health2.KickGpuSensors(1500);
			return read();
		}
		void L(string value76, GameTrackerService.Liveness liveness, GameTrackerService.Liveness want, string value77)
		{
			bool flag155 = liveness == want;
			if (!flag155)
			{
				dFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler38 = new DefaultInterpolatedStringHandler(14, 5);
			defaultInterpolatedStringHandler38.AppendFormatted<string>(flag155 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler38.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler38.AppendFormatted<string>(value76, -30);
			defaultInterpolatedStringHandler38.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler38.AppendFormatted(liveness, -8);
			defaultInterpolatedStringHandler38.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler38.AppendFormatted(want, -8);
			defaultInterpolatedStringHandler38.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler38.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler38.ToStringAndClear());
		}
		void L2(string value76, string text97, string want, string value77)
		{
			bool flag137 = text97 == want;
			if (!flag137)
			{
				lFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler20 = new DefaultInterpolatedStringHandler(20, 5);
			defaultInterpolatedStringHandler20.AppendFormatted<string>(flag137 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler20.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler20.AppendFormatted<string>(value76, -28);
			defaultInterpolatedStringHandler20.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDY());
			defaultInterpolatedStringHandler20.AppendFormatted(text97);
			defaultInterpolatedStringHandler20.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDy());
			defaultInterpolatedStringHandler20.AppendFormatted(want);
			defaultInterpolatedStringHandler20.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDW());
			defaultInterpolatedStringHandler20.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler20.ToStringAndClear());
		}
		static bool Landed(int? util, bool powerReadable, double p33, double p34)
		{
			if (!util.HasValue || util.GetValueOrDefault() >= 90)
			{
				return PowerLanded(powerReadable, p33, p34) != false;
			}
			return false;
		}
		static bool Legacy(bool paired, long tg, bool acct)
		{
			return LegacyReset.HasLegacyState(paired, tg, acct);
		}
		static int Loop(GpuFanCurveService.FanZones fanZones5, int val, double t)
		{
			return Math.Max(GpuFanCurveService.EvalCurve(fanZones5.Points, t), Math.Max(fanZones5.MinPct, val));
		}
		void LrCheck(string text97, bool flag56, bool want)
		{
			if (flag56 == want)
			{
				lrPass++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azy() + text97);
			}
			else
			{
				lrFail++;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler67 = new DefaultInterpolatedStringHandler(23, 3);
				defaultInterpolatedStringHandler67.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azZ());
				defaultInterpolatedStringHandler67.AppendFormatted(text97);
				defaultInterpolatedStringHandler67.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azz());
				defaultInterpolatedStringHandler67.AppendFormatted(flag56);
				defaultInterpolatedStringHandler67.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAA());
				defaultInterpolatedStringHandler67.AppendFormatted(want);
				defaultInterpolatedStringHandler67.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				Console.WriteLine(defaultInterpolatedStringHandler67.ToStringAndClear());
			}
		}
		static AgentSettings LvFix(int level, int l3Core, int l3AmdUv, bool odn, bool amd, int calib = 3, int recipeMax = 0, int l3UvOff = 0, int amdCoolDelta = 0, bool clearActives = false, bool? perfWithUv = null)
		{
			int level2 = GpuTuneService.EffectiveLevel(level, recipeMax);
			AgentSettings s7 = new AgentSettings
			{
				GpuTuneL3CoreKhz = l3Core,
				GpuTuneL3AmdUvMv = l3AmdUv,
				GpuTuneL3UvOffKhz = l3UvOff
			};
			(int, int, int, int, int) tuple183 = (clearActives ? (0, 0, 0, 0, 0) : GpuTuneService.DeriveLevelsFromSettings(s7, level2, odn));
			return new AgentSettings
			{
				GpuTuneL3CoreKhz = l3Core,
				GpuTuneL3AmdUvMv = l3AmdUv,
				GpuTuneL3UvOffKhz = l3UvOff,
				GpuTuneCalibLevel = calib,
				GpuTuneLevel = level,
				GpuTuneRecipeMaxLevel = recipeMax,
				GpuTuneOffsetKhz = tuple183.Item1,
				GpuTuneEffOffsetKhz = tuple183.Item2,
				GpuTuneAmdUvDeltaMv = tuple183.Item3,
				GpuTuneAmdPerfWithUv = (perfWithUv ?? (amd && l3AmdUv < 0)),
				GpuTuneAmdCoolDeltaMhz = amdCoolDelta
			};
		}
		void M(string value76, Rectangle rectangle3, Rectangle want, string value77)
		{
			bool flag158 = rectangle3 == want;
			if (!flag158)
			{
				mFails++;
			}
			Func<Rectangle, string> func55 = delegate(Rectangle r)
			{
				if (r == A2)
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBp();
				}
				return (r == B5) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrG() : r.ToString();
			};
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler40 = new DefaultInterpolatedStringHandler(14, 5);
			defaultInterpolatedStringHandler40.AppendFormatted<string>(flag158 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler40.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler40.AppendFormatted<string>(value76, -32);
			defaultInterpolatedStringHandler40.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler40.AppendFormatted<string>(func55(rectangle3), -3);
			defaultInterpolatedStringHandler40.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler40.AppendFormatted<string>(func55(want), -3);
			defaultInterpolatedStringHandler40.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler40.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler40.ToStringAndClear());
		}
		void M2(string value76, int num198, int want, string value77)
		{
			bool flag131 = num198 == want;
			if (!flag131)
			{
				mFails2++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler13 = new DefaultInterpolatedStringHandler(24, 5);
			defaultInterpolatedStringHandler13.AppendFormatted<string>(flag131 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler13.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler13.AppendFormatted<string>(value76, -26);
			defaultInterpolatedStringHandler13.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bft());
			defaultInterpolatedStringHandler13.AppendFormatted(num198 / 1000);
			defaultInterpolatedStringHandler13.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfU());
			defaultInterpolatedStringHandler13.AppendFormatted(want / 1000);
			defaultInterpolatedStringHandler13.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfu());
			defaultInterpolatedStringHandler13.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler13.ToStringAndClear());
		}
		void MB(string value76, (float? BaseP, float? BaseT, string Basis) tuple89, (float? P, float? T, string B) want, string value77)
		{
			bool flag132 = tuple89.BaseP.Equals(want.P) && tuple89.BaseT.Equals(want.T) && tuple89.Basis == want.B;
			if (!flag132)
			{
				fails3++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler14 = new DefaultInterpolatedStringHandler(23, 9);
			defaultInterpolatedStringHandler14.AppendFormatted<string>(flag132 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler14.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler14.AppendFormatted<string>(value76, -30);
			defaultInterpolatedStringHandler14.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGR());
			defaultInterpolatedStringHandler14.AppendFormatted(tuple89.BaseP?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr());
			defaultInterpolatedStringHandler14.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
			defaultInterpolatedStringHandler14.AppendFormatted(tuple89.BaseT?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr());
			defaultInterpolatedStringHandler14.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
			defaultInterpolatedStringHandler14.AppendFormatted(tuple89.Basis);
			defaultInterpolatedStringHandler14.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGS());
			defaultInterpolatedStringHandler14.AppendFormatted(want.P?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr());
			defaultInterpolatedStringHandler14.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
			defaultInterpolatedStringHandler14.AppendFormatted(want.T?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr());
			defaultInterpolatedStringHandler14.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
			defaultInterpolatedStringHandler14.AppendFormatted(want.B);
			defaultInterpolatedStringHandler14.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGs());
			defaultInterpolatedStringHandler14.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler14.ToStringAndClear());
		}
		void MarginT146Rows()
		{
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfx(), Applicable(held: true), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfY());
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfy(), Applicable(held: false), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfZ());
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfz(), Applicable(held: true, isAmd: true, -60), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGA());
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGa(), Applicable(held: false, isAmd: false, 0, recipeKill: true), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGB());
			Func<string, string, bool, HardwareOptimizationService.GpuTuneStep> step2 = HardwareOptimizationService.ReconcileGpuTuneDecision;
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGb(), Enumerable.Range(0, 3).All((int _) => step2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), arg3: false) == HardwareOptimizationService.GpuTuneStep.NoOp), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGC());
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGc(), step2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), arg3: true) == HardwareOptimizationService.GpuTuneStep.NoOp, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGD());
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGd(), step2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), arg3: false) == HardwareOptimizationService.GpuTuneStep.Apply, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGe());
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGF(), step2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGE(), arg3: true) == HardwareOptimizationService.GpuTuneStep.Lift, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGf());
			M2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGG(), HardwareOptimizationService.VramDesiredCore(want: true, tunable: true, suite: true, recipeKill: false, stale: false, held: true, 646000), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGg());
			M2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGH(), HardwareOptimizationService.VramDesiredCore(want: true, tunable: true, suite: true, recipeKill: false, stale: false, held: false, 646000), 646000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGh());
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGI(), HardwareOptimizationService.IdentityHeldCore(pending: true, GpuTuneService.CalibValidity.Valid, somethingStored: false), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGi());
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGJ(), HardwareOptimizationService.IdentityHeldCore(pending: false, GpuTuneService.CalibValidity.Unknown, somethingStored: true), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGj());
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGK(), HardwareOptimizationService.IdentityHeldCore(pending: false, GpuTuneService.CalibValidity.Unknown, somethingStored: false), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGk());
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGL(), HardwareOptimizationService.IdentityHeldCore(pending: false, GpuTuneService.CalibValidity.Valid, somethingStored: true), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGh());
			int holdWarns = 0;
			LogService.WarnOrErrorLogged += CountHold;
			bool said = false;
			for (int num469 = 0; num469 < 3; num469++)
			{
				HardwareOptimizationService.IdentityHeldNote(ref said, held: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGl());
			}
			LogService.WarnOrErrorLogged -= CountHold;
			string value316 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGM();
			bool got17 = holdWarns == 1;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler6 = new DefaultInterpolatedStringHandler(71, 1);
			defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGm());
			defaultInterpolatedStringHandler6.AppendFormatted(holdWarns);
			defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			F2(value316, got17, want: true, defaultInterpolatedStringHandler6.ToStringAndClear());
			AgentSettings agentSettings6 = new AgentSettings
			{
				GpuTuneHwSignature = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAu(),
				GpuTuneMemOffsetKhz = 500000
			};
			string text212 = null;
			int num470 = 0;
			try
			{
				for (int num471 = 0; num471 < 3; num471++)
				{
					GpuTuneService.CalibValidity verdict5 = GpuTuneService.JudgeStored(agentSettings6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAV(), currentKnown: true).Verdict;
					num470 = HardwareOptimizationService.VramDesiredCore(want: true, tunable: true, suite: true, recipeKill: false, verdict5 == GpuTuneService.CalibValidity.Expired, held: false, agentSettings6.GpuTuneMemOffsetKhz);
				}
			}
			catch (Exception ex10)
			{
				text212 = ex10.GetType().Name;
			}
			F2(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGN(), text212 == null && num470 == 0, want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGn() + (text212 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			void CountHold(string lvl, string msg)
			{
				if (msg.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyr(), StringComparison.Ordinal))
				{
					holdWarns++;
				}
			}
		}
		void N(string value76, int num198, int want, string value77)
		{
			bool flag159 = num198 == want;
			if (!flag159)
			{
				vFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler44 = new DefaultInterpolatedStringHandler(14, 5);
			defaultInterpolatedStringHandler44.AppendFormatted<string>(flag159 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler44.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler44.AppendFormatted<string>(value76, -30);
			defaultInterpolatedStringHandler44.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler44.AppendFormatted(num198, -5);
			defaultInterpolatedStringHandler44.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler44.AppendFormatted(want, -5);
			defaultInterpolatedStringHandler44.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler44.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler44.ToStringAndClear());
		}
		void N2(string value76, int num198, int want, string value77)
		{
			bool flag135 = num198 == want;
			if (!flag135)
			{
				vFails2++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler18 = new DefaultInterpolatedStringHandler(16, 5);
			defaultInterpolatedStringHandler18.AppendFormatted<string>(flag135 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler18.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler18.AppendFormatted<string>(value76, -32);
			defaultInterpolatedStringHandler18.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler18.AppendFormatted(num198, 8);
			defaultInterpolatedStringHandler18.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler18.AppendFormatted(want, 8);
			defaultInterpolatedStringHandler18.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zb());
			defaultInterpolatedStringHandler18.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler18.ToStringAndClear());
		}
		static string NA(string x)
		{
			return GpuInfo.NormalizeAdapterName(x);
		}
		static string Nb(string? text97)
		{
			return text97 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apq();
		}
		static int Nx(int prev, int low, int ups, bool spun)
		{
			return GpuFanCurveService.NextScanMinSpin(prev, low, ups, spun);
		}
		void P(string value76, bool gateOpen, string[] enabled, string[] applied, bool reassert, string wantApply, string wantRestore, string value77)
		{
			(IReadOnlyList<string> Apply, IReadOnlyList<string> Restore) tuple185 = WindowsBlockService.PlanCards(gateOpen, enabled, applied, reassert);
			IReadOnlyList<string> item95 = tuple185.Apply;
			IReadOnlyList<string> item96 = tuple185.Restore;
			string text219 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), item95);
			string text220 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), item96);
			bool flag164 = text219 == wantApply && text220 == wantRestore;
			if (!flag164)
			{
				wFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler49 = new DefaultInterpolatedStringHandler(54, 7);
			defaultInterpolatedStringHandler49.AppendFormatted<string>(flag164 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler49.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler49.AppendFormatted<string>(value76, -34);
			defaultInterpolatedStringHandler49.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler49.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCM());
			defaultInterpolatedStringHandler49.AppendFormatted(text219);
			defaultInterpolatedStringHandler49.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCm());
			defaultInterpolatedStringHandler49.AppendFormatted(text220);
			defaultInterpolatedStringHandler49.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFi());
			defaultInterpolatedStringHandler49.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCN());
			defaultInterpolatedStringHandler49.AppendFormatted(wantApply);
			defaultInterpolatedStringHandler49.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCm());
			defaultInterpolatedStringHandler49.AppendFormatted(wantRestore);
			defaultInterpolatedStringHandler49.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCn());
			defaultInterpolatedStringHandler49.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler49.ToStringAndClear());
		}
		void P2(string value76, string? text98, string? want, string value77)
		{
			string text217 = RunMarkerService.ParseDotnetCrashText(text98);
			bool flag152 = text217 == want;
			if (!flag152)
			{
				rFails2++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler36 = new DefaultInterpolatedStringHandler(3, 3);
			defaultInterpolatedStringHandler36.AppendFormatted<string>(flag152 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler36.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler36.AppendFormatted<string>(value76, -28);
			defaultInterpolatedStringHandler36.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler36.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler36.ToStringAndClear());
			if (!flag152)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDX() + (text217 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zb()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDx() + (want ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zb()));
			}
		}
		void P3(string value76, GpuVendor gpuVendor, GpuVendor want, string value77)
		{
			bool flag149 = gpuVendor == want;
			if (!flag149)
			{
				pFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler33 = new DefaultInterpolatedStringHandler(14, 5);
			defaultInterpolatedStringHandler33.AppendFormatted<string>(flag149 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler33.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler33.AppendFormatted<string>(value76, -26);
			defaultInterpolatedStringHandler33.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler33.AppendFormatted(gpuVendor, -8);
			defaultInterpolatedStringHandler33.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler33.AppendFormatted(want, -8);
			defaultInterpolatedStringHandler33.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler33.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler33.ToStringAndClear());
		}
		static float Pct(float mbps, ref float cur5)
		{
			return mbps / OverlayWindow.NetCeiling(mbps, ref cur5) * 100f;
		}
		static HardwareOptimizationService.AmdPerfPowerCap PerfCapOf(int pl, bool level, bool odn)
		{
			return HardwareOptimizationService.AmdPerfPowerCapDecision(pl, level, odn);
		}
		void PfCard(int c, int m, int value76)
		{
			pfCard.Clear();
			pfCard[0] = c;
			pfCard[8] = m;
			pfCard[37] = 1150;
			pfCard[9] = value76;
			pfLedger.Clear();
			pfArmed = (IReadOnlyCollection<string>)(object)Array.Empty<string>();
			pfPowUnread = false;
			pfJudged.Clear();
		}
		static int PfDrift(int num198)
		{
			switch (num198)
			{
			default:
				return 2;
			case 37:
				return 10;
			case 0:
			case 8:
				return 15;
			}
		}
		static string PfIds(GpuTuneService.AmdPreflightPlan amdPreflightPlan2)
		{
			string[] array38 = new string[6];
			GpuTuneService.AmdPreflightJudged? block2 = amdPreflightPlan2.Block;
			string text211;
			if (block2.HasValue)
			{
				GpuTuneService.AmdPreflightJudged valueOrDefault41 = block2.GetValueOrDefault();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(8, 2);
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfv());
				defaultInterpolatedStringHandler5.AppendFormatted(valueOrDefault41.Id);
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
				defaultInterpolatedStringHandler5.AppendFormatted(valueOrDefault41.Cur);
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				text211 = defaultInterpolatedStringHandler5.ToStringAndClear();
			}
			else
			{
				text211 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfV();
			}
			array38[0] = text211;
			array38[1] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfW();
			array38[2] = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), amdPreflightPlan2.Ours.Select(((GpuTuneService.AmdPreflightJudged Lever, bool Consented) tuple89) => $"{tuple89.Lever.Id}{(tuple89.Consented ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyL() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())}"));
			array38[3] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfw();
			array38[4] = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), amdPreflightPlan2.Armed);
			array38[5] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY();
			return string.Concat(array38);
		}
		GpuTuneService.AmdPreflightPlan PfPress(bool memRun = false, bool readOnly = false, bool stockKnown = true)
		{
			int value314;
			List<GpuTuneService.AmdPreflightJudged> list79 = GpuTuneService.AmdPreflightJudgeAll(pfSettings, isOverdriveN: true, stockKnown, memRun, PfRange, delegate(int num200)
			{
				if (pfPowUnread && num200 == 9)
				{
					return (int?)null;
				}
				int value315;
				return pfCard.TryGetValue(num200, out value315) ? new int?(value315) : null;
			}, (int num200) => num200 == 9, PfDrift, (int key2) => pfLedger.TryGetValue(key2, out value314) ? new int?(value314) : null, (int _, int _) => false);
			pfJudged.Clear();
			pfJudged.AddRange(list79);
			GpuTuneService.AmdPreflightPlan result62 = GpuTuneService.PlanAmdPreflight(list79, pfArmed, readOnly, memRun);
			pfArmed = (IReadOnlyCollection<string>)(object)result62.Armed;
			if (!result62.Block.HasValue && !readOnly && result62.Ours.Count > 0)
			{
				int[] array39 = GpuTuneService.AmdPreflightResetScope(result62.Ours.Select(((GpuTuneService.AmdPreflightJudged Lever, bool Consented) tuple89) => tuple89.Lever.Id).ToList(), memRun, GpuTuneService.AmdOdnPowerUnknown(list79)) switch
				{
					GpuTuneService.AmdPreflightReset.VramClockOnly => new int[1] { 8 }, 
					GpuTuneService.AmdPreflightReset.TuneWithoutPower => new int[3] { 0, 8, 37 }, 
					_ => new int[4] { 0, 8, 37, 9 }, 
				};
				foreach (int num468 in array39)
				{
					pfCard[num468] = PfRange(num468).Default;
				}
			}
			return result62;
		}
		static AmdGpuService.Range? PfRange(int num198)
		{
			return num198 switch
			{
				0 => new AmdGpuService.Range(300, 2000, 1366), 
				8 => new AmdGpuService.Range(300, 2250, 2000), 
				37 => new AmdGpuService.Range(800, 1200, 1150), 
				9 => new AmdGpuService.Range(-50, 50, 0), 
				_ => null, 
			};
		}
		static GpuTuneService.LeverOwnership PfVerdict(GpuTuneService.AmdPreflightPlan amdPreflightPlan2, int num198)
		{
			GpuTuneService.AmdPreflightJudged? block3 = amdPreflightPlan2.Block;
			if (block3.HasValue)
			{
				GpuTuneService.AmdPreflightJudged valueOrDefault42 = block3.GetValueOrDefault();
				if (valueOrDefault42.Id == num198)
				{
					return valueOrDefault42.Verdict;
				}
			}
			return amdPreflightPlan2.Ours.Where(delegate((GpuTuneService.AmdPreflightJudged Lever, bool Consented) tuple89)
			{
				(GpuTuneService.AmdPreflightJudged, bool) tuple182 = tuple89;
				return tuple182.Item1.Id == num198;
			}).Select(delegate((GpuTuneService.AmdPreflightJudged Lever, bool Consented) tuple89)
			{
				(GpuTuneService.AmdPreflightJudged, bool) tuple181 = tuple89;
				return tuple181.Item1.Verdict;
			}).DefaultIfEmpty(GpuTuneService.LeverOwnership.Clean)
				.First();
		}
		static string Pick(string t)
		{
			if ((object)t != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfB())
			{
				if ((object)t != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfb())
				{
					if ((object)t != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfC())
					{
						if ((object)t != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfM())
						{
							return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cO();
						}
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfs();
					}
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFI();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfT();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFT();
		}
		static bool? PowerLanded(bool powerReadable, double num199, double num198)
		{
			if (powerReadable)
			{
				return num198 > 0.0 && (num199 <= 0.0 || num198 >= num199 * 0.9);
			}
			return null;
		}
		void PrimaryT146Rows()
		{
			GpuInfo.AdapterCandidate adapterCandidate3 = A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOt(), 5140u, 0.0, 15.6, sw: true);
			GpuInfo.AdapterCandidate adapterCandidate4 = A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDZ(), 32902u, 0.125, 15.6);
			GpuInfo.AdapterCandidate adapterCandidate5 = A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDz(), 4318u, 9.815, 15.6);
			GpuInfo.WmiGpu[] array41 = new GpuInfo.WmiGpu[2]
			{
				Wm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bda(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdB()),
				Wm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdc())
			};
			GpuInfo.Identity identity2 = GpuInfo.IdentityOf(new GpuInfo.AdapterCandidate[2] { adapterCandidate4, adapterCandidate3 }, dxgiOk: true, array41, wmiOk: true);
			IDN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdD(), identity2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdE());
			P3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bde(), identity2.Why.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdF(), StringComparison.Ordinal) ? GpuVendor.Intel : GpuVendor.Unknown, GpuVendor.Intel, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdf());
			GpuInfo.Identity identity3 = GpuInfo.IdentityOf(new GpuInfo.AdapterCandidate[3] { adapterCandidate5, adapterCandidate4, adapterCandidate3 }, dxgiOk: true, array41, wmiOk: true);
			IDN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdG(), identity3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdH());
			IDN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdh(), GpuInfo.IdentityOf(new GpuInfo.AdapterCandidate[2]
			{
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdI(), 5140u, 0.0, 16.0),
				adapterCandidate3
			}, dxgiOk: true, new GpuInfo.WmiGpu[1] { Wm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdj()) }, wmiOk: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdk());
			IDN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdL(), GpuInfo.IdentityOf(new GpuInfo.AdapterCandidate[3]
			{
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPL(), 4098u, 7.98, 16.0),
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdI(), 5140u, 0.0, 16.0),
				adapterCandidate3
			}, dxgiOk: true, new GpuInfo.WmiGpu[2]
			{
				Wm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdM()),
				Wm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdj())
			}, wmiOk: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdn());
			GpuInfo.Identity identity4 = GpuInfo.IdentityOf(Array.Empty<GpuInfo.AdapterCandidate>(), dxgiOk: false, array41, wmiOk: true);
			IDN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdO(), identity4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdP());
			P3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdp(), (identity4.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdQ()) ? GpuVendor.Nvidia : GpuVendor.Unknown, GpuVendor.Nvidia, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdq() + identity4.Why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
			GpuInfo.Identity identity5 = GpuInfo.IdentityOf(new GpuInfo.AdapterCandidate[2]
			{
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdR(), 32902u, 0.109, 2.0),
				adapterCandidate3
			}, dxgiOk: true, new GpuInfo.WmiGpu[2]
			{
				Wm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdS()),
				Wm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bds(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdt())
			}, wmiOk: true);
			IDN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdU(), identity5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdu());
			IDN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdV(), GpuInfo.IdentityOf(new GpuInfo.AdapterCandidate[2]
			{
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdv(), 32902u, 0.125, 1.94),
				adapterCandidate3
			}, dxgiOk: true, new GpuInfo.WmiGpu[1] { Wm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdw()) }, wmiOk: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdx());
			IDN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdY(), GpuInfo.IdentityOf(new GpuInfo.AdapterCandidate[2]
			{
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdy(), 32902u, 11.8, 16.0),
				adapterCandidate3
			}, dxgiOk: true, new GpuInfo.WmiGpu[1] { Wm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdz()) }, wmiOk: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEA());
			IDN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEa(), GpuInfo.IdentityOf(new GpuInfo.AdapterCandidate[2]
			{
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEB(), 32902u, 0.125, 8.0),
				adapterCandidate3
			}, dxgiOk: true, new GpuInfo.WmiGpu[1] { Wm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdw()) }, wmiOk: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEC());
			IDN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEc(), GpuInfo.IdentityOf(new GpuInfo.AdapterCandidate[2]
			{
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEB(), 32902u, 0.125, 8.0),
				adapterCandidate3
			}, dxgiOk: true, new GpuInfo.WmiGpu[2]
			{
				Wm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdw()),
				Wm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BED(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEE(), 22)
			}, wmiOk: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEe());
			P3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEF(), identity2.Held ? GpuVendor.Nvidia : GpuVendor.Unknown, GpuVendor.Nvidia, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEf());
			P3(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEG(), GpuInfo.IdentityOf(new GpuInfo.AdapterCandidate[2]
			{
				A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdv(), 32902u, 0.125, 1.94),
				adapterCandidate3
			}, dxgiOk: true, new GpuInfo.WmiGpu[1] { Wm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdw()) }, wmiOk: true).Held ? GpuVendor.Intel : GpuVendor.Unknown, GpuVendor.Unknown, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEg());
			GpuInfo.AdapterCandidate adapterCandidate6 = A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOm(), 4098u, 0.483, 7.4);
			GpuInfo.WmiGpu[] array42 = new GpuInfo.WmiGpu[2]
			{
				Wm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEh()),
				Wm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEJ())
			};
			GpuInfo.Identity identity6 = GpuInfo.IdentityOf(new GpuInfo.AdapterCandidate[2] { adapterCandidate6, adapterCandidate3 }, dxgiOk: true, array42, wmiOk: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEj());
			IDN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEK(), identity6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEL());
			IDN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEl(), GpuInfo.IdentityOf(new GpuInfo.AdapterCandidate[2] { adapterCandidate6, adapterCandidate3 }, dxgiOk: true, new GpuInfo.WmiGpu[1] { array42[0] }, wmiOk: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEj()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEm());
			IDN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEN(), GpuInfo.IdentityOf(new GpuInfo.AdapterCandidate[2] { adapterCandidate6, adapterCandidate3 }, dxgiOk: true, array42, wmiOk: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEn());
			GpuInfo.AdapterCandidate adapterCandidate7 = A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdI(), 5140u, 0.0, 16.0);
			GpuInfo.AdapterCandidate adapterCandidate8 = A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEO(), 4318u, 11.83, 16.0);
			GpuInfo.WmiGpu wmiGpu = Wm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdj());
			GpuInfo.WmiGpu[] wmi = new GpuInfo.WmiGpu[2]
			{
				wmiGpu,
				Wm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEp())
			};
			IDN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEQ(), GpuInfo.IdentityOf(new GpuInfo.AdapterCandidate[3] { adapterCandidate8, adapterCandidate7, adapterCandidate3 }, dxgiOk: true, wmi, wmiOk: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BER());
			GpuInfo.AdapterCandidate adapterCandidate9 = A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aod(), 4098u, 15.98, 16.0);
			GpuInfo.WmiGpu[] wmi2 = new GpuInfo.WmiGpu[2]
			{
				Wm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdj()),
				Wm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aod(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BES(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEs())
			};
			IDN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BET(), GpuInfo.IdentityOf(new GpuInfo.AdapterCandidate[3] { adapterCandidate9, adapterCandidate7, adapterCandidate3 }, dxgiOk: true, wmi2, wmiOk: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEU());
			IDN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEu(), GpuInfo.IdentityOf(new GpuInfo.AdapterCandidate[3] { adapterCandidate8, adapterCandidate7, adapterCandidate3 }, dxgiOk: true, new GpuInfo.WmiGpu[1] { wmiGpu }, wmiOk: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEv());
			GpuInfo.AdapterCandidate adapterCandidate10 = A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTS(), 4098u, 15.98, 16.0);
			GpuInfo.WmiGpu[] array43 = new GpuInfo.WmiGpu[2]
			{
				Wm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEs()),
				Wm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEs())
			};
			GpuInfo.Identity identity7 = GpuInfo.IdentityOf(new GpuInfo.AdapterCandidate[3] { adapterCandidate10, adapterCandidate6, adapterCandidate3 }, dxgiOk: true, array43, wmiOk: true);
			IDN(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEw(), identity7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEx());
			bool flag144 = new(GpuInfo.AdapterCandidate[], GpuInfo.WmiGpu[])[4]
			{
				(new GpuInfo.AdapterCandidate[3] { adapterCandidate5, adapterCandidate4, adapterCandidate3 }, array41),
				(new GpuInfo.AdapterCandidate[3]
				{
					A(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPL(), 4098u, 7.98, 16.0),
					adapterCandidate7,
					adapterCandidate3
				}, new GpuInfo.WmiGpu[2]
				{
					Wm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BdM()),
					wmiGpu
				}),
				(new GpuInfo.AdapterCandidate[2] { adapterCandidate6, adapterCandidate3 }, array42),
				(new GpuInfo.AdapterCandidate[3] { adapterCandidate10, adapterCandidate6, adapterCandidate3 }, array43)
			}.All(delegate((GpuInfo.AdapterCandidate[] Dx, GpuInfo.WmiGpu[] Wmi) c)
			{
				GpuInfo.Identity identity8 = GpuInfo.IdentityOf(c.Dx, dxgiOk: true, c.Wmi, wmiOk: true);
				string text216 = GpuInfo.SignatureOf(c.Wmi, identity8.Primary);
				return GpuIdentity.Known(text216) && identity8.NameDriver == text216;
			});
			WS(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEY(), flag144 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEZ());
			Func<GpuIdentityWatch.WatchInput, (GpuIdentityWatch.WatchAct, string)> func54 = GpuIdentityWatch.Decide;
			WD(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEz(), func54(Wi(identity2, null, ready: true, sameBoot: false, 0L)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bea());
			WD(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeB(), func54(Wi(identity3, null, ready: true, sameBoot: false, 0L)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Beb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeC());
			WD(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bec(), func54(Wi(identity3, identity3.Signature, ready: true, sameBoot: false, 0L)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bed());
			WD(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeE(), func54(Wi(identity3, identity3.Signature, ready: true, sameBoot: false, 0L, relaunched: false, succFailed: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bee(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeF());
			WD(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bef(), func54(Wi(identity3, identity3.Signature, ready: true, sameBoot: false, 0L, relaunched: false, succFailed: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeG())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Beg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			WD(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeH(), func54(Wi(identity3, identity3.Signature, ready: true, sameBoot: false, 0L, relaunched: false, succFailed: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TQ())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Beh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeI());
			WD(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bei(), func54(Wi(identity3, identity3.Signature, ready: true, sameBoot: false, 0L, relaunched: false, succFailed: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeJ())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bej(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			WD(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeK(), func54(Wi(identity3, identity3.Signature, ready: true, sameBoot: true, 600000L)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bek(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeL());
			WD(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bel(), func54(Wi(identity3, identity3.Signature, ready: true, sameBoot: true, 1860000L)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			WD(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeM(), func54(Wi(identity3, identity3.Signature, ready: true, sameBoot: false, 300000L)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bem());
			WD(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeN(), func54(Wi(identity3, identity3.Signature, ready: true, sameBoot: false, 0L, relaunched: true)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ben(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeO());
			WD(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Beo(), func54(Wi(identity3, identity3.Signature, ready: true, sameBoot: false, 0L, relaunched: false, succFailed: true)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bep());
			WD(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeQ(), func54(Wi(identity3, identity3.Signature, ready: false, sameBoot: false, 0L)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Beq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeR());
			WD(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ber(), func54(Wi(identity3, identity3.Signature, ready: true, sameBoot: false, 0L, relaunched: false, succFailed: false, null, visible: true)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bes());
			WD(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeT(), func54(Wi(identity3, identity3.Signature, ready: true, sameBoot: false, 0L)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bet());
			WD(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeU(), func54(Wi(identity3, identity3.Signature, ready: false, sameBoot: false, 0L, relaunched: false, succFailed: false, null, visible: true)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Beu());
			WD(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeV(), func54(Wi(identity3, identity3.Signature, ready: true, sameBoot: false, 0L, relaunched: false, succFailed: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO(), visible: true)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bee(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bev());
			WS(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeW(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), GpuIdentityWatch.StillBlocked((Blocker: null, WindowVisible: true)) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bew(), GpuIdentityWatch.StillBlocked((Blocker: null, WindowVisible: false)) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bew(), GpuIdentityWatch.StillBlocked((Blocker: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO(), WindowVisible: true)) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bew()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bex());
			WB(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeY(), GpuIdentityWatch.SameBoot(1790000000L, 600000L, 1790000030L, 1500000L), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bey());
			WB(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BeZ(), GpuIdentityWatch.SameBoot(1790000000L, 3000000L, 1790003600L, 900000L), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bez());
			WB(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFA(), GpuIdentityWatch.SameBoot(1790000000L, 600000L, 1790001440L, 1800000L), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFa());
			WB(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFB(), GpuIdentityWatch.SameBoot(1790000000L, 600000L, 1789827200L, 1500000L), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFb());
			WB(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFC(), GpuIdentityWatch.UiBusy(ourWindowForeground: true, 5), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFc());
			WB(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFD(), GpuIdentityWatch.UiBusy(ourWindowForeground: true, 120), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFd());
			WB(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFE(), GpuIdentityWatch.UiBusy(ourWindowForeground: false, 5), want: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFe());
			WB(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFF(), GpuIdentityWatch.UiBusy(ourWindowForeground: true, null), want: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFf());
			WT(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFG(), GpuIdentityWatch.NextDelay(TimeSpan.Zero), TimeSpan.FromSeconds(10.0));
			WT(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFg(), GpuIdentityWatch.NextDelay(TimeSpan.FromMinutes(6.0)), TimeSpan.FromSeconds(60.0));
			WT(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFH(), GpuIdentityWatch.NextDelay(TimeSpan.FromMinutes(40.0)), TimeSpan.FromMinutes(5.0));
			WS(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFh(), GpuIdentityWatch.PhaseOf(held: true, standInHold: false, freshKnown: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 180000L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			WS(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFi(), GpuIdentityWatch.PhaseOf(held: true, standInHold: false, freshKnown: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 660000L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFj());
			WS(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFK(), GpuIdentityWatch.PhaseOf(held: true, standInHold: false, freshKnown: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TQ(), 180000L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFL());
			WS(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFl(), GpuIdentityWatch.PhaseOf(held: true, standInHold: false, freshKnown: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFM(), 180000L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFN());
			WS(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFn(), GpuIdentityWatch.PhaseOf(held: false, standInHold: true, freshKnown: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFo());
			WS(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFP(), GpuIdentityWatch.PhaseOf(held: false, standInHold: false, freshKnown: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 5940000L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFp());
			WS(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFQ(), GpuIdentityWatch.PhaseOf(held: true, standInHold: false, freshKnown: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TT(), 180000L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFq());
			WS(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFR(), Pick(GpuIdentityWatch.HoldText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFI(), identity5.Why, identity5.VendorDriverListed)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + Pick(GpuIdentityWatch.HoldText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFJ(), identity5.Why, identity5.VendorDriverListed)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFS());
			WS(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFs(), Pick(GpuIdentityWatch.HoldText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFI(), identity2.Why, identity2.VendorDriverListed)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFt());
			WS(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFU(), Pick(GpuIdentityWatch.HoldText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFu(), vendorDriverListed: false)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + Pick(GpuIdentityWatch.HoldText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFV(), vendorDriverListed: false)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			WS(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFW(), Pick(GpuIdentityWatch.HoldText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFw(), vendorDriverListed: false)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + Pick(GpuIdentityWatch.HoldText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFw(), vendorDriverListed: false)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFx());
			WS(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFY(), Pick(GpuIdentityWatch.RefusalText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFI(), identity5.Why, identity5.VendorDriverListed)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + Pick(GpuIdentityWatch.RefusalText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFu())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFZ());
			WS(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFz(), ((object)GpuIdentityWatch.RefusalText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfA()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFk() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfa());
			string[] source7 = new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfB(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfb()
			};
			string[] source8 = new string[6]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfC(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfc(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfA(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfB(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfb(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfD()
			};
			WS(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfd(), (source7.All((string t) => !t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyj(), StringComparison.Ordinal) && !t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBH(), StringComparison.Ordinal)) && source8.All((string t) => !t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyK(), StringComparison.Ordinal) && !t.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyk(), StringComparison.Ordinal))) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sE() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfe());
			int warns = 0;
			long stamped = 0L;
			LogService.WarnOrErrorLogged += CountWarn;
			try
			{
				GpuIdentityWatch.InitWarnStamp(0L, delegate(long num199)
				{
					stamped = num199;
				});
				GpuIdentityWatch.WarnOncePerBoot(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfF());
				GpuIdentityWatch.WarnOncePerBoot(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bff());
				int num472 = warns;
				GpuIdentityWatch.InitWarnStamp(GpuIdentityWatch.BootSec() - 30, delegate
				{
				});
				GpuIdentityWatch.WarnOncePerBoot(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfG());
				string value317 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfg();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler28 = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler28.AppendFormatted(num472);
				defaultInterpolatedStringHandler28.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
				defaultInterpolatedStringHandler28.AppendFormatted(warns - num472);
				WS(value317, defaultInterpolatedStringHandler28.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfh());
				WS(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfI(), (stamped > 0 && GpuIdentityWatch.WarnedThisBoot(stamped, GpuIdentityWatch.BootSec())) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfJ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			finally
			{
				LogService.WarnOrErrorLogged -= CountWarn;
				GpuIdentityWatch.InitWarnStamp(0L, delegate
				{
				});
			}
			WS(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfj(), (GpuIdentityWatch.WarnedThisBoot(1790000000L, 1790003600L) || GpuIdentityWatch.WarnedThisBoot(0L, 1790000000L)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfk() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfL());
			List<string> list80 = new string[14]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfC(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfc(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfl(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfM(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfB(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfb(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfm(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfN(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfA(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfn(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfO(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfo(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfP(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfD()
			}.Where((string t) => t.Any(delegate(char ch)
			{
				bool flag145;
				switch (ch)
				{
				case 'ك':
				case 'ي':
				case '–':
				case '—':
					flag145 = true;
					break;
				default:
					flag145 = false;
					break;
				}
				return flag145 || (ch >= '\u064b' && ch <= '\u0655');
			})).ToList();
			WS(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfp(), (list80.Count == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azL() : (list80.Count + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfQ()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfq());
			void CountWarn(string level, string _)
			{
				if (level == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZj())
				{
					warns++;
				}
			}
		}
		void R(string text97, bool pass, string value77)
		{
			string key13 = text97.Split('/')[0];
			rCats[key13] = ((!rCats.TryGetValue(key13, out var value319)) ? 1 : (value319 + 1));
			if (!pass)
			{
				rFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler50 = new DefaultInterpolatedStringHandler(3, 3);
			defaultInterpolatedStringHandler50.AppendFormatted<string>(pass ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler50.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler50.AppendFormatted<string>(text97, -52);
			defaultInterpolatedStringHandler50.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler50.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler50.ToStringAndClear());
		}
		void R2(string value76, bool flag57, bool want, string value77)
		{
			bool flag161 = flag57 == want;
			if (!flag161)
			{
				bFails2++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler46 = new DefaultInterpolatedStringHandler(18, 5);
			defaultInterpolatedStringHandler46.AppendFormatted<string>(flag161 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler46.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler46.AppendFormatted<string>(value76, -30);
			defaultInterpolatedStringHandler46.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDt());
			defaultInterpolatedStringHandler46.AppendFormatted(flag57, -5);
			defaultInterpolatedStringHandler46.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler46.AppendFormatted(want, -5);
			defaultInterpolatedStringHandler46.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler46.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler46.ToStringAndClear());
		}
		void R3(string value76, string? text97, RunMarkerService.PreviousOutcome want, string? mustContain, string value77)
		{
			(RunMarkerService.PreviousOutcome Outcome, string? Detail) tuple184 = RunMarkerService.JudgeMarkerText(text97, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNz());
			RunMarkerService.PreviousOutcome item93 = tuple184.Outcome;
			string item94 = tuple184.Detail;
			bool flag151 = item93 == want && (mustContain == null || (item94 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Contains(mustContain, StringComparison.Ordinal));
			if (!flag151)
			{
				rFails2++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler35 = new DefaultInterpolatedStringHandler(14, 5);
			defaultInterpolatedStringHandler35.AppendFormatted<string>(flag151 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler35.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler35.AppendFormatted<string>(value76, -28);
			defaultInterpolatedStringHandler35.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler35.AppendFormatted(item93, -18);
			defaultInterpolatedStringHandler35.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler35.AppendFormatted(want, -18);
			defaultInterpolatedStringHandler35.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler35.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler35.ToStringAndClear());
			if (!flag151)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDw() + (item94 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Zb()));
			}
		}
		static string[] ReadLog(string path)
		{
			using Stream stream2 = File.OpenRead(path);
			using Stream stream3 = (path.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCl(), StringComparison.OrdinalIgnoreCase) ? new GZipStream(stream2, CompressionMode.Decompress) : stream2);
			using StreamReader streamReader = new StreamReader(stream3, Encoding.UTF8);
			return streamReader.ReadToEnd().Split('\n');
		}
		static bool Readable(float? fanPct)
		{
			return fanPct.HasValue;
		}
		static PerfSessionDto Rec(string game, string startedUtc, int secs, bool uploaded = false)
		{
			return new PerfSessionDto
			{
				GameName = game,
				StartedAt = startedUtc,
				DurationSeconds = secs,
				AvgFps = 0.0,
				GamingMode = 1,
				Uploaded = uploaded
			};
		}
		string? Reject(string path, string[] have)
		{
			return UserGameLibrary.RejectReason(UserGameLibrary.Normalize(path), have, sys, exists, Shape);
		}
		static float[] Rep(float value76, int n)
		{
			float[] array46 = new float[n];
			Array.Fill(array46, value76);
			return array46;
		}
		int RowTotal()
		{
			int num473 = 0;
			foreach (KeyValuePair<string, int> item120 in rCats)
			{
				num473 += item120.Value;
			}
			return num473;
		}
		void S(string value76, bool flag56, string detail)
		{
			if (!flag56)
			{
				sFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler63 = new DefaultInterpolatedStringHandler(3, 3);
			defaultInterpolatedStringHandler63.AppendFormatted<string>(flag56 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler63.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler63.AppendFormatted<string>(value76, -38);
			defaultInterpolatedStringHandler63.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler63.AppendFormatted(detail);
			Console.WriteLine(defaultInterpolatedStringHandler63.ToStringAndClear());
		}
		void S2(string value76, TimeSpan lived, bool want, string value77)
		{
			DateTime dateTime5 = new DateTime(2026, 9, 10, 11, 48, 2, DateTimeKind.Utc);
			bool flag150 = RunMarkerService.ShutdownClaimHolds(dateTime5, dateTime5 + lived);
			if (flag150 != want)
			{
				rFails2++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler34 = new DefaultInterpolatedStringHandler(3, 3);
			defaultInterpolatedStringHandler34.AppendFormatted<string>((flag150 == want) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler34.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler34.AppendFormatted<string>(value76, -28);
			defaultInterpolatedStringHandler34.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler34.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler34.ToStringAndClear());
		}
		void S3(string value76, bool flag56, string value77)
		{
			if (!flag56)
			{
				pFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler31 = new DefaultInterpolatedStringHandler(3, 3);
			defaultInterpolatedStringHandler31.AppendFormatted<string>(flag56 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler31.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler31.AppendFormatted<string>(value76, -26);
			defaultInterpolatedStringHandler31.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler31.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler31.ToStringAndClear());
		}
		void S4(string value76, bool ok, string value77)
		{
			if (!ok)
			{
				sFails2++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler9 = new DefaultInterpolatedStringHandler(3, 3);
			defaultInterpolatedStringHandler9.AppendFormatted<string>(ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler9.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler9.AppendFormatted<string>(value76, -52);
			defaultInterpolatedStringHandler9.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler9.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler9.ToStringAndClear());
		}
		void S5(string value76, (int Khz, string Source) tuple89, int wantKhz, string wantSrc, string value77)
		{
			bool flag127 = tuple89.Khz == wantKhz && tuple89.Source == wantSrc;
			if (!flag127)
			{
				mFails2++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler7 = new DefaultInterpolatedStringHandler(12, 5);
			defaultInterpolatedStringHandler7.AppendFormatted<string>(flag127 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler7.AppendFormatted<string>(value76, -26);
			defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler7.AppendFormatted(tuple89.Khz / 1000);
			defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfX());
			defaultInterpolatedStringHandler7.AppendFormatted<string>(tuple89.Source, -32);
			defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler7.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler7.ToStringAndClear());
		}
		void SA(string value76, int num198, int want, string value77)
		{
			bool flag147 = num198 == want;
			if (!flag147)
			{
				pFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler30 = new DefaultInterpolatedStringHandler(14, 5);
			defaultInterpolatedStringHandler30.AppendFormatted<string>(flag147 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler30.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler30.AppendFormatted<string>(value76, -26);
			defaultInterpolatedStringHandler30.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler30.AppendFormatted(num198, -8);
			defaultInterpolatedStringHandler30.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler30.AppendFormatted(want, -8);
			defaultInterpolatedStringHandler30.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler30.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler30.ToStringAndClear());
		}
		Rectangle ScreenAt(Point point)
		{
			if (point.X < B5.Left)
			{
				return A2;
			}
			return B5;
		}
		IEnumerable<double> Series()
		{
			string text213 = scenario;
			if (text213 != null)
			{
				switch (text213.Length)
				{
				case 5:
					switch (text213[1])
					{
					case 'o':
						if (text213 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKL())
						{
							int[] jitter = new int[12]
							{
								0, 1, -1, 0, 1, 0, -1, 1, 0, -1,
								0, 1
							};
							for (int j6 = 0; j6 < 80; j6++)
							{
								yield return 65 + jitter[j6 % jitter.Length];
							}
							yield break;
						}
						break;
					case 'p':
						if (text213 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKl())
						{
							for (int j6 = 0; j6 < 10; j6++)
							{
								yield return 65.0;
							}
							for (int j6 = 0; j6 < 6; j6++)
							{
								yield return 88.0;
							}
							for (int j6 = 0; j6 < 20; j6++)
							{
								yield return 70.0;
							}
							yield break;
						}
						break;
					case 't':
						if (text213 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx())
						{
							for (int j6 = 0; j6 < 40; j6++)
							{
								yield return 70.0;
							}
							yield break;
						}
						break;
					}
					break;
				case 6:
					if (text213 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKM())
					{
						for (int j6 = 0; j6 < 10; j6++)
						{
							yield return 60.0;
						}
						for (int j6 = 0; j6 < 70; j6++)
						{
							yield return 78.0;
						}
						yield break;
					}
					break;
				case 8:
					if (text213 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKm())
					{
						for (int j6 = 0; j6 < 10; j6++)
						{
							yield return 78.0;
						}
						for (int j6 = 0; j6 < 70; j6++)
						{
							yield return 60.0;
						}
						yield break;
					}
					break;
				case 7:
					if (text213 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bKN())
					{
						for (int j6 = 0; j6 < 90; j6++)
						{
							yield return (j6 % 2 == 0) ? 59 : 61;
						}
						yield break;
					}
					break;
				case 4:
					if (text213 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO())
					{
						for (int j6 = 0; j6 < 8; j6++)
						{
							yield return 42.0;
						}
						for (int j6 = 0; j6 < 12; j6++)
						{
							yield return 42.0 + (double)j6 * 2.4;
						}
						for (int j6 = 0; j6 < 40; j6++)
						{
							yield return 70.0 + Math.Sin((double)j6 / 3.0) * 2.5;
						}
						for (int j6 = 0; j6 < 30; j6++)
						{
							yield return Math.Max(43.0, 71.0 - (double)j6 * 1.1);
						}
						for (int j6 = 0; j6 < 30; j6++)
						{
							yield return 43.0;
						}
						yield break;
					}
					break;
				}
			}
			string[] array40 = scenario.Split(',', StringSplitOptions.RemoveEmptyEntries);
			for (int j6 = 0; j6 < array40.Length; j6++)
			{
				if (double.TryParse(array40[j6].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result66))
				{
					yield return result66;
				}
			}
		}
		static PerfSessionDto Sess(string game, DateTime startLocal, double num198)
		{
			return new PerfSessionDto
			{
				GameName = game,
				StartedAt = DateTime.SpecifyKind(startLocal, DateTimeKind.Local).ToUniversalTime().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy()),
				DurationSeconds = (int)Math.Round(num198 * 60.0)
			};
		}
		UserGameLibrary.FolderShape Shape(string key2)
		{
			if (!shapes.TryGetValue(key2, out var value318))
			{
				return new UserGameLibrary.FolderShape(0, HasExe: false, HasGameInternals: false);
			}
			return value318;
		}
		void T(string value76, long num198, long want, string value77)
		{
			bool flag169 = num198 == want;
			if (!flag169)
			{
				tpFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler59 = new DefaultInterpolatedStringHandler(15, 5);
			defaultInterpolatedStringHandler59.AppendFormatted<string>(flag169 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler59.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler59.AppendFormatted<string>(value76, -40);
			defaultInterpolatedStringHandler59.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler59.AppendFormatted(num198, 6);
			defaultInterpolatedStringHandler59.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler59.AppendFormatted(want, 6);
			defaultInterpolatedStringHandler59.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler59.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler59.ToStringAndClear());
		}
		void T2(string value76, bool flag56, string value77)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler42 = new DefaultInterpolatedStringHandler(4, 3);
			defaultInterpolatedStringHandler42.AppendFormatted(flag56 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY());
			defaultInterpolatedStringHandler42.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler42.AppendFormatted<string>(value76, -22);
			defaultInterpolatedStringHandler42.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler42.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler42.ToStringAndClear());
			if (!flag56)
			{
				fails++;
			}
		}
		void T3(string value76, bool flag56, string value77)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler41 = new DefaultInterpolatedStringHandler(4, 3);
			defaultInterpolatedStringHandler41.AppendFormatted(flag56 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY());
			defaultInterpolatedStringHandler41.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler41.AppendFormatted<string>(value76, -36);
			defaultInterpolatedStringHandler41.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler41.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler41.ToStringAndClear());
			if (!flag56)
			{
				fails2++;
			}
		}
		double T4(int num198, double def)
		{
			if (args.Length <= num198 || !double.TryParse(args[num198], NumberStyles.Float, CultureInfo.InvariantCulture, out var result67))
			{
				return def;
			}
			return result67;
		}
		static long TpMin(List<PerfSessionDto> sessions, string sinceUtc)
		{
			return PerfHistoryService.AggregateTimeplay(sessions, sinceUtc).Sum((TimeplayGameDto r) => r.TotalSeconds) / 60;
		}
		static List<(long AtMs, double? Pct, double? Rpm)> Tr(Func<long, (double? Pct, double? Rpm)> func27, int stepMs = 1100, int durMs = 80000)
		{
			List<(long, double?, double?)> list78 = new List<(long, double?, double?)>();
			for (long num466 = 0L; num466 <= durMs; num466 += stepMs)
			{
				var (item91, item92) = func27(num466);
				list78.Add((num466, item91, item92));
			}
			return list78;
		}
		void U(string value76, long num198, long want, string value77)
		{
			bool flag172 = num198 == want;
			if (!flag172)
			{
				suFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler62 = new DefaultInterpolatedStringHandler(15, 5);
			defaultInterpolatedStringHandler62.AppendFormatted<string>(flag172 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler62.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler62.AppendFormatted<string>(value76, -40);
			defaultInterpolatedStringHandler62.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler62.AppendFormatted(num198, 5);
			defaultInterpolatedStringHandler62.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler62.AppendFormatted(want, 5);
			defaultInterpolatedStringHandler62.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler62.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler62.ToStringAndClear());
		}
		void UB(string value76, bool flag57, bool want, string value77)
		{
			bool flag171 = flag57 == want;
			if (!flag171)
			{
				suFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler61 = new DefaultInterpolatedStringHandler(14, 5);
			defaultInterpolatedStringHandler61.AppendFormatted<string>(flag171 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler61.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler61.AppendFormatted<string>(value76, -40);
			defaultInterpolatedStringHandler61.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler61.AppendFormatted(flag57, -6);
			defaultInterpolatedStringHandler61.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler61.AppendFormatted(want, -6);
			defaultInterpolatedStringHandler61.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler61.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler61.ToStringAndClear());
		}
		void V(string value76, bool flag57, bool want, string value77)
		{
			bool flag160 = flag57 == want;
			if (!flag160)
			{
				vFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler45 = new DefaultInterpolatedStringHandler(14, 5);
			defaultInterpolatedStringHandler45.AppendFormatted<string>(flag160 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler45.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler45.AppendFormatted<string>(value76, -30);
			defaultInterpolatedStringHandler45.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler45.AppendFormatted(flag57, -5);
			defaultInterpolatedStringHandler45.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler45.AppendFormatted(want, -5);
			defaultInterpolatedStringHandler45.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler45.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler45.ToStringAndClear());
		}
		void V2(string value76, float? num198, float? want, string value77)
		{
			bool flag133 = Nullable.Equals(num198, want);
			if (!flag133)
			{
				vFails2++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler16 = new DefaultInterpolatedStringHandler(16, 5);
			defaultInterpolatedStringHandler16.AppendFormatted<string>(flag133 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler16.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler16.AppendFormatted<string>(value76, -32);
			defaultInterpolatedStringHandler16.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler16.AppendFormatted<string>(num198?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke(), 8);
			defaultInterpolatedStringHandler16.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler16.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGP());
			defaultInterpolatedStringHandler16.AppendFormatted<string>(want?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke(), 8);
			defaultInterpolatedStringHandler16.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zb());
			defaultInterpolatedStringHandler16.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler16.ToStringAndClear());
		}
		static string Verdict(int? util, double num198, double num199, double factoryW, double satPct, bool powerReadable = true)
		{
			if (!Landed(util, powerReadable, num198, num199))
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCX();
			}
			double num474 = ((factoryW > 0.0 && num199 > 0.0) ? (num199 / factoryW * 100.0) : 0.0);
			if (PowerLanded(powerReadable, num198, num199).GetValueOrDefault() && factoryW > 0.0 && (num474 >= satPct || (num198 > 0.0 && (num199 - num198) / num198 < 0.02)))
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCu();
			}
			if (PowerLanded(powerReadable, num198, num199).HasValue)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aCT();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acb();
		}
		void W(string value76, bool flag57, bool want, string value77)
		{
			bool flag163 = flag57 == want;
			if (!flag163)
			{
				wFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler48 = new DefaultInterpolatedStringHandler(14, 5);
			defaultInterpolatedStringHandler48.AppendFormatted<string>(flag163 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler48.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler48.AppendFormatted<string>(value76, -34);
			defaultInterpolatedStringHandler48.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler48.AppendFormatted(flag57, -5);
			defaultInterpolatedStringHandler48.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler48.AppendFormatted(want, -5);
			defaultInterpolatedStringHandler48.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler48.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler48.ToStringAndClear());
		}
		void WB(string value76, bool flag57, bool want, string value77)
		{
			bool flag140 = flag57 == want;
			if (!flag140)
			{
				pFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler23 = new DefaultInterpolatedStringHandler(14, 5);
			defaultInterpolatedStringHandler23.AppendFormatted<string>(flag140 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler23.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler23.AppendFormatted<string>(value76, -26);
			defaultInterpolatedStringHandler23.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler23.AppendFormatted(flag57, -8);
			defaultInterpolatedStringHandler23.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler23.AppendFormatted(want, -8);
			defaultInterpolatedStringHandler23.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler23.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler23.ToStringAndClear());
		}
		void WD(string value76, (GpuIdentityWatch.WatchAct Act, string Why) tuple89, string want, string value77)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler24 = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler24.AppendFormatted(tuple89.Act);
			defaultInterpolatedStringHandler24.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler24.AppendFormatted(tuple89.Why);
			string text214 = defaultInterpolatedStringHandler24.ToStringAndClear();
			bool flag141 = text214 == want;
			if (!flag141)
			{
				pFails++;
			}
			defaultInterpolatedStringHandler24 = new DefaultInterpolatedStringHandler(14, 5);
			defaultInterpolatedStringHandler24.AppendFormatted<string>(flag141 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler24.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler24.AppendFormatted<string>(value76, -26);
			defaultInterpolatedStringHandler24.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler24.AppendFormatted<string>(text214, -28);
			defaultInterpolatedStringHandler24.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler24.AppendFormatted<string>(want, -28);
			defaultInterpolatedStringHandler24.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler24.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler24.ToStringAndClear());
		}
		void WS(string value76, string text97, string want, string value77)
		{
			bool flag142 = text97 == want;
			if (!flag142)
			{
				pFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler25 = new DefaultInterpolatedStringHandler(14, 5);
			defaultInterpolatedStringHandler25.AppendFormatted<string>(flag142 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler25.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler25.AppendFormatted<string>(value76, -26);
			defaultInterpolatedStringHandler25.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler25.AppendFormatted<string>(text97, -8);
			defaultInterpolatedStringHandler25.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler25.AppendFormatted<string>(want, -8);
			defaultInterpolatedStringHandler25.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler25.AppendFormatted(value77);
			Console.WriteLine(defaultInterpolatedStringHandler25.ToStringAndClear());
		}
		void WT(string value76, TimeSpan timeSpan2, TimeSpan want)
		{
			bool flag139 = timeSpan2 == want;
			if (!flag139)
			{
				pFails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler22 = new DefaultInterpolatedStringHandler(13, 4);
			defaultInterpolatedStringHandler22.AppendFormatted<string>(flag139 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler22.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler22.AppendFormatted<string>(value76, -26);
			defaultInterpolatedStringHandler22.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAB());
			defaultInterpolatedStringHandler22.AppendFormatted(timeSpan2.TotalSeconds, -8);
			defaultInterpolatedStringHandler22.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAb());
			defaultInterpolatedStringHandler22.AppendFormatted(want.TotalSeconds, -8);
			Console.WriteLine(defaultInterpolatedStringHandler22.ToStringAndClear());
		}
		static GpuIdentityWatch.WatchInput Wi(GpuInfo.Identity fresh, string? prev, bool ready = true, bool sameBoot = false, long sinceMs = 0L, bool relaunched = false, bool succFailed = false, string? blocker = null, bool visible = false)
		{
			return new GpuIdentityWatch.WatchInput(fresh.Known, fresh.Signature, prev, ready, sameBoot, sinceMs, relaunched, succFailed, blocker, visible);
		}
		static GpuInfo.WmiGpu Wm(string name166, string ven, string dev, string drv, int err = 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler27 = new DefaultInterpolatedStringHandler(54, 2);
			defaultInterpolatedStringHandler27.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfR());
			defaultInterpolatedStringHandler27.AppendFormatted(ven);
			defaultInterpolatedStringHandler27.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfr());
			defaultInterpolatedStringHandler27.AppendFormatted(dev);
			defaultInterpolatedStringHandler27.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfS());
			return new GpuInfo.WmiGpu(name166, defaultInterpolatedStringHandler27.ToStringAndClear(), drv, err);
		}
	}
}
