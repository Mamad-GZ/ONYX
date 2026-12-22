# Dependencies-MANIFEST.md - ONYX dependency store

Relocated from `Source/libs` and `Source/nhlibs` (2026-12-09 controlled Source/store
separation). Every file is byte-identical to the pre-move authoritative copy (the SHA-256
values below were recomputed from this store and match the relocation audit). Table paths
are relative to this folder (`Build/deps/`); `Build/verify-contracts.ps1` resolves them
here and re-hashes every file on each verification.

Consumers: `Source/Application/ONYX.csproj` and `Source/TgRelay/OnyxTelegramRelay.csproj`
(libs), `Source/NetworkHelper/ONYX.NetworkHelper.csproj` (nhlibs), resolved through
`$(OnyxDependenciesRoot)` (defaulted by `Build/Directory.Build.props`, passed explicitly by
`Build/build.ps1` and the BUILD.ME build templates). Provenance for the vendored runtime
binaries and installer-provisioned components (PresentMon, PawnIO, .NET 8
Desktop Runtime) and all vendor license texts
continues to be recorded in `Build/vendor/VENDOR-LICENSES.md`.

## libs (28 files — app + relay reference assemblies)

| File | SHA-256 |
|---|---|
| `libs/RAMSPDToolkit-NDD.dll` | `04840b4479941dcef17c73ecf66827aeb717f0e90f904552da6ae517264378ca` |
| `libs/SharpGen.Runtime.dll` | `0e6acd59ab2173a6467626d69cf9f5b5b7651111ffee6e30fb7818de59335b4b` |
| `libs/Microsoft.Windows.SDK.NET.dll` | `0ec371d93798852e36461c8adddbeadce0f963a04752f0b64e54fe19c1c834a7` |
| `libs/SharpGen.Runtime.COM.dll` | `2686187b458aba592e845d8c47f28c730efcca23eae77e3950a5178a9846d9ba` |
| `libs/Vortice.D3DCompiler.dll` | `432109515b1b3dcdc57df0bf054d1a92aa008e65d1431a2559b3f8bce80be012` |
| `libs/WebView2Loader.dll` | `462b36fd1be6ca9f7563466a89e57c41ef4a4def3e0a84fa885d203aea4a3aaf` |
| `libs/System.ServiceProcess.ServiceController.dll` | `46328ad334942a6f2b0fd331ee632f06c51eefb2a7ba18ffe264513847e9c3bd` |
| `libs/NAudio.Core.dll` | `4f8d8c4140146674b103c8a3c46fbc4c768a86c0012a167168e3f7da2b3e5c09` |
| `libs/System.Management.dll` | `5159d5639053c4f1fdb75195bb5af3351a69a6fe086bacb2837fcfe626312162` |
| `libs/ONYX.GpuRecovery580.dll` | `51d2d1d1b9051fcc68853ab233de45b55e841d152fcdde6cb55bb0c6a4e0de1e` |
| `libs/Vortice.Direct3D11.dll` | `64f27b64f36280851b87a6e65ac049165c45f36e942f416750055a93263dbfd3` |
| `libs/HidSharp.dll` | `79f2bc8ddff102e6dbede84b2c211a3aea2ed675bf762fa0f02ecb65f61ee812` |
| `libs/Vortice.Mathematics.dll` | `7e39d23ce33cad021e197739ddadcda386478a1098810aa6b3138984f94d59f6` |
| `libs/Vortice.DXGI.dll` | `7fbc745e749f1077b204e68acf6dd54404d391edce4ad538c35ab0b23beca1ef` |
| `libs/NAudio.WinMM.dll` | `80807335ee64d5bb26a9de0d1f966a902b5adf32c53b853c8b871937d12b437b` |
| `libs/Microsoft.Web.WebView2.Core.dll` | `88a3b62f45225a811cdb85df6dfd95c2bff9a0e43e3b04f813b125eaca56cc9f` |
| `libs/BlackSharp.Core.dll` | `98972909c6303a4d4cbab3194839599f9e62bc2b921aea9ed91e3dd46e06237c` |
| `libs/NAudio.dll` | `99f690cf6cdc829f815c06c27fcda9bd18f85b475a8b1b00898fb669fe39f98c` |
| `libs/NAudio.Wasapi.dll` | `a05e371abf96195770ac4f84653d987d63731fed528e98c7fe0d10ce66e37d7e` |
| `libs/ONYX.GpuRecovery6900.dll` | `a195a7c47054228f4e6a4f54654f413e714301767519c566a4aa797eee2b3be5` |
| `libs/Microsoft.Web.WebView2.WinForms.dll` | `b3a0e4513a9920bead16b5488586211f858ca9091298446e45e4dc8998891208` |
| `libs/WinRT.Runtime.dll` | `bcf3a14e8712a90837fc5c0d8c8a24696af2bd7f74e9767597ec81ededfb23db` |
| `libs/LibreHardwareMonitorLib.dll` | `c2274f91322207ee86c344c76e791e7fdf6507ace95546ade2c5df3abe274246` |
| `libs/System.IO.Ports.dll` | `d494c8f12cdafa16005a0e6e21375644102ab45926982fa50d858e65579a67f6` |
| `libs/QRCoder.dll` | `dab588acc9f280f289f6348fcc6388fd0c2eed932069cac9ae2d7fdb15076c43` |
| `libs/Vortice.DirectX.dll` | `e4d202a7e56f5365c7c8a646b2d949431a656314008738ed1a53868ee8959ce2` |
| `libs/BouncyCastle.Cryptography.dll` | `ef92fc661e8d7ba8ec4d39a7cdfcdba41f14cb327f0d24fe79d0b5bb428899b5` |
| `libs/DiskInfoToolkit.dll` | `f709a8c80eb7679b971aaa4cafef5b11045c13f765d4443756427f3169138edd` |

