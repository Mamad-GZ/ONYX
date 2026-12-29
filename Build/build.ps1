# ONYX build.ps1 - the single documented build command.
#
# Restores dependencies from the Build\ stores, publishes every ONYX
# application project, and assembles a complete runnable payload (including the
# Frontend web files served by the app) plus the single Windows installer.
#
# Usage:
#   powershell -ExecutionPolicy Bypass -File Build\build.ps1                    # repository-local defaults
#   powershell -ExecutionPolicy Bypass -File Build\build.ps1 -OutDir <repo>\ArtifactsX
#   powershell -ExecutionPolicy Bypass -File Build\build.ps1 -StageDir <repo>\Build\StagingX
#   powershell -ExecutionPolicy Bypass -File Build\build.ps1 -ToolsRoot <repo>\Build\ToolsX
#   powershell -ExecutionPolicy Bypass -File Build\build.ps1 -NoInstaller          # payload only (skip installer compiler)
#
# Outputs (when not -NoInstaller):
#   <Artifacts>\ONYX-Installer-x64.exe           Windows Installer EXE (the only release asset)
#   <Staging>\payload\                            assembled payload installed by the setup
#   <Staging>\out|obj|bin|ext|installer\          publish and packaging intermediates
#
# The installer provisions FFmpeg, PawnIO, the .NET 8 Desktop Runtime and the
# WebView2 Evergreen Runtime from their official upstream sources at install
# time. None of those external dependencies is bundled in the ONYX package.
#
# Release asset name (built from the tagged commit by .github\workflows\release.yml):
# ONYX-Installer-x64.exe
#
# Every path is resolved from the repository root. Defaults (all git-ignored):
#   Artifacts = <root>\Artifacts
#   Staging   = <root>\Build\Staging
#   Tools     = <root>\Build\Tools
# Explicit -OutDir / -StageDir / -ToolsRoot overrides must remain inside the repository.
#
# Prerequisites (machine-level, documented in BUILD.ME):
#   - Windows x64, .NET 8 SDK with the 8.0.34 runtime packs
#   - online NuGet (or warm ~/.nuget cache) for the projects' PackageReferences
#   - Inno Setup 6 (ISCC.exe) for the installer (-NoInstaller skips it)
#
# Source/store dependency split (2026-12-09/10): the application source inside
# Source\ is separated from its internal build and packaging dependencies, which
# are maintained in the Build\ stores:
#
#   <root>\Build\deps\libs     app + relay reference DLLs (28)
#   <root>\Build\deps\nhlibs   NetworkHelper reference DLLs (54)
#   <root>\Build\vendor\               vendored runtime/installer inputs with
#                                           SHA-256 identity pins (PresentMon,
#                                           .NET 8 Desktop
#                                           Runtime bootstrapper, vendor licenses)
#   <root>\Build\packaging\            Inno Setup master script + wizard-small
#                                           art + tg-relay.json template
#
# This script itself, together with Directory.Build.props / Directory.Build.targets
# (explicitly imported by the consuming projects), is build
# orchestration and lives in this folder. Outputs (payload/, out/, bin/, obj/,
# ext/, installer/, the ZIP/EXE assets) are generated under the output root and
# are disposable; the orchestration files are NOT.
#
# A copied Source folder ALONE is NOT independently buildable. This script
# resolves the stores from the root above it (the common parent of Source and
# Build) and fails closed with a clear message when they are missing. Every
# dependency the store contains is still verified against its SHA-256 identity
# pin before staging.

param (
    # Final release asset (installer). Empty = <root>\Artifacts.
    [string]$OutDir = '',
    # Publish/payload/installer staging. Empty = <root>\Build\Staging.
    [string]$StageDir = '',
    # Downloaded build tool cache (Inno Setup). Empty = <root>\Build\Tools.
    [string]$ToolsRoot = '',
    [switch]$NoInstaller
)

$ErrorActionPreference = 'Stop'

# per-stage wall-clock timings, printed at the end (diagnostics only)
$BuildClock = [Diagnostics.Stopwatch]::StartNew()
$StageTimes = [ordered]@{}
$StageMark  = [TimeSpan]::Zero
function Mark-Stage([string]$Name) {
    $now = $script:BuildClock.Elapsed
    $script:StageTimes[$Name] = [Math]::Round(($now - $script:StageMark).TotalSeconds, 1)
    $script:StageMark = $now
}

# --- root resolution ---------------------------------------------------------
# Script home: <root>\Build\build.ps1. Root = the repository root (one level up).
# Fail closed on any other location.
$BuildRoot    = $PSScriptRoot
$Root         = Split-Path -Parent $BuildRoot
$SourceRoot   = Join-Path $Root 'Source'
if ((Split-Path -Leaf $BuildRoot) -ne 'Build' -or
    -not (Test-Path (Join-Path $SourceRoot 'Application\ONYX.csproj'))) {
    throw "build.ps1 must live in <root>\Build next to a sibling <root>\Source folder containing Application\ONYX.csproj (found at '$BuildRoot')"
}

