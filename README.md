<p align="center">
  <img src="assets/logo/onyx-logo.png" width="120" alt="ONYX logo">
</p>

<h1 align="center">ONYX</h1>

<p align="center">
  <strong>Your gaming PC, under control.</strong><br>
  Hardware tuning, RGB and LCD lighting, performance monitoring, recording and Telegram automation in one Windows app.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/platform-Windows%2010%2F11%20x64-0078D4" alt="Platform: Windows 10/11 x64">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-22c55e" alt="License: MIT"></a>
  <a href="https://github.com/Mamad-GZ/ONYX/releases"><img src="https://img.shields.io/badge/download-latest%20release-6734ff" alt="Download the latest release"></a>
</p>

---

ONYX brings the tools you use to tune, monitor and control your gaming PC into a single polished app. Adjust your GPU and fans, personalize your lighting, watch performance live, capture the moments that matter and manage power - from your desktop or from Telegram.

ONYX is completely free to use. All features are available to everyone, with no subscriptions, account tiers, or activation required.

## Features

### Gaming and performance
- **Gaming Mode** - one switch applies a complete gaming profile: Windows tweaks, hardware optimization and internet optimization. It reverts when you stop, while your permanent settings stay separate and always applied.
- **Frame Lock** - per-game FPS limits applied live by ONYX's built-in engine, with no external limiter. Anti-cheat and 32-bit games are capped the next time they launch.
- **Ping Stability** - holds back background uploads while you play so your ping stays steady. Your game, its launcher and its anti-cheat are never throttled, and downloads are not limited.

### Hardware and lighting
- **GPU Tuning** - Smart Undervolt, Smart VRAM Overclock and Smart Fan Curve scans for NVIDIA and AMD cards, with stability checks and real measurements. Your chosen profile is re-applied at every launch.
- **Fan Control** - temperature-based curves for every fan (SuperIO, AIO and GPU), with profiles, fan identification, rescan, spin-up/down timing and a lock that prevents automatic and manual control from fighting.
- **RGB and LCD** - motherboard, ARGB header and RAM lighting with effect packs, custom effects, LCD screens (Lian Li, TL, LC3, DeepCool), Strimer+ support and a live device preview. Lights are turned off when ONYX closes.

### Monitoring, overlay and capture
- **Monitoring** - live CPU, GPU, memory and network stats, per-game performance history, data usage and Telegram alerts when temperature, RAM or disk thresholds are exceeded.
- **Overlay** - an in-game HUD for FPS, temperatures, network and media in borderless and windowed games, with no code injection. An optional RTSS mode (beta) covers exclusive fullscreen.
- **Recorder** - screen, window or region recording with Smart Replay, quality presets, webcam, a screenshot hotkey and one-click sharing to Telegram.

### Automation and system
- **Telegram bot** - pair your PC with a Telegram bot, then run power actions, check status and change RGB from your phone.
- **Power and Sleep** - sleep, hibernate, shut down or restart now or on a schedule, with auto-shutdown rules, energy usage and cost tracking, and wake timers.
- **Dashboard and Settings** - live status, your active profile and quick toggles in one place; menu visibility, language, start with Windows, theme and display scale in Settings.

## Screenshots