## nhlibs (54 files — NetworkHelper reference assemblies)

| File | SHA-256 |
|---|---|
| `nhlibs/RAMSPDToolkit-NDD.dll` | `04840b4479941dcef17c73ecf66827aeb717f0e90f904552da6ae517264378ca` |
| `nhlibs/System.Net.Sockets.dll` | `096c5ca2b8868c50991f183f0cbf8b32326cbf197f9a6cebe132c5ab63513d24` |
| `nhlibs/System.IO.Pipes.AccessControl.dll` | `124b7cba6f07bc2ed25b792447ace1f66fd84ffde61286fabb77cd699e6534f4` |
| `nhlibs/Microsoft.Win32.Primitives.dll` | `190d9e13ec667b7c311c06213cbfae12e4b90528db2f032456f778891ac170ef` |
| `nhlibs/System.Linq.dll` | `1b81642c1ee4f21ebbb57213c14e50df59aabcd7bf91de2eebdf4c0d9f32845b` |
| `nhlibs/System.Threading.Overlapped.dll` | `1caef0a14790f5782c07b18a9d989e86da9d976910461c0ce161680a6fbbbedf` |
| `nhlibs/System.Security.Claims.dll` | `20dbae23f8943877ef1b9890bc2d6ae3a2716fbb32e26eb124ad435e9e534737` |
| `nhlibs/System.Security.Principal.Windows.dll` | `37858ee4c9cc2d07c175d379321d86851e3e89f2278593153cd12f5e33c6655b` |
| `nhlibs/System.ComponentModel.Primitives.dll` | `3dc8bfbf3b542c45646a7057d3e945374c7b85db69c37f2a16794e88091a5b06` |
| `nhlibs/Microsoft.Diagnostics.Tracing.TraceEvent.dll` | `3e9b1cfd4bfd52f310b441476a11e6a1f030f3c749b90c545042b0c2e95892ed` |
| `nhlibs/System.Reflection.Metadata.dll` | `43a726a2f631336922982352f7691cb4aa14224c8ba8805f88f3d0868d97a10f` |
| `nhlibs/System.Net.Mail.dll` | `445c14d839a9fcaac8a736a326340398d2498f8a3d9544ef4ebbd1d931083040` |
| `nhlibs/System.ServiceProcess.ServiceController.dll` | `46328ad334942a6f2b0fd331ee632f06c51eefb2a7ba18ffe264513847e9c3bd` |
| `nhlibs/System.Linq.Expressions.dll` | `4ac5e32afad15a081a34c24d438373d9160c088fdafad2705e520328b3b62acb` |
| `nhlibs/Microsoft.Win32.Registry.dll` | `4b2e3b646a85c9db904647f57763a7134dee6307ba5866f7ce51d32b914ce1cf` |
| `nhlibs/System.Diagnostics.Process.dll` | `4ca86970668d670a579db1c5733144048d1e52c2bb2e0892c86f665e39883f8d` |
| `nhlibs/System.Memory.dll` | `4d6fe7d23c06b4e81748d83a1314218f31bb1e4ce9b6d1ebc7ba8a78a342833c` |
| `nhlibs/System.Management.dll` | `5159d5639053c4f1fdb75195bb5af3351a69a6fe086bacb2837fcfe626312162` |
| `nhlibs/System.IO.FileSystem.AccessControl.dll` | `52ffd727bcef528c33c80e56d8b0c1f333da305ffd89f68c82ec3c1671767fcd` |
| `nhlibs/System.Threading.Thread.dll` | `565346c61faca21110027638e7af298e0162d587afc3f5bdcb993c80922a1cf0` |
| `nhlibs/System.Threading.AccessControl.dll` | `63f2228e1a7b6be9adfd74e9030d7c8b02606ae9894524fe6650df15bc2c43e0` |
| `nhlibs/System.Console.dll` | `664163bfa498aa9d683039885da244717b9233fa223fb70254c910c437f362ed` |
| `nhlibs/TraceReloggerLib.dll` | `6830c0f1d3f3c17719181e73dd5cfa8ccbb3f3c575329d2120576545103467b5` |
| `nhlibs/System.Text.RegularExpressions.dll` | `6989d5ed58e0c9a7c0f1208496f10607240d4af91886026e661ffa879288e617` |
| `nhlibs/Dia2Lib.dll` | `6c4cac68010fe032218efe5e9fcf46eef9f77bfaa5f3bd33f03c5ff77d5a8fac` |
| `nhlibs/System.Drawing.Primitives.dll` | `6d056c7523d827c5dd264aea88a97342aeaa8a5e5b9a27c5c4e1886ee18c7d05` |
| `nhlibs/System.Diagnostics.FileVersionInfo.dll` | `6d336f055d3c37aee6a4280a237bc7fb4c2a17f787fa0b7e1bae9e768d63b7b4` |
| `nhlibs/System.Collections.Concurrent.dll` | `6ffcd942293576dbd3ab66ca6ef2ea0428f9e84bdacec63316bc5c069041f37c` |
| `nhlibs/System.IO.Compression.dll` | `7412d41de507d170825bd5a01b9c97322568826676b38da56ca908eb29d3fa75` |
| `nhlibs/System.Runtime.InteropServices.dll` | `74a2dd12e1c0f3d9aca3f11e160a1de7a5bd4447ed8be3071377217a516f6874` |
| `nhlibs/System.Threading.dll` | `76900e5c96b72e6e74477a90897f86c9f8b78eb2169010298cd4aecec5466ae3` |
| `nhlibs/System.Security.AccessControl.dll` | `799ca7586a9a0ffd86fec506c43f40ee3ed16e96f71dcfeaac5fdf46dfc10308` |
| `nhlibs/HidSharp.dll` | `79f2bc8ddff102e6dbede84b2c211a3aea2ed675bf762fa0f02ecb65f61ee812` |
| `nhlibs/System.Net.NetworkInformation.dll` | `8cb2de92583203abf13ab4cbc3a5c65a9b4140b84cf43c22442850c28936f94e` |
| `nhlibs/Microsoft.CSharp.dll` | `8d3ce78a9b693d124656f7313dc4ddc8ca3e4521c8e9c8b08c7b9f0efa015795` |
| `nhlibs/System.Threading.Channels.dll` | `96c14e88df23b56fea9bb23d220cbaaf9eb28dc0fd36b573dd68c0fa2c029dda` |
| `nhlibs/BlackSharp.Core.dll` | `98972909c6303a4d4cbab3194839599f9e62bc2b921aea9ed91e3dd46e06237c` |
| `nhlibs/System.Drawing.Common.dll` | `9925a0664e5ca4250a4b384e0d537354dc8c987bf8d9f59957229bd233ab7351` |
| `nhlibs/System.Data.Common.dll` | `a357b2ac328f4f4c35af2aa3aa323d519c075b5ce105587a0dc696e5b8e1a996` |
| `nhlibs/System.Text.Json.dll` | `a5deaf26b38846d1f6e904faf4fc6ce50958b1ffb6369f4505e9f6dfc2b37fe2` |
| `nhlibs/System.Text.Encodings.Web.dll` | `a6bc1ad954c3213bba9b0e27a3aaae8321adfa0642ec679bf4452f7819c8ad54` |
| `nhlibs/System.Security.Cryptography.dll` | `a998a46e2379d65412d54bb6f55e0eb5f16c3d856228882311f011c870c668b4` |
| `nhlibs/System.Collections.NonGeneric.dll` | `aba7167d2e95ee23a55a03586588eb01ca3e63942ff2e1392936692bc337c194` |
| `nhlibs/Microsoft.Diagnostics.NETCore.Client.dll` | `baed2d25ca5bc53a3447c237d5572c92eac1fd842807b3e72602a711749b1b22` |
| `nhlibs/LibreHardwareMonitorLib.dll` | `c2274f91322207ee86c344c76e791e7fdf6507ace95546ade2c5df3abe274246` |
| `nhlibs/System.IO.FileSystem.DriveInfo.dll` | `c95ed9c991eb8ed8e77480e176921d67989bf605b2b157e43c9d38bce64a5964` |
| `nhlibs/System.IO.Pipes.dll` | `cb54098e26a320593ccd9d42749ca0a80cb17fd4d2a11414d4a433ed45cccb8a` |
| `nhlibs/Microsoft.Diagnostics.FastSerialization.dll` | `d4263b5af49fe442ac5290f1ccc47f8737ce3b5bb96eb4fca08da0e1046a9b04` |
| `nhlibs/System.IO.Ports.dll` | `d494c8f12cdafa16005a0e6e21375644102ab45926982fa50d858e65579a67f6` |
| `nhlibs/System.Xml.XDocument.dll` | `d6f34c5ea1bbcc6b136110bf477d11d86d8220658996e321d36ce51a35bff159` |
| `nhlibs/System.Text.Encoding.Extensions.dll` | `e35568fcbddd90781f904f5bbb8d925a35f509c7e1ce626d24e7d43ea6ad2c0a` |
| `nhlibs/System.Collections.dll` | `f0fe3fc9cecf713d5c29a2fecdf6aafc50b41efb8130a56af54b8c9330c1ffc1` |
| `nhlibs/DiskInfoToolkit.dll` | `f709a8c80eb7679b971aaa4cafef5b11045c13f765d4443756427f3169138edd` |
| `nhlibs/System.Net.Primitives.dll` | `ffb439ee971575c80749639eaa2593194de95dfc18eaaaa4011df9a39fb64181` |

