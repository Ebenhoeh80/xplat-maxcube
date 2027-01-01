# Änderungsprotokoll

[English](CHANGELOG.md) · [Deutsch](CHANGELOG.de.md)

Alle bemerkenswerten Änderungen dieses Projekts werden in dieser Datei dokumentiert.

Das Format orientiert sich am [Keep a Changelog](https://keepachangelog.com/de/1.1.0/)-Standard und folgt [Semantic Versioning](https://semver.org/lang/de/).

## [1.1.5] - 2027-01-01

### Behoben

- **Wochenprogramm-Grenzen werden als validierte 5-Minuten-Resize-Operationen behandelt.** Schnellaktionen ±5 und Drag-Moves lehnen doppelte Grenzen ab, behalten den festen 00:00-Tagesabschluss und bleiben innerhalb der 13-Punkte-Grenze.

### Dokumentation

- Professionelle API-/Lessons-Learned-Dokumentation für C#-Application-Interfaces, Cube-Protocol-Grenzen, Evidenzstufen und Engineering-Gegenmaßnahmen ergänzt.

### Tests und Verifikation

- 640/640 Lösungstests bestanden: 67 Domain, 114 Application, 208 Protocol, 84 Infrastructure und 167 UI-Tests.
- Positive und negative Resize-Regressionen für doppelte Grenzen und den Schutz vor 23:55/00:00-Wrap ergänzt.
- Live-Readback am 01.01.2027 bestätigte 6 Räume/9 Geräte sowie eine reversible Sollwertänderung und Rücksetzung.

### Release-Gate

- Vier-Perspektiven-Kandidatengate: [RELEASE_GATE_1.1.5.md](docs/RELEASE_GATE_1.1.5.md).
- Öffentliche Veröffentlichung bleibt von finalem CI-, Publish-, Checksum-/Attestation- und Post-Readback-Gate abhängig.

## [1.1.4] - 2026-12-19

### Hinzugefügt

- **Gerätestatus im Status-Reiter.** Alle aus Cube-Metadaten bekannten Geräte werden mit Raum, Typ, Adresse, Seriennummer, Zustand, Funkzustand und Batteriehinweis angezeigt – unabhängig von der Geräte-Strukturauswahl.

### Behoben

- **Der Räume-Reiter zeigt jetzt Geräte des gewählten Raums.** Seine Geräteliste nutzt eine raumgebundene Sammlung statt der Geräte-Strukturauswahl; Heizkörperthermostate und Wandthermostate erscheinen damit nicht mehr unter einem fremden Raum.

### Tests und Verifikation

- 638/638 Lösungstests bestanden; 165/165 UI-Tests bestanden.
- Build 0 Warnungen/0 Fehler, `dotnet format --verify-no-changes` bestanden, `--selfcheck` OK.

## [1.1.3] - 2026-12-18

### Behoben

- **Gemerkte Cube-Metadaten können bei fehlendem live `M:` wiederhergestellt werden.** Ein serialgebundenes Cache-Layout wird nur bei leerem live `M:` zugelassen, per Metadaten-Rundlauf geprüft und einmal als nummerierte Blöcke gesendet. Teilfehler werden gemeldet; kein Reset oder Geräte-Löschen wird ausgeführt.
- **Der live Sollwert-Fallback folgt einem lesbaren Wochenprogramm.** Fehlt der `L:`-Modus, liefert ein gültiges C-Programm den Sollwert. Ohne Programm bleibt ein unbekannter Sollwert unbekannt, statt erfunden zu werden.

### Tests und Verifikation

- 634/634 Lösungstests bestanden; 84/84 Infrastrukturtests bestanden.
- Live-Hardware-Verifikation stellte 6 Räume und 9 Geräte wieder her und lieferte danach Live-Schedules und Thermostatwerte, einschließlich Esszimmer und Wandthermostate.
- Kein Reset, Reboot oder Geräte-Löschen gesendet.

## [1.1.2] - 2026-12-18

### Behoben

- **Eine wörtliche `M:`-Metadatenzeile ist kein Verbindungsfehler mehr.** `M:` wird jetzt als „keine Metadaten“ interpretiert; fehlerhafte Formen wie `M:,` bleiben abgewiesen und bereits empfangene Metadatenblöcke bleiben erhalten.
- **Bei leeren Metadaten werden letzte bekannte Räume und Geräte wiederhergestellt.** `CubeGateway` übernimmt einen Cache-Snapshot nur für die in `H:` gemeldete Seriennummer, in ein leeres Aggregat; strukturelle Schreibbefehle bleiben gesperrt, weil `_sessionMetadata` nicht vorhanden ist.
- **Cachefehler löschen nicht den gemerkten Snapshot.** Ein nicht lesbarer Cache lässt den Live-Connect bestehen und wird nicht als leerer Cube-Snapshot zurückgeschrieben.
- **Cache-Restore wird vor der Mutation geprüft.** Serienabweichung, doppelte Raum- oder Gerätekennungen, Raumlimit und ein bereits gefülltes Ziel werden abgewiesen, bevor das Aggregat verändert wird.

### Tests und Verifikation

- Gateway-, Snapshot-, Cache-Ausfall- und Struktur-Schutz-Regressionen ergänzt.
- Build 0 Warnungen / 0 Fehler; 633/633 Tests grün; `dotnet format --verify-no-changes` grün; `--selfcheck` meldet SQLite OK.
- Rein lesende Hardware-Verifikation: Connect erfolgreich, 6 Räume und 9 Geräte aus der temporären Cache-Kopie wiederhergestellt; keine Cube-Konfiguration oder kein Schreibbefehl gesendet.

## [1.1.1] - 2026-12-06

### Hinzugefügt

- Tests: `HeaderUxTests` prüft die Breite des Port-Felds (headless, Deutsch, Spanisch und Französisch), die Pfeiltasten, den Standard-Button „Verbinden“, die Beschriftungen von Host und Port, die Namen der Symbolbuttons, die Tooltips, den Port-Hinweis und den Farbkontrast der Theme-Ressourcen.

### Geändert

- Port-Feld in der Kopfzeile: Mindestbreite 130 statt fester 110, keine Spinner-Buttons; Direkteingabe und Pfeiltasten funktionieren weiter. Werte außerhalb von 1 bis 65535 zeigen einen lokalisierten Hinweis; „Verbinden“ bleibt durch die vorhandene Prüfung gesperrt.
- „Verbinden“ ist der Standard-Button: Enter im Host- oder Port-Feld löst ihn aus.
- Tooltips für „Cache laden“ (liest den lokalen Cache, verbindet nicht) und „Letzter Endpoint“ (setzt nur Host und Port, verbindet nicht). „Übernehmen“ nennt, dass der Port auf 62910 gesetzt wird. Der Verbindungs-Hilfetext sagt dasselbe.
- Der Suchtext bricht auf schmalen Fenstern um.
- Kontrast: graue und orangefarbene Texte erreichen auf hellem und dunklem Hintergrund mindestens 4,5:1 (WCAG). Sie nutzen jetzt Theme-Ressourcen statt fester Farben; der Fehlertitel folgt derselben Regel.
- Screenreader: Symbolbuttons (?, Pfeile, +/−, ✕, Ziehgriff) haben Namen; Host und Port sind beschriftet.

### Behoben

- Status- und Suchtexte vor der ersten Aktion werden lokalisiert. Bisher blieben sie nach einem Sprachwechsel bis zur ersten Aktion deutsch.

### Dokumentation

- RUNBOOK (EN/DE): Bereich des Port-Felds, der Hinweis, „Letzter Endpoint“ und das Verhalten der Enter-Taste.

## [1.1.0] - 2026-12-06

### Hinzugefügt

- Spanische Oberfläche (`es`). Die gesamte Oberfläche, Fehlermeldungen und Hinweise sind übersetzt und unter Einstellungen → Sprache wählbar. MAX!, eQ-3, Cube und die Gerätebezeichnungen bleiben unverändert. Fehlt noch ein Text, erscheint die englische Fassung.
- Release-Workflow: optionale Code-Signierung der Windows-exe über SignPath. Sie läuft nur, wenn die Repository-Variablen `SIGNPATH_ORGANIZATION_ID`, `SIGNPATH_PROJECT_SLUG`, `SIGNPATH_POLICY_SLUG` und das Secret `SIGNPATH_API_TOKEN` gesetzt sind. Ohne sie bleiben die Pakete wie bisher unsigniert. Der Workflow prüft die Signatur der exe nach dem Signieren und schlägt fehl, wenn sie nicht gültig ist.
- Release-Archive erhalten eine Build-Attestation (Build Provenance) in GitHub; Prüfung mit `gh attestation verify`.
- README (EN/DE) und Betriebsdoku: Smart App Control (SAC) und Prüfung der Downloads (SHA-256, Attestation) sowie ein Abschnitt „Richtlinie zur Code-Signatur“. Die Code-Signatur ist **geplant, noch nicht aktiv**: Aktuelle Releases sind unsigniert, und SAC kann sie blockieren.
- `start.cmd` gibt vor dem Build die Version aus `Directory.Build.props` und die kurze Commit-Kennung aus. Liegt der Checkout hinter `origin/main`, erscheint eine Warnung; der Start läuft weiter.
- Tests: `VersionConsistencyTests` prüft die aktuellen Versionsangaben in README, RUNBOOK und DEVELOPMENT (EN/DE) gegen `Directory.Build.props`. Ein Negativtest belegt, dass eine veraltete Angabe gemeldet wird.

### Geändert

- Fehlt eine Übersetzung, erscheint jetzt der englische Text (vorher der deutsche). Bestehende Texte bleiben unverändert.

### Dokumentation

- Dokumentation: Sprachlisten in allen README-Fassungen um Spanisch ergänzt.
- Dokumentation: README auf 1.0.0 nachgezogen, Datenschutz-Bereinigung der Doku (Funkadressen, Seriennummer und Raumnamen durch Platzhalter ersetzt).
- Dokumentation: aktuelle Versionsangaben in `docs/en/RUNBOOK.md` und in beiden DATABASE-Dateien korrigiert (0.8.3 → 1.0.0; der DATABASE-Wert ist als Beispiel gekennzeichnet). Release-Checkliste in beiden DEVELOPMENT-Dateien ergänzt.
- Dokumentation: Cloud-Aussage in allen Dokumenten und im In-App-Hinweis „Bewusst nicht enthalten“ (sechs Sprachen) auf den belegten Stand gebracht: eQ-3 hat 2020 die Einstellung der MAX!-Cloud zum 01.07.2023 angekündigt; der lokale Betrieb bleibt unberührt; die Abschaltung und die Entfernung der offiziellen App aus den Stores sind nicht unabhängig bestätigt.
- Dokumentation: README neu gestaltet, Cloud-Aussage belegt. Die Abschaltung der MAX!-Cloud ist als Ankündigung von 2020 (Abschaltung zum 01.07.2023) mit Quellen dokumentiert; der Vollzug ist nicht unabhängig bestätigt. Die interne Versionshistorie ist aus der README entfernt.
- Dokumentation: Smart App Control. Die README behauptet nicht mehr, dass SAC nur mit einer Neuinstallation wieder eingeschaltet werden kann. Laut Microsoft-FAQ und dem Known-Issue-Hinweis zu KB5127648 lässt es sich auf unterstützten Geräten mit aktuellen Updates ohne Neuinstallation wieder einschalten. Ausschlussgründe (verwaltete Geräte, S-Modus, Diagnosedaten) und Quellen stehen in README.md und README.de.md.
- Sprachregel für die Dokumentation: Englisch ist primär, Deutsch ist das vollständige Gegenstück, gemäß der globalen Vorgabe. `docs/INDEX.md` und `docs/en/INDEX.md` legen nun fest, welche Datei welche Fassung ist. Der Inhalt der Dokumente hat sich nicht geändert.
- Dokumentation: Sponsoring als eigener Abschnitt in der README (EN/DE), nach dem Abschnitt Lizenz.
- Dokumentation: README auf Englisch (Primärfassung), Deutsch, Französisch und Spanisch, mit einer Sprachleiste ganz oben in jeder Datei.

### Behoben

- Der Log-Export wird standardmäßig redigiert. IP-Adressen, Seriennummern und Funkadressen werden im exportierten ZIP durch `[IP]`, `[SERIAL]` und `[RF]` ersetzt; bekannte Namen wie bisher. Auch sechsstellige Hex-Folgen in Großbuchstaben werden ersetzt, daher werden auch unbeteiligte Folgen dieser Form redigiert. `LogExportOptions.RedactPersonalData` bleibt erhalten und lässt sich im Code auf `false` setzen.
- Die IPv4-Prüfung für die Netzwerkeinstellungen lehnt führende Nullen ab (zum Beispiel `001.2.3.4`, `010.0.0.1`). `0.0.0.0` und `255.255.255.255` bleiben gültig.

## [1.0.0] - 2026-12-05

### Hinzugefügt

- Einzelgerät-Sollwert: `SetDeviceTemperatureAsync` sendet einem Heizkörperthermostat ein Telegramm mit Flag 00 (ohne Raum-Flag), Modusbit Manuell und Temperatur in Byte 10. Raumbefehle bleiben unverändert. Beleg: `BEOBACHTUNG` aus dem Livetest am 04./05.12.2026 (Stichprobe 2, keine Nachbaränderung beobachtet); Konfidenz mittel, auf der Hardware nicht wiederholt.
- App-Icon: Thermostat-Skala mit Flamme, verwendet für Fenster, Tray, Taskleiste und die Windows-exe. Die SVG-Quelle liegt in `assets/icon/`; der Windows-Build bettet ein `.ico` mit mehreren Größen ein.

### Geändert

- Die Cube-Sitzung wird nur bei Bedarf geöffnet. Sie schließt nach 60 s ohne Befehl oder Verbindungsaufbau (`CubeConnectionOptions.IdleDisconnectTimeout`, konfigurierbar). Ein Befehl auf geschlossener Sitzung verbindet auf demselben Endpoint neu. Der Cube erlaubt nur eine TCP-Session, eine dauerhaft offene Sitzung kann daher andere Clients blockieren. Entscheidung und Begründung: `docs/ARCHITECTURE.md`, ADR-13. Kein Hardware-Test durchgeführt.
- Ein Gerät, dessen `L:`-Block das Initialized-Bit nicht trägt, wird als „Verbindung verloren“ angezeigt (neu: `DeviceStateInfo.LinkLost`). Sein Block setzt keinen Sollwert, Modus oder keine Temperatur mehr im Raum.
- Verlieren drei oder mehr Geräte im selben `l:`-Abruf die Verbindung, erscheint eine Meldung. Die App setzt den Cube nicht automatisch zurück.
- Das Tray-Symbol nutzt das App-Icon, für 16 px vereinfacht.

### Behoben

- Fenster- und Tray-Symbol zeigten unter Windows das Standard-.NET-Symbol. Jetzt wird das eingebettete Multi-Size-`app-icon.ico` verwendet.
- `start.cmd` startet die eigene exe `MaxCube.UI.Desktop.exe` statt die DLL über den dotnet-Host, daher zeigt der Prozess das App-Icon.
- Die Version steht einmal in `Directory.Build.props` (1.0.0); ein Test prüft, dass Fenstertitel und Assembly-Version übereinstimmen.

### Verifikation

- Hardwarefreie Tests decken die Frame-Bytes des Einzelgerätebefehls, Verbindungsverlust mit Raumwerten, den reinen Gerätesendepfad, die Schwelle des Massenereignisses, das Laden der Icons und die Versionsprüfung ab. Für dieses Release wurde kein Hardware-Schreibtest durchgeführt.
- Build mit 0 Warnungen / 0 Fehlern und 596/596 hardwarefreie Tests grün (Domain 67, Application 104, Protocol 205, Infrastructure 77, UI 143) mit dem SDK 10.0.404. Das Desktop-Paket wurde als frisches, selbstständiges Publish geprüft.

## [0.9.0-a] - 2026-12-05

### Hinzugefügt

- App-Icon: Thermostat-Skala mit Flamme. Die SVG-Quelle liegt in `assets/icon/`, dazu PNG-Exporte von 16 bis 256 px und ein Windows-`.ico` mit mehreren Größen. Das Icon erscheint im Fenster, im Tray, in der Taskleiste und in der Windows-exe. Keine funktionale Änderung.
- Einzelgerät-Sollwert: `SetDeviceTemperatureAsync` sendet einem Heizkörperthermostat ein Telegramm mit Flag 00 (ohne Raum-Flag), Modusbit Manuell und Temperatur in Byte 10. Raumbefehle bleiben unverändert. Beleg: `BEOBACHTUNG` aus dem Livetest am 04./05.12.2026 (Stichprobe 2, keine Nachbaränderung beobachtet); Konfidenz mittel, auf der Hardware nicht wiederholt.

### Geändert

- Das Tray-Symbol nutzt das App-Icon statt eines gezeichneten orangefarbenen Punkts. Das Icon ist für 16 px vereinfacht: dickerer Ring, ohne Punkt, einfachere Flamme.
- Die Cube-Sitzung wird nur bei Bedarf geöffnet. Sie schließt nach 60 s ohne Befehl oder Verbindungsaufbau (`CubeConnectionOptions.IdleDisconnectTimeout`, konfigurierbar). Der Watchdog (`l:`-Abfrage, Keepalive) läuft nur bei offener Sitzung. Ein Befehl auf geschlossener Sitzung verbindet auf demselben Endpoint neu; Verbindungsfehler werden wie bisher gemeldet. Der Cube erlaubt nur eine TCP-Session, eine dauerhaft offene Sitzung kann daher andere Clients blockieren. Entscheidung und Begründung: `docs/ARCHITECTURE.md`, ADR-13. Kein Hardware-Test durchgeführt.
- Ein Gerät, dessen `L:`-Block das Initialized-Bit nicht trägt, wird als „Verbindung verloren“ angezeigt (neu: `DeviceStateInfo.LinkLost`). Sein Block setzt keinen Sollwert, Modus oder keine Temperatur mehr im Raum; zuvor konnte ein solcher Block als Automatik mit 0 °C erscheinen.
- Verlieren drei oder mehr Geräte im selben `l:`-Abruf die Verbindung, erscheint eine Meldung. Die App setzt den Cube nicht automatisch zurück.

### Behoben

- Fenster- und Tray-Symbol zeigten unter Windows das Standard-.NET-Symbol statt des App-Icons. Ursache: Das PNG wurde über einen Bitmap-Umweg ohne Größenauswahl in ein Icon umgewandelt. Windows nutzt jetzt das eingebettete Multi-Size-`app-icon.ico`. Der Selbsttest lädt beide App-Icons über die echte Ladefunktion.
- `start.cmd` startete die DLL über den dotnet-Host, daher zeigte der Prozess das .NET-Symbol. Jetzt startet es die eigene exe `MaxCube.UI.Desktop.exe` (mit App-Icon); ein Test prüft das.
- Version auf `0.9.0-a` erhöht, damit sich ein Build von 0.9.0 unterscheiden lässt. Die Version steht einmal in `Directory.Build.props`; ein Test prüft, dass Fenstertitel und Assembly-Version übereinstimmen.

### Verifikation

- Hardwarefreie Tests decken die Frame-Bytes des Einzelgerätebefehls, Verbindungsverlust mit Raumwerten, den reinen Gerätesendepfad und die Schwelle des Massenereignisses ab. Für diese Änderung wurde kein Hardware-Schreibtest durchgeführt.
- Release-Build mit 0 Warnungen / 0 Fehlern und 577/577 hardwarefreie Tests grün (Domain 67, Application 100, Protocol 201, Infrastructure 73, UI 136). `dotnet format --verify-no-changes` ohne Befund. Ausgeführt unter WSL2 (Debian 13, .NET 10). Kein Hardware-Schreibtest.

## [0.8.3] - 2026-11-27

### Behoben

- ** Explizite Aktionen protokollieren jetzt ihren echten Aktionsnamen (z. B. „Verbinden“ oder „Cube suchen“) statt des Fehlerprefixes; ohne ausdrücklichen Namen erscheint ein neutrales „Aktion gestartet.“. Der leise Cube-Reiter-Read schreibt nach einem fehlgeschlagenen Abschnitt kein generisches „Aktion abgeschlossen.“ mehr. Ausnahmeprotokolle enthalten jetzt die inneren Ursachen, damit sich ein UDP-Timeout von einer verworfenen Antwort unterscheiden lässt.
- ** UDP-Netzwerkkonfigurationslesungen folgen jetzt der `assertNotConnected()`-Regel des Originalclients: Die TCP-Session wird vor der `c`-Anfrage getrennt und in einem `finally`-Block bei Erfolg, Fehler oder Abbruch wiederhergestellt. Innerhalb jedes 2-s-Empfangsfensters verbrauchen fehlerhafte Datagramme keinen Versuch; auch der Originalclient empfängt solange weiter, bis eine gültige Antwort vorliegt. Die Originalregel ist ein Codebeleg; ob dieser Cube UDP bei aktiver TCP-Verbindung verweigert, bleibt ohne Hardwaretest `UNBEKANNT`.

### Verifikation

- ** Build 0 Warnungen/0 Fehler und 564/564 hardwarefreie Tests grün unter Windows und Debian 13 (WSL2) — Domain 64, Application 92, Protocol 200, Infrastructure 72, UI 136. `dotnet format --verify-no-changes`, die NuGet-Schwachstellenprüfung und das YAML-Parsing beider Workflows sind grün; `--selfcheck` meldet `OK` mit 0.8.3 in Debug- und selbstständigen Publish-Ausgaben auf beiden Systemen. Sechs neue Regressionstests decken Aktionsnamen, innere Ursachen, keinen falschen Erfolg nach leisem Fehler, UDP-Lesungen ohne TCP mit Wiederverbindung bei Erfolg und Fehler sowie das Überspringen fehlerhafter Datagramme ab. Es wurde kein Hardware-Schreibtest durchgeführt; die genaue UDP-Ursache bleibt `UNBEKANNT`.

## [0.8.2] - 2026-11-27

### Behoben

- ** Explizite Aktionen laufen nicht mehr während des leisen Cube-Reiter-Reads. `IsCubeAutoReading` sperrt Admin-Befehle und schützt `RunAsync`, damit Aktionen nicht in das kurze Fenster laufen, in dem `ReloadAsync` `_current` temporär auf null setzt (Muster der gemeldeten `InvalidOperationException`). Das UDP-Port-Gate serialisiert Discovery, Netzwerkkonfiguration und Reboot auf dem festen lokalen Port 23272; ein Bind-Fehler erscheint jetzt als `CubeCommunicationFailedException` statt als rohe `SocketException`.
- ** Das Protokoll enthält jetzt den Start jeder expliziten Aktion, Ausnahmetyp plus Detail (`SocketError`/nativer Code bei Socket-Fehlern) und eine Warnung je fehlgeschlagenem Abschnitt des Auto-Reads. Das Kundenprotokoll enthielt nur den Typnamen, wodurch die beiden Fehler um 11:48 nicht zuordenbar waren.

### Verifikation

- ** Build 0 Warnungen/0 Fehler und 558/558 hardwarefreie Tests grün — Domain 64, Application 90, Protocol 200, Infrastructure 71, UI 133; `dotnet format --verify-no-changes` unter Windows und Debian 13 (WSL2) grün; `--selfcheck` `OK` mit 0.8.2 auf beiden Systemen. Neue Tests decken parallele UDP-Lesungen, einen als `CubeCommunicationFailedException` gewrappten Portkonflikt, gesperrte Admin-Befehle während des leisen Reads und Exception-Details im Log ab. Die genutzten Klicks bleiben `UNBEKANNT`, weil das Originalprotokoll keinen Stacktrace enthielt; das Race ist jedoch durch Code und Regressionstests belegt. Es wurde kein Hardware-Schreibtest durchgeführt.

## [0.8.1] - 2026-11-27

### Behoben

- ** Der `Temporary`-Endzeit-Datumsauswähler in Räume- und Haus-Reiter zeigte `System.InvalidCastException: Could not convert '…' (System.DateTime) to 'System.Nullable`1[System.DateTimeOffset]'`. `DatePicker.SelectedDate` ist in Avalonia 12 ein `DateTimeOffset?`, `TemporaryEndDate` war aber als `DateTime?` bereitgestellt. Die Property ist jetzt ein `DateTimeOffset?` (Datumsteil; Zeit und Offset bleiben erhalten). Ein Headless-Test rendert das echte Fenster, prüft, dass der Picker keinen Validierungsfehler hat, und dass ein gewähltes Datum zurückgeschrieben wird.

### Verifikation

- ** Build 0 Warnungen/0 Fehler und 554/554 hardwarefreie Tests grün — Domain 64, Application 90, Protocol 200, Infrastructure 69, UI 131; `dotnet format --verify-no-changes` grün.

## [0.8.0] - 2026-11-27

### Hinzugefügt

- ** Der `Temporary`-Modus akzeptiert jetzt in Räume- und Haus-Reiter eine freie Endzeit. Im Protokoll bleibt die 30-Minuten-Rundung; die festen `1 h`-Labels wurden durch sprachneutrale Endzeit-Labels in allen sechs Sprachen ersetzt.
- ** Schaltpunkte im Wochenprogramm lassen sich über einen eigenen Griff auf die Tagesleiste ziehen. Der Drop schnappt auf 5 Minuten, stellt die zeitliche Reihenfolge wieder her, behält `00:00` als letzten Punkt und prüft die 13-Punkte-Grenze; ungültige Drops ändern nichts. Die Schnellbearbeitungs-Buttons bleiben klickbar.
- ** Wake-up (`z:`) steht als ausdrücklich bestätigte Aktion für den im Konfigurations-Reiter gewählten Raum zur Verfügung. Sie läuft über den normalen Schreib-Gate und das Audit-Log und wird nie in andere Schreibpfade eingebettet. `A:` bestätigt nur die Annahme durch den Cube, nicht die Wirkung an Geräten.
- ** Release-Archive enthalten `SHA256SUMS.txt`; die Datei wird im Release-Workflow erzeugt und in der Step-Summary angezeigt. Es handelt sich um reine Prüfsummen, nicht um eine Signaturbehauptung.

### Geändert

- ** Wochenprofil-, Konfigurations-/Wartungs-/Wake-up- und Geräte-/Struktur-Reiter behalten jeweils eine eigene Raumauswahl; Kopierbefehle nutzen den Quellraum des jeweiligen Reiters, und der Dirty-Zustand wird pro Reiter verfolgt.
- ** `*.cs`-Dateien und `.editorconfig` erzwingen LF-Zeilenenden, damit `dotnet format --verify-no-changes` unter Windows und Debian dasselbe Ergebnis liefert. Leerraum-Befunde in bestehenden Protokollquellen/-tests wurden korrigiert.
- ** Wake-up nutzt jetzt denselben Schreib-Gate (`!IsStale` und eine lives Konfigurationslesung) wie die anderen Konfigurationsbefehle; ein Regressionstest deckt gepufferte und veraltete Zustände ab.

### Verifikation

- ** Build 0 Warnungen/0 Fehler und 553/553 hardwarefreie Tests grün unter Windows 10 und Debian 13 (WSL2) - Domain 64, Application 90, Protocol 200, Infrastructure 69, UI 130. `dotnet format --verify-no-changes`, NuGet-Schwachstellenprüfung und YAML-Parsing beider Workflows waren grün; `--selfcheck` meldete `OK` mit 0.8.0 auf beiden Systemen und in beiden selbstständigen Publish-Paketen. Für Wake-up wurde kein Hardware-Schreibtest hinzugefügt: `WakeupCommand` ist nur über die ausdrücklich bestätigte Benutzeraktion erreichbar.

## [0.7.0] - 2026-11-27

### Hinzugefügt

  `[session]` for connect/disconnect, `[reconnect]` for a successful reconnect and `[system]`
  for handled structural failures. The diagnostic report additionally lists the last
  connection, the last unreachable event and the last successful reconnect. The new retention
  label and hint are translated into all six supported languages.
- ** Audit-Einträge tragen jetzt einen sprachneutralen Quell-Tag: `[user]` für
  Benutzeraktionen, `[session]` für Verbinden/Trennen, `[reconnect]` für eine erfolgreiche
  Wiederverbindung und `[system]` für behandelte Strukturfehler. Der Diagnosebericht nennt
  zusätzlich die letzte Verbindung, den letzten `Unreachable`-Zeitpunkt und die letzte
  erfolgreiche Wiederverbindung. Die neuen Aufbewahrungstexte sind in allen sechs Sprachen
  übersetzt.

### Geändert

  On startup, entries older than the cutoff are removed with a parameterised
  `DELETE FROM audit_log ... julianday(at) < julianday($cutoff)`; no schema migration is needed.
  The read limit remains 500 entries in the API and 100 in the UI. This replaces the earlier
  manual deletion procedure; the documented diagnosis remains local and unsent.
- ** `audit.retentionDays` ist eine neue Einstellung im Reiter „Einstellungen“ (1..365
  Tage, Default 30). Beim Start werden Einträge vor der Grenze mit einem parametrisierten
  `DELETE FROM audit_log ... julianday(at) < julianday($cutoff)` entfernt; eine
  Schema-Migration ist nicht nötig. Das Leselimit bleibt 500 Einträge in der API und 100 in der
  UI. Damit entfällt das bisherige manuelle Löschen; die Diagnose bleibt lokal und wird nicht
  versendet.

### Verifikation

  (WSL2) — Domain 64, Application 86, Protocol 198, Infrastructure 68, UI 113 — and
  `--selfcheck` `OK` at version 0.7.0. New regression tests cover source tags, cutoff-based
  deletion, clamping of the retention window, reconnect timestamps in the diagnostic report
  and persistence of the new setting. The read-only opt-in hardware regression remained green.
- ** Build 0 Warnungen/0 Fehler; 529/529 Tests grün unter Windows und Debian 13 (WSL2)
  (Domain 64, Application 86, Protocol 198, Infrastructure 68, UI 113), `--selfcheck` `OK` mit
  Version 0.7.0. Neue Regressionstests decken Quell-Tags, Löschen an der Altersgrenze,
  Begrenzung des Aufbewahrungsfensters, Reconnect-Zeitpunkte im Diagnosebericht und das
  Persistieren der neuen Einstellung ab. Der rein lesende opt-in Hardwaretest blieb grün.

## [0.6.9] - 2026-11-27

### Geändert

  headless tests). The XAML still uses reflection bindings (`x:CompileBindings="False"`);
  `Watermark` was replaced by `PlaceholderText`. UI tests now use xUnit v3 with
  `xunit.runner.visualstudio` 3.1.5, so they remain discoverable by `dotnet test` and still
  produce TRX artifacts (no `MTP0001` warning). Reason: the open Dependabot PRs #8 and #10
  were not mergeable individually (AVLN2100 / `TypeLoadException` in the headless test host).
  The initial residual risk (real desktop rendering and real hardware not verified) was closed
  later in this sweep; see the verification entry below.
