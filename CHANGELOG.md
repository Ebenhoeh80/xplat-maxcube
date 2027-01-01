# Changelog

[English](CHANGELOG.md) · [Deutsch](CHANGELOG.de.md)

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.1.5] - 2027-01-01

### Fixed

- **Weekly-program boundaries are validated as 5-minute resize operations.** Quick ±5 actions and drag moves now reject duplicate boundaries, preserve the fixed 00:00 end point, and remain constrained to the 13-point day limit.

### Documentation

- Added a professional API/Lessons-Learned documentation pass for C# application interfaces, Cube protocol boundaries, evidence levels and engineering failure mitigation.

### Tests and verification

- 640/640 solution tests passed: 67 Domain, 114 Application, 208 Protocol, 84 Infrastructure and 167 UI tests.
- Added positive and negative resize regressions for duplicate boundaries and 23:55/00:00 wrap protection.
- Live readback 2027-01-01 confirmed 6 rooms/9 devices and a reversible setpoint change/restoration.

### Release gate

- Four-perspective candidate gate: [RELEASE_GATE_1.1.5.md](docs/RELEASE_GATE_1.1.5.md).
- Public release remains subject to final CI, publish, checksum/attestation and post-readback.

## [1.1.4] - 2026-12-19

### Added

- **Device status in the Status tab.** All devices known from cube metadata are listed with room, type, address, serial, state, radio state, and battery hint, independently of the device-structure selection.

### Fixed

- **The Rooms tab now shows devices of the selected room.** Its device list uses a room-bound collection instead of the device-structure selection, so a thermostat or wall thermostat no longer appears under the wrong room.

### Tests and verification

- 638/638 solution tests passed; 165/165 UI tests passed.
- Build 0 warnings / 0 errors, `dotnet format --verify-no-changes` passed, `--selfcheck` OK.

## [1.1.3] - 2026-12-18

### Fixed

- **Remembered Cube metadata can be restored when live M metadata is missing.** A serial-bound cache layout is accepted only for an empty live `M:` state, verified by metadata round-trip, and sent once as numbered metadata blocks. Partial block failures are reported; no reset or device deletion is performed.
- **The live target fallback follows a readable weekly programme.** When `L:` mode is missing, a valid C programme supplies the target temperature. Without a programme, unknown targets remain unknown instead of being invented.

### Tests and verification

- 634/634 solution tests passed, 84/84 infrastructure tests passed.
- Live hardware verification restored 6 rooms and 9 devices and later returned live schedules and thermostat values, including Esszimmer and wall thermostats.
- No reset, reboot or device deletion was sent.

## [1.1.2] - 2026-12-18

### Fixed

- **Bare `M:` metadata is no longer a connection failure.** A literal `M:` line is now interpreted as “no metadata”; malformed forms such as `M:,` remain rejected and already received metadata blocks are preserved.
- **The last known rooms and devices are restored when metadata is empty.** `CubeGateway` applies a cache snapshot only for the serial reported by `H:`, in an empty aggregate, and keeps structural writes blocked because `_sessionMetadata` remains absent.
- **Cache failures cannot erase the remembered snapshot.** An unavailable cache leaves the live connection usable and is not persisted as an empty Cube snapshot.
- **Cache restore is validated before mutation.** Serial mismatch, duplicate room or device ids, room-limit overflow and an already populated target are rejected before the aggregate is changed.

### Tests and verification

- Added Gateway, snapshot, cache-unavailable and structure-write regressions.
- Build 0 warnings / 0 errors; 633/633 tests green; `dotnet format --verify-no-changes` green; `--selfcheck` reports SQLite OK.
- Read-only hardware verification connected successfully and restored 6 rooms and 9 devices from the temporary cache copy; no cube configuration or write command was sent.

## [1.1.1] - 2026-12-06

### Added

- Tests: `HeaderUxTests` covers the port field width (headless, German, Spanish and French), the arrow keys, the default Connect button, the host and port labels, the symbol button names, the tooltips, the port hint and the colour contrast of the theme resources.

### Changed

- Port field in the header: minimum width 130 instead of a fixed 110, no spinner buttons, typing and arrow keys still work. Values outside 1 to 65535 show a localized hint and keep "Connect" blocked by the existing check.
- "Connect" is the default button: Enter in the host or port field runs it.
- Tooltips for "Load cache" (reads the local cache, does not connect) and "Last endpoint" (sets host and port only, does not connect). "Use" says that it sets the port to 62910. The connect help text states the same.
- The discovery text wraps on narrow windows.
- Contrast: grey and orange texts reach at least 4.5:1 (WCAG) on light and dark backgrounds. They now use theme resources instead of fixed colours; the error title follows the same rule.
- Screen readers: symbol buttons (?, arrows, +/−, ✕, drag handle) have names; host and port are labelled.

### Fixed

- Status and discovery texts shown before the first action are localized. Previously they stayed German after a language switch until the first action.

### Documentation

- RUNBOOK (EN/DE): port field range, the hint, "Last endpoint" and the Enter behaviour.

## [1.1.0] - 2026-12-06

### Added

- Spanish (`es`) user interface. The complete interface, error messages and hints are translated and can be selected under Settings → Language. MAX!, eQ-3, Cube and the device names stay unchanged. Any text that is still missing shows the English version.
- Release workflow: optional code signing of the Windows executable through SignPath. It runs only when the repository variables `SIGNPATH_ORGANIZATION_ID`, `SIGNPATH_PROJECT_SLUG`, `SIGNPATH_POLICY_SLUG` and the secret `SIGNPATH_API_TOKEN` are set. Without them, the packages stay unsigned as before. The workflow checks the executable's signature after signing and fails if it is not valid.
- Release archives get a GitHub build provenance attestation; verify with `gh attestation verify`.
- README (EN/DE) and operations docs: Smart App Control (SAC) and how to check downloads (SHA-256, attestation), plus a "Code signing policy" section. Code signing is **planned, not active**: current releases are unsigned, and SAC can block them.
- `start.cmd` prints the version from `Directory.Build.props` and the short commit before it builds. If the checkout is behind `origin/main`, it prints a warning and keeps starting.
- Tests: `VersionConsistencyTests` checks the current version references in README, RUNBOOK and DEVELOPMENT (EN/DE) against `Directory.Build.props`. A negative test proves that a stale reference is reported.

### Changed

- Missing translations now fall back to English (previously German). Existing texts are unchanged.

### Documentation

