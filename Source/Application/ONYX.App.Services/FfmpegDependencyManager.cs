using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace ONYX.App.Services;

/// <summary>
/// On-demand FFmpeg dependency manager.
/// The application no longer ships FFmpeg; this component downloads the pinned
/// official Gyan.dev FFmpeg Essentials build on first recorder use, verifies the
/// archive and each extracted binary against SHA-256 pins, and installs it either
/// beside the ONYX installation (when writable) or in the per-user data folder.
/// Never blocks application startup; never touches the system PATH.
/// </summary>
public sealed class FfmpegDependencyManager
{
	internal sealed record FfmpegPin(
		string Version,
		string ZipSha256,
		string ExeSha256,
		string ProbeSha256,
		string ExeEntry,
		string ProbeEntry,
		string[] Urls,
		string[] SkipEntries);

	internal static readonly FfmpegPin Pinned = new FfmpegPin(
		"8.1.1",
		"6F58CE889F59C311410F7D2B18895B33C03456463486F3B1EBC93D97A0F54541",
		"228D7A8556258DE907FDB55F36850078EBC7680B84EC30D84EA02E99BEC1D1EB",
		"0FDE260F5ABD35C9CAFD96F594CC76365A780C1B73A90E35B6A3409EA1DB1BF0",
		"ffmpeg-8.1.1-essentials_build/bin/ffmpeg.exe",
		"ffmpeg-8.1.1-essentials_build/bin/ffprobe.exe",
		new string[2]
		{
			"https://www.gyan.dev/ffmpeg/builds/packages/ffmpeg-8.1.1-essentials_build.zip",
			"https://github.com/GyanD/codexffmpeg/releases/download/8.1.1/ffmpeg-8.1.1-essentials_build.zip"
		},
		new string[1]
		{
			// ffplay.exe is part of the official essentials archive but is not used
			// by ONYX and is not extracted. Safe to skip: the whole archive is
			// authenticated by the ZIP SHA-256 pin before extraction.
			"ffmpeg-8.1.1-essentials_build/bin/ffplay.exe"
		});

	public enum DepState { Missing, Downloading, Verifying, Extracting, Ready, Failed }

	public sealed record DepSnapshot(
		string State,
		int Percent,
		string? Error,
		string? Version,
		string TargetDir,
		bool UpgradeAvailable);

	public static readonly FfmpegDependencyManager Current = new FfmpegDependencyManager();

	public event Action? Changed;

	private static readonly HttpClient Http = CreateHttp();

	// .NET 8's default TLS negotiation (system default, includes TLS 1.3) can fail
	// against some TLS middleboxes with "unexpected EOF" during the GitHub release
	// download handshake; TLS 1.2 works everywhere the official sources do.
	private static HttpClient CreateHttp()
	{
		HttpClientHandler handler = new HttpClientHandler
		{
			SslProtocols = SslProtocols.Tls12,
			AutomaticDecompression = System.Net.DecompressionMethods.None
		};
		return new HttpClient(handler)
		{
			Timeout = Timeout.InfiniteTimeSpan
		};
	}

	private static readonly string[] ForbiddenExecutableExtensions = new string[9]
	{
		".exe", ".dll", ".bat", ".cmd", ".ps1", ".scr", ".com", ".pif", ".jar"
	};

	private readonly object _gate = new object();
	private DepState _state = DepState.Missing;
	private int _percent;
	private int _progressShown = -1;
	private string? _error;
	private bool _upgrade;
	private CancellationTokenSource? _cts;
	private Task? _run;

	public DepSnapshot Snapshot()
	{
		lock (_gate)
		{
			return new DepSnapshot(_state.ToString().ToLowerInvariant(), _percent, _error, Pinned.Version, TargetDir(), _upgrade);
		}
	}

	public bool Busy
	{
		get
		{
			lock (_gate)
			{
				return _state == DepState.Downloading || _state == DepState.Verifying || _state == DepState.Extracting;
			}
		}
	}

	public void Cancel()
	{
		CancellationTokenSource? cts;
		lock (_gate)
		{
			cts = _cts;
		}
		try
		{
			cts?.Cancel();
		}
		catch (ObjectDisposedException)
		{
		}
	}

	public string TargetDir()
	{
		// Writability-aware location the probe searches - beside the app when
		// writable, per-user app data otherwise. (The manual-drop UI targets
		// FfmpegProvisioner.ManualTargetDir = toolsfmpeg instead.)
		return FfmpegProvisioner.InstallTargetDir();
	}