- ** Avalonia auf 12.2.0 angehoben (UI, Desktop, Themes und Headless-Tests gemeinsam). Die
  XAML nutzt weiterhin Reflection-Bindings (`x:CompileBindings="False"`), `Watermark` wurde durch
  `PlaceholderText` ersetzt. Die UI-Tests laufen auf xUnit v3 mit `xunit.runner.visualstudio`
  3.1.5; dadurch bleiben sie unter `dotnet test` auffindbar und schreiben weiterhin TRX-Artefakte
  (ohne `MTP0001`-Warnung). Grund: die offenen Dependabot-PRs #8 und #10 waren einzeln nicht
  mergebar (AVLN2100 bzw. `TypeLoadException` im Headless-Testhost). Das anfängliche Restrisiko
  (echte Desktop-Darstellung und echte Hardware ungeprüft) wurde später im selben Sweep
  geschlossen; siehe den Verifikations-Eintrag unten.

### Behoben

  `OperationGate` like every other write path. The audit entry uses the lease token so
  `CancelActiveOperation()` also takes effect after a successful UDP write
  (`CubeApplicationService.Admin.cs:838-861`).
- ** `WriteNetworkConfigurationAsync` läuft jetzt wie alle anderen Schreibpfade über
  `RequireOnline()` und das `OperationGate`. Der Audit-Eintrag nutzt den Lease-Token, damit
  `CancelActiveOperation()` auch nach einem erfolgreichen UDP-Schreiben wirkt
  (`CubeApplicationService.Admin.cs:838-861`).
  `DisposeAsync`; previously one CTS remained per temperature window.