- Documentation: language lists in all README versions now include Spanish.
- Documentation: README brought up to 1.0.0; privacy cleanup of the documentation (RF addresses, serial numbers and room names replaced with placeholders).
- Documentation: current version references in `docs/en/RUNBOOK.md` and in both DATABASE files corrected (0.8.3 → 1.0.0; the DATABASE value is marked as an example). Release checklist added to both DEVELOPMENT files.
- Documentation: cloud statement aligned to the sourced facts in all documents and in the in-app "Deliberately not included" text (six languages): eQ-3 announced in 2020 that the MAX! cloud would be discontinued on 01.07.2023; local operation is not affected; the shutdown and the removal of the official app from the stores are not independently confirmed.
- Documentation: README redesigned, cloud statement sourced. The shutdown of the MAX! cloud is documented as an announcement from 2020 (shutdown on 1 July 2023) with sources; its execution is not independently confirmed. The internal version history has been removed from the README.
- Documentation: Smart App Control. The README no longer claims that SAC can only be turned on again with a reinstall. Per Microsoft's FAQ and the KB5127648 known-issue note, supported devices with current updates can turn it on again without one. Exclusions (managed devices, S mode, diagnostic data) and sources are in README.md and README.de.md.
- Documentation language rule: English is primary and German is the complete counterpart, as set by the global policy. `docs/INDEX.md` and `docs/en/INDEX.md` now state which file is which version. No document content changed.
- Documentation: sponsoring as its own section in the README (EN/DE), placed after the license section.
- Documentation: README in English (primary), German, French and Spanish, with a language bar at the top of each file.

### Fixed

- Log export is redacted by default. IP addresses, serial numbers and radio addresses are replaced with `[IP]`, `[SERIAL]` and `[RF]` in the exported ZIP; known names are replaced as before. Six-digit uppercase hex tokens are also replaced, so unrelated tokens of that shape are redacted too. `LogExportOptions.RedactPersonalData` remains and can be set to `false` in code.
- The IPv4 check for network settings rejects leading zeros (for example `001.2.3.4`, `010.0.0.1`). `0.0.0.0` and `255.255.255.255` remain valid.

## [1.0.0] - 2026-12-05

### Added

- Single-device setpoint: `SetDeviceTemperatureAsync` sends one heating thermostat a frame with flag 00 (no room flag), the manual mode bit and the temperature in byte 10. Room commands are unchanged. Evidence: `BEOBACHTUNG` from a live test on 2026-12-04/05 (sample of 2, no neighbour change observed); confidence medium, not repeated on hardware.
- App icon: thermostat dial with a flame, used for the window, the tray, the taskbar and the Windows executable. The SVG source lives in `assets/icon/`; the Windows build embeds a multi-size `.ico`.

### Changed

- The cube session is opened only when needed. It closes after 60 s without a command or connect (`CubeConnectionOptions.IdleDisconnectTimeout`, configurable). A command on a closed session connects on demand to the same endpoint. The cube allows only one TCP session, so a permanently open session can block other clients. Decision and rationale: `docs/en/ARCHITECTURE.md`, ADR-13. No hardware test was performed.
- A device whose `L:` block lacks the Initialized bit is shown as "Connection lost" (new `DeviceStateInfo.LinkLost`). Its block no longer sets setpoint, mode or temperature of its room.
- Three or more devices losing their connection in the same `l:` refresh raise one warning. The app does not reset the cube automatically.
- The tray icon uses the app icon, simplified for 16 px.

### Fixed

- Windows window and tray icon showed the default .NET icon. The embedded multi-size `app-icon.ico` is now used.
- `start.cmd` starts the app's own exe `MaxCube.UI.Desktop.exe` instead of the DLL through the dotnet host, so the process shows the app icon.
- The version is set once in `Directory.Build.props` (1.0.0); a test checks that the window title and assembly version match it.

### Verification

- Hardware-free tests cover the frame bytes of the single-device command, the link-loss state and room values, the device-only write path, the mass-event threshold, the icon loading and the version check. No hardware write test was performed for this release.
- Build with 0 warnings / 0 errors and 596/596 hardware-free tests green (Domain 67, Application 104, Protocol 205, Infrastructure 77, UI 143) on the SDK 10.0.404. The desktop build was checked as a fresh self-contained publish.

## [0.9.0-a] - 2026-12-05

### Added

- App icon: thermostat dial with a flame. The SVG source lives in `assets/icon/`, with PNG exports from 16 to 256 px and a multi-size Windows `.ico`. The icon is used for the window, the tray, the taskbar and the Windows executable. No functional change.
- Single-device setpoint: `SetDeviceTemperatureAsync` sends one heating thermostat a frame with flag 00 (no room flag), the manual mode bit and the temperature in byte 10. Room commands are unchanged. Evidence: `BEOBACHTUNG` from a live test on 2026-12-04/05 (sample of 2, no neighbour change observed); confidence medium, not repeated on hardware.

### Changed

- Tray icon uses the app icon instead of a generated orange dot. The icon is simplified for 16 px: thicker ring, no dot, simpler flame.
- The cube session is opened only when needed. It closes after 60 s without a command or connect (`CubeConnectionOptions.IdleDisconnectTimeout`, configurable). The watchdog (`l:` polling, keepalive) runs only while the session is open. A command on a closed session connects on demand to the same endpoint; connection errors are reported as before. The cube allows only one TCP session, so a permanently open session can block other clients. Decision and rationale: `docs/en/ARCHITECTURE.md`, ADR-13. No hardware test was performed.
- A device whose `L:` block lacks the Initialized bit is shown as "Connection lost" (new `DeviceStateInfo.LinkLost`). Its block no longer sets setpoint, mode or temperature of its room; before, such a block could appear as automatic at 0 °C.
- Three or more devices losing their connection in the same `l:` refresh raise one warning. The app does not reset the cube automatically.

### Fixed

- Window and tray icon on Windows showed the default .NET icon instead of the app icon. Cause: the PNG was converted to an icon through a bitmap fallback without size selection. Windows now uses the embedded multi-size `app-icon.ico`. The desktop self-check loads both app icons through the real loader.
- `start.cmd` started the DLL through the dotnet host, so the process showed the .NET icon. It now starts the app's own exe `MaxCube.UI.Desktop.exe` (with app icon); a test checks this.
- Version bumped to `0.9.0-a` so that a build can be told apart from 0.9.0. The version is set once in `Directory.Build.props`; a test checks that the window title and assembly version match it.

### Verification

- Hardware-free tests cover the frame bytes of the single-device command, the link-loss state and room values, the device-only write path, and the mass-event threshold. No hardware write test was performed for this change.
- Release build with 0 warnings / 0 errors and 577/577 hardware-free tests green (Domain 67, Application 100, Protocol 201, Infrastructure 73, UI 136). `dotnet format --verify-no-changes` clean. Run under WSL2 (Debian 13, .NET 10). No hardware write test was performed.

## [0.8.3] - 2026-11-27

### Fixed

- Explicit actions now log their real action name (for example "Connect" or "Find Cube") instead of the failure prefix; without an explicit name a neutral "Action started." is written. The silent Cube-tab read no longer ends with a generic "Action completed." when a section failed. Exception logs now include inner exceptions, so a UDP timeout can be distinguished from a discarded response.
- UDP network configuration reads now follow the original client's `assertNotConnected()` rule: the TCP session is closed before the `c` request and restored in a `finally` block on success, failure or cancellation. Within each 2 s receive window, malformed datagrams no longer consume the attempt; the original client likewise keeps receiving until a valid answer arrives. The original requirement is code evidence; whether this cube rejects UDP while TCP is active remains `UNKNOWN` without a hardware test.

### Verification