## Third-party component versions in the installed payload

| Component | Version | License | Upstream |
|---|---|---|---|
| ONYX application | 1.0.0 | MIT | This repository |
| .NET 8 runtime (inside self-contained ONYX app) | 8.0.34 | MIT; Microsoft .NET terms may also apply | https://dotnet.microsoft.com/ |
| Intel PresentMon | 2.6.0 | MIT | https://github.com/GameTechDev/PresentMon |
| WebView2 SDK / WebView2Loader | 1.0.2903.40 | Microsoft WebView2 SDK License | https://developer.microsoft.com/microsoft-edge/webview2/ |
| LibreHardwareMonitorLib | 0.9.6 | MPL-2.0 | https://github.com/LibreHardwareMonitor/LibreHardwareMonitor |
| HidSharp | 2.6.4 | Apache-2.0 | https://github.com/SeekHisKingdom/HIDSharp |
| RAMSPDToolkit-NDD | 1.4.2 | MPL-2.0 | https://github.com/Blacktempel/RAMSPDToolkit |
| DiskInfoToolkit | 1.1.2 | MPL-2.0 | https://github.com/Blacktempel/DiskInfoToolkit |
| BlackSharp.Core | 1.0.7 | MPL-2.0 | https://github.com/Blacktempel/BlackSharp |
| NAudio / Core / Wasapi / WinMM | 2.3.0 | MIT | https://github.com/naudio/NAudio |
| BouncyCastle.Cryptography | 2.7.0 | MIT | https://github.com/bcgit/bc-csharp |
| QRCoder | 1.6.0 | MIT | https://github.com/codebude/QRCoder |
| Vortice.Direct3D11 / DirectX / DXGI / D3DCompiler | 3.6.2 | MIT | https://github.com/amerkoleci/Vortice.Windows |
| Vortice.Mathematics | 1.9.2 | MIT | https://github.com/amerkoleci/Vortice.Windows |
| SharpGen.Runtime / SharpGen.Runtime.COM | 2.2.0-beta | MIT | https://github.com/SharpGenTools/SharpGenTools |
| Microsoft.Windows.SDK.NET | 10.0.19041.55 | MIT | https://github.com/microsoft/CsWinRT |
| WinRT.Runtime | 2.2.0 | MIT | https://github.com/microsoft/CsWinRT |
| TraceEvent | 3.1.16 | MIT | https://github.com/microsoft/perfview |
| Microsoft.Diagnostics.FastSerialization | 2.0 | MIT | https://github.com/microsoft/perfview |
| Microsoft.Diagnostics.NETCore.Client | 0.2.10 | MIT | https://github.com/dotnet/diagnostics |
| Dia2Lib / TraceReloggerLib | unversioned | MIT | https://github.com/microsoft/perfview |
| Microsoft.Data.Sqlite / .Core | 8.0.4 | MIT | https://github.com/dotnet/efcore |
| SQLitePCLRaw core / provider / bundle / lib | 2.1.6 | Apache-2.0 | https://github.com/ericsink/SQLitePCL.raw |
| e_sqlite3 / SQLite | from SQLitePCLRaw 2.1.6 | Public domain | https://sqlite.org/ |
| Microsoft.Extensions.* (see NuGet graph below) | 8.0.x | MIT | https://github.com/dotnet/runtime |
| System.Diagnostics.EventLog | 8.0.1 | MIT | https://github.com/dotnet/runtime |
| System.ServiceProcess.ServiceController | 8.0.0 | MIT | https://github.com/dotnet/runtime |
| Vazirmatn | unversioned static builds | OFL-1.1 | https://github.com/rastikerdar/vazirmatn |
| Poppins | unversioned static builds | OFL-1.1 | https://github.com/itfoundry/Poppins |
| Phosphor Icons | 2020 set | MIT | https://phosphoricons.com/ |