- ** Das Bündelungs-`CancellationTokenSource` wird nach Abbruch und beim Dispose freigegeben;
  zuvor blieb pro Temperaturfenster ein CTS zurück.
  a daily log can no longer be deleted during an append.
- ** `FileAppLog.Cleanup` hält jetzt dieselbe Dateisperre wie Schreiben, Lesen und Export; ein
  Tageslog kann nicht mehr während eines Appends gelöscht werden.
  the error is reported as a localised warning.
- ** Ein werfender `StateChanged`-Subscriber beendet nicht mehr den Prozess (`async void`); der
  Fehler erscheint als lokalisierte Warnung.
  `file:line` references were corrected.
- ** Veraltete Testzahlen (488/488, 442/442), die Versionsangabe in `README.de.md` und veraltete
  `Datei:Zeile`-Verweise wurden korrigiert.
  now point to `../../README.md`; stale `file:line` references in DEVELOPMENT, API,
  TROUBLESHOOTING and `README.de.md` match the current code again; current-state version
  references in both DEVELOPMENT files, ARCHITECTURE/DATABASE and the RUNBOOKs read 0.6.9;
  the EN index back-link and the untranslated comment lines were corrected; the `RelayCommand`
  inventory is 62 and the
  translation-completeness test is named exactly; two German typos (`local` to `lokal`,
  `Geleste` to `Gelesene`) were removed.
