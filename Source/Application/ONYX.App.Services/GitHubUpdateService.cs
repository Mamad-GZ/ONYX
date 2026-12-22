using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32;
using UC = ONYX.UpdateContract.UpdateContract;

namespace ONYX.App.Services;

// The single live update pipeline:
//
//   GitHubUpdates.CheckAsync  -> signed feed from raw.githubusercontent.com
//   GitHubUpdates.Prepare...  -> download to a private staging file, size + SHA-256
//                                verified against the signed feed, job + signed
//                                feed handed to ONYX.Updater.exe --github
//   ONYX.Updater.exe          -> re-verifies everything, waits for handoff.ready,
//                                applies with a verified backup + journal, verifies
//                                the new version starts, or rolls back.
//
// No other updater service or install mechanism exists. A failed check or
// download never touches the running installation.
public static class GitHubUpdates
{
    public enum Phase
    {
        Idle,
        Checking,
        UpToDate,
        Available,
        Downloading,
        Verifying,
        Ready,
        Applying,
        Failed,
        NetError
    }

    public sealed record Snapshot(Phase Phase, string? NewVersion, long TotalBytes, long DoneBytes, string? Error, DateTime? LastCheckUtc)
    {
        public string? AssetUrl { get; init; }
        public string? AssetName { get; init; }
        public string? ExpectedSha256 { get; init; }
        public long AssetSize { get; init; }
        public byte[]? ManifestBytes { get; init; }
        public byte[]? ManifestSignature { get; init; }
        public long FeedSequence { get; init; }
    }

    private static readonly object Gate = new object();

    private static Snapshot _snap = new Snapshot(Phase.Idle, null, 0, 0, null, null);

    private static CancellationTokenSource? _checkCts;
    private static CancellationTokenSource? _installCts;

    private static DateTime _lastCheckUtc;
    private const int AutoDebounceMinutes = 30;

