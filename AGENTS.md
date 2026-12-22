# ONYX — Agent Instructions

This is the **single** instruction file for agents working in this repository. It governs all development and test-build activity. The repository root is the one canonical source tree.

## Source tree and permanent files

- **Permanent project source code** belongs under `Source/`. Do not move or duplicate source files outside the repository.
- **Permanent build scripts and project configuration** belong under `Build/` and their respective project directories. Do not create a second source tree or external workspace.
- Agents may modify permanent source files when explicitly requested. Test builds use the existing source tree and current working changes.
- **Never** create a second source tree, external workspace, or duplicate source directories.

## Workspace Isolation Mandate (core rule)

**All agent-created temporary files, scripts, logs, reports, compiler outputs, build intermediates, caches, downloaded tools, and test artifacts must remain inside `Workspace/` exclusively.** This is the only location for generated and intermediate data.

- `Workspace/` is git-ignored and never committed. A fresh clone contains no `Workspace/` directory.
- Every child process, tool, compiler, SDK, build tool, package manager, and downloader must direct its output, caches, and temporary files into directories under `Workspace/`.
- **If a tool cannot be configured to write within `Workspace/`, the agent must stop immediately and report the limitation** rather than silently writing elsewhere.
- The only exceptions are normal Git operations that modify Git's own internal metadata under `.git/`. This does **not** permit placing agent-created files or generated artifacts under `.git/`.

## On-demand Workspace

- When the user requests development or testing, create `Workspace/Test/Installer/_build/` (and subfolders) as needed.
- Layout:

```text
Workspace/
└── Test/
    └── Installer/
        ├── _build/
        │   ├── out/          raw build output (-OutDir) — promoted only on success
        │   ├── staging/      publish/obj/bin/ext/payload (-StageDir)
        │   ├── tools/        Inno Setup cache (-ToolsRoot) — must not leak outside Workspace
        │   ├── nuget/        NuGet global package cache — redirected to Workspace via NUGET_PACKAGES env var
        │   ├── nuget-http/   NuGet HTTP cache — redirected to Workspace via NUGET_HTTP_CACHE_PATH env var
        │   ├── tmp/          TEMP/TMP for every child process — redirected to _build\tmp via env vars
        │   ├── test-results/ self-test reports
        │   └── build.log     full build output
        └── ONYX-Installer-x64.exe   ← latest successful build (the deliverable)
```

- All environment redirections (step 2 of the test-build procedure) enforce workspace-only paths. Child processes that do not honor these env vars must be rejected.

## Test-build procedure (follow exactly)

Run everything from the **repository root**. The procedure is:

### 1. Isolation baseline

Record the starting state before building:

```powershell
git --no-optional-locks status --porcelain -uall
```

Note any pre-existing changes outside `Workspace/` before proceeding.

### 2. Environment (child processes only — set per invocation)

```powershell
$B = "$PWD\Workspace\Test\Installer\_build"
$env:NUGET_PACKAGES           = "$B\nuget"
$env:NUGET_HTTP_CACHE_PATH    = "$B\nuget-http"
$env:TEMP                     = "$B\tmp"
$env:TMP                      = "$B\tmp"
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_SKIP_FIRST_TIME_EXPERIENCE = '1'
$env:DOTNET_NOLOGO            = '1'
$env:MSBUILDDISABLENODEREUSE  = '1'
$env:DefaultItemExcludes      = 'bin/**;obj/**'
```

One-time seeding (only if folders are empty): copy `%USERPROFILE%\.nuget\packages\*` → `_build\nuget/` (offline restore). Without the seed, the first restore needs network.

### 3. Build (installer, no release)

```powershell
& powershell -NoProfile -ExecutionPolicy Bypass -File Build\build.ps1 `
    -OutDir    "$B\out" `
    -StageDir  "$B\staging" `
    -ToolsRoot "$B\tools" *>&1 | Tee-Object -FilePath "$B\build.log"
$exit = $LASTEXITCODE
```

- `build.ps1` only writes into `_build\out`. The deliverable in `Test/Installer/` is replaced **only** by the promotion step after a successful exit. A failed build cannot touch the previous successful installer.
- **Never** point `-OutDir` at `Test/Installer/` itself.

### 4. Promotion (only when `$exit -eq 0`)

```powershell
$P     = "$PWD\Workspace\Test\Installer"
$setup = Get-ChildItem "$B\out\ONYX-Installer-x64.exe" -File   # expect exactly 1
$name  = $setup.Name
$tmp   = Join-Path $P ".$name.promoting"
Copy-Item $setup.FullName $tmp -Force
if ((Get-FileHash $tmp).Hash -ne (Get-FileHash $setup.FullName).Hash) { Remove-Item $tmp -Force; throw 'promote hash mismatch' }
Move-Item -LiteralPath $tmp -Destination (Join-Path $P $name) -Force   # same-volume replace
```

### 5. Safe automated tests (from `_build\staging\payload`)

```powershell
& powershell -NoProfile -ExecutionPolicy Bypass -File Build\verify-contracts.ps1 -PayloadDir "$B\staging\payload"
& powershell -NoProfile -ExecutionPolicy Bypass -File Build\Test-ReleaseWorkflow.ps1
$p = Start-Process -FilePath "$B\staging\payload\ONYX.Updater.exe" `
     -ArgumentList '--selftest', "$B\test-results\updater-selftest.txt" `
     -Wait -PassThru -NoNewWindow