- ** Zwölf risikoarme Sweep-Befunde behoben: drei kaputte `../README.md`-Links in `docs/en/`
  zeigen jetzt auf `../../README.md`; veraltete `Datei:Zeile`-Verweise in DEVELOPMENT, API,
  TROUBLESHOOTING und `README.de.md` passen wieder zum Code; Versionsangaben zum Ist-Zustand in
  beiden DEVELOPMENT-Dateien, in ARCHITECTURE/DATABASE und in den RUNBOOKs lauten 0.6.9; der
  EN-Index-Rücklink und die unübersetzten Kommentarzeilen wurden korrigiert; das
  `RelayCommand`-Inventar beträgt 62 und der
  Übersetzungsvollständigkeitstest ist namentlich benannt; zwei deutsche Tippfehler
  (`local` zu `lokal`, `Geleste` zu `Gelesene`) wurden entfernt.

### Verifikation

  (WSL2) — Domain 64, Application 84, Protocol 198, Infrastructure 66, UI 107 — and
  `--selfcheck` `OK`. New regression tests cover the offline lock and cancellation of the
  network write path, log retention and a throwing `StateChanged` subscriber. With the
  user-released endpoint `<cube-ip>:62910` (HA integration disabled), the read-only opt-in
  hardware test `Hardware_disconnect_releases_the_only_cube_session` also passed 1/1. After
  installing `Microsoft.WindowsDesktop.App 10.0.15`, the real desktop window started and a
  `PrintWindow` screenshot evaluated with Windows OCR showed the rendered UI (host/port,
  buttons, all tabs, temperatures). All 25 `docs/*.md` files now have English translations in
  `docs/en/`; they are machine-created with a `native-speaker review pending` notice.
