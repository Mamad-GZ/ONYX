using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class FfmpegProvisioner
{
	public sealed record FfmpegStatus(bool Found, string? Path, string? Version, IReadOnlyList<string> Encoders, bool Probed)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUj());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUK());
			builder.Append(Found.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyt());
			builder.Append((object?)Path);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUk());
			builder.Append((object?)Version);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUL());
			builder.Append(Encoders);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUl());
			builder.Append(Probed.ToString());
			return true;
		}
	}

	private readonly record struct EncoderProbe(bool Ok, string Reason)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUM());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrR());
			builder.Append(Ok.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAx());
			builder.Append((object?)Reason);
			return true;
		}
	}

	private static readonly HttpClient Http = new HttpClient
	{
		Timeout = TimeSpan.FromMinutes(10.0)
	};

	private static readonly string[] KnownEncoders = new string[12]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caz(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVZ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbe(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbI(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvA(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvk(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvL(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvB(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvl(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvM(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvm()
	};

	private const double RefClipSec = 8.0;

	private static readonly ConcurrentDictionary<string, double> _floorBase60 = new ConcurrentDictionary<string, double>(StringComparer.OrdinalIgnoreCase);

	private static readonly HashSet<int> NvencBlacklist = new HashSet<int>
	{
		4760, 4416, 4755, 4752, 4065, 4063, 4756, 4754, 4066, 4067,
		4077, 4928, 5011, 4929, 5016, 5008, 4932, 4761, 4943, 4942,
		4937, 4934, 6044, 5020, 4935, 4941, 4939, 5017, 4936, 7425,
		4037, 5966, 5965, 7440, 7442, 7441, 7443, 7506, 7316, 7318,
		8087, 8088, 4987, 7475, 4986
	};

	public static string PreferredDir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJC());

	private static string[] _locationCache;

	/// <summary>
	/// The directories that are searched for ffmpeg.exe, in the current process's
	/// probe priority order (elevation-aware, deduplicated). This is the single
	/// source of truth shared by the probe, the manual-drop hint in the UI, the
	/// "open folder" action, and the dependency manager's install target.
	/// </summary>
	public static IReadOnlyList<string> FfmpegDirectories()
	{
		string[] cached = _locationCache;
		if (cached != null)
		{
			return cached;
		}
		List<string> dirs = new List<string>(3);
		foreach (string candidate in CandidatePaths())
		{
			string? dir = Path.GetDirectoryName(candidate);
			if (dir != null && !dirs.Contains(dir))
			{
				dirs.Add(dir);
			}
		}
		string[] result = dirs.ToArray();
		_locationCache = result;
		return result;
	}

	/// <summary>
	/// The folder the UI uses for a manual ffmpeg.exe/ffprobe.exe drop:
	/// <app>\tools\ffmpeg, deterministically - the empty folder that ships with
	/// every distribution. Edition- and elevation-independent, and always one of
	/// the directories the probe searches. Never creates folders as a side
	/// effect of being called; the "open folder" action and the probe
	/// initialization create it on demand (EnsureManualTargetDir).
	/// </summary>
	public static string ManualTargetDir()
	{
		return Path.Combine(AppContext.BaseDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJC());
	}

	/// <summary>
	/// Ensures the manual-drop folder (<app>\tools\ffmpeg) exists, creating it
	/// on demand, and returns it. Falls back to the per-user preferred folder
	/// when the app folder is not writable (e.g. an installed build under
	/// Program Files running without elevation) - a location the probe also
	/// searches, so a drop there is still detected.
	/// </summary>
	public static string EnsureManualTargetDir()
	{
		try
		{
			Directory.CreateDirectory(ManualTargetDir());
			return ManualTargetDir();
		}
		catch (Exception)
		{
		}
		try
		{
			Directory.CreateDirectory(PreferredDir);
			return PreferredDir;
		}
		catch (Exception)
		{
			return ManualTargetDir();
		}
	}

	/// <summary>
	/// The folder the dependency manager installs into: the first searched
	/// directory (in probe priority order) that exists and accepts a file
	/// write; otherwise the first one whose parent folder is writable (so the
	/// folder can be created); otherwise the per-user preferred folder. Never
	/// creates folders as a side effect of being called. This stays
	/// writability-aware so an installed build under a read-only Program Files
	/// falls back to the per-user location instead of failing to install.
	/// </summary>
	public static string InstallTargetDir()
	{
		string[] dirs = (string[])FfmpegDirectories();
		for (int pass = 0; pass < 2; pass++)
		{
			foreach (string dir in dirs)
			{
				if (pass == 0)
				{
					if (Directory.Exists(dir) && IsDirWritable(dir))
					{
						return dir;
					}
					continue;
				}
				string parent = Path.GetDirectoryName(dir.TrimEnd(Path.DirectorySeparatorChar));
				if (!string.IsNullOrEmpty(parent) && Directory.Exists(parent) && IsDirWritable(parent))
				{
					return dir;
				}
			}
		}
		return PreferredDir;
	}

	private static bool IsDirWritable(string dir)
	{
		try
		{
			string probe = Path.Combine(dir, ".onyx-write-probe");
			using (FileStream fs = new FileStream(probe, FileMode.Create, FileAccess.Write, FileShare.None, 8, FileOptions.DeleteOnClose))
			{
			}
			try
			{
				File.Delete(probe);
			}
			catch
			{
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static IReadOnlyList<string> HwEncodersUsable { get; private set; } = Array.Empty<string>();


	public static IReadOnlyList<string> HwEncodersRejected { get; private set; } = Array.Empty<string>();


	public static bool HwEncodersProbed { get; private set; }

	public static bool HwEncodersSuspect { get; private set; }

	public static bool NvDriverTooOld { get; private set; }

	public static string AmfZeroCopySummary { get; private set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvn();


	private static IEnumerable<string> CandidatePaths()
	{
		string installFfmpeg = Path.Combine(AppContext.BaseDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJc());
		string installFfmpegFlat = Path.Combine(AppContext.BaseDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJc());
		if (ProcessElevation.IsElevated)
		{
			yield return installFfmpeg;
			yield return installFfmpegFlat;
		}
		else
		{
			yield return Path.Combine(PreferredDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJc());
			yield return installFfmpeg;
			yield return installFfmpegFlat;
		}
	}

	public FfmpegStatus Probe()
	{
		string text = CandidatePaths().FirstOrDefault(File.Exists);
		if (text == null)
		{
			return new FfmpegStatus(Found: false, null, null, ExpectedFromHardware(), Probed: false);
		}
		string text2 = ReadVersion(text);
		if (text2 == null)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVd() + text);
			return new FfmpegStatus(Found: false, text, null, ExpectedFromHardware(), Probed: false);
		}
		List<string> encoders = ValidateHardware(text, ReadEncoders(text));
		ProbeAmfZeroCopy(text, encoders);
		MeasureFloors(text);
		return new FfmpegStatus(Found: true, text, text2, encoders, Probed: true);
	}

	public static double? MeasuredFloorBase60(string family)
	{
		if (!_floorBase60.TryGetValue(family, out var value))
		{
			return null;
		}
		return value;
	}

	private static double FloorCorrection(string family)
	{
		if (!(family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brx()))
		{
			if (!(family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVE()))
			{
				return 2.37;
			}
			return 1.5;
		}
		return 2.67;
	}

	private static void MeasureFloors(string exe)
	{
		if (!_floorBase60.IsEmpty)
		{
			return;
		}
		string refClip = Path.Combine(AppContext.BaseDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVe());
		if (!File.Exists(refClip))
		{
			return;
		}
		List<(string, string)> list = new List<(string, string)>();
		string[] array = new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brx(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VD(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVE()
		};
		foreach (string text in array)
		{
			string text2 = HwEncoder.PickHardware(text, HwEncodersUsable);
			if (text2 != null)
			{
				list.Add((text, text2));
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		try
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			Parallel.ForEach<(string, string)>(list, new ParallelOptions
			{
				MaxDegreeOfParallelism = 3
			}, delegate((string Family, string Enc) pick)
			{
				string text5 = Path.Combine(Path.GetTempPath(), StoreEdition.RuntimeName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUm()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsb() + pick.Family + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV());
				try
				{
					string fileName = exe;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(52, 3);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvr());
					defaultInterpolatedStringHandler3.AppendFormatted(refClip);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUN());
					defaultInterpolatedStringHandler3.AppendFormatted(HwEncoder.FloorProbeArgs(pick.Enc));
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUn());
					defaultInterpolatedStringHandler3.AppendFormatted(text5);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
					using Process process = Process.Start(new ProcessStartInfo(fileName, defaultInterpolatedStringHandler3.ToStringAndClear())
					{
						UseShellExecute = false,
						RedirectStandardError = true,
						RedirectStandardOutput = true,
						CreateNoWindow = true
					});
					if (process != null)
					{
						process.StandardError.ReadToEndAsync();
						process.StandardOutput.ReadToEndAsync();
						if (!process.WaitForExit(20000))
						{
							try
							{
								process.Kill(entireProcessTree: true);
								return;
							}
							catch
							{
								return;
							}
						}
						if (process.ExitCode == 0 && File.Exists(text5))
						{
							double a = (double)new FileInfo(text5).Length * 8.0 / 1024.0 / 8.0 / Math.Sqrt(0.5) * FloorCorrection(pick.Family);
							_floorBase60[pick.Family] = Math.Round(a);
						}
					}
				}
				catch
				{
				}
				finally
				{
					try
					{
						if (File.Exists(text5))
						{
							File.Delete(text5);
						}
					}
					catch
					{
					}
				}
			});
			if (!_floorBase60.IsEmpty)
			{
				string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVF();
				string text4 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), _floorBase60.Select(delegate(KeyValuePair<string, double> kv)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 2);
					defaultInterpolatedStringHandler2.AppendFormatted(kv.Key);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz());
					defaultInterpolatedStringHandler2.AppendFormatted(kv.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZQ());
					return defaultInterpolatedStringHandler2.ToStringAndClear();
				}));
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVf());
				defaultInterpolatedStringHandler.AppendFormatted(stopwatch.ElapsedMilliseconds);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSG());
				LogService.Info(text3 + text4 + defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVG() + ex.GetType().Name);
		}
	}

	private static bool AllNvidiaBlacklisted()
	{
		IReadOnlyList<int> nvidiaDeviceIds = GpuInfo.NvidiaDeviceIds;
		if (nvidiaDeviceIds.Count > 0)
		{
			return nvidiaDeviceIds.All(NvencBlacklist.Contains);
		}
		return false;
	}

	private static List<string> ValidateHardware(string exe, List<string> encoders)
	{
		if (encoders.Any((string e) => e.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVq(), StringComparison.OrdinalIgnoreCase)) && AllNvidiaBlacklisted())
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVg() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), GpuInfo.NvidiaDeviceIds.Select((int i) => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dY() + i.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MU()))) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVH());
			encoders = encoders.Where((string e) => !e.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVq(), StringComparison.OrdinalIgnoreCase)).ToList();
		}
		NvDriverTooOld = false;
		List<string> list = encoders.Where(IsHardwareEncoder).ToList();
		if (list.Count == 0)
		{
			return encoders;
		}
		ConcurrentDictionary<string, EncoderProbe> probes;
		try
		{
			probes = new ConcurrentDictionary<string, EncoderProbe>(StringComparer.OrdinalIgnoreCase);
			List<string> expectedHw = ((GpuInfo.Vendors.Count > 0) ? ExpectedFromHardware().Where(IsHardwareEncoder).ToList() : new List<string>());
			List<string> list2 = ((expectedHw.Count > 0) ? list.Where((string e) => expectedHw.Contains<string>(e, StringComparer.OrdinalIgnoreCase)).ToList() : list);
			ProbeInto(list2);
			List<string> list3 = list.Where((string e) => !probes.ContainsKey(e)).ToList();
			if (list3.Count > 0 && !list2.Any((string e) => probes.GetValueOrDefault(e).Ok))
			{
				string value = ((list2.Count == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVi() : (NvDriverTooOld ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVI() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVh()));
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(76, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVJ());
				defaultInterpolatedStringHandler.AppendFormatted(value);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVj());
				defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list2));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVK());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cx());
				defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), GpuInfo.Vendors));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVk());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVL());
				defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list3));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				ProbeInto(list3);
				list2 = list;
			}
			else if (list3.Count > 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(77, 3);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVl());
				defaultInterpolatedStringHandler2.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list2));
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVM());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVm());
				defaultInterpolatedStringHandler2.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list3));
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFi());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVN());
				defaultInterpolatedStringHandler2.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), GpuInfo.Vendors));
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
			}
			ConcurrentDictionary<string, bool> works = new ConcurrentDictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
			foreach (KeyValuePair<string, EncoderProbe> item in probes)
			{
				works[item.Key] = item.Value.Ok;
			}
			List<string> result = encoders.Where((string e) => !IsHardwareEncoder(e) || works.GetValueOrDefault(e)).ToList();
			List<string> list4 = list2.Where((string e) => !works.GetValueOrDefault(e)).ToList();
			if (list4.Count > 0)
			{
				LogService.Block(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVn() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list4), list4.Select((string e) => e + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + probes.GetValueOrDefault(e).Reason), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVO());
			}
			List<string> list5 = list2.Where((string e) => works.GetValueOrDefault(e)).ToList();
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVo() + ((list5.Count > 0) ? string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list5) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()));
			List<string> list6 = ExpectedFromHardware().Where(IsHardwareEncoder).ToList();
			int num;
			if (list6.Count > 0)
			{
				num = ((list5.Count == 0) ? 1 : 0);
				if (num != 0)
				{
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVP() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list6) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVp() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), list4.Select((string e) => e + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + probes.GetValueOrDefault(e).Reason)));
				}
			}
			else
			{
				num = 0;
			}
			HwEncodersUsable = list5;
			HwEncodersRejected = list4;
			HwEncodersProbed = true;
			HwEncodersSuspect = (byte)num != 0;
			return result;
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVQ() + ex.GetType().Name);
			return encoders;
		}
		void ProbeInto(List<string> set)
		{
			if (set.Count != 0)
			{
				Parallel.ForEach(set, new ParallelOptions
				{
					MaxDegreeOfParallelism = 4
				}, delegate(string enc)
				{
					ConcurrentDictionary<string, EncoderProbe> concurrentDictionary = probes;
					EncoderProbe value2 = (enc.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVq(), StringComparison.OrdinalIgnoreCase) ? ProbeNvencLadder(exe, enc) : (enc.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVr(), StringComparison.OrdinalIgnoreCase) ? ProbeAmfLadder(exe, enc) : EncoderWorks(exe, enc, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())));
					concurrentDictionary[enc] = value2;
				});
			}
		}
	}

	private static bool IsHardwareEncoder(string enc)
	{
		if (!enc.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVq(), StringComparison.OrdinalIgnoreCase) && !enc.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVR(), StringComparison.OrdinalIgnoreCase))
		{
			return enc.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVr(), StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static EncoderProbe ProbeNvencLadder(string exe, string enc)
	{
		EncoderProbe result = EncoderWorks(exe, enc, HwEncoder.NvPackFlags(enc, HwEncoder.NvPack.Full));
		if (result.Ok)
		{
			HwEncoder.SetNvPackLevel(enc, HwEncoder.NvPack.Full);
			return result;
		}
		if (HwEncoder.NvDriverTooOldError(result.Reason))
		{
			NvDriverTooOld = true;
			return result;
		}
		EncoderProbe result2 = EncoderWorks(exe, enc, HwEncoder.NvPackFlags(enc, HwEncoder.NvPack.Base));
		if (result2.Ok)
		{
			HwEncoder.SetNvPackLevel(enc, HwEncoder.NvPack.Base);
			return result2;
		}
		EncoderProbe result3 = EncoderWorks(exe, enc, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (result3.Ok)
		{
			HwEncoder.SetNvPackLevel(enc, HwEncoder.NvPack.None);
			return result3;
		}
		if (HwEncoder.NvDriverTooOldError(result3.Reason))
		{
			NvDriverTooOld = true;
		}
		return result3;
	}

	private static EncoderProbe ProbeAmfLadder(string exe, string enc)
	{
		string text = HwEncoder.AmfExtraFlags(enc, granted: true);
		EncoderProbe result = EncoderWorks(exe, enc, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVS() + text);
		if (result.Ok || text.Length == 0)
		{
			if (text.Length > 0)
			{
				HwEncoder.SetAmfPreencode(enc, result.Ok);
			}
			return result;
		}
		EncoderProbe result2 = EncoderWorks(exe, enc, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVS());
		HwEncoder.SetAmfPreencode(enc, ok: false);
		return result2;
	}

	private static EncoderProbe EncoderWorks(string exe, string enc, string extraFlags = "")
	{
		return RunEncodeProbe(exe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVs() + enc + extraFlags + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDm());
	}

	private static EncoderProbe RunEncodeProbe(string exe, string args)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			using Process process = Process.Start(new ProcessStartInfo(exe, args)
			{
				UseShellExecute = false,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				CreateNoWindow = true
			});
			if (process == null)
			{
				return new EncoderProbe(Ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVT());
			}
			Task<string> task = process.StandardError.ReadToEndAsync();
			process.StandardOutput.ReadToEndAsync();
			if (!process.WaitForExit(8000))
			{
				try
				{
					process.Kill(entireProcessTree: true);
				}
				catch
				{
				}
				return new EncoderProbe(Ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVt());
			}
			string text = string.Empty;
			try
			{
				if (task.Wait(1000))
				{
					text = task.Result ?? string.Empty;
				}
			}
			catch
			{
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if (process.ExitCode == 0)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVU());
				defaultInterpolatedStringHandler.AppendFormatted(stopwatch.ElapsedMilliseconds);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
				return new EncoderProbe(Ok: true, defaultInterpolatedStringHandler.ToStringAndClear());
			}
			string[] source = text.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
			string text2 = source.FirstOrDefault((string l) => l.Trim().Length > 0)?.Trim() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVu();
			if (HwEncoder.NvDriverTooOldError(text))
			{
				text2 = source.FirstOrDefault((string l) => HwEncoder.NvDriverTooOldError(l))?.Trim() ?? text2;
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVV());
			defaultInterpolatedStringHandler.AppendFormatted(process.ExitCode);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler.AppendFormatted((text2.Length > 180) ? text2.Substring(0, 180) : text2);
			return new EncoderProbe(Ok: false, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		catch (Exception ex)
		{
			return new EncoderProbe(Ok: false, ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message);
		}
	}

	private static string? ReadVersion(string exe)
	{
		string text = RunAndCapture(exe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVv(), firstLineOnly: true);
		if (text == null)
		{
			return null;
		}
		if (!text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVW(), StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		string text2 = text;
		int length = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVW().Length;
		string text3 = text2.Substring(length, text2.Length - length).Trim();
		int num = text3.IndexOf(' ');
		if (num <= 0)
		{
			return text3;
		}
		return text3.Substring(0, num);
	}

	private static List<string> ReadEncoders(string exe)
	{
		string? obj = RunAndCapture(exe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVw(), firstLineOnly: false) ?? string.Empty;
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		string[] array = obj.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
			if (array2.Length >= 2)
			{
				hashSet.Add(array2[1]);
			}
		}
		return KnownEncoders.Where(hashSet.Contains).ToList();
	}

	private static void ProbeAmfZeroCopy(string exe, IReadOnlyList<string> encoders)
	{
		List<string> list = encoders.Where((string e) => e.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVr(), StringComparison.OrdinalIgnoreCase)).ToList();
		if (list.Count == 0)
		{
			AmfZeroCopySummary = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVX();
			return;
		}
		try
		{
			ConcurrentDictionary<string, EncoderProbe> results = new ConcurrentDictionary<string, EncoderProbe>(StringComparer.OrdinalIgnoreCase);
			Parallel.ForEach(list, new ParallelOptions
			{
				MaxDegreeOfParallelism = 3
			}, delegate(string enc)
			{
				results[enc] = RunEncodeProbe(exe, HwEncoder.ZeroCopyProbeArgs(enc));
			});
			foreach (KeyValuePair<string, EncoderProbe> item in results)
			{
				HwEncoder.SetAmfZeroCopy(item.Key, item.Value.Ok, item.Value.Ok ? null : item.Value.Reason);
			}
			List<string> list2 = results.Where(delegate(KeyValuePair<string, EncoderProbe> kv)
			{
				KeyValuePair<string, EncoderProbe> keyValuePair3 = kv;
				return keyValuePair3.Value.Ok;
			}).Select(delegate(KeyValuePair<string, EncoderProbe> kv)
			{
				KeyValuePair<string, EncoderProbe> keyValuePair2 = kv;
				return keyValuePair2.Key;
			}).OrderBy<string, string>((string x) => x, StringComparer.Ordinal)
				.ToList();
			List<string> list3 = results.Where((KeyValuePair<string, EncoderProbe> kv) => !kv.Value.Ok).OrderBy<KeyValuePair<string, EncoderProbe>, string>((KeyValuePair<string, EncoderProbe> kv) => kv.Key, StringComparer.Ordinal).Select(delegate(KeyValuePair<string, EncoderProbe> kv)
			{
				KeyValuePair<string, EncoderProbe> keyValuePair = kv;
				string key = keyValuePair.Key;
				string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz();
				keyValuePair = kv;
				return key + text + keyValuePair.Value.Reason;
			})
				.ToList();
			AmfZeroCopySummary = ((list2.Count > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVY() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list2)) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVx()) + ((list3.Count > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVy() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), list3)) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVZ() + AmfZeroCopySummary);
		}
		catch (Exception ex)
		{
			AmfZeroCopySummary = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVz() + ex.GetType().Name;
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvA() + ex.GetType().Name);
		}
	}

	public static bool RecPathProbe()
	{
		FfmpegStatus ffmpegStatus = new FfmpegProvisioner().Probe();
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dva() + (ffmpegStatus.Found ? ffmpegStatus.Path : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvB()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ffmpegStatus.Version);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvb());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), HwEncodersUsable));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvC());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), HwEncodersRejected));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvc() + AmfZeroCopySummary);
		List<MonitorEnum.MonInfo> list = MonitorEnum.List();
		foreach (MonitorEnum.MonInfo item in list)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(57, 8);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvD());
			defaultInterpolatedStringHandler.AppendFormatted(item.Adapter);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uA());
			defaultInterpolatedStringHandler.AppendFormatted(item.Output);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(item.Width);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
			defaultInterpolatedStringHandler.AppendFormatted(item.Height);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(item.RefreshHz);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPW());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvd());
			defaultInterpolatedStringHandler.AppendFormatted(item.Primary);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvE());
			defaultInterpolatedStringHandler.AppendFormatted(item.NvidiaAdapter);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZk());
			defaultInterpolatedStringHandler.AppendFormatted(item.AmdAdapter);
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		string[] array = new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dve(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvF(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvf()
		};
		foreach (string text in array)
		{
			string text2 = HwEncoder.ResolveLive(text, ffmpegStatus.Encoders, Environment.ProcessorCount);
			foreach (MonitorEnum.MonInfo item2 in list)
			{
				string enc = text2;
				bool flag = HwEncoder.WouldZeroCopy(enc, nativeRes: true, HwEncoder.Of(text2) switch
				{
					HwEncoder.Backend.Nvenc => item2.NvidiaAdapter, 
					HwEncoder.Backend.Amf => item2.AmdAdapter, 
					_ => false, 
				}, item2.Adapter);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
				defaultInterpolatedStringHandler.AppendFormatted<string>(text, -7);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
				defaultInterpolatedStringHandler.AppendFormatted<string>(text2, -11);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvG());
				defaultInterpolatedStringHandler.AppendFormatted(item2.Adapter);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(item2.Output);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvg());
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSB() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvH()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvh());
			}
		}
		return ffmpegStatus.Found;
	}

	public static bool ZeroCopyProbeCli(IEnumerable<string> encs)
	{
		FfmpegStatus ffmpegStatus = new FfmpegProvisioner().Probe();
		if (!ffmpegStatus.Found || ffmpegStatus.Path == null)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvI());
			return false;
		}
		List<string> list = encs.ToList();
		if (list.Count == 0)
		{
			list = HwEncodersUsable.Where((string e) => e.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVr(), StringComparison.OrdinalIgnoreCase)).ToList();
		}
		if (list.Count == 0)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvi());
			return false;
		}
		bool flag = true;
		foreach (string item in list)
		{
			EncoderProbe encoderProbe = RunEncodeProbe(ffmpegStatus.Path, HwEncoder.ZeroCopyProbeArgs(item));
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 3);
			defaultInterpolatedStringHandler.AppendFormatted<string>(item, -11);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvJ());
			defaultInterpolatedStringHandler.AppendFormatted(encoderProbe.Ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ur() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvj());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti());
			defaultInterpolatedStringHandler.AppendFormatted(encoderProbe.Reason);
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			flag &= encoderProbe.Ok;
		}
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvK() + HwEncoder.ZeroCopyProbeArgs(list[0]));
		return flag;
	}

	private static List<string> ExpectedFromHardware()
	{
		List<string> list = new List<string>();
		if (GpuInfo.HasNvidia)
		{
			list.AddRange(new string[3]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caz(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVZ(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbe()
			});
		}
		if (GpuInfo.Vendors.Contains(GpuVendor.Intel))
		{
			list.AddRange(new string[3]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbI(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvA(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvk()
			});
		}
		if (GpuInfo.HasAmd)
		{
			list.AddRange(new string[3]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvL(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvB(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvl()
			});
		}
		list.AddRange(new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvM(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvm()
		});
		return list;
	}

	private static string? RunAndCapture(string exe, string args, bool firstLineOnly)
	{
		try
		{
			using Process process = Process.Start(new ProcessStartInfo(exe, args)
			{
				UseShellExecute = false,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				CreateNoWindow = true
			});
			if (process == null)
			{
				return null;
			}
			string result = (firstLineOnly ? (process.StandardOutput.ReadLine() ?? string.Empty) : process.StandardOutput.ReadToEnd());
			if (!process.WaitForExit(10000))
			{
				try
				{
					process.Kill(entireProcessTree: true);
				}
				catch
				{
				}
				return null;
			}
			return result;
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvN() + ex.GetType().Name);
			return null;
		}
	}

	public async Task<bool> DownloadAsync(string url, string sha256, IProgress<double>? progress, CancellationToken ct = default(CancellationToken))
	{
		if (string.IsNullOrWhiteSpace(sha256))
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUO());
			return false;
		}
		if (!Uri.TryCreate(url, UriKind.Absolute, out Uri result) || !string.Equals(result.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUo());
			return false;
		}
		Directory.CreateDirectory(PreferredDir);
		string tmp = Path.Combine(PreferredDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUP());
		string dest = Path.Combine(PreferredDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJc());
		try
		{
			using (HttpResponseMessage resp = await Http.GetAsync(result, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(continueOnCapturedContext: false))
			{
				if (!resp.IsSuccessStatusCode)
				{
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUp() + (int)resp.StatusCode);
					return false;
				}
				long total = resp.Content.Headers.ContentLength.GetValueOrDefault(-1L);
				Stream input = await resp.Content.ReadAsStreamAsync(ct).ConfigureAwait(continueOnCapturedContext: false);
				try
				{
					FileStream output = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None);
					try
					{
						byte[] buffer = new byte[81920];
						long read = 0L;
						while (true)
						{
							int num;
							int i = (num = await input.ReadAsync(buffer, ct).ConfigureAwait(continueOnCapturedContext: false));
							if (num <= 0)
							{
								break;
							}
							await output.WriteAsync(buffer.AsMemory(0, i), ct).ConfigureAwait(continueOnCapturedContext: false);
							read += i;
							if (total > 0)
							{
								progress?.Report(Math.Clamp((double)read / (double)total, 0.0, 1.0));
							}
						}
					}
					finally
					{
						if (output != null)
						{
							await output.DisposeAsync();
						}
					}
				}
				finally
				{
					if (input != null)
					{
						await input.DisposeAsync();
					}
				}
			}
			using (FileStream inputStream = File.OpenRead(tmp))
			{
				using SHA256 sHA = SHA256.Create();
				if (!string.Equals(Convert.ToHexString(sHA.ComputeHash(inputStream)), sha256.Trim(), StringComparison.OrdinalIgnoreCase))
				{
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUQ());
					return false;
				}
			}
			File.Move(tmp, dest, overwrite: true);
			progress?.Report(1.0);
			return true;
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUq() + ex.GetType().Name);
			return false;
		}
		finally
		{
			try
			{
				if (File.Exists(tmp))
				{
					File.Delete(tmp);
				}
			}
			catch
			{
			}
		}
	}
}
