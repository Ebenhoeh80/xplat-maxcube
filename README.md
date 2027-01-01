<p align="center"><a href="README.de.md">Deutsch</a> · <a href="README.fr.md">Français</a> · <a href="README.es.md">Español</a></p>

<p align="center">
  <img src="assets/branding/png/banner.png" alt="xplat-maxcube banner: a thermostat dial with a flame" width="1280">
</p>

<h1 align="center">xplat-maxcube</h1>

<p align="center">
  <a href="https://github.com/Ebenhoeh80/xplat-maxcube/releases"><img src="https://img.shields.io/github/v/release/Ebenhoeh80/xplat-maxcube" alt="Latest release"></a>
  <a href="https://github.com/Ebenhoeh80/xplat-maxcube/actions/workflows/ci.yml"><img src="https://github.com/Ebenhoeh80/xplat-maxcube/actions/workflows/ci.yml/badge.svg" alt="CI status"></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/License-MIT-yellow.svg" alt="License: MIT"></a>
</p>

<p align="center"><strong>Control your eQ-3 MAX! heating from your own Windows or Linux computer, over your home network, without a cloud account.</strong></p>

---

## What is it?

**xplat-maxcube** is a free desktop app for Windows and Linux. It connects directly to your **eQ-3 MAX! Cube** (the LAN gateway of your MAX! heating system) on your home network. It replaces the former MAX! Local Application and needs no Java, no web browser, no cloud account and no administrator rights.

It is for people with a MAX! heating system at home who want to see and change room temperatures and schedules on their computer.

