# Usage:
#   powershell -ExecutionPolicy Bypass -File Build\verify-contracts.ps1                # default payload
#   powershell -ExecutionPolicy Bypass -File Build\verify-contracts.ps1 -PayloadDir X  # external payload
param (
    # payload folder to verify; empty = <root>\Build\Staging\payload (CI/release default)
    [string]$PayloadDir = '',
    # compiled installer to verify; empty = <root>\Artifacts\ONYX-Installer-x64.exe
    [string]$InstallerPath = ''
)
$ErrorActionPreference = 'Stop'
# Root is resolved from this script's own location (<root>\Build -> root),
# never hardcoded: works in a task copy AND in the repository root.
$Root   = Split-Path -Parent $PSScriptRoot
$Wsrc   = Join-Path $Root 'Source'
$BuildRoot = $PSScriptRoot
# Default payload lives under the repository-local staging root (Build\Staging), see build.ps1;
$Payload = if ([string]::IsNullOrWhiteSpace($PayloadDir)) { Join-Path $Root 'Build\Staging\payload' } else { [IO.Path]::GetFullPath($PayloadDir) }

# --- 2026-12-09 Source/store separation invariants + dependency store ---
$DepsRoot   = Join-Path $BuildRoot 'deps'
$VendorRoot = Join-Path $BuildRoot 'vendor'
if (-not (Test-Path (Join-Path $DepsRoot 'libs')))          { throw "dependency store missing: $DepsRoot\libs" }
if (-not (Test-Path (Join-Path $DepsRoot 'nhlibs')))        { throw "dependency store missing: $DepsRoot\nhlibs" }
if (-not (Test-Path (Join-Path $VendorRoot 'VENDOR-LICENSES.md'))) { throw "vendor store missing: $VendorRoot\VENDOR-LICENSES.md" }
if (Test-Path (Join-Path $Wsrc 'libs'))                     { throw 'separation invariant violated: Source\libs still exists' }
if (Test-Path (Join-Path $Wsrc 'nhlibs'))                   { throw 'separation invariant violated: Source\nhlibs still exists' }
if (Test-Path (Join-Path $Wsrc 'Installer\vendor'))         { throw 'separation invariant violated: Source\Installer\vendor still exists' }
if (Test-Path (Join-Path $Wsrc 'Installer\packaging'))      { throw 'separation invariant violated: Source\Installer\packaging still exists' }
# Build-orchestration files live ONLY in Build (2026-12-10 phase)
foreach ($f in 'build.ps1','Directory.Build.props','Directory.Build.targets') {
    if (Test-Path (Join-Path $Wsrc $f)) { throw "separation invariant violated: Source\$f still exists (build orchestration moved to Build)" }
}
foreach ($f in 'build.ps1','Directory.Build.props','Directory.Build.targets') {
    if (-not (Test-Path (Join-Path $BuildRoot $f))) { throw "build-orchestration file missing: Build\$f" }
}
# The consuming projects must import the build orchestration props/targets
foreach ($p in 'Application\ONYX.csproj','NetworkHelper\ONYX.NetworkHelper.csproj','TgRelay\OnyxTelegramRelay.csproj') {
    $cs = Get-Content (Join-Path $Wsrc $p) -Raw
    if ($cs -notmatch 'Build\\Directory\.Build\.props')  { throw "missing explicit props import in $p" }
    if ($cs -notmatch 'Build\\Directory\.Build\.targets') { throw "missing explicit targets import in $p" }
    if ($cs -match '\.\.\\libs\\|\.\.\\nhlibs\\') { throw "$p still references pre-split relative libs/nhlibs paths" }
}
$libsCount = (Get-ChildItem (Join-Path $DepsRoot 'libs') -File).Count
$nhCount   = (Get-ChildItem (Join-Path $DepsRoot 'nhlibs') -File).Count
if ($libsCount -ne 28) { throw "dependency store libs count $libsCount != 28" }
if ($nhCount -ne 54)   { throw "dependency store nhlibs count $nhCount != 54" }
if (-not (Test-Path (Join-Path $DepsRoot 'DEPENDENCIES-MANIFEST.md'))) { throw 'DEPENDENCIES-MANIFEST.md missing from dependency store' }
# Store integrity: recompute every hash recorded in DEPENDENCIES-MANIFEST.md
# (manifest paths are relative to Build\deps\, see DEPENDENCIES-MANIFEST.md)
$storeBad = 0
foreach ($line in (Get-Content (Join-Path $DepsRoot 'DEPENDENCIES-MANIFEST.md'))) {
    if ($line -match '^\| `(.+?)` \| `([0-9a-f]{64})` \|') {
        $rel = $Matches[1]
        $want = $Matches[2]
        # Only the libs/ and nhlibs/ tables describe the reference store;
        # later sections of this manifest record licenses, NuGet packages and
        # setup-downloaded components.
        if ($rel -notmatch '^(libs|nhlibs)/') { continue }
        # manifest paths are relative to Build\deps\ (libs/..., nhlibs/...)
        $f = Join-Path $DepsRoot $rel
        if (-not (Test-Path $f)) { $storeBad++; Write-Host "STORE MISSING: $rel"; continue }
        if ((Get-FileHash $f -Algorithm SHA256).Hash.ToLowerInvariant() -ne $want) { $storeBad++; Write-Host "STORE HASH MISMATCH: $rel" }
    }
}
if ($storeBad) { throw "dependency store verification failed ($storeBad items)" }
Write-Host 'Dependency + vendor stores OK (82 DLLs hash-verified against manifest, Source separation invariants hold)'

