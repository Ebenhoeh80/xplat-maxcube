<p align="center"><a href="README.md">English</a> · <a href="README.fr.md">Français</a> · <a href="README.es.md">Español</a></p>

<p align="center">
  <img src="assets/branding/png/banner.png" alt="xplat-maxcube-Banner: ein Thermostat-Zifferblatt mit Flamme" width="1280">
</p>

<h1 align="center">xplat-maxcube</h1>

<p align="center">
  <a href="https://github.com/Ebenhoeh80/xplat-maxcube/releases"><img src="https://img.shields.io/github/v/release/Ebenhoeh80/xplat-maxcube" alt="Latest release"></a>
  <a href="https://github.com/Ebenhoeh80/xplat-maxcube/actions/workflows/ci.yml"><img src="https://github.com/Ebenhoeh80/xplat-maxcube/actions/workflows/ci.yml/badge.svg" alt="CI status"></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/License-MIT-yellow.svg" alt="License: MIT"></a>
</p>

<p align="center"><strong>Steuern Sie Ihre eQ-3-MAX!-Heizung vom eigenen Windows- oder Linux-Rechner aus, über das Heimnetz und ohne Cloud-Konto.</strong></p>

---

## Was ist das?

**xplat-maxcube** ist ein kostenloses Desktop-Programm für Windows und Linux. Es verbindet sich direkt mit Ihrem **eQ-3 MAX! Cube** (dem LAN-Gateway Ihrer MAX!-Heizung) im Heimnetz. Es ersetzt die frühere MAX! Local Application und braucht weder Java, einen Webbrowser, ein Cloud-Konto noch Administratorrechte.

Es richtet sich an Menschen mit einer MAX!-Heizung zu Hause, die Raumtemperaturen und Zeitpläne am Computer ansehen und ändern möchten.