# --- dependency store resolution (fail-closed) --------------------------------
# Internal build dependencies are maintained OUTSIDE Source, in the Build\ stores.
$DepsRoot      = Join-Path $BuildRoot 'deps'
$VendorRoot    = Join-Path $BuildRoot 'vendor'
$PackagingRoot = Join-Path $BuildRoot 'packaging'
function Assert-DependencyStore {
    Assert ((Test-Path (Join-Path $DepsRoot 'libs\ONYX.GpuRecovery580.dll')) -and
            (Test-Path (Join-Path $DepsRoot 'libs\Vortice.DirectX.dll'))), "dependency store missing: $DepsRoot\libs (app reference DLLs). Source is no longer independently buildable - restore the Build\deps store."
    Assert (Test-Path (Join-Path $DepsRoot 'nhlibs\Microsoft.Diagnostics.Tracing.TraceEvent.dll')), "dependency store missing: $DepsRoot\nhlibs (NetworkHelper reference DLLs)."
    Assert (Test-Path (Join-Path $VendorRoot 'runtime\tools\PresentMon.exe')), "vendor store missing: $VendorRoot\runtime\tools\PresentMon.exe."
    Assert (Test-Path (Join-Path $VendorRoot 'VENDOR-LICENSES.md')), "vendor store missing: $VendorRoot\VENDOR-LICENSES.md."
    Assert (Test-Path (Join-Path $PackagingRoot 'onyx.iss')), "packaging store missing: $PackagingRoot\onyx.iss."
    Assert (Test-Path (Join-Path $PackagingRoot 'assets\wizard-small.png')), "packaging store missing: $PackagingRoot\assets\wizard-small.png."
    Assert (Test-Path (Join-Path $Root 'assets\logo\onyx-logo.png')), "logo asset missing: $Root\assets\logo\onyx-logo.png."
}
# Assert is defined further below; validate the store eagerly with plain checks too:
if (-not (Test-Path (Join-Path $DepsRoot 'libs')))       { throw "dependency store missing: $DepsRoot\libs - Source is no longer independently buildable (see build.ps1 header)" }
if (-not (Test-Path (Join-Path $DepsRoot 'nhlibs')))     { throw "dependency store missing: $DepsRoot\nhlibs (NetworkHelper reference DLLs)" }
if (-not (Test-Path (Join-Path $VendorRoot 'runtime')))  { throw "vendor store missing: $VendorRoot\runtime (PresentMon)" }
if (-not (Test-Path (Join-Path $PackagingRoot 'onyx.iss'))){ throw "packaging store missing: $PackagingRoot\onyx.iss" }

# All generated paths are repository-local and git-ignored. A clean clone needs no
# -OutDir / -StageDir / -ToolsRoot arguments; overrides must stay inside the repository.
function Resolve-RepoPath([string]$Value, [string]$Default, [string]$Name) {
    $full = [IO.Path]::GetFullPath($(if ([string]::IsNullOrWhiteSpace($Value)) { $Default } else { $Value }))
    $repoPrefix = $Root.TrimEnd([IO.Path]::DirectorySeparatorChar) + [IO.Path]::DirectorySeparatorChar
    if (-not $full.StartsWith($repoPrefix, [StringComparison]::OrdinalIgnoreCase)) {
        throw "$Name must be inside the repository root ($Root): $full"
    }
    return $full
}

$OutDir    = Resolve-RepoPath $OutDir    (Join-Path $Root 'Artifacts')      'Artifacts directory'
$StageDir  = Resolve-RepoPath $StageDir  (Join-Path $Root 'Build\Staging')  'Staging directory'
$ToolsRoot = Resolve-RepoPath $ToolsRoot (Join-Path $Root 'Build\Tools')    'Tools directory'
foreach ($d in $OutDir, $StageDir, $ToolsRoot) { New-Item $d -ItemType Directory -Force | Out-Null }

Write-Host "Source  : $SourceRoot"
Write-Host "Deps    : $DepsRoot"
Write-Host "Vendor  : $VendorRoot"
Write-Host "Artifacts: $OutDir"
Write-Host "Staging : $StageDir"
Write-Host "Tools   : $ToolsRoot"

# --- project table -----------------------------------------------------------
$Rid = 'win-x64'
$Net8Runtime = '8.0.34'
# Publish = true always creates a runnable tree; SelfContained per project.
# The ONYX app stays self-contained. The helper and relay are framework-dependent
# and run on the machine-wide x64 .NET 8 Desktop Runtime that ONYX-Installer-x64.exe
# installs (the uninstaller UI already required it).
$Projs = @(
    @{ key='app';        csproj="$SourceRoot\Application\ONYX.csproj";                          tfm='net8.0-windows'; self=$true;  blob='ONYX' },
    @{ key='nh';         csproj="$SourceRoot\NetworkHelper\ONYX.NetworkHelper.csproj";          tfm='net8.0-windows'; self=$false; blob='ONYX.NetworkHelper' },
    @{ key='relay';      csproj="$SourceRoot\TgRelay\OnyxTelegramRelay.csproj";                 tfm='net8.0';         self=$false; blob='OnyxTelegramRelay' },
    @{ key='uninstui';   csproj="$SourceRoot\Installer\uninstui\ONYX.Uninstaller.csproj";       tfm='net8.0-windows'; self=$false; blob='ONYX.Uninstaller' },
    @{ key='updater';    csproj="$SourceRoot\Updater\src\Updater.csproj";                       tfm='net48';          self=$false; blob='ONYX.Updater' }
)

function Get-PubDir($p) { Join-Path $StageDir "out\$($p.key)" }
function Get-ObjDir($p) { Join-Path $StageDir "obj\$($p.key)" }
function Get-BinDir($p) { Join-Path $StageDir "bin\$($p.key)" }
function Get-ExtDir($p) { Join-Path $StageDir "ext\$($p.key)" }