- Build with 0 warnings / 0 errors and 564/564 hardware-free tests green on Windows and Debian 13 (WSL2) — Domain 64, Application 92, Protocol 200, Infrastructure 72, UI 136. `dotnet format --verify-no-changes`, the NuGet vulnerability audit and YAML parsing of both workflows are green; `--selfcheck` reports `OK` at 0.8.3 in debug and self-contained outputs on both systems. Six new regression tests cover action names, inner causes, no false success after a quiet failure, UDP reads without TCP with reconnect on success and failure, and malformed-datagram retry. No hardware write test was performed; the exact UDP root cause remains `UNKNOWN`.

## [0.8.2] - 2026-11-27

### Fixed

- Explicit actions no longer run while the silent Cube-tab read is reloading the connection. `IsCubeAutoReading` disables admin commands and guards `RunAsync`, closing the short window in which `_current` is null during `ReloadAsync` (the logged `InvalidOperationException` pattern). The UDP port gate serialises discovery, network configuration and reboot on the fixed local port 23272; a bind error is now reported as `CubeCommunicationFailedException` instead of a raw `SocketException`.
- Logs now record the start of each explicit action, the exception type plus detail (`SocketError`/native code for socket failures), and a warning for each failed section of the automatic read. Previously the customer log contained only the type name, which made the two 11:48 errors impossible to attribute.

### Verification

- Build with 0 warnings / 0 errors and 558/558 hardware-free tests green — Domain 64, Application 90, Protocol 200, Infrastructure 71, UI 133; `dotnet format --verify-no-changes` green on Windows and Debian 13 (WSL2); `--selfcheck` `OK` at 0.8.2 on both systems. New tests cover parallel UDP reads, a port conflict wrapped as `CubeCommunicationFailedException`, admin commands blocked during the silent read, and exception detail in the log. The exact user clicks remain `UNKNOWN` because the original log had no stack trace; the race itself is proven by code and regression tests. No hardware write test was performed.

## [0.8.1] - 2026-11-27

### Fixed

- The `Temporary` end-date picker in the rooms and house tabs showed `System.InvalidCastException: Could not convert '…' (System.DateTime) to 'System.Nullable`1[System.DateTimeOffset]'`. Avalonia 12's `DatePicker.SelectedDate` is a `DateTimeOffset?`, but `TemporaryEndDate` was exposed as `DateTime?`. The property is now a `DateTimeOffset?` (date part; the time and offset are preserved). A headless test renders the real window, checks that the picker has no validation error and that a picked date is written back.

### Verification

- Build with 0 warnings / 0 errors and 554/554 hardware-free tests green — Domain 64, Application 90, Protocol 200, Infrastructure 69, UI 131; `dotnet format --verify-no-changes` green.

## [0.8.0] - 2026-11-27

### Added

- `Temporary` mode now accepts a free date and end time in the room and house tabs. The wire protocol still rounds to 30-minute boundaries; the old fixed `1 h` labels were replaced by neutral end-time labels in all six languages.
- Weekly-programme switch points can be moved by dragging their handle onto the day bar. The drop snaps to 5 minutes, restores chronological order, keeps `00:00` as the final point and validates the 13-point limit; invalid drops leave the profile unchanged. The quick-edit buttons remain clickable.
- Wake-up (`z:`) is available as an explicitly confirmed action for the room selected in the configuration tab. It goes through the normal write gate and audit log and is never embedded in other write paths. `A:` confirms only that the Cube accepted the command, not its effect on devices.
- Release archives are accompanied by `SHA256SUMS.txt`, generated by the release workflow and shown in its step summary. These are plain checksums, not a signature claim.

### Changed

- The weekly, configuration/maintenance/wake-up and device/structure tabs keep independent room selections; copy commands use the source room of their own tab, and dirty state is tracked per tab.
- `*.cs` files and `.editorconfig` enforce LF line endings so `dotnet format --verify-no-changes` gives the same result on Windows and Debian. Whitespace findings in existing protocol sources/tests were corrected.
- Wake-up now uses the same write gate (`!IsStale` and a live config read) as the other configuration commands; a regression test covers cached/stale state.

### Verification

- Build with 0 warnings / 0 errors and 553/553 hardware-free tests green on Windows 10 and Debian 13 (WSL2) - Domain 64, Application 90, Protocol 200, Infrastructure 69, UI 130. `dotnet format --verify-no-changes`, NuGet vulnerability audit and YAML parsing of both workflows were green; `--selfcheck` reported `OK` at 0.8.0 on both systems and in both self-contained publish outputs. No hardware write test was added for wake-up: `WakeupCommand` is only available through the explicit, confirmed user action.

## [0.7.0] - 2026-11-27

### Added

- Audit entries now carry a language-neutral source tag: `[user]` for user actions,
  `[session]` for connect/disconnect, `[reconnect]` for a successful reconnect and `[system]`
  for handled structural failures. The diagnostic report additionally lists the last
  connection, the last unreachable event and the last successful reconnect. The new retention
  label and hint are translated into all six supported languages.
  Benutzeraktionen, `[session]` für Verbinden/Trennen, `[reconnect]` für eine erfolgreiche
  Wiederverbindung und `[system]` für behandelte Strukturfehler. Der Diagnosebericht nennt
  zusätzlich die letzte Verbindung, den letzten `Unreachable`-Zeitpunkt und die letzte
  erfolgreiche Wiederverbindung. Die neuen Aufbewahrungstexte sind in allen sechs Sprachen
  übersetzt.

### Changed

- `audit.retentionDays` is a new setting in the Settings tab (1..365 days, default 30).
  On startup, entries older than the cutoff are removed with a parameterised
  `DELETE FROM audit_log ... julianday(at) < julianday($cutoff)`; no schema migration is needed.
  The read limit remains 500 entries in the API and 100 in the UI. This replaces the earlier
  manual deletion procedure; the documented diagnosis remains local and unsent.
  Tage, Default 30). Beim Start werden Einträge vor der Grenze mit einem parametrisierten
  `DELETE FROM audit_log ... julianday(at) < julianday($cutoff)` entfernt; eine
  Schema-Migration ist nicht nötig. Das Leselimit bleibt 500 Einträge in der API und 100 in der
  UI. Damit entfällt das bisherige manuelle Löschen; die Diagnose bleibt lokal und wird nicht
  versendet.

### Verification

- Build with 0 warnings / 0 errors; 529/529 tests green on Windows and Debian 13
  (WSL2) — Domain 64, Application 86, Protocol 198, Infrastructure 68, UI 113 — and
  `--selfcheck` `OK` at version 0.7.0. New regression tests cover source tags, cutoff-based
  deletion, clamping of the retention window, reconnect timestamps in the diagnostic report
  and persistence of the new setting. The read-only opt-in hardware regression remained green.
  (Domain 64, Application 86, Protocol 198, Infrastructure 68, UI 113), `--selfcheck` `OK` mit
  Version 0.7.0. Neue Regressionstests decken Quell-Tags, Löschen an der Altersgrenze,
  Begrenzung des Aufbewahrungsfensters, Reconnect-Zeitpunkte im Diagnosebericht und das
  Persistieren der neuen Einstellung ab. Der rein lesende opt-in Hardwaretest blieb grün.

## [0.6.9] - 2026-11-27

### Changed