	/// <summary>True when a binary exists at the target whose SHA-256 matches the pin.</summary>
	public bool IsInstalled()
	{
		return VerifyInner(Pinned, TargetDir()) == null;
	}

	private static string? VerifyInner(FfmpegPin pin, string dir)
	{
		try
		{
			string exe = Path.Combine(dir, "ffmpeg.exe");
			if (!File.Exists(exe))
			{
				return "missing";
			}
			if (!Sha256File(exe).Equals(pin.ExeSha256, StringComparison.OrdinalIgnoreCase))
			{
				return "hash";
			}
			string probe = Path.Combine(dir, "ffprobe.exe");
			if (!File.Exists(probe) || !Sha256File(probe).Equals(pin.ProbeSha256, StringComparison.OrdinalIgnoreCase))
			{
				return "hash";
			}
			return null;
		}
		catch (Exception)
		{
			return "io";
		}
	}

	private string? _upgCacheKey;
	private bool _upgCacheVal;

	/// <summary>
	/// True when a working ffmpeg exists (probe finds it) but it is not the pinned
	/// version: the UI may then offer an optional one-click upgrade. Cached by the
	/// binary file signature (size + mtime) so the recorder state push - which can
	/// fire every second during a recording - never re-hashes a ~100 MB file.
	/// </summary>
	public bool DetectUpgrade(bool foundByProbe)
	{
		if (!foundByProbe || Busy)
		{
			return false;
		}
		try
		{
			string exe = Path.Combine(TargetDir(), "ffmpeg.exe");
			if (!File.Exists(exe))
			{
				return false;
			}
			FileInfo fi = new FileInfo(exe);
			string key = exe + "|" + fi.Length + "|" + fi.LastWriteTimeUtc.Ticks;
			lock (_gate)
			{
				if (key == _upgCacheKey)
				{
					return _upgCacheVal;
				}
			}
			bool v = VerifyInner(Pinned, TargetDir()) == "hash";
			lock (_gate)
			{
				_upgCacheKey = key;
				_upgCacheVal = v;
			}
			return v;
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>
	/// Runs the full download-verify-extract pipeline. Safe to call repeatedly:
	/// concurrent calls are coalesced, interrupted downloads are cleaned up, and a
	/// fresh install simply overwrites the previous binaries.
	/// </summary>
	internal async Task<bool> InstallAsync(FfmpegPin? pinOverride = null)
	{
		Task existing;
		lock (_gate)
		{
			if (Busy)
			{
				return false;
			}
			existing = _run;
		}
		if (existing != null)
		{
			try
			{
				await existing.ConfigureAwait(false);
			}
			catch
			{
			}
			lock (_gate)
			{
				if (Busy || _run != existing)
				{
					return false;
				}
			}
		}
		FfmpegPin pin = pinOverride ?? Pinned;
		Task<bool> run = InstallCoreAsync(pin);
		lock (_gate)
		{
			_run = run;
		}
		try
		{
			return await run.ConfigureAwait(false);
		}
		finally
		{
			lock (_gate)
			{
				if (_run == run)
				{
					_run = null;
				}
			}
		}
	}

	/// <summary>
	/// Test seam: run the verify+extract pipeline against an already-present archive
	/// without downloading. Not used in production paths.
	/// </summary>
	internal async Task<bool> InstallFromZipAsync(string zipPath, FfmpegPin pin)
	{
		Task existing;
		lock (_gate)
		{
			if (Busy)
			{
				return false;
			}
			existing = _run;
		}
		if (existing != null)
		{
			try
			{
				await existing.ConfigureAwait(false);
			}
			catch
			{
			}
		}
		Task<bool> run = InstallZipCoreAsync(zipPath, pin);
		lock (_gate)
		{
			_run = run;
		}
		try
		{
			return await run.ConfigureAwait(false);
		}
		finally
		{
			lock (_gate)
			{
				if (_run == run)
				{
					_run = null;
				}
			}
		}
	}

	private async Task<bool> InstallZipCoreAsync(string zipPath, FfmpegPin pin)
	{
		CancellationTokenSource cts = new CancellationTokenSource();
		lock (_gate)
		{
			_cts = cts;
			_state = DepState.Verifying;
			_percent = 100;
			_error = null;
			_upgrade = false;
		}
		Raise();
		string dir = TargetDir();
		try
		{
			Directory.CreateDirectory(dir);
			CleanTransient(dir);
			string actual = Sha256File(zipPath);
			if (!actual.Equals(pin.ZipSha256, StringComparison.OrdinalIgnoreCase))
			{
				throw new FfmpegDepException("sha-zip");
			}
			Set(DepState.Extracting, 0);
			ExtractPinned(pin, zipPath, dir, cts.Token);
			string? bad = VerifyInner(pin, dir);
			if (bad != null)
			{
				throw new FfmpegDepException("sha-exe");
			}
			WriteMarker(dir, pin);
			CleanTransient(dir);
			lock (_gate)
			{
				_state = DepState.Ready;
				_percent = 100;
				_error = null;
				_cts = null;
			}
			Raise();
			return true;
		}
		catch (OperationCanceledException)
		{
			CleanTransient(dir);
			lock (_gate)
			{
				_state = DepState.Missing;
				_percent = 0;
				_error = "canceled";
				_cts = null;
			}
			Raise();
			return false;
		}
		catch (FfmpegDepException ex)
		{
			CleanTransient(dir);
			lock (_gate)
			{
				_state = DepState.Failed;
				_error = ex.Reason;
				_cts = null;
			}
			Raise();
			return false;
		}
		catch (Exception ex)
		{
			CleanTransient(dir);
			LogService.Warn("ffmpeg dep manager install failed: " + ex.GetType().Name + ": " + ex.Message);
			lock (_gate)
			{
				_state = DepState.Failed;
				_error = "io";
				_cts = null;
			}
			Raise();
			return false;
		}
		finally
		{
			cts.Dispose();
		}
	}

	private async Task<bool> InstallCoreAsync(FfmpegPin pin)
	{
		CancellationTokenSource cts = new CancellationTokenSource();
		lock (_gate)
		{
			_cts = cts;
			_state = DepState.Downloading;
			_percent = 0;
			_error = null;
			_upgrade = false;
		}
		Raise();
		string dir = TargetDir();
		string zipPath = Path.Combine(dir, "ffmpeg.zip.part");
		try
		{
			Directory.CreateDirectory(dir);
			CleanTransient(dir);
			Set(DepState.Downloading, 0);
			await DownloadAsync(pin, zipPath, cts.Token).ConfigureAwait(false);
			Set(DepState.Verifying, 100);
			string actual = Sha256File(zipPath);
			if (!actual.Equals(pin.ZipSha256, StringComparison.OrdinalIgnoreCase))
			{
				throw new FfmpegDepException("sha-zip");
			}
			Set(DepState.Extracting, 0);
			ExtractPinned(pin, zipPath, dir, cts.Token);
			string? bad = VerifyInner(pin, dir);
			if (bad != null)
			{
				throw new FfmpegDepException("sha-exe");
			}
			WriteMarker(dir, pin);
			CleanTransient(dir);
			lock (_gate)
			{
				_state = DepState.Ready;
				_percent = 100;
				_error = null;
				_cts = null;
			}
			Raise();
			return true;
		}
		catch (OperationCanceledException)
		{
			SafeDelete(zipPath);
			CleanTransient(dir);
			lock (_gate)
			{
				_state = DepState.Missing;
				_percent = 0;
				_error = "canceled";
				_cts = null;
			}
			Raise();
			return false;
		}
		catch (FfmpegDepException ex)
		{
			SafeDelete(zipPath);
			CleanTransient(dir);
			lock (_gate)
			{
				_state = DepState.Failed;
				_error = ex.Reason;
				_cts = null;
			}
			Raise();
			return false;
		}
		catch (Exception ex)
		{
			SafeDelete(zipPath);
			CleanTransient(dir);
			LogService.Warn("ffmpeg dep manager install failed: " + ex.GetType().Name + ": " + ex.Message);
			lock (_gate)
			{
				_state = DepState.Failed;
				_error = ex is HttpRequestException ? "network" : "io";
				_cts = null;
			}
			Raise();
			return false;
		}
		finally
		{
			cts.Dispose();
		}
	}

	private async Task DownloadAsync(FfmpegPin pin, string zipPath, CancellationToken ct)
	{
		for (int i = 0; i < pin.Urls.Length; i++)
		{
			string url = pin.Urls[i];
			if (!Uri.TryCreate(url, UriKind.Absolute, out Uri uri) || !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
			{
				throw new FfmpegDepException("config");
			}
			Volatile.Write(ref _progressShown, -1);
			try
			{
				await DownloadOneAsync(uri, zipPath, ct).ConfigureAwait(false);
				return;
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception ex)
			{
				LogService.Warn("ffmpeg dep manager download failed from source " + (i + 1) + ": " + ex.GetType().Name + ": " + ex.Message);
				SafeDelete(zipPath);
			}
		}
		throw new FfmpegDepException("network");
	}

	private long _lastIndeterminateRaiseMs;

	private async Task DownloadOneAsync(Uri uri, string zipPath, CancellationToken ct)
	{
		using HttpResponseMessage resp = await Http.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
		if (!resp.IsSuccessStatusCode)
		{
			throw new FfmpegDepException("http-" + (int)resp.StatusCode);
		}
		long total = resp.Content.Headers.ContentLength.GetValueOrDefault(-1L);
		bool indeterminate = total <= 0;
		if (indeterminate)
		{
			Volatile.Write(ref _percent, -1); // UI shows an animated indeterminate bar
		}
		await using Stream input = await resp.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
		await using FileStream output = new FileStream(zipPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, FileOptions.Asynchronous);
		byte[] buffer = new byte[262144];
		long read = 0L;
		int lastRaisedPct = -2;
		while (true)
		{
			int n = await input.ReadAsync(buffer, ct).ConfigureAwait(false);
			if (n <= 0)
			{
				break;
			}
			await output.WriteAsync(buffer.AsMemory(0, n), ct).ConfigureAwait(false);
			read += n;
			if (indeterminate)
			{
				long nowMs = Environment.TickCount64;
				if (nowMs - _lastIndeterminateRaiseMs >= 500)
				{
					_lastIndeterminateRaiseMs = nowMs;
					Raise();
				}
				continue;
			}
			int pct = (int)(read * 100L / total);
			if (pct > lastRaisedPct && pct != Volatile.Read(ref _progressShown))
			{
				lastRaisedPct = pct;
				Volatile.Write(ref _progressShown, pct);
				Volatile.Write(ref _percent, Math.Min(99, pct));
				Raise();
			}
		}
		await output.FlushAsync(ct).ConfigureAwait(false);
	}

	private void ExtractPinned(FfmpegPin pin, string zipPath, string dir, CancellationToken ct)
	{
		using FileStream fs = new FileStream(zipPath, FileMode.Open, FileAccess.Read, FileShare.Read, 65536, FileOptions.Asynchronous);
		using ZipArchive archive = new ZipArchive(fs, ZipArchiveMode.Read, leaveOpen: false);
		string stage = Path.Combine(dir, ".stage");
		Directory.CreateDirectory(stage);
		try
		{
			bool sawExe = false;
			bool sawProbe = false;
			foreach (ZipArchiveEntry entry in archive.Entries)
			{
				ct.ThrowIfCancellationRequested();
				string name = entry.FullName;
				if (string.IsNullOrEmpty(name) || name.EndsWith("/", StringComparison.Ordinal))
				{
					continue;
				}
				ValidateEntryName(name);
				string ext = Path.GetExtension(name);
				bool isExecutable = ForbiddenExecutableExtensions.Contains(ext, StringComparer.OrdinalIgnoreCase);
				bool whitelisted = string.Equals(name.Replace('/', '\\'), pin.ExeEntry.Replace('/', '\\'), StringComparison.OrdinalIgnoreCase)
					|| string.Equals(name.Replace('/', '\\'), pin.ProbeEntry.Replace('/', '\\'), StringComparison.OrdinalIgnoreCase);
				bool skipped = pin.SkipEntries != null && pin.SkipEntries.Any(s => string.Equals(name.Replace('/', '\\'), s.Replace('/', '\\'), StringComparison.OrdinalIgnoreCase));
				if (isExecutable && !whitelisted && !skipped)
				{
					throw new FfmpegDepException("tamper");
				}
				if (isExecutable && !skipped)
				{
					string dest = Path.Combine(stage, Path.GetFileName(name));
					ExtractEntry(entry, dest, ct);
					if (name.EndsWith("ffmpeg.exe", StringComparison.OrdinalIgnoreCase))
					{
						sawExe = true;
						if (!Sha256File(dest).Equals(pin.ExeSha256, StringComparison.OrdinalIgnoreCase))
						{
							throw new FfmpegDepException("sha-exe");
						}
					}
					else
					{
						sawProbe = true;
						if (!Sha256File(dest).Equals(pin.ProbeSha256, StringComparison.OrdinalIgnoreCase))
						{
							throw new FfmpegDepException("sha-exe");
						}
					}
				}
			}
			if (!sawExe || !sawProbe)
			{
				throw new FfmpegDepException("layout");
			}
			// Finalize: stage copies are complete and verified; swap in place.
			File.Move(Path.Combine(stage, "ffmpeg.exe"), Path.Combine(dir, "ffmpeg.exe.new"), overwrite: true);
			File.Move(Path.Combine(stage, "ffprobe.exe"), Path.Combine(dir, "ffprobe.exe.new"), overwrite: true);
			try
			{
				File.Move(Path.Combine(dir, "ffmpeg.exe.new"), Path.Combine(dir, "ffmpeg.exe"), overwrite: true);
			}
			catch (IOException)
			{
				// A lingering ffmpeg process may hold the old file; retry after a grace period.
				Thread.Sleep(1500);
				File.Move(Path.Combine(dir, "ffmpeg.exe.new"), Path.Combine(dir, "ffmpeg.exe"), overwrite: true);
			}
			File.Move(Path.Combine(dir, "ffprobe.exe.new"), Path.Combine(dir, "ffprobe.exe"), overwrite: true);
		}
		finally
		{
			try
			{
				Directory.Delete(stage, recursive: true);
			}
			catch
			{
			}
		}
	}

	private static void ValidateEntryName(string name)
	{
		if (name.IndexOf("..", StringComparison.Ordinal) >= 0
			|| name.StartsWith('\\')
			|| name.StartsWith('/')
			|| name.IndexOf(':') >= 0
			|| Path.IsPathRooted(name))
		{
			throw new FfmpegDepException("tamper");
		}
	}

	private static void ExtractEntry(ZipArchiveEntry entry, string destPath, CancellationToken ct)
	{
		ct.ThrowIfCancellationRequested();
		FileStream output = new FileStream(destPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, FileOptions.Asynchronous);
		try
		{
			using Stream input = entry.Open();
			byte[] buffer = new byte[81920];
			while (true)
			{
				ct.ThrowIfCancellationRequested();
				int n = input.Read(buffer, 0, buffer.Length);
				if (n <= 0)
				{
					break;
				}
				output.Write(buffer, 0, n);
			}
		}
		catch
		{
			output.Dispose();
			try
			{
				File.Delete(destPath);
			}
			catch
			{
			}
			throw;
		}
		output.Dispose();
	}

	private static void CleanTransient(string dir)
	{
		SafeDelete(Path.Combine(dir, "ffmpeg.zip.part"));
		SafeDelete(Path.Combine(dir, "ffmpeg.exe.new"));
		SafeDelete(Path.Combine(dir, "ffprobe.exe.new"));
		try
		{
			string stage = Path.Combine(dir, ".stage");
			if (Directory.Exists(stage))
			{
				Directory.Delete(stage, recursive: true);
			}
		}
		catch
		{
		}
	}

	private static void SafeDelete(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch
		{
		}
	}

	private static void WriteMarker(string dir, FfmpegPin pin)
	{
		try
		{
			string json = "{\"version\":\"" + pin.Version + "\",\"zipSha256\":\"" + pin.ZipSha256.ToLowerInvariant()
				+ "\",\"installedUtc\":\"" + DateTime.UtcNow.ToString("o") + "\"}";
			File.WriteAllText(Path.Combine(dir, "ffmpeg.version.json"), json);
		}
		catch
		{
		}
	}

	private static string Sha256File(string path)
	{
		using FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 1048576, FileOptions.Asynchronous);
		using SHA256 sha = SHA256.Create();
		return Convert.ToHexString(sha.ComputeHash(fs)).ToLowerInvariant();
	}

	private void Set(DepState state, int percent)
	{
		lock (_gate)
		{
			_state = state;
			_percent = percent;
		}
		Raise();
	}

	private void Raise()
	{
		try
		{
			Changed?.Invoke();
		}
		catch
		{
		}
	}

	private sealed class FfmpegDepException : Exception
	{
		public readonly string Reason;

		public FfmpegDepException(string reason)
			: base(reason)
		{
			Reason = reason;
		}
	}
}
