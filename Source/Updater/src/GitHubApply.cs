using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Win32;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;
using System.Security.Principal;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using UC = ONYX.UpdateContract.UpdateContract;

namespace ONYX.Updater
{
    // The only update applier in ONYX.
    //
    //   --github "<job>" --wait <pid>   download/verify/handoff already done by the app
    //   --recover "<target>" --lang xx  repair an interrupted transaction on next start
    //   --selftest <report>              execute the file engine against temporary trees
    //
    // Invariants:
    //   1. The signed feed and the asset hash are re-verified here; job.json alone
    //      is never trusted for identity, URL, size or hash.
    //   2. A full, hash-verified backup exists before the first target file changes.
    //   3. A journal is written before that first change and removed only after the
    //      new installation has been verified and observed to start.
    //   4. Any failure after handoff restores the backup; a rollback failure leaves
    //      the journal and backup intact for the startup recovery gate.
    internal static class GitHubApply
    {
        // Public key only. No private key, token or credential is present in the updater.
        private const string TrustedPublicKeyXml = "<RSAKeyValue><Modulus>yG71JppaY16aYbp5BL3kmGrBGxrfexx63jJVlmN1sMwZ2KZzp0D/xMFxhBbMd47LfKpHk3bZtG2Fy51r+HfTlIs52uqaglOIKYSS+TK/wjnSyd4whAfRHDUSDFtCYQXLOS6sKqrIqQXIXQw3GQo3UjTGWNhL+XId0cbT7dBYMElEyS0btMt8I0WJ5SU/83m6rLQuk9T+L9Ef07iHRoQlM5Qhx1abH4sZ2qCi0aeOa3OtoB3MxPqQvwqDS4gV3BVRwCY+SP3aJ35KK1S0rzA+MUEF/SnyJUWeQaJaOuHZa4gGbC0fLZM0r3YkpKTvu4Jm3gnv2CDFVXgt/wDONI/s2Q==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";
        private const string AllowedDownloadPrefix = "https://github.com/Mamad-GZ/ONYX/releases/download/";
        private const string FeedSchema = "onyx-release-manifest/1";
        private const string ApplyMutexName = @"Local\ONYX.Updater.GitHub.Apply";
        private const string RecoveryMutexName = @"Local\ONYX.Updater.Recovery";
        private const string HelperServiceName = "ONYXNetworkHelper";
        private const string InstallerLogName = "update-installer.log";
        private const string SelfRelocatedArg = "--relocated";
        private const string BaseDirArg = "--basedir";
        private const string SelfReplaceSuffix = ".old";

        private static readonly TimeSpan AppExitTimeout = TimeSpan.FromSeconds(120);
        private static readonly TimeSpan LockGrace = TimeSpan.FromSeconds(20);
        private static readonly TimeSpan HandoffTimeout = TimeSpan.FromMinutes(3);
        private static readonly TimeSpan InstallerTimeout = TimeSpan.FromMinutes(30);
        private static readonly TimeSpan StartupVerifyTimeout = TimeSpan.FromSeconds(60);
        private const long FreeSpaceMargin = 536870912L;
        private const int MaxManifestBytes = 8000000;

        [DataContract]
        internal sealed class UpdateJob
        {
            [DataMember(Name = "mode")] public string mode = "";
            [DataMember(Name = "target")] public string target = "";
            [DataMember(Name = "asset")] public string asset = "";
            [DataMember(Name = "assetName")] public string assetName = "";
            [DataMember(Name = "sha256")] public string sha256 = "";
            [DataMember(Name = "size")] public long size;
            [DataMember(Name = "version")] public string version = "";
            [DataMember(Name = "lang")] public string lang = "en";
            [DataMember(Name = "manifest")] public string manifest = "";   // base64 signed feed body
            [DataMember(Name = "signature")] public string signature = ""; // base64 RSA signature
        }

        [DataContract]
        internal sealed class UpdateResult
        {
            [DataMember(Name = "status")] public string status = "";
            [DataMember(Name = "mode")] public string mode = "";
            [DataMember(Name = "version")] public string version = "";
            [DataMember(Name = "error")] public string error = "";
            [DataMember(Name = "detail")] public string detail = "";
            [DataMember(Name = "atUtc")] public string atUtc = "";
        }

        [DataContract]
        internal sealed class FeedAsset
        {
            [DataMember(Name = "name")] public string name = "";
            [DataMember(Name = "url")] public string url = "";
            [DataMember(Name = "size")] public long size;
            [DataMember(Name = "sha256")] public string sha256 = "";
        }

        [DataContract]
        internal sealed class SignedFeed
        {
            [DataMember(Name = "schema")] public string schema = "";
            [DataMember(Name = "version")] public string version = "";
            [DataMember(Name = "sequence")] public long sequence;
            [DataMember(Name = "key_id")] public string keyId = "";
            [DataMember(Name = "assets")] public FeedAsset[] assets = new FeedAsset[0];
        }

        [DataContract]
        internal sealed class PayloadFile
        {
            [DataMember(Name = "path")] public string path = "";
            [DataMember(Name = "size")] public long size;
            [DataMember(Name = "sha256")] public string sha256 = "";
        }

        [DataContract]
        internal sealed class PayloadManifest
        {
            [DataMember(Name = "version")] public string version = "";
            [DataMember(Name = "files")] public PayloadFile[] files = new PayloadFile[0];
        }

        [DataContract]
        internal sealed class SnapshotManifest
        {
            [DataMember(Name = "version")] public string version = "";
            [DataMember(Name = "mode")] public string mode = "";
            [DataMember(Name = "target")] public string target = "";
            [DataMember(Name = "createdUtc")] public string createdUtc = "";
            [DataMember(Name = "files")] public PayloadFile[] files = new PayloadFile[0];
        }

        internal sealed class TransactionJournal
        {
            public string Backup = "";
            public string Mode = "";
            public string Version = "";
            public string CreatedUtc = "";

            public string Serialize()
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("onyx-update-journal/1");
                sb.AppendLine("backup=" + Backup);
                sb.AppendLine("mode=" + Mode);
                sb.AppendLine("version=" + Version);
                sb.AppendLine("createdUtc=" + CreatedUtc);
                return sb.ToString();
            }

            public static TransactionJournal Parse(string text)
            {
                string[] lines = (text ?? "").Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                if (lines.Length == 0 || lines[0] != "onyx-update-journal/1")
                {
                    throw new InvalidDataException("update.err.recover");
                }
                TransactionJournal j = new TransactionJournal();
                foreach (string line in lines.Skip(1))
                {
                    int eq = line.IndexOf('=');
                    if (eq <= 0)
                    {
                        continue;
                    }
                    string key = line.Substring(0, eq);
                    string val = line.Substring(eq + 1);
                    if (key == "backup") j.Backup = val;
                    else if (key == "mode") j.Mode = val;
                    else if (key == "version") j.Version = val;
                    else if (key == "createdUtc") j.CreatedUtc = val;
                }
                if (string.IsNullOrWhiteSpace(j.Backup) || j.Mode != "installed")
                {
                    throw new InvalidDataException("update.err.recover");
                }
                return j;
            }
        }

        internal sealed class RuntimeHooks
        {
            public Action<string> Log = delegate(string s) { LogStep(s); };
            public Action<int> WaitForAppExit = delegate(int pid) { WaitForAppExitReal(pid); };
            public Action<string> CloseProcesses = delegate(string t) { CloseProcessesReal(t); };
            public Action<string> RestartApp = delegate(string t) { RelaunchApp(t); };
            public Func<string, bool> VerifyStarted = delegate(string t) { return VerifyAppStarted(t); };
            public Func<string, bool> VerifyVersion = delegate(string t) { return true; };
            public Action StopService = delegate() { };
            public Action RestartService = delegate() { RestartHelperServiceIfNeeded(); };
            public Action<string, string> BeforeReplace = delegate(string rel, string dest) { };
        }

        private static UpdateJob _job;
        private static string _staging = "";
        private static bool _appExited;
        private static bool _appRelaunched;
        private static bool _handoffDone;
        private static bool _selfRelocated;
        private static string _originalBaseDir = "";
        private static string? _selfImageOverride; // test hook for self-replacement logic
        private static string _lang = "en";
        private static bool _svcInTarget;
        private static bool _svcWasRunning;

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern uint SetErrorMode(uint newMode);

        private static void SuppressSystemErrorDialogs()
        {
            try
            {
                SetErrorMode(0x0001 | 0x8000);
            }
            catch
            {
            }
        }

        // ---------------------------------------------------------------- entry