# --- update-feed identity -----------------------------------------------------
# ONYX_BUILD_SEQUENCE (set by the release workflow, e.g. the run number) is the
# monotonic rollback counter; an unset value stamps 0 (feed fails closed anyway).
$BuildSequence = 0
if ($env:ONYX_BUILD_SEQUENCE) {
    if ($env:ONYX_BUILD_SEQUENCE -notmatch '^\d{1,18}$' -or [long]$env:ONYX_BUILD_SEQUENCE -le 0) { throw "bad ONYX_BUILD_SEQUENCE: $env:ONYX_BUILD_SEQUENCE" }
    $BuildSequence = [long]$env:ONYX_BUILD_SEQUENCE
}
Write-Host "Update manifest: sequence=$BuildSequence"

# --- build + publish each project -------------------------------------------
foreach ($p in $Projs) {
    $pub = Get-PubDir $p; $obj = Get-ObjDir $p; $bin = Get-BinDir $p; $ext = Get-ExtDir $p
    foreach ($d in $obj,$bin,$ext,$pub) { New-Item $d -ItemType Directory -Force | Out-Null }
    # Forward slashes + trailing slash: MSBuild requires a trailing slash on these
    # properties, and backslashes break PowerShell's argument quoting.
    $obj = "$obj/"; $bin = "$bin/"; $ext = "$ext/"; $pub = "$pub/"
    # A response file is used because PowerShell mangles -p: values that contain
    # spaces AND a trailing backslash (the closing quote gets escaped).
    $rsp = Join-Path $ext 'onyx-publish.rsp'
    $lines = @( "$($p.csproj)" )
    $lines += @(
        '-target:Publish', '-restore', '-nologo', '-verbosity:q',
        '-property:Configuration=Release',
        "-property:RuntimeIdentifier=$Rid",
        "-property:SelfContained=$(if ($p.self) { 'true' } else { 'false' })",
        "-property:BaseIntermediateOutputPath=$obj",
        "-property:BaseOutputPath=$bin",
        "-property:MSBuildProjectExtensionsPath=$ext",
        "-property:PublishDir=$pub"
    )
    if ($p.tfm -like 'net8.0*') {
        if ($p.self) {
            $lines += "-property:RuntimeFrameworkVersion=$Net8Runtime"
        } else {
            # Framework-dependent projects must accept any compatible 8.0.x runtime
            # (the installer only requires an x64 .NET 8 Desktop Runtime, not one
            # specific patch). Without this the SDK stamps the latest installed
            # patch and an older 8.0.x runtime would be rejected at startup.
            $lines += '-property:RuntimeFrameworkVersion=8.0.0'
            $lines += '-property:TargetLatestRuntimePatch=false'
        }
    }
    # Reference DLLs live in the Build\deps store (see header). Passed
    # explicitly so every publish is bound to the exact store this script validated.
    $lines += "-property:OnyxDependenciesRoot=$DepsRoot"
    # Update-feed identity: public verification key only (the private signing key
    # never reaches the build). The sequence is the monotonic rollback counter.
    $lines += "-property:OnyxBuildSequence=$BuildSequence"
    [IO.File]::WriteAllLines($rsp, $lines)
    Write-Host "-- publish $($p.key) ($($p.tfm))"
    & dotnet msbuild "@$rsp"
    if ($LASTEXITCODE) { throw "publish failed: $($p.key) (exit $LASTEXITCODE)" }
}

# --- pinned, auto-downloaded installer tools (official sources, SHA-256 verified) -----
# Neither file is tracked in Git. Each download is cached under <root>\Build\Tools and
# accepted only when its SHA-256 matches the pin below.
function Get-VerifiedDownload([string]$Url, [string]$Sha256, [string]$FileName) {
    New-Item $ToolsRoot -ItemType Directory -Force | Out-Null
    $dest = Join-Path $ToolsRoot $FileName
    if ((Test-Path $dest) -and ((Get-FileHash $dest -Algorithm SHA256).Hash -eq $Sha256)) { return $dest }
    Write-Host "-- downloading $FileName from $Url"
    $tmp = "$dest.part"
    Invoke-WebRequest -Uri $Url -OutFile $tmp -UseBasicParsing
    $got = (Get-FileHash $tmp -Algorithm SHA256).Hash
    if ($got -ne $Sha256) { Remove-Item $tmp -Force; throw "download hash mismatch for ${FileName}: expected $Sha256, got $got" }
    Move-Item $tmp $dest -Force
    return $dest
}
# Inno Setup 6.7.1 (official jrsoftware GitHub release). Installed silently per-user into
# <root>\Build\Tools\InnoSetup6 so the build does not depend on any machine installation.
$InnoVersion = '6.7.1'
$InnoSha256  = '4D11E8050B6185E0D49BD9E8CC661A7A59F44959A621D31D11033124C4E8A7B0'
# Optional Authenticode signing of ONYX-built binaries (never self-signed). Active only
# when a certificate is supplied (release workflow, from GitHub secrets). Without it the
# outputs are reported UNSIGNED. Signatures are SHA-256 and RFC 3161 timestamped so they
# stay valid after the certificate expires. Third-party binaries are never re-signed.
function Invoke-CodeSign([string[]]$Files) {
    $pfx = $env:ONYX_CODESIGN_PFX
    if (-not $pfx) { Write-Host 'Code signing: NOT CONFIGURED - outputs will be UNSIGNED (set ONYX_CODESIGN_PFX and ONYX_CODESIGN_PASSWORD to sign)'; return }
    Assert (Test-Path $pfx) "code signing: certificate file missing: $pfx"
    $kit = Get-ChildItem 'C:\Program Files (x86)\Windows Kits\10\bin' -Recurse -Filter signtool.exe -ErrorAction SilentlyContinue |
        Where-Object { $_.FullName -match '\x64\signtool\.exe$' } | Sort-Object FullName -Descending | Select-Object -First 1
    if (-not $kit) { throw 'code signing: signtool.exe (Windows SDK) not found' }
    $ts = if ($env:ONYX_CODESIGN_TIMESTAMP) { $env:ONYX_CODESIGN_TIMESTAMP } else { 'http://timestamp.digicert.com' }
    foreach ($f in $Files) {
        & $kit.FullName sign /fd SHA256 /td SHA256 /tr $ts /f $pfx /p $env:ONYX_CODESIGN_PASSWORD /d 'ONYX' $f
        if ($LASTEXITCODE) { throw "signtool failed on $f (exit $LASTEXITCODE)" }
        $sig = Get-AuthenticodeSignature $f
        if ($sig.Status -ne 'Valid') { throw "signature invalid on ${f}: $($sig.Status)" }
        Write-Host "  signed: $f"
    }
}