Mono.Posix (`Mono.Posix.NETStandard.dll`, `MonoPosixHelper.dll`, `libMonoPosixHelper.dll`) was removed from `nhlibs` and from the NetworkHelper payload after no managed reference or string reference to it was found in any shipped NetworkHelper assembly.

HidSharp's upstream `NOTICE.txt` attribution (`HIDSharp Copyright 2010-2025 James F. Bellinger`) is preserved as the opening lines of `licenses\APACHE-2.0-HidSharp.txt`. `SQLitePCLRaw-NOTICE.txt` is the upstream `NOTICE.TXT` from SQLitePCLRaw tag `v2.1.6`.

## NuGet package graph (NetworkHelper)

Resolved from `Microsoft.Extensions.Hosting 8.0.1`, `Microsoft.Extensions.Hosting.WindowsServices 8.0.0` and `Microsoft.Data.Sqlite 8.0.4`:

`Microsoft.Data.Sqlite 8.0.4`, `Microsoft.Data.Sqlite.Core 8.0.4`, `Microsoft.Extensions.Configuration 8.0.0`, `Microsoft.Extensions.Configuration.Abstractions 8.0.0`, `Microsoft.Extensions.Configuration.Binder 8.0.2`, `Microsoft.Extensions.Configuration.CommandLine 8.0.0`, `Microsoft.Extensions.Configuration.EnvironmentVariables 8.0.0`, `Microsoft.Extensions.Configuration.FileExtensions 8.0.1`, `Microsoft.Extensions.Configuration.Json 8.0.1`, `Microsoft.Extensions.Configuration.UserSecrets 8.0.1`, `Microsoft.Extensions.DependencyInjection 8.0.1`, `Microsoft.Extensions.DependencyInjection.Abstractions 8.0.2`, `Microsoft.Extensions.Diagnostics 8.0.1`, `Microsoft.Extensions.Diagnostics.Abstractions 8.0.1`, `Microsoft.Extensions.FileProviders.Abstractions 8.0.0`, `Microsoft.Extensions.FileProviders.Physical 8.0.0`, `Microsoft.Extensions.FileSystemGlobbing 8.0.0`, `Microsoft.Extensions.Hosting 8.0.1`, `Microsoft.Extensions.Hosting.Abstractions 8.0.1`, `Microsoft.Extensions.Hosting.WindowsServices 8.0.0`, `Microsoft.Extensions.Logging 8.0.1`, `Microsoft.Extensions.Logging.Abstractions 8.0.2`, `Microsoft.Extensions.Logging.Configuration 8.0.1`, `Microsoft.Extensions.Logging.Console 8.0.1`, `Microsoft.Extensions.Logging.Debug 8.0.1`, `Microsoft.Extensions.Logging.EventLog 8.0.1`, `Microsoft.Extensions.Logging.EventSource 8.0.1`, `Microsoft.Extensions.Options 8.0.2`, `Microsoft.Extensions.Options.ConfigurationExtensions 8.0.0`, `Microsoft.Extensions.Primitives 8.0.0`, `SQLitePCLRaw.bundle_e_sqlite3 2.1.6`, `SQLitePCLRaw.core 2.1.6`, `SQLitePCLRaw.lib.e_sqlite3 2.1.6`, `SQLitePCLRaw.provider.e_sqlite3 2.1.6`, `System.Diagnostics.EventLog 8.0.1`, `System.Memory 4.5.3`, `System.ServiceProcess.ServiceController 8.0.0`.