- All Avalonia packages were upgraded together to 12.2.0 (UI, Desktop, Themes and
  headless tests). The XAML still uses reflection bindings (`x:CompileBindings="False"`);
  `Watermark` was replaced by `PlaceholderText`. UI tests now use xUnit v3 with
  `xunit.runner.visualstudio` 3.1.5, so they remain discoverable by `dotnet test` and still
  produce TRX artifacts (no `MTP0001` warning). Reason: the open Dependabot PRs #8 and #10
  were not mergeable individually (AVLN2100 / `TypeLoadException` in the headless test host).
  The initial residual risk (real desktop rendering and real hardware not verified) was closed
  later in this sweep; see the verification entry below.
  XAML nutzt weiterhin Reflection-Bindings (`x:CompileBindings="False"`), `Watermark` wurde durch
  `PlaceholderText` ersetzt. Die UI-Tests laufen auf xUnit v3 mit `xunit.runner.visualstudio`
  3.1.5; dadurch bleiben sie unter `dotnet test` auffindbar und schreiben weiterhin TRX-Artefakte
  (ohne `MTP0001`-Warnung). Grund: die offenen Dependabot-PRs #8 und #10 waren einzeln nicht
  mergebar (AVLN2100 bzw. `TypeLoadException` im Headless-Testhost). Das anfängliche Restrisiko
  (echte Desktop-Darstellung und echte Hardware ungeprüft) wurde später im selben Sweep
  geschlossen; siehe den Verifikations-Eintrag unten.

### Fixed

- `WriteNetworkConfigurationAsync` now passes through `RequireOnline()` and the
  `OperationGate` like every other write path. The audit entry uses the lease token so
  `CancelActiveOperation()` also takes effect after a successful UDP write
  (`CubeApplicationService.Admin.cs:838-861`).
  `RequireOnline()` und das `OperationGate`. Der Audit-Eintrag nutzt den Lease-Token, damit
  `CancelActiveOperation()` auch nach einem erfolgreichen UDP-Schreiben wirkt
  (`CubeApplicationService.Admin.cs:838-861`).
- The batching `CancellationTokenSource` is disposed after cancellation and on
  `DisposeAsync`; previously one CTS remained per temperature window.
  zuvor blieb pro Temperaturfenster ein CTS zurück.
- `FileAppLog.Cleanup` now holds the same file lock as writing, reading and exporting, so
  a daily log can no longer be deleted during an append.
  Tageslog kann nicht mehr während eines Appends gelöscht werden.
- A throwing `StateChanged` subscriber no longer terminates the process (`async void`);
  the error is reported as a localised warning.
  Fehler erscheint als lokalisierte Warnung.
- Outdated test counts (488/488, 442/442), the version in `README.de.md` and stale
  `file:line` references were corrected.
  `Datei:Zeile`-Verweise wurden korrigiert.
- Twelve low-risk sweep findings were fixed: three broken `../README.md` links in `docs/en/`
  now point to `../../README.md`; stale `file:line` references in DEVELOPMENT, API,
  TROUBLESHOOTING and `README.de.md` match the current code again; current-state version
  references in both DEVELOPMENT files, ARCHITECTURE/DATABASE and the RUNBOOKs read 0.6.9;
  the EN index back-link and the untranslated comment lines were corrected; the `RelayCommand`
  inventory is 62 and the
  translation-completeness test is named exactly; two German typos (`local` to `lokal`,
  `Geleste` to `Gelesene`) were removed.
  zeigen jetzt auf `../../README.md`; veraltete `Datei:Zeile`-Verweise in DEVELOPMENT, API,
  TROUBLESHOOTING und `README.de.md` passen wieder zum Code; Versionsangaben zum Ist-Zustand in
  beiden DEVELOPMENT-Dateien, in ARCHITECTURE/DATABASE und in den RUNBOOKs lauten 0.6.9; der
  EN-Index-Rücklink und die unübersetzten Kommentarzeilen wurden korrigiert; das
  `RelayCommand`-Inventar beträgt 62 und der
  Übersetzungsvollständigkeitstest ist namentlich benannt; zwei deutsche Tippfehler
  (`local` zu `lokal`, `Geleste` zu `Gelesene`) wurden entfernt.

### Verification

- Build with 0 warnings / 0 errors; 519/519 tests green on Windows and Debian 13
  (WSL2) — Domain 64, Application 84, Protocol 198, Infrastructure 66, UI 107 — and
  `--selfcheck` `OK`. New regression tests cover the offline lock and cancellation of the
  network write path, log retention and a throwing `StateChanged` subscriber. With the
  user-released endpoint `<cube-ip>:62910` (HA integration disabled), the read-only opt-in
  hardware test `Hardware_disconnect_releases_the_only_cube_session` also passed 1/1. After
  installing `Microsoft.WindowsDesktop.App 10.0.15`, the real desktop window started and a
  `PrintWindow` screenshot evaluated with Windows OCR showed the rendered UI (host/port,
  buttons, all tabs, temperatures). All 25 `docs/*.md` files now have English translations in
  `docs/en/`; they are machine-created with a `native-speaker review pending` notice.
  (Domain 64, Application 84, Protocol 198, Infrastructure 66, UI 107), `--selfcheck` `OK`. Neue
  Regressionstests decken Offline-Sperre und Abbruch des Netzwerk-Schreibpfads, die
  Log-Aufbewahrung und einen werfenden `StateChanged`-Subscriber ab. Mit dem freigegebenen
  Endpoint `<cube-ip>:62910` (HA-Integration deaktiviert) lief auch der rein lesende
  opt-in-Hardwaretest `Hardware_disconnect_releases_the_only_cube_session` 1/1 grün. Nach
  Installation des `Microsoft.WindowsDesktop.App 10.0.15` startete das echte Desktop-Fenster,
  und ein per Windows-OCR ausgewerteter `PrintWindow`-Screenshot zeigte die gerenderte Oberfläche
  (Host/Port, Schaltflächen, alle Tabs, Temperaturen). Alle 25 `docs/*.md` haben jetzt englische
  Übersetzungen unter `docs/en/`; diese sind maschinell erstellt und mit
  `native-speaker review pending` gekennzeichnet.
- A link check over all `docs/**/*.md` found zero broken relative links after the fix;
  all current-state version references now read 0.6.9.
  relativen Links; alle Versionsangaben zum Ist-Zustand lauten nun 0.6.9.

## [Unreleased]

## [0.9.0] - 2026-12-04

### Added

- Devices with a low battery show "Battery low" in the device list. The flag is read from the Cube state and kept in the cache (schema 2, migrated automatically). The warning is held for 15 minutes after the last low reading, so a flickering flag does not blink in the list.
- Room temperature and control mode writes are verified 300 s after sending, against the next state read from the Cube. A mismatch raises a warning; nothing is resent automatically. Week profiles, room configuration and valve values are not verified yet.

### Changed

- Radio writes (room temperature, control mode, week profile, room configuration, valve functions, wall thermostat display, wake-up) are refused while the last radio reading is at least 90 % duty cycle, for 180 s after that reading. Earlier, only a warning appeared at 80 %, and writes continued. The pause prevents bursts of retries at high utilization, as observed on the Cube (`docs/HARDWARE-VERIFY.md:232`; ha-maxcube `const.py:21`).

### Documentation