$Contract = @(
  @{ File = "$Wsrc\Application\ONYX.App.Services\NetworkHelperClient.cs"; Patterns = 'EnsureServiceRegistered','PipeServerPresent','BeginAppShutdown' },
  @{ File = "$Wsrc\Application\ONYX.App.Services\OnyxBgProcesses.cs";        Patterns = 'BeginAppShutdown' },
  @{ File = "$Wsrc\Application\ONYX.App.Services.Lighting\RgbCoordinator.cs"; Patterns = 'KickHelperService','EnsureHelper','OffForAppExit' },
  @{ File = "$Wsrc\Application\ONYX.App\OnyxAppContext.cs";                    Patterns = 'EnsureHelper','EnsureRelayTaskRegistered','AutoRecoverRgbAfterShutdownTrip','NativeFrameLimiter.Shutdown' },
  @{ File = "$Wsrc\Application\ONYX.App.Services\TelegramBotService.cs";      Patterns = 'EnsureRelayTaskRegistered' },
  @{ File = "$Wsrc\Application\ONYX.App.Services\HardwareOptimizationService.cs"; Patterns = '_startupTuneSeatPending','seated at startup','ReconcileFanCurve(GpuSuiteEnabled && !IdentityHeld())' },
  @{ File = "$Wsrc\TgRelay\register-relay-task.ps1";                          Patterns = 'NoStart' },
  @{ File = "$Wsrc\NetworkHelper\ONYX.NetworkHelper.Lighting.Host\RgbEngine.cs"; Patterns = '_bootSmbusRetryAtMs','bootSmbus.SmbusOpenState' },
  @{ File = "$Wsrc\Application\ONYX.Rgb\RgbDiagnosticState.cs";                 Patterns = 'ArgbHeaders ?? new List<RgbArgbHeaderDto>' },
  @{ File = "$Wsrc\Application\ONYX.App.Services.Lighting.AuraDram\AuraDramHost.cs"; Patterns = 'direct?.Devices ?? new List<RgbDeviceDto>' },
  @{ File = "$Wsrc\NetworkHelper\ONYX.NetworkHelper.Lighting.Host\RgbCrashBreaker.cs"; Patterns = 'MarkStopBegun' },
  @{ File = "$Wsrc\NetworkHelper\ONYX.NetworkHelper.Lighting.Host\RgbHost.cs"; Patterns = 'MarkStopBegun' },
  @{ File = "$Wsrc\NetworkHelper\ONYX.NetworkHelper\AppLivenessWatchdog.cs";    Patterns = 'StopApplication' },
  @{ File = "$Wsrc\Application\ONYX.App.Services\FrameLockHub.cs";               Patterns = 'IgnoreExes.Contains(exe)','flerr','ApplyEntry','NativeFrameLimiter','ClearLegacyRtssLimit' },
  @{ File = "$Wsrc\Frontend\app\tabs\framelock.js";                              Patterns = 'a.game || a.added','fl-live' },
  @{ File = "$Wsrc\Application\ONYX.App.Services\NativeFrameLimiter.cs";           Patterns = 'Present','P1','DebugActiveProcess','DrainDebugEvents' },
  @{ File = "$Wsrc\Application\ONYX.App.Services\AppShortcuts.cs";              Patterns = 'Ensure','WScript.Shell','CreateShortcut','TargetPath' },
  @{ File = "$Wsrc\Application\ONYX.App.Services\GpuFanCurveService.cs";        Patterns = 'control loop NOT started','Fan-stop zone: the fan is HELD at 0%','EnterScanOwnership','EnterSmartOwnership' },
  @{ File = "$Wsrc\Application\ONYX.App.Services\FanControlHub.cs";             Patterns = 'SyncGpuOwnership','GpuFanOwnership','engineWasOn' },
  @{ File = "$Wsrc\Frontend\app\tabs\fancontrol.js";                            Patterns = 'lockOv','LOCK_BADGE' },
  @{ File = "$Wsrc\Frontend\app\i18n\en.js";                                    Patterns = 'Applied live by ONYX','Next launch','no external app needed','Controlled by Smart GPU Fan Curve' }
)
$missing = @()
foreach ($c in $Contract) {
  $src = Get-Content $c.File -Raw
  foreach ($p in $c.Patterns) {
    if (-not $src.Contains($p)) { $missing += "CONTRACT MISSING: '$p' in $($c.File)" }
  }
}
if ($missing) { $missing | ForEach-Object { Write-Host $_ }; throw 'contract check failed' }
Write-Host ('Self-heal contracts OK (' + $Contract.Count + ' files)')