- ** Build 0 Warnungen/0 Fehler; 519/519 Tests grün unter Windows und Debian 13 (WSL2)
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
  all current-state version references now read 0.6.9.
- ** Ein Linkcheck über alle `docs/**/*.md` findet nach der Korrektur keine fehlerhaften
  relativen Links; alle Versionsangaben zum Ist-Zustand lauten nun 0.6.9.

## [Unreleased]

## [0.9.0] - 2026-12-04

### Hinzugefügt

- Geräte mit schwacher Batterie zeigen „Batterie schwach“ in der Geräteliste. Das Flag kommt aus dem Cube-Zustand und wird im Cache gespeichert (Schema 2, automatische Migration). Die Warnung bleibt 15 Minuten nach dem letzten schwachen Befund aktiv, damit ein flackerndes Flag in der Liste nicht blinkt.
- Raumtemperatur- und Modus-Befehle werden 300 s nach dem Senden gegen den nächsten vom Cube gelesenen Zustand geprüft. Bei Abweichung erscheint eine Warnung; es wird nichts automatisch erneut gesendet. Wochenprofile, Raumkonfiguration und Ventilwerte werden noch nicht geprüft.

### Geändert

- Funkbefehle (Raumtemperatur, Betriebsmodus, Wochenprofil, Raumkonfiguration, Ventilfunktionen, Wandthermostat-Anzeige, Wake-up) werden abgelehnt, solange die letzte Funkmessung mindestens 90 % Funkauslastung zeigt, und 180 s nach dieser Messung. Bisher erschien ab 80 % nur ein Hinweis, und die Befehle wurden weiter gesendet. Die Pause verhindert Wiederholungsstürme bei hoher Auslastung, wie sie am Cube beobachtet wurden (`docs/HARDWARE-VERIFY.md:232`; ha-maxcube `const.py:21`).

### Dokumentation

- Belegstufen korrigiert: `0x22` (Gruppenadresse) ist protokollbelegt; der Read-back nach 7+6 gilt für die `0x11`-Felder, nicht für das Wochenprogramm; die Bedeutung des Funkbudgets folgt Bouni `protocol.md`; die Cloud-Abschaltung zum 01.07.2023 ist als Ankündigung dokumentiert, nicht als bestätigte Tatsache, in der Doku und im Hinweis „Bewusst nicht enthalten“ der App (alle sechs Sprachen).

### Behoben

- Der Hinweis nach dem Verschieben eines Thermostats ist in allen sechs Sprachen übersetzt. Bisher kam der deutsche Satz direkt aus der Anwendungsschicht. `MoveDeviceAsync` liefert jetzt einen Code (`DeviceMoveNotice`).

