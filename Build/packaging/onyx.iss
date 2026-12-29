; ======================================================================
;  ONYX - Windows x64 installer
;  Build: ISCC onyx.iss  (Inno Setup 6.7+)
;  Custom ONYX-branded wizard: dark theme, brand art, Vazirmatn
;  typography, English messages.
; ======================================================================

#define AppName        "ONYX"
#ifndef AppVersion
#define AppVersion     "1.0.1"
#endif
#ifndef AppVersion4
#define AppVersion4    "1.0.1.0"
#endif
#define AppPublisher   "ONYX"
#define StagingDir     "payload"
#define AssetDir       "assets"
#ifndef OutDir
#define OutDir         "Artifacts"
#endif
#define OutName        "ONYX-Installer-x64"
#define UninstKey      "Software\Microsoft\Windows\CurrentVersion\Uninstall\{B7E42A19-5C31-4F8D-9E2A-71D0C5A3B48E}_is1"

[Setup]
; unique AppId - independent of the existing vendor-branded install
AppId={{B7E42A19-5C31-4F8D-9E2A-71D0C5A3B48E}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher={#AppPublisher}
DefaultGroupName={#AppName}
DefaultDirName={autopf}\{#AppName}
; ALWAYS offer the Select Destination Location page. DisableDirPage defaults to
; "auto", which silently skips the directory page whenever the registry already
; holds a previous-installation record for this AppId - users upgrading (or
; re-running Setup after any earlier install, even a test install) then never
; see the location choice. "no" makes the page show on every interactive run.
DisableDirPage=no
; Keep the previous install dir as the page's default (upgrade behavior), but
; let the user accept or change it; a /DIR= command line still overrides it.
UsePreviousAppDir=yes
DisableProgramGroupPage=yes
; Simple flow: location -> automatic dependency check -> install -> finish.
DisableWelcomePage=yes
DisableReadyPage=yes
SetupIconFile={#AssetDir}\onyx-setup.ico
; --- ONYX visual identity -------------------------------------------------
; minimal dark appearance with the app's own palette (#08080a base,
; #6734ff / #8b5cf6 accents). The animated ONYX mark is drawn in [Code];
; all stock wizard images are blank so no static logo can overlap it.
WizardStyle=modern dark hidebevels includetitlebar
WizardBackColor=#08080a
WizardImageFile=
WizardSmallImageFile=
WizardImageBackColor=#08080a
WizardSmallImageBackColor=#08080a
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
Compression=lzma2/normal
SolidCompression=yes
; FFmpeg ships as an upstream ZIP which the setup extracts after verifying it.
ArchiveExtraction=full
OutputDir={#OutDir}
OutputBaseFilename={#OutName}
; VersionInfoVersion is a Win32 file-version resource field; Inno Setup
; requires four numeric components (x.x.x.x). build.ps1 passes version
; defines from AssemblyInfo so installer metadata cannot drift from releases.
VersionInfoVersion={#AppVersion4}
VersionInfoProductVersion={#AppVersion}
VersionInfoProductName={#AppName}
VersionInfoCompany={#AppName}
VersionInfoDescription={#AppName} {#AppVersion} Setup
MinVersion=10.0
AppMutex=ONYXSetup
CloseApplications=no
RestartApplications=no
UninstallDisplayIcon={app}\ONYX.exe
UninstallDisplayName={#AppName} {#AppVersion}
PrivilegesRequired=admin

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[CustomMessages]
LaunchProgram=Launch %1
UninstallProgram=Uninstall %1
InstallButton=Install
InstallTitle=Install ONYX
InstallSubtitle=Choose where you want to install ONYX.
InstallFolderLabel=Installation folder
InstallingTitle=Installing ONYX
InstallingSubtitle=This can take a few minutes.
FinishedTitle=ONYX is installed
ReqCaption=Checking requirements
ReqDescription=ONYX checks the components it needs and installs any that are missing.
DepPreparing=Checking required components...
DepDone=All required components are ready.
FinishedText=ONYX was installed successfully.
DepFailed=%1 failed:%n%n%2%n%nRetry the operation?
AskSettings=Keep ONYX settings and personal data (accounts, profiles, and defaults)?%n%n"Yes" preserves them so they are restored on the next install.%n"No" deletes them permanently.

[InstallDelete]
; dead vendor-era libraries no longer part of the dependency closure
Type: files; Name: "{app}\Mono.Posix.NETStandard.dll"
Type: files; Name: "{app}\MonoPosixHelper.dll"
Type: files; Name: "{app}\libMonoPosixHelper.dll"
Type: files; Name: "{app}\NAudio.Asio.dll"
Type: files; Name: "{app}\NAudio.Midi.dll"
Type: files; Name: "{app}\NAudio.WinForms.dll"
Type: files; Name: "{app}\Microsoft.Web.WebView2.Wpf.dll"
Type: files; Name: "{app}\Microsoft.Web.WebView2.Wpf.xml"
Type: files; Name: "{app}\microsoft.web.webview2.wpf.xml"
Type: files; Name: "{app}\NetworkHelper\Mono.Posix.NETStandard.dll"
Type: files; Name: "{app}\NetworkHelper\MonoPosixHelper.dll"
Type: files; Name: "{app}\NetworkHelper\libMonoPosixHelper.dll"
; The helper and relay are framework-dependent now. Remove the runtime files
; left behind by older self-contained installs; [Files] restores the current
; framework-dependent set immediately afterwards. PawnIO is downloaded by the
; setup now, so an old bundled copy is removed too.
Type: files; Name: "{app}\NetworkHelper\*.dll"
Type: files; Name: "{app}\NetworkHelper\createdump.exe"
Type: files; Name: "{app}\NetworkHelper\PawnIO_setup.exe"
Type: files; Name: "{app}\tools\tg-relay\*.dll"
Type: files; Name: "{app}\tools\tg-relay\createdump.exe"

[Dirs]
; FFmpeg target folder - ONYX-Installer-x64.exe installs the verified build here.
Name: "{app}\tools\ffmpeg"

[Files]
; wizard fonts first: Setup decompresses the solid archive in order, so
; placing them ahead of the big payload lets the wizard open immediately
Source: "{#StagingDir}\web\app\fonts\Vazirmatn-Regular.ttf"; DestDir: "{tmp}"; Flags: dontcopy
Source: "{#StagingDir}\web\app\fonts\Vazirmatn-Bold.ttf"; DestDir: "{tmp}"; Flags: dontcopy
; wizard logo: extracted to {tmp} for the UI only, never installed
Source: "{#AssetDir}\onyx-logo.png"; DestDir: "{tmp}"; Flags: dontcopy
Source: "{#StagingDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "tg-relay.json"; DestDir: "{commonappdata}\ONYX"; Flags: onlyifdoesntexist uninsneveruninstall
Source: "payload\stop-relay.ps1"; DestDir: "{tmp}"; Flags: dontcopy
; keep a copy of the wizard fonts under {app} so the uninstaller can render
; with the same brand typography (dontcopy files are not available there)
Source: "{#StagingDir}\web\app\fonts\Vazirmatn-Regular.ttf"; DestDir: "{app}\tools\installer-fonts"; Flags: ignoreversion
Source: "{#StagingDir}\web\app\fonts\Vazirmatn-Bold.ttf"; DestDir: "{app}\tools\installer-fonts"; Flags: ignoreversion
; brand art for the uninstaller front-end so its chrome matches the wizard
Source: "assets\wizard-image.png"; DestDir: "{app}\tools\uninstaller"; Flags: ignoreversion
Source: "assets\wizard-back.png"; DestDir: "{app}\tools\uninstaller"; Flags: ignoreversion
Source: "assets\wizard-small.png"; DestDir: "{app}\tools\uninstaller"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\{#AppName}"; Filename: "{app}\ONYX.exe"; Comment: "{#AppName} {#AppVersion}"
Name: "{autoprograms}\{cm:UninstallProgram,{#AppName}}"; Filename: "{app}\tools\uninstaller\ONYX.Uninstaller.exe"; Comment: "{cm:UninstallProgram,{#AppName}}"

[Run]
; Service setup is best-effort: wrap sc/cmd so these entries always exit 0.
; Inno Setup aborts on a non-zero [Run] exit code; a failed/duplicated helper
; service start must not turn a completed file update into update.err.installer.
; ONYX and the updater recheck/restart the helper themselves.
Filename: "{sys}\cmd.exe"; Parameters: "/c (sc create ONYXNetworkHelper binPath= ""{app}\NetworkHelper\ONYX.NetworkHelper.exe"" start= auto DisplayName= ""ONYX Network Helper"") & exit /b 0"; Flags: runhidden; Check: NeedsHelperServiceInstall
Filename: "{sys}\cmd.exe"; Parameters: "/c (sc description ONYXNetworkHelper ""ONYX privileged RGB and network helper service"") & exit /b 0"; Flags: runhidden; Check: NeedsHelperServiceInstall
Filename: "{sys}\cmd.exe"; Parameters: "/c (sc failure ONYXNetworkHelper reset= 86400 actions= restart/5000/restart/10000/restart/30000) & exit /b 0"; Flags: runhidden; Check: NeedsHelperServiceInstall
Filename: "{sys}\cmd.exe"; Parameters: "/c (sc start ONYXNetworkHelper & ping -n 5 127.0.0.1 >nul & (sc query ONYXNetworkHelper | find /i ""RUNNING"" >nul || sc start ONYXNetworkHelper)) & exit /b 0"; Flags: runhidden; Check: NeedsHelperServiceInstall
; skipifsilent: during an in-app update the installer runs silently while the
; updater still owns the transaction. Launching ONYX here would make it hit the
; startup-recovery gate (the journal exists) and race a second updater against
; the running one. Interactive installs still offer the Finish-page launch.
Filename: "{app}\ONYX.exe"; Description: "{cm:LaunchProgram,{#AppName}}"; Flags: nowait postinstall shellexec skipifsilent

[UninstallDelete]
Type: filesandordirs; Name: "{app}"

[UninstallRun]
Filename: "{sys}\cmd.exe"; Parameters: "/c taskkill /f /im ""ONYX.exe"" >nul 2>&1 & ping -n 4 127.0.0.1 >nul"; RunOnceId: "KillApp"; Flags: runhidden waituntilterminated
Filename: "{sys}\schtasks.exe"; Parameters: "/delete /tn ""ONYX Telegram Relay"" /f"; RunOnceId: "DelRelayTask"; Flags: runhidden
Filename: "{sys}\taskkill.exe"; Parameters: "/im OnyxTelegramRelay.exe /f"; RunOnceId: "KillRelay"; Flags: runhidden
Filename: "{sys}\taskkill.exe"; Parameters: "/f /im PresentMon.exe /im ffmpeg.exe"; RunOnceId: "KillCapture"; Flags: runhidden
Filename: "{app}\NetworkHelper\ONYX.NetworkHelper.exe"; Parameters: "--cleanup"; RunOnceId: "CleanONYXHelper"; Flags: runhidden waituntilterminated
Filename: "{sys}\net.exe"; Parameters: "stop ONYXNetworkHelper"; RunOnceId: "StopONYXHelper"; Flags: runhidden
Filename: "{sys}\sc.exe"; Parameters: "delete ONYXNetworkHelper"; RunOnceId: "DelONYXHelper"; Flags: runhidden

[Code]
const
  FR_NOT_PERMANENT = $10;
  WM_FONTCHANGE = $001D;
  SMTO_ABORTIFHUNG = $0002;

  { External dependency pins. These are the same official upstream artifacts the
    application itself uses (see ONYX.App.Services\FfmpegDependencyManager.cs and
    NetworkHelper\PawnIoProvisioner.cs), pinned by SHA-256 and, where the vendor
    signs its binaries, by Authenticode. }
  FfmpegVersion   = '8.1.1';
  FfmpegUrl       = 'https://github.com/GyanD/codexffmpeg/releases/download/8.1.1/ffmpeg-8.1.1-essentials_build.zip';
  FfmpegZipName   = 'ffmpeg-8.1.1-essentials_build.zip';
  FfmpegZipSha    = '6F58CE889F59C311410F7D2B18895B33C03456463486F3B1EBC93D97A0F54541';
  FfmpegExeSha    = '228D7A8556258DE907FDB55F36850078EBC7680B84EC30D84EA02E99BEC1D1EB';
  FfmpegProbeSha  = '0FDE260F5ABD35C9CAFD96F594CC76365A780C1B73A90E35B6A3409EA1DB1BF0';
  FfmpegBinDir    = 'ffmpeg-8.1.1-essentials_build\bin';

  PawnIoVersion   = '2.2.0';
  PawnIoUrl       = 'https://github.com/namazso/PawnIO.Setup/releases/download/2.2.0/PawnIO_setup.exe';
  PawnIoFileName  = 'PawnIO_setup.exe';
  PawnIoSha       = '1F519A22E47187F70A1379A48CA604981C4FCF694F4E65B734AAA74A9FBA3032';
  PawnIoService   = 'SYSTEM\CurrentControlSet\Services\PawnIO';
  PawnIoUninstall = 'SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\PawnIO';

  DotnetUrl       = 'https://builds.dotnet.microsoft.com/dotnet/WindowsDesktop/8.0.34/windowsdesktop-runtime-8.0.34-win-x64.exe';
  DotnetFileName  = 'windowsdesktop-runtime-8.0.34-win-x64.exe';
  DotnetSha       = '37AA8A02ACC1973DDD7E3DE993A02007CCEF26B48FA35B09D087FA8AB4602795';

  WebView2Url     = 'https://go.microsoft.com/fwlink/p/?LinkId=2124703';
  WebView2FileName = 'MicrosoftEdgeWebview2Setup.exe';
  WebView2Client  = '{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}';

  // static ONYX mark shown on every page
  LogoSize        = 100;
  AccentViolet    = $00F65C8B;  // #8B5CF6 (TColor is COLORREF: BBGGRR)
  AccentPurple    = $00FF3467;  // #6734FF

  { ONYX palette shared with Source/Installer/shared/OnyxUi.cs }
  OnyxBase             = $000A0808;  // #08080A
  OnyxSurface          = $00161212;  // #121216
  OnyxField            = $001F1F1F;  // #1F1F1F (TNewPathEdit dark-style brush)
  OnyxElevated         = $00211B1B;  // #1B1B21
  OnyxHairline         = $00302828;  // #282830
  OnyxTextHi           = $00FFFFFF;
  OnyxTextMid          = $00D0C4C4;  // #C4C4D0
  OnyxTextLow          = $009A8C8C;  // #8C8C9A
  OnyxDisabledInk      = $007E6F6F;
  OnyxViolet           = $00FF3467;  // #6734FF
  OnyxViolet2          = $00F65C8B;  // #8B5CF6
  OnyxVioletPressed    = $00DB2155;  // #5521DB
  OnyxVioletDisabled   = $007A2034;  // #34207A
  OnyxSecondaryHover   = $002B2323;  // #23232B
  OnyxSecondaryPressed = $00382D2D;  // #2D2D38
  OnyxSecondaryDisabled = $00181212; // #121218
  OnyxSuccess          = $009CBF1F;  // #1FBF9C
  OnyxDanger           = $002C35E8;  // #E8352C

  BM_CLICK = $00F5;
  EM_SETBKGNDCOLOR = $0443;
  VK_LBUTTON = $01;

type
  TCursorPoint = record
    X, Y: Integer;
  end;

var
  GDeleteSettings: Boolean;
  GSettingsAsked: Boolean;
  GUninstallShutdownFailed: Boolean;
  GProgressPage: TOutputProgressWizardPage;
  LogoImage: TBitmapImage;
  TitleLabel: TNewStaticText;
  SubtitleLabel: TNewStaticText;
  SectionLabel: TNewStaticText;
  FinishStatusLabel: TNewStaticText;
  LocationCard: TBitmapImage;
  FinishCard: TBitmapImage;
  ProgressImage: TBitmapImage;
  OvNext: TBitmapButton;
  OvCancel: TBitmapButton;
  OvBrowse: TBitmapImage;
  OvLaunch: TBitmapButton;
  GBtnTimer: Longword;
  GCurrentPage: Integer;
  GDepTask: String;
  GDepReady: Boolean;
  GFfmpegReady: Boolean;
  GFfmpegExe: String;
  GFfmpegProbe: String;
  GProgressMarquee: Boolean;
  GProgressValue: Integer;
  GProgressMax: Integer;
  GMarqueeOffset: Integer;
  GLastProgressKey: String;
  GOvNextKey: String;
  GOvCancelKey: String;
  GOvBrowseKey: String;
  GOvLaunchKey: String;

procedure DepText(const Task, Detail: String);
begin
  GDepTask := Task;
  Log(Task + ' ' + Detail);
  if GProgressPage <> nil then
    GProgressPage.SetText(Task, Detail);
end;

procedure DepLine(const S: String);
begin
  DepText(S, '');
end;

procedure SetDepProgress(const Position: Integer; const Marquee: Boolean);
begin
  GProgressMarquee := Marquee;
  GProgressValue := Position;
  GProgressMax := 1000;
end;

function OnDepDownloadProgress(const Url, FileName: String; const Progress, ProgressMax: Int64): Boolean;
begin
  if ProgressMax > 0 then
  begin
    SetDepProgress(Integer((Progress * 1000) div ProgressMax), False);
    if GProgressPage <> nil then
      GProgressPage.SetText(GDepTask, FileName + '  ' +
        IntToStr(Integer((Progress * 100) div ProgressMax)) + '%');
  end
  else
    SetDepProgress(0, True);
  Result := True;
end;

function OnDepExtractProgress(const ArchiveName, FileName: String; const Progress, ProgressMax: Int64): Boolean;
begin
  if ProgressMax > 0 then
  begin
    SetDepProgress(Integer((Progress * 1000) div ProgressMax), False);
    if GProgressPage <> nil then
      GProgressPage.SetText(GDepTask, FileName + '  ' +
        IntToStr(Integer((Progress * 100) div ProgressMax)) + '%');
  end
  else
    SetDepProgress(0, True);
  Result := True;
end;

function HashMatches(const FilePath, Expected: String): Boolean;
begin
  Result := FileExists(FilePath) and (CompareText(GetSHA256OfFile(FilePath), Expected) = 0);
end;

function VerifyAuthenticode(const FilePath, SubjectPattern: String): Boolean;
var
  Code: Integer;
  Command: String;
begin
  Command := '-NoProfile -ExecutionPolicy Bypass -Command "$s = Get-AuthenticodeSignature -LiteralPath ''' +
    FilePath + '''; if ($s.Status -ne ''Valid'' -or $s.SignerCertificate.Subject -notmatch ''' +
    SubjectPattern + ''') { exit 1 }"';
  Result := Exec(ExpandConstant('{sys}\WindowsPowerShell\v1.0\powershell.exe'),
    Command, '', SW_HIDE, ewWaitUntilTerminated, Code) and (Code = 0);
end;

function AskRetry(const DisplayName, ErrorText: String): Boolean;
begin
  if WizardSilent then
    Result := False
  else
    Result := MsgBox(FmtMessage(CustomMessage('DepFailed'), [DisplayName, ErrorText]),
      mbError, MB_RETRYCANCEL) = IDRETRY;
end;

function DownloadVerified(const DisplayName, Url, FileName, Sha256: String): Boolean;
begin
  while True do
  begin
    try
      DepLine('Downloading ' + DisplayName + '...');
      SetDepProgress(0, False);
      DownloadTemporaryFile(Url, FileName, Sha256, @OnDepDownloadProgress);
      SetDepProgress(1000, False);
      DepLine('  ' + DisplayName + ' downloaded and verified (SHA-256).');
      Result := True;
      Exit;
    except
      DepLine('  ' + DisplayName + ' download failed: ' + GetExceptionMessage);
      if not AskRetry(DisplayName + ' download', GetExceptionMessage) then
      begin
        Result := False;
        Exit;
      end;
    end;
  end;
end;

function VersionAtLeast(const Found, Minimum: String): Boolean;
var
  FoundMajor, FoundMinor, MinMajor, MinMinor: Integer;
  Rest: String;
  P: Integer;
begin
  Rest := Found;
  P := Pos('.', Rest);
  if P = 0 then begin Result := False; Exit; end;
  FoundMajor := StrToIntDef(Copy(Rest, 1, P - 1), 0);
  Rest := Copy(Rest, P + 1, Length(Rest));
  P := Pos('.', Rest);
  if P > 0 then Rest := Copy(Rest, 1, P - 1);
  FoundMinor := StrToIntDef(Rest, 0);

  Rest := Minimum;
  P := Pos('.', Rest);
  MinMajor := StrToIntDef(Copy(Rest, 1, P - 1), 0);
  Rest := Copy(Rest, P + 1, Length(Rest));
  P := Pos('.', Rest);
  if P > 0 then Rest := Copy(Rest, 1, P - 1);
  MinMinor := StrToIntDef(Rest, 0);

  Result := (FoundMajor > MinMajor) or
    ((FoundMajor = MinMajor) and (FoundMinor >= MinMinor));
end;

function InstalledPawnIoVersion: String;
begin
  Result := '';
  if not RegQueryStringValue(HKLM64, PawnIoUninstall, 'DisplayVersion', Result) then
    RegQueryStringValue(HKLM32, PawnIoUninstall, 'DisplayVersion', Result);
end;

function HasWebView2InDir(const Dir: String): Boolean;
var
  FindRec: TFindRec;
begin
  Result := False;
  if not DirExists(Dir) then Exit;
  if FindFirst(Dir + '\*', FindRec) then
  try
    repeat
      if ((FindRec.Attributes and FILE_ATTRIBUTE_DIRECTORY) <> 0) and
         (FindRec.Name <> '.') and (FindRec.Name <> '..') and
         FileExists(Dir + '\' + FindRec.Name + '\msedgewebview2.exe') then
      begin
        Result := True;
        Exit;
      end;
    until not FindNext(FindRec);
  finally
    FindClose(FindRec);
  end;
end;

function WebView2Missing: Boolean;
var
  V: String;
begin
  Result := True;
  if RegQueryStringValue(HKLM32, 'SOFTWARE\Microsoft\EdgeUpdate\Clients\' + WebView2Client, 'pv', V) and
     (V <> '') and (V <> '0.0.0.0') then
    Result := False
  else if RegQueryStringValue(HKLM64, 'SOFTWARE\Microsoft\EdgeUpdate\Clients\' + WebView2Client, 'pv', V) and
     (V <> '') and (V <> '0.0.0.0') then
    Result := False
  else if RegQueryStringValue(HKCU, 'Software\Microsoft\EdgeUpdate\Clients\' + WebView2Client, 'pv', V) and
     (V <> '') and (V <> '0.0.0.0') then
    Result := False
  else if HasWebView2InDir(ExpandConstant('{commonpf32}\Microsoft\EdgeWebView\Application')) or
          HasWebView2InDir(ExpandConstant('{commonpf64}\Microsoft\EdgeWebView\Application')) or
          HasWebView2InDir(ExpandConstant('{localappdata}\Microsoft\EdgeWebView\Application')) then
    Result := False;
end;

function FfmpegValidAt(const Dir: String; var ExePath, ProbePath: String): Boolean;
begin
  ExePath := Dir + '\ffmpeg.exe';
  ProbePath := Dir + '\ffprobe.exe';
  Result := HashMatches(ExePath, FfmpegExeSha) and
            HashMatches(ProbePath, FfmpegProbeSha);
end;

function FfmpegTargetValid: Boolean;
var
  E, P: String;
begin
  Result := FfmpegValidAt(ExpandConstant('{app}\tools\ffmpeg'), E, P);
end;

{ Looks where FfmpegProvisioner looks: the install folder, the flat tools
  folder, and the per-user data folder. A verified copy is reused instead of
  downloading the 109 MB archive again. }
function FfmpegAvailable: Boolean;
begin
  if FfmpegValidAt(ExpandConstant('{app}\tools\ffmpeg'), GFfmpegExe, GFfmpegProbe) then
    Result := True
  else if FfmpegValidAt(ExpandConstant('{app}\tools'), GFfmpegExe, GFfmpegProbe) then
    Result := True
  else if FfmpegValidAt(ExpandConstant('{localappdata}\ONYX\tools\ffmpeg'), GFfmpegExe, GFfmpegProbe) then
    Result := True
  else
    Result := FfmpegValidAt(ExpandConstant('{localappdata}\ONYX\ffmpeg'), GFfmpegExe, GFfmpegProbe);
  if Result then
    GFfmpegReady := True;
end;

function EnsureFfmpeg: Boolean;
var
  ExtractRoot, SrcExe, SrcProbe, Installed: String;
begin
  if FfmpegAvailable then
  begin
    DepLine('FFmpeg ' + FfmpegVersion + ' is already installed.');
    Result := True;
    Exit;
  end;
  if not DownloadVerified('FFmpeg ' + FfmpegVersion, FfmpegUrl, FfmpegZipName, FfmpegZipSha) then
  begin
    Result := False;
    Exit;
  end;
  ExtractRoot := ExpandConstant('{tmp}\ffmpeg-extract');
  DelTree(ExtractRoot, True, True, True);
  ForceDirectories(ExtractRoot);
  try
    DepLine('Extracting FFmpeg ' + FfmpegVersion + '...');
    ExtractArchive(ExpandConstant('{tmp}\' + FfmpegZipName), ExtractRoot, '', True, @OnDepExtractProgress);
  except
    DepLine('  FFmpeg extraction failed: ' + GetExceptionMessage);
    Result := False;
    Exit;
  end;
  SrcExe := ExtractRoot + '\' + FfmpegBinDir + '\ffmpeg.exe';
  SrcProbe := ExtractRoot + '\' + FfmpegBinDir + '\ffprobe.exe';
  if not HashMatches(SrcExe, FfmpegExeSha) or not HashMatches(SrcProbe, FfmpegProbeSha) then
  begin
    DepLine('  FFmpeg binary SHA-256 mismatch - refusing to install.');
    Result := False;
    Exit;
  end;
  Installed := ExpandConstant('{tmp}\ffmpeg-install');
  DelTree(Installed, True, True, True);
  ForceDirectories(Installed);
  CopyFile(SrcExe, Installed + '\ffmpeg.exe', False);
  CopyFile(SrcProbe, Installed + '\ffprobe.exe', False);
  GFfmpegExe := Installed + '\ffmpeg.exe';
  GFfmpegProbe := Installed + '\ffprobe.exe';
  GFfmpegReady := True;
  SetDepProgress(1000, False);
  DepLine('  FFmpeg ' + FfmpegVersion + ' verified.');
  Result := True;
end;

function EnsurePawnIo: Boolean;
var
  SetupPath, Found: String;
  Code, UnCode: Integer;
begin
  Found := InstalledPawnIoVersion;
  if (Found <> '') and VersionAtLeast(Found, PawnIoVersion) and RegKeyExists(HKLM64, PawnIoService) then
  begin
    DepLine('PawnIO ' + Found + ' is already installed.');
    Result := True;
    Exit;
  end;
  if not DownloadVerified('PawnIO ' + PawnIoVersion, PawnIoUrl, PawnIoFileName, PawnIoSha) then
  begin
    Result := False;
    Exit;
  end;
  SetupPath := ExpandConstant('{tmp}\' + PawnIoFileName);
  if not VerifyAuthenticode(SetupPath, 'namazso') then
  begin
    DepLine('  PawnIO setup Authenticode signature is not valid for namazso - refusing to install.');
    Result := False;
    Exit;
  end;
  while True do
  begin
    DepLine('Installing PawnIO ' + PawnIoVersion + '...');
    SetDepProgress(0, True);
    if not Exec(SetupPath, '-install -silent', '', SW_HIDE, ewWaitUntilTerminated, Code) then
      Code := -1;
    if Code = 183 then
    begin
      DepLine('  PawnIO is already present; reinstalling...');
      Exec(SetupPath, '-uninstall -silent', '', SW_HIDE, ewWaitUntilTerminated, UnCode);
      if not Exec(SetupPath, '-install -silent', '', SW_HIDE, ewWaitUntilTerminated, Code) then
        Code := -1;
    end;
    SetDepProgress(1000, False);
    if (Code = 0) or (Code = 3010) then
    begin
      DepLine('  PawnIO installed (exit ' + IntToStr(Code) + ').');
      Result := True;
      Exit;
    end;
    DepLine('  PawnIO installation failed (exit ' + IntToStr(Code) + ').');
    if not AskRetry('PawnIO installation', 'exit code ' + IntToStr(Code)) then
    begin
      Result := False;
      Exit;
    end;
  end;
end;

function HasWindowsDesktop8InDir(const Dir: String): Boolean;
var
  FindRec: TFindRec;
begin
  Result := False;
  if not DirExists(Dir) then Exit;
  if FindFirst(Dir + '\8.*', FindRec) then
  try
    repeat
      if ((FindRec.Attributes and FILE_ATTRIBUTE_DIRECTORY) <> 0) and
         FileExists(Dir + '\' + FindRec.Name + '\System.Windows.Forms.dll') then
      begin
        Result := True;
        Exit;
      end;
    until not FindNext(FindRec);
  finally
    FindClose(FindRec);
  end;
end;

function RegHasWindowsDesktop8(const RootKey: Integer): Boolean;
var
  Names: TArrayOfString;
  I: Integer;
begin
  Result := False;
  if RegGetSubkeyNames(RootKey,
      'SOFTWARE\dotnet\Setup\InstalledVersions\x64\sharedfx\Microsoft.WindowsDesktop.App', Names) then
    for I := 0 to GetArrayLength(Names) - 1 do
      if Copy(Names[I], 1, 2) = '8.' then
      begin
        Result := True;
        Exit;
      end;
end;

function Dotnet8Missing: Boolean;
var
  DotnetRoot: String;
begin
  { The framework-dependent uninstaller is x64, so only a 64-bit
    Microsoft.WindowsDesktop.App 8.x runtime satisfies it. Check the real
    runtime folders first (the authoritative location), then the registry
    both registry views (the 64-bit runtime is registered under
    WOW6432Node on many systems), and finally DOTNET_ROOT. }
  Result := not (
    HasWindowsDesktop8InDir(ExpandConstant('{commonpf64}\dotnet\shared\Microsoft.WindowsDesktop.App')) or
    RegHasWindowsDesktop8(HKLM64) or
    RegHasWindowsDesktop8(HKLM32) or
    RegHasWindowsDesktop8(HKCU)
  );
  DotnetRoot := ExpandConstant('{%DOTNET_ROOT|}');
  if (DotnetRoot <> '') and
     HasWindowsDesktop8InDir(DotnetRoot + '\shared\Microsoft.WindowsDesktop.App') then
    Result := False;
end;

function EnsureDotnet: Boolean;
var
  Path: String;
  Code: Integer;
begin
  if not Dotnet8Missing then
  begin
    DepLine('.NET 8 Desktop Runtime is already installed.');
    Result := True;
    Exit;
  end;
  if not DownloadVerified('.NET 8 Desktop Runtime', DotnetUrl, DotnetFileName, DotnetSha) then
  begin
    Result := False;
    Exit;
  end;
  Path := ExpandConstant('{tmp}\' + DotnetFileName);
  if not VerifyAuthenticode(Path, 'Microsoft') then
  begin
    DepLine('  .NET runtime Authenticode signature is not valid for Microsoft - refusing to install.');
    Result := False;
    Exit;
  end;
  while True do
  begin
    DepLine('Installing .NET 8 Desktop Runtime...');
    SetDepProgress(0, True);
    if not Exec(Path, '/install /quiet /norestart', '', SW_HIDE, ewWaitUntilTerminated, Code) then
      Code := -1;
    SetDepProgress(1000, False);
    if (Code = 0) or (Code = 3010) or (Code = 1638) then
    begin
      if not Dotnet8Missing then
      begin
        DepLine('  .NET 8 Desktop Runtime installed (exit ' + IntToStr(Code) + ').');
        Result := True;
        Exit;
      end;
      DepLine('  .NET installer exited ' + IntToStr(Code) + ' but the x64 .NET 8 Desktop Runtime is still not detected.');
      if Code = 3010 then
        DepLine('  Windows reported a pending restart; restart and run ONYX setup again.');
    end
    else
      DepLine('  .NET runtime installation failed (exit ' + IntToStr(Code) + ').');
    if not AskRetry('.NET runtime installation', 'exit code ' + IntToStr(Code)) then
    begin
      Result := False;
      Exit;
    end;
  end;
end;

function EnsureWebView2: Boolean;
var
  Path: String;
  Code: Integer;
begin
  if not WebView2Missing then
  begin
    DepLine('Microsoft Edge WebView2 Runtime is already installed.');
    Result := True;
    Exit;
  end;
  { Microsoft's evergreen bootstrapper has no stable hash (it always serves the
    current runtime), so it is authenticated by its Microsoft Authenticode
    signature instead. }
  if not DownloadVerified('Microsoft Edge WebView2 Runtime', WebView2Url, WebView2FileName, '') then
  begin
    Result := False;
    Exit;
  end;
  Path := ExpandConstant('{tmp}\' + WebView2FileName);
  if not VerifyAuthenticode(Path, 'Microsoft') then
  begin
    DepLine('  WebView2 bootstrapper Authenticode signature is not valid for Microsoft - refusing to install.');
    Result := False;
    Exit;
  end;
  while True do
  begin
    DepLine('Installing Microsoft Edge WebView2 Runtime...');
    SetDepProgress(0, True);
    if not Exec(Path, '/silent /install', '', SW_HIDE, ewWaitUntilTerminated, Code) then
      Code := -1;
    SetDepProgress(1000, False);
    if (Code = 0) or (Code = 3010) then
    begin
      DepLine('  WebView2 Runtime installed (exit ' + IntToStr(Code) + ').');
      Result := True;
      Exit;
    end;
    DepLine('  WebView2 installation failed (exit ' + IntToStr(Code) + ').');
    if not AskRetry('WebView2 installation', 'exit code ' + IntToStr(Code)) then
    begin
      Result := False;
      Exit;
    end;
  end;
end;

function ProvisionDependencies: Boolean;
begin
  SetDepProgress(0, False);
  DepLine(CustomMessage('DepPreparing'));
  if not EnsureFfmpeg then begin Result := False; Exit; end;
  if not EnsurePawnIo then begin Result := False; Exit; end;
  if not EnsureDotnet then begin Result := False; Exit; end;
  if not EnsureWebView2 then begin Result := False; Exit; end;
  SetDepProgress(1000, False);
  DepLine(CustomMessage('DepDone'));
  Result := True;
end;

procedure InstallFfmpeg;
var
  D: String;
begin
  if FfmpegTargetValid then Exit;
  if not GFfmpegReady then
  begin
    // The user can change {app} after the dependency page: re-provision for
    // the final target instead of installing without FFmpeg.
    if not EnsureFfmpeg then
      RaiseException('FFmpeg could not be provisioned for ' + ExpandConstant('{app}') + '.');
  end;
  D := ExpandConstant('{app}\tools\ffmpeg');
  ForceDirectories(D);
  if not CopyFile(GFfmpegExe, D + '\ffmpeg.exe', False) or
     not CopyFile(GFfmpegProbe, D + '\ffprobe.exe', False) then
    RaiseException('FFmpeg could not be copied into ' + D + '.');
  if not FfmpegTargetValid then
    RaiseException('FFmpeg verification failed after installation into ' + D + '.');
  DepLine('FFmpeg installed to ' + D + '.');
end;

function KeepSettingsFile: String;
begin
  Result := ExpandConstant('{commonappdata}\ONYX\keep-settings.json');
end;

function ShouldWipeSettings: Boolean;
var
  Txt: AnsiString;
  S: String;
begin
  Result := False;
  if LoadStringFromFile(KeepSettingsFile, Txt) then
    Result := Pos('false', Lowercase(string(Txt))) > 0;
end;

function AddFontResourceExW(Name: String; fl: Cardinal; pvres: Longword): Integer;
  external 'AddFontResourceExW@gdi32.dll stdcall';
function RemoveFontResourceExW(Name: String; fl: Cardinal; pvres: Longword): Boolean;
  external 'RemoveFontResourceExW@gdi32.dll stdcall';
function SendMessageTimeoutW(hWnd: LongWord; Msg: LongWord; wParam: LongWord;
  lParam: LongWord; fuFlags: LongWord; uTimeout: LongWord;
  var lpdwResult: LongWord): LongWord;
  external 'SendMessageTimeoutW@user32.dll stdcall';
function SetTimer(hWnd, nIDEvent, uElapse, lpTimerFunc: Longword): Longword;
  external 'SetTimer@user32.dll stdcall';
function KillTimer(hWnd, nIDEvent: Longword): Bool;
  external 'KillTimer@user32.dll stdcall';
function GetCursorPos(var Point: TCursorPoint): Bool;
  external 'GetCursorPos@user32.dll stdcall';
function GetWindowRect(hWnd: HWND; var R: TRect): Bool;
  external 'GetWindowRect@user32.dll stdcall';
function GetAsyncKeyState(vKey: Integer): Smallint;
  external 'GetAsyncKeyState@user32.dll stdcall';
function SendMessageW(hWnd: HWND; Msg, wParam, lParam: Longint): Longint;
  external 'SendMessageW@user32.dll stdcall';
function ClientToScreen(hWnd: HWND; var Point: TCursorPoint): Bool;
  external 'ClientToScreen@user32.dll stdcall';
function ScreenToClient(hWnd: HWND; var Point: TCursorPoint): Bool;
  external 'ScreenToClient@user32.dll stdcall';
function IsWindowVisible(hWnd: HWND): Bool;
  external 'IsWindowVisible@user32.dll stdcall';

function TryRegisterFontFile(const Path: String): Boolean;
var
  Res: LongWord;
begin
  Result := False;
  if not FileExists(Path) then Exit;
  try
    if AddFontResourceExW(Path, FR_NOT_PERMANENT, 0) > 0 then
    begin
      Result := True;
      Log('Installer font registered: ' + Path);
    end;
  except
    Log('Font registration failed: ' + Path);
  end;
end;

procedure BroadcastFontChange;
var
  Res: LongWord;
begin
  try
    SendMessageTimeoutW(HWND_BROADCAST, WM_FONTCHANGE, 0, 0, SMTO_ABORTIFHUNG, 1000, Res);
  except
  end;
end;

procedure UnregisterFontFile(const Path: String);
begin
  try
    if FileExists(Path) then RemoveFontResourceExW(Path, FR_NOT_PERMANENT, 0);
  except
  end;
end;

procedure RegisterOnyxFontsSetup;
begin
  // setup context: fonts ship inside the installer payload
  try
    ExtractTemporaryFile('Vazirmatn-Regular.ttf');
    ExtractTemporaryFile('Vazirmatn-Bold.ttf');
    TryRegisterFontFile(ExpandConstant('{tmp}\Vazirmatn-Regular.ttf'));
    TryRegisterFontFile(ExpandConstant('{tmp}\Vazirmatn-Bold.ttf'));
    BroadcastFontChange;
  except
    // never let a font hiccup abort the install
    Log('Installer font setup skipped');
  end;
end;

procedure RegisterOnyxFontsUninstall;
var
  D: String;
begin
  // uninstall context: use the copy installed under {app}
  try
    D := ExpandConstant('{app}\tools\installer-fonts');
    TryRegisterFontFile(D + '\Vazirmatn-Regular.ttf');
    TryRegisterFontFile(D + '\Vazirmatn-Bold.ttf');
    BroadcastFontChange;
  except
    Log('Uninstaller font setup skipped');
  end;
end;

procedure BuildLogo;
var
  LogoPath: String;
begin
  LogoImage := TBitmapImage.Create(WizardForm);
  LogoImage.Parent := WizardForm;
  LogoImage.AutoSize := False;
  LogoImage.Stretch := True;
  LogoImage.Center := True;
  LogoImage.BackColor := clNone;
  ExtractTemporaryFile('onyx-logo.png');
  LogoPath := ExpandConstant('{tmp}\onyx-logo.png');
  LogoImage.PngImage.LoadFromFile(LogoPath);
  LogoImage.SetBounds(0, 0, ScaleX(LogoSize), ScaleY(LogoSize));

  TitleLabel := TNewStaticText.Create(WizardForm);
  TitleLabel.Parent := WizardForm;
  TitleLabel.AutoSize := False;
  TitleLabel.Alignment := taCenter;
  SubtitleLabel := TNewStaticText.Create(WizardForm);
  SubtitleLabel.Parent := WizardForm;
  SubtitleLabel.AutoSize := False;
  SubtitleLabel.Alignment := taCenter;
end;

// The wizard pages live inside notebooks, so a form coordinate must be
// converted through the notebook and page offsets before it is assigned.
function PageX(APage: TNewNotebookPage; AFormX: Integer): Integer;
begin
  Result := AFormX - APage.Notebook.Left - APage.Left;
end;

function PageY(APage: TNewNotebookPage; AFormY: Integer): Integer;
begin
  Result := AFormY - APage.Notebook.Top - APage.Top;
end;

procedure PlaceLogo;
begin
  if LogoImage = nil then Exit;
  LogoImage.Width := ScaleX(LogoSize);
  LogoImage.Height := ScaleY(LogoSize);
  LogoImage.Left := (WizardForm.ClientWidth - LogoImage.Width) div 2;
  LogoImage.Top := ScaleY(12);
  LogoImage.BringToFront;
  LogoImage.Visible := True;
end;

function StripAmp(const AText: String): String;
var
  I: Integer;
begin
  Result := '';
  for I := 1 to Length(AText) do
    if AText[I] <> '&' then
      Result := Result + AText[I];
end;

function OnyxRoundRectBitmap(W, H: Integer; AFill, ABorder: TColor; ARadius: Integer): TBitmap;
var
  Bmp: TBitmap;
  R: TRect;
begin
  Bmp := TBitmap.Create;
  Bmp.Width := W;
  Bmp.Height := H;
  Bmp.Canvas.Brush.Style := bsSolid;
  Bmp.Canvas.Brush.Color := OnyxBase;
  Bmp.Canvas.Pen.Color := OnyxBase;
  R.Left := 0;
  R.Top := 0;
  R.Right := W;
  R.Bottom := H;
  Bmp.Canvas.FillRect(R);
  Bmp.Canvas.Brush.Color := AFill;
  Bmp.Canvas.Pen.Color := ABorder;
  Bmp.Canvas.RoundRect(1, 1, W - 1, H - 1, ARadius * 2, ARadius * 2);
  Result := Bmp;
end;

function OnyxCheckRowBitmap(W, H: Integer; const ACaption: String; AChecked: Boolean): TBitmap;
var
  Bmp: TBitmap;
  BoxX, BoxY, BoxSize: Integer;
begin
  Bmp := OnyxRoundRectBitmap(W, H, OnyxSurface, OnyxHairline, 10);
  BoxSize := 18;
  BoxX := 11;
  BoxY := (H - BoxSize) div 2;
  if AChecked then
  begin
    Bmp.Canvas.Brush.Style := bsSolid;
    Bmp.Canvas.Brush.Color := OnyxViolet;
    Bmp.Canvas.Pen.Color := OnyxViolet;
    Bmp.Canvas.RoundRect(BoxX, BoxY, BoxX + BoxSize, BoxY + BoxSize, 8, 8);
    Bmp.Canvas.Pen.Color := clWhite;
    Bmp.Canvas.Pen.Width := 2;
    Bmp.Canvas.MoveTo(BoxX + 4, BoxY + 9);
    Bmp.Canvas.LineTo(BoxX + 8, BoxY + 13);
    Bmp.Canvas.LineTo(BoxX + 14, BoxY + 5);
  end
  else
  begin
    Bmp.Canvas.Brush.Style := bsSolid;
    Bmp.Canvas.Brush.Color := OnyxElevated;
    Bmp.Canvas.Pen.Color := OnyxTextLow;
    Bmp.Canvas.RoundRect(BoxX, BoxY, BoxX + BoxSize, BoxY + BoxSize, 8, 8);
  end;
  Bmp.Canvas.Brush.Style := bsClear;
  Bmp.Canvas.Font.Name := 'Vazirmatn';
  Bmp.Canvas.Font.Size := 10;
  Bmp.Canvas.Font.Style := [];
  Bmp.Canvas.Font.Color := OnyxTextHi;
  Bmp.Canvas.TextOut(34, (H - Bmp.Canvas.TextHeight(ACaption)) div 2, ACaption);
  Result := Bmp;
end;

function OnyxButtonBitmap(W, H: Integer; const ACaption: String;
  APrimary: Boolean; AState: Integer; ABack: TColor): TBitmap;
var
  Bmp: TBitmap;
  Bg, Border, Ink: TColor;
  R: TRect;
  Tw, Th: Integer;
begin
  if APrimary then
  begin
    case AState of
      1: begin Bg := OnyxViolet2; Border := OnyxViolet2; Ink := OnyxTextHi; end;
      2: begin Bg := OnyxVioletPressed; Border := OnyxVioletPressed; Ink := OnyxTextHi; end;
      3: begin Bg := OnyxVioletDisabled; Border := OnyxVioletDisabled; Ink := OnyxTextMid; end;
      else begin Bg := OnyxViolet; Border := OnyxViolet; Ink := OnyxTextHi; end;
    end;
  end
  else
  begin
    case AState of
      1: begin Bg := OnyxSecondaryHover; Border := OnyxViolet2; Ink := OnyxTextHi; end;
      2: begin Bg := OnyxSecondaryPressed; Border := OnyxViolet2; Ink := OnyxTextHi; end;
      3: begin Bg := OnyxSecondaryDisabled; Border := OnyxHairline; Ink := OnyxDisabledInk; end;
      else begin Bg := OnyxElevated; Border := OnyxHairline; Ink := OnyxTextMid; end;
    end;
  end;
  Bmp := TBitmap.Create;
  Bmp.Width := W;
  Bmp.Height := H;
  Bmp.Canvas.Brush.Style := bsSolid;
  Bmp.Canvas.Brush.Color := ABack;
  Bmp.Canvas.Pen.Color := ABack;
  R.Left := 0;
  R.Top := 0;
  R.Right := W;
  R.Bottom := H;
  Bmp.Canvas.FillRect(R);
  Bmp.Canvas.Brush.Color := Bg;
  Bmp.Canvas.Pen.Color := Border;
  Bmp.Canvas.RoundRect(1, 1, W - 1, H - 1, 16, 16);
  Bmp.Canvas.Brush.Style := bsClear;
  Bmp.Canvas.Font.Name := 'Vazirmatn';
  Bmp.Canvas.Font.Size := 10;
  if APrimary then
    Bmp.Canvas.Font.Style := [fsBold]
  else
    Bmp.Canvas.Font.Style := [];
  Bmp.Canvas.Font.Color := Ink;
  Tw := Bmp.Canvas.TextWidth(ACaption);
  Th := Bmp.Canvas.TextHeight(ACaption);
  Bmp.Canvas.TextOut((W - Tw) div 2, (H - Th) div 2, ACaption);
  Result := Bmp;
end;

function OnyxOverlayLeft(ANative: TNewButton): Integer;
var
  Pt: TCursorPoint;
begin
  Pt.X := 0;
  Pt.Y := 0;
  ClientToScreen(ANative.Handle, Pt);
  ScreenToClient(WizardForm.Handle, Pt);
  Result := Pt.X;
end;

function OnyxOverlayTop(ANative: TNewButton): Integer;
var
  Pt: TCursorPoint;
begin
  Pt.X := 0;
  Pt.Y := 0;
  ClientToScreen(ANative.Handle, Pt);
  ScreenToClient(WizardForm.Handle, Pt);
  Result := Pt.Y;
end;

function OnyxOverlayState(AOverlay: TBitmapButton): Integer;
var
  Pt: TCursorPoint;
  R: TRect;
begin
  if not AOverlay.Enabled then
  begin
    Result := 3;
    Exit;
  end;
  Result := 0;
  if GetCursorPos(Pt) and GetWindowRect(AOverlay.Handle, R) then
    if (Pt.X >= R.Left) and (Pt.X < R.Right) and (Pt.Y >= R.Top) and (Pt.Y < R.Bottom) then
      if GetAsyncKeyState(VK_LBUTTON) < 0 then
        Result := 2
      else
        Result := 1;
end;

procedure SyncOnyxButton(var AOverlay: TBitmapButton; ANative: TNewButton;
  APrimary: Boolean; ABack: TColor; var ALastKey: String);
var
  Key, Caption: String;
  State: Integer;
begin
  if AOverlay = nil then Exit;
  if not IsWindowVisible(ANative.Handle) then
  begin
    if AOverlay.Visible then AOverlay.Visible := False;
    ALastKey := '';
    Exit;
  end;
  AOverlay.Left := OnyxOverlayLeft(ANative) - 2;
  AOverlay.Top := OnyxOverlayTop(ANative) - 2;
  AOverlay.Width := ANative.Width + 4;
  AOverlay.Height := ANative.Height + 4;
  AOverlay.Enabled := ANative.Enabled;
  AOverlay.BackColor := ABack;
  AOverlay.Cursor := crHandPoint;
  State := OnyxOverlayState(AOverlay);
  Caption := StripAmp(ANative.Caption);
  Key := IntToStr(ANative.Width) + 'x' + IntToStr(ANative.Height) + '|' +
    IntToStr(State) + '|' + Caption;
  if Key <> ALastKey then
  begin
    AOverlay.Bitmap := OnyxButtonBitmap(ANative.Width, ANative.Height,
      Caption, APrimary, State, ABack);
    AOverlay.Caption := Caption;
    ALastKey := Key;
  end;
  if not AOverlay.Visible then AOverlay.Visible := True;
  AOverlay.BringToFront;
end;

procedure OnyxClickNext(Sender: TObject);
begin
  if WizardForm.NextButton.Enabled then
    SendMessageW(WizardForm.NextButton.Handle, BM_CLICK, 0, 0);
end;

procedure OnyxClickCancel(Sender: TObject);
begin
  if WizardForm.CancelButton.Enabled then
    SendMessageW(WizardForm.CancelButton.Handle, BM_CLICK, 0, 0);
end;

procedure OnyxClickBrowse(Sender: TObject);
begin
  if WizardForm.DirBrowseButton.Enabled then
    SendMessageW(WizardForm.DirBrowseButton.Handle, BM_CLICK, 0, 0);
end;

procedure SyncOnyxBrowseButton;
var
  Key, Caption: String;
  State: Integer;
  Pt: TCursorPoint;
  R: TRect;
begin
  if OvBrowse = nil then Exit;
  if GCurrentPage <> wpSelectDir then
  begin
    if OvBrowse.Visible then OvBrowse.Visible := False;
    GOvBrowseKey := '';
    Exit;
  end;
  OvBrowse.Left := WizardForm.DirBrowseButton.Left;
  OvBrowse.Top := WizardForm.DirBrowseButton.Top;
  OvBrowse.Width := WizardForm.DirBrowseButton.Width;
  OvBrowse.Height := WizardForm.DirBrowseButton.Height;
  State := 0;
  if not WizardForm.DirBrowseButton.Enabled then
    State := 3
  else if GetCursorPos(Pt) and GetWindowRect(WizardForm.DirBrowseButton.Handle, R) then
    if (Pt.X >= R.Left) and (Pt.X < R.Right) and (Pt.Y >= R.Top) and (Pt.Y < R.Bottom) then
      if GetAsyncKeyState(VK_LBUTTON) < 0 then
        State := 2
      else
        State := 1;
  Caption := StripAmp(WizardForm.DirBrowseButton.Caption);
  Key := IntToStr(OvBrowse.Width) + 'x' + IntToStr(OvBrowse.Height) + '|' +
    IntToStr(State) + '|' + Caption;
  if Key <> GOvBrowseKey then
  begin
    OvBrowse.Bitmap := OnyxButtonBitmap(OvBrowse.Width, OvBrowse.Height,
      Caption, False, State, OnyxField);
    GOvBrowseKey := Key;
  end;
  if not OvBrowse.Visible then OvBrowse.Visible := True;
  OvBrowse.BringToFront;
end;

procedure OnyxClickLaunch(Sender: TObject);
begin
  if (WizardForm.RunList <> nil) and (WizardForm.RunList.Items.Count > 0) then
    WizardForm.RunList.Checked[0] := not WizardForm.RunList.Checked[0];
end;

procedure SyncOnyxLaunch;
var
  Caption, Key: String;
  Checked: Boolean;
begin
  if (OvLaunch = nil) or (WizardForm.RunList = nil) then Exit;
  if (GCurrentPage <> wpFinished) or (not WizardForm.RunList.Visible) or
     (WizardForm.RunList.Items.Count = 0) then
  begin
    if OvLaunch.Visible then OvLaunch.Visible := False;
    GOvLaunchKey := '';
    Exit;
  end;
  Checked := WizardForm.RunList.Checked[0];
  Caption := StripAmp(WizardForm.RunList.ItemCaption[0]);
  Key := Caption + '|' + IntToStr(Ord(Checked));
  if Key <> GOvLaunchKey then
  begin
    OvLaunch.Bitmap := OnyxCheckRowBitmap(OvLaunch.Width - 4, OvLaunch.Height - 4,
      Caption, Checked);
    OvLaunch.Caption := Caption;
    GOvLaunchKey := Key;
  end;
  if not OvLaunch.Visible then OvLaunch.Visible := True;
  OvLaunch.BringToFront;
end;

procedure DrawOnyxProgress;
var
  Bmp: TBitmap;
  W, H, Seg, X1, X2, FillW: Integer;
  R: TRect;
begin
  if (ProgressImage = nil) or (not ProgressImage.Visible) then Exit;
  W := ProgressImage.Width;
  H := ProgressImage.Height;
  Bmp := TBitmap.Create;
  Bmp.Width := W;
  Bmp.Height := H;
  Bmp.Canvas.Brush.Color := OnyxElevated;
  Bmp.Canvas.Pen.Color := OnyxElevated;
  R.Left := 0;
  R.Top := 0;
  R.Right := W;
  R.Bottom := H;
  Bmp.Canvas.FillRect(R);
  if GProgressMarquee then
  begin
    Seg := W div 4;
    if Seg < 60 then Seg := 60;
    X1 := GMarqueeOffset - Seg;
    X2 := GMarqueeOffset;
    if X1 < 0 then X1 := 0;
    if X2 > W then X2 := W;
    if X2 > X1 then
    begin
      Bmp.Canvas.Brush.Color := OnyxViolet;
      R.Left := X1;
      R.Right := X2;
      Bmp.Canvas.FillRect(R);
    end;
  end
  else
  begin
    FillW := 0;
    if GProgressMax > 0 then FillW := (W * GProgressValue) div GProgressMax;
    if FillW < 0 then FillW := 0;
    if FillW > W then FillW := W;
    if FillW > 0 then
    begin
      Bmp.Canvas.Brush.Color := OnyxViolet;
      R.Left := 0;
      R.Right := FillW;
      Bmp.Canvas.FillRect(R);
    end;
  end;
  ProgressImage.Bitmap := Bmp;
end;

procedure OnyxButtonTimer(Arg1, Arg2, Arg3, Arg4: Longword);
var
  Key: String;
begin
  if WizardForm = nil then Exit;
  SyncOnyxButton(OvNext, WizardForm.NextButton, True, OnyxBase, GOvNextKey);
  SyncOnyxButton(OvCancel, WizardForm.CancelButton, False, OnyxBase, GOvCancelKey);
  SyncOnyxBrowseButton;
  SyncOnyxLaunch;
  if (ProgressImage = nil) or (not ProgressImage.Visible) then Exit;
  if GCurrentPage = wpInstalling then
  begin
    GProgressMarquee := False;
    GProgressValue := WizardForm.ProgressGauge.Position;
    GProgressMax := WizardForm.ProgressGauge.Max;
    if GProgressMax <= 0 then GProgressMax := 100;
    Key := IntToStr(GProgressValue) + '|' + IntToStr(GProgressMax);
  end
  else if (GProgressPage <> nil) and (GCurrentPage = GProgressPage.ID) then
  begin
    if GProgressMarquee then
      GMarqueeOffset := (GMarqueeOffset + 9) mod (ProgressImage.Width + 120);
    Key := IntToStr(GProgressValue) + '|' + IntToStr(GProgressMax) + '|' +
      IntToStr(GMarqueeOffset) + '|' + IntToStr(Ord(GProgressMarquee));
  end
  else
    Exit;
  if Key <> GLastProgressKey then
  begin
    GLastProgressKey := Key;
    DrawOnyxProgress;
  end;
end;

procedure CreateOnyxButtonOverlays;
begin
  OvNext := TBitmapButton.Create(WizardForm);
  OvNext.Parent := WizardForm;
  OvNext.AutoSize := False;
  OvNext.Stretch := False;
  OvNext.Center := True;
  OvNext.TabStop := False;
  OvNext.BackColor := OnyxBase;
  OvNext.OnClick := @OnyxClickNext;

  OvCancel := TBitmapButton.Create(WizardForm);
  OvCancel.Parent := WizardForm;
  OvCancel.AutoSize := False;
  OvCancel.Stretch := False;
  OvCancel.Center := True;
  OvCancel.TabStop := False;
  OvCancel.BackColor := OnyxBase;
  OvCancel.OnClick := @OnyxClickCancel;

  OvBrowse := TBitmapImage.Create(WizardForm.SelectDirPage);
  OvBrowse.Parent := WizardForm.SelectDirPage;
  OvBrowse.AutoSize := False;
  OvBrowse.Stretch := False;
  OvBrowse.Center := True;
  OvBrowse.Visible := False;
  OvBrowse.OnClick := @OnyxClickBrowse;

  OvLaunch := TBitmapButton.Create(WizardForm.FinishedPage);
  OvLaunch.Parent := WizardForm.FinishedPage;
  OvLaunch.AutoSize := False;
  OvLaunch.Stretch := False;
  OvLaunch.Center := True;
  OvLaunch.TabStop := False;
  OvLaunch.BackColor := OnyxBase;
  OvLaunch.OnClick := @OnyxClickLaunch;

  GBtnTimer := SetTimer(0, 0, 40, CreateCallback(@OnyxButtonTimer));
end;

procedure StyleCenter(ALabel: TNewStaticText; const ACaption: String; ATop, ASize: Integer; AColor: TColor);
begin
  ALabel.Caption := ACaption;
  ALabel.Left := 0;
  ALabel.Top := ATop;
  ALabel.Width := WizardForm.ClientWidth;
  if ASize >= 14 then
    ALabel.Height := ScaleY(30)
  else
    ALabel.Height := ScaleY(20);
  ALabel.AutoSize := False;
  ALabel.WordWrap := False;
  ALabel.Alignment := taCenter;
  ALabel.Font.Name := 'Vazirmatn';
  ALabel.Font.Size := ASize;
  if ASize >= 14 then
    ALabel.Font.Style := [fsBold]
  else
    ALabel.Font.Style := [];
  ALabel.Font.Color := AColor;
end;

procedure StyleText(ALabel: TNewStaticText; ATop, ASize: Integer; AColor: TColor; AWrap: Boolean);
begin
  ALabel.Left := ScaleX(56);
  ALabel.Top := ATop;
  ALabel.Width := WizardForm.ClientWidth - ScaleX(112);
  ALabel.AutoSize := not AWrap;
  ALabel.WordWrap := AWrap;
  ALabel.Font.Name := 'Vazirmatn';
  ALabel.Font.Size := ASize;
  ALabel.Font.Color := AColor;
end;

procedure StylePrimary(AButton: TNewButton);
begin
  AButton.Font.Name := 'Vazirmatn';
  AButton.Font.Size := 10;
  AButton.Font.Style := [fsBold];
  AButton.Font.Color := AccentViolet;
end;

procedure LayoutSelectDir;
var
  Page: TNewNotebookPage;
begin
  Page := WizardForm.SelectDirPage;
  StyleCenter(TitleLabel, CustomMessage('InstallTitle'), ScaleY(132), 17, OnyxTextHi);
  StyleCenter(SubtitleLabel, CustomMessage('InstallSubtitle'), ScaleY(162), 10, OnyxTextMid);
  SectionLabel.Visible := True;
  FinishStatusLabel.Visible := False;
  ProgressImage.Visible := False;

  if LocationCard <> nil then
  begin
    LocationCard.Left := PageX(Page, ScaleX(56));
    LocationCard.Top := PageY(Page, ScaleY(220));
    LocationCard.Width := ScaleX(448);
    LocationCard.Height := ScaleY(44);
    LocationCard.Bitmap := OnyxRoundRectBitmap(LocationCard.Width, LocationCard.Height, OnyxField, OnyxHairline, 10);
  end;

  WizardForm.SelectDirLabel.Visible := False;
  WizardForm.SelectDirBrowseLabel.Visible := False;
  WizardForm.SelectDirBitmapImage.Visible := False;

  WizardForm.DirEdit.Left := PageX(Page, ScaleX(68));
  WizardForm.DirEdit.Top := PageY(Page, ScaleY(231));
  WizardForm.DirEdit.Width := ScaleX(336);
  WizardForm.DirEdit.Height := ScaleY(22);
  WizardForm.DirEdit.AutoSize := False;
  WizardForm.DirEdit.BorderStyle := bsNone;
  WizardForm.DirEdit.Font.Name := 'Vazirmatn';
  WizardForm.DirEdit.Font.Size := 10;
  WizardForm.DirEdit.Color := OnyxField;
  WizardForm.DirEdit.Font.Color := OnyxTextHi;
  WizardForm.DirEdit.BringToFront;
  SendMessageW(WizardForm.DirEdit.Handle, EM_SETBKGNDCOLOR, 0, OnyxField);

  WizardForm.DirBrowseButton.Left := PageX(Page, ScaleX(412));
  WizardForm.DirBrowseButton.Top := PageY(Page, ScaleY(226));
  WizardForm.DirBrowseButton.Width := ScaleX(84);
  WizardForm.DirBrowseButton.Height := ScaleY(32);
  WizardForm.DirBrowseButton.Caption := 'Browse';
  WizardForm.DirBrowseButton.Font.Name := 'Vazirmatn';
  WizardForm.DirBrowseButton.BringToFront;
  WizardForm.DirBrowseButton.Visible := False;

  WizardForm.DiskSpaceLabel.Left := PageX(Page, ScaleX(56));
  WizardForm.DiskSpaceLabel.Top := PageY(Page, ScaleY(272));
  WizardForm.DiskSpaceLabel.Width := ScaleX(448);
  WizardForm.DiskSpaceLabel.Font.Name := 'Vazirmatn';
  WizardForm.DiskSpaceLabel.Font.Size := 8;
  WizardForm.DiskSpaceLabel.Font.Color := OnyxTextLow;
  WizardForm.DiskSpaceLabel.BringToFront;

  WizardForm.NextButton.Caption := CustomMessage('InstallButton');
  WizardForm.NextButton.Width := ScaleX(110);
  WizardForm.NextButton.Height := ScaleY(32);
  WizardForm.CancelButton.Width := ScaleX(110);
  WizardForm.CancelButton.Height := ScaleY(32);
  WizardForm.CancelButton.Left := WizardForm.ClientWidth - ScaleX(56) - WizardForm.CancelButton.Width;
  WizardForm.CancelButton.Top := WizardForm.ClientHeight - ScaleY(52);
  WizardForm.NextButton.Left := WizardForm.CancelButton.Left - WizardForm.NextButton.Width - ScaleX(8);
  WizardForm.NextButton.Top := WizardForm.CancelButton.Top;
  WizardForm.NextButton.Enabled := True;
  WizardForm.CancelButton.Visible := True;
  StylePrimary(WizardForm.NextButton);
  WizardForm.CancelButton.Font.Name := 'Vazirmatn';
  // keep the path readable from its start instead of scrolled to the caret
  WizardForm.ActiveControl := WizardForm.NextButton;
end;

procedure LayoutInstalling;
var
  Page: TNewNotebookPage;
begin
  Page := WizardForm.InstallingPage;
  StyleCenter(TitleLabel, CustomMessage('InstallingTitle'), ScaleY(132), 17, OnyxTextHi);
  StyleCenter(SubtitleLabel, CustomMessage('InstallingSubtitle'), ScaleY(162), 10, OnyxTextMid);
  SectionLabel.Visible := False;
  FinishStatusLabel.Visible := False;

  WizardForm.StatusLabel.Left := 0;
  WizardForm.StatusLabel.Top := PageY(Page, ScaleY(214));
  WizardForm.StatusLabel.Width := Page.Width;
  WizardForm.StatusLabel.Alignment := taCenter;
  WizardForm.StatusLabel.Color := OnyxBase;
  WizardForm.StatusLabel.Font.Name := 'Vazirmatn';
  WizardForm.StatusLabel.Font.Size := 10;
  WizardForm.StatusLabel.Font.Color := OnyxTextMid;
  WizardForm.StatusLabel.BringToFront;

  WizardForm.ProgressGauge.Visible := False;
  WizardForm.ProgressGauge.Left := PageX(Page, ScaleX(56));
  WizardForm.ProgressGauge.Top := PageY(Page, ScaleY(238));
  WizardForm.ProgressGauge.Width := ScaleX(448);
  WizardForm.ProgressGauge.Height := ScaleY(8);

  ProgressImage.Left := ScaleX(56);
  ProgressImage.Top := ScaleY(238);
  ProgressImage.Width := ScaleX(448);
  ProgressImage.Height := ScaleY(8);
  ProgressImage.Visible := True;
  ProgressImage.BringToFront;
  GLastProgressKey := '';

  WizardForm.FilenameLabel.Visible := False;
  WizardForm.CancelButton.Visible := True;
  WizardForm.CancelButton.Width := ScaleX(110);
  WizardForm.CancelButton.Height := ScaleY(32);
  WizardForm.CancelButton.Left := WizardForm.ClientWidth - ScaleX(56) - WizardForm.CancelButton.Width;
  WizardForm.CancelButton.Top := WizardForm.ClientHeight - ScaleY(52);
  WizardForm.CancelButton.Font.Name := 'Vazirmatn';
end;

// The dependency stage is a separate Inno progress page. It must use the same
// centered hierarchy as the Installing page instead of its default positions.
procedure LayoutPreparing;
var
  Page: TNewNotebookPage;
begin
  Page := GProgressPage.Surface;
  StyleCenter(TitleLabel, CustomMessage('InstallingTitle'), ScaleY(132), 17, OnyxTextHi);
  StyleCenter(SubtitleLabel, CustomMessage('InstallingSubtitle'), ScaleY(162), 10, OnyxTextMid);
  SectionLabel.Visible := False;
  FinishStatusLabel.Visible := False;

  GProgressPage.Surface.Color := OnyxBase;
  GProgressPage.Msg1Label.Left := 0;
  GProgressPage.Msg1Label.Top := PageY(Page, ScaleY(214));
  GProgressPage.Msg1Label.Width := Page.Width;
  GProgressPage.Msg1Label.Alignment := taCenter;
  GProgressPage.Msg1Label.Color := OnyxBase;
  GProgressPage.Msg1Label.Font.Name := 'Vazirmatn';
  GProgressPage.Msg1Label.Font.Size := 10;
  GProgressPage.Msg1Label.Font.Color := OnyxTextMid;
  GProgressPage.Msg1Label.BringToFront;

  GProgressPage.Msg2Label.Visible := False;
  GProgressPage.ProgressBar.Visible := False;
  GProgressPage.ProgressBar.Left := -2000;
  GProgressPage.ProgressBar.Top := -2000;

  ProgressImage.Left := ScaleX(56);
  ProgressImage.Top := ScaleY(238);
  ProgressImage.Width := ScaleX(448);
  ProgressImage.Height := ScaleY(8);
  ProgressImage.Visible := True;
  ProgressImage.BringToFront;
  GLastProgressKey := '';
end;

procedure LayoutFinished;
var
  Page: TNewNotebookPage;
begin
  Page := WizardForm.FinishedPage;
  StyleCenter(TitleLabel, CustomMessage('FinishedTitle'), ScaleY(132), 17, OnyxTextHi);
  StyleCenter(SubtitleLabel, CustomMessage('FinishedText'), ScaleY(162), 10, OnyxTextMid);
  SectionLabel.Visible := False;
  FinishStatusLabel.Visible := True;
  FinishStatusLabel.Top := ScaleY(194);
  ProgressImage.Visible := False;

  if FinishCard <> nil then
  begin
    FinishCard.Left := PageX(Page, ScaleX(56));
    FinishCard.Top := PageY(Page, ScaleY(220));
    FinishCard.Width := ScaleX(448);
    FinishCard.Height := ScaleY(52);
    FinishCard.Bitmap := OnyxRoundRectBitmap(FinishCard.Width, FinishCard.Height, OnyxSurface, OnyxHairline, 10);
  end;

  if OvLaunch <> nil then
  begin
    OvLaunch.Left := PageX(Page, ScaleX(54));
    OvLaunch.Top := PageY(Page, ScaleY(218));
    OvLaunch.Width := ScaleX(452);
    OvLaunch.Height := ScaleY(56);
  end;

  if WizardForm.RunList <> nil then
  begin
    WizardForm.RunList.Left := PageX(Page, ScaleX(70));
    WizardForm.RunList.Top := PageY(Page, ScaleY(231));
    WizardForm.RunList.Width := ScaleX(420);
    WizardForm.RunList.Height := ScaleY(30);
    WizardForm.RunList.Font.Name := 'Vazirmatn';
    WizardForm.RunList.Font.Size := 10;
    WizardForm.RunList.Color := OnyxSurface;
    WizardForm.RunList.Font.Color := OnyxTextHi;
    WizardForm.RunList.BorderStyle := bsNone;
    WizardForm.RunList.Flat := True;
    WizardForm.RunList.Visible := True;
    WizardForm.RunList.BringToFront;
  end;
  WizardForm.NextButton.Visible := True;
  WizardForm.NextButton.Caption := 'Finish';
  WizardForm.NextButton.Width := ScaleX(110);
  WizardForm.NextButton.Height := ScaleY(32);
  WizardForm.NextButton.Left := WizardForm.ClientWidth - ScaleX(56) - WizardForm.NextButton.Width;
  WizardForm.NextButton.Top := WizardForm.ClientHeight - ScaleY(52);
  WizardForm.NextButton.Enabled := True;
  WizardForm.CancelButton.Visible := False;
  StylePrimary(WizardForm.NextButton);
end;

procedure CurPageChanged(CurPageID: Integer);
begin
  GCurrentPage := CurPageID;
  PlaceLogo;
  WizardForm.BackButton.Visible := False;
  SectionLabel.Visible := False;
  FinishStatusLabel.Visible := False;
  ProgressImage.Visible := False;
  if (GProgressPage <> nil) and (CurPageID = GProgressPage.ID) then
  begin
    LayoutPreparing;
    WizardForm.NextButton.Visible := False;
    WizardForm.CancelButton.Visible := True;
    WizardForm.CancelButton.Width := ScaleX(110);
    WizardForm.CancelButton.Height := ScaleY(32);
    WizardForm.CancelButton.Left := WizardForm.ClientWidth - ScaleX(56) - WizardForm.CancelButton.Width;
    WizardForm.CancelButton.Top := WizardForm.ClientHeight - ScaleY(52);
  end
  else if CurPageID = wpSelectDir then
  begin
    WizardForm.NextButton.Visible := True;
    LayoutSelectDir;
    WizardForm.NextButton.Caption := CustomMessage('InstallButton');
    WizardForm.NextButton.Font.Name := 'Vazirmatn';
    WizardForm.NextButton.Font.Size := 10;
    WizardForm.NextButton.Font.Style := [fsBold];
    WizardForm.NextButton.Font.Color := AccentViolet;
  end
  else if (CurPageID = wpInstalling) or (CurPageID = wpPreparing) then
  begin
    WizardForm.NextButton.Visible := False;
    if CurPageID = wpInstalling then
      LayoutInstalling
    else
    begin
      WizardForm.PreparingLabel.Left := 0;
      WizardForm.PreparingLabel.Top := PageY(WizardForm.PreparingPage, ScaleY(214));
      WizardForm.PreparingLabel.Width := WizardForm.PreparingPage.Width;
      WizardForm.PreparingLabel.Alignment := taCenter;
      WizardForm.PreparingLabel.Color := OnyxBase;
      WizardForm.PreparingLabel.Font.Name := 'Vazirmatn';
      WizardForm.PreparingLabel.Font.Size := 10;
      WizardForm.PreparingLabel.Font.Color := OnyxTextMid;
      WizardForm.PreparingErrorBitmapImage.Visible := False;
      WizardForm.CancelButton.Visible := True;
      WizardForm.CancelButton.Width := ScaleX(110);
      WizardForm.CancelButton.Height := ScaleY(32);
      WizardForm.CancelButton.Left := WizardForm.ClientWidth - ScaleX(56) - WizardForm.CancelButton.Width;
      WizardForm.CancelButton.Top := WizardForm.ClientHeight - ScaleY(52);
    end;
  end
  else
  begin
    WizardForm.NextButton.Visible := True;
    if CurPageID = wpFinished then
      LayoutFinished;
  end;
end;

procedure InitializeWizard;
begin
  // one fixed window size for the whole wizard (matched by the uninstaller)
  WizardForm.Caption := 'ONYX Installer';
  WizardForm.ClientWidth := ScaleX(560);
  WizardForm.ClientHeight := ScaleY(400);
  WizardForm.Color := OnyxBase;
  WizardForm.SelectDirPage.Color := OnyxBase;
  WizardForm.InstallingPage.Color := OnyxBase;
  WizardForm.PreparingPage.Color := OnyxBase;
  WizardForm.FinishedPage.Color := OnyxBase;

  // No stock wizard images or decorations: the static ONYX mark is the only branding.
  WizardForm.WizardBitmapImage.Visible := False;
  WizardForm.WizardBitmapImage2.Visible := False;
  WizardForm.WizardSmallBitmapImage.Visible := False;
  WizardForm.SelectDirBitmapImage.Visible := False;
  WizardForm.SelectGroupBitmapImage.Visible := False;
  WizardForm.BeveledLabel.Visible := False;
  WizardForm.PageNameLabel.Visible := False;
  WizardForm.PageDescriptionLabel.Visible := False;
  WizardForm.FinishedHeadingLabel.Visible := False;
  WizardForm.FinishedLabel.Visible := False;
  WizardForm.SelectDirLabel.Visible := False;
  WizardForm.SelectDirBrowseLabel.Visible := False;
  WizardForm.BackButton.Visible := False;
  BuildLogo;
  PlaceLogo;

  SectionLabel := TNewStaticText.Create(WizardForm);
  SectionLabel.Parent := WizardForm;
  SectionLabel.AutoSize := False;
  SectionLabel.Alignment := taLeftJustify;
  SectionLabel.Caption := 'LOCATION  -  installation folder';
  SectionLabel.Font.Name := 'Vazirmatn';
  SectionLabel.Font.Size := 9;
  SectionLabel.Font.Style := [fsBold];
  SectionLabel.Font.Color := OnyxTextLow;
  SectionLabel.Left := ScaleX(56);
  SectionLabel.Top := ScaleY(198);
  SectionLabel.Width := ScaleX(448);
  SectionLabel.Height := ScaleY(18);
  SectionLabel.Visible := False;

  FinishStatusLabel := TNewStaticText.Create(WizardForm);
  FinishStatusLabel.Parent := WizardForm;
  FinishStatusLabel.AutoSize := False;
  FinishStatusLabel.Alignment := taCenter;
  FinishStatusLabel.Caption := 'Press Finish to close.';
  FinishStatusLabel.Font.Name := 'Vazirmatn';
  FinishStatusLabel.Font.Size := 10;
  FinishStatusLabel.Font.Color := OnyxSuccess;
  FinishStatusLabel.Left := 0;
  FinishStatusLabel.Top := ScaleY(214);
  FinishStatusLabel.Width := WizardForm.ClientWidth;
  FinishStatusLabel.Height := ScaleY(20);
  FinishStatusLabel.Visible := False;

  ProgressImage := TBitmapImage.Create(WizardForm);
  ProgressImage.Parent := WizardForm;
  ProgressImage.AutoSize := False;
  ProgressImage.Stretch := False;
  ProgressImage.Center := False;
  ProgressImage.Left := ScaleX(56);
  ProgressImage.Top := ScaleY(238);
  ProgressImage.Width := ScaleX(448);
  ProgressImage.Height := ScaleY(8);
  ProgressImage.Bitmap := OnyxRoundRectBitmap(ProgressImage.Width, ProgressImage.Height, OnyxElevated, OnyxElevated, 0);
  ProgressImage.Visible := False;

  LocationCard := TBitmapImage.Create(WizardForm.SelectDirPage);
  LocationCard.Parent := WizardForm.SelectDirPage;
  LocationCard.AutoSize := False;
  LocationCard.Stretch := False;
  LocationCard.Center := False;
  LocationCard.Width := ScaleX(448);
  LocationCard.Height := ScaleY(44);
  LocationCard.Bitmap := OnyxRoundRectBitmap(LocationCard.Width, LocationCard.Height, OnyxField, OnyxHairline, 10);

  FinishCard := TBitmapImage.Create(WizardForm.FinishedPage);
  FinishCard.Parent := WizardForm.FinishedPage;
  FinishCard.AutoSize := False;
  FinishCard.Stretch := False;
  FinishCard.Center := False;
  FinishCard.Width := ScaleX(448);
  FinishCard.Height := ScaleY(52);
  FinishCard.Bitmap := OnyxRoundRectBitmap(FinishCard.Width, FinishCard.Height, OnyxSurface, OnyxHairline, 10);

  // The dependency progress screen is an overlay page: it is shown when the
  // user clicks Install on the SelectDir page and hides itself when every
  // required component is ready. No extra Next click is needed.
  GProgressPage := CreateOutputProgressPage(CustomMessage('ReqCaption'), CustomMessage('ReqDescription'));
  GProgressPage.Surface.Color := OnyxBase;
  GProgressPage.Msg2Label.Visible := False;
  GProgressPage.ProgressBar.Visible := False;
  GProgressPage.ProgressBar.Left := -2000;
  GProgressPage.ProgressBar.Top := -2000;

  CreateOnyxButtonOverlays;
end;

function RunDependencyStage: Boolean;
begin
  if (GProgressPage <> nil) and (not WizardSilent) then
    GProgressPage.Show;
  try
    Result := ProvisionDependencies;
  finally
    if (GProgressPage <> nil) and (not WizardSilent) then
      GProgressPage.Hide;
  end;
end;

function NextButtonClick(CurPageID: Integer): Boolean;
begin
  Result := True;
  if CurPageID = wpSelectDir then
  begin
    // Immediate feedback and a single click: dependency provisioning now runs
    // in PrepareToInstall, after the wizard has left this page.
    WizardForm.NextButton.Enabled := False;
    TitleLabel.Caption := CustomMessage('InstallingTitle');
    SubtitleLabel.Caption := CustomMessage('InstallingSubtitle');
  end;
end;

function InitializeSetup: Boolean;
begin
  RegisterOnyxFontsSetup;
  Result := True;
end;

procedure DeinitializeSetup;
begin
  if GBtnTimer <> 0 then
  begin
    KillTimer(0, GBtnTimer);
    GBtnTimer := 0;
  end;
  UnregisterFontFile(ExpandConstant('{tmp}\Vazirmatn-Regular.ttf'));
  UnregisterFontFile(ExpandConstant('{tmp}\Vazirmatn-Bold.ttf'));
end;

function InitializeUninstall: Boolean;
begin
  GDeleteSettings := False;
  GSettingsAsked := False;
  GUninstallShutdownFailed := False;
  RegisterOnyxFontsUninstall;
  Result := True;
end;

procedure InitializeUninstallProgressForm;
var
  Choice: Integer;
begin
  // the branded front-end (tools\uninstaller) writes keep-settings.json and
  // runs us silently; this fallback only asks for direct unins000 runs
  if GSettingsAsked then Exit;
  GSettingsAsked := True;
  if FileExists(KeepSettingsFile) then
  begin
    GDeleteSettings := ShouldWipeSettings;
    Exit;
  end;
  Choice := MsgBox(CustomMessage('AskSettings'), mbConfirmation, MB_YESNO);
  GDeleteSettings := (Choice = IDNO);
  if GDeleteSettings then
    Log('Uninstall settings choice: delete')
  else
    Log('Uninstall settings choice: keep');
end;

procedure DeinitializeUninstall;
var
  D: String;
begin
  D := ExpandConstant('{app}\tools\installer-fonts');
  UnregisterFontFile(D + '\Vazirmatn-Regular.ttf');
  UnregisterFontFile(D + '\Vazirmatn-Bold.ttf');
end;

function PrepareUninstall(): Boolean;
var
  ResultCode: Integer;
begin
  Result := True;
  // fully close the app + relay + helper before any file deletion,
  // otherwise Inno reports "some parts could not be deleted"
  Exec(ExpandConstant('{sys}\taskkill.exe'), '/f /im "ONYX.exe"', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
  Exec(ExpandConstant('{sys}\taskkill.exe'), '/f /im "OnyxTelegramRelay.exe"', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
  // capture helpers (PresentMon/ffmpeg) survive the app and lock tools\ files
  Exec(ExpandConstant('{sys}\taskkill.exe'), '/f /im "PresentMon.exe" /im "ffmpeg.exe"', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
  Exec(ExpandConstant('{sys}\schtasks.exe'), '/delete /tn "ONYX Telegram Relay" /f', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
  Exec(ExpandConstant('{sys}\net.exe'), 'stop ONYXNetworkHelper', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
  // hard-kill in case the stop hung, then remove the service entry so the
  // SCM restart-on-failure policy can never bring it back mid-uninstall
  Exec(ExpandConstant('{sys}\taskkill.exe'), '/f /im "ONYX.NetworkHelper.exe"', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
  Exec(ExpandConstant('{sys}\sc.exe'), 'delete ONYXNetworkHelper', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
  Sleep(2000);
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  ResultCode: Integer;
  AppExe: String;
begin
  if CurUninstallStep = usUninstall then
  begin
    AppExe := ExpandConstant('{app}\ONYX.exe');
    if FileExists(AppExe) then
    begin
      if not Exec(AppExe, '--uninstall-exit', '', SW_HIDE, ewWaitUntilTerminated, ResultCode) then
        ResultCode := -1;
      if ResultCode <> 0 then
      begin
        GUninstallShutdownFailed := True;
        Log('ONYX clean shutdown failed (code ' + IntToStr(ResultCode) + '); Fan Control / GPU Tuning cleanup may be incomplete');
      end;
    end;
  end;
  if CurUninstallStep = usPostUninstall then
  begin
    if GDeleteSettings or (not GSettingsAsked and ShouldWipeSettings) then
    begin
      DelTree(ExpandConstant('{userappdata}\ONYX'), True, True, True);
      DelTree(ExpandConstant('{localappdata}\ONYX'), True, True, True);
      DelTree(ExpandConstant('{commonappdata}\ONYX'), True, True, True);
      { the app keys its data under Software\ONYX or Software\ONYXGlobal; remove
        both variants for a clean uninstall }
      RegDeleteKeyIncludingSubkeys(HKCU, 'Software\ONYX');
      RegDeleteKeyIncludingSubkeys(HKCU, 'Software\ONYXGlobal');
      RegDeleteKeyIncludingSubkeys(HKLM, 'Software\ONYX');
      RegDeleteKeyIncludingSubkeys(HKLM, 'Software\ONYXGlobal');
    end;
  end;
  if CurUninstallStep = usDone then
  begin
    if GUninstallShutdownFailed and (not WizardSilent) then
      MsgBox('ONYX could not complete its Fan Control and GPU Tuning reset. Restart Windows to return the GPU and fans to normal control.', mbError, MB_OK);
    Exec(ExpandConstant('{sys}\cmd.exe'),
      '/c ping -n 8 127.0.0.1 >nul & rmdir /s /q "' + ExpandConstant('{app}') + '"',
      '', SW_HIDE, ewNoWait, ResultCode);
  end;
end;

procedure EnsureHelperRunning;
var
  ResultCode: Integer;
begin
  Exec(ExpandConstant('{sys}\sc.exe'), 'start ONYXNetworkHelper', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
end;

procedure CreateRelayTask;
var
  ResultCode: Integer;
begin
  Exec(ExpandConstant('{sys}\WindowsPowerShell\v1.0\powershell.exe'),
    '-NoProfile -ExecutionPolicy Bypass -File "' + ExpandConstant('{app}\tools\tg-relay\register-relay-task.ps1') + '"',
    '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
  if ResultCode <> 0 then
    Exec(ExpandConstant('{sys}\wscript.exe'), '"' + ExpandConstant('{app}\tools\tg-relay\tg-relay-launch.vbs') + '"', '', SW_HIDE, ewNoWait, ResultCode);
end;


procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssPostInstall then
  begin
    InstallFfmpeg;
    EnsureHelperRunning;
    CreateRelayTask;
  end;
  if CurStep = ssDone then
  begin
    // route Control Panel / Start Menu uninstalls through the branded
    // front-end and remember the chosen language for it
    RegWriteStringValue(HKLM, '{#UninstKey}', 'UninstallString',
      '"' + ExpandConstant('{app}\tools\uninstaller\ONYX.Uninstaller.exe') + '"');
  end;
end;

function NeedsHelperServiceInstall: Boolean;
begin
  Result := not RegKeyExists(HKLM, 'SYSTEM\CurrentControlSet\Services\ONYXNetworkHelper');
end;

procedure StopExistingHelperService;
var
  ResultCode: Integer;
begin
  if RegKeyExists(HKLM, 'SYSTEM\CurrentControlSet\Services\ONYXNetworkHelper') then
  begin
    Exec(ExpandConstant('{sys}\net.exe'), 'stop ONYXNetworkHelper', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
    Exec(ExpandConstant('{sys}\sc.exe'), 'delete ONYXNetworkHelper', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
    Exec(ExpandConstant('{sys}\taskkill.exe'), '/f /im ONYX.NetworkHelper.exe', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
    Sleep(2000);
  end;
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
var
  ResultCode: Integer;
begin
  if not GDepReady then
  begin
    if not RunDependencyStage then
    begin
      Result := 'ONYX setup could not install the required components. Run setup again to retry.';
      Exit;
    end;
    GDepReady := True;
  end;
  // close the app itself (its image locks ONYX.exe/.dll)
  Exec(ExpandConstant('{sys}\taskkill.exe'), '/f /im "ONYX.exe"', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
  Exec(ExpandConstant('{sys}\taskkill.exe'), '/f /im "PresentMon.exe" /im "ffmpeg.exe"', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
  // stop the Telegram relay task/process (its image locks tools\tg-relay files)
  ExtractTemporaryFile('stop-relay.ps1');
  Exec('powershell.exe',
    '-NoProfile -ExecutionPolicy Bypass -File "' + ExpandConstant('{tmp}\stop-relay.ps1') + '"',
    '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
  StopExistingHelperService;
  Result := '';
end;