if ((Get-Content "$Wsrc\Frontend\app\tabs\rgb.js" -Raw).Contains('rgbOffExit')) { throw 'rgbOffExit toggle must stay removed' }
if ((Get-Content "$Wsrc\Frontend\app\tabs\framelock.js" -Raw).Contains('RTSS')) { throw 'framelock.js must not reference RTSS' }
Write-Host 'Negative guards OK'

# build.ps1 must refer to the Build\ stores, not to pre-split Source paths, and must
# resolve its root from the build script home
$bp = Get-Content (Join-Path $BuildRoot 'build.ps1') -Raw
if ($bp -match 'Installer\\(vendor|packaging)') { throw 'build.ps1 still references pre-split Source\Installer vendor/packaging paths' }
if ($bp -notmatch 'OnyxDependenciesRoot') { throw 'build.ps1 does not pass OnyxDependenciesRoot' }
if ($bp -match [regex]::Escape('-File Source\build.ps1')) { throw 'build.ps1 header still advertises the old Source\build.ps1 invocation' }
Write-Host 'build.ps1 separation references OK'

$jsCount = 0
Get-ChildItem "$Wsrc\Frontend\app" -Recurse -Filter *.js | ForEach-Object {
  node --check $_.FullName 2>$null
  if ($LASTEXITCODE) { throw "JS syntax failed: $($_.FullName)" }
  $jsCount++
}
Write-Host ("Frontend JS syntax OK ($jsCount files)")

foreach ($m in @(
  @{ File = "$Payload\ONYX.exe";                          Want = 'requireAdministrator' },
  @{ File = "$Payload\tools\uninstaller\ONYX.Uninstaller.exe"; Want = 'requireAdministrator' },
  @{ File = "$Payload\tools\tg-relay\OnyxTelegramRelay.exe";   Want = 'asInvoker' },
  @{ File = "$Payload\NetworkHelper\ONYX.NetworkHelper.exe";   Want = 'asInvoker' }
)) {
  $s = [Text.Encoding]::ASCII.GetString([IO.File]::ReadAllBytes($m.File))
  if ($m.Want -eq 'requireAdministrator') {
    if ($s -notmatch 'requireAdministrator') { throw "Manifest lost requireAdministrator: $($m.File)" }
  } else {
    if ($s -match 'requireAdministrator') { throw "Must stay asInvoker: $($m.File)" }
  }
}
Write-Host 'Elevation manifests OK'