## [0.6.8] - 2026-11-26

### Behoben

- Trennen liest nach `q:` jetzt bis zum echten EOF statt nur bis zur ersten Zeile. Der Cube
  sendet eine Abschlusszeile (z. B. `M:…`) und erst danach EOF; die frühere Implementierung
  schloss den Socket nach der Abschlusszeile und konnte die einzige TCP-Session am Cube
  hängen lassen. `CubeGateway.AwaitDisconnectEofAsync` nutzt nun ein gemeinsames 200-ms-Budget
  für alle Zeilen bis EOF (`CubeGateway.cs:453-474`).
- Neuer opt-in Hardware-Regressionstest `Hardware_disconnect_releases_the_only_cube_session`
  (`CubeGatewayTests.cs:97-125`): Connect → Trennen → Connect am Originalgerät. Der Endpoint
  kommt ausschließlich aus `MAXCUBE_HARDWARE_ENDPOINT=<host>:<port>`; im Code und im
  Connect-/Reconnect-Pfad ist keine feste Adresse verdrahtet.

### Verifikation

- Build 0 Warnungen/0 Fehler; Debian 13 (WSL2) **514/514** Tests ohne Hardware-Endpoint und
  **515/515** mit gesetztem Endpoint. Der neue simulierte Test
  `Disposal_drains_the_final_cube_line_before_eof` (`CubeGatewayTests.cs:65`) bildet `M:`-Zeile
  plus EOF nach `q:` ab.
- Nutzerbericht 17:19–17:20 Uhr: Nach `Verbinden → Trennen` per Schaltfläche blieb der Cube
  über 20 Minuten auf TCP 62910 unerreichbar (`maxcube-20261126.log:76-82`), obwohl Ping
  funktionierte und kein anderer Client lief. Nach der Wiedererreichbarkeit um 18:36 Uhr
  schloss der Hardwaretest **1/1** grün ab: zwei vollständige Connect-/Trenn-Zyklen hintereinander.
  Kein Schreib-, Reboot- oder Werksresetbefehl; `nmap` bleibt außerhalb des App-Pfads.
