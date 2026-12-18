# 18.12.2026 - Verbindungsfehler bei leerer `M:`-Zeile

## Befund

- Das Anwendungsprotokoll vom 18.12.2026 meldet beim Verbinden mehrfach:
  `CubeCommunicationFailedException: M: line has 0 arguments instead of 3.`
- Eine rein lesende TCP-Sonde am Cube auf Port 62910 zeigte die initiale Antwortfolge
  `H:`, `M:` (leer), `C:`, `L:` (leer).
- Der Herstellerclient ignoriert `M:`-Zeilen ohne drei Argumente
  (`decompiled/localbackend/sources/de/eq3/max/il/local/CubeConnection.java:172-180`).

## FAKT

- Ursache war die strikte Parserannahme in `StateReceiver.ConsumeMetadata`: jede `M:`-Zeile
  musste exakt drei Argumente haben. Eine leere `M:`-Zeile brach den Verbindungsaufbau ab.
- Der Fix akzeptiert ausschließlich die wörtliche Zeile `M:` als "keine Metadaten".
  Andere `M:`-Formen bleiben unverändert validiert.
- Der Connectpfad verarbeitet danach `C:` und `L:` normal; `RawCubeState.IsComplete` bleibt
  wahr, `CubeStateAssembler` erzeugt bei fehlenden Metadatenblöcken ein leeres Snapshot.

## Änderungen

- `src/MaxCube.Protocol/State/StateReceiver.cs`: leere `M:`-Zeile wird als fehlende Metadaten
  behandelt.
- `src/MaxCube.Infrastructure/Connectivity/CubeGateway.cs`: bei leerer M:-Antwort wird nur
  ein gültiger Cache-Snapshot derselben Seriennummer angewandt. Cache-Lese- oder Restoresfehler
  werden als `CacheUnavailable` geführt und dürfen den Live-Connect nicht scheitern lassen.
- `src/MaxCube.Application/Models/CubeSnapshot.cs`: `ApplyTo` setzt DST und schützt vor fremder
  Seriennummer, nicht-leeren Zielen, Duplikaten und Raumlimitverletzungen.
- `src/MaxCube.Application/Services/CubeApplicationService.Admin.cs` und
  `src/MaxCube.Application/Abstractions/ICubeAdminGateway.cs`: Strukturbefehle werden in einer
  Sitzung ohne M:-Metadaten vor dem ersten Radiogramm gesperrt.
- `src/MaxCube.Application/Services/CubeApplicationService.cs`: ein `CacheUnavailable`-Connect
  darf den vorhandenen SQLite-Snapshot nicht mit einem leeren Zustand überschreiben.
- `tests/MaxCube.Protocol.Tests/StateReceiverTests.cs`,
  `tests/MaxCube.Infrastructure.Tests/CubeGatewayTests.cs`,
  `tests/MaxCube.Application.Tests/CubeSnapshotTests.cs` und
  `tests/MaxCube.Application.Tests/AdminServiceTests.cs` enthalten Regressionsfälle.

## Verifikation

- Build: 0 Warnungen, 0 Fehler.
- Alle Tests: 633/633 (Domain 67, Application 114, Infrastructure 83, Protocol 208, UI 161;
  Summe 633).
- `--selfcheck`: OK, Version 1.1.1, SQLite ok.
- `dotnet format MaxCube.slnx --verify-no-changes`: OK.
- Hardware-Sonde nach Fix mit denselben `CubeConnectionOptions` wie die App:
  `H:` mit Firmware 275, `state: complete=True, metadata=none, configs=1`,
  `cube: rooms=0, devices=0`. Die Verbindung ist damit aufgebaut; dass der Cube aktuell keine
  Metadaten/Räume meldet, ist ein separater Befund und nicht Teil dieses Parserfixes.
- Wiederholte rein lesende End-to-End-Sonde mit dem vorhandenen SQLite-Loader:
  `connect: ok`, `rooms=6, devices=9`, `room with setpoint=6`, `disconnect: ok`.
  Die Datenbank wurde in eine temporäre Kopie geladen; die Original-Cachedatei wurde nicht überschrieben.

## Gremium

### Releasegremium 1.1.2

- **Integrationtechnik: APPROVE.** Parser, Cache-Restore und Gateway-DI sind lokal integriert; 633/633 Tests, Build und Format sind grün.
- **Live-/HAOS-Reife: APPROVE mit Lesebefund.** Rein lesende Hardware-Sonde und Cache-E2E waren erfolgreich (`rooms=6, devices=9`); keine Schreibaktion am Cube.
- **Security-/API-Reife: APPROVE.** Kein neuer Netzwerkzugriff, keine Secret-/Token-Verwendung, Serien-Mismatch und Struktur-Sends gesperrt, Cache-Ausfall überschreibt keinen Bestand.
- **Gesamt-Schaubild: APPROVE.** Patch löst die konkrete Bare-M:-Verbindungskrise und reduziert Wiederholungsrisiken; bekannte Resthöre bleiben gealtertes Cache-Layout bei dauerhaft fehlenden Metadaten und ohne Schreibfreigabe.

- Technik/Code: Fix konsistent mit `RawCubeState` und `CubeStateAssembler`; empfohlen wurde
  die ausdrückliche Prüfung auf die wörtliche Zeile `M:` statt eines generischen 0-Argumente-Falls.
  Umgesetzt.
- QA/Risiko: Grenzfälle `M:,`, bereits empfangene Blöcke und fehlende Assembler-Bindung sind
  testabgedeckt. Zusätzlich wurden Serien-Mismatch, nicht-leere Restore-Ziele, Cache-Ausnahme,
  Cache-Überschreibschutz und Struktursperre vor Radiogramm/Metadaten geprüft. Ein Wiederherstellungs-
  Fall mit korruptem Cache darf das Ziel nicht teilweise mutieren.

## Risiken / offen

- `M:00,01,` wird weiterhin als dreiteilige Zeile mit leerem Payload akzeptiert; dafür liegt
  keine Hardwareevidenz vor, das Verhalten wurde nicht geändert.
- Ein `M:` nach bereits empfangenen Blöcken lässt diese Blöcke stehen (kein Löschen).
- Der Cube meldet aktuell keine Metadaten; die daraus folgenden 0 Räume/0 Geräte sind ein
  eigenständiger Befund, keine regression durch den Parserfix.
- Ein gecachter Raum/Gerätebestand kann bei dauerndem Fehlen der M:-Nachricht sichtbar bleiben;
  ein tatsächlich gelöschter Bestand wird erst durch eine wieder vollständige M:-Antwort als Source
  of Truth aktualisiert. Die App sperrt deshalb Strukturbefehle in dieser Sitzung.
- Ein `CacheUnavailable`-Connect schreibt den vorhandenen Cache nicht zurück. Nur ein erfolgreicher
  Cache-Restore oder eine live gelieferte M:-Konfiguration darf den Cache ersetzen.
- Es wurden keine Schreibbefehle an den Cube gesendet; kein Push, Tag oder Release.