# ffmpeg is not vendored since 1.0.10 (on-demand FFmpeg Dependency Manager;
# tools\ffmpeg ships EMPTY by design) — only PresentMon is pinned.
# Vendored binaries live in the Build\vendor store since the 2026-12-09 split.
$VendorRuntime = Join-Path $BuildRoot 'vendor\runtime'
$pins = @{
  'tools\PresentMon.exe'='B2A706BC6AD475749E3B7E3409263AA1E6906D45BDCF993F6DBC0F660188F1AF'
}
$ffDir = Join-Path $Payload 'tools\ffmpeg'
if (-not (Test-Path $ffDir)) { throw 'tools\ffmpeg dir missing (must ship empty by design)' }
if ((Get-ChildItem $ffDir -Force | Measure-Object).Count -ne 0) { throw 'tools\ffmpeg must be EMPTY (ffmpeg is provisioned on demand)' }
foreach ($k in $pins.Keys) {
  $pv = Join-Path $Payload $k
  $h1 = (Get-FileHash (Join-Path $VendorRuntime $k) -Algorithm SHA256).Hash
  $h2 = (Get-FileHash $pv -Algorithm SHA256).Hash
  if ($h1 -ne $pins[$k] -or $h2 -ne $pins[$k]) { throw "vendor hash mismatch: $k" }
}
$pawnPayload = Join-Path $Payload 'NetworkHelper\PawnIO_setup.exe'
if (Test-Path $pawnPayload) { throw 'PawnIO_setup.exe must not be bundled in the payload (setup downloads it at install time)' }
$iss = Get-Content (Join-Path $BuildRoot 'packaging\onyx.iss') -Raw
foreach ($pin in @(
  'https://github.com/GyanD/codexffmpeg/releases/download/8.1.1/ffmpeg-8.1.1-essentials_build.zip',
  '6F58CE889F59C311410F7D2B18895B33C03456463486F3B1EBC93D97A0F54541',
  'https://github.com/namazso/PawnIO.Setup/releases/download/2.2.0/PawnIO_setup.exe',
  '1F519A22E47187F70A1379A48CA604981C4FCF694F4E65B734AAA74A9FBA3032',
  'https://builds.dotnet.microsoft.com/dotnet/WindowsDesktop/8.0.34/windowsdesktop-runtime-8.0.34-win-x64.exe',
  '37AA8A02ACC1973DDD7E3DE993A02007CCEF26B48FA35B09D087FA8AB4602795'
)) {
  if (-not $iss.Contains($pin)) { throw "onyx.iss is missing an official dependency pin: $pin" }
}
$tok = Get-Content (Join-Path $Payload 'tg-relay.json') -Raw
if ($tok -match 'bot[0-9]+:[A-Za-z0-9_-]{30,}') { throw 'tg-relay.json contains a real bot token' }
if (-not (Test-Path (Join-Path $Payload 'tools\tg-relay\tg-relay.json'))) { throw 'tools\tg-relay\tg-relay.json missing' }
if ((Get-Content (Join-Path $Payload 'tools\tg-relay\tg-relay.json') -Raw) -ne $tok) { throw 'tools\tg-relay\tg-relay.json differs from root template' }
Write-Host 'Vendored inputs + PawnIO + blank-token + tg-relay paths OK'