    private static readonly Regex VersionRx = new Regex("^v?(?<v>[0-9]+(?:\\.[0-9]+){1,3})$", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex Hex64Rx = new Regex("^[0-9a-fA-F]{64}$", RegexOptions.CultureInvariant | RegexOptions.Compiled);

    public static event Action? Changed;

    public static Snapshot Current
    {
        get
        {
            lock (Gate) { return _snap; }
        }
    }

    public static bool IsBusy
    {
        get
        {
            lock (Gate) { return _checkCts != null || _installCts != null; }
        }
    }

    private static void Set(Func<Snapshot, Snapshot> update)
    {
        lock (Gate)
        {
            _snap = update(_snap);
        }
        try { Changed?.Invoke(); }
        catch { }
    }

    // Cancels any in-flight check/download/handoff. Used on shutdown and by
    // diagnostics; the UI has no destructive cancel button for an apply that
    // has already crossed the handoff boundary.
    public static void Cancel()
    {
        CancellationTokenSource? a;
        CancellationTokenSource? b;
        lock (Gate)
        {
            a = _checkCts;
            b = _installCts;
        }
        try { a?.Cancel(); } catch { }
        try { b?.Cancel(); } catch { }
    }

    // ------------------------------------------------------------ check flow

    public static Task CheckAsync(bool auto)
    {
        lock (Gate)
        {
            if (_checkCts != null || _installCts != null)
            {
                return Task.CompletedTask;
            }
            if (auto && (DateTime.UtcNow - _lastCheckUtc).TotalMinutes < AutoDebounceMinutes &&
                _snap.Phase != Phase.Failed && _snap.Phase != Phase.NetError)
            {
                return Task.CompletedTask;
            }
            _checkCts = new CancellationTokenSource(TimeSpan.FromSeconds(45));
        }
        return Task.Run(async () =>
        {
            CancellationTokenSource cts;
            lock (Gate) { cts = _checkCts!; }
            try
            {
                await RunCheckAsync(cts.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
            }
            catch (InvalidDataException ex)
            {
                LogService.Warn("update feed unusable: " + ex.Message);
                Set(s => s with { Phase = Phase.Failed, Error = "update.err.feed" });
            }
            catch (Exception ex)
            {
                LogService.Warn("update check failed: " + ex.GetType().Name + " - " + ex.Message);
                Set(s => s with { Phase = Phase.NetError, Error = "update.err.net" });
            }
            finally
            {
                lock (Gate)
                {
                    _checkCts?.Dispose();
                    _checkCts = null;
                }
            }
        });
    }

    private static async Task RunCheckAsync(CancellationToken ct)
    {
        Set(s => new Snapshot(Phase.Checking, null, 0, 0, null, _lastCheckUtc));
        LogService.Info("update: checking signed feed");
        using HttpResponseMessage resp = await ApiClient.GetAsync(UpdateFeed.LatestJsonUrl, ct).ConfigureAwait(false);
        if (resp.StatusCode == HttpStatusCode.NotFound)
        {
            LogService.Warn("update feed missing (404); failing closed");
            FinishFeedFailure();
            return;
        }
        resp.EnsureSuccessStatusCode();
        string json = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
        if (!UpdateFeed.TryExtractSignature(json, out byte[] signature, out string? reason))
        {
            LogService.Warn("update signature missing: " + reason);
            FinishFeedFailure();
            return;
        }
        byte[] body = UpdateFeed.ReconstructManifestBytes(json);
        if (!UpdateFeed.VerifySignature(body, signature, AppInfo.UpdateManifestPublicKeyXml))
        {
            LogService.Warn("update signature rejected");
            FinishFeedFailure();
            return;
        }
        UpdateFeed.Feed? feed = UpdateFeed.ParseReleaseManifest(body, AppInfo.BuildSequence, out reason);
        if (feed == null)
        {
            LogService.Warn("update manifest rejected: " + reason);
            FinishFeedFailure();
            return;
        }
        Version? remote = ParseVersion(feed.Version);
        Version? current = ParseVersion(AppInfo.Version);
        if (remote == null || current == null)
        {
            throw new InvalidDataException("unparsable version in signed feed");
        }
        if (Compare(remote, current) <= 0)
        {
            FinishUpToDate();
            return;
        }
        (bool installed, _) = DetectInstall();
        if (!installed)
        {
            LogService.Warn("update requires an installed ONYX copy");
            FinishFeedFailure();
            return;
        }
        UpdateFeed.FeedAsset asset = feed.Setup;
        if (asset == null || !IsAllowedAssetUrl(asset.Url, asset.Name) || !Hex64Rx.IsMatch(asset.Sha256))
        {
            LogService.Warn("update asset descriptor rejected");
            FinishFeedFailure();
            return;
        }
        bool assetAvailable = await VerifyAssetAvailableAsync(asset.Url, asset.Size, ct).ConfigureAwait(false);
        if (!assetAvailable)
        {
            LogService.Warn("update asset unavailable; failing closed: " + asset.Url);
            FinishFeedFailure();
            return;
        }
        _lastCheckUtc = DateTime.UtcNow;
        Set(s => new Snapshot(Phase.Available, remote.ToString(3), asset.Size, 0, null, _lastCheckUtc)
        {
            AssetUrl = asset.Url,
            AssetName = asset.Name,
            ExpectedSha256 = asset.Sha256.ToLowerInvariant(),
            AssetSize = asset.Size,
            ManifestBytes = body,
            ManifestSignature = signature,
            FeedSequence = feed.Sequence
        });
        LogService.Info("update available: v" + remote + " (" + asset.Name + ", " + asset.Size + " bytes)");
    }

    // ---------------------------------------------------- asset availability

    private static async Task<bool> VerifyAssetAvailableAsync(string assetUrl, long expectedSize, CancellationToken ct)
    {
        // Strategy: try HEAD first (fast, meta-only), fall back to a minimal GET
        // with Range: bytes=0-0 if HEAD is unsupported or returns anything other
        // than 200/404. Use a short timeout so a stuck server does not block the check.
        const int timeoutSeconds = 10;
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));

        // ---------- Attempt 1: HEAD ----------
        try
        {
            using var headReq = new HttpRequestMessage(HttpMethod.Head, assetUrl);
            using var headResp = await ApiClient.SendAsync(headReq, ct).ConfigureAwait(false);
            if (headResp.StatusCode == HttpStatusCode.NotFound || headResp.StatusCode == HttpStatusCode.Gone)
                return false;
            if (headResp.StatusCode == HttpStatusCode.OK)
                return true; // HEAD 200 → server answered; size check deferred to download
        }
        catch (OperationCanceledException)
        {
            LogService.Warn("update asset HEAD check timed out: " + assetUrl);
            return false;
        }
        catch (HttpRequestException)
        {
            // HTTP-level error (e.g. 5xx, connectivity) – fall through to minimal GET.
        }
        catch
        {
            // Any other unexpected error – treat as unavailable.
            LogService.Warn("update asset HEAD check unexpected error: " + assetUrl);
            return false;
        }

        // ---------- Attempt 2: minimal GET (Range: bytes=0-0) ----------
        try
        {
            using var getReq = new HttpRequestMessage(HttpMethod.Get, assetUrl);
            getReq.Headers.Range = new RangeHeaderValue(0, 0);
            using var getResp = await ApiClient.SendAsync(getReq, ct).ConfigureAwait(false);
            if (getResp.StatusCode == HttpStatusCode.NotFound || getResp.StatusCode == HttpStatusCode.Gone)
                return false;
            if (getResp.StatusCode == HttpStatusCode.OK)
            {
                // Content-Length may or may not be sent by GitHub for streaming assets;
                // if present and matches, great; otherwise the full download will re-verify.
                if (getResp.Content.Headers.ContentLength.HasValue &&
                    getResp.Content.Headers.ContentLength.Value == expectedSize)
                    return true;
                // 200 OK with no/ mismatched Content-Length: still consider available;
                // the downstream DownloadToFileAsync independently verifies size and SHA-256.
                return true;
            }
            // Any other non-2xx/4xx/5xx status → unavailable.
            return false;
        }
        catch (OperationCanceledException)
        {
            LogService.Warn("update asset minimal GET check timed out: " + assetUrl);
            return false;
        }
        catch (HttpRequestException)
        {
            // Network-level error during GET – unavailable.
            LogService.Warn("update asset minimal GET check HTTP error: " + assetUrl);
            return false;
        }
        catch
        {
            // Any other unexpected error – unavailable.
            LogService.Warn("update asset minimal GET check unexpected error: " + assetUrl);
            return false;
        }
    }