- Evidence levels corrected: `0x22` (group address) is protocol-evidenced; the 7+6 read-back applies to the `0x11` fields, not the weekly program; the duty-cycle meaning follows Bouni `protocol.md`; the cloud shutdown on 01.07.2023 is documented as an announcement, not a confirmed fact, in the docs and in the "not included" text of the app (all six languages).

### Fixed

- The hint after moving a thermostat is translated in all six languages. Before, the German sentence came directly from the application layer. `MoveDeviceAsync` now returns a code (`DeviceMoveNotice`).

## [0.6.8] - 2026-11-26

### Fixed

- Trennen liest nach `q:` jetzt bis zum echten EOF statt nur bis zur ersten Zeile. Der Cube
  sendet eine Abschlusszeile (z. B. `M:…`) und erst danach EOF; die frühere Implementierung
  schloss den Socket nach der Abschlusszeile und konnte die einzige TCP-Session am Cube
  hängen lassen. `CubeGateway.AwaitDisconnectEofAsync` nutzt nun ein gemeinsames 200-ms-Budget
  für alle Zeilen bis EOF (`CubeGateway.cs:453-474`).
- Neuer opt-in Hardware-Regressionstest `Hardware_disconnect_releases_the_only_cube_session`
  (`CubeGatewayTests.cs:97-125`): Connect → Trennen → Connect am Originalgerät. Der Endpoint
  kommt ausschließlich aus `MAXCUBE_HARDWARE_ENDPOINT=<host>:<port>`; im Code und im
  Connect-/Reconnect-Pfad ist keine feste Adresse verdrahtet.

### Verification

- Build 0 Warnungen/0 Fehler; Debian 13 (WSL2) **514/514** Tests ohne Hardware-Endpoint und
  **515/515** mit gesetztem Endpoint. Der neue simulierte Test
  `Disposal_drains_the_final_cube_line_before_eof` (`CubeGatewayTests.cs:65`) bildet `M:`-Zeile
  plus EOF nach `q:` ab.
  über 20 Minuten auf TCP 62910 unerreichbar (`maxcube-20261126.log:76-82`), obwohl Ping
  funktionierte und kein anderer Client lief. Nach der Wiedererreichbarkeit um 18:36 Uhr
  schloss der Hardwaretest **1/1** grün ab: zwei vollständige Connect-/Trenn-Zyklen hintereinander.
  Kein Schreib-, Reboot- oder Werksresetbefehl; `nmap` bleibt außerhalb des App-Pfads.
  der Hardwarebeleg lag vor dem Merge vor. Tag und Release wurden nach dem Merge erstellt.

### Release

- PR [#27](https://github.com/Ebenhoeh80/xplat-maxcube/pull/27) wurde als Squash `2b88567`
  in `main` gemergt; alle sieben Checks waren grün. Der annotierte Tag `v0.6.8` zeigt erst
  nach dem Merge auf diesen Commit. Der Release-Lauf `45870498515` war grün; das Release
  [v0.6.8](https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.6.8) ist veröffentlicht.
  `1d6c9b83f5e3c0905e35cec2a9cecaf47b8bd35db0bb5d00fa8fb27711907612`) und
  `xplat-maxcube-0.6.8-linux-x64.zip` (SHA-256
  `3f1d4ecb21cfbf2d877c4c2120b2f4ab65420c4785a597b672d7c07516086e00`). Beide Digests
  stimmen mit der GitHub-API überein, und beide heruntergeladenen Pakete liefen fensterlos
  mit `SELFCHECK OK … 0.6.8 … SQLite ok` unter Windows 10.0.26300 und Debian GNU/Linux 13
  (trixie), jeweils Exitcode 0.
- Der Doku-Nachtrag der Release-Belege erfolgt ohne neues Tag; `v0.6.8` bleibt auf `2b88567`.

## [0.6.7] - 2026-11-26

### Fixed

- Sprachwechsel aktualisiert jetzt auch die von Avalonia gerenderten Überschriften, Reiter und
  Gerätetexte. Ursache war nicht der Textkatalog, sondern die XAML-Indexerbindung: Ein
  `PropertyChanged("Item[]")` auf dem `Localizer` lässt Avalonia `{Binding Loc[…]}` nicht neu
  auswerten. Die Ansicht bindet nun an ein austauschbares `Labels`-Objekt
  (`MainWindow.axaml`, `MainWindowViewModel.cs`, `MainWindowViewModel.Admin.cs`).
  Sprachwechsel weiterhin erhalten; nur die XAML-Bindungsquelle wird ersetzt.