# Upstream per-project license texts (VENDOR-LICENSES.md F3): every shipped
# third-party binary family must carry its original upstream license file, in
# the Build\vendor store AND byte-identical in the payload.
$UpstreamStore = Join-Path $BuildRoot 'vendor\licenses\upstream'
$UpstreamPayload = Join-Path $Payload 'licenses\upstream'
if (-not (Test-Path $UpstreamStore)) { throw "upstream license store missing: $UpstreamStore" }
$RequiredUpstream = @(
  'MIT-NAudio.txt', 'MIT-BouncyCastle.Cryptography.txt', 'MIT-QRCoder.txt',
  'MIT-Vortice.Windows.txt', 'MIT-SharpGenTools.txt', 'MIT-dotnet-foundation.txt',
  'MIT-CsWinRT.txt', 'MIT-PresentMon.txt', 'Apache-2.0-SQLitePCLRaw.txt',
  'SQLite-public-domain.txt', 'Microsoft-WebView2-SDK.txt',
  'dotnet-runtime-THIRD-PARTY-NOTICES.TXT', 'SQLitePCLRaw-NOTICE.txt'
)
foreach ($u in $RequiredUpstream) {
  $s = Join-Path $UpstreamStore $u
  if (-not (Test-Path $s)) { throw "upstream license text missing from store: $u" }
  $p = Join-Path $UpstreamPayload $u
  if (-not (Test-Path $p)) { throw "upstream license text missing from payload: $u" }
  if ((Get-FileHash $s -Algorithm SHA256).Hash -ne (Get-FileHash $p -Algorithm SHA256).Hash) { throw "upstream license copy differs from store: $u" }
}
foreach ($u in (Get-ChildItem $UpstreamStore -Filter 'MIT-*.txt')) {
  if ((Get-Content $u.FullName -Raw) -notmatch 'Permission is hereby granted') { throw "not an MIT license text: $($u.Name)" }
}
$upExtra = @(Get-ChildItem $UpstreamStore -File | Where-Object { $RequiredUpstream -notcontains $_.Name })
if ($upExtra.Count) { throw "unexpected file(s) in vendor\licenses\upstream: $(($upExtra | ForEach-Object Name) -join ', ')" }
Write-Host "Upstream license texts OK ($($RequiredUpstream.Count) files, store == payload)"

# Runtime payloads shipped from the Build\ stores: uninstaller art + installer
# staged assets must all exist in the payload / staging layout.
foreach ($f in @('wizard-back.png','wizard-image.png')) {
  foreach ($d in @($Payload, (Join-Path $Payload 'tools\uninstaller'))) {
    if (-not (Test-Path (Join-Path $d $f))) { throw "runtime uninstaller art missing: $f in $d" }
  }
}
Write-Host 'Runtime uninstaller art OK (staged from Source\Installer\assets)'