> **Status:** Community-maintained public release for Windows and Linux. It is unofficial and not affiliated with eQ-3. Windows release archives and executables are currently unsigned; see [Code signing policy](#code-signing-policy).

> **Scope:** This is a local LAN desktop application. It does not provide cloud or remote access, firmware updates, programming of wall thermostats, or support for other heating platforms. Unsupported cases and partially verified hardware behavior are listed below.

## What can it do?

- 🌡️ **Rooms at a glance:** target and measured temperature, valve position, window state and device status
- 🔥 **Change temperatures and modes:** Auto, Permanent or Temporary, with ECO or COMFORT. Every change asks for your confirmation.
- 🗓️ **Weekly schedules:** up to 13 switch points per day, edited on a graphical day bar
- 🏠 **Administration:** rooms, devices, boost, descaling, valves, time zone, NTP and network settings
- Finds your Cube only when you click **Find Cube**
- Optional application log, off by default; export only on click
- Interface in German, English, French, Italian, Dutch, Polish and Spanish (chosen under Settings → Language)

## Quick start

### Windows

1. Download the `win-x64` ZIP from the [latest release](https://github.com/Ebenhoeh80/xplat-maxcube/releases/latest).
2. Unzip it into any folder.
3. Run `MaxCube.UI.Desktop.exe`.
4. Click **Find Cube**, or **Connect** if you have connected before.

If Windows blocks the app, read [Smart App Control](#smart-app-control).

### Linux

1. Install the system libraries once (see [Requirements](#requirements)).
2. Download the `linux-x64` ZIP, unzip it and make the program executable: `chmod +x MaxCube.UI.Desktop`
3. Start it: `./MaxCube.UI.Desktop`. To check for missing libraries first, run `./MaxCube.UI.Desktop --check-linux-deps`.

### From source

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```powershell
git clone https://github.com/Ebenhoeh80/xplat-maxcube.git
cd xplat-maxcube
.\start.cmd
```

On Linux, run `bash start.sh` instead.

### Verify your download

- Compare the SHA-256 checksum with `SHA256SUMS.txt` from the same release:

  ```powershell
  Get-FileHash .\xplat-maxcube-<version>-win-x64.zip -Algorithm SHA256
  ```

- Optionally verify the build provenance attestation with the [GitHub CLI](https://cli.github.com/):

  ```bash
  gh attestation verify xplat-maxcube-<version>-win-x64.zip --repo Ebenhoeh80/xplat-maxcube
  ```

## Requirements

- An **eQ-3 MAX! Cube** (LAN gateway) on the same network as your computer. The app uses TCP port `62910` for control and UDP port `23272` for **Find Cube**.
- **Only one client at a time.** The Cube accepts one connection. Close the MAX! smartphone app before you connect, otherwise the connection fails.
- Windows 10 or newer, or Linux with X11 or Wayland.
- Linux only: install these system libraries, which are not included in the ZIP:

  ```bash
  sudo apt-get update && sudo apt-get install -y libfontconfig1 libx11-6 libxcursor1 libxext6 libxfixes3 libxi6 libxrandr2 libice6 libsm6 libgl1 libvulkan1 xdg-utils
  ```

  `xdg-utils` is only needed to open links. Without it, the app shows the link in the status bar.
- Building from source needs the .NET 10 SDK. The release ZIPs are self-contained and need nothing else.

## Security and privacy

- **Local only.** The app talks to your Cube on your home network. No cloud, no account, no telemetry and no update check.
- **No surprises.** The app does not search the network at startup. The search runs only when you click **Find Cube**. Links open only after you click them.
- **Confirmed writes.** The app sends changes to the Cube only after a fresh reading and your confirmation. Old or offline values cannot be sent.
- **Status stays local.** The Status tab shows the room, type, radio address and serial number of every known device. A screenshot or local diagnostic export can expose device identifiers and personal room names; review it before sharing.
- **Logs stay on your computer.** The log is off by default. The ZIP export is written only when you click export, and it replaces IP addresses, serial numbers, radio addresses and known room and device names with placeholders. The redaction works on patterns, so check the ZIP before you share it.
- **No secrets stored.** The app stores no passwords or tokens. Its data lives in `%LOCALAPPDATA%\MaxCube` on Windows and in `~/.local/share/MaxCube` on Linux.

## What the app deliberately does not do

- **No cloud and no remote access.** eQ-3 announced in 2020 that the MAX! cloud would be discontinued on 01.07.2023. Local operation via the Cube is not affected. The shutdown and the removal of the official app from the stores are not independently confirmed.[^1] Remote access, a product account, a proxy and automatic app updates are deliberately out of scope.
- **No firmware updates.** The Cube's firmware version is shown read-only.
- **No changes without confirmation.** Nothing is sent to the Cube without your explicit confirmation.
- **No programming of wall thermostats.** Their display setting can be read and changed; their schedules cannot.
- **Not every function is confirmed on hardware.** Some effects on the radio devices are only partly verified. See [Hardware verification](docs/en/HARDWARE-VERIFY.md).

## Smart App Control

On Windows 11, Smart App Control (SAC) blocks unknown programs. Unlike SmartScreen, it has no "Run anyway" option. The current releases are **not code-signed yet**, so SAC may block the app. This is not a bug in the app.

**Our advice:** do not turn SAC off just because this app is blocked. Wait for a signed release instead. Details, how to check the SAC state and the Microsoft sources are in [Smart App Control in detail](#smart-app-control-in-detail).

## Smart App Control in detail

**Checking SAC:** open *Windows Security → App & browser control → Smart App Control settings*, or read the registry value `HKLM\SYSTEM\CurrentControlSet\Control\CI\Policy`, `VerifiedAndReputablePolicyState` (`0` = off, `1` = on, `2` = evaluation mode).

**Turning SAC back on:** according to Microsoft's FAQ, recent Windows updates allow SAC to be turned off and on again without a reinstall, in *Windows Security → App & browser control → Smart App Control settings*. Microsoft's known-issue note for KB5127648 says that after the October 2026 update, the switch could be greyed out on devices where SAC was already off. The fix is in KB5127936 (Windows 11 25H2 and 26H2, updates from 28 October 2026) and KB5132061 (24H2, updates from 10 November 2026). Install the current update first.

**Why SAC may stay off:** the FAQ lists managed devices (organisation or developer mode), S mode (turn it off, then reset the PC) and optional diagnostic data turned off (reset or reinstall with diagnostic data enabled).

Windows behaviour changes with updates, so check the current state against the sources: Microsoft Support, *Smart App Control Frequently Asked Questions*; Microsoft Support, *October 13, 2026—KB5127648 (OS Builds 26300.9711, 26200.9711 and 26100.9711)*, known issue *You might be unable to turn on Smart App Control*.

## Documentation

| Document | What it is for |
| :--- | :--- |
| [Documentation index](docs/README.md) | Architecture, API, operations, security and engineering documents |
| [CHANGELOG.md](CHANGELOG.md) | What changed in each release |
| [Releases](https://github.com/Ebenhoeh80/xplat-maxcube/releases) | Downloads and checksums |
| [Troubleshooting](docs/en/TROUBLESHOOTING.md) | Common problems and what they mean |
| [Hardware verification](docs/en/HARDWARE-VERIFY.md) | Which functions were tested on a real Cube |
| [Release Gate 1.1.5](docs/en/RELEASE_GATE_1.1.5.md) | Four-perspective release readiness and live evidence |
| [Security](docs/en/SECURITY.md) | Security and privacy details |
| [Architecture](docs/en/ARCHITECTURE.md) | How the app is built (for developers) |
| [Lessons Learned](docs/en/LESSONS_LEARNED.md) | Engineering lessons and open decisions |
| [Development](docs/en/DEVELOPMENT.md) | Building, tests and conventions |
| [Contributing](CONTRIBUTING.md) | How to contribute |

## Code signing policy

Code signing is **planned, not active**. An application for free code signing for open-source projects through the SignPath Foundation is in preparation; its status is tracked in [CHANGELOG.md](CHANGELOG.md). Until a signed release is published, all release archives and executables are **unsigned**. This section will be completed with the signing origin, team roles and privacy policy once signing is active.

## License and contributing

Ideas and feedback are welcome in [Discussions → Ideas](https://github.com/Ebenhoeh80/xplat-maxcube/discussions/categories/ideas). Please see [CONTRIBUTING.md](CONTRIBUTING.md) first. Do not add cloud functions, firmware writing or unconfirmed Cube write commands.

The app is released under the [MIT License](LICENSE). The decompiled and extracted artefacts of the eQ-3 MAX! Local Application are not part of this repository and remain under their original licence terms.

## Support

For issue preparation, diagnostic data and security-sensitive reports, see [SUPPORT.md](SUPPORT.md) and [SECURITY.md](SECURITY.md).

I develop and maintain this project in my spare time and pay the running costs myself: my time, electricity, tools and IT equipment.

Sponsoring is voluntary and does not buy support, features or response times. Every contribution, however small, helps. Thank you!

- [GitHub Sponsors](https://github.com/sponsors/Ebenhoeh80)
- [PayPal](https://www.paypal.com/pool/9p84qTHCFr?sr=wccr)
- [Buy Me a Coffee](https://buymeacoffee.com/daneben)

**Author:** Ebenhoeh80 · **Project:** <https://github.com/Ebenhoeh80/xplat-maxcube>

[^1]: eQ-3 press release, 01.07.2020 (Leer): "Vom smarten Heizen zum smarten Wohnen", <https://www.eq-3.de/presse/detail/vom-smarten-heizen-zum-smarten-wohnen-jetzt-g%C3%BCnstig-von-max-auf-homematic-ip-umsteigen.html>