### Verification

  `SELFCHECK OK … 0.6.7 … SQLite ok`.
  Trennen, Reiter „Geräte“, Überschrift „Gerät“ und Gerätetyp sowie DE→EN/FR/IT/NL/PL für
  dieselben Gerätetexte (`HeadlessLanguageTests.cs`).
  `H:`-Handshake nach 2 s erfolgreich; auch ein harter Socket-Close wurde nach 2 s sofort
  wieder angenommen. Der Cube hält die Session also nicht lange nach dem Beenden.
  Details in [HARDWARE-VERIFY.md](docs/HARDWARE-VERIFY.md#25-sprachwechsel-und-session-release-067).
- **FAKT (Nutzeraussage 26.11.2026):** Der native Linux-Desktop funktioniert. Damit ist der
  frühere Punkt „außerhalb WSLg nicht geprüft“ geklärt.
- **UNBEKANNT:** Eine Muttersprachlerprüfung der sechs Sprachen wurde nicht durchgeführt;
  Vollständigkeit und Platzhalter bleiben weiterhin maschinell geprüft.

### Release

- PR [#25](https://github.com/Ebenhoeh80/xplat-maxcube/pull/25) wurde als Squash
  `d452d82` in `main` gemergt; alle sieben PR-Checks waren grün. Der annotierte Tag
  `v0.6.7` zeigt auf diesen Merge-Commit und wurde erst danach erstellt. Der
  Release-Lauf `45853761096` war grün; [v0.6.7](https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.6.7)
  ist veröffentlicht.
  `8e9fdec601730e4c6231c5b26c092aa1e0f339009e66ef7e9756728096c7a977`) und
  `xplat-maxcube-0.6.7-linux-x64.zip` (SHA-256
  `4d8ae381e054b1d5343a9a598905ea47b97c1cf0e0d4bf75b09d187681c358fd`). Die lokal
  berechneten Hashes stimmen mit den GitHub-Digests überein; beide Pakete liefen
  fensterlos mit `SELFCHECK OK … 0.6.7 … SQLite ok` unter Windows 10.0.26300 und
  Debian GNU/Linux 13 (trixie).
- Der Doku-Nachtrag der Release-Belege erfolgt ohne neues Tag; `v0.6.7` bleibt auf
  `d452d82`.

## [0.6.6] - 2026-11-26

### Fixed

  statt nur eines Generic-Texts: Timeout, nicht erreichbarer Endpoint, fehlender bzw.
  ungültiger Handshake, nicht unterstützte Firmware und bereits bestehende Verbindung.
  Alle sechs Sprachen folgen dem Sprachwechsel ohne Neustart; die rohe Ausnahme bleibt im
  Protokoll und im Datenstatus.
- Ein `nmap`-Portscan wurde bewusst **nicht** in den Verbindungs- oder Reconnect-Pfad
  eingebaut. Der vorhandene TCP-Connect mit 30-s-Grenze plus `H:`/`L:`/`C:`/`M:`-Handshake
  ist die maßgebliche Prüfung; nmap würde nur „Port offen“ melden und eine externe,
  rechtebehaftete Abhängigkeit einführen.

### Verification

  `SELFCHECK OK … 0.6.6 … SQLite ok` auf beiden Systemen.
- Neue Regressionstests: sechs Verbindungsursachen auf Deutsch und nach Sprachwechsel
  (EN/FR/PL/NL/IT) – jeweils ohne englischen Rohtext im sichtbaren Dialog.
- **UNBEKANNT:** Hardware-EOF-Reaktion am Original-Cube, Avalonia-Sichtprüfung und
  Muttersprachlerprüfung bleiben offen; die Reaktion des Original-Cube auf einen nmap-Scan
  wurde nicht gemessen.

### Release

- PR [#23](https://github.com/Ebenhoeh80/xplat-maxcube/pull/23) wurde als Squash
  `05fa4c6` in `main` gemergt; alle sieben PR-Checks waren grün. Der annotierte Tag
  `v0.6.6` zeigt auf diesen Merge-Commit und wurde erst danach erstellt. Der
  Release-Lauf `45845522904` war grün; [v0.6.6](https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.6.6)
  ist veröffentlicht.
  `8565d463dadfb3f1768ed4fff62a15ee52f9d05f32a40e953f7f7bb785e01ffd`) und
  `xplat-maxcube-0.6.6-linux-x64.zip` (SHA-256
  `aefb701ee6074873bc1bb898da20d3dd73b526447ebb5881af33dd2ad68a9e80`). Die lokal
  berechneten Hashes stimmen mit den GitHub-Digests überein; beide Pakete liefen
  fensterlos mit `SELFCHECK OK … 0.6.6 … SQLite ok` unter Windows 10.0.26300 und
  Debian GNU/Linux 13 (trixie).
- Der Doku-Nachtrag der Release-Belege erfolgt ohne neues Tag; `v0.6.6` bleibt auf
  `05fa4c6`.

## [0.6.5] - 2026-11-26

### Fixed

- Beenden trennt jetzt in allen normalen Pfaden sauber vom Cube: Tray → „Beenden“ ruft
  `desktop.TryShutdown()` statt des forcierten `desktop.Shutdown()`. Damit läuft der
  Cleanup (Reconnect stoppen, `q:` senden, Socket/DB schließen, Lock freigeben) auch über
  das Tray. Ein zweites `ShutdownRequested` bricht das laufende Cleanup nicht mehr ab.
  Herstellerclient in `DisconnectCubeCommand.java:15-19`. Der Socket wird auch bei einer
  hängenden Queue geschlossen; ein Reconnect nach dem Dispose kann keinen neuen Socket
  mehr öffnen.
- `CubeApplicationService` ist jetzt `IAsyncDisposable`: beim App-Ende werden
  Reconnect-Loop und Gateway-Event-Abos beendet, ohne ein zweites `q:` zu senden.
- Sprachwechsel: Formatargumente vom Typ `LocalizedValue` werden beim Re-Render in der
  neuen Sprache ausgewertet. Fehlerdialoge mit Code bleiben nach de→en→fr vollständig
  lokalisiert. Wochenprofil-Fehler und mehrere Protokollzeilen erscheinen nicht mehr als
  fest deutscher Rohtext.
  `InvariantGlobalization=true` baut, trägt eine beschreibbare Kopie der invarianten
  Kultur die Trennzeichen und Kurzdatumsmuster pro Sprache – ohne ICU-Voraussetzung auf
  Linux. Protokoll- und Berechnungspfade bleiben weiterhin explizit invariant.

### Verification

  `--selfcheck OK … 0.6.5 … SQLite ok` auf beiden Systemen.
  kein Connect nach Dispose, Service löst Event-Abos, Fehlerdialog de→en→fr,
  Zahlenformate für alle sechs Sprachen.
- **UNBEKANNT:** Hardwarewirkung des EOF-Wartens am Original-Cube nicht gemessen;
  Avalonia-Sichtprüfung und Muttersprachlerprüfung weiterhin offen. Audit- und
  Diagnosetexte bleiben historische Rohtexte und werden nicht nachträglich übersetzt.

### Release

- PR [#20](https://github.com/Ebenhoeh80/xplat-maxcube/pull/20) wurde als Squash
  `5af4edd` in `main` gemergt; alle sieben PR-Checks waren grün. Der annotierte Tag
  `v0.6.5` zeigt auf diesen Merge-Commit und wurde erst danach erstellt. Der
  Release-Lauf `45803317941` war grün; [v0.6.5](https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.6.5)
  ist veröffentlicht.
  `6163152c75eea9b83a4508d022be9959242aefe4d19708b418d52a901115e36b`) und
  `xplat-maxcube-0.6.5-linux-x64.zip` (SHA-256
  `2e16bb6df70d35fe571db8af39bd5fdaebf6cdef10bc3a99c529b820fa98b36b`). Beide
  liefen fensterlos mit `SELFCHECK OK … 0.6.5 … SQLite ok` unter Windows 10.0.26300
  und Debian GNU/Linux 13 (trixie).
- Der Doku-Nachtrag PR [#21](https://github.com/Ebenhoeh80/xplat-maxcube/pull/21)
  (`fb4bb8d`) folgte ohne neues Tag; `v0.6.5` bleibt auf `5af4edd`.

## [0.6.4] - 2026-11-26

### Fixed

- Sprachwechsel funktioniert jetzt auch beim zweiten und weiteren Wechsel: `LocalizedValue.In`
  behält die Renderfunktion, damit zwischengespeicherte Erfolgs-, Fehler-, Warn-, Vorschau-,
  Status- und Dirty-Texte nicht in der Sprache des ersten Wechsels erstarren.
  Modusmeldungen und Gerätefund nutzen `EnumLabels`. Der für den Cube bestimmte vorbelegte
  Gerätename bleibt sprachneutral (Seriennummer).
- Service-Warnungen werden als Code + Parameter geliefert und in allen sechs Sprachen
  gerendert; die rohe Meldung bleibt nur im Log. Fehlerdialoge zeigen keinen unübersetzten
  Ausnahmetext mehr, sondern einen lokalisierten Code-Hinweis.
- Numerische Anzeigen und Schaltpunkt-Temperaturen werden nach dem Sprachwechsel neu
  formatiert; `DefaultThreadCurrentCulture` gilt auch für Hintergrundtasks.
- „Netzwerkinfos“ zeigen „Konfigurierte IP“ und „Aktive IP (verbinden)“ getrennt. Bei DHCP
  ist die gespeicherte IP nicht die erreichbare Adresse. Netzwerklesen wird gesperrt, wenn
  die angezeigte Host-Zeile nicht mehr zum tatsächlich verbundenen Endpoint passt. Die
  Byte-Reihenfolge des belegten `c`-Formats bleibt unverändert.

### Added

- Wartungsseite mit „Cube neu starten“ (UDP-Opcode `R`, genau einmal per Unicast) und
  „Werksreset des Cubes“ (TCP-Opcode `a:` über die bestehende Command-Queue). Beide sind
  nur mit eigener Checkbox, sichtbarer Vorschau und der separaten Bestätigung der
  Schreibvorschau ausführbar; der Werksreset hat eine zusätzliche Warnung. Beide laufen
  über Operation Gate und Audit. Es gibt keine automatische Ausführung.

### Verification

  `--selfcheck OK … 0.6.4 … SQLite ok` auf beiden Systemen und in beiden heruntergeladenen
  Release-Paketen. Release-Lauf `45792581012` und Post-Merge-CI/CodeQL grün.
- Assets: `xplat-maxcube-0.6.4-win-x64.zip` SHA-256
  `da40f485e3d070a61e99f9bc35217812013364d7f480e3fe3817f7aa27c00104`;
  `xplat-maxcube-0.6.4-linux-x64.zip` SHA-256
  `3a514e0058fd2d715cb35895e207b2132c9371e5a2ff748cbe1cfdf5792e8ba3`.
  Produktiv-Cube ausgeführt wurde. Eine Avalonia-Sichtprüfung aller sechs Sprachen steht aus.

## [0.6.3] - 2026-11-26

### Fixed

- Sprachwechsel aktualisiert jetzt alle sichtbaren Bereiche, nicht nur Titel, Hilfe und
  Räume: Statusleiste, Erfolgs-/Fehler-/Warntexte, Zeitstempel des Fehlers, Dirty-Hinweis,
  Beschäftigt-Overlay, Schreibvorschau inklusive noch nicht bestätigter Aktion, Funkauslastung,
  Zeitzone, Diagnose, Fundmeldung und Profilraumbezeichnung werden in der neuen Sprache
  neu erzeugt (`MainWindowViewModel.OnLanguageChanged`, `RefreshLocalizedBindings`).
  Zeitzonen-Presets kommen aus dem Katalog statt aus `Enum.ToString()`; Auswahl und
  Domänenwerte bleiben unverändert (`EnumLabels`, `EnumOption`, `MainWindow.axaml`).
  lokalisierten Hinweis, `Command discarded` einen eigenen sechssprachigen Text
  (`ErrorCatalog.FindFirstCode`, `ErrorCatalog.IsCommandDiscarded`).
  bleiben bewusst invariant (`Localizer.ApplyCulture`).

### Changed

- Version auf `0.6.3` (`Directory.Build.props:3`); Build 0 Warnungen/0 Fehler,
  488/488 hardwarefreie Tests grün, `--selfcheck OK` unter Windows und Debian 13 (WSL2).

## [0.6.2] - 2026-11-26

### Added

- Vorschau vor riskanten Schreibbefehlen: Wochenprofil senden/kopieren und
  Konfiguration senden/kopieren zeigen zuerst die konkreten Werte; erst nach
  „Jetzt senden“ wird ein Telegramm erzeugt. „Abbrechen“ verwirft die Vorschau
  ohne Cube-Zugriff (`MainWindowViewModel.RunAsync`, `ConfirmWriteCommand`,
  `CancelWriteCommand`, `MainWindow.axaml`).
  in der Statusleiste; erfolgreiches Senden setzt die jeweilige Basis zurück.
  (offline, veraltet, nicht gelesen, kein Raum, kein geladenes Wochenprofil,
  keine Administration, laufende Aktion, keine Räume ausgewählt).
  Texte existieren in DE/EN/FR/IT/NL/PL und die Bedienelemente haben Namen für
  Screenreader.

### Fixed

- Linux-Start: Fehlten `libfontconfig.so.1` bzw. die X11-Bibliotheken, brach
  Avalonia mit einer `TypeInitializationException` ab (`SkiaSharp.SKImageInfo`).
  `Program.cs` prüft alle elf von SkiaSharp/Avalonia.X11/Skia benötigten
  Systembibliotheken (fontconfig, sechs X11, ICE/SM, GL/Vulkan) vor dem GUI-Start
  und nennt den konkreten Installationsbefehl;
  `start.sh` prüft zusätzlich vor dem Build. `--check-linux-deps` macht die Prüfung
  auch im veröffentlichten ZIP verfügbar. Das Paket bleibt self-contained für .NET;
  Systembibliotheken müssen auf dem Zielsystem vorhanden sein (READMEs,
  `docs/HARDWARE-VERIFY.md` §14).
- Externe Links beenden die App nicht mehr: Der Klick auf den Projekt-Link rief
  `Process.Start` mit `UseShellExecute` direkt auf; ohne `xdg-open`/`gio`/`wslview`
  (in schlanken WSL-Installationen üblich) endete das in einer ungehandelten
  `Win32Exception`. Neuer `IUrlOpener`/`DesktopUrlOpener` versucht Windows-Shell,
  `xdg-open`, `gio open`, `wslview` bzw. macOS `open`; bei Fehlern erscheint die
  lokalisierte Meldung „Öffnen fehlgeschlagen – bitte manuell öffnen: {0}" mit dem
  Ziel als Statusleistentext. Auch „Protokollordner öffnen“ nutzt jetzt diesen
  Pfad; `start.sh --install-deps` installiert zusätzlich `xdg-utils`
  (`docs/HARDWARE-VERIFY.md` §15). Vom Nutzer am 26.11.2026 in WSLg bestätigt.

### Changed

- Version auf `0.6.2` (`Directory.Build.props:3`); Build 0 Warnungen/0 Fehler,
  486/486 Tests grün, `--selfcheck OK` unter Windows und Debian 13 (WSL2).
  Veröffentlicht am 26.11.2026: Tag `v0.6.2` auf `7f45d5e`, Merge in `main`
  als `04e5c63` via PR #13; Release-Workflow und alle vier Pflicht-Checks grün,
  ZIPs für `win-x64` und `linux-x64` angehängt.

## [0.6.1] - 2026-11-25

Auswertung des Kundenprotokolls vom 25.11.2026: „Call from invalid thread" beim
Cube-Reiter, bei Netzwerk-/Cube-Einstellungen und widersprüchliche Protokollzeilen.

### Fixed

  dem ViewModel entfernt. Damit aktualisieren Status, Audit und Lesewerte nicht mehr
  vom Threadpool (`Call from invalid thread`, 09:41/09:45 im Kundenlog).
- Erfolgreiche Aktionen werden mit dem Erfolgstext protokolliert, nicht mit dem
  Fehlerprefix (`Temperatur konnte nicht gesendet werden: Temperatur gesendet.`).
- Das Ausschalten des Protokolls wird protokolliert, bevor der Store schweigestellt
  wird; Ein/Aus/Ein erzeugt jetzt drei nachvollziehbare Zeilen.

### Changed

- Version auf `0.6.1`.

## [0.6.0] - 2026-11-25

Kritischer Cognitive Walkthrough mit den Gremien UX, Architektur und QA: das
Diagnoseprotokoll ist opt-in, lokal sichtbar und exportierbar; die Statusleiste
zeigt Verbindung, Datenherkunft, letzte Aktion und Protokollstatus dauerhaft.
Gleichzeitig werden die gefährlichsten Erstnutzer-Fallen geschlossen.

### Added

- Opt-in-Protokoll (`log.enabled`, Standard aus): Schalter in „Einstellungen“
  und in der Statusleiste, wirkt ohne Neustart. Einträge mit INFO/WARN/ERROR
  zu Start, Verbinden/Trennen, Reconnect/Stale, Aktionen und Export
  (`src/MaxCube.UI/ViewModels/MainWindowViewModel.StatusBar.cs`).
  und ZIP-Export ausschließlich auf Benutzerklick; kein Versand, kein Dialog,
  keine Funk-nutzlasten (`src/MaxCube.Infrastructure/Platform/FileAppLog.cs`).
- Echte Statusleiste: Verbindung mit Symbol und Text, Host/Port, Datenherkunft
  mit Leszeitpunkt, letzte Aktion mit Uhrzeit, Protokollstatus und Exportbutton.
  Stale/Reconnect erscheint nur noch einmal (`src/MaxCube.UI/Views/MainWindow.axaml`).
- Fehlerdialog mit Zeitstempel und Sprung zum Protokoll.
- Beim Start wird der zuletzt verbundene Endpoint aus dem lokalen Cache
  übernommen; die README-Behauptung „saved endpoint is used“ stimmt jetzt.

### Changed

- Schreibzugriffe aus dem Cache sind nur offline erlaubt. Bei bestehender
  Verbindung blockiert `Cached` das Senden, damit keine veralteten Werte auf
  den Cube zurückgeschrieben werden (`src/MaxCube.UI/ViewModels/MainWindowViewModel.cs:280`).
  Schreibstatus gemeinsam; ein zwischenzeitlicher Cache-Zustand bleibt sichtbar.

### Security

- Der Export bleibt eine lokale ZIP-Datei im Datenordner. Er kann IP-Adressen,
  Seriennummern und Raumwerte enthalten und ist vor der Weitergabe zu prüfen;
  ein Hinweis steht direkt im Viewer. Keine Cloud, kein HTTP, keine Telemetrie.

[Unreleased]: https://github.com/Ebenhoeh80/xplat-maxcube/compare/v1.1.5...HEAD
[1.1.5]: https://github.com/Ebenhoeh80/xplat-maxcube/compare/v1.1.4...v1.1.5
[1.1.4]: https://github.com/Ebenhoeh80/xplat-maxcube/compare/v1.1.3...v1.1.4
[1.1.3]: https://github.com/Ebenhoeh80/xplat-maxcube/compare/v1.1.2...v1.1.3
[1.1.2]: https://github.com/Ebenhoeh80/xplat-maxcube/compare/v1.1.1...v1.1.2
[1.1.1]: https://github.com/Ebenhoeh80/xplat-maxcube/compare/v1.1.0...v1.1.1
[1.1.0]: https://github.com/Ebenhoeh80/xplat-maxcube/compare/v1.0.0...v1.1.0
[1.0.0]: https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v1.0.0
[0.9.0-a]: https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.9.0-a
[0.9.0]: https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.9.0
[0.8.3]: https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.8.3
[0.8.2]: https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.8.2
[0.8.1]: https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.8.1
[0.8.0]: https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.8.0
[0.7.0]: https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.7.0
[0.6.9]: https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.6.9
[0.6.8]: https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.6.8
[0.6.7]: https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.6.7
[0.6.6]: https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.6.6
[0.6.5]: https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.6.5
[0.6.4]: https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.6.4
[0.6.3]: https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.6.3
[0.6.2]: https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.6.2
[0.6.1]: https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.6.1
[0.6.0]: https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.6.0

Eindeutige Datenherkunft: Der Cube-Reiter zeigt „nicht vom Cube gelesen“ oder liest
beim Aktivieren automatisch. Nie wird ein Default- oder Cache-Wert als Live ausgegeben.

### Added

- Einheitlicher Datenstatus pro Bereich (`NotRead`, `Loading`, `Live`, `Cached`,
  `Stale`, `Failed`) mit Symbol **und** lokalisiertem Text plus Leszeitpunkt in
  allen sechs Sprachen (DE/EN/FR/IT/NL/PL).
- Auto-Read des Cube-Reiters bei Aktivierung, sofern verbunden; leise ohne
  modales „Beschäftigt“. Einzelne Abschnitte (Zeitzone, NTP, Netzwerk) können
  unabhängig voneinander scheitern.
- Reiter „Über“ mit Autor `Ebenhoeh80`, MIT-Lizenz, GitHub-Projekt und dem
  ausdrücklichen Hinweis „inoffiziell, nicht von eQ-3“. Der Link öffnet nur nach
  Benutzerklick; kein Update-Download.
- Wochenprofil-Platzhalter sind als „nicht gelesen“ markiert und nicht sendbar.

### Changed

  Netzwerk setzen eine echte Lesung voraus; `Stale` und Offline sperren zusätzlich.
- `CubeSnapshot.CapturedAt` wird als Cache-Zeitpunkt in der Anzeige verwendet.

### Fixed

- Verbindungsabbruch setzt alle Bereichsstatus auf „nicht gelesen“ und leert
  Firmware-, Funkauslastungs- und Diagnosetext.
  Baseline (Serial `<cube-serial>`, FW `275`, 6 Räume, 9 Geräte).

### Security

- Weiterhin keine Cloud, kein Jetty, kein Browser, kein HTTP-Update-Check und
  keine Firmware-Schreibfunktion. UDP-Broadcast nur über „Cube suchen“.

[0.5.0]: https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.5.0
[0.4.0]: https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.4.0

First public release under the name **xplat-maxcube**.

### Added

- Golden-capture protocol tests built from real hardware traffic of the original
  Cube (`<cube-ip>`, serial `<cube-serial>`, firmware `275`).
- Wire-format test for the Java-style group-header variant of `0x20`/`0x21`.
- Real 42-byte UDP `c` response fixture with decoded gateway and subnet mask.
- Repository documentation: `README.md`, `LICENSE` (MIT), `CHANGELOG.md`,
  `CONTRIBUTING.md` and an automated release workflow.

### Changed

- **Breaking (protocol):** `SetRoomValveFunctionsCommand` (`0x12`) now emits the
  14-byte Java-compatible frame instead of the previous 17-byte frame.
- **Breaking (protocol):** `RemoveGroupAddressCommand` (`0x23`) now emits 11 bytes
  with the room ID in byte 10, matching the Java client.
- Link/unlink flows now also emit the Java group-header radiogram with room ID and
  anchor thermostat, while keeping the direct pairwise links.
- UDP network configuration now decodes and re-encodes the Java field order
  IP, gateway, subnet mask, DNS 1, DNS 2, DHCP, encryption.
- Version bumped from `0.3.0` to `0.4.0`.

### Fixed

- Discovery and UDP configuration now bind the local socket to port `23272`
  instead of an ephemeral port; discovery returns real Cube answers again.
- `S:` send status is documented and decoded correctly as
  `S:<dutyHex>,<discarded>,<freeHex>`; values above zero are airtime/free slots,
  not error codes.

### Security

- No cloud, remote access, Jetty, browser, HTTP update check or firmware writing.
  No Cube or network write access without an explicit user action.
  UDP broadcast is only sent when the user chooses "Cube suchen".