function Get-InnoSetupCompiler {
    $dir = Join-Path $ToolsRoot 'InnoSetup6'
    $iscc = Join-Path $dir 'ISCC.exe'
    if (Test-Path $iscc) { return $iscc }
    $installer = Get-VerifiedDownload "https://github.com/jrsoftware/issrc/releases/download/is-6_7_1/innosetup-$InnoVersion.exe" $InnoSha256 "innosetup-$InnoVersion.exe"
    Write-Host "-- installing Inno Setup $InnoVersion into $dir"
    $p = Start-Process -FilePath $installer -ArgumentList @('/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART', '/CURRENTUSER', "/DIR=$dir", '/NOICONS') -Wait -PassThru
    if ($p.ExitCode -ne 0 -or -not (Test-Path $iscc)) { throw "Inno Setup install failed (exit $($p.ExitCode))" }
    return $iscc
}

# --- verification ------------------------------------------------------------
# Called as: Assert (expr), 'msg'  -- PowerShell passes (expr,'msg') as one array
function Assert($pair) {
    $cond = $pair[0]; $msg = $pair[1]
    if (-not [bool]$cond) { throw $msg }
}
Assert-DependencyStore   # full dependency + vendor + packaging store validation

foreach ($p in $Projs) {
    $pub = Get-PubDir $p
    Assert (Test-Path (Join-Path $pub "$($p.blob).exe")), "missing $($p.blob).exe in $($p.key) publish dir"

    if ($p.tfm -like 'net8.0*') {
        $rc = Get-Content (Join-Path $pub "$($p.blob).runtimeconfig.json") -Raw | ConvertFrom-Json
        if ($p.self) {
            $fw = $rc.runtimeOptions.includedFrameworks
            Assert $fw, "$($p.key): runtimeconfig is not self-contained"
            $core = $fw | Where-Object { $_.Name -eq 'Microsoft.NETCore.App' }
            Assert ($core -and $core.Version -eq $Net8Runtime), "$($p.key): NETCore.App $Net8Runtime pin wrong"
            foreach ($f in 'hostfxr.dll','hostpolicy.dll','coreclr.dll') {
                Assert (Test-Path (Join-Path $pub $f)), "missing $f in $($p.key) publish dir"
            }
            # WindowsDesktop expectation (self-contained only): app must pin it.
            $wd = $fw | Where-Object { $_.Name -eq 'Microsoft.WindowsDesktop.App' }
            Assert (($p.tfm -like '*-windows') -eq [bool]$wd), "$($p.key): unexpected WindowsDesktop runtime present/absent"
        } else {
            Assert (-not $rc.runtimeOptions.includedFrameworks), "$($p.key): unexpectedly self-contained"
            $expected = $(if ($p.tfm -like '*-windows') { 'Microsoft.WindowsDesktop.App' } else { 'Microsoft.NETCore.App' })
            $declared = @()
            if ($rc.runtimeOptions.framework)  { $declared += $rc.runtimeOptions.framework }
            if ($rc.runtimeOptions.frameworks) { $declared += $rc.runtimeOptions.frameworks }
            $match = $declared | Where-Object { $_.name -eq $expected -and $_.version -like '8.*' }
            Assert $match, "$($p.key): runtimeconfig does not target $expected 8.x"
            foreach ($f in 'hostfxr.dll','hostpolicy.dll','coreclr.dll','clrjit.dll') {
                Assert (-not (Test-Path (Join-Path $pub $f))), "unexpected bundled runtime file $f in $($p.key) publish dir"
            }
        }
    }
}
Write-Host 'Runtime config verification OK'
Mark-Stage 'restore+publish+verify'

# Frontend payload checks are done after assembly (below).

# --- assemble the complete runnable payload ----------------------------------
$Payload = Join-Path $StageDir 'payload'
if (Test-Path $Payload) { Remove-Item $Payload -Recurse -Force }
New-Item $Payload -ItemType Directory -Force | Out-Null

function Copy-Tree([string]$From, [string]$To) {
    New-Item $To -ItemType Directory -Force | Out-Null
    Get-ChildItem $From -Recurse -File | Where-Object { $_.Extension -ne '.pdb' } | ForEach-Object {
        $rel = $_.FullName.Substring($From.Length).TrimStart('\/')
        $dst = Join-Path $To $rel
        New-Item (Split-Path -Parent $dst) -ItemType Directory -Force | Out-Null
        Copy-Item $_.FullName $dst -Force
    }
    # preserve empty source directories (e.g. the empty manual FFmpeg drop
    # folder tools\ffmpeg that ships with every distribution)
    Get-ChildItem $From -Recurse -Directory | ForEach-Object {
        $rel = $_.FullName.Substring($From.Length).TrimStart('\/')
        New-Item (Join-Path $To $rel) -ItemType Directory -Force | Out-Null
    }
}

