# Third-Party Software in ONYX

## About third-party software

ONYX's own code is licensed under the MIT License (see `LICENSE`). ONYX also includes third-party software, and ONYX Setup installs some additional components from their official publishers. Each third-party component remains under its own license.

This page summarizes what is included. Detailed versions, hashes, NuGet packages and source tags are recorded in `Build\deps\DEPENDENCIES-MANIFEST.md`.

## Third-party components

| Component | License | Official source |
|---|---|---|
| .NET 8 runtime (inside the ONYX app) | MIT; Microsoft .NET terms may also apply | https://dotnet.microsoft.com/ |
| WebView2 SDK and loader | Microsoft WebView2 SDK License | https://developer.microsoft.com/microsoft-edge/webview2/ |
| Intel PresentMon 2.6.0 | MIT | https://github.com/GameTechDev/PresentMon |
| LibreHardwareMonitorLib 0.9.6 | MPL-2.0 | https://github.com/LibreHardwareMonitor/LibreHardwareMonitor |
| HidSharp 2.6.4 | Apache-2.0 | https://github.com/SeekHisKingdom/HIDSharp |
| RAMSPDToolkit-NDD 1.4.2 | MPL-2.0 | https://github.com/Blacktempel/RAMSPDToolkit |
| DiskInfoToolkit 1.1.2 | MPL-2.0 | https://github.com/Blacktempel/DiskInfoToolkit |
| BlackSharp.Core 1.0.7 | MPL-2.0 | https://github.com/Blacktempel/BlackSharp |
| NAudio 2.3.0 | MIT | https://github.com/naudio/NAudio |
| BouncyCastle.Cryptography 2.7.0 | MIT | https://github.com/bcgit/bc-csharp |
| QRCoder 1.6.0 | MIT | https://github.com/codebude/QRCoder |
| Vortice.Direct3D11 / DirectX / DXGI / D3DCompiler / Mathematics | MIT | https://github.com/amerkoleci/Vortice.Windows |
| SharpGen.Runtime / SharpGen.Runtime.COM | MIT | https://github.com/SharpGenTools/SharpGenTools |
| CsWinRT and Windows SDK .NET projection | MIT | https://github.com/microsoft/CsWinRT |
| TraceEvent, FastSerialization, Microsoft.Diagnostics.NETCore.Client, Dia2Lib, TraceReloggerLib | MIT | https://github.com/microsoft/perfview |
| Microsoft.Data.Sqlite | MIT | https://github.com/dotnet/efcore |
| SQLitePCLRaw 2.1.6 | Apache-2.0 | https://github.com/ericsink/SQLitePCL.raw |
| SQLite (`e_sqlite3`) | Public domain | https://sqlite.org/ |
| Microsoft.Extensions.* libraries | MIT | https://github.com/dotnet/runtime |
| Vazirmatn | SIL OFL 1.1 | https://github.com/rastikerdar/vazirmatn |
| Poppins | SIL OFL 1.1 | https://github.com/itfoundry/Poppins |
| Phosphor Icons | MIT | https://phosphoricons.com/ |
| LC3-LCD protocol notice (Alexander Fomichev) | MIT | Embedded notice in the ONYX application |
| Lian Li TL LCD preview image | No open license identified; manufacturer asset | https://lian-li.com/ |
| Unslop-adapted LCD layout | CC BY 4.0 | https://heydamir.design/unslop |
| Manufacturer brand marks | Trademarks of their owners | Respective manufacturer websites |

## Software installed by ONYX Setup

ONYX Setup downloads these components directly from their official publishers, checks SHA-256 pins where available and digital signatures, and installs them only when needed. They are not bundled in the ONYX package. FFmpeg and PawnIO can also be re-provisioned by the application later.

| Component | When it is installed | License | Official source |
|---|---|---|---|
| .NET 8 Desktop Runtime (x64) | Only when a compatible 64-bit .NET 8 Desktop Runtime is missing | MIT / Microsoft terms | https://builds.dotnet.microsoft.com/dotnet/WindowsDesktop/8.0.34/windowsdesktop-runtime-8.0.34-win-x64.exe |
| Microsoft Edge WebView2 Runtime | Only when missing | Microsoft Edge/WebView2 terms | https://go.microsoft.com/fwlink/p/?LinkId=2124703 |
| PawnIO 2.2.0 | When missing, older than 2.2.0, or its driver service is absent | GPLv2+ with PawnIO's special exception | https://github.com/namazso/PawnIO.Setup/releases/tag/2.2.0 |
| FFmpeg 8.1.1 essentials | When a verified FFmpeg is not already present | GPLv3 for this build | https://github.com/GyanD/codexffmpeg/releases/tag/8.1.1 |

## License texts and source code

- **Installed copy:** the `licenses` folder next to ONYX contains the license texts, this page, and the PawnIO source archives.
- **Repository:** license texts and source materials are under `Build\vendor\licenses\`, `Build\vendor\pawnio-source\`, `Build\vendor\pawnio-modules-source\` and `Build\vendor\ffmpeg-licenses\`.
- **PawnIO source:** `licenses\PawnIO-source\` contains the PawnIO and PawnPP source archives; `licenses\PawnIO-modules-source\` contains the PawnIO modules source.
- **SQLitePCLRaw:** `licenses\upstream\SQLitePCLRaw-NOTICE.txt` preserves the upstream NOTICE file.
- **FFmpeg:** license texts are kept in `Build\vendor\ffmpeg-licenses\` for reference.
- **Detailed records:** versions, SHA-256 values, NuGet packages and exact upstream source tags are in `Build\deps\DEPENDENCIES-MANIFEST.md`.

Third-party licensing questions can be raised through GitHub Issues. Security issues should be reported privately as described in `SECURITY.md`.
