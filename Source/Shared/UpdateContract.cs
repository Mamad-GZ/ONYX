namespace ONYX.UpdateContract
{
    // Single source of truth for the on-disk handoff between ONYX and
    // ONYX.Updater.exe. Both projects compile this file; changing a name here
    // keeps the app and the updater in sync.
    public static class UpdateContract
    {
        public const string AppFolder = "ONYX";
        public const string StagingFolder = "UpdateStaging";
        public const string ResultFile = "update-result.json";
        public const string LogFile = "update-result.log";
        public const string HandoffReadyFile = "handoff.ready";
        public const string HandoffErrorFile = "handoff.error";
        // Written by the app when it gives up waiting for handoff.ready. Every
        // updater instance checks it before touching files or waiting further.
        public const string HandoffAbortFile = "handoff.abort";
        public const string JobFile = "job.json";
        public const string ProgressMarkerName = ".onyx-update-progress";
        public const string RecoveryFailFlagName = ".onyx-update-recovery-failed";
        public const string BackupPrefix = "backup-";
        public const string PayloadManifestName = "onyx-payload-manifest.json";
        public const string BackupManifestName = "backup-manifest.json";
        public const string SetupFileName = "ONYX-Installer-x64.exe";
    }
}