    private static void FinishUpToDate()
    {
        _lastCheckUtc = DateTime.UtcNow;
        Set(s => new Snapshot(Phase.UpToDate, null, 0, 0, null, _lastCheckUtc));
    }

    private static void FinishFeedFailure()
    {
        _lastCheckUtc = DateTime.UtcNow;
        Set(s => new Snapshot(Phase.Failed, null, 0, 0, "update.err.feed", _lastCheckUtc));
    }

    // ---------------------------------------------------- download / handoff

    public static Task<bool> PrepareHandoffAsync()
    {
        Snapshot start;
        lock (Gate)
        {
            if (_installCts != null || _checkCts != null)
            {
                Set(s => s with { Phase = Phase.Failed, Error = "update.err.busy" });
                return Task.FromResult(false);
            }
            start = _snap;
            if (start.Phase != Phase.Available || start.AssetUrl == null || start.AssetName == null ||
                start.NewVersion == null || start.ManifestBytes == null || start.ManifestSignature == null)
            {
                return Task.FromResult(false);
            }
            _installCts = new CancellationTokenSource(TimeSpan.FromMinutes(35));
        }
        return Task.Run(async () =>
        {
            CancellationTokenSource cts;
            lock (Gate) { cts = _installCts!; }
            string? versionDir = null;
            try
            {
                (bool installed, string targetDir) = DetectInstall();
                if (!installed)
                {
                    LogService.Warn("update apply requires an installed ONYX copy");
                    Set(s => s with { Phase = Phase.Failed, Error = "update.err.generic" });
                    return false;
                }
                if (!TryVerifyFeedSnapshot(start, out UpdateFeed.FeedAsset? feedAsset, out string? feedReason) || feedAsset == null)
                {
                    LogService.Warn("update feed revalidation failed: " + feedReason);
                    Set(s => s with { Phase = Phase.Failed, Error = "update.err.feed" });
                    return false;
                }

                versionDir = Path.Combine(StagingDir(), SanitizeFileName(start.NewVersion));
                Directory.CreateDirectory(versionDir);
                long need = Math.Max(1, feedAsset.Size) * 3 + 536870912L;
                DriveInfo drive = new DriveInfo(Path.GetPathRoot(Path.GetFullPath(versionDir)) ?? "C:\\");
                if (drive.AvailableFreeSpace < need)
                {
                    Set(s => s with { Phase = Phase.Failed, Error = "update.err.disk" });
                    return false;
                }

                string expectedName = SanitizeFileName(feedAsset.Name);
                string expectedHash = feedAsset.Sha256;
                string assetPath;
                byte[] hash;
                if (TryGetValidCachedAsset(StagingDir(), start.NewVersion, feedAsset.Name, feedAsset.Size, expectedHash,
                        out string cachedPath, out string cacheReason, out byte[] cachedHash))
                {
                    assetPath = cachedPath;
                    hash = cachedHash;
                    Set(s => s with { Phase = Phase.Verifying, DoneBytes = feedAsset.Size, TotalBytes = feedAsset.Size });
                    LogService.Info("update: reusing verified cached asset " + assetPath + " (" + cacheReason + ")");
                }
                else
                {
                    LogService.Info("update: cache miss (" + cacheReason + "); downloading " + feedAsset.Name);
                    assetPath = Path.Combine(versionDir, expectedName);
                    // A stale completed file that failed revalidation is discarded
                    // before a fresh atomic download writes its .part file.
                    TryDelete(assetPath);
                    Set(s => s with { Phase = Phase.Downloading, Error = null, DoneBytes = 0, TotalBytes = feedAsset.Size });
                    hash = await DownloadToFileAsync(feedAsset.Url, assetPath, feedAsset.Size, expectedHash, cts.Token).ConfigureAwait(false);
                    Set(s => s with { Phase = Phase.Verifying });
                    // Defense in depth: DownloadToFileAsync already refuses to
                    // publish a file that does not match the signed size/hash,
                    // but a completed path is never trusted without a final check.
                    if (!HexMatches(expectedHash, hash) || new FileInfo(assetPath).Length != feedAsset.Size)
                    {
                        TryDelete(assetPath);
                        LogService.Error("update asset SHA-256/size mismatch; download discarded");
                        Set(s => s with { Phase = Phase.Failed, Error = "update.err.hash" });
                        return false;
                    }
                }

                Job job = new Job
                {
                    mode = "installed",
                    target = targetDir,
                    asset = assetPath,
                    assetName = feedAsset.Name,
                    sha256 = ToHex(hash),
                    size = feedAsset.Size,
                    version = start.NewVersion,
                    lang = UiLang.IsEn ? "en" : "fa",
                    manifest = Convert.ToBase64String(start.ManifestBytes),
                    signature = Convert.ToBase64String(start.ManifestSignature)
                };
                string jobPath = Path.Combine(versionDir, UC.JobFile);
                File.WriteAllBytes(jobPath, JsonSerializer.SerializeToUtf8Bytes(job, JsonOpts));

                // Download and verification are complete. Ready is reachable and
                // meaningful; installation begins only after this point.
                Set(s => s with { Phase = Phase.Ready, DoneBytes = s.TotalBytes });
                LogService.Info("update prepared; launching ONYX.Updater.exe");
                bool ok = await HandoffAsync(jobPath, versionDir, cts.Token).ConfigureAwait(false);
                if (!ok)
                {
                    CleanupStaging(versionDir);
                }
                return ok;
            }
            catch (OperationCanceledException)
            {
                Set(s => s with { Phase = Phase.Failed, Error = "update.err.timeout" });
                return false;
            }
            catch (HttpRequestException)
            {
                Set(s => s with { Phase = Phase.NetError, Error = "update.err.net" });
                return false;
            }
            catch (InvalidDataException ex)
            {
                LogService.Warn("update download rejected: " + ex.Message);
                Set(s => s with { Phase = Phase.Failed, Error = "update.err.hash" });
                return false;
            }
            catch (Exception ex)
            {
                LogService.Warn("update prepare failed: " + ex.GetType().Name + " - " + ex.Message);
                Set(s => s with { Phase = Phase.Failed, Error = "update.err.generic" });
                return false;
            }
            finally
            {
                lock (Gate)
                {
                    _installCts?.Dispose();
                    _installCts = null;
                }
            }
        });
    }