# app publish -> payload root
Copy-Tree (Get-PubDir $Projs[0]) (Join-Path $Payload '.')

# web UI: Source\Frontend\app|gaming -> payload\web\app|gaming (runtime web root is <exe dir>\web)
Copy-Tree (Join-Path $SourceRoot 'Frontend\app')    (Join-Path $Payload 'web\app')
Copy-Tree (Join-Path $SourceRoot 'Frontend\gaming') (Join-Path $Payload 'web\gaming')

# helper -> NetworkHelper\, relay -> tools\tg-relay\, uninstaller -> tools\uninstaller\
Copy-Tree (Get-PubDir $Projs[1]) (Join-Path $Payload 'NetworkHelper')

# PawnIO is NOT bundled: the setup downloads the official signed installer from
# namazso/PawnIO.Setup at install time and runs it (see Build\packaging\onyx.iss).
Copy-Tree (Get-PubDir $Projs[2]) (Join-Path $Payload 'tools\tg-relay')

# Relay self-heal contract runtime files: TelegramBotService.cs requires register-relay-task.ps1
# and tg-relay-launch.vbs at tools\tg-relay next to the app in every complete build.
foreach ($f in 'register-relay-task.ps1','tg-relay-launch.vbs') {
    $rsrc = Join-Path $SourceRoot "TgRelay\$f"
    Assert (Test-Path $rsrc), "TgRelay\$f missing from Source (TelegramBotService runtime contract)"
    Copy-Item $rsrc (Join-Path $Payload "tools\tg-relay\$f") -Force
}
Copy-Tree (Get-PubDir $Projs[3]) (Join-Path $Payload 'tools\uninstaller')

# Uninstaller runtime brand art: the uninstaller UI loads wizard-back.png / wizard-image.png
# from its own exe directory. Ship it beside the deployed uninstaller (and at the
# payload root for compatibility with an in-place upgrade from older installs).
foreach ($png in 'wizard-back.png','wizard-image.png') {
    $pngSrc = Join-Path $SourceRoot "Installer\assets\$png"
    Assert (Test-Path $pngSrc), "Installer\assets\$png missing (uninstaller runtime art)"
    Copy-Item $pngSrc (Join-Path $Payload "tools\uninstaller\$png") -Force
    Copy-Item $pngSrc (Join-Path $Payload $png) -Force
}

# ---- Vendored runtime inputs: capture component (PresentMon). These are prebuilt external binaries that this build does
# not compile (FpsMonitor/Replay runtime dependencies). They are
# vendored in Build\vendor (vendor\runtime\, mirrored from the
# verified Baseline extraction; see vendor\VENDOR-LICENSES.md)
# and every file is SHA-256-verified before AND after copying. Paths follow the
# release layout exactly.
#
# FFmpeg is NOT shipped anymore. The recorder provisions it on demand:
# FfmpegDependencyManager downloads the pinned official gyan.dev FFmpeg
# Essentials build on first recorder use, verifies the archive and each binary
# against SHA-256 pins, and installs it beside the app (or in per-user app data).
# gyan.dev 8.1.1 essentials build (hash-verified); the former custom
$VendorRuntime = Join-Path $VendorRoot 'runtime'
Assert (Test-Path $VendorRuntime), "vendored runtime inputs missing at $VendorRuntime - the Build\vendor store must ship vendor\runtime\"
$RuntimeInputs = @(
    @{ Rel = 'tools\PresentMon.exe';            Sha = 'B2A706BC6AD475749E3B7E3409263AA1E6906D45BDCF993F6DBC0F660188F1AF' }
)
foreach ($ri in $RuntimeInputs) {
    $bSrc = Join-Path $VendorRuntime $ri.Rel
    Assert (Test-Path $bSrc), "vendored runtime input missing: vendor\runtime\$($ri.Rel)"
    $bHash = (Get-FileHash $bSrc -Algorithm SHA256).Hash
    if ($bHash -ne $ri.Sha) { throw "vendored runtime input hash mismatch: $($ri.Rel) found $bHash expected $($ri.Sha)" }
    $bDst = Join-Path $Payload $ri.Rel
    New-Item (Split-Path $bDst -Parent) -ItemType Directory -Force | Out-Null
    Copy-Item $bSrc $bDst -Force
    $bHash2 = (Get-FileHash $bDst -Algorithm SHA256).Hash
    if ($bHash2 -ne $ri.Sha) { throw "staged copy hash mismatch: $($ri.Rel) found $bHash2 expected $($ri.Sha)" }
}
$LicDir = Join-Path $VendorRoot 'ffmpeg-licenses'
# Notices for the redistributed PresentMon binary. FFmpeg license texts remain
# available in vendor\ffmpeg-licenses\ as dependency-store documentation,
# but are no longer staged into the payload because FFmpeg is not distributed.
Copy-Item (Join-Path $LicDir 'PresentMon-NOTICE.txt') (Join-Path $Payload 'tools\PresentMon-NOTICE.txt') -Force