        internal static int Run(string[] args)
        {
            if (args.Length < 4 || args[2] != "--wait" || !int.TryParse(args[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out int appPid))
            {
                MessageBox.Show("Invalid update handoff.", "ONYX", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return 2;
            }
            string jobPath = args[1];
            _staging = Path.GetDirectoryName(Path.GetFullPath(jobPath)) ?? "";
            _appExited = false;
            _appRelaunched = false;
            _handoffDone = false;
            _selfRelocated = HasRelocatedFlag(args);
            if (_selfRelocated)
            {
                string baseReason;
                if (!TryReadBaseDirArgument(args, out _originalBaseDir, out baseReason) ||
                    !ValidateBaseDirectory(_originalBaseDir, out baseReason))
                {
                    throw new InvalidDataException("update.err.generic: " + baseReason);
                }
            }
            else
            {
                _originalBaseDir = Normalize(Path.GetFullPath(AppDomain.CurrentDomain.BaseDirectory));
            }
            SuppressSystemErrorDialogs();

            Mutex mutex = new Mutex(false, ApplyMutexName);
            bool owns = false;
            try
            {
                if (!mutex.WaitOne(TimeSpan.FromSeconds(5)))
                {
                    WriteResultEx("failed", "update.err.busy", "", "", "another updater is already running");
                    return 1;
                }
                owns = true;
                try
                {
                    if (AbortRequested())
                    {
                        // The app already gave up on this handoff. Nothing has
                        // been touched, so stop before any preflight side effect.
                        LogStep("handoff abort requested before preflight; exiting");
                        return 0;
                    }
                    _job = ReadJob(jobPath);
                    _lang = _job.lang == "fa" ? "fa" : "en";
                    ValidateJobShape();
                    ValidateJobContext();
                    ValidateFeedAndJob();
                    CheckFreeSpace();
                    if (!string.Equals(Sha256File(_job.asset), _job.sha256.ToLowerInvariant(), StringComparison.Ordinal))
                    {
                        throw new IOException("update.err.hash");
                    }
                    LogStep("preflight OK: mode=" + _job.mode + " version=" + _job.version + " asset=" + _job.assetName);
                    CleanupStaleSelfImages(_job.target);

                    if (!_selfRelocated)
                    {
                        // Run from a staging copy so the updater image inside the target
                        // is never locked by this process during replacement/installer.
                        mutex.ReleaseMutex();
                        owns = false;
                        return RunRelocatedCopy(BuildRelocatedRunArguments(jobPath, appPid, _originalBaseDir));
                    }

                    if (!CanWrite(_job.target))
                    {
                        // Release before elevating: the elevated copy uses the same
                        // mutex and completes the whole transaction.
                        mutex.ReleaseMutex();
                        owns = false;
                        EnsureCanWriteElevated(jobPath, appPid);
                        Environment.Exit(0); // never reached, elevation waits for the child
                    }

                    RuntimeHooks hooks = CreateDefaultHooks(_job.target);
                    hooks.VerifyVersion = delegate(string p) { return VerifyExeVersion(p, _job.version); };

                    // All validation is complete. Only now may the app exit.
                    WriteAtomic(Path.Combine(_staging, UC.HandoffReadyFile), DateTime.UtcNow.ToString("o"));
                    _handoffDone = true;
                    LogStep("handoff.ready written; waiting for ONYX (pid " + appPid + ") to exit");

                    hooks.WaitForAppExit(appPid);
                    _appExited = true;
                    hooks.CloseProcesses(_job.target);

                    ApplyInstalled(hooks);
                    WriteResult("success", "");
                    CleanHandoffMarks();
                    LogStep("update completed and verified: v" + _job.version);
                    return 0;
                }
                catch (Exception ex)
                {
                    HandleFailure(ex, _job == null ? "" : _job.target);
                    return 1;
                }
            }
            finally
            {
                if (owns)
                {
                    mutex.ReleaseMutex();
                }
                mutex.Dispose();
            }
        }

        private static RuntimeHooks CreateDefaultHooks(string target)
        {
            RuntimeHooks h = new RuntimeHooks();
            h.RestartService = delegate() { RestartHelperServiceIfNeeded(); };
            h.VerifyVersion = delegate(string p) { return true; };
            return h;
        }

        private static void HandleFailure(Exception ex, string target)
        {
            string key = ex.Message;
            if (ex is PathTooLongException)
            {
                key = "update.err.pathlong";
            }
            if (string.IsNullOrEmpty(key) || !key.StartsWith("update.err.", StringComparison.Ordinal))
            {
                key = "update.err.generic";
            }
            LogStep("FAILED " + key + " :: " + ex.GetType().Name + " - " + ex.Message + Environment.NewLine + (ex.StackTrace ?? ""));

            bool rolledBack = false;
            bool rollbackAttempted = false;
            if (_appExited && !string.IsNullOrEmpty(target))
            {
                rollbackAttempted = true;
                try
                {
                    RuntimeHooks h = CreateDefaultHooks(target);
                    h.RestartApp = delegate(string t) { RelaunchApp(t); };
                    rolledBack = RestorePendingTransaction(target, h, true);
                    RestartHelperServiceIfNeeded();
                    if (!_appRelaunched)
                    {
                        RelaunchApp(target);
                        _appRelaunched = true;
                    }
                }
                catch (Exception rb)
                {
                    LogStep("rollback/relaunch failed: " + rb.GetType().Name + " - " + rb.Message);
                }
            }
            if (!string.IsNullOrEmpty(key) && key == "update.err.apply" && rollbackAttempted && !rolledBack)
            {
                key = "update.err.rollback";
            }

            try
            {
                if (!_handoffDone)
                {
                    WriteAtomic(Path.Combine(_staging, UC.HandoffErrorFile), key);
                }
                WriteResult("failed", key, ex.Message +
                    (ex.InnerException == null ? "" : " | inner=" + ex.InnerException.GetType().Name + ": " + ex.InnerException.Message));
            }
            catch
            {
            }
            MessageBox.Show(Msg(key), "ONYX", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        // ------------------------------------------------------------ validation

        private static UpdateJob ReadJob(string path)
        {
            RequireNoReparse(path);
            byte[] bytes = File.ReadAllBytes(LP(path));
            if (bytes.Length < 2 || bytes.Length > 65536)
            {
                throw new InvalidDataException("update.err.generic");
            }
            using MemoryStream ms = new MemoryStream(bytes, false);
            UpdateJob job = (UpdateJob)new DataContractJsonSerializer(typeof(UpdateJob)).ReadObject(ms);
            if (job == null)
            {
                throw new InvalidDataException("update.err.generic");
            }
            return job;
        }

        private static void ValidateJobShape()
        {
            if (_job == null || _job.mode != "installed" ||
                string.IsNullOrWhiteSpace(_job.target) || string.IsNullOrWhiteSpace(_job.asset) ||
                string.IsNullOrWhiteSpace(_job.assetName) || string.IsNullOrWhiteSpace(_job.sha256) ||
                _job.size <= 0 || string.IsNullOrWhiteSpace(_job.version))
            {
                throw new InvalidDataException("update.err.generic");
            }
            if (!IsHex64(_job.sha256) || (_job.lang != "en" && _job.lang != "fa"))
            {
                throw new InvalidDataException("update.err.generic");
            }
        }

        private static void ValidateJobContext()
        {
            string target = Normalize(Path.GetFullPath(_job.target));
            string baseDir = string.IsNullOrWhiteSpace(_originalBaseDir)
                ? Normalize(Path.GetFullPath(AppDomain.CurrentDomain.BaseDirectory))
                : Normalize(Path.GetFullPath(_originalBaseDir));
            if (!string.Equals(target, baseDir, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException("update.err.generic");
            }
            if (string.Equals(target, Path.GetPathRoot(target), StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException("update.err.generic");
            }
            if (!Directory.Exists(LP(target)) || !File.Exists(LP(Path.Combine(target, "ONYX.exe"))))
            {
                throw new FileNotFoundException("update.err.generic");
            }
            if (!File.Exists(LP(_job.asset)))
            {
                throw new FileNotFoundException("update.err.generic");
            }
            RequireNoReparse(target);
            RequireNoReparse(_job.asset);
            if (new FileInfo(LP(_job.asset)).Length != _job.size)
            {
                throw new IOException("update.err.hash");
            }
            bool installed = IsInstalled(target);
            if (!installed)
            {
                throw new InvalidDataException("update.err.generic");
            }
        }

        private static void ValidateFeedAndJob()
        {
            if (string.IsNullOrWhiteSpace(_job.manifest) || string.IsNullOrWhiteSpace(_job.signature))
            {
                throw new InvalidDataException("update.err.feed");
            }
            byte[] body;
            byte[] signature;
            try
            {
                body = Convert.FromBase64String(_job.manifest);
                signature = Convert.FromBase64String(_job.signature);
            }
            catch (FormatException)
            {
                throw new InvalidDataException("update.err.feed");
            }
            if (body.Length == 0 || body.Length > MaxManifestBytes || signature.Length == 0 || signature.Length > 16384)
            {
                throw new InvalidDataException("update.err.feed");
            }
            using (RSA rsa = RSA.Create())
            {
                rsa.FromXmlString(TrustedPublicKeyXml);
                if (!rsa.VerifyData(body, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1))
                {
                    throw new InvalidDataException("update.err.feed");
                }
            }
            SignedFeed feed;
            using (MemoryStream ms = new MemoryStream(body, false))
            {
                feed = (SignedFeed)new DataContractJsonSerializer(typeof(SignedFeed)).ReadObject(ms);
            }
            if (feed == null || feed.schema != FeedSchema || string.IsNullOrWhiteSpace(feed.version) ||
                feed.version.Length > 32 || feed.sequence <= 0 || feed.sequence < InstalledSequence() ||
                feed.keyId == null || feed.assets == null)
            {
                throw new InvalidDataException("update.err.feed");
            }
            if (!string.Equals(feed.version, _job.version, StringComparison.Ordinal))
            {
                throw new InvalidDataException("update.err.feed");
            }
            string expectedName = "ONYX-Installer-x64.exe";
            FeedAsset expected = feed.assets.FirstOrDefault(a =>
                a != null && string.Equals(a.name, expectedName, StringComparison.Ordinal));
            if (expected == null || !string.Equals(expected.name, _job.assetName, StringComparison.Ordinal) ||
                expected.size != _job.size || !IsHex64(expected.sha256) ||
                !string.Equals(expected.sha256.ToLowerInvariant(), _job.sha256.ToLowerInvariant(), StringComparison.Ordinal) ||
                !expected.url.StartsWith(AllowedDownloadPrefix, StringComparison.Ordinal) ||
                !expected.url.EndsWith(expectedName, StringComparison.Ordinal))
            {
                throw new InvalidDataException("update.err.feed");
            }
            LogStep("signed feed verified: v" + feed.version + " sequence=" + feed.sequence + " asset=" + expectedName);
        }

        private static long InstalledSequence()
        {
            try
            {
                foreach (AssemblyMetadataAttribute a in Assembly.GetExecutingAssembly().GetCustomAttributes<AssemblyMetadataAttribute>())
                {
                    if (a.Key == "OnyxBuildSequence" && long.TryParse(a.Value, out long seq))
                    {
                        return seq;
                    }
                }
            }
            catch
            {
            }
            return 0;
        }

        private static bool IsInstalled(string target)
        {
            // Installed builds ship the Inno uninstaller in the target folder.
            // The registry is a secondary signal.
            if (File.Exists(LP(Path.Combine(target, "unins000.exe"))))
            {
                return true;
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
                    using RegistryKey key = baseKey.OpenSubKey(root[0]);
                    if (key == null)
                    {
                        continue;
                    }
                    foreach (string sub in key.GetSubKeyNames())
                    {
                        try
                        {
                            using RegistryKey sk = key.OpenSubKey(sub);
                            string loc = (sk?.GetValue("InstallLocation") as string ?? "").Trim().Trim('"');
                            if (loc.Length > 0 && string.Equals(Normalize(Path.GetFullPath(loc)), Normalize(target), StringComparison.OrdinalIgnoreCase))
                            {
                                return true;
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
            return false;
        }

        internal static bool HasRequiredFreeSpace(long available, long assetSize)
        {
            return available >= Math.Max(1, assetSize) * 3 + FreeSpaceMargin;
        }

        private static void CheckFreeSpace()
        {
            if (!HasRequiredFreeSpace(FreeSpace(_job.target), _job.size) ||
                !HasRequiredFreeSpace(FreeSpace(_staging), _job.size))
            {
                throw new IOException("update.err.disk");
            }
        }

        private static void EnsureCanWriteElevated(string jobPath, int appPid)
        {
            string exe = SelfExecutablePath();
            if (!File.Exists(LP(exe)))
            {
                throw new UnauthorizedAccessException("update.err.permission");
            }
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = exe,
                Arguments = BuildElevatedRunArguments(jobPath, appPid, _originalBaseDir, _selfRelocated),
                UseShellExecute = true,
                Verb = "runas",
                WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory
            };
            Process proc;
            try
            {
                proc = Process.Start(psi);
            }
            catch (System.ComponentModel.Win32Exception)
            {
                throw new UnauthorizedAccessException("update.err.permission");
            }
            if (proc == null)
            {
                throw new UnauthorizedAccessException("update.err.permission");
            }
            LogStep("relaunching updater elevated");
            proc.WaitForExit();
            _handoffDone = true;
            Environment.Exit(proc.ExitCode);
        }

        // ------------------------------------------------------ installed flow

        private static void ApplyInstalled(RuntimeHooks hooks)
        {
            string target = Normalize(_job.target);
            string backup = Path.Combine(_staging, UC.BackupPrefix + Guid.NewGuid().ToString("N"));
            hooks.Log("installed: creating verified backup of " + target);
            CreateBackup(target, backup, _job.version, "installed", hooks);
            TransactionJournal startupJournal = new TransactionJournal
            {
                Backup = backup,
                Mode = _job.mode,
                Version = _job.version,
                CreatedUtc = DateTime.UtcNow.ToString("o")
            };
            WriteJournal(target, startupJournal);
            string installerLog = InstallerLogPath();
            try
            {
                try
                {
                    if (File.Exists(LP(installerLog)))
                    {
                        File.Delete(LP(installerLog));
                    }
                }
                catch (Exception ex)
                {
                    hooks.Log("installed: could not reset installer log: " + ex.GetType().Name + " - " + ex.Message);
                }
                // The backup above can take minutes; the relay task or a restarted
                // helper may have come back in the meantime. Never start the
                // installer while an image under the target is still alive.
                WaitForNoTargetProcesses(target, TimeSpan.FromSeconds(10));
                string installerArgs = BuildInstallerArguments(target, installerLog);
                hooks.Log("installed: running signed installer; log=" + installerLog);
                int exit;
                try
                {
                    exit = RunProcess(_job.asset, installerArgs, InstallerTimeout, true, hooks.Log, "installed: installer");
                }
                catch (IOException ex) when (ex.Message == "update.err.timeout")
                {
                    hooks.Log("installed: installer log tail:" + Environment.NewLine + ReadLogTail(installerLog, 4000));
                    throw new IOException("update.err.installer", ex);
                }
                hooks.Log("installed: installer exit code " + exit + "; log=" + installerLog);
                if (exit != 0)
                {
                    hooks.Log("installed: installer log tail:" + Environment.NewLine + ReadLogTail(installerLog, 4000));
                    throw new IOException("update.err.installer");
                }
                PayloadManifest payload = ReadSnapshotAsPayload(Path.Combine(target, UC.PayloadManifestName)) ??
                    ReadSnapshotAsPayload(Path.Combine(target, "web", UC.PayloadManifestName));
                if (payload == null)
                {
                    hooks.Log("installed: payload manifest missing after installer - refusing to declare success");
                    throw new IOException("update.err.asset");
                }
                VerifyInstallation(target, payload, hooks);
                hooks.RestartService();
                // Close the transaction (remove the progress marker) BEFORE starting ONYX
                // for verification. Otherwise ONYX's startup-recovery gate sees the marker
                // (an interrupted-update signal), enters recovery mode, and exits
                // immediately, making the updater falsely report a startup failure.
                if (!FinishTransaction(target))
                {
                    throw new IOException("update.err.rollback",
                        new IOException("installed: transaction marker could not be removed"));
                }
                VerifyStartupOrThrow(hooks, target, true, "installed");
                DeleteDir(backup);
                hooks.Log("installed: new version verified and started; backup removed");
            }
            catch (Exception ex)
            {
                hooks.Log("installed: apply failed (" + ex.GetType().Name + "): " + ex.Message +
                    " inner=" + (ex.InnerException == null ? "none" : ex.InnerException.Message));
                hooks.Log("installed: installer log tail:" + Environment.NewLine + ReadLogTail(installerLog, 4000));
                bool restored = startupJournal != null
                    ? RestoreFromBackup(startupJournal, target, hooks)
                    : RestorePendingTransaction(target, hooks, false);
                hooks.RestartService();
                _appRelaunched = true;
                hooks.RestartApp(target);
                if (!restored)
                {
                    throw new IOException("update.err.rollback");
                }
                if (ex.Message == "update.err.installer")
                {
                    throw;
                }
                throw new IOException("update.err.apply");
            }
        }

        // ------------------------------------------------------ backup / journal

        private static void CreateBackup(string target, string backup, string version, string mode, RuntimeHooks hooks)
        {
            if (Directory.Exists(LP(backup)))
            {
                DeleteDir(backup);
            }
            Directory.CreateDirectory(LP(backup));
            List<string> files = EnumerateFiles(target);
            foreach (string file in files)
            {
                string rel = file.Substring(Normalize(target).Length + 1).Replace(Path.DirectorySeparatorChar, '/');
                if (IsTransactionArtifact(rel))
                {
                    continue;
                }
                string dest = Path.Combine(backup, rel.Replace('/', Path.DirectorySeparatorChar));
                Directory.CreateDirectory(LP(Path.GetDirectoryName(dest)));
                CopyWithRetry(file, dest, 3);
            }
            SnapshotManifest manifest = ComputeSnapshot(target, backup, version, mode);
            WriteJsonAtomic(Path.Combine(backup, UC.BackupManifestName), manifest, typeof(SnapshotManifest));
            if (!VerifyBackup(backup))
            {
                throw new IOException("update.err.backup");
            }
            hooks.Log("backup verified: " + manifest.files.Length + " file(s) at " + backup);
        }

        private static SnapshotManifest ComputeSnapshot(string target, string dir, string version, string mode)
        {
            SnapshotManifest m = new SnapshotManifest
            {
                version = version,
                mode = mode,
                target = target,
                createdUtc = DateTime.UtcNow.ToString("o"),
                files = new PayloadFile[0]
            };
            List<PayloadFile> list = new List<PayloadFile>();
            foreach (string file in EnumerateFiles(dir))
            {
                string rel = file.Substring(Normalize(dir).Length + 1).Replace(Path.DirectorySeparatorChar, '/');
                if (rel == UC.BackupManifestName)
                {
                    continue;
                }
                list.Add(new PayloadFile
                {
                    path = rel,
                    size = new FileInfo(LP(file)).Length,
                    sha256 = Sha256File(file)
                });
            }
            m.files = list.ToArray();
            return m;
        }

        private static bool VerifyBackup(string backup)
        {
            try
            {
                SnapshotManifest saved = ReadSnapshotManifest(Path.Combine(backup, UC.BackupManifestName));
                if (saved == null || saved.files == null)
                {
                    return false;
                }
                SnapshotManifest actual = ComputeSnapshot(saved.target ?? "", backup, saved.version, saved.mode);
                if (actual.files.Length != saved.files.Length)
                {
                    return false;
                }
                Dictionary<string, PayloadFile> byPath = new Dictionary<string, PayloadFile>(StringComparer.OrdinalIgnoreCase);
                foreach (PayloadFile f in actual.files)
                {
                    byPath[f.path] = f;
                }
                foreach (PayloadFile expected in saved.files)
                {
                    PayloadFile got;
                    if (!byPath.TryGetValue(expected.path, out got) || got == null || got.size != expected.size ||
                        !string.Equals(got.sha256, expected.sha256, StringComparison.OrdinalIgnoreCase))
                    {
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                LogStep("backup verification failed: " + ex.GetType().Name + " - " + ex.Message);
                return false;
            }
        }

        private static void WriteJournal(string target, TransactionJournal journal)
        {
            WriteAtomic(Path.Combine(target, UC.ProgressMarkerName), journal.Serialize());
        }

        private static TransactionJournal ReadJournal(string target)
        {
            string path = Path.Combine(target, UC.ProgressMarkerName);
            if (!File.Exists(LP(path)))
            {
                return null;
            }
            return TransactionJournal.Parse(File.ReadAllText(LP(path)));
        }

        private static bool FinishTransaction(string target)
        {
            string markerFile = Path.Combine(target, UC.ProgressMarkerName);
            // Check directory existence first using the raw path — the P0-3 test
            // creates a directory exactly to simulate a failed marker deletion.
            // File.Delete cannot remove directories, so we must short-circuit here.
            // This check must use the raw path because the test creates the directory
            // via Directory.CreateDirectory with the same path structure that
            // FinishTransaction receives.
            if (Directory.Exists(markerFile))
            {
                // Marker is a directory — cannot delete with File.Delete, treat as
                // still present so the backup is preserved and the transaction
                // remains recoverable for the startup recovery gate.
                return false;
            }
            // Also check the LP-converted path for robustness with long paths.
            if (Directory.Exists(LP(markerFile)))
            {
                return false;
            }
            // Check and delete the marker file if it exists.
            try
            {
                if (File.Exists(markerFile))
                {
                    File.Delete(markerFile);
                }
                if (File.Exists(LP(markerFile)))
                {
                    File.Delete(LP(markerFile));
                }
            }
            catch (Exception ex)
            {
                LogStep("transaction marker deletion failed: " + ex.GetType().Name + " - " + ex.Message);
                return false;
            }
            // After deletion attempt, verify the marker is truly gone — check both
            // raw and LP-converted paths.
            if (File.Exists(markerFile) || File.Exists(LP(markerFile))
                || Directory.Exists(markerFile) || Directory.Exists(LP(markerFile)))
            {
                LogStep("transaction marker still exists after deletion attempt");
                return false;
            }
            // Clean up recovery fail flag (non-critical; errors swallowed).
            try
            {
                string failFlag = Path.Combine(target, UC.RecoveryFailFlagName);
                if (File.Exists(LP(failFlag)))
                {
                    File.Delete(LP(failFlag));
                }
            }
            catch (Exception ex)
            {
                LogStep("recovery fail flag deletion failed: " + ex.GetType().Name + " - " + ex.Message);
            }
            return true;
        }

        // Restores the full backup. Used by immediate rollback and by startup
        // recovery. Returns false when the backup cannot be trusted.
        private static bool RestorePendingTransaction(string target, RuntimeHooks hooks, bool allowMissingJournal)
        {
            TransactionJournal journal = ReadJournal(target);
            if (journal == null)
            {
                if (allowMissingJournal)
                {
                    return true; // failure happened before the first target change
                }
                return false;
            }
            return RestoreFromBackup(journal, target, hooks);
        }

        // Restores the full backup described by an already-captured journal. Used
        // for immediate rollback after the transaction marker has already been
        // closed (e.g. a startup failure detected after the marker was removed so
        // ONYX could start normally). Returns false when the backup cannot be
        // trusted or restored.
        private static bool RestoreFromBackup(TransactionJournal journal, string target, RuntimeHooks hooks)
        {
            if (!VerifyBackup(journal.Backup))
            {
                LogStep("rollback refused: backup failed verification (" + journal.Backup + ")");
                return false;
            }
            SnapshotManifest saved = ReadSnapshotManifest(Path.Combine(journal.Backup, UC.BackupManifestName));
            Dictionary<string, PayloadFile> keep = new Dictionary<string, PayloadFile>(StringComparer.OrdinalIgnoreCase);
            foreach (PayloadFile f in saved.files)
            {
                keep[f.path] = f;
            }
            foreach (string file in EnumerateFiles(target))
            {
                string rel = file.Substring(Normalize(target).Length + 1).Replace(Path.DirectorySeparatorChar, '/');
                if (IsTransactionArtifact(rel) || IsProtectedRelativePath(rel) || keep.ContainsKey(rel))
                {
                    continue;
                }
                try
                {
                    File.Delete(LP(file));
                }
                catch (Exception ex)
                {
                    LogStep("rollback could not delete added file " + rel + ": " + ex.Message);
                    return false;
                }
            }
            foreach (PayloadFile f in saved.files)
            {
                string src = Path.Combine(journal.Backup, f.path.Replace('/', Path.DirectorySeparatorChar));
                string dest = Path.Combine(target, f.path.Replace('/', Path.DirectorySeparatorChar));
                string dir = Path.GetDirectoryName(dest);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(LP(dir)))
                {
                    Directory.CreateDirectory(LP(dir));
                }
                InstallFile(src, dest, hooks);
                if (new FileInfo(LP(dest)).Length != f.size || !string.Equals(Sha256File(dest), f.sha256, StringComparison.OrdinalIgnoreCase))
                {
                    LogStep("rollback verification failed for " + f.path);
                    return false;
                }
            }
            if (!FinishTransaction(target))
            {
                LogStep("rollback restored files but could not close transaction; backup preserved at " + journal.Backup);
                return false;
            }
            DeleteDir(journal.Backup);
            hooks.Log("rollback restored " + saved.files.Length + " file(s) from verified backup");
            return true;
        }

        // --------------------------------------------------------- payload logic

        private static void VerifyInstallation(string target, PayloadManifest payload, RuntimeHooks hooks)
        {
            if (!File.Exists(LP(Path.Combine(target, "ONYX.exe"))))
            {
                throw new IOException("update.err.apply");
            }
            foreach (PayloadFile f in payload.files)
            {
                RequireSafeRelativePath(f.path);
                string path = Path.Combine(target, f.path.Replace('/', Path.DirectorySeparatorChar));
                if (!File.Exists(LP(path)))
                {
                    throw new IOException("update.err.apply");
                }
                if (f.size > 0 && new FileInfo(LP(path)).Length != f.size)
                {
                    throw new IOException("update.err.apply");
                }
                if (!string.IsNullOrEmpty(f.sha256) && !string.Equals(Sha256File(path), f.sha256.ToLowerInvariant(), StringComparison.Ordinal))
                {
                    throw new IOException("update.err.apply");
                }
            }
            if (!hooks.VerifyVersion(Path.Combine(target, "ONYX.exe")))
            {
                throw new IOException("update.err.version");
            }
        }

        private static bool IsProtectedRelativePath(string rel)
        {
            string r = (rel ?? "").Replace('\\', '/').ToLowerInvariant();
            if (r.StartsWith(".onyx-update-", StringComparison.Ordinal) || r.Contains("/logs/") || r.StartsWith("logs/", StringComparison.Ordinal) ||
                r.Contains("/cache/") || r.StartsWith("cache/", StringComparison.Ordinal) ||
                r.StartsWith("screenshots/", StringComparison.Ordinal) || r.StartsWith("recordings/", StringComparison.Ordinal) ||
                r.StartsWith("tools/ffmpeg/", StringComparison.Ordinal) || r == "tg-relay.json" ||
                r == "keep-settings.json" || r.EndsWith(".log", StringComparison.Ordinal) ||
                r.EndsWith(".db", StringComparison.Ordinal) || r.EndsWith(".sqlite", StringComparison.Ordinal))
            {
                return true;
            }
            return false;
        }

        private static bool IsTransactionArtifact(string rel)
        {
            string name = Path.GetFileName(rel.Replace('/', Path.DirectorySeparatorChar));
            return name == UC.ProgressMarkerName || name == UC.RecoveryFailFlagName ||
                name.StartsWith(UC.BackupPrefix, StringComparison.Ordinal) ||
                name.EndsWith(SelfReplaceSuffix, StringComparison.Ordinal);
        }

        // -------------------------------------------------- process / service

        internal static bool WaitForProcessToExit(Process proc, TimeSpan timeout)
        {
            try
            {
                // Event-based wait (kernel object) with a bounded timeout, instead
                // of polling HasExited in a sleep loop.
                return proc.WaitForExit((int)Math.Max(0, Math.Min(int.MaxValue, timeout.TotalMilliseconds)));
            }
            catch
            {
                try { return proc.HasExited; } catch { return false; }
            }
        }

        private static void WaitForAppExitReal(int pid)
        {
            Process proc = null;
            try
            {
                proc = Process.GetProcessById(pid);
            }
            catch
            {
                return;
            }
            DateTime deadline = DateTime.UtcNow + AppExitTimeout;
            while (true)
            {
                // Short, event-based slices so a cooperative abort is noticed
                // quickly without busy-waiting.
                if (proc.WaitForExit(250))
                {
                    return;
                }
                if (AbortRequested())
                {
                    LogStep("handoff abort requested while waiting for ONYX to exit");
                    throw new IOException("update.err.appRunning");
                }
                if (DateTime.UtcNow >= deadline)
                {
                    throw new IOException("update.err.appRunning");
                }
            }
        }

        private static bool AbortRequested()
        {
            try
            {
                return !string.IsNullOrEmpty(_staging) &&
                    File.Exists(LP(Path.Combine(_staging, UC.HandoffAbortFile)));
            }
            catch
            {
                return false;
            }
        }

        private static void CloseProcessesReal(string target)
        {
            DetectHelperServiceInTarget(target);
            if (_svcInTarget && _svcWasRunning)
            {
                try
                {
                    using ServiceController sc = new ServiceController(HelperServiceName);
                    if (sc.Status != ServiceControllerStatus.Stopped)
                    {
                        LogStep("stopping helper service " + HelperServiceName);
                        sc.Stop();
                        sc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(40));
                    }
                }
                catch (Exception ex)
                {
                    throw new IOException("update.err.locked", ex);
                }
            }
            DateTime deadline = DateTime.UtcNow + LockGrace;
            while (DateTime.UtcNow < deadline && LockedTargets(target).Count > 0)
            {
                Thread.Sleep(1000);
            }
            List<int> locked = LockedTargets(target);
            foreach (int id in locked)
            {
                try
                {
                    using Process p = Process.GetProcessById(id);
                    LogStep("stopping process pid=" + id + " image=" + SafeImageName(id));
                    p.Kill();
                }
                catch
                {
                }
            }
            Thread.Sleep(1500);
            if (LockedTargets(target).Count > 0)
            {
                throw new IOException("update.err.locked");
            }
        }

        // Short, bounded wait for processes whose image lives under the target.
        // Uses 250 ms slices so a respawned relay/helper is caught quickly.
        private static void WaitForNoTargetProcesses(string target, TimeSpan timeout)
        {
            DateTime deadline = DateTime.UtcNow + timeout;
            while (true)
            {
                List<int> alive = LockedTargets(target);
                if (alive.Count == 0)
                {
                    return;
                }
                if (DateTime.UtcNow >= deadline)
                {
                    LogStep("target still has running image(s): " + string.Join(",", alive.Select(SafeImageName)));
                    throw new IOException("update.err.locked");
                }
                Thread.Sleep(250);
            }
        }

        private static List<int> LockedTargets(string target)
        {
            List<int> ids = new List<int>();
            int self = Process.GetCurrentProcess().Id;
            foreach (Process p in Process.GetProcesses())
            {
                try
                {
                    if (p.Id == self)
                    {
                        continue;
                    }
                    string path = p.MainModule?.FileName ?? "";
                    if (path.Length > 0 && IsPathUnder(path, target))
                    {
                        ids.Add(p.Id);
                    }
                }
                catch
                {
                }
            }
            return ids;
        }

        private static string SafeImageName(int pid)
        {
            try
            {
                return Process.GetProcessById(pid).MainModule?.FileName ?? "?";
            }
            catch
            {
                return "?";
            }
        }

        private static void DetectHelperServiceInTarget(string target)
        {
            _svcInTarget = false;
            _svcWasRunning = false;
            try
            {
                using (Microsoft.Win32.RegistryKey key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + HelperServiceName))
                {
                    if (key == null)
                    {
                        return;
                    }
                    string raw = (key.GetValue("ImagePath") as string) ?? "";
                    if (raw.Length == 0)
                    {
                        return;
                    }
                    string exe = ExpandImagePath(raw);
                    if (exe.Length == 0 || !IsPathUnder(exe, target))
                    {
                        return;
                    }
                    _svcInTarget = true;
                    try
                    {
                        using ServiceController sc = new ServiceController(HelperServiceName);
                        _svcWasRunning = sc.Status == ServiceControllerStatus.Running || sc.Status == ServiceControllerStatus.StartPending;
                    }
                    catch
                    {
                        _svcWasRunning = true;
                    }
                    LogStep("helper service image is inside the target tree; wasRunning=" + _svcWasRunning);
                }
            }
            catch
            {
            }
        }

        private static string ExpandImagePath(string raw)
        {
            try
            {
                string s = raw.Trim();
                if (s.StartsWith("\"", StringComparison.Ordinal))
                {
                    int end = s.IndexOf('"', 1);
                    return end > 0 ? Environment.ExpandEnvironmentVariables(s.Substring(1, end - 1)) : "";
                }
                int sp = s.IndexOf(' ');
                return Environment.ExpandEnvironmentVariables(sp > 0 ? s.Substring(0, sp) : s);
            }
            catch
            {
                return "";
            }
        }

        private static void RestartHelperServiceIfNeeded()
        {
            if (!_svcInTarget || !_svcWasRunning)
            {
                return;
            }
            try
            {
                using ServiceController sc = new ServiceController(HelperServiceName);
                if (sc.Status == ServiceControllerStatus.Stopped)
                {
                    sc.Start();
                    sc.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(40));
                    LogStep("helper service restarted");
                }
            }
            catch (Exception ex)
            {
                LogStep("helper service restart failed: " + ex.GetType().Name + " - " + ex.Message);
            }
        }

        private static void RelaunchApp(string target)
        {
            try
            {
                string exe = Path.Combine(target, "ONYX.exe");
                if (!File.Exists(LP(exe)))
                {
                    return;
                }
                Process.Start(new ProcessStartInfo(exe)
                {
                    // ONYX.exe ships with a requireAdministrator manifest; launching with
                    // shell execution lets Windows honor it (elevation via UAC when the
                    // updater is not already elevated). UseShellExecute = false bypasses
                    // the manifest and fails with "The requested operation requires elevation",
                    // which broke startup verification and forced an unnecessary rollback.
                    UseShellExecute = true,
                    WorkingDirectory = target
                });
                LogStep("relaunched ONYX from " + exe);
            }
            catch (Exception ex)
            {
                LogStep("relaunch failed: " + ex.GetType().Name + " - " + ex.Message);
            }
        }

        private static bool VerifyAppStarted(string target)
        {
            string exe = Normalize(Path.GetFullPath(Path.Combine(target, "ONYX.exe")));
            try
            {
                if (!AnyAppRunning(exe))
                {
                    Process.Start(new ProcessStartInfo(exe)
                    {
                        // ONYX.exe ships with a requireAdministrator manifest; launching with
                        // shell execution lets Windows honor it (elevation via UAC when the
                        // updater is not already elevated). UseShellExecute = false bypasses
                        // the manifest and fails with "The requested operation requires elevation",
                        // which broke startup verification and forced an unnecessary rollback.
                        UseShellExecute = true,
                        WorkingDirectory = target
                    });
                }
                DateTime deadline = DateTime.UtcNow + StartupVerifyTimeout;
                while (DateTime.UtcNow < deadline)
                {
                    if (AnyAppRunning(exe))
                    {
                        // Stability window in short slices: an early crash is
                        // detected within ~250 ms instead of after a fixed sleep.
                        DateTime stableUntil = DateTime.UtcNow + TimeSpan.FromSeconds(5);
                        while (DateTime.UtcNow < stableUntil)
                        {
                            if (!AnyAppRunning(exe))
                            {
                                LogStep("startup verification: process exited early");
                                return false;
                            }
                            Thread.Sleep(250);
                        }
                        LogStep("startup verification: passed");
                        return true;
                    }
                    Thread.Sleep(250);
                }
            }
            catch (Exception ex)
            {
                LogStep("startup verification failed: " + ex.GetType().Name + " - " + ex.Message);
            }
            return false;
        }

        // True when ONYX.exe from exactly this target directory is alive.
        private static bool AnyAppRunning(string exe)
        {
            Process[] procs = Process.GetProcessesByName("ONYX");
            try
            {
                foreach (Process p in procs)
                {
                    try
                    {
                        if (!p.HasExited && ProcessPathIs(p, exe))
                        {
                            return true;
                        }
                    }
                    catch
                    {
                    }
                }
                return false;
            }
            finally
            {
                foreach (Process p in procs)
                {
                    try { p.Dispose(); } catch { }
                }
            }
        }

        private static void VerifyStartupOrThrow(RuntimeHooks hooks, string target, bool retryOnce, string mode)
        {
            if (hooks.VerifyStarted(target))
            {
                return;
            }
            hooks.Log(mode + ": startup verification failed after update");
            if (retryOnce)
            {
                hooks.Log(mode + ": attempting one application relaunch");
                hooks.RestartApp(target);
                Thread.Sleep(1500);
                if (hooks.VerifyStarted(target))
                {
                    hooks.Log(mode + ": startup verification passed after relaunch");
                    return;
                }
            }
            hooks.Log(mode + ": startup verification still failed; rolling back");
            throw new IOException("update.err.apply",
                new InvalidOperationException(mode + ": updated application did not remain running"));
        }

        private static bool ProcessPathIs(Process p, string exe)
        {
            try
            {
                string path = p.MainModule?.FileName ?? "";
                return path.Length > 0 && string.Equals(Normalize(Path.GetFullPath(path)), exe, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        private static bool VerifyExeVersion(string exe, string expected)
        {
            try
            {
                Version want;
                if (!Version.TryParse(expected, out want))
                {
                    return false;
                }
                string raw = FileVersionInfo.GetVersionInfo(exe).ProductVersion ?? "";
                int plus = raw.IndexOf('+');
                if (plus >= 0)
                {
                    raw = raw.Substring(0, plus);
                }
                Version got;
                if (!Version.TryParse(raw, out got))
                {
                    return false;
                }
                bool ok = got.Major == want.Major && got.Minor == want.Minor && Math.Max(0, got.Build) >= Math.Max(0, want.Build);
                LogStep("version verification: installed=" + got + " expected=" + want + " ok=" + ok);
                return ok;
            }
            catch (Exception ex)
            {
                LogStep("version verification failed: " + ex.GetType().Name + " - " + ex.Message);
                return false;
            }
        }

        // ---------------------------------------------------------- recovery

        internal static int RunRecovery(string[] args)
        {
            if (args.Length < 4 || args[2] != "--lang" || (args[3] != "en" && args[3] != "fa"))
            {
                MessageBox.Show("Invalid recovery request.", "ONYX", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return 2;
            }
            string target = args[1];
            if (target.Length > 3)
            {
                target = target.TrimEnd('"').TrimEnd(Path.DirectorySeparatorChar);
            }
            _lang = args[3];
            _selfRelocated = HasRelocatedFlag(args);
            if (_selfRelocated)
            {
                string baseReason;
                if (!TryReadBaseDirArgument(args, out _originalBaseDir, out baseReason) ||
                    !ValidateBaseDirectory(_originalBaseDir, out baseReason))
                {
                    throw new InvalidDataException("update.err.recover: " + baseReason);
                }
            }
            else
            {
                _originalBaseDir = Normalize(target);
            }
            SuppressSystemErrorDialogs();
            using Mutex mutex = new Mutex(false, RecoveryMutexName);
            if (!mutex.WaitOne(TimeSpan.FromSeconds(5)))
            {
                return 0;
            }
            try
            {
                if (!_selfRelocated)
                {
                    string stagedArgs = BuildRelocatedRecoveryArguments(target, _lang, _originalBaseDir);
                    mutex.ReleaseMutex();
                    return RunRelocatedCopy(stagedArgs);
                }
                CleanupStaleSelfImages(target);
                return RunRecoveryInner(target);
            }
            catch (Exception ex)
            {
                string key = ex.Message;
                if (!key.StartsWith("update.err.", StringComparison.Ordinal))
                {
                    key = "update.err.recover";
                }
                LogStep("recovery FAILED: " + ex.GetType().Name + " - " + ex.Message + Environment.NewLine + (ex.StackTrace ?? ""));
                try
                {
                    WriteAtomic(Path.Combine(target, UC.RecoveryFailFlagName), DateTime.UtcNow.ToString("o") + "\n" + key);
                    WriteResultEx("recovery-failed", key, "installed", "", ex.Message);
                }
                catch
                {
                }
                MessageBox.Show(Msg(key), "ONYX", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return 1;
            }
        }

        private static int RunRecoveryInner(string target)
        {
            if (!Directory.Exists(LP(target)) || !File.Exists(LP(Path.Combine(target, "ONYX.exe"))))
            {
                throw new IOException("update.err.generic");
            }
            // Never recover while a live updater owns the transaction. It may be
            // between the last file replacement and its own startup verification
            // (the marker is already gone at that point), and restoring or
            // deleting its backup underneath it would break its rollback. The
            // running updater is responsible for finishing and relaunching ONYX.
            if (ApplyInProgress())
            {
                LogStep("recovery skipped: an update transaction is in progress");
                return 0;
            }
            if (!File.Exists(LP(Path.Combine(target, UC.ProgressMarkerName))))
            {
                CleanupOrphanBackups();
                WriteResultEx("recovered", "", "installed", "", "no open transaction");
                RelaunchApp(target);
                return 0;
            }
            if (!CanWrite(target))
            {
                EnsureWritableElevated(target);
                Environment.Exit(0);
            }
            RuntimeHooks hooks = CreateDefaultHooks(target);
            TransactionJournal journal = ReadJournal(target);
            CloseProcessesReal(target);
            bool restored = RestorePendingTransaction(target, hooks, false);
            if (!restored)
            {
                throw new IOException("update.err.recover");
            }
            RestartHelperServiceIfNeeded();
            CleanupOrphanBackups();
            WriteResultEx("recovered", "", journal.Mode, journal.Version, "previous version restored");
            RelaunchApp(target);
            return 0;
        }

        // Probes the apply mutex without disturbing it. An abandoned mutex means
        // the owning updater died mid-transaction, which is exactly when startup
        // recovery must be allowed to run.
        private static bool ApplyInProgress()
        {
            try
            {
                using Mutex probe = new Mutex(false, ApplyMutexName);
                bool acquired;
                try
                {
                    acquired = probe.WaitOne(0);
                }
                catch (AbandonedMutexException)
                {
                    acquired = true;
                }
                if (acquired)
                {
                    probe.ReleaseMutex();
                    return false;
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static void EnsureWritableElevated(string target)
        {
            string exe = SelfExecutablePath();
            string args = BuildElevatedRecoveryArguments(target, _lang, _originalBaseDir, _selfRelocated);
            Process proc;
            try
            {
                proc = Process.Start(new ProcessStartInfo
                {
                    FileName = exe,
                    Arguments = args,
                    UseShellExecute = true,
                    Verb = "runas",
                    WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory
                });
            }
            catch (System.ComponentModel.Win32Exception)
            {
                throw new UnauthorizedAccessException("update.err.permission");
            }
            if (proc == null)
            {
                throw new UnauthorizedAccessException("update.err.permission");
            }
            proc.WaitForExit();
            _handoffDone = true;
            Environment.Exit(proc.ExitCode);
        }

        private static void CleanupOrphanBackups()
        {
            try
            {
                if (!Directory.Exists(LP(_staging)))
                {
                    _staging = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), UC.AppFolder, UC.StagingFolder);
                }
                foreach (string dir in Directory.GetDirectories(LP(_staging), "*", SearchOption.AllDirectories))
                {
                    if (Path.GetFileName(dir).StartsWith(UC.BackupPrefix, StringComparison.Ordinal))
                    {
                        DeleteDir(FromLp(dir));
                    }
                }
            }
            catch
            {
            }
        }

        // ------------------------------------------------------------- selftest

        internal static int RunSelfTest(string reportPath)
        {
            List<string> report = new List<string>();
            _selftestTrace = new List<string>();
            int pass = 0;
            int fail = 0;
            Action<string, bool> check = delegate(string name, bool ok)
            {
                report.Add((ok ? "PASS " : "FAIL ") + name);
                if (ok) pass++; else fail++;
            };

            try
            {
                string root = Path.Combine(Path.GetTempPath(), "ONYXUpdateSelfTest-" + Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(root);
                try
                {
                    string target = Path.Combine(root, "target");
                    string staging = Path.Combine(root, "staging");
                    Directory.CreateDirectory(target);
                    Directory.CreateDirectory(staging);
                    _staging = staging;

                    // Cooperative handoff abort: the marker the app writes when
                    // it stops waiting for handoff.ready must be observed by
                    // every updater instance (including relocated children).
                    string abortFile = Path.Combine(staging, UC.HandoffAbortFile);
                    check("no abort without marker", !AbortRequested());
                    File.WriteAllText(abortFile, "x");
                    check("abort marker recognized", AbortRequested());
                    File.Delete(abortFile);
                    check("abort cleared with marker", !AbortRequested());

                    // Journal round trip.
                    TransactionJournal j = new TransactionJournal
                    {
                        Backup = Path.Combine(staging, UC.BackupPrefix + new string('a', 32)),
                        Mode = "installed",
                        Version = "9.9.9",
                        CreatedUtc = DateTime.UtcNow.ToString("o")
                    };
                    WriteJournal(target, j);
                    TransactionJournal read = ReadJournal(target);
                    check("journal round-trip", read != null && read.Backup == j.Backup && read.Version == "9.9.9" && read.Mode == "installed");
                    File.Delete(LP(Path.Combine(target, UC.ProgressMarkerName)));

                    // Relative path safety.
                    bool rejected = false;
                    try { RequireSafeRelativePath("../escape.exe"); }
                    catch { rejected = true; }
                    check("zip-slip path rejected", rejected);

                    // Self-update handling: the running updater image must be
                    // renamed before replacement, and .old must be treated as
                    // a transaction artifact rather than user data.
                    string selfDir = Path.Combine(root, "selfdir");
                    Directory.CreateDirectory(selfDir);
                    string selfPath = Path.Combine(selfDir, "ONYX.Updater.exe");
                    string newSelf = Path.Combine(selfDir, "new-updater.exe");
                    File.WriteAllText(selfPath, "running-updater");
                    File.WriteAllText(newSelf, "new-updater");
                    _selfImageOverride = selfPath;
                    List<string> selfLog = new List<string>();
                    RuntimeHooks selfHooks = CreateQuietHooks();
                    selfHooks.Log = s => selfLog.Add(s);
                    InstallFile(newSelf, selfPath, selfHooks);
                    check("running updater image detected", IsOwnImage(selfPath));
                    check("self image renamed before replacement", File.Exists(LP(selfPath + SelfReplaceSuffix)) &&
                        File.ReadAllText(selfPath + SelfReplaceSuffix) == "running-updater");
                    check("new updater image installed", File.ReadAllText(selfPath) == "new-updater");
                    check("self image replacement logged", selfLog.Any(s => s.Contains("self image replaced")));
                    check("self image .old is transaction artifact", IsTransactionArtifact("ONYX.Updater.exe.old"));
                    _selfImageOverride = null;
                    check("relocated flag parsed", HasRelocatedFlag(new[] { "--github", "job", "--wait", "1", SelfRelocatedArg }) &&
                        !HasRelocatedFlag(new[] { "--github", "job", "--wait", "1" }));

                    using (Mutex first = new Mutex(false, ApplyMutexName))
                    {
                        bool acquired = first.WaitOne(0);
                        bool blocked = false;
                        if (acquired)
                        {
                            Thread contender = new Thread(delegate()
                            {
                                using (Mutex second = new Mutex(false, ApplyMutexName))
                                {
                                    blocked = !second.WaitOne(0);
                                }
                            });
                            contender.Start();
                            contender.Join();
                            first.ReleaseMutex();
                        }
                        check("concurrent updater execution blocked", acquired && blocked);
                    }

                    check("insufficient disk space detected",
                        !HasRequiredFreeSpace(1024, 1000000) && HasRequiredFreeSpace(long.MaxValue, 1000000));

                    string notDir = Path.Combine(root, "notadir");
                    File.WriteAllText(notDir, "x");
                    check("permission/writeability failure detected", !CanWrite(Path.Combine(notDir, "sub")));

                    string lockPath = Path.Combine(root, "locked.bin");
                    File.WriteAllText(lockPath, "x");
                    using (FileStream lockStream = new FileStream(LP(lockPath), FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                    {
                        check("locked file detected", IsFileLocked(lockPath));
                    }
                    check("unlocked file accepted", !IsFileLocked(lockPath));

                    using (Process selfProcess = Process.GetCurrentProcess())
                    {
                        check("application shutdown failure detected", !WaitForProcessToExit(selfProcess, TimeSpan.FromMilliseconds(100)));
                    }

                    bool processTimeout = false;
                    try
                    {
                        RunProcess(Path.Combine(Environment.SystemDirectory, "cmd.exe"),
                            "/c ping -n 5 127.0.0.1 >nul", TimeSpan.FromMilliseconds(200), false,
                            delegate(string s) { }, "timeout test");
                    }
                    catch (IOException ex) { processTimeout = ex.Message == "update.err.timeout"; }
                    check("process timeout detected", processTimeout);

                    using (Process quick = Process.Start(new ProcessStartInfo(
                        Path.Combine(Environment.SystemDirectory, "cmd.exe"), "/c exit 0")
                    {
                        UseShellExecute = false,
                        CreateNoWindow = true
                    }))
                    {
                        Stopwatch quickSw = Stopwatch.StartNew();
                        bool exited = WaitForProcessToExit(quick, TimeSpan.FromSeconds(10));
                        check("process exit detected by event wait", exited && quickSw.ElapsedMilliseconds < 5000);
                    }

                    using (Mutex applyHeld = new Mutex(false, ApplyMutexName))
                    {
                        bool heldSeen;
                        Thread holder = new Thread(delegate()
                        {
                            applyHeld.WaitOne();
                            try { Thread.Sleep(1200); } finally { applyHeld.ReleaseMutex(); }
                        });
                        holder.Start();
                        Thread.Sleep(150);
                        heldSeen = ApplyInProgress();
                        holder.Join();
                        check("running apply detected by recovery probe", heldSeen);
                    }
                    check("recovery probe free when no apply runs", !ApplyInProgress());

                    string busyTarget = Path.Combine(root, "busy-target");
                    Directory.CreateDirectory(busyTarget);
                    string busyCmd = Path.Combine(busyTarget, "cmd.exe");
                    File.Copy(Path.Combine(Environment.SystemDirectory, "cmd.exe"), busyCmd, true);
                    Process busy = Process.Start(new ProcessStartInfo(busyCmd, "/c ping -n 20 127.0.0.1 >nul")
                    {
                        UseShellExecute = false,
                        CreateNoWindow = true
                    });
                    try
                    {
                        Thread.Sleep(300);
                        bool blocked = false;
                        try { WaitForNoTargetProcesses(busyTarget, TimeSpan.FromMilliseconds(700)); }
                        catch (IOException ex) { blocked = ex.Message == "update.err.locked"; }
                        check("installer blocked while target process alive", blocked);
                    }
                    finally
                    {
                        try { if (busy != null && !busy.HasExited) busy.Kill(); } catch { }
                        busy?.Dispose();
                    }
                    bool cleared = true;
                    try { WaitForNoTargetProcesses(busyTarget, TimeSpan.FromSeconds(5)); }
                    catch { cleared = false; }
                    check("target process wait clears after exit", cleared);

                    string bkRoot = Path.Combine(root, "bkfail");
                    string bkTarget = Path.Combine(bkRoot, "target");
                    string bkBackup = Path.Combine(bkRoot, "backup");
                    Directory.CreateDirectory(bkTarget);
                    File.WriteAllText(Path.Combine(bkTarget, "ONYX.exe"), "old");
                    CreateBackup(bkTarget, bkBackup, "9.9.9", "installed", CreateQuietHooks());
                    File.WriteAllText(Path.Combine(bkBackup, UC.BackupManifestName), "{}");
                    check("corrupt backup verification failed closed", !VerifyBackup(bkBackup));
                    WriteJournal(bkTarget, new TransactionJournal
                    {
                        Backup = bkBackup,
                        Mode = "installed",
                        Version = "9.9.9",
                        CreatedUtc = DateTime.UtcNow.ToString("o")
                    });
                    bool rollbackReturnedFalse = !RestorePendingTransaction(bkTarget, CreateQuietHooks(), false);
                    check("rollback failure reported", rollbackReturnedFalse &&
                        File.Exists(LP(Path.Combine(bkTarget, UC.ProgressMarkerName))));

                    // P0-1: relocated base-directory validation and argument forwarding.
                    string validBase = Path.Combine(root, "basedir-valid");
                    Directory.CreateDirectory(validBase);
                    File.WriteAllText(Path.Combine(validBase, "ONYX.exe"), "app");
                    string baseReason;
                    check("relocated base directory accepted", ValidateBaseDirectory(validBase, out baseReason));
                    string stagingBase = Path.Combine(staging, "staging-base");
                    Directory.CreateDirectory(stagingBase);
                    File.WriteAllText(Path.Combine(stagingBase, "ONYX.exe"), "app");
                    check("staging directory rejected as base directory", !ValidateBaseDirectory(stagingBase, out baseReason));
                    check("missing base-directory argument rejected",
                        !TryReadBaseDirArgument(new[] { "--github", "job", "--wait", "1", SelfRelocatedArg }, out _, out baseReason));
                    check("duplicate base-directory argument rejected",
                        !TryReadBaseDirArgument(new[]
                        {
                            "--github", "job", "--wait", "1", SelfRelocatedArg,
                            BaseDirArg, validBase, BaseDirArg, validBase
                        }, out _, out baseReason));
                    string forwarded = BuildRelocatedRunArguments("job", 42, validBase);
                    string elevated = BuildElevatedRunArguments("job", 42, validBase, true);
                    string recovered = BuildRelocatedRecoveryArguments(validBase, "en", validBase);
                    check("argument forwarding preserves base directory",
                        forwarded.Contains(SelfRelocatedArg) && forwarded.Contains(BaseDirArg + " \"" + validBase + "\"") &&
                        elevated.Contains(BaseDirArg + " \"" + validBase + "\"") &&
                        recovered.Contains(BaseDirArg + " \"" + validBase + "\""));

                    // P0-2: startup verification failure must trigger rollback.
                    string startTarget = Path.Combine(root, "startfail");
                    Directory.CreateDirectory(startTarget);
                    File.WriteAllText(Path.Combine(startTarget, "ONYX.exe"), "old-app");

                    int installedRelaunches = 0;
                    RuntimeHooks installedStartHooks = CreateQuietHooks();
                    installedStartHooks.VerifyStarted = delegate(string t) { return false; };
                    installedStartHooks.RestartApp = delegate(string t) { installedRelaunches++; };
                    bool installedStartupThrew = false;
                    try { VerifyStartupOrThrow(installedStartHooks, startTarget, true, "installed"); }
                    catch (IOException ex) { installedStartupThrew = ex.Message == "update.err.apply"; }
                    check("installed startup failure retries once then fails", installedStartupThrew && installedRelaunches == 1);

                    // P0-3: marker deletion failure must preserve the backup.
                    string closeTarget = Path.Combine(root, "closefail-target");
                    string closeBackup = Path.Combine(root, "closefail-backup");
                    Directory.CreateDirectory(closeTarget);
                    File.WriteAllText(Path.Combine(closeTarget, "ONYX.exe"), "old");
                    CreateBackup(closeTarget, closeBackup, "9.9.9", "installed", CreateQuietHooks());
                    WriteJournal(closeTarget, new TransactionJournal
                    {
                        Backup = closeBackup,
                        Mode = "installed",
                        Version = "9.9.9",
                        CreatedUtc = DateTime.UtcNow.ToString("o")
                    });
                    string markerPath = Path.Combine(closeTarget, UC.ProgressMarkerName);
                    File.Delete(LP(markerPath));
                    Directory.CreateDirectory(LP(markerPath));
                    check("marker deletion failure reported", !FinishTransaction(closeTarget));
                    bool closeRollback = RestorePendingTransaction(closeTarget, CreateQuietHooks(), false);
                    check("backup preserved when marker cannot be removed", !closeRollback &&
                        Directory.Exists(LP(closeBackup)) && Directory.Exists(LP(markerPath)));

                    // Installed-mode diagnostics: predictable Inno log path,
                    // complete argument construction, and process logging.
                    string installerLog = InstallerLogPath();
                    string installerArgs = BuildInstallerArguments(@"C:\Program Files\ONYX", installerLog);
                    check("installer log path predictable", installerLog.EndsWith(Path.Combine("ONYX", "logs", InstallerLogName), StringComparison.OrdinalIgnoreCase));
                    check("installer args include log/size/silent flags",
                        installerArgs.Contains("/LOG=\"" + installerLog + "\"") &&
                        installerArgs.Contains("/DIR=\"C:\\Program Files\\ONYX\"") &&
                        installerArgs.Contains("/SILENT") && installerArgs.Contains("/SUPPRESSMSGBOXES") &&
                        installerArgs.Contains("/NORESTART") && installerArgs.Contains("/NOCANCEL"));
                    List<string> processLog = new List<string>();
                    int exitCode = RunProcess(Path.Combine(Environment.SystemDirectory, "cmd.exe"), "/c exit 7",
                        TimeSpan.FromSeconds(10), false, s => processLog.Add(s), "selftest process");
                    check("installer process diagnostics recorded",
                        exitCode == 7 && processLog.Any(s => s.Contains("started pid=")) &&
                        processLog.Any(s => s.Contains("exit code=7")));

                    // Journal-based recovery (the path used by --recover on the
                    // next start after a power loss or killed updater).
                    string source3 = Path.Combine(root, "source3");
                    string target3 = Path.Combine(root, "target3");
                    Directory.CreateDirectory(source3);
                    Directory.CreateDirectory(target3);
                    File.WriteAllText(Path.Combine(source3, "ONYX.exe"), "recovered-app");
                    string recoveryBackup = Path.Combine(staging, UC.BackupPrefix + Guid.NewGuid().ToString("N"));
                    CreateBackup(source3, recoveryBackup, "9.9.8", "installed", CreateQuietHooks());
                    WriteJournal(target3, new TransactionJournal
                    {
                        Backup = recoveryBackup,
                        Mode = "installed",
                        Version = "9.9.9",
                        CreatedUtc = DateTime.UtcNow.ToString("o")
                    });
                    File.WriteAllText(Path.Combine(target3, "ONYX.exe"), "half-updated");
                    File.WriteAllText(Path.Combine(target3, "added-by-failed-apply.txt"), "new");
                    bool recoveryRestored = RestorePendingTransaction(target3, CreateQuietHooks(), false);
                    check("journal recovery succeeded", recoveryRestored);
                    check("journal recovery restored file", File.ReadAllText(Path.Combine(target3, "ONYX.exe")) == "recovered-app");
                    check("journal recovery removed added file", !File.Exists(LP(Path.Combine(target3, "added-by-failed-apply.txt"))));
                    check("journal recovery cleared marker", !File.Exists(LP(Path.Combine(target3, UC.ProgressMarkerName))));
                }
                finally
                {
                    try { Directory.Delete(root, true); }
                    catch { }
                }
            }
            catch (Exception ex)
            {
                report.Add("ERROR " + ex.GetType().Name + ": " + ex.Message + Environment.NewLine + (ex.StackTrace ?? ""));
                fail++;
            }

            report.AddRange(_selftestTrace.ConvertAll(s => "  trace: " + s));
            report.Add("TOTAL pass=" + pass + " fail=" + fail);
            _selftestTrace = null;
            try
            {
                File.WriteAllLines(reportPath, report.ToArray());
            }
            catch
            {
            }
            return fail == 0 ? 0 : 1;
        }

        private static List<string>? _selftestTrace;

        private static RuntimeHooks CreateQuietHooks()
        {
            RuntimeHooks h = new RuntimeHooks();
            h.Log = delegate(string s) { if (_selftestTrace != null) _selftestTrace.Add(s); };
            h.WaitForAppExit = delegate(int pid) { };
            h.CloseProcesses = delegate(string t) { };
            h.RestartApp = delegate(string t) { };
            h.VerifyStarted = delegate(string t) { return true; };
            h.VerifyVersion = delegate(string t) { return true; };
            h.StopService = delegate() { };
            h.RestartService = delegate() { };
            h.BeforeReplace = delegate(string rel, string dest) { };
            return h;
        }

        // --------------------------------------------------------------- helpers

        private static void RequireSafeRelativePath(string rel)
        {
            if (string.IsNullOrWhiteSpace(rel) || rel.StartsWith("/", StringComparison.Ordinal) ||
                rel.StartsWith("\\", StringComparison.Ordinal) || rel.Contains(":") ||
                rel.Replace('\\', '/').Split('/').Any(p => p == ".."))
            {
                throw new InvalidDataException("update.err.asset");
            }
        }

        private static bool IsFileLocked(string path)
        {
            try
            {
                using (File.Open(LP(path), FileMode.Open, FileAccess.ReadWrite, FileShare.Read | FileShare.Delete))
                {
                    return false;
                }
            }
            catch (IOException)
            {
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                return true;
            }
        }

        private static void CopyWithRetry(string src, string dest, int tries)
        {
            for (int i = 1; i <= tries; i++)
            {
                try
                {
                    File.Copy(LP(src), LP(dest), true);
                    return;
                }
                catch (IOException)
                {
                    if (i == tries)
                    {
                        throw;
                    }
                    Thread.Sleep(500 * i);
                }
            }
        }

        private static List<string> EnumerateFiles(string root)
        {
            List<string> result = new List<string>();
            string plain = Normalize(root);
            EnumerateFilesRecursive(LP(plain), plain, result);
            return result;
        }

        private static void EnumerateFilesRecursive(string lpDir, string plainDir, List<string> result)
        {
            string[] entries;
            try
            {
                entries = Directory.GetFileSystemEntries(lpDir);
            }
            catch
            {
                return;
            }
            foreach (string entry in entries)
            {
                string plain = FromLp(entry);
                try
                {
                    if ((File.GetAttributes(entry) & FileAttributes.Directory) != 0)
                    {
                        EnumerateFilesRecursive(entry, plain, result);
                    }
                    else
                    {
                        result.Add(plain);
                    }
                }
                catch
                {
                }
            }
        }

        private static string Sha256File(string path)
        {
            using SHA256 sha = SHA256.Create();
            using FileStream fs = new FileStream(LP(path), FileMode.Open, FileAccess.Read, FileShare.Read, 262144);
            return ToHex(sha.ComputeHash(fs));
        }

        private static string ToHex(byte[] bytes)
        {
            StringBuilder sb = new StringBuilder(bytes.Length * 2);
            foreach (byte b in bytes)
            {
                sb.Append(b.ToString("x2", CultureInfo.InvariantCulture));
            }
            return sb.ToString();
        }

        private static bool IsHex64(string s)
        {
            if (s == null || s.Length != 64)
            {
                return false;
            }
            foreach (char c in s)
            {
                if (!Uri.IsHexDigit(c))
                {
                    return false;
                }
            }
            return true;
        }

        private static bool CanWrite(string dir)
        {
            try
            {
                string probe = Path.Combine(dir, ".onyx-wprobe-" + Guid.NewGuid().ToString("N"));
                File.WriteAllText(LP(probe), "x");
                File.Delete(LP(probe));
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static long FreeSpace(string dir)
        {
            try
            {
                DriveInfo di = new DriveInfo(Path.GetPathRoot(Path.GetFullPath(dir)) ?? "C:\\");
                return di.AvailableFreeSpace;
            }
            catch
            {
                return long.MaxValue;
            }
        }

        // Predictable Inno Setup log location, collected by the standard log
        // export and included in updater diagnostics on every failure.
        internal static string InstallerLogPath()
        {
            string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), UC.AppFolder, "logs");
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, InstallerLogName);
        }

        internal static string BuildInstallerArguments(string target, string logPath)
        {
            return "/SILENT /SUPPRESSMSGBOXES /NORESTART /NOCANCEL /LOG=\"" + logPath + "\" /DIR=\"" + target + "\"";
        }

        internal static bool HasRelocatedFlag(string[] args)
        {
            return args != null && args.Length >= 5 && string.Equals(args[4], SelfRelocatedArg, StringComparison.Ordinal);
        }

        internal static bool TryReadBaseDirArgument(string[] args, out string value, out string reason)
        {
            value = "";
            reason = "";
            if (args == null)
            {
                reason = "missing argument array";
                return false;
            }
            int index = -1;
            for (int i = 0; i < args.Length; i++)
            {
                if (string.Equals(args[i], BaseDirArg, StringComparison.Ordinal))
                {
                    if (index >= 0)
                    {
                        reason = "duplicate --basedir";
                        return false;
                    }
                    index = i;
                }
            }
            if (index < 0)
            {
                reason = "missing --basedir";
                return false;
            }
            if (index + 1 >= args.Length)
            {
                reason = "--basedir has no value";
                return false;
            }
            value = (args[index + 1] ?? "").Trim().Trim('"');
            if (string.IsNullOrWhiteSpace(value) || value.StartsWith("--", StringComparison.Ordinal))
            {
                reason = "invalid --basedir value";
                return false;
            }
            return true;
        }

        internal static bool ValidateBaseDirectory(string candidate, out string reason)
        {
            reason = "";
            if (string.IsNullOrWhiteSpace(candidate))
            {
                reason = "empty base directory";
                return false;
            }
            try
            {
                string full = Normalize(Path.GetFullPath(candidate.Trim().Trim('"')));
                if (string.Equals(full, Path.GetPathRoot(full), StringComparison.OrdinalIgnoreCase))
                {
                    reason = "base directory is a drive root";
                    return false;
                }
                if (File.Exists(LP(full)) || !Directory.Exists(LP(full)))
                {
                    reason = "base directory is not a directory";
                    return false;
                }
                if (!File.Exists(LP(Path.Combine(full, "ONYX.exe"))))
                {
                    reason = "base directory does not contain ONYX.exe";
                    return false;
                }
                if (!string.IsNullOrWhiteSpace(_staging) &&
                    (string.Equals(full, Normalize(Path.GetFullPath(_staging)), StringComparison.OrdinalIgnoreCase) ||
                     IsPathUnder(full, _staging)))
                {
                    reason = "base directory is inside update staging";
                    return false;
                }
                RequireNoReparse(full);
                return true;
            }
            catch (Exception ex)
            {
                reason = ex.GetType().Name + ": " + ex.Message;
                return false;
            }
        }

        internal static string BuildRelocatedRunArguments(string jobPath, int appPid, string baseDir)
        {
            return "--github \"" + jobPath + "\" --wait " + appPid.ToString(CultureInfo.InvariantCulture) +
                " " + SelfRelocatedArg + " " + BaseDirArg + " \"" + baseDir + "\"";
        }

        internal static string BuildElevatedRunArguments(string jobPath, int appPid, string baseDir, bool relocated)
        {
            return "--github \"" + jobPath + "\" --wait " + appPid.ToString(CultureInfo.InvariantCulture) +
                (relocated ? " " + SelfRelocatedArg + " " + BaseDirArg + " \"" + baseDir + "\"" : "");
        }

        internal static string BuildRelocatedRecoveryArguments(string target, string lang, string baseDir)
        {
            return "--recover \"" + target.TrimEnd(Path.DirectorySeparatorChar) + "\" --lang " + lang +
                " " + SelfRelocatedArg + " " + BaseDirArg + " \"" + baseDir + "\"";
        }

        internal static string BuildElevatedRecoveryArguments(string target, string lang, string baseDir, bool relocated)
        {
            return "--recover \"" + target.TrimEnd(Path.DirectorySeparatorChar) + "\" --lang " + lang +
                (relocated ? " " + SelfRelocatedArg + " " + BaseDirArg + " \"" + baseDir + "\"" : "");
        }

        private static string SelfExecutablePath()
        {
            if (!string.IsNullOrEmpty(_selfImageOverride)) { return _selfImageOverride; }
            return Process.GetCurrentProcess().MainModule?.FileName ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ONYX.Updater.exe");
        }

        private static bool IsOwnImage(string path)
        {
            try
            {
                string self = Normalize(Path.GetFullPath(SelfExecutablePath()));
                string full = Normalize(Path.GetFullPath(path.StartsWith(@"\\?\", StringComparison.Ordinal) ? path.Substring(4) : path));
                return string.Equals(full, self, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        // Restart from a staging copy so ONYX.Updater.exe inside the target is not
        // locked by the running process. This makes installed-mode installer writes
        // safe.
        private static int RunRelocatedCopy(string childArgs)
        {
            string source = SelfExecutablePath();
            string staged = Path.Combine(_staging, "self-" + Guid.NewGuid().ToString("N") + ".exe");
            try
            {
                File.Copy(LP(source), LP(staged), true);
                ProcessStartInfo psi = new ProcessStartInfo(staged)
                {
                    Arguments = childArgs,
                    UseShellExecute = false,
                    WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory
                };
                Process child = Process.Start(psi);
                if (child == null) { throw new IOException("update.err.noupdater"); }
                child.WaitForExit();
                return child.ExitCode;
            }
            catch (Exception ex)
            {
                LogStep("self-relocation failed: " + ex.GetType().Name + " - " + ex.Message);
                return 1;
            }
            finally
            {
                try { File.Delete(LP(staged)); } catch { }
            }
        }

        private static void CleanupStaleSelfImages(string target)
        {
            try
            {
                string candidate = Path.Combine(Normalize(target), "ONYX.Updater.exe" + SelfReplaceSuffix);
                if (File.Exists(LP(candidate)) && !IsOwnImage(candidate))
                {
                    File.Delete(LP(candidate));
                }
            }
            catch
            {
            }
        }

        // Copy a payload file into the target. If it is the running updater image,
        // rename the running image first (allowed on Windows), then copy the new one.
        private static void InstallFile(string src, string dest, RuntimeHooks hooks)
        {
            if (!IsOwnImage(dest))
            {
                CopyWithRetry(src, dest, 4);
                return;
            }
            string old = dest + SelfReplaceSuffix;
            try
            {
                if (File.Exists(LP(old))) { File.Delete(LP(old)); }
            }
            catch (Exception ex)
            {
                hooks.Log("could not remove previous self image " + old + ": " + ex.Message);
            }
            File.Move(LP(dest), LP(old));
            CopyWithRetry(src, dest, 4);
            hooks.Log("self image replaced; previous image kept as " + old);
        }

        private static string ReadLogTail(string path, int maxChars)
        {
            try
            {
                if (!File.Exists(LP(path)))
                {
                    return "(installer log was not created)";
                }
                string text = File.ReadAllText(LP(path));
                return text.Length <= maxChars ? text : text.Substring(text.Length - maxChars);
            }
            catch (Exception ex)
            {
                return "(installer log unreadable: " + ex.GetType().Name + " - " + ex.Message + ")";
            }
        }

        // Captures the exact executable, arguments, start result, pid, exit
        // code, elapsed time, timeout and inner exception for the installer.
        private static int RunProcess(string exe, string args, TimeSpan timeout, bool elevated, Action<string> log, string stage)
        {
            Process? p = null;
            Stopwatch sw = Stopwatch.StartNew();
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(exe)
                {
                    Arguments = args,
                    UseShellExecute = elevated,
                    CreateNoWindow = true
                };
                if (elevated)
                {
                    psi.Verb = "runas";
                    psi.WorkingDirectory = Path.GetDirectoryName(exe);
                }
                log(stage + ": starting exe=" + exe + " args=" + args +
                    " elevated=" + elevated + " verb=" + (elevated ? "runas" : "none") +
                    " timeoutMs=" + (long)timeout.TotalMilliseconds);
                p = Process.Start(psi);
                if (p == null)
                {
                    log(stage + ": Process.Start returned null after " + sw.ElapsedMilliseconds + " ms");
                    return -1;
                }
                log(stage + ": started pid=" + p.Id);
                if (!p.WaitForExit((int)timeout.TotalMilliseconds))
                {
                    log(stage + ": TIMEOUT after " + sw.ElapsedMilliseconds + " ms; pid=" + p.Id);
                    try { p.Kill(); }
                    catch (Exception killEx) { log(stage + ": kill failed: " + killEx.GetType().Name + " - " + killEx.Message); }
                    throw new IOException("update.err.timeout");
                }
                log(stage + ": exited pid=" + p.Id + " exit code=" + p.ExitCode + " elapsedMs=" + sw.ElapsedMilliseconds);
                return p.ExitCode;
            }
            catch (Exception ex)
            {
                log(stage + ": FAILED " + ex.GetType().Name + " - " + ex.Message +
                    " inner=" + (ex.InnerException == null ? "none" : ex.InnerException.GetType().Name + ": " + ex.InnerException.Message) +
                    " elapsedMs=" + sw.ElapsedMilliseconds + Environment.NewLine + (ex.StackTrace ?? ""));
                throw;
            }
            finally
            {
                p?.Dispose();
            }
        }

        private static void RequireNoReparse(string path)
        {
            string full = Path.GetFullPath(path);
            if (full.StartsWith("\\\\", StringComparison.Ordinal))
            {
                throw new IOException("update.err.generic");
            }
            while (!string.IsNullOrEmpty(full))
            {
                if (File.Exists(LP(full)) || Directory.Exists(LP(full)))
                {
                    if ((File.GetAttributes(LP(full)) & FileAttributes.ReparsePoint) != 0)
                    {
                        throw new IOException("update.err.generic");
                    }
                }
                string parent = Path.GetDirectoryName(full);
                if (parent == full)
                {
                    break;
                }
                full = parent;
            }
        }

        private static bool IsPathUnder(string path, string root)
        {
            try
            {
                string full = Normalize(Path.GetFullPath(path));
                string dir = Normalize(Path.GetFullPath(root));
                return string.Equals(full, dir, StringComparison.OrdinalIgnoreCase) ||
                    full.StartsWith(dir + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) ||
                    full.StartsWith(dir + Path.AltDirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        private static string LP(string path)
        {
            try
            {
                if (string.IsNullOrEmpty(path))
                {
                    return path;
                }
                string full = Path.GetFullPath(path).Replace('/', Path.DirectorySeparatorChar).TrimEnd(Path.DirectorySeparatorChar);
                if (full.StartsWith(@"\\?\", StringComparison.Ordinal))
                {
                    return full;
                }
                if (full.StartsWith(@"\\", StringComparison.Ordinal))
                {
                    return @"\\?\UNC\" + full.Substring(2);
                }
                return @"\\?\" + full;
            }
            catch
            {
                return path;
            }
        }

        private static string FromLp(string path)
        {
            if (path.StartsWith(@"\\?\UNC\", StringComparison.Ordinal))
            {
                return @"\\" + path.Substring(8);
            }
            if (path.StartsWith(@"\\?\", StringComparison.Ordinal))
            {
                return path.Substring(4);
            }
            return path;
        }

        private static string Normalize(string path)
        {
            return (path ?? "").TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        }

        private static void WriteAtomic(string path, string text)
        {
            string tmp = path + ".tmp";
            File.WriteAllText(LP(tmp), text);
            if (File.Exists(LP(path)))
            {
                File.Delete(LP(path));
            }
            File.Move(LP(tmp), LP(path));
        }

        private static void WriteJsonAtomic(string path, object value, Type type)
        {
            string tmp = path + ".tmp";
            using (FileStream fs = new FileStream(LP(tmp), FileMode.Create, FileAccess.Write, FileShare.None))
            {
                new DataContractJsonSerializer(type).WriteObject(fs, value);
            }
            if (File.Exists(LP(path)))
            {
                File.Delete(LP(path));
            }
            File.Move(LP(tmp), LP(path));
        }

        private static T ReadJson<T>(string path, Type type)
        {
            using FileStream fs = new FileStream(LP(path), FileMode.Open, FileAccess.Read, FileShare.Read);
            return (T)new DataContractJsonSerializer(type).ReadObject(fs);
        }

        private static SnapshotManifest ReadSnapshotManifest(string path)
        {
            try
            {
                if (!File.Exists(LP(path)))
                {
                    return null;
                }
                return ReadJson<SnapshotManifest>(path, typeof(SnapshotManifest));
            }
            catch (Exception ex)
            {
                LogStep("could not read snapshot manifest " + path + ": " + ex.GetType().Name);
                return null;
            }
        }

        private static PayloadManifest ReadSnapshotAsPayload(string path)
        {
            SnapshotManifest s = ReadSnapshotManifest(path);
            if (s == null || s.files == null)
            {
                return null;
            }
            return new PayloadManifest
            {
                version = s.version,
                files = s.files
            };
        }

        private static void DeleteDir(string dir)
        {
            try
            {
                if (Directory.Exists(LP(dir)))
                {
                    Directory.Delete(LP(dir), true);
                }
            }
            catch
            {
            }
        }

        private static void CleanHandoffMarks()
        {
            foreach (string name in new[] { UC.HandoffReadyFile, UC.HandoffErrorFile })
            {
                try
                {
                    string p = Path.Combine(_staging, name);
                    if (File.Exists(LP(p)))
                    {
                        File.Delete(LP(p));
                    }
                }
                catch
                {
                }
            }
        }

        internal static void LogStep(string msg)
        {
            try
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), UC.AppFolder);
                Directory.CreateDirectory(dir);
                string path = Path.Combine(dir, UC.LogFile);
                if (File.Exists(LP(path)) && new FileInfo(LP(path)).Length > 2000000)
                {
                    File.Delete(LP(path));
                }
                File.AppendAllText(LP(path), DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture) + " " + msg + Environment.NewLine);
            }
            catch
            {
            }
        }

        private static void WriteResult(string status, string error, string detail = "")
        {
            WriteResultEx(status, error, _job == null ? "" : _job.mode, _job == null ? "" : _job.version, detail ?? "");
        }

        private static void WriteResultEx(string status, string error, string mode, string version, string detail)
        {
            try
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), UC.AppFolder);
                Directory.CreateDirectory(dir);
                UpdateResult r = new UpdateResult
                {
                    status = status,
                    mode = mode,
                    version = version,
                    error = error ?? "",
                    detail = detail ?? "",
                    atUtc = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture)
                };
                WriteJsonAtomic(Path.Combine(dir, UC.ResultFile), r, typeof(UpdateResult));
            }
            catch (Exception ex)
            {
                LogStep("could not write result: " + ex.GetType().Name + " - " + ex.Message);
            }
        }

        private static string Msg(string key)
        {
            bool en = _lang == "en";
            switch (key)
            {
                case "update.err.net": return en ? "The update could not be downloaded. Check your connection and try again." : "دریافت به\u200cروزرسانی ممکن نشد. اتصال را بررسی کنید.";
                case "update.err.hash": return en ? "The downloaded update failed its integrity check. Nothing was changed." : "سلامت فایل تأیید نشد. هیچ چیز تغییر نکرد.";
                case "update.err.feed": return en ? "The update information failed signature verification. Nothing was changed." : "اطلاعات به\u200cروزرسانی تأیید نشد. هیچ چیز تغییر نکرد.";
                case "update.err.disk": return en ? "There is not enough free disk space for this update." : "فضای کافی روی دیسک وجود ندارد.";
                case "update.err.permission": return en ? "ONYX does not have permission to update this folder. ONYX was left unchanged." : "اجازه به\u200cروزرسانی پوشه وجود ندارد. هیچ چیز تغییر نکرد.";
                case "update.err.locked": return en ? "A file is locked by another process. ONYX was left unchanged." : "یک فایل توسط برنامه دیگری قفل است. هیچ چیز تغییر نکرد.";
                case "update.err.appRunning": return en ? "ONYX did not close in time, so the update was cancelled. Nothing was changed." : "اونیکس به\u200cموقع بسته نشد؛ به\u200cروزرسانی لغو شد.";
                case "update.err.installer": return en ? "The installer did not finish. Your previous installation was restored." : "نصب کامل نشد. نسخه قبلی بازگردانده شد.";
                case "update.err.apply": return en ? "Updating files failed and the previous version was restored." : "جایگزینی فایل ها ناموفق بود و نسخه قبلی بازگردانده شد.";
                case "update.err.backup": return en ? "A reliable backup could not be created. Nothing was changed." : "نسخه پشتیبان معتبر ایجاد نشد. هیچ چیز تغییر نکرد.";
                case "update.err.rollback": return en ? "Automatic rollback could not be completed. ONYX will repair itself at the next start." : "بازگشت خودکار کامل نشد. اونیکس در شروع بعدی خود را تعمیر می\u200cکند.";
                case "update.err.pathlong": return en ? "The ONYX folder path is too deep for Windows. Move ONYX to a shorter path." : "مسیر پوشه اونیکس برای ویندوز بیش از حد عمیق است.";
                case "update.err.recover": return en ? "An interrupted update could not be repaired automatically. Check update-result.log." : "به\u200cروزرسانی نیمه\u200cکاره به\u200cطور خودکار تعمیر نشد. گزارش update-result.log را بررسی کنید.";
                case "update.err.asset": return en ? "The update package is not valid for this installation." : "بسته به\u200cروزرسانی معتبر نیست.";
                case "update.err.version": return en ? "The new version could not be verified after installation; the previous version was restored." : "نسخه جدید پس از نصب تأیید نشد؛ نسخه قبلی بازگردانده شد.";
                case "update.err.timeout": return en ? "The update timed out. ONYX was left unchanged." : "زمان به\u200cروزرسانی به\u200cپایان رسید. هیچ چیز تغییر نکرد.";
                case "update.err.busy": return en ? "Another update is already in progress." : "یک به\u200cروزرسانی در حال اجرا است.";
                default: return en ? "The update could not be completed. Your installation is unchanged." : "به\u200cروزرسانی کامل نشد. نصب شما تغییری نکرده است.";
            }
        }
    }
}