    private static async Task<bool> HandoffAsync(string jobPath, string versionDir, CancellationToken ct)
    {
        string updater = Path.Combine(AppContext.BaseDirectory, "ONYX.Updater.exe");
        if (!File.Exists(updater))
        {
            Set(s => s with { Phase = Phase.Failed, Error = "update.err.noupdater" });
            return false;
        }
        string ready = Path.Combine(versionDir, UC.HandoffReadyFile);
        string error = Path.Combine(versionDir, UC.HandoffErrorFile);
        string abort = Path.Combine(versionDir, UC.HandoffAbortFile);
        TryDelete(ready);
        TryDelete(error);
        // A stale abort marker from an earlier attempt must never cancel this one.
        TryDelete(abort);
        Process? proc;
        try
        {
            proc = Process.Start(new ProcessStartInfo(updater)
            {
                UseShellExecute = true,
                WorkingDirectory = AppContext.BaseDirectory,
                Arguments = "--github \"" + jobPath + "\" --wait " + Environment.ProcessId.ToString(System.Globalization.CultureInfo.InvariantCulture)
            });
        }
        catch (Exception ex)
        {
            LogService.Warn("updater launch failed: " + ex.Message);
            Set(s => s with { Phase = Phase.Failed, Error = "update.err.noupdater" });
            return false;
        }
        if (proc == null)
        {
            Set(s => s with { Phase = Phase.Failed, Error = "update.err.noupdater" });
            return false;
        }
        DateTime deadline = DateTime.UtcNow + TimeSpan.FromMinutes(3);
        bool handedOff = false;
        bool updaterFinished = false;
        try
        {
            while (DateTime.UtcNow < deadline && !ct.IsCancellationRequested)
            {
                if (File.Exists(ready))
                {
                    handedOff = true;
                    Set(s => s with { Phase = Phase.Applying, Error = null });
                    return true;
                }
                if (File.Exists(error))
                {
                    string msg = SafeRead(error);
                    Set(s => s with { Phase = Phase.Failed, Error = NormalizeErrorKey(msg) });
                    // The updater is leaving on its own with a result: give it a
                    // moment to finish writing update-result.json instead of
                    // killing it in the middle of its own error reporting.
                    updaterFinished = WaitForUpdaterExit(proc, TimeSpan.FromSeconds(5));
                    return false;
                }
                if (proc.HasExited)
                {
                    updaterFinished = true;
                    break;
                }
                await Task.Delay(200, ct).ConfigureAwait(false);
            }
            Set(s => s with { Phase = Phase.Failed, Error = "update.err.handoff" });
            return false;
        }
        finally
        {
            // If ONYX did not accept the handoff, the updater must never keep
            // running and touch files after this method returns. Ask every
            // instance (the relocated copy and a possible elevated child) to
            // stop with the cooperative marker first; killing only the process
            // we started would leave its children running.
            if (!handedOff && !updaterFinished)
            {
                try
                {
                    File.WriteAllText(abort, DateTime.UtcNow.ToString("o"));
                }
                catch
                {
                }
                if (!WaitForUpdaterExit(proc, TimeSpan.FromSeconds(10)))
                {
                    KillUpdater(proc);
                }
            }
        }
    }