> **Status:** Gemeinschaftlich gepflegte öffentliche Version für Windows und Linux. Die App ist inoffiziell und nicht mit eQ-3 verbunden. Windows-Releases und ausführbare Dateien sind derzeit nicht signiert; siehe [Richtlinie zur Codesignierung](#code-signing-policy).

> **Umfang:** Dies ist eine lokale Desktop-Anwendung für das Heimnetz. Keine Cloud-/Fernzugriffsfunktionen, Firmware-Updates, Programmierung von Wandthermostaten oder Unterstützung anderer Heizplattformen. Nicht unterstützte Fälle und teilweise bestätigte Hardware-Funktionen stehen unten.

## Was kann die App?

- 🌡️ **Räume im Überblick:** Soll- und Isttemperatur, Ventilstellung, Fensterstatus und Gerätestatus
- 🔥 **Temperaturen und Modi ändern:** Auto, Permanent oder Temporary, mit ECO oder COMFORT. Jede Änderung braucht Ihre Bestätigung.
- 🗓️ **Wochenprogramme:** bis zu 13 Schaltpunkte pro Tag, bearbeitet auf einer grafischen Tagesleiste
- 🏠 **Verwaltung:** Räume, Geräte, Boost, Entkalkung, Ventile, Zeitzone, NTP und Netzwerkeinstellungen
- Sucht den Cube nur, wenn Sie auf **Cube suchen** klicken
- Optionales Anwendungsprotokoll, standardmäßig aus; der Export erfolgt nur auf Klick
- Oberfläche auf Deutsch, Englisch, Französisch, Italienisch, Niederländisch, Polnisch und Spanisch (Auswahl unter Einstellungen → Sprache)

## Schnellstart

### Windows

1. Laden Sie das ZIP `win-x64` von der [neuesten Version](https://github.com/Ebenhoeh80/xplat-maxcube/releases/latest) herunter.
2. Entpacken Sie es in einen beliebigen Ordner.
3. Starten Sie `MaxCube.UI.Desktop.exe`.
4. Klicken Sie auf **Cube suchen** oder, wenn Sie schon verbunden waren, auf **Verbinden**.

Blockiert Windows das Programm, lesen Sie [Smart App Control](#smart-app-control).

### Linux

1. Installieren Sie einmalig die Systembibliotheken (siehe [Voraussetzungen](#voraussetzungen)).
2. Laden Sie das ZIP `linux-x64` herunter, entpacken Sie es und machen Sie das Programm ausführbar: `chmod +x MaxCube.UI.Desktop`
3. Starten Sie es mit `./MaxCube.UI.Desktop`. Fehlende Bibliotheken prüfen Sie vorab mit `./MaxCube.UI.Desktop --check-linux-deps`.

### Aus dem Quellcode

Voraussetzung ist das [.NET 10 SDK](https://dotnet.microsoft.com/download).

```powershell
git clone https://github.com/Ebenhoeh80/xplat-maxcube.git
cd xplat-maxcube
.\start.cmd
```

Unter Linux starten Sie stattdessen `bash start.sh`.

### Download-Check

- Vergleichen Sie die SHA-256-Prüfsumme mit `SHA256SUMS.txt` aus demselben Release:

  ```powershell
  Get-FileHash .\xplat-maxcube-<version>-win-x64.zip -Algorithm SHA256
  ```

- Optional können Sie die Build-Attestation mit der [GitHub CLI](https://cli.github.com/) prüfen:

  ```bash
  gh attestation verify xplat-maxcube-<version>-win-x64.zip --repo Ebenhoeh80/xplat-maxcube
  ```

## Voraussetzungen

- Ein **eQ-3 MAX! Cube** (LAN-Gateway) im selben Netzwerk wie Ihr Computer. Die App nutzt TCP-Port `62910` für die Steuerung und UDP-Port `23272` für **Cube suchen**.
- **Nur ein Client gleichzeitig.** Der Cube nimmt nur eine Verbindung an. Schließen Sie die MAX!-Smartphone-App, bevor Sie sich verbinden, sonst schlägt die Verbindung fehl.
- Windows 10 oder neuer, oder Linux mit X11 oder Wayland.
- Nur für Linux: Diese Systembibliotheken sind nicht im ZIP enthalten und müssen installiert werden:

  ```bash
  sudo apt-get update && sudo apt-get install -y libfontconfig1 libx11-6 libxcursor1 libxext6 libxfixes3 libxi6 libxrandr2 libice6 libsm6 libgl1 libvulkan1 xdg-utils
  ```

  `xdg-utils` brauchen Sie nur zum Öffnen von Links. Ohne es zeigt die App den Link in der Statusleiste an.
- Zum Bauen aus dem Quellcode wird das .NET 10 SDK benötigt. Die Release-ZIPs sind eigenständig und brauchen nichts weiter.

## Sicherheit und Datenschutz

- **Nur lokal.** Die App spricht ausschließlich mit Ihrem Cube im Heimnetz. Keine Cloud, kein Konto, keine Telemetrie und keine Update-Prüfung.
- **Keine Überraschungen.** Beim Start sucht die App nicht im Netzwerk. Die Suche läuft nur, wenn Sie auf **Cube suchen** klicken. Links öffnen sich erst nach einem Klick.
- **Bestätigte Schreibvorgänge.** Änderungen gehen erst an den Cube, wenn die App den aktuellen Stand gelesen hat und Sie bestätigt haben. Alte oder Offline-Werte können nicht gesendet werden.
- **Statusdaten bleiben lokal.** Der Status-Reiter zeigt Raum, Typ, Funkadresse und Seriennummer aller bekannten Geräte. Ein Screenshot oder lokaler Diagnosebericht kann Gerätekennungen und persönliche Raumnamen offenlegen; prüfen Sie ihn vor dem Weitergeben.
- **Protokolle bleiben auf Ihrem Computer.** Das Protokoll ist standardmäßig aus. Der ZIP-Export wird nur auf Klick erstellt; er ersetzt IP-Adressen, Seriennummern, Funkadressen sowie bekannte Raum- und Gerätenamen durch Platzhalter. Die Schwärzung arbeitet mit Mustern. Prüfen Sie deshalb das ZIP, bevor Sie es weitergeben.
- **Keine Geheimnisse gespeichert.** Die App speichert keine Passwörter oder Tokens. Ihre Daten liegen unter `%LOCALAPPDATA%\MaxCube` (Windows) bzw. `~/.local/share/MaxCube` (Linux).

## Was die App bewusst nicht tut

- **Keine Cloud und kein Fernzugriff.** eQ-3 hat 2020 die Einstellung der MAX!-Cloud zum 01.07.2023 angekündigt. Der lokale Betrieb über den Cube bleibt davon unberührt. Die Abschaltung und die Entfernung der offiziellen App aus den Stores sind nicht unabhängig bestätigt.[^1] Fernzugriff, ein Produktkonto, ein Proxy und automatische App-Updates sind bewusst ausgeschlossen.
- **Keine Firmware-Updates.** Die Firmware-Version des Cubes wird nur schreibgeschützt angezeigt.
- **Keine Änderungen ohne Bestätigung.** Ohne Ihre ausdrückliche Bestätigung geht nichts an den Cube.
- **Keine Programmierung von Wandthermostaten.** Ihre Anzeigeeinstellung lässt sich lesen und ändern; ihre Zeitpläne nicht.
- **Nicht jede Funktion ist am Gerät bestätigt.** Einige Wirkungen auf die Funkgeräte sind nur teilweise verifiziert. Siehe [Hardwareprüfung](docs/HARDWARE-VERIFY.md).

## Smart App Control

Unter Windows 11 blockiert Smart App Control (SAC) unbekannte Programme. Anders als bei SmartScreen gibt es keine Option „Trotzdem ausführen“. Die aktuellen Versionen sind **noch nicht code-signiert**, deshalb kann SAC die App blockieren. Das ist kein Fehler der App.

**Unser Rat:** Schalten Sie SAC nicht nur deshalb ab, weil diese App blockiert wird. Warten Sie lieber auf eine signierte Version. Details, den Weg zur Prüfung des SAC-Status und die Microsoft-Quellen finden Sie unter [Smart App Control im Detail](#smart-app-control-im-detail).

## Smart App Control im Detail

**SAC prüfen:** öffnen Sie *Windows-Sicherheit → App- und Browsersteuerung → Einstellungen für Smart App Control* oder lesen Sie den Registry-Wert `HKLM\SYSTEM\CurrentControlSet\Control\CI\Policy`, `VerifiedAndReputablePolicyState` (`0` = aus, `1` = an, `2` = Auswertungsmodus).

**SAC wieder einschalten:** Laut Microsoft-FAQ lässt sich SAC seit aktuellen Windows-Updates ohne Neuinstallation aus- und wieder einschalten, unter *Windows-Sicherheit → App- und Browsersteuerung → Einstellungen für Smart App Control*. Microsoft nennt für KB5127648 (Oktober 2026) ein bekanntes Problem: Danach kann der Schalter auf Geräten, auf denen SAC bereits aus war, ausgegraut sein. Der Fix steckt in KB5127936 (Windows 11 25H2 und 26H2, Updates ab 28. Oktober 2026) und KB5132061 (24H2, Updates ab 10. November 2026). Installieren Sie zuerst das aktuelle Update.

**Warum SAC aus bleiben kann:** Die FAQ nennt verwaltete Geräte (Organisation oder Entwicklermodus), den S-Modus (ausschalten, dann PC zurücksetzen) und ausgeschaltete optionale Diagnosedaten (zurücksetzen oder neu installieren, mit aktivierten Diagnosedaten).

Das Windows-Verhalten ändert sich mit Updates. Prüfen Sie deshalb den aktuellen Stand anhand der Quellen: Microsoft Support, *Smart App Control Frequently Asked Questions*; Microsoft Support, *13. Oktober 2026—KB5127648 (OS-Builds 26300.9711, 26200.9711 und 26100.9711)*, bekanntes Problem *You might be unable to turn on Smart App Control*.

## Dokumentation

| Dokument | Wofür |
| :--- | :--- |
| [CHANGELOG.de.md](CHANGELOG.de.md) | Was sich in jeder Version geändert hat |
| [Releases](https://github.com/Ebenhoeh80/xplat-maxcube/releases) | Downloads und Prüfsummen |
| [Fehlerbehebung](docs/TROUBLESHOOTING.md) | Häufige Probleme und ihre Bedeutung |
| [Hardwareprüfung](docs/HARDWARE-VERIFY.md) | Welche Funktionen am echten Cube geprüft wurden |
| [Release-Gate 1.1.5](docs/RELEASE_GATE_1.1.5.md) | Vier-Perspektiven-Freigabe und Live-Evidenz |
| [Sicherheit](docs/SECURITY.md) | Details zu Sicherheit und Datenschutz |
| [Architektur](docs/ARCHITECTURE.md) | Aufbau der App (für Entwickler) |
| [Entwicklung](docs/DEVELOPMENT.md) | Bauen, Tests und Konventionen |
| [Lessons Learned](docs/LESSONS_LEARNED.md) | Engineering-Erkenntnisse und offene Entscheidungen |
| [Mitmachen](CONTRIBUTING.md) | So können Sie beitragen |

## Richtlinie zur Code-Signatur

Die Code-Signatur ist **geplant, noch nicht aktiv**. Ein Antrag auf kostenlose Code-Signatur für Open-Source-Projekte über die SignPath Foundation wird vorbereitet; der Stand steht in [CHANGELOG.de.md](CHANGELOG.de.md). Bis zur ersten signierten Veröffentlichung sind alle Release-Archive und Programmdateien **unsigniert**. Dieser Abschnitt wird um Herkunft der Signatur, Rollen im Team und Datenschutzerklärung ergänzt, sobald die Signatur aktiv ist.

## Mitmachen und Lizenz

Ideen und Rückmeldungen sind willkommen unter [Discussions → Ideas](https://github.com/Ebenhoeh80/xplat-maxcube/discussions/categories/ideas). Bitte lesen Sie vorher [CONTRIBUTING.md](CONTRIBUTING.md). Ergänzen Sie keine Cloud-Funktionen, kein Firmware-Schreiben und keine unbestätigten Cube-Schreibbefehle.

Die App steht unter der [MIT-Lizenz](LICENSE). Die dekompilierten und extrahierten Artefakte der eQ-3 MAX! Local Application sind nicht Bestandteil dieses Repositories und unterliegen weiterhin ihren ursprünglichen Lizenzbedingungen.

## Unterstützung

Ich entwickle und pflege dieses Projekt in meiner Freizeit und trage die laufenden Kosten selbst: meine Zeit, Strom, Werkzeuge und IT-Ausstattung.

Sponsoring ist freiwillig und begründet keinen Anspruch auf Support, Funktionen oder Antwortzeiten. Jeder Beitrag, egal wie klein, hilft. Vielen Dank!

- [GitHub Sponsors](https://github.com/sponsors/Ebenhoeh80)
- [PayPal](https://www.paypal.com/pool/9p84qTHCFr?sr=wccr)
- [Buy Me a Coffee](https://buymeacoffee.com/daneben)

**Autor:** Ebenhoeh80 · **Projekt:** <https://github.com/Ebenhoeh80/xplat-maxcube>

[^1]: eQ-3 AG, Pressemitteilung „Vom smarten Heizen zum smarten Wohnen“ (Leer, 1. Juli 2020): <https://www.eq-3.de/presse/detail/vom-smarten-heizen-zum-smarten-wohnen-jetzt-g%C3%BCnstig-von-max-auf-homematic-ip-umsteigen.html>.