# Redistributed-vendor license records ship with the payload (see
# vendor\VENDOR-LICENSES.md): the manifest plus the vendored license
# texts for the GPL-2 PawnIO installer, the MPL-2.0 libraries, the Apache-2.0
# HidSharp library and the OFL-1.1 Poppins font, plus the per-project upstream
# license texts under licenses\upstream\ (MIT/Apache/public-domain notices for
# every shipped third-party binary, VENDOR-LICENSES.md F3). The PresentMon notice
# already ships inside tools\; duplicating it here keeps one canonical folder.
$LicManifest = Join-Path $VendorRoot 'VENDOR-LICENSES.md'
Assert (Test-Path $LicManifest), 'vendor\VENDOR-LICENSES.md missing (redistribution record)'
New-Item (Join-Path $Payload 'licenses') -ItemType Directory -Force | Out-Null
Copy-Item $LicManifest (Join-Path $Payload 'licenses\VENDOR-LICENSES.md') -Force
foreach ($f in 'PawnIO-COPYING-GPLv2.txt','MPL-2.0.txt','APACHE-2.0-HidSharp.txt','OFL-1.1-Poppins.txt','OFL-1.1-Vazirmatn.txt') {
    $lsrc = Join-Path $VendorRoot "licenses\$f"
    Assert (Test-Path $lsrc), "vendored license text missing: vendor\licenses\$f"
    Copy-Item $lsrc (Join-Path $Payload "licenses\$f") -Force
}
# Per-project upstream license texts (VENDOR-LICENSES.md F3). Fail closed: a
# missing or empty upstream folder is a licensing defect, not a warning.
$UpstreamLic = Join-Path $VendorRoot 'licenses\upstream'
Assert (Test-Path $UpstreamLic), 'vendor\licenses\upstream missing (upstream license texts, VENDOR-LICENSES.md F3)'
$UpstreamFiles = @(Get-ChildItem $UpstreamLic -File)
Assert ($UpstreamFiles.Count -ge 10), "vendor\licenses\upstream has only $($UpstreamFiles.Count) files (expected >= 10)"
$UpstreamDest = Join-Path $Payload 'licenses\upstream'
New-Item $UpstreamDest -ItemType Directory -Force | Out-Null
foreach ($u in $UpstreamFiles) {
    Copy-Item $u.FullName (Join-Path $UpstreamDest $u.Name) -Force
    Assert ((Get-FileHash (Join-Path $UpstreamDest $u.Name) -Algorithm SHA256).Hash -eq (Get-FileHash $u.FullName -Algorithm SHA256).Hash), "upstream license copy not byte-identical: $($u.Name)"
}
Copy-Item (Join-Path $LicDir 'PresentMon-NOTICE.txt') (Join-Path $Payload 'licenses\PresentMon-NOTICE.txt') -Force

# updater (side-car binary, kept out of the QA check 'app changed need not match baseline')
$upd = Get-PubDir $Projs[4]
if (Test-Path (Join-Path $upd 'ONYX.Updater.exe')) {
    Copy-Item (Join-Path $upd 'ONYX.Updater.exe') (Join-Path $Payload 'ONYX.Updater.exe') -Force
}

# runtime scripts (small, part of the runnable payload). tg-relay.json ships BOTH
# at the payload root (the Inno Setup staging contract) and inside tools\tg-relay\
# (the runtime seeding source used when the app registers the relay task).
foreach ($f in 'stop-relay.ps1','tg-relay.json') {
    $src = Join-Path $SourceRoot "Installer\$f"
    Assert (Test-Path $src), "Installer\$f missing from Source"
    Copy-Item $src (Join-Path $Payload $f) -Force
    if ($f -eq 'tg-relay.json') { Copy-Item $src (Join-Path $Payload 'tools\tg-relay\tg-relay.json') -Force }
}
Assert (Test-Path (Join-Path $Payload 'tools\tg-relay\tg-relay.json')), 'payload: tools\tg-relay\tg-relay.json missing (relay seeding dependency)'

# --- payload verification ----------------------------------------------------
Assert (Test-Path (Join-Path $Payload 'ONYX.exe')), 'payload: ONYX.exe missing'
Assert (Test-Path (Join-Path $Payload 'NetworkHelper\ONYX.NetworkHelper.exe')), 'payload: helper missing'
Assert (-not (Test-Path (Join-Path $Payload 'NetworkHelper\PawnIO_setup.exe'))), 'payload: PawnIO_setup.exe must NOT be bundled (the setup downloads it at install time)'
Assert (Test-Path (Join-Path $Payload 'tools\tg-relay\OnyxTelegramRelay.exe')), 'payload: relay missing'
Assert (Test-Path (Join-Path $Payload 'tools\PresentMon.exe')), 'payload: tools\PresentMon.exe missing (FpsMonitor dependency)'
# FFmpeg drop folder: ships as an EMPTY directory; the setup downloads FFmpeg
# into it at install time, and the app can also provision it on demand.
$FfDir = Join-Path $Payload 'tools\ffmpeg'
New-Item $FfDir -ItemType Directory -Force | Out-Null
Assert (Test-Path $FfDir), 'payload: tools\ffmpeg missing (FFmpeg target folder)'
Assert ((Get-ChildItem $FfDir -Force | Measure-Object).Count -eq 0), 'payload: tools\ffmpeg must be EMPTY (FFmpeg is downloaded at install time, not shipped)'
Assert (Test-Path (Join-Path $Payload 'tools\PresentMon-NOTICE.txt')), 'payload: PresentMon notice missing'
Assert (Test-Path (Join-Path $Payload 'licenses\VENDOR-LICENSES.md')), 'payload: vendor license manifest missing'
Assert (Test-Path (Join-Path $Payload 'licenses\PawnIO-COPYING-GPLv2.txt')), 'payload: PawnIO GPLv2 license text missing'
# PawnIO corresponding source (GPLv2 §3(a)): exact upstream trees, pinned by SHA-256.
$PawnSourceDir = Join-Path $VendorRoot 'pawnio-source'
Assert (Test-Path $PawnSourceDir), 'vendor\pawnio-source missing (PawnIO corresponding source)'
$PawnSourceDest = Join-Path $Payload 'licenses\PawnIO-source'
New-Item $PawnSourceDest -ItemType Directory -Force | Out-Null
foreach ($f in Get-ChildItem $PawnSourceDir -File) {
    Copy-Item $f.FullName (Join-Path $PawnSourceDest $f.Name) -Force
}
Assert ((Get-ChildItem $PawnSourceDest -File -ErrorAction SilentlyContinue).Count -ge 2), 'payload: PawnIO corresponding source incomplete'
# PawnIO modules corresponding source: ONYX's SMBus modules are byte-identical
# to the official PawnIO.Modules 0.2.11 release (LGPL-2.1-or-later).
$PawnModuleSourceDir = Join-Path $VendorRoot 'pawnio-modules-source'
Assert (Test-Path $PawnModuleSourceDir), 'vendor\pawnio-modules-source missing (PawnIO modules corresponding source)'
$PawnModuleSourceDest = Join-Path $Payload 'licenses\PawnIO-modules-source'
New-Item $PawnModuleSourceDest -ItemType Directory -Force | Out-Null
foreach ($f in Get-ChildItem $PawnModuleSourceDir -File) {
    Copy-Item $f.FullName (Join-Path $PawnModuleSourceDest $f.Name) -Force
}
Assert ((Get-ChildItem $PawnModuleSourceDest -File -ErrorAction SilentlyContinue).Count -ge 1), 'payload: PawnIO modules corresponding source missing'
$UpstreamCount = @(Get-ChildItem (Join-Path $Payload 'licenses\upstream') -File -ErrorAction SilentlyContinue).Count
Assert ($UpstreamCount -ge 10), "payload: licenses\upstream must contain the upstream license texts (found $UpstreamCount)"