    private static bool WaitForUpdaterExit(Process proc, TimeSpan timeout)
    {
        try
        {
            return proc.WaitForExit((int)timeout.TotalMilliseconds);
        }
        catch
        {
            return false;
        }
    }

    private static void KillUpdater(Process proc)
    {
        try
        {
            if (!proc.HasExited)
            {
                proc.Kill();
            }
        }
        catch
        {
        }
    }

    private static string NormalizeErrorKey(string raw)
    {
        string s = (raw ?? "").Trim();
        if (s.StartsWith("update.err.", StringComparison.Ordinal))
        {
            return s.Split('\n')[0].Trim();
        }
        return "update.err.generic";
    }

    // ---------------------------------------------------------- result / gate

    public const string ProgressMarkerName = UC.ProgressMarkerName;
    public const string RecoveryFailFlagName = UC.RecoveryFailFlagName;

    public static bool PendingStartupRecovery()
    {
        try
        {
            // An interrupted installed update must be repaired, not silently ignored.
            return File.Exists(Path.Combine(AppContext.BaseDirectory, UC.ProgressMarkerName));
        }
        catch
        {
            return false;
        }
    }

    public static bool RecoveryPreviouslyFailed()
    {
        try
        {
            return File.Exists(Path.Combine(AppContext.BaseDirectory, UC.RecoveryFailFlagName));
        }
        catch
        {
            return false;
        }
    }

    public static void ClearRecoveryFailFlag()
    {
        TryDelete(Path.Combine(AppContext.BaseDirectory, UC.RecoveryFailFlagName));
    }