$diff = 0; $n = 0
Get-ChildItem "$Wsrc\Frontend\app" -Recurse -File | ForEach-Object {
  $rel = $_.FullName.Substring(("$Wsrc\Frontend\app").Length).TrimStart('\')
  $p = Join-Path (Join-Path $Payload 'web\app') $rel
  $n++
  if (-not (Test-Path $p) -or (Get-FileHash $_.FullName -Algorithm SHA256).Hash -ne (Get-FileHash $p -Algorithm SHA256).Hash) { $diff++; Write-Host "FRONTEND MISMATCH: $rel" }
}
Get-ChildItem "$Wsrc\Frontend\gaming" -Recurse -File | ForEach-Object {
  $rel = $_.FullName.Substring(("$Wsrc\Frontend\gaming").Length).TrimStart('\')
  $p = Join-Path (Join-Path $Payload 'web\gaming') $rel
  $n++
  if (-not (Test-Path $p) -or (Get-FileHash $_.FullName -Algorithm SHA256).Hash -ne (Get-FileHash $p -Algorithm SHA256).Hash) { $diff++; Write-Host "FRONTEND MISMATCH: gaming\$rel" }
}
if ($diff) { throw "frontend mismatch count: $diff" }
Write-Host ("Frontend payload hash-match OK ($n files)")

# --- installer source, staged assets, and compiled metadata -------------------
$StagingRoot = Split-Path -Parent $Payload
$InstallerStage = Join-Path $StagingRoot 'installer'
$CanonicalIss = Join-Path $BuildRoot 'packaging\onyx.iss'
$StagedIss = Join-Path $InstallerStage 'onyx.iss'
if (-not (Test-Path -LiteralPath $StagedIss)) {
  throw "installer stage missing: $StagedIss (build the installer, not only the payload)"
}
$canonicalHash = (Get-FileHash -LiteralPath $CanonicalIss -Algorithm SHA256).Hash
$stagedHash = (Get-FileHash -LiteralPath $StagedIss -Algorithm SHA256).Hash
if ($stagedHash -ne $canonicalHash) { throw 'staged onyx.iss differs from Build\packaging\onyx.iss' }
$issText = Get-Content -LiteralPath $StagedIss -Raw
foreach ($marker in @('TBitmapButton', 'TBitmapImage', 'OnyxButtonBitmap', 'SelectDirPage', "WizardForm.Caption := 'ONYX Installer'")) {
  if (-not $issText.Contains($marker)) { throw "staged onyx.iss is missing custom UI marker: $marker" }
}
$expectedAssets = @{
  'wizard-small.png' = Join-Path $BuildRoot 'packaging\assets\wizard-small.png'
  'wizard-back.png'  = Join-Path $Wsrc 'Installer\assets\wizard-back.png'
  'wizard-image.png' = Join-Path $Wsrc 'Installer\assets\wizard-image.png'
  'onyx-setup.ico'   = Join-Path $Wsrc 'Installer\assets\onyx-setup.ico'
  'onyx-logo.png'    = Join-Path $Root 'assets\logo\onyx-logo.png'
}
foreach ($name in $expectedAssets.Keys) {
  $source = $expectedAssets[$name]
  $staged = Join-Path $InstallerStage "assets\$name"
  if (-not (Test-Path -LiteralPath $source)) { throw "installer asset missing from canonical store: $source" }
  if (-not (Test-Path -LiteralPath $staged)) { throw "installer asset missing from staged build: $staged" }
  if ((Get-FileHash -LiteralPath $source -Algorithm SHA256).Hash -ne (Get-FileHash -LiteralPath $staged -Algorithm SHA256).Hash) {
    throw "staged installer asset differs from canonical store: $name"
  }
}
foreach ($font in 'Vazirmatn-Regular.ttf', 'Vazirmatn-Bold.ttf') {
  $fontPath = Join-Path $Payload "web\app\fonts\$font"
  if (-not (Test-Path -LiteralPath $fontPath)) { throw "installer font missing from payload: $fontPath" }
}
$compiledInstaller = if ([string]::IsNullOrWhiteSpace($InstallerPath)) {
  Join-Path $Root 'Artifacts\ONYX-Installer-x64.exe'
} else {
  [IO.Path]::GetFullPath($InstallerPath)
}
if (-not (Test-Path -LiteralPath $compiledInstaller)) { throw "compiled installer missing: $compiledInstaller" }
$infoText = Get-Content -LiteralPath (Join-Path $Wsrc 'Application\Properties\AssemblyInfo.cs') -Raw
$versionMatch = [regex]::Match($infoText, 'AssemblyInformationalVersion\("([^"]+)"\)')
if (-not $versionMatch.Success) { throw 'AssemblyInformationalVersion not found' }
$appVersion = $versionMatch.Groups[1].Value
$installerInfo = (Get-Item -LiteralPath $compiledInstaller).VersionInfo
$installerProductVersion = ([string]$installerInfo.ProductVersion).Trim()
if ($installerProductVersion -ne $appVersion) {
  throw "installer ProductVersion '$installerProductVersion' does not match app version '$appVersion'"
}
$expectedFileVersion = if (@($appVersion.Split('.')).Count -eq 3) { "$appVersion.0" } else { $appVersion }
$installerFileVersion = ([string]$installerInfo.FileVersion).Trim()
if ($installerFileVersion -ne $expectedFileVersion) {
  throw "installer FileVersion '$installerFileVersion' does not match expected '$expectedFileVersion'"
}
Write-Host "Installer source, staged assets, fonts, and metadata OK ($compiledInstaller)"