Assert (Test-Path (Join-Path $Payload 'tools\tg-relay\OnyxTelegramRelay.runtimeconfig.json')), 'payload: relay runtimeconfig missing'
Assert (-not (Test-Path (Join-Path $Payload 'tools\tg-relay\hostfxr.dll')) -and
        -not (Test-Path (Join-Path $Payload 'tools\tg-relay\coreclr.dll'))), 'payload: relay must be framework-dependent (no bundled runtime)'
Assert (-not (Test-Path (Join-Path $Payload 'NetworkHelper\hostfxr.dll')) -and
        -not (Test-Path (Join-Path $Payload 'NetworkHelper\coreclr.dll'))), 'payload: helper must be framework-dependent (no bundled runtime)'
Assert ((Test-Path (Join-Path $Payload 'web\app\index.html')) -and (Get-ChildItem (Join-Path $Payload 'web\app') -Recurse -File).Count -gt 20), 'payload: web app payload missing'
Assert (Test-Path (Join-Path $Payload 'web\gaming')), 'payload: web gaming payload missing'
# tg-relay.json in payload must have a blank bot token (no credentials in deliverable)
$prefixless = Join-Path $Payload 'tg-relay.json'
if (Test-Path $prefixless) {
    $j = Get-Content $prefixless -Raw
    if ($j -match 'bot[0-9]+:[A-Za-z0-9_-]{30,}') { throw 'tg-relay.json contains a real bot token - aborting' }
}
Write-Host "Payload OK: $Payload"
Mark-Stage 'payload assembly'

# version: read from the app's AssemblyInfo (single source of truth) - drives
# the versioned distribution filenames required by the GitHub update feed
$AppVersion = '1.0.1'
$AssemblyInfo = Join-Path $SourceRoot 'Application\Properties\AssemblyInfo.cs'
if (Test-Path $AssemblyInfo) {
    $m = Select-String -Path $AssemblyInfo -Pattern 'AssemblyInformationalVersion\("([^"]+)"\)' | Select-Object -First 1
    if ($m) { $AppVersion = $m.Matches[0].Groups[1].Value }
}
if ($AppVersion -notmatch '^\d+\.\d+\.\d+(?:\.\d+)?$') {
    throw "unexpected application version: $AppVersion"
}
$AppVersion4 = if (@($AppVersion.Split('.')).Count -eq 3) { "$AppVersion.0" } else { $AppVersion }
Write-Host "-- distribution version: $AppVersion"

# --- code signing of ONYX-built binaries (before any packaging) -------------
$ThirdPartyExe = @('PresentMon.exe', 'createdump.exe')
$OnyxExe = @(Get-ChildItem $Payload -Recurse -Filter *.exe | Where-Object { $_.Name -notin $ThirdPartyExe } | ForEach-Object { $_.FullName })
Invoke-CodeSign $OnyxExe