    public static void ConsumeLastResult()
    {
        string path = ResultPath();
        if (!File.Exists(path))
        {
            return;
        }
        try
        {
            UpdateResult? result = JsonSerializer.Deserialize<UpdateResult>(File.ReadAllBytes(path), JsonOpts);
            File.Delete(path);
            if (result == null)
            {
                return;
            }
            if (string.Equals(result.status, "failed", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(result.status, "recovery-failed", StringComparison.OrdinalIgnoreCase))
            {
                string key = string.IsNullOrWhiteSpace(result.error) ? "update.err.generic" : result.error;
                LogService.Error("last update attempt failed: " + key + (string.IsNullOrWhiteSpace(result.detail) ? "" : " - " + result.detail));
                Set(s => new Snapshot(Phase.Failed, null, 0, 0, NormalizeErrorKey(key), _lastCheckUtc));
            }
            else
            {
                LogService.Info("last update attempt: " + result.status + " v" + (result.version ?? "?"));
            }
        }
        catch (Exception ex)
        {
            LogService.Warn("could not read update result: " + ex.GetType().Name + " - " + ex.Message);
        }
    }

    // --------------------------------------------------------------- helpers

    private static readonly HttpClient ApiClient = NewClient(TimeSpan.FromSeconds(30));
    private static readonly HttpClient DownloadClient = NewClient(Timeout.InfiniteTimeSpan);

    private static HttpClient NewClient(TimeSpan timeout)
    {
        HttpClient client = new HttpClient(new SocketsHttpHandler
        {
            AutomaticDecompression = DecompressionMethods.None,
            ConnectTimeout = TimeSpan.FromSeconds(15),
            PooledConnectionLifetime = TimeSpan.FromMinutes(10)
        }, disposeHandler: true)
        {
            Timeout = timeout
        };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("ONYX/" + (AppInfo.Version ?? "1.0"));
        return client;
    }

    private static string StagingDir()
    {
        return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), UC.AppFolder, UC.StagingFolder);
    }

    private static string ResultPath()
    {
        return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), UC.AppFolder, UC.ResultFile);
    }

    // Re-verifies the signed feed immediately before any cache or download
    // decision. A snapshot cannot be trusted on its own, even though it was
    // verified when the check ran.
    internal static bool TryVerifyFeedSnapshot(Snapshot s, out UpdateFeed.FeedAsset? asset, out string? reason)
    {
        asset = null;
        reason = null;
        if (s.ManifestBytes == null || s.ManifestSignature == null || string.IsNullOrWhiteSpace(s.NewVersion))
        {
            reason = "snapshot has no signed feed";
            return false;
        }
        if (!UpdateFeed.VerifySignature(s.ManifestBytes, s.ManifestSignature, AppInfo.UpdateManifestPublicKeyXml))
        {
            reason = "feed signature rejected";
            return false;
        }
        UpdateFeed.Feed? feed = UpdateFeed.ParseReleaseManifest(s.ManifestBytes, AppInfo.BuildSequence, out reason);
        if (feed == null)
        {
            return false;
        }
        if (!string.Equals(feed.Version, s.NewVersion, StringComparison.Ordinal) || s.AssetSize <= 0 ||
            s.AssetUrl == null || s.AssetName == null)
        {
            reason = "snapshot does not match signed feed";
            return false;
        }
        UpdateFeed.FeedAsset selected = feed.Setup;
        if (selected == null || !string.Equals(selected.Name, s.AssetName, StringComparison.Ordinal) ||
            selected.Size != s.AssetSize || !Hex64Rx.IsMatch(selected.Sha256) ||
            (s.ExpectedSha256 != null && !string.Equals(s.ExpectedSha256, selected.Sha256, StringComparison.OrdinalIgnoreCase)) ||
            !IsAllowedAssetUrl(selected.Url, selected.Name))
        {
            reason = "signed feed asset identity mismatch";
            return false;
        }
        asset = selected;
        reason = "signed feed revalidated";
        return true;
    }

    // Searches the current per-version staging folder first, then the legacy
    // root staging folder. Only a completed file whose size AND SHA-256 match
    // the signed feed is eligible; .part files are never considered.
    internal static bool TryGetValidCachedAsset(string stagingRoot, string version, string assetName,
        long expectedSize, string expectedSha256, out string path, out string reason, out byte[] sha256)
    {
        path = "";
        sha256 = Array.Empty<byte>();
        reason = "no completed cached asset";
        if (string.IsNullOrWhiteSpace(stagingRoot) || string.IsNullOrWhiteSpace(assetName) ||
            expectedSize <= 0 || !Hex64Rx.IsMatch(expectedSha256))
        {
            reason = "invalid cache lookup parameters";
            return false;
        }
        string fileName = SanitizeFileName(assetName);
        string[] dirs =
        {
            Path.Combine(stagingRoot, SanitizeFileName(version)),
            stagingRoot
        };
        foreach (string dir in dirs)
        {
            string candidate = Path.Combine(dir, fileName);
            if (!File.Exists(candidate))
            {
                continue;
            }
            try
            {
                if (new FileInfo(candidate).Length != expectedSize)
                {
                    reason = "cached file " + candidate + " has wrong size";
                    continue;
                }
                using FileStream fs = new FileStream(candidate, FileMode.Open, FileAccess.Read, FileShare.Read, 262144, FileOptions.SequentialScan);
                sha256 = SHA256.HashData(fs);
                if (!HexMatches(expectedSha256, sha256))
                {
                    reason = "cached file " + candidate + " has wrong SHA-256";
                    sha256 = Array.Empty<byte>();
                    continue;
                }
                path = candidate;
                reason = "verified cache hit at " + candidate;
                return true;
            }
            catch (Exception ex)
            {
                reason = "cached file " + candidate + " could not be validated: " + ex.GetType().Name;
                sha256 = Array.Empty<byte>();
            }
        }
        if (string.IsNullOrEmpty(reason))
        {
            reason = "no completed cached asset";
        }
        return false;
    }

    // Streams the asset into "<dest>.part" while hashing it. The write stream is
    // CLOSED before the completed file is validated and renamed into place: the
    // original production failure renamed the .part while its FileShare.None
    // stream was still open, which Windows rejects with ERROR_SHARING_VIOLATION
    // exactly when the progress bar reached 100%. The file is published only
    // after the exact size and the signed SHA-256 both match; every failure
    // deletes the .part so no half-verified file can ever enter the cache.
    internal static async Task<byte[]> DownloadToFileAsync(string url, string dest, long expectedSize,
        string expectedSha256, CancellationToken ct)
    {
        string tmp = dest + ".part";
        try
        {
            using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Get, url);
            using HttpResponseMessage resp = await DownloadClient.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
            resp.EnsureSuccessStatusCode();
            long? len = resp.Content.Headers.ContentLength;
            if (len.HasValue && expectedSize > 0 && len.Value != expectedSize)
            {
                throw new InvalidDataException("asset size changed mid-flight");
            }
            long total = len.GetValueOrDefault(expectedSize);
            Set(s => s with { TotalBytes = total, DoneBytes = 0 });
            byte[] hash;
            long done = 0;
            // The using block (not a using declaration) is deliberate: the handle
            // must be closed before the rename below, and a using declaration
            // would keep it open until the end of this method.
            using (FileStream fs = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None, 262144, FileOptions.Asynchronous))
            {
                using SHA256 sha = SHA256.Create();
                byte[] buffer = new byte[262144];
                Stopwatch sw = Stopwatch.StartNew();
                Stopwatch stall = Stopwatch.StartNew();
                long lastReport = -1000;
                Stream stream = await resp.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
                int read;
                while ((read = await stream.ReadAsync(buffer, ct).ConfigureAwait(false)) > 0)
                {
                    await fs.WriteAsync(buffer.AsMemory(0, read), ct).ConfigureAwait(false);
                    sha.TransformBlock(buffer, 0, read, null, 0);
                    done += read;
                    stall.Restart();
                    if (sw.ElapsedMilliseconds - lastReport >= 120)
                    {
                        lastReport = sw.ElapsedMilliseconds;
                        long d = done;
                        Set(s => s with { DoneBytes = d });
                    }
                    if (stall.Elapsed > TimeSpan.FromSeconds(90))
                    {
                        throw new TimeoutException("download stalled");
                    }
                }
                sha.TransformFinalBlock(Array.Empty<byte>(), 0, 0);
                hash = sha.Hash!;
                await fs.FlushAsync(ct).ConfigureAwait(false);
            }
            if (expectedSize > 0 && done != expectedSize)
            {
                throw new InvalidDataException("asset size mismatch after download");
            }
            if (new FileInfo(tmp).Length != done)
            {
                throw new InvalidDataException("asset size changed after download");
            }
            if (!string.IsNullOrEmpty(expectedSha256) && !HexMatches(expectedSha256, hash))
            {
                throw new InvalidDataException("asset sha256 mismatch");
            }
            PublishCompletedFile(tmp, dest);
            Set(s => s with { DoneBytes = done });
            return hash;
        }
        catch
        {
            TryDelete(tmp);
            throw;
        }
    }

    // Publishes an already validated download. Only transient sharing
    // violations (a scanner or indexer briefly holding the freshly written
    // file) are retried; any other error propagates immediately.
    private static void PublishCompletedFile(string source, string dest)
    {
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                File.Move(source, dest, overwrite: true);
                return;
            }
            catch (IOException) when (attempt < 4)
            {
                Thread.Sleep(150 * attempt);
            }
        }
    }

    // Installed detection: the Inno uninstaller is the primary signal, the
    // Uninstall registry entry is the secondary one. Anything else is not an
    // installed ONYX copy, and updates fail closed.
    internal static (bool installed, string dir) DetectInstall()
    {
        string appDir = Normalize(Path.GetFullPath(AppContext.BaseDirectory));
        if (File.Exists(Path.Combine(appDir, "unins000.exe")))
        {
            return (true, appDir);
        }
        string[][] roots =
        {
            new[] { @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall", "HKLM64" },
            new[] { @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall", "HKLM32" },
            new[] { @"Software\Microsoft\Windows\CurrentVersion\Uninstall", "HKCU" }
        };
        foreach (string[] root in roots)
        {
            try
            {
                using RegistryKey baseKey = root[1] == "HKLM64"
                    ? RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64)
                    : root[1] == "HKLM32"
                        ? RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32)
                        : RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Default);
                using RegistryKey? key = baseKey.OpenSubKey(root[0]);
                if (key == null)
                {
                    continue;
                }
                foreach (string sub in key.GetSubKeyNames())
                {
                    try
                    {
                        using RegistryKey? sk = key.OpenSubKey(sub);
                        string loc = (sk?.GetValue("InstallLocation") as string ?? "").Trim().Trim('"');
                        if (loc.Length > 0 && string.Equals(Normalize(Path.GetFullPath(loc)), appDir, StringComparison.OrdinalIgnoreCase))
                        {
                            return (true, appDir);
                        }
                    }
                    catch
                    {
                    }
                }
            }
            catch
            {
            }
        }
        return (false, appDir);
    }

    internal static string Normalize(string path)
    {
        return (path ?? "").TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
    }

    internal static Version? ParseVersion(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }
        Match m = VersionRx.Match(text.Trim());
        if (!m.Success || !Version.TryParse(m.Groups["v"].Value, out Version? v))
        {
            return null;
        }
        return v;
    }

    // Numeric compare on major/minor/build; revision is intentionally ignored.
    internal static int Compare(Version a, Version b)
    {
        int r = a.Major.CompareTo(b.Major);
        if (r != 0) return r;
        r = a.Minor.CompareTo(b.Minor);
        if (r != 0) return r;
        return Math.Max(0, a.Build).CompareTo(Math.Max(0, b.Build));
    }

    internal static bool IsAllowedAssetUrl(string url, string name)
    {
        return url.StartsWith(UpdateFeed.AllowedDownloadPrefix, StringComparison.Ordinal) &&
            url.EndsWith(name, StringComparison.Ordinal) &&
            !url.Contains("..", StringComparison.Ordinal);
    }

    internal static string SanitizeFileName(string name)
    {
        foreach (char c in Path.GetInvalidFileNameChars())
        {
            name = name.Replace(c, '_');
        }
        return name.Length > 120 ? name.Substring(0, 120) : name;
    }

    internal static bool HexMatches(string? expected, byte[] actual)
    {
        return expected != null && Hex64Rx.IsMatch(expected) &&
            string.Equals(expected, ToHex(actual), StringComparison.OrdinalIgnoreCase);
    }

    internal static string ToHex(byte[] bytes)
    {
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    public static bool IsNetworkError(Exception ex)
    {
        for (Exception? e = ex; e != null; e = e.InnerException)
        {
            if (e is HttpRequestException || e is IOException || e is SocketException ||
                e is TaskCanceledException || e is ObjectDisposedException || e is TimeoutException)
            {
                return true;
            }
        }
        return false;
    }

    private static void CleanupStaging(string dir)
    {
        // handoff.abort is deliberately kept: a relocated/elevated updater child
        // may still be alive and it is the only cooperative stop signal. The
        // next handoff deletes a stale marker before doing anything.
        foreach (string name in new[] { UC.JobFile, UC.HandoffReadyFile, UC.HandoffErrorFile })
        {
            TryDelete(Path.Combine(dir, name));
        }
        foreach (string file in Directory.GetFiles(dir, "*.part"))
        {
            TryDelete(file);
        }
        // Completed, hash-verified assets are a cache: never delete them here.
        // Only partial downloads and failed handoff artifacts are cleaned up.
    }

    private static void TryDelete(string path)
    {
        try
        {
            if (File.Exists(path)) File.Delete(path);
        }
        catch
        {
        }
    }

    private static string SafeRead(string path)
    {
        try
        {
            return File.ReadAllText(path).Trim();
        }
        catch
        {
            return "";
        }
    }

    private static readonly JsonSerializerOptions JsonOpts = new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public sealed class Job
    {
        [JsonPropertyName("mode")] public string mode { get; set; } = "";
        [JsonPropertyName("target")] public string target { get; set; } = "";
        [JsonPropertyName("asset")] public string asset { get; set; } = "";
        [JsonPropertyName("assetName")] public string assetName { get; set; } = "";
        [JsonPropertyName("sha256")] public string sha256 { get; set; } = "";
        [JsonPropertyName("size")] public long size { get; set; }
        [JsonPropertyName("version")] public string version { get; set; } = "";
        [JsonPropertyName("lang")] public string lang { get; set; } = "en";
        [JsonPropertyName("manifest")] public string manifest { get; set; } = "";
        [JsonPropertyName("signature")] public string signature { get; set; } = "";
    }

    public sealed class UpdateResult
    {
        [JsonPropertyName("status")] public string? status { get; set; }
        [JsonPropertyName("mode")] public string? mode { get; set; }
        [JsonPropertyName("version")] public string? version { get; set; }
        [JsonPropertyName("error")] public string? error { get; set; }
        [JsonPropertyName("detail")] public string? detail { get; set; }
        [JsonPropertyName("atUtc")] public string? atUtc { get; set; }
    }
}