- PR [#27](https://github.com/Ebenhoeh80/xplat-maxcube/pull/27) hat **7/7** Checks grün;
  der Hardwarebeleg lag vor dem Merge vor. Tag und Release wurden nach dem Merge erstellt.

### Release

- PR [#27](https://github.com/Ebenhoeh80/xplat-maxcube/pull/27) wurde als Squash `2b88567`
  in `main` gemergt; alle sieben Checks waren grün. Der annotierte Tag `v0.6.8` zeigt erst
  nach dem Merge auf diesen Commit. Der Release-Lauf `45870498515` war grün; das Release
  [v0.6.8](https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.6.8) ist veröffentlicht.
- Geprüfte Assets: `xplat-maxcube-0.6.8-win-x64.zip` (SHA-256
  `1d6c9b83f5e3c0905e35cec2a9cecaf47b8bd35db0bb5d00fa8fb27711907612`) und
  `xplat-maxcube-0.6.8-linux-x64.zip` (SHA-256
  `3f1d4ecb21cfbf2d877c4c2120b2f4ab65420c4785a597b672d7c07516086e00`). Beide Digests
  stimmen mit der GitHub-API überein, und beide heruntergeladenen Pakete liefen fensterlos
  mit `SELFCHECK OK … 0.6.8 … SQLite ok` unter Windows 10.0.26300 und Debian GNU/Linux 13
  (trixie), jeweils Exitcode 0.
- Der Doku-Nachtrag der Release-Belege erfolgt ohne neues Tag; `v0.6.8` bleibt auf `2b88567`.

## [0.6.7] - 2026-11-26

### Behoben

- Sprachwechsel aktualisiert jetzt auch die von Avalonia gerenderten Überschriften, Reiter und
  Gerätetexte. Ursache war nicht der Textkatalog, sondern die XAML-Indexerbindung: Ein
  `PropertyChanged("Item[]")` auf dem `Localizer` lässt Avalonia `{Binding Loc[…]}` nicht neu
  auswerten. Die Ansicht bindet nun an ein austauschbares `Labels`-Objekt
  (`MainWindow.axaml`, `MainWindowViewModel.cs`, `MainWindowViewModel.Admin.cs`).
- Der interne `Localizer` bleibt stabil, damit Tray-Menü und abonnierende Kind-Viewmodels den
  Sprachwechsel weiterhin erhalten; nur die XAML-Bindungsquelle wird ersetzt.

### Verifikation

- Build 0 Warnungen/0 Fehler; Debian 13 (WSL2) **513/513** Tests grün;
  `SELFCHECK OK … 0.6.7 … SQLite ok`.
- Neue Headless-Render-Tests mit echtem `MainWindow` und Fluent-Theme: DE→EN für Verbinden,
  Trennen, Reiter „Geräte“, Überschrift „Gerät“ und Gerätetyp sowie DE→EN/FR/IT/NL/PL für
  dieselben Gerätetexte (`HeadlessLanguageTests.cs`).
- Hardwaresonde am Original-Cube: nach `q:` EOF in 9–16 ms, anschließend TCP-Connect mit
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
- Geprüfte Assets: `xplat-maxcube-0.6.7-win-x64.zip` (SHA-256
  `8e9fdec601730e4c6231c5b26c092aa1e0f339009e66ef7e9756728096c7a977`) und
  `xplat-maxcube-0.6.7-linux-x64.zip` (SHA-256
  `4d8ae381e054b1d5343a9a598905ea47b97c1cf0e0d4bf75b09d187681c358fd`). Die lokal
  berechneten Hashes stimmen mit den GitHub-Digests überein; beide Pakete liefen
  fensterlos mit `SELFCHECK OK … 0.6.7 … SQLite ok` unter Windows 10.0.26300 und
  Debian GNU/Linux 13 (trixie).
- Der Doku-Nachtrag der Release-Belege erfolgt ohne neues Tag; `v0.6.7` bleibt auf
  `d452d82`.

## [0.6.6] - 2026-11-26

### Behoben

- Verbindungsfehler zeigen jetzt einen vollständig lokalisierten Ursachenhinweis im Dialog
  statt nur eines Generic-Texts: Timeout, nicht erreichbarer Endpoint, fehlender bzw.
  ungültiger Handshake, nicht unterstützte Firmware und bereits bestehende Verbindung.
  Alle sechs Sprachen folgen dem Sprachwechsel ohne Neustart; die rohe Ausnahme bleibt im
  Protokoll und im Datenstatus.
- Ein `nmap`-Portscan wurde bewusst **nicht** in den Verbindungs- oder Reconnect-Pfad
  eingebaut. Der vorhandene TCP-Connect mit 30-s-Grenze plus `H:`/`L:`/`C:`/`M:`-Handshake
  ist die maßgebliche Prüfung; nmap würde nur „Port offen“ melden und eine externe,
  rechtebehaftete Abhängigkeit einführen.

### Verifikation

- Build 0 Warnungen/0 Fehler; Windows und Debian 13 (WSL2) **507/507** Tests grün;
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
- Geprüfte Assets: `xplat-maxcube-0.6.6-win-x64.zip` (SHA-256
  `8565d463dadfb3f1768ed4fff62a15ee52f9d05f32a40e953f7f7bb785e01ffd`) und
  `xplat-maxcube-0.6.6-linux-x64.zip` (SHA-256
  `aefb701ee6074873bc1bb898da20d3dd73b526447ebb5881af33dd2ad68a9e80`). Die lokal
  berechneten Hashes stimmen mit den GitHub-Digests überein; beide Pakete liefen
  fensterlos mit `SELFCHECK OK … 0.6.6 … SQLite ok` unter Windows 10.0.26300 und
  Debian GNU/Linux 13 (trixie).
- Der Doku-Nachtrag der Release-Belege erfolgt ohne neues Tag; `v0.6.6` bleibt auf
  `05fa4c6`.

## [0.6.5] - 2026-11-26

### Behoben

- Beenden trennt jetzt in allen normalen Pfaden sauber vom Cube: Tray → „Beenden“ ruft
  `desktop.TryShutdown()` statt des forcierten `desktop.Shutdown()`. Damit läuft der
  Cleanup (Reconnect stoppen, `q:` senden, Socket/DB schließen, Lock freigeben) auch über
  das Tray. Ein zweites `ShutdownRequested` bricht das laufende Cleanup nicht mehr ab.
- Nach `q:` wartet das Gateway begrenzt auf EOF, bevor es den Socket schließt – wie der
  Herstellerclient in `DisconnectCubeCommand.java:15-19`. Der Socket wird auch bei einer
  hängenden Queue geschlossen; ein Reconnect nach dem Dispose kann keinen neuen Socket
  mehr öffnen.
- `CubeApplicationService` ist jetzt `IAsyncDisposable`: beim App-Ende werden
  Reconnect-Loop und Gateway-Event-Abos beendet, ohne ein zweites `q:` zu senden.
- Sprachwechsel: Formatargumente vom Typ `LocalizedValue` werden beim Re-Render in der
  neuen Sprache ausgewertet. Fehlerdialoge mit Code bleiben nach de→en→fr vollständig
  lokalisiert. Wochenprofil-Fehler und mehrere Protokollzeilen erscheinen nicht mehr als
  fest deutscher Rohtext.
- Zahlen- und Datumsformate folgen jetzt tatsächlich der UI-Sprache. Da die App mit
  `InvariantGlobalization=true` baut, trägt eine beschreibbare Kopie der invarianten
  Kultur die Trennzeichen und Kurzdatumsmuster pro Sprache – ohne ICU-Voraussetzung auf
  Linux. Protokoll- und Berechnungspfade bleiben weiterhin explizit invariant.

### Verifikation

- Build 0 Warnungen/0 Fehler; Windows und Debian 13 (WSL2) **501/501** Tests grün;
  `--selfcheck OK … 0.6.5 … SQLite ok` auf beiden Systemen.
- Neue Regressionstests: sauberer Tray-Exit (Quellprüfung), `q:` + EOF, `q:` genau einmal,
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
- Geprüfte Assets: `xplat-maxcube-0.6.5-win-x64.zip` (SHA-256
  `6163152c75eea9b83a4508d022be9959242aefe4d19708b418d52a901115e36b`) und
  `xplat-maxcube-0.6.5-linux-x64.zip` (SHA-256
  `2e16bb6df70d35fe571db8af39bd5fdaebf6cdef10bc3a99c529b820fa98b36b`). Beide
  liefen fensterlos mit `SELFCHECK OK … 0.6.5 … SQLite ok` unter Windows 10.0.26300
  und Debian GNU/Linux 13 (trixie).
- Der Doku-Nachtrag PR [#21](https://github.com/Ebenhoeh80/xplat-maxcube/pull/21)
  (`fb4bb8d`) folgte ohne neues Tag; `v0.6.5` bleibt auf `5af4edd`.

## [0.6.4] - 2026-11-26

### Behoben

- Sprachwechsel funktioniert jetzt auch beim zweiten und weiteren Wechsel: `LocalizedValue.In`
  behält die Renderfunktion, damit zwischengespeicherte Erfolgs-, Fehler-, Warn-, Vorschau-,
  Status- und Dirty-Texte nicht in der Sprache des ersten Wechsels erstarren.
- Enum-Werte in lokalisierten Sätzen kommen nicht mehr aus `Enum.ToString()`: Wochenprofil,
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

### Hinzugefügt

- Wartungsseite mit „Cube neu starten“ (UDP-Opcode `R`, genau einmal per Unicast) und
  „Werksreset des Cubes“ (TCP-Opcode `a:` über die bestehende Command-Queue). Beide sind
  nur mit eigener Checkbox, sichtbarer Vorschau und der separaten Bestätigung der
  Schreibvorschau ausführbar; der Werksreset hat eine zusätzliche Warnung. Beide laufen
  über Operation Gate und Audit. Es gibt keine automatische Ausführung.

### Verifikation

- Build 0 Warnungen/0 Fehler; Windows und Debian 13 (WSL2) 495/495 Tests grün;
  `--selfcheck OK … 0.6.4 … SQLite ok` auf beiden Systemen und in beiden heruntergeladenen
  Release-Paketen. Release-Lauf `45792581012` und Post-Merge-CI/CodeQL grün.
- Assets: `xplat-maxcube-0.6.4-win-x64.zip` SHA-256
  `da40f485e3d070a61e99f9bc35217812013364d7f480e3fe3817f7aa27c00104`;
  `xplat-maxcube-0.6.4-linux-x64.zip` SHA-256
  `3a514e0058fd2d715cb35895e207b2132c9371e5a2ff748cbe1cfdf5792e8ba3`.
- Hardwarewirkung von `a:`/`R` bleibt `UNBEKANNT`, weil bewusst kein zerstörender Test am
  Produktiv-Cube ausgeführt wurde. Eine Avalonia-Sichtprüfung aller sechs Sprachen steht aus.

## [0.6.3] - 2026-11-26

### Behoben

- Sprachwechsel aktualisiert jetzt alle sichtbaren Bereiche, nicht nur Titel, Hilfe und
  Räume: Statusleiste, Erfolgs-/Fehler-/Warntexte, Zeitstempel des Fehlers, Dirty-Hinweis,
  Beschäftigt-Overlay, Schreibvorschau inklusive noch nicht bestätigter Aktion, Funkauslastung,
  Zeitzone, Diagnose, Fundmeldung und Profilraumbezeichnung werden in der neuen Sprache
  neu erzeugt (`MainWindowViewModel.OnLanguageChanged`, `RefreshLocalizedBindings`).
- Wochentage, Raum- und Taster-Modi, Gerätetyp/-status, Funkstatus, Entkalkungstag und
  Zeitzonen-Presets kommen aus dem Katalog statt aus `Enum.ToString()`; Auswahl und
  Domänenwerte bleiben unverändert (`EnumLabels`, `EnumOption`, `MainWindow.axaml`).
- Fehlerhinweise für FR/IT/NL/PL bleiben nicht mehr englisch: Bekannte Codes erhalten einen
  lokalisierten Hinweis, `Command discarded` einen eigenen sechssprachigen Text
  (`ErrorCatalog.FindFirstCode`, `ErrorCatalog.IsCommandDiscarded`).
- Zahlen- und Zeitformate folgen der gewählten UI-Sprache; Protokoll- und Berechnungspfade
  bleiben bewusst invariant (`Localizer.ApplyCulture`).

### Geändert

- Der Selfcheck prüft jetzt in allen sechs Sprachen jeden Katalogschlüssel, nicht nur `Connect`.
- Version auf `0.6.3` (`Directory.Build.props:3`); Build 0 Warnungen/0 Fehler,
  488/488 hardwarefreie Tests grün, `--selfcheck OK` unter Windows und Debian 13 (WSL2).

## [0.6.2] - 2026-11-26

### Hinzugefügt

- Vorschau vor riskanten Schreibbefehlen: Wochenprofil senden/kopieren und
  Konfiguration senden/kopieren zeigen zuerst die konkreten Werte; erst nach
  „Jetzt senden“ wird ein Telegramm erzeugt. „Abbrechen“ verwirft die Vorschau
  ohne Cube-Zugriff (`MainWindowViewModel.RunAsync`, `ConfirmWriteCommand`,
  `CancelWriteCommand`, `MainWindow.axaml`).
- Sichtbarer Dirty-Hinweis für geänderte Wochenprofile und/oder Raumkonfiguration
  in der Statusleiste; erfolgreiches Senden setzt die jeweilige Basis zurück.
- Verständliche, lokalisierte Begründung, warum eine Schreibaktion gesperrt ist
  (offline, veraltet, nicht gelesen, kein Raum, kein geladenes Wochenprofil,
  keine Administration, laufende Aktion, keine Räume ausgewählt).
- Modales „Beschäftigt“-Overlay zeigt jetzt den konkreten Vorgang; alle neuen
  Texte existieren in DE/EN/FR/IT/NL/PL und die Bedienelemente haben Namen für
  Screenreader.

### Behoben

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

### Geändert

- Version auf `0.6.2` (`Directory.Build.props:3`); Build 0 Warnungen/0 Fehler,
  486/486 Tests grün, `--selfcheck OK` unter Windows und Debian 13 (WSL2).
  Veröffentlicht am 26.11.2026: Tag `v0.6.2` auf `7f45d5e`, Merge in `main`
  als `04e5c63` via PR #13; Release-Workflow und alle vier Pflicht-Checks grün,
  ZIPs für `win-x64` und `linux-x64` angehängt.

## [0.6.1] - 2026-11-25

Auswertung des Kundenprotokolls vom 25.11.2026: „Call from invalid thread" beim
Cube-Reiter, bei Netzwerk-/Cube-Einstellungen und widersprüchliche Protokollzeilen.

### Behoben

- Alle UI-Mutationen laufen über `IUiDispatcher`; `ConfigureAwait(false)` wurde aus
  dem ViewModel entfernt. Damit aktualisieren Status, Audit und Lesewerte nicht mehr
  vom Threadpool (`Call from invalid thread`, 09:41/09:45 im Kundenlog).
- Erfolgreiche Aktionen werden mit dem Erfolgstext protokolliert, nicht mit dem
  Fehlerprefix (`Temperatur konnte nicht gesendet werden: Temperatur gesendet.`).
- Das Ausschalten des Protokolls wird protokolliert, bevor der Store schweigestellt
  wird; Ein/Aus/Ein erzeugt jetzt drei nachvollziehbare Zeilen.
- `Command discarded` erhält einen konkreten Hinweis (MAX1008, Funkauslastung).

### Geändert

- Logzeilen tragen Thread-ID und UI-Marker, damit Supportfälle zuordenbar sind.
- `--selfcheck` prüft den Ein/Aus-Schalter des Protokolls.
- Version auf `0.6.1`.

## [0.6.0] - 2026-11-25

Kritischer Cognitive Walkthrough mit den Gremien UX, Architektur und QA: das
Diagnoseprotokoll ist opt-in, lokal sichtbar und exportierbar; die Statusleiste
zeigt Verbindung, Datenherkunft, letzte Aktion und Protokollstatus dauerhaft.
Gleichzeitig werden die gefährlichsten Erstnutzer-Fallen geschlossen.

### Hinzugefügt

- Opt-in-Protokoll (`log.enabled`, Standard aus): Schalter in „Einstellungen“
  und in der Statusleiste, wirkt ohne Neustart. Einträge mit INFO/WARN/ERROR
  zu Start, Verbinden/Trennen, Reconnect/Stale, Aktionen und Export
  (`src/MaxCube.UI/ViewModels/MainWindowViewModel.StatusBar.cs`).
- Lokaler Protokoll-Viewer im Status-Reiter mit Aktualisieren, Ordner öffnen
  und ZIP-Export ausschließlich auf Benutzerklick; kein Versand, kein Dialog,
  keine Funk-nutzlasten (`src/MaxCube.Infrastructure/Platform/FileAppLog.cs`).
- Echte Statusleiste: Verbindung mit Symbol und Text, Host/Port, Datenherkunft
  mit Leszeitpunkt, letzte Aktion mit Uhrzeit, Protokollstatus und Exportbutton.
  Stale/Reconnect erscheint nur noch einmal (`src/MaxCube.UI/Views/MainWindow.axaml`).
- Fehlerdialog mit Zeitstempel und Sprung zum Protokoll.
- Beim Start wird der zuletzt verbundene Endpoint aus dem lokalen Cache
  übernommen; die README-Behauptung „saved endpoint is used“ stimmt jetzt.

### Geändert

- Schreibzugriffe aus dem Cache sind nur offline erlaubt. Bei bestehender
  Verbindung blockiert `Cached` das Senden, damit keine veralteten Werte auf
  den Cube zurückgeschrieben werden (`src/MaxCube.UI/ViewModels/MainWindowViewModel.cs:280`).
- Der Cube-Reiter übernimmt beim automatischen Lesen weiterhin Lese- und
  Schreibstatus gemeinsam; ein zwischenzeitlicher Cache-Zustand bleibt sichtbar.
- Version auf `0.6.0`; 468/468 hardwarefreie Tests grün.

### scope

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

### Hinzugefügt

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

### Geändert

- Schreibbefehle für Räume, Haus, Struktur, Konfiguration, Zeitzone, NTP und
  Netzwerk setzen eine echte Lesung voraus; `Stale` und Offline sperren zusätzlich.
- `CubeSnapshot.CapturedAt` wird als Cache-Zeitpunkt in der Anzeige verwendet.

### Behoben

- Verbindungsabbruch setzt alle Bereichsstatus auf „nicht gelesen“ und leert
  Firmware-, Funkauslastungs- und Diagnosetext.
- Lesende Hardwareverifikation gegen `<cube-ip>:62910` bestätigt unveränderte
  Baseline (Serial `<cube-serial>`, FW `275`, 6 Räume, 9 Geräte).

### scope

- Weiterhin keine Cloud, kein Jetty, kein Browser, kein HTTP-Update-Check und
  keine Firmware-Schreibfunktion. UDP-Broadcast nur über „Cube suchen“.

[0.5.0]: https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.5.0
[0.4.0]: https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.4.0

First public release under the name **xplat-maxcube**.

### Hinzugefügt

- Golden-capture protocol tests built from real hardware traffic of the original
  Cube (`<cube-ip>`, serial `<cube-serial>`, firmware `275`).
- Wire-format test for the Java-style group-header variant of `0x20`/`0x21`.
- Real 42-byte UDP `c` response fixture with decoded gateway and subnet mask.
- Repository documentation: `README.md`, `LICENSE` (MIT), `CHANGELOG.md`,
  `CONTRIBUTING.md` and an automated release workflow.

### Geändert

- **Breaking (protocol):** `SetRoomValveFunctionsCommand` (`0x12`) now emits the
  14-byte Java-compatible frame instead of the previous 17-byte frame.
- **Breaking (protocol):** `RemoveGroupAddressCommand` (`0x23`) now emits 11 bytes
  with the room ID in byte 10, matching the Java client.
- Link/unlink flows now also emit the Java group-header radiogram with room ID and
  anchor thermostat, while keeping the direct pairwise links.
- UDP network configuration now decodes and re-encodes the Java field order
  IP, gateway, subnet mask, DNS 1, DNS 2, DHCP, encryption.
- Version bumped from `0.3.0` to `0.4.0`.

### Behoben

- Discovery and UDP configuration now bind the local socket to port `23272`
  instead of an ephemeral port; discovery returns real Cube answers again.
- `S:` send status is documented and decoded correctly as
  `S:<dutyHex>,<discarded>,<freeHex>`; values above zero are airtime/free slots,
  not error codes.

### scope

- No cloud, remote access, Jetty, browser, HTTP update check or firmware writing.
  No Cube or network write access without an explicit user action.
  UDP broadcast is only sent when the user chooses "Cube suchen".