# --- payload manifest (live updater integrity + stale-file cleanup) -----------
# Written AFTER code signing so the recorded SHA-256 values describe the exact
# bytes that ship. Both distributions consume the same payload; the updater
# verifies every listed file before replacing anything and uses the manifest
# from the previous version to remove only files that ONYX itself shipped.
$ManifestPath = Join-Path $Payload 'onyx-payload-manifest.json'
if (Test-Path $ManifestPath) { Remove-Item $ManifestPath -Force }
$ManifestFiles = @(Get-ChildItem $Payload -Recurse -File |
    Where-Object { $_.Extension -ne '.pdb' -and $_.Name -ne 'onyx-payload-manifest.json' } |
    Sort-Object FullName |
    ForEach-Object {
        [pscustomobject]@{
            path   = $_.FullName.Substring($Payload.Length).TrimStart('\', '/').Replace('\', '/')
            size   = $_.Length
            sha256 = (Get-FileHash $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant()
        }
    })
$ManifestJson = [pscustomobject]@{ version = $AppVersion; files = $ManifestFiles } | ConvertTo-Json -Depth 3
[IO.File]::WriteAllText($ManifestPath, $ManifestJson, (New-Object Text.UTF8Encoding($false)))
Assert ((Get-Content $ManifestPath -Raw) -match '"files"'), 'payload manifest was not written'
Write-Host "-- payload manifest: $($ManifestFiles.Count) verified file(s)"

# --- Windows Installer EXE (Inno Setup) --------------------------------------
# The iss master script lives in the Build\packaging store; it stages the
# payload with the ONYX-branded wizard that mirrors the uninstaller UI,
# provisions the external dependencies from their official upstream sources,
# registers the helper service + relay task, and installs to {app}.
$IssPath = Join-Path $PackagingRoot 'onyx.iss'
if (-not $NoInstaller) {
    Assert (Test-Path $IssPath), 'installer: packaging\onyx.iss missing'
    $Iscc = Get-InnoSetupCompiler

    $PkgDir = Join-Path $StageDir 'installer'
    if (Test-Path $PkgDir) { Remove-Item $PkgDir -Recurse -Force }
    New-Item $PkgDir -ItemType Directory -Force | Out-Null
    # stage: payload + iss + assets + tg-relay.json exactly as the iss expects.
    # Assets are composed from TWO stores since the 2026-12-09 split: the ISS-only
    # header art (wizard-small.png) from the Build\packaging store, and the
    # runtime uninstaller art (wizard-back/image + onyx-setup.ico) whose canonical
    # copy lives beside the uninstaller projects in Source\Installer\assets.
    Write-Host '-- staging installer'
    Copy-Tree $Payload (Join-Path $PkgDir 'payload')
    New-Item (Join-Path $PkgDir 'assets') -ItemType Directory -Force | Out-Null
    Copy-Item (Join-Path $PackagingRoot 'assets\wizard-small.png') (Join-Path $PkgDir 'assets\wizard-small.png') -Force
    Copy-Item (Join-Path $Root 'assets\logo\onyx-logo.png') (Join-Path $PkgDir 'assets\onyx-logo.png') -Force
    foreach ($png in 'wizard-back.png','wizard-image.png','onyx-setup.ico') {
        Copy-Item (Join-Path $SourceRoot "Installer\assets\$png") (Join-Path $PkgDir "assets\$png") -Force
    }
    Copy-Item $IssPath (Join-Path $PkgDir 'onyx.iss') -Force
    # the iss ships tg-relay.json to {commonappdata}\ONYX (onlyifdoesntexist):
    # use the SAME blank-token template from the payload root
    Copy-Item (Join-Path $Payload 'tg-relay.json') (Join-Path $PkgDir 'tg-relay.json') -Force
    # wizard-small.png: use the shipped asset if present, else the ISS default is not used
    Assert (Test-Path (Join-Path $PkgDir 'assets\wizard-small.png')), 'installer: assets\wizard-small.png missing'
    Assert (Test-Path (Join-Path $PkgDir 'assets\onyx-logo.png')), 'installer: assets\onyx-logo.png missing'
    Assert (Test-Path (Join-Path $PkgDir 'assets\wizard-back.png')), 'installer: assets\wizard-back.png missing'
    Assert (Test-Path (Join-Path $PkgDir 'assets\wizard-image.png')), 'installer: assets\wizard-image.png missing'
    Assert (Test-Path (Join-Path $PkgDir 'assets\onyx-setup.ico')), 'installer: assets\onyx-setup.ico missing'
    foreach ($font in 'Vazirmatn-Regular.ttf','Vazirmatn-Bold.ttf') {
        Assert (Test-Path (Join-Path $Payload "web\app\fonts\$font")), "installer: web\app\fonts\$font missing"
    }

    # External dependencies (FFmpeg, PawnIO, .NET Desktop Runtime, WebView2) are
    # NOT passed to the iss as files: the setup downloads them from their official
    # upstream sources at install time (see the [Code] section of onyx.iss).
    $IsccArgs = @((Join-Path $PkgDir 'onyx.iss'), "/DAppVersion=$AppVersion", "/DAppVersion4=$AppVersion4", "/DOutDir=`"$OutDir`"", "/DStagingDir=`"$PkgDir\payload`"", "/DAssetDir=`"$PkgDir\assets`"")
    Write-Host '-- compiling installer (ISCC)'
    & $Iscc @IsccArgs | ForEach-Object { Write-Host "  $_" }
    if ($LASTEXITCODE) { throw "ISCC failed (exit $LASTEXITCODE)" }

    $SetupExe = Join-Path $OutDir 'ONYX-Installer-x64.exe'
    Assert (Test-Path $SetupExe), "installer: setup exe missing at $SetupExe"
    $SetupVersion = ([string](Get-Item $SetupExe).VersionInfo.ProductVersion).Trim()
    Assert (($SetupVersion -eq $AppVersion)), "installer: setup ProductVersion '$SetupVersion' does not match application version '$AppVersion'"
    Invoke-CodeSign @($SetupExe)
    Write-Host "Installer OK: $SetupExe"
    Mark-Stage 'installer (ISCC+sign)'
}

Write-Host "Installer-only build complete."
Write-Host ('Stage timings (s): ' + (($StageTimes.GetEnumerator() | ForEach-Object { "$($_.Key)=$($_.Value)" }) -join ', ') + ", total=$([Math]::Round($BuildClock.Elapsed.TotalSeconds, 1))")