| | |
|:--:|:--:|
| <img src="assets/screenshots/dashboard.webp" alt="Dashboard"><br>**Dashboard**<br><sub>Live CPU, GPU, memory and network status, the Gaming Mode switch, the active profile and quick controls.</sub> | <img src="assets/screenshots/gaming.webp" alt="Gaming Mode"><br>**Gaming Mode**<br><sub>One profile for Windows tweaks plus hardware and internet optimization, with permanent settings kept separate.</sub> |
| <img src="assets/screenshots/gpu-tuning.webp" alt="GPU tuning"><br>**GPU Tuning**<br><sub>Smart Undervolt, Smart VRAM Overclock and Smart Fan Curve scans with stability checks and real measurements.</sub> | <img src="assets/screenshots/power-sleep.webp" alt="Power & Sleep"><br>**Power & Sleep**<br><sub>Power actions, auto shutdown, live energy use and cost tracking, sleep/wake and scheduled wake.</sub> |
| <img src="assets/screenshots/fan-control.webp" alt="Fan control"><br>**Fan Control**<br><sub>Temperature-based curves for every fan with profiles, identify, rescan and spin-up/down timing.</sub> | <img src="assets/screenshots/monitoring.webp" alt="Monitoring"><br>**Monitoring**<br><sub>Live stats, per-game history and Telegram alert thresholds for GPU/CPU temperature, RAM and disk space.</sub> |
| <img src="assets/screenshots/frame-lock.webp" alt="Frame Lock"><br>**Frame Lock**<br><sub>Per-game FPS caps applied live by the built-in engine, with presets or a custom limit.</sub> | <img src="assets/screenshots/ping-stability.webp" alt="Ping stability"><br>**Ping Stability**<br><sub>Holds back background uploads while you play so ping stays steady; games, launchers and anti-cheat are exempt.</sub> |
| <img src="assets/screenshots/overlay.webp" alt="Overlay"><br>**Overlay**<br><sub>In-game HUD settings, show/hide and edit hotkeys, and the optional RTSS mode for fullscreen games.</sub> | <img src="assets/screenshots/lighting.webp" alt="RGB lighting"><br>**RGB**<br><sub>Motherboard, ARGB header and RAM effects with a live device preview, color, speed and brightness.</sub> |
| <img src="assets/screenshots/recorder.webp" alt="Recorder"><br>**Recorder**<br><sub>Recording and Smart Replay with quality presets, webcam, hotkeys and Telegram sharing.</sub> | <img src="assets/screenshots/settings.webp" alt="Settings"><br>**Settings**<br><sub>Menu sections, language, startup, theme, display scale and the update panel.</sub> |

## System Requirements

- **Windows 10 (version 1809 or newer) or Windows 11**, 64-bit.
- **Administrator rights** - ONYX needs them for hardware, driver and system access.
- **Internet access during setup** if a required component is missing - the setup downloads it automatically.
- **An NVIDIA or AMD graphics card with a current driver** for GPU tuning. RGB, LCD and fan features depend on your hardware.

No manual dependency installation is needed: the setup installs the Microsoft runtimes ONYX uses (including the x64 .NET 8 Desktop Runtime when missing) and components such as PawnIO when required. The main ONYX application is self-contained; its background helper components use the shared .NET 8 runtime.

## Installation

1. Download **`ONYX-Installer-x64.exe`** from the [latest GitHub release](https://github.com/Mamad-GZ/ONYX/releases).
2. Run it and approve the Administrator prompt.
3. Let the setup finish - it installs ONYX and any required components - then launch ONYX from the final page, the Start Menu or the desktop shortcut.

ONYX installs to `Program Files\ONYX` by default. To remove it, use Windows **Apps & features**.

## Automatic Updates

ONYX keeps itself up to date. It checks for a newer signed release, downloads and verifies it, and applies it with a transactional updater that rolls back if anything fails. Already-installed components are reused. You can also check for updates manually in **Settings ▸ Update**.

## License

ONYX's original code is released under the [MIT License](LICENSE).

Third-party components included with ONYX or installed by its setup remain under their own licenses. The component and license overview is [Build/vendor/VENDOR-LICENSES.md](Build/vendor/VENDOR-LICENSES.md); detailed versions, hashes, NuGet packages and source tags are in [Build/deps/DEPENDENCIES-MANIFEST.md](Build/deps/DEPENDENCIES-MANIFEST.md). The license texts also ship in the `licenses` folder of an installed copy.

## Support

- **Bugs, questions and feature requests:** [GitHub Issues](https://github.com/Mamad-GZ/ONYX/issues).
- **Security vulnerabilities:** report them privately as described in [SECURITY.md](SECURITY.md) - never in a public issue.

---

<p align="center"><sub>Building ONYX yourself? See <a href="BUILD.ME">BUILD.ME</a> for prerequisites, build commands and release documentation.</sub></p>

<p align="center"><sub>© 2026 Mohammad Reza. See <a href="LICENSE">LICENSE</a> for licensing.</sub></p>
