# ONYX.Updater — live update engine

`ONYX.Updater.exe` is the only update/install mechanism in ONYX. The legacy
`UpdateService`, `--secure-full` broker, delta applier and
`ONYX.UpdateSafety` helpers were removed; there is no parallel updater.

## Entry points

| Argument | Purpose |
| --- | --- |
| `--github "<jobPath>" --wait <appPid>` | Live handoff from `GitHubUpdates.PrepareHandoffAsync`. |
| `--recover "<target>" --lang en\|fa` | Startup repair of an interrupted, journalled transaction. |
| `--selftest <reportPath>` | Executes the file engine against temporary directories and writes a pass/fail report. No install is performed. |

## Contract

The app and updater compile `Source/Shared/UpdateContract.cs`, which defines
marker names, staging paths, result/log file names and the payload manifest
name. `GitHubUpdateService.cs` constructs `job.json`; `GitHubApply.cs` consumes
it. The job is not trusted on its own: it carries the signed feed body and
signature, and the updater re-verifies them with its embedded **public** key
before accepting the asset name, size, SHA-256 or download URL.

## Install transaction

1. Download and verify complete asset in the app (size + SHA-256 from the signed feed).
2. Updater re-verifies signature, rollback sequence, feed identity, URL prefix,
   size and SHA-256, then writes `handoff.ready`. ONYX exits only after that.
3. Updater stops ONYX and any process whose image is under the target tree, and
   stops the helper service when its image lives under the target.
4. It creates a full backup in staging and verifies every backed-up file by
   SHA-256, then writes the transaction journal before touching the target.
5. Files are replaced from an extracted, path-sanitized payload. Every new file
   is verified by size and SHA-256. Stale files previously listed in
   `onyx-payload-manifest.json` are removed; user files are preserved.
6. The updater verifies the new installation starts (and, in production, that
   `ONYX.exe` reports the expected version). Only then are the journal and
   backup removed.
7. Any failure after handoff restores the verified backup, restarts the helper
   service and relaunches ONYX. If rollback itself fails, journal + backup are
   intentionally kept for the startup recovery gate.

Installed mode (the current distribution) runs `ONYX-Installer-x64.exe` silently into
the same folder and applies the same backup / journal / verification /
rollback rules.

## Diagnostics

- `%LOCALAPPDATA%\ONYX\update-result.log` — timestamped step log, includes the
  exact failing file and exception on apply failures.
- `%LOCALAPPDATA%\ONYX\update-result.json` — atomic final status consumed by
  the app at startup (`failed` / `recovery-failed` are surfaced in Settings).