All are MIT except the four `SQLitePCLRaw.*` packages, which are Apache-2.0. `System.Memory 4.5.3` is resolved but not copied into the payload because the shared framework provides it.

## Components installed by ONYX Setup

| Component | Version | SHA-256 | Signature |
|---|---|---|---|
| FFmpeg ZIP | 8.1.1 | `6F58CE889F59C311410F7D2B18895B33C03456463486F3B1EBC93D97A0F54541` | None (hash pin) |
| ffmpeg.exe | 8.1.1 | `228D7A8556258DE907FDB55F36850078EBC7680B84EC30D84EA02E99BEC1D1EB` | None (hash pin) |
| ffprobe.exe | 8.1.1 | `0FDE260F5ABD35C9CAFD96F594CC76365A780C1B73A90E35B6A3409EA1DB1BF0` | None (hash pin) |
| PawnIO setup | 2.2.0 | `1F519A22E47187F70A1379A48CA604981C4FCF694F4E65B734AAA74A9FBA3032` | Authenticode `O=namazso` |
| .NET 8 Desktop Runtime x64 | 8.0.34 | `37AA8A02ACC1973DDD7E3DE993A02007CCEF26B48FA35B09D087FA8AB4602795` | Authenticode Microsoft |
| WebView2 bootstrapper | Evergreen | No stable hash | Authenticode Microsoft |