$p.ExitCode   # must be 0; the report must end with fail=0 (currently 'TOTAL pass=40 fail=0')
```

- Check `$LASTEXITCODE` after each; reports go to `_build\test-results/`.
- These tests are offline, need no hardware/admin, and never touch services, tasks or the installed application.
- **`ONYX.Updater.exe` is a GUI-subsystem process** — always use `Start-Process -Wait` as above. With `TEMP`/`TMP` redirected (step 2) the selftest cleans up its own work directories. If a run was started without the redirect, delete leftovers from the machine `%TEMP%`.

All other self-tests (especially `ONYX.exe --selftest-updates`) require **explicit user approval** (UAC). Manual invocation after approval:

```powershell
& "$B\staging\payload\ONYX.exe" --selftest-updates "$B\test-results\app-selftest-updates.txt"
```

### 6. Isolation verification (after build + tests)

Compare the final state with the baseline:

```powershell
git --no-optional-locks status --porcelain -uall
git --no-optional-locks diff --name-only -- .github/ Build/ Source/
```

- Everything created outside `Workspace/` must be explained and justified; otherwise the Workspace Isolation Mandate is violated.
- Build/test artifacts, caches and logs must all be under `Workspace/` (the redirects in step 2 cover NuGet/dotNet/http caches and `TEMP`/`TMP`).
- AppData/ProgramData ONYX churn is report-only: the production ONYX instance may be running, so attribute its changes rather than failing the check.

### 7. Report and stop

Report: build exit code, promotion result, test results, isolation comparison, exact output path. After **every successful Release installer build**, and only when the output file exists, always also report the installer's full absolute path, exact file size in bytes and SHA-256 checksum, calculated from the final generated installer file - never guessed or reused from a previous build. Then **stop and wait** for the user's manual test.

- **Never** commit, push, create tags, create GitHub Releases, or upload anything. Report results; the user commits.
- **Never** modify `.github/workflows`, the production build/release pipeline, the production update feed, application versions, or updater security. **Never** modify unrelated files.
- **Never** run the installer, and **never** launch or install the test application without explicit user approval. `ONYX.exe` self-tests require a `requireAdministrator` manifest and UAC prompt. Do not modify the installed app, its services, scheduled tasks, or drivers.
- The **production ONYX instance may be running** on this machine (app processes, `ONYXNetworkHelper` service, `OnyxTelegramRelay` task). Never disturb it; attribute its AppData/ProgramData log churn accordingly.

## Development workflow and change control

- **Read `AGENTS.md` before every task.** It is the single source of instructions.
- **Check and record the initial Git status** before making any changes: `git --no-optional-locks status --porcelain -uall`. If the working copy is not clean (modified or untracked files outside `Workspace/`), report them before proceeding.
- **Inspect relevant source files before editing.** Confirm the file content, context, and why the change is needed. Reference line numbers and surrounding code when you edit.
- **Modify only files necessary for the requested task.** Do not touch `.github/workflows`, production build/release pipelines, updater security, application versions, or unrelated files. If a change affects a file you did not intend to modify, stop and report.
- **Never create files, scripts, logs, caches or temporary data outside the repository root and `Workspace/`.** All build intermediates, logs, and test artifacts must stay inside `Workspace/Test/Installer/_build/` (or the current build root). The repository root must not accumulate agent-generated data.
- **Never create a second source tree or external workspace.** The repository root is the one canonical source; test builds happen in place, including uncommitted changes.
- **Stop and report if unexpected changes or errors affect unrelated files.** If a task's output includes modifications to files you did not intend to touch, halt and describe what changed.
- **Never delete, overwrite, reset or revert existing user data without explicit approval.** This includes installed app data, service configurations, task settings, and any `AppData`/`ProgramData` ONYX directories. The production ONYX instance may be running; attribute its log/churn deltas rather than fail them, and never disturb it.
- **Never commit, push, create tags, or release.** Report results; the user commits. Never create a GitHub Release or upload anything.

## Change limits and reporting

- **Before implementation, briefly describe the planned changes.** State what you intend to modify, add, or delete. Mention if the changes touch source files, build scripts, configuration, or only generated/ignored files. **All changes must be consistent with the Workspace Isolation Mandate.**
- **If the number of changed files becomes unexpectedly large or unrelated to the task, stop immediately.** Do not proceed until the scope is clarified or the user approves a broader change set.
- **Report modified, added, and deleted files** in the final output. Distinguish source changes from generated or ignored files:
  - *Source*: under `Source/`, `Build/`, `.github/` (when explicitly required).
  - *Generated*: inside `Workspace/`, build logs, test reports, isolation snapshots.
  - *Ignored*: `.gitignore`-ed paths, `Workspace/`, build caches that are regenerated each `/test-build`.
- **Verify that unrelated files and production configuration remain unchanged.** After any task, run `git --no-optional-locks diff --name-only -- .github/ Build/ Source/` to confirm no unintended modifications. Report any unexpected diffs. **Any file outside `Workspace/` that was not previously tracked must be explained and justified; otherwise it is a violation of the mandate.**

## Temporary Files and Generated Artifacts Policy

**All agent-created temporary files, scripts, logs, reports, compiler outputs, build intermediates, caches, downloaded tools, and test artifacts must be inside `Workspace/` exclusively.**

### Comprehensive coverage

Every category of agent-created or tool-generated file must be directed into `Workspace/`. This explicitly includes, but is not limited to:

- Compilers & SDK outputs: all binaries, `.dll`, `.exe`, `.pdb`, `.mdb`, and intermediate files from `dotnet`, `csc`, `vbc`, etc.
- Build tool intermediates: all `obj/`, `bin/`, `stage/` outputs from MSBuild, `dotnet build`, `dotnet publish`, etc.
- Package manager caches: NuGet (`NUGET_PACKAGES`, `NUGET_HTTP_CACHE_PATH`), npm, pip, or any other package manager cache — must be redirected to `Workspace/`.
- Downloaded tool extracts: any tool, SDK, driver, or binary downloaded during a task must be extracted or stored within `Workspace/`. The `_build/tools/` directory is the designated cache for the pinned Inno Setup compiler, and no other tool downloads may populate external paths.
- Intermediate and generated source files: `.generated.*`, `.proto.*`, compiled contract outputs, IL, any output from code generators, schema compilers, etc.
- Test artifacts: test reports, coverage dumps, `.trx`, `.xml` test results, screenshots, video recordings, and any test-dependent outputs.
- Logs: every log file written by agents, tools, or child processes. This includes build logs, test execution logs, isolation snapshots, and diagnostics.
- Temporary files: `.tmp`, `.temp`, `.stage`, scratch files, and any file created with a `.tmp`-like naming convention.
- Caches of any kind: runtime caches, footprint caches, fingerprint caches, compiled contract caches, etc.
- Intermediate architectures or knowledge graphs: e.g., `graphify-out/` or similar artifacts produced during analysis.

### Absolute prohibitions

**Never** create the following outside `Workspace/`, under any circumstances created by an agent or tool:

- Repository root (top-level directory of the git repo).
- Agent-created scripts, logs, reports, temporary files, caches, and other generated artifacts inside `Source/`, `Build/`, or `.github/` directories. (Permanent project source-code files required by the task must remain in their proper canonical locations — e.g., application source code under `Source/`, permanent build scripts under `Build/`, project configuration in its appropriate existing project directory.)
- `%APPDATA%`, `%LOCALAPPDATA%`, `%ProgramData%`, or `%USERPROFILE%` folders for agent-generated content (excepting the production ONYX instance's pre-existing log churn, which is reported but not modified).
- Any path outside the `Workspace/` tree, including parallel worktrees, temporary OS directories, or external storage mounted outside the workspace.

### Compliance enforcement

- **If a tool cannot be configured to write within `Workspace/`, the agent must stop immediately and report the limitation** rather than silently writing elsewhere. Do not bypass, override, or redirect the tool's default behavior without explicit user approval documented in the task.
- All environment redirections enforced in step 2 of the test-build procedure (`NUGET_PACKAGES`, `NUGET_HTTP_CACHE_PATH`, `TEMP`, `TMP`, `DOTNET_CLI_TELEMETRY_OPTOUT`, `DOTNET_SKIP_FIRST_TIME_EXPERIENCE`, `DOTNET_NOLOGO`, `MSBUILDDISABLENODEREUSE`, `DefaultItemExcludes`) are mandatory. Child processes that ignore these env vars violate the mandate.
- Before any tool is invoked, the agent must verify that its output destination can be bounded within `Workspace/`. If verification fails, the agent halts and reports the non-compliant tool.

### Cleanup and audit

- **Before finishing any task**, the agent must audit the repository for newly created temporary/generated files outside `Workspace/` and report any violations.
- Temporary files inside `Workspace/` should be reused and cleaned up when safe. Never delete user data or existing deliverables without approval.
- Reclaim disk by deleting `Workspace\Test\Installer\_build` (everything is regenerable; the deliverable installer is separate and survives).

## Production protection (never do these)

- **Never** commit, push, create tags, create GitHub Releases, or upload anything.
- **Never** modify `.github/workflows`, the production build/release pipeline, the production update feed, application versions, or updater security.
- **Never** run the installer, launch or install the test application, or disturb the installed production application without explicit user approval.
- **Never** change signing keys, weaken updater security, or modify production configuration.
- The production ONYX instance may be running; attribute its log/churn deltas rather than fail them, and never disturb it.

All existing valid safety and security rules are preserved. The repository root and `AGENTS.md` remain the single canonical source of truth.