## MPL-2.0 exact source tags

| Component | Version | Exact upstream source |
|---|---|---|
| LibreHardwareMonitorLib | 0.9.6 | https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/tree/v0.9.6 |
| RAMSPDToolkit-NDD | 1.4.2 | https://github.com/Blacktempel/RAMSPDToolkit/tree/1.4.2 |
| DiskInfoToolkit | 1.1.2 | https://github.com/Blacktempel/DiskInfoToolkit/tree/1.1.2 |
| BlackSharp.Core | 1.0.7 | https://github.com/Blacktempel/BlackSharp/tree/1.0.7 |

## Upstream license texts shipped in the payload

| File (`licenses\upstream\`) | SHA-256 |
|---|---|
| `Apache-2.0-SQLitePCLRaw.txt` | `CFC7749B96F63BD31C3C42B5C471BF756814053E847C10F3EB003417BC523D30` |
| `dotnet-runtime-THIRD-PARTY-NOTICES.TXT` | `B60B2912DA28EAA6518593C9E2EFB5334EE062D3C42E80D8FDFA806B3DC52977` |
| `Microsoft-WebView2-SDK.txt` | `0AF8F1B807512AAE39C2AC1AA4D0CAE65CABECB6FD554B8439A5162A0D6ECA55` |
| `MIT-BouncyCastle.Cryptography.txt` | `0E01F1549C9022F406392AC2947D32223B7C2E977D21EA2F8C182FDEB4DAE5FD` |
| `MIT-CsWinRT.txt` | `9906940F61B1F0B533FA7D99BAF55178B2808FBE113EA51DFBFAD8572CCD5F2B` |
| `MIT-dotnet-foundation.txt` | `CFC21F5E8BD655AE997EEC916138B707B1D290B83272C02A95C9F821B8C87310` |
| `MIT-NAudio.txt` | `E518E168AF44D37DA3DE236E719C986169E47B46B90E37C1355056175744E037` |
| `MIT-PresentMon.txt` | `4C949341B1893C8C6AD82F7FB4EEDF622CD1FD9C22A9AF8F19B2DAC19D1947B6` |
| `MIT-QRCoder.txt` | `22E4C25E35C416B15F655A62378D964597C15C6C27FE2FF123444491EEC0649B` |
| `MIT-SharpGenTools.txt` | `1CC7ABD1E97575838535484BEF6E4AB14E81681DDF7837672ACEDE5FCA1D4E30` |
| `MIT-Vortice.Windows.txt` | `82BD4E84D144BEBBB519ED05899F0CEAEAF2E0F95160AC32FD8CC388710C76D0` |
| `SQLitePCLRaw-NOTICE.txt` | `485B276B3D2BFAA26DF348E1E5C84DF3648981E09B88531A6A53006F0705C24B` |
| `SQLite-public-domain.txt` | `56F73E72542CE842607BCBAA6BAEFC254AEC8F6B92FF8751170ACDBD37F3E294` |

`MIT-dotnet-foundation.txt` is byte-identical to the license file published by `dotnet/runtime`, `microsoft/perfview` and `dotnet/diagnostics`. `Mono.Posix.NETStandard` 1.0.0's NuGet metadata declared Microsoft .NET library terms; its reference files have now been removed.

## PawnIO corresponding source

| File | SHA-256 |
|---|---|
| `PawnIO-2.2.0-5cdf470.tar.gz` | `f6ccf959ec61619fc2a96a330bd46a05e95532b56b9ca0f1c72dc00286ba7ed1` |
| `PawnPP-e64e4c3.tar.gz` | `f566bbb59bf96b9e41710730d7e07ad44380a48399923b154334886c52588595` |
| `PawnIO.Modules-0.2.11.tar.gz` | `d028aa51c08cf7078b692e2ba7bb2c08d3ca84db5276c6fb381d3ce91a908b23` |

## Fonts and visual assets

- **Poppins:** the shipped font binary embeds `Copyright 2020 The Poppins Project Authors (https://github.com/itfoundry/Poppins)`. `OFL-1.1-Poppins.txt` carries the same copyright line. The upstream repository's current license file carries an older Indian Type Foundry line; the local file is kept because it matches the shipped font.
- **Vazirmatn:** the shipped font embeds `Copyright 2015 The Vazirmatn Project Authors`; the local OFL text matches the upstream license.
- **Phosphor Icons:** MIT notice kept beside the SVG in `web\app\assets\lcd\PHOSPHOR-LICENSE.txt`.
- **Unslop-adapted LCD layout:** attribution, license link and change description in `web\app\assets\lcd\TL_LCD_ASSET_ORIGIN.md` (CC BY 4.0).
- **Lian Li TL LCD preview image:** manufacturer product photograph; no open license identified. Trademark/fair-use review is pending.
- **Manufacturer brand marks:** trademarks of their owners, used for hardware identification.

## Licensing history (maintainer notes)

- **IRANYekanX:** the proprietary font family was removed and replaced with Vazirmatn (OFL-1.1).
- **custom `ffmpeg-capture.exe`:** the `8.1.1-pg-capture2` rebuild was removed with the gfxcapture recording path. The `gfxcapture` filter itself is upstream FFmpeg, not an ONYX patch.
- **upstream license texts:** the per-project upstream license files were added on 2026-12-14 after a binary-only redistribution was found to lack the required copyright and permission notices.
