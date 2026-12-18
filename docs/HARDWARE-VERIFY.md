# Hardwareprüfung am Original-Cube <cube-ip>

> Stand 25.11.2026. Freigabe durch den Nutzer: „prüfe nochmal an einer richtigen cube hardware mit ip <cube-ip> … auto discovery … standardkonfigurationsdaten senden wie komfort- und eco-temperatur auf der ‚Konfigurationsseite‘“. Kennzeichnung wie in [INDEX.md](INDEX.md): `FAKT` = direkt belegt, `BEOBACHTUNG` = gemessen, `INFERENZ` = abgeleitet, `UNBEKANNT` = nicht geprüft.

## 1. Ergebnis auf einen Blick

```mermaid
flowchart LR
  A[UDP-Transport mit ephemeralem Port] -->|0 Treffer| B[UdpDiscoveryTransport auf Port 23272]
  B -->|1 Treffer: <cube-ip>| C[0x11 Komfort/Eco senden]
  C -->|6 s Funkuebernahme| D[Read-back 22,0/17,0]
  D --> E[Ursprung 21,5/16,5 zuruecksetzen]
  E --> F[Nur-Lese-Lauf bestaetigt]
```

| Prüfpunkt | Ergebnis | Beleg |
|---|---|---|
| Auto-Discovery über die App-Codepfade `CubeDiscoveryService` + `UdpDiscoveryTransport` | **FEHLGESCHLAGEN** vor der Korrektur, **ERFOLGREICH** danach | Abschnitt 3 |
| Senden der Standardkonfiguration (`0x11`, Komfort/Eco) über dieselbe `SetRoomConfigurationAsync`-Logik wie die Konfigurationsseite | **ERFOLGREICH**, Änderung nach Funkübernahme am Cube lesbar | Abschnitt 4 |
| Rücksetzung auf Ursprungswerte | **ERFOLGREICH** (Komfort 21,5 °C, Eco 16,5 °C) | Abschnitt 4 |
| Regression nach Codekorrektur (historisch) | Build ohne Fehler, 442/442 Tests grün, `--selfcheck OK` | Abschnitt 5 |

**FAKT:** Der Cube war während der gesamten Prüfung über TCP `<cube-ip>:62910` erreichbar (Seriennummer `<cube-serial>`, Firmware `275`, 6 Räume).

## 2. Methode

- Testhelfer außerhalb des Repos (lokaler Arbeitsordner, nicht versioniert), mit Projektverweisen auf die originalen Projekte `MaxCube.Application`, `MaxCube.Protocol`, `MaxCube.Infrastructure`, `MaxCube.Domain`.
- Discovery: `new CubeDiscoveryService(new UdpDiscoveryTransport()).DiscoverAsync(4 s)`. Zusätzlich Rohdatagramme über `UdpDiscoveryTransport.ProbeAsync` (5 s), ohne eigenen UDP-Code.
- Schreiben: `CubeGateway.SetRoomConfigurationAsync(...)` – exakt dasselbe Gateway, das die Konfigurationsseite über `CubeApplicationService.Admin.cs:78` aufruft. Es gibt keinen zweiten Schreibpfad (`CubeGateway.Admin.cs:11-15`).
- Lesen: neuer TCP-Connect, `H:`/`M:`/`L:`/`C:`-Import über `CubeStateAssembler`; Komfort/Eco aus `config[0]`/`config[1]` der `C:`-Zeile (`CubeStateAssembler.cs:108-112`).
- Nur-Lese-Vorlauf mit `--read-only`, um vor dem ersten Schreibversuch den Ist-Zustand zu sichern.
- Zwischen Senden und Read-back 6 s Wartezeit für die Funkübernahme durch das Thermostat.

## 3. Auto-Discovery

### 3.1 Befund vor der Korrektur

**FAKT:** Der erste Lauf mit dem Original-`UdpDiscoveryTransport` meldete `Treffer: 0`; auch der Rohmitschnitt über denselben Transport hatte `Anzahl roher Datagramme: 0`. Die TCP-Seite war normal erreichbar. Damit war der vom Nutzer gemeldete Fehler reproduziert.

**BEOBACHTUNG:** Ein manueller Prober mit lokal gebundenem Port `23272` empfing die eigene Anfrage (Loopback der Broadcasts) und danach die echte Antwort von `<cube-ip>`. Der Original-Transport nutzte dagegen einen ephemeralen lokalen Port (`new IPEndPoint(IPAddress.Any, 0)`, `UdpDiscoveryTransport.cs:23` vor der Änderung).

**INFERENZ (jetzt durch Hardware belegt):** Der Cube adressiert seine UDP-Antwort an den Absenderport `23272`, nicht an einen beliebigen ephemeralen Port (`CubeFinder.java:40`). Ein ephemeraler Port macht die Antwort für den Client unerreichbar.

### 3.2 Korrektur

Eine Zeile in `src/MaxCube.Infrastructure/Connectivity/UdpDiscoveryTransport.cs`:

```csharp
// Der eQ-3 Cube antwortet auf den Absenderport 23272 (CubeFinder.java:40). Ein
// ephemeraler lokaler Port lässt die Antwort unerreichbar – Hardwarebeleg 25.11.2026.
using var client = new UdpClient(new IPEndPoint(IPAddress.Any, CubeDiscoveryProtocol.UdpPort));
```

### 3.3 Befund nach der Korrektur

**FAKT:** `Treffer: 1` mit `<cube-ip> | Serial=<cube-serial> | Firmware(dez)=275 | Bootloader=False`.

**FAKT:** Rohmitschnitt der Antwort (26 Byte, von `<cube-ip>`):

```text
hex =6551334D617841704A<serial-hex>3E4900<rf-hex>0113
ascii=eQ3MaxAp<cube-serial>>I...i?..
parse=DiscoveredCube { SerialNumber = <cube-serial>, FirmwareVersion = 275,
       Bootloader = False, IpAddress = <cube-ip> }
```

**FAKT:** Zusätzlich wurden sechs Loopback-Datagramme der eigenen Anfragen empfangen (19 Byte, `eQ3Max*\0**********I`), die `TryParse` korrekt ablehnt. Die Entdopplung in `CubeDiscoveryService.cs:88-100` lieferte genau einen Cube.

**Damit aufgehoben:** Die frühere Einstufung „echte UDP-Antwort unbekannt“ (`README.md:85`) ist für genau dieses Antwortformat nun `FAKT`.

**Weiterhin UNBEKANNT:** Antwortformat eines Bootloader-Cubes, Verhalten bei anderen Netzwerktopologien, und ob manche Cubes nur auf Broadcast oder nur auf Multicast antworten.

## 4. Standardkonfigurationsdaten senden (Komfort/Eco)

### 4.1 Ist-Werte vor dem Test

**FAKT:** Raum 1 `<room-name>`, Master `<rf-address>`:

| Wert | Ursprung |
|---|---|
| Komfort | 21,5 °C |
| Eco | 16,5 °C |
| Max | `ON` (30,5 °C) |
| Min | `OFF` (4,5 °C) |
| Offset | 0 |
| Fenster-auf | 12,0 °C / 15 min |

Der komplette Base64-`C:`-Block wurde nicht verändert; der Test setzte nur Komfort/Eco und stellte alle sieben Felder aus dem gelesenen `RoomConfigurationValues` zurück.

### 4.2 Wirkung

**FAKT (Entscheidender Lauf, 6 s Wartezeit):** Nach Senden von Komfort 22,0 °C / Eco 17,0 °C über `0x11` und 6 s für die Funkübernahme:

```text
S:-Status: dutyCycle=49, freeSlots=48
Warte 6 s auf die Funkuebernahme durch das Thermostat ...
Nach Send: komfort=22.0, eco=17.0
Komfort-Aenderung sichtbar: True
Eco-Aenderung sichtbar: True
S:-Status: dutyCycle=55, freeSlots=48
Warte 6 s auf die Funkuebernahme der Ursprungswerte ...
Nach Ruecksetzung: komfort=21.5, eco=16.5
Ursprung erreicht: komfort=True, eco=True
```

**BEOBACHTUNG (früher Lauf mit nur 900 ms Wartezeit):** Direkt nach dem Senden stand noch der alte Wert im Cube; die `S:`-Quittung meldete `dutyCycle=23`, also keinen Airtime-Stopp. Erst der Folgeversuch (Rücksetzung) zeigte den zuvor gesendeten Wert:

```text
S:-Status: dutyCycle=23, freeSlots=48
Nach Send: komfort=21.5, eco=16.5
Komfort-Aenderung sichtbar: False
Eco-Aenderung sichtbar: False
S:-Status: dutyCycle=29, freeSlots=48
Nach Ruecksetzung: komfort=22.0, eco=17.0
Ursprung erreicht: komfort=False, eco=False
```

**FAKT:** Nach dem entscheidenden Lauf bestätigte ein zusätzlicher **nur-lesender** Lauf exakt die Ursprungswerte:

```text
Raum 1 '<room-name>': master=<rf-address>, komfort=21.5, eco=16.5, max=ON, min=OFF,
offset=0, fenster=12.0/15min
Nur-Lese-Modus: kein Schreibbefehl gesendet.
```

**INFERENZ:** Der Cube übernimmt ein `0x11`-Radiogramm in seine `C:`-Konfiguration erst, wenn das Zielgerät/die Geräte die Funkübernahme bestätigt haben. Ein Read-back unmittelbar nach `S:` ist daher **kein** zuverlässiger Indikator für die Wirkung: Im 900-ms-Lauf hinkte die Anzeige um genau eine Sendung hinterher, im 6-s-Lauf war sie korrekt. **FAKT:** Der 6-s-Lauf zeigte `Ursprung erreicht: True/True`; der `False`-Wert des früheren 900-ms-Laufs war ein Artefakt der Verzögerung, kein dauerhaft falscher Cube-Zustand (vom nachfolgenden Nur-Lese-Lauf bestätigt).

**Konsequenz für die Konfigurationsseite (Verbesserungsvorschlag):** Nach `SetRoomConfigurationAsync` mindestens eine Funkübernahme abwarten oder dem Benutzer „Änderung wird übernommen“ anzeigen; ein sofortiges Read-back darf nicht als Fehler fehlinterpretiert werden. Die UI übernimmt derzeit den Wert direkt ins ViewModel (`MainWindowViewModel.Admin.cs`), ohne Read-back – das entspricht dem beobachteten Originalverhalten.

### 4.3 Formal geprüfter Sendepfad

**FAKT:** `SetRoomConfigurationCommand` schreibt Komfort, Eco, Max, Min, Offset, Fenster-auf-Temperatur und Fenster-auf-Dauer in Byte 10–16 des `0x11`-Radiogramms (`RoomCommands.cs:48-72`, `RadiogramBuilder.cs:60-66,107-132`). Die Decode-Seite liest `config[0..6]` (`CubeStateAssembler.cs:108-120`). Beide Seiten stimmen für die gesendeten Komfort/Eco-Werte überein.

**Weiterhin UNBEKANNT:** Ob die anderen fünf Felder (Max/Min/Offset/Fenster/Dauer) bei jeder Hardwarekonstellation dieselbe Verzögerung zeigen; nur Komfort/Eco wurden verändert und zurückgesetzt.

## 5. `S:`-Sendestatus: Semantik und Hardwarebeleg

**FAKT (Java-Quelle):** `decompiled/localbackend/sources/de/eq3/max/il/local/commands/DeviceSendCommand.java:42-49` parst genau drei Argumente: `dutyCycle = Integer.parseInt(args[0], 16)`, `commandDiscarded = (args[1].charAt(0) == '1')`, `freeMemorySlot = Integer.parseInt(args[2], 16)`. Feld 0 und 2 sind also **Hexadezimalzahlen**, Feld 1 ist ein **einzelnes Flag-Zeichen**. Bei `discarded` wirft Java `CubeCommunicationFailedException("Command discarded")` (`:36-38`); ein `A:`-ACK wird hier **nicht** gelesen. Der gleiche Status entsteht aus dem `H:`-Header (`MaxCubeStateFactory.java:112-125`). Die Browser-UI des Originals sperrt weitere Aktionen ab `dutyCycle >= 98` (`extracted/rootwar/js/com_structure/controllers/indexStructureController.js:803-811`); unsere Warnschwelle 80 in `CubeApplicationService.Admin.cs:33` ist eine bewusst eigene, nicht-java-belegte Policy.

**FAKT (Hardware 25.11.2026):** Mitschnitt am Original-Cube beim Senden des bereits live bestätigten `0x82`-Anzeigeframes an das Wandthermostat `<rf-address>`:

```text
W > s:AACCAAAAGcFaAAQ=
R < S:3a,0,31        -> dutyCycle=58, discarded=false, freeSlots=49
W > s:AACCAAAAGcFaAAA=
R < S:3c,0,30        -> dutyCycle=60, discarded=false, freeSlots=48
```

**FAKT:** Die C#-Implementierung dekodiert dieselben Werte (`CubeCommands.cs:238-257`, Golden-Example `S:05,0,1f` → 5/false/31 in `tests/MaxCube.Protocol.Tests/CubeCommandsTests.cs:59-67`). Damit sind Aufbau und Kodierung der `S:`-Antwort hardwarebelegt.

**BEOBACHTUNG:** Ein zusätzlicher Test mit einem unbekannten Frame-Typ `0xFF` an der Dummy-Adresse `000000` (`s:/wAAAAAAAAAAAA==`) lieferte **innerhalb des Timeouts keine `S:`-Antwort**; die C#-Queue meldete `CubeCommunicationFailedException: Timed out waiting for the cube command response`. Es gab keine Gerätewirkung. Der Java-Fehlerpfad `discarded='1'` bleibt daher code-belegt, aber an dieser Hardware nicht ausgelöst.

**INFERENZ:** `duty` ist die verbrauchte Funkzeit (Airtime) in Prozent, `free` die Zahl freier Speicherplätze; beides ist kein Fehlercode. Ein Wert > 0 bedeutet „Funkzeit wurde verbraucht“, nicht „Befehl fehlgeschlagen“. **Weiterhin UNBEKANNT:** was die freien Speicherplätze konkret enthalten und wie der Cube den Duty-Wert im Detail misst. **FAKT:** `S:` bestätigt nur den Sendevorgang, nicht die fachliche Annahme durch ein Thermostat; letztere wurde in §4 erst über den Read-back nach 6 s belegt.

## 6. Regression nach der Discovery-Korrektur

**FAKT:**

```text
Build: alle Projekte kompiliert, 0 Fehler
Tests: 64 + 80 + 187 + 50 + 61 = 442/442 erfolgreich, 0 Fehler
Selfcheck: SELFCHECK OK: MAX! Cube - Aplikacja lokalna 0.3.0 | Microsoft Windows 10.0.26300 | ... | SQLite ok
```

**FAKT:** Nach der Korrektur erneut nur-lesend geprüft: `Treffer: 1`, `<cube-ip>`, `21,5/16,5`, kein Schreibbefehl. Damit ist der Cube-Zustand dokumentiert zurückgesetzt.

## 7. Auswirkungen auf die zehn Zieldateien

| Datei | Änderung |
|---|---|
| [API.md](API.md) | Wire-Protokoll `0x11` jetzt mit Hardwarebeleg; UDP-Antwortformat als belegt markieren |
| [RUNBOOK.md](RUNBOOK.md) | Hardwaretest-Ergebnis und Wartezeit-Hinweis ergänzen |
| [TROUBLESHOOTING.md](TROUBLESHOOTING.md) | „Discovery findet nichts → lokaler Port 23272“ als FAKT aufnehmen |
| [README.md](../README.md) | Offene Punkteliste aktualisieren (UDP-Antwort nicht mehr offen) |
| [ARCHITECTURE.md](ARCHITECTURE.md) | Risiko „Discovery-Port“ auflösen |

## 7. Offene Fragen

- Soll die Wartezeit nach Konfigurationssendung in der UI explizit angezeigt werden? Derzeitige `0x11`-Sende-Logik ist hardwarewirksam, das Read-back-Verhalten ist `BEOBACHTUNG`.
- Weitere Räume, Bootloader-Antwort und Delphi-/Firmware-Abweichungen wurden nicht geprüft.

## 8. Lesende Verifikation für 0.5.0 (25.11.2026)

**FAKT:** Nur-Lese-Capture (`state`, kein gesendeter Befehl) gegen `<cube-ip>:62910`:

```text
H:<cube-serial>,<rf-address>,0113,00000000,0d8074dd,17,32,1a0b19,0824,03,0000
CUBE serial=<cube-serial> fw=275 rooms=6 devices=9
Räume: <room-name>/<room-name>/<room-name>/<room-name> 21.5/16.5, <room-name>/<room-name> 21.0/17.0,
       Boost 5 min/80°, Entkalkung Saturday/12, Valve 255/0
C: 11 Konfigurationsblöcke (238/207/211 Byte), M: 1 Block (536 Byte Base64)
NUR-LESE-MODUS: keine Befehle gesendet.
```

**FAKT:** Serial, Firmware, Raumzahl, Gerätezahl und Sollwerte entsprechen der Baseline aus §6; es wurde nichts verändert. **INFERENZ:** Die Statusanzeige kann auf diesem Cube mit echten Lesungen arbeiten; die fachliche Bedeutung weiterhin unbekannter Felder bleibt offen.

## 9. Lesende Verifikation für 0.6.0 (25.11.2026)

**FAKT:** Nach Einführung der Statusleiste und des Protokolls erneut nur-lesend geprüft (`--read-only`, kein Schreibbefehl):

```text
Discovery: Treffer 1 -> <cube-ip> | Serial=<cube-serial> | Firmware=275 | Bootloader=False
Cube: serial=<cube-serial>, firmware=275, raeume=6, geraete=9
Raum 1 '<room-name>': master=<rf-address>, komfort=21.5, eco=16.5, max=ON, min=OFF,
       offset=0, fenster=12.0/15min
Nur-Lese-Modus: kein Schreibbefehl gesendet.
```

**FAKT:** Serial, Firmware, Raum-/Gerätezahl und Sollwerte stimmen exakt mit §8 überein. Die 0.6.0-Änderungen betreffen nur UI, Protokoll und Leseprüfung; der Cube blieb unverändert. **INFERENZ:** Die neue Statusleiste kann ihre Werte aus echten Lesungen dieses Cubes beziehen; eine Änderung am Gerät ist nicht erforderlich.

## 10. Lesende Verifikation für 0.6.1 (25.11.2026)

**FAKT:** Nach der Thread-Affinitätskorrektur erneut nur-lesend geprüft (`--read-only`, kein Schreibbefehl):

```text
Discovery: Treffer 1 -> <cube-ip> | Serial=<cube-serial> | Firmware=275 | Bootloader=False
Cube: serial=<cube-serial>, firmware=275, raeume=6, geraete=9
Raum 1 '<room-name>': master=<rf-address>, komfort=21.5, eco=16.5, max=ON, min=OFF,
       offset=0, fenster=12.0/15min
Nur-Lese-Modus: kein Schreibbefehl gesendet.
```

**FAKT:** Die Baseline aus §8/§9 ist unverändert. 0.6.1 betrifft ausschließlich ViewModel-Fortsetzungen, Protokollierung und Fehlerhinweise; es wurde kein Schreibbefehl gesendet.

## 11. Deep-QA-Schreibtests 25.11.2026 (kontrolliert)

**FAKT:** Mit demselben `CubeGateway` wie die App wurden am Original-Cube über `0x11` alle sieben Konfigurationsfelder (Komfort, Eco, Max, Min, Offset, Fenster-auf-Temperatur, Fenster-auf-Dauer), über `0x12` alle sechs Ventilfelder (Boost-Minuten/-Winkel, Entkalkungstag/-stunde, Max-Ventil, Ventil-Offset) und ein neun-Punkt-Wochenprofil als `7 + 6`-Telegramme gesendet. **Korrektur 27.11.2026:** Der Read-back nach 6 s ist für die sieben `0x11`-Felder belegt, nicht für das Wochenprofil; die fachliche Wirkung des Wochenprofils bleibt `(unbelegt)`. Der entscheidende Lauf veränderte nur Raum 1 (Testhelfer wählt `Rooms.First(...)`); der Read-back zeigte z. B. `22,0/17,0/29,5/5,0/0,5/13,0/30`. Der anschließende Restore setzte Raum 1 auf `21,5/16,5/30,5/4,5/0/12,0/15` zurück; `S:` meldete `dutyCycle=0`, `freeSlots=30`.

**BEOBACHTUNG:** Ein früher Lauf mit 33 fehlgeschlagenen Prüfungen war kein Protokollfehler: Bei hoher Funkauslastung reichten 6 s Settle nicht, und eine zweite Restore-Serie mit dichten Retries verschlimmerte den Zustand (verzögerte/verworfene Kommandos, `Command discarded`, `dutyCycle=62` ≈ 98 %). Nach 120 s Wartezeit war der Cube wieder lesbar. **Konsequenz:** Keine Burst-Retries; zwischen Schreibversuchen 90–180 s Pause und vorher `S:`-Duty-Cycle prüfen.

**FAKT (Sollwert-Read-back, siehe auch `ha-maxcube/docs/ENGINEERING.md` §4/§8):** Kontrollierte Probe mit `0x40` in Raum 2 (`Permanently`, 17,0 → 17,5 °C):

```text
S: dutyCycle=3, freeSlots=31
Read-back nach +0,0 s:  Modus=Permanently, Soll=17,0
Read-back nach +4,1 s:  Modus=Permanently, Soll=17,5
Read-back nach +10,8 s: Modus=Permanently, Soll=17,5
Ruecksetzung gesendet, warte 6 s ... Nach Ruecksetzung: Soll=17,0
SETPOINT RESTORE OK
```

**INFERENZ:** Die Funkübernahme für Sollwerte braucht auf diesem Cube mehrere Sekunden. `S:` quittiert nur den Sendevorgang, nicht die fachliche Annahme; ein sofortiger Read-back darf veraltet sein. Das ist hardwaremäßig **nicht** als Bestätigung nutzbar – die HA-Read-back-Logik aktualisiert nur den Anzeigezustand.

## 12. Zustand nach den Schreibtests und Mehrgeräte-Räume

**FAKT:** Die Roh-`C:`-Blöcke (nur-lesend, 25.11.2026) zeigen für alle sechs Master-Heizkörperthermostate die dokumentierte Basiskonfiguration:

```text
<rf-address> 2b 21 3d 09 07 18 03 30   (21,5/16,5/ON/OFF/0/12,0/15)
<rf-address> 2b 21 3d 09 07 18 03 30   (21,5/16,5/ON/OFF/0/12,0/15)
<rf-address> 2a 22 3d 09 07 18 03 30   (21,0/17,0/ON/OFF/0/12,0/15)
<rf-address> 2b 21 3d 09 07 18 03 30
<rf-address> 2a 22 3d 09 07 18 03 30
<rf-address> 2b 21 3d 09 07 18 03 30
```

**FAKT:** `CubeStateAssembler.cs:108-135` wendet **jeden** `C:`-Block eines Raums an; bei mehreren konfigurierbaren Geräten gewinnt der zuletzt gelesene Block. Raum 2 enthält zusätzlich `<rf-address>` (basiskonform) und den Wandthermostaten `<rf-address>` (`29 22 3d 09 44 48 44 6d`), Raum 3 zusätzlich den Wandthermostaten `<rf-address>` (`2a 22 3d 09 44 48 55 08`). Die raumweise Anzeige (`20,5/17,0/−1,5/4,5/20` bzw. `21,0/17,0/−1,5/4,5/25`) stammt daher aus diesen Wandthermostat-Blöcken, nicht aus einer Mutation der Master.

**BEOBACHTUNG:** Versuche, die Wandthermostate mit den Master-Werten zu überschreiben, wurden mit `S:` quittiert (`dutyCycle=4` → `1d`), aber nach 180 s blieben ihre `C:`-Blöcke unverändert. **INFERENZ:** Wandthermostate behalten geräteeigene Konfigurationswerte; die Raumansicht ist bei Mehrgeräte-Räumen keine verlässliche Kopie der Master-Konfiguration. Es wurden danach keine weiteren Schreibversuche unternommen.

**FAKT:** Nach den Tests ist der Cube wieder im dokumentierten Ursprungszustand, soweit er in §8/§10 belegt ist: Serie `<cube-serial>`, FW 275, 6 Räume, 9 Geräte, alle Master-Basiskonfiguration, Raum 1/4/5/6 auch in der Raumansicht baseline. Räume 2/3 weichen in der Raumansicht nur durch die eigenen Wandthermostat-Werte ab. Ein abschließender nur-lesender HwCheck war wegen eines einzelnen Timeouts beim `L:`-Empfang nicht vollständig; die Roh-`C:`-Lesung oben ersetzt ihn für die Konfigurationsaussage. **UNBEKANNT:** ob die Wandthermostat-Werte vor allen Tests exakt dieselben waren (kein vollständiger Vorab-Capture aller `C:`-Blöcke vorhanden).

## 13. Hardwarefreie Abnahme der UX v0.6.2 (25.11.2026)

**FAKT:** Die Vorschau vor Wochenprofil-/Konfigurations-Schreiben, der Dirty-Hinweis und die Sperrbegründungen wurden ohne Cube-Zugriff geprüft: Build 0 Warnungen/0 Fehler, 486/486 Tests, `--selfcheck OK`. Der erste Selbsttest lief noch vor der Versionserhöhung und meldete `0.6.1`; nach `Directory.Build.props:3` ist der Build nun `0.6.2`, und der erneute hardwarefreie `--selfcheck` bestätigt `SELFCHECK OK … 0.6.2 | … | SQLite ok`. **INFERENZ:** Die Änderung betrifft nur Bestätigung und Anzeige; sie erzeugt ohne Klick auf „Jetzt senden“ kein Telegramm und verändert damit den Cube nicht.

## 14. Linux-Startfehler: fehlende Systembibliotheken (25.11.2026)

**FAKT (Nutzerprotokoll, Runde 1, WSL2 Debian 13):** `./start.sh` baute erfolgreich, der GUI-Start brach mit `System.TypeInitializationException` in `SkiaSharp.SKImageInfo` ab. Ursache war `libfontconfig.so.1: cannot open shared object file`. **FAKT (eigene Reproduktion):** `ldd …/libSkiaSharp.so` meldete genau diese Bibliothek als fehlend; `libfontconfig1` war nicht installiert. Aus den DllImports von `Avalonia.X11.dll` waren zusätzlich sechs X11-Bibliotheken belegt, die ebenfalls fehlten (`libX11`, `libXcursor`, `libXext`, `libXfixes`, `libXi`, `libXrandr`). `DISPLAY=:0` und der WSLg-Socket `/tmp/.X11-unix/X0` sind vorhanden – betroffen sind die Client-Bibliotheken, nicht der Display-Server.

**FAKT (Nutzerprotokoll, Runde 2):** Nach Installation der ersten sieben Pakete startete die App erneut nicht: `Native Bibliothek fehlt: Unable to load shared library 'libICE.so.6'`. **FAKT (eigene Prüfung):** `libICE.so.6` und `libSM.so.6` sind in `Avalonia.X11.dll` per DllImport belegt, ebenso `libGL.so.1`; `Avalonia.Skia.dll` importiert `libvulkan.so.1`. Alle vier fehlten in der WSL. Die vollständige Liste umfasst elf Bibliotheken: fontconfig, sechs X11, ICE, SM, GL und Vulkan.

**FAKT (Maßnahmen):** `Program.cs` prüft alle elf Bibliotheken vor dem Avalonia-Start via `NativeLibrary.TryLoad` und nennt bei Fehlern den kompletten Debian/Ubuntu-Installationsbefehl; ein `DllNotFoundException`-Handler fängt weitere Fälle ab. `--check-linux-deps` macht die Prüfung fensterlos auch im Release-ZIP nutzbar. `start.sh` prüft vor dem (teuren) Build und bietet `--install-deps` an, das `sudo apt-get` nach Eingabe des Nutzerpassworts ausführt. Beide READMEs nennen die Systemvoraussetzung; zwei Regressionstests halten Code, Skript und Doku zusammen (`LinuxDependencyTests.cs`). Verifikation: Build 0/0, 486/486 Tests, `--selfcheck OK` unter Windows **und** Debian 13; `./start.sh` brach in der WSL vor der Erweiterung sofort mit Exit 2 ab statt mit Stacktrace nach ~59 s.

**FAKT (Nutzerprotokoll, Runde 3):** Nach `./start.sh --install-deps` startete die Oberfläche unter WSLg; der nächste und letzte Abbruch kam erst vom Klick auf den Projekt-Link (§15). Die elf Bibliotheken sind damit als sufficient für den GUI-Start belegt. **FAKT (Nutzerbestätigung 26.11.2026):** „ja das klappt“ – `./start.sh` startet die Oberfläche in WSLg und der Link-Klick funktioniert; kein Abbruch mehr. **UNBEKANNT:** Die visuelle Prüfung der 0.6.2-Bedienelemente (Vorschau, Dirty, Busy) unter echter Avalonia-Last steht weiter aus. Kein Cube-Zugriff, kein Commit/Tag/Release.

## 15. Absturz beim Öffnen des Projekt-Links (25.11.2026)

**FAKT (Nutzerprotokoll):** Nach dem erfolgreichen GUI-Start in WSLg beendete ein Klick auf den GitHub-Link die App: `System.ComponentModel.Win32Exception (2): An error occurred trying to start process 'https://github.com/Ebenhoeh80/xplat-maxcube' … No such file or directory`, aus `MainWindowViewModel.OpenProjectUrl()` in `MainWindowViewModel.About.cs:61`. **FAKT (eigene Prüfung):** In der WSL sind `xdg-open`, `gio`, `wslview`, `gnome-open` und `kde-open` nicht vorhanden, `BROWSER` ist leer. .NETs `UseShellExecute = true` braucht auf Linux genau solch einen Opener und wirft sonst eine ungehandelte `Win32Exception` bis in den Dispatcher.

**FAKT (Maßnahmen):** Neuer `IUrlOpener`/`DesktopUrlOpener` (`src/MaxCube.UI/Services/UrlOpener.cs`) versucht Windows-Shell, `xdg-open`, `gio open`, `wslview` bzw. macOS `open` und fängt jeden Startfehler ab. `OpenProjectUrlCommand` und `OpenLogFolderCommand` nutzen ihn; bei Fehlern steht die lokalisierte Meldung „Öffnen fehlgeschlagen – bitte manuell öffnen: {0}" mit der URL bzw. dem Pfad in der Statusleiste. Der neue Katalogschlüssel `OpenExternalFailed` existiert in DE/EN/FR/IT/NL/PL; zwei ViewModel-Tests prüfen Erfolgs- und Fehlerpfad ohne echten Prozessstart. `start.sh --install-deps` und beide READMEs nennen jetzt auch `xdg-utils` als Opener-Paket. Verifikation: Build 0/0, 486/486 Tests, `--selfcheck OK 0.6.2`. **FAKT (Nutzerbestätigung 26.11.2026):** „ja das klappt“ – Start und Link-Klick in WSLg funktionieren, die App bleibt stabil. Die zuvor befürchtete `Win32Exception` ist behoben. **UNBEKANNT:** ob der Browser tatsächlich geöffnet oder die URL in der Statusleiste angezeigt wurde – beide Pfade sind akzeptiert und absturzsicher. Kein Cube-Zugriff, kein Commit/Tag/Release (Stand der Prüfung 25./26.11.2026).

## 16. Release v0.6.2 (26.11.2026)

**FAKT:** Der Nutzer hat Commit, Push, Tag und Release ausdrücklich freigegeben. Wegen des geschützten `main` ging der Commit `7f45d5e` als PR #13 in `main` ein (Merge `04e5c63`); der Tag `v0.6.2` zeigt auf `7f45d5e` und startete den Release-Workflow `45763712349`. Alle vier Pflicht-Checks (CodeQL, Analyze actions/csharp, CI Windows/Linux) und die Publish-Jobs für `win-x64`/`linux-x64` waren grün; das Release enthält `xplat-maxcube-0.6.2-win-x64.zip` und `xplat-maxcube-0.6.2-linux-x64.zip`. **INFERENZ:** Der releaseseitige fensterlose Selbsttest ersetzt weiterhin nicht die Sichtprüfung der 0.6.2-Bedienelemente unter echter Avalonia-Last (`UNBEKANNT`). Kein Cube-Schreibzugriff ohne Benutzeraktion.

## 17. Sprachwechsel-Fix v0.6.3 (26.11.2026)

**FAKT (Nutzerbericht):** Nach der bestätigten Sichtprüfung der 0.6.2-Elemente („sichtpüfung ok“) meldete der Nutzer: „wenn man die sprache umstellt wird nicht alles angepasst.“ Ein kleines Gremium aus drei unabhängigen General-Subagenten (Ursache, Vollständigkeit, Release-Strategie) bewertete den Befund einstimmig als real und release-relevant; es gab keine kostenpflichtigen Modellaufrufe außerhalb der bereits bewilligten Gremiumsberatung.

**FAKT (Ursache, Codebelege vor dem Fix):** `Localizer.SetLanguage` meldete `Item[]` und `Language` korrekt (`Localizer.cs:43-54`), aber `MainWindowViewModel.OnLanguageChanged` aktualisierte nur einen Teil der Properties (`MainWindowViewModel.Admin.cs:242-271`). Wochentage kamen aus `Day.ToString()`, Raum-Modi aus `Enum.ToString()`, Gerätetyp/-status ebenfalls aus Enumnamen; ComboBox-Items für Entkalkungstag, Taster-Modi und Zeitzonen waren rohe Enums/Schlüssel. `ErrorCatalog.Describe` unterschied nur DE/EN.

**FAKT (Maßnahmen):** Neue Katalogkeys und `EnumLabels`/`EnumOption` führen alle sichtbaren Enum-Werte über den Lokalisierer; die Auswahl bindet jetzt an stabile Optionsobjekte, während die Domänenwerte unverändert bleiben. Ein `LocalizedValue` behält Key und Argumente zwischengespeicherter Texte; `RefreshLocalizedBindings()` aktualisiert Status, Erfolg, Fehler, Fehlerzeit, Warnung, Dirty, Busy, Schreibvorschau (inkl. noch nicht bestätigter Aktion), Funkauslastung, Zeitzone, Diagnose, Fundmeldung, Entdeckung und Profilraumbezeichnung ohne Cube-Zugriff. `ErrorCatalog.FindFirstCode`/`IsCommandDiscarded` liefern FR/IT/NL/PL einen lokalisierten Hinweis statt englischer Katalogtexte. `Localizer.ApplyCulture` lässt Zahlen-/Zeitformate der UI-Sprache folgen; Protokoll- und Berechnungspfade bleiben invariant. Der Selfcheck prüft jetzt alle sechs Sprachen über alle Katalogschlüssel.

**FAKT (Verifikation):** Windows: Build **0 Warnungen / 0 Fehler**, **488/488** Tests grün, `SELFCHECK OK … 0.6.3 … SQLite ok`. Debian 13 (WSL2): `dotnet test` mit Restore **488/488** grün, `SELFCHECK OK … 0.6.3 … SQLite ok`. Die neuen Regressionstests prüfen den Wechsel de→en explizit *nach* connecting (StatusText bleibt nicht alt), Wochentags-/Modus-/Gerätelabels, ComboBox-Labels sowie zwischengespeicherte Erfolgs- und Vorschautexte. **INFERENZ:** Weil der Fix nur Anzeigezustände im ViewModel betrifft und kein Telegramm auslöst, bleibt der Cube unverändert; es erfolgte kein Schreibzugriff ohne Benutzeraktion.

**FAKT (Release):** PR #15 wurde um 06:49 UTC als Squash `16598dc` in `main` gemergt; alle sieben Checks (CodeQL, Analyze actions/csharp, CI Windows/Linux, Publish win-x64/linux-x64) waren grün. Der annotierte Tag `v0.6.3` zeigt erst **nach dem Merge** auf `16598dc` (nicht auf den PR-Head wie bei v0.6.2). Der nachgelagerte CI-Lauf `45770827270` und der Release-Lauf `45770905644` waren ebenfalls `success`; das Release [v0.6.3](https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.6.3) enthält `xplat-maxcube-0.6.3-win-x64.zip` (SHA-256 `ce65d16bba9e3107681268f938a005eeeb7c19959b29b04c3ff75c6c688ec8d8`) und `xplat-maxcube-0.6.3-linux-x64.zip` (SHA-256 `b88be3838ddd12d2b00fe1ea46ae8c4dccb51cb0166dcb8d523e11c33fcdb53f`). Beide Assets wurden erneut heruntergeladen: die Digests stimmen mit der GitHub-API überein und `SELFCHECK OK … 0.6.3 … SQLite ok` läuft in beiden self-contained Paketen (Windows 10.0.26300, Debian GNU/Linux 13 trixie). **INFERENZ:** Der fensterlose Selbsttest der heruntergeladenen Pakete ersetzt weiterhin keine Sichtprüfung der Avalonia-Oberfläche.

**UNBEKANNT:** Eine erneute Avalonia-Sichtprüfung aller sechs Sprachen unter echter Last nach v0.6.3 steht aus; der fensterlose Selfcheck ersetzt sie nicht. Die Übersetzungsqualität wurde nicht durch Muttersprachler geprüft. Kein Geheimnis in diesem Schritt.

## 18. Netzbefund 0.6.4: gespeicherte vs. aktive IP

**FAKT (Hardware 25.11.2026):** Der Cube war unter `<cube-ip>` erreichbar; die `c`-Antwort trug `<cube-ip>`, Gateway `<cube-ip>`, Maske `255.255.0.0` und DHCP-Flag `01` (Rohhex in `tests/MaxCube.Infrastructure.Tests/UdpNetworkConfiguratorTests.cs:74-82`).

**INFERENZ (hohe Konfidenz):** Die Anzeige „IP“ zeigte die gespeicherte Konfigurations-IP, nicht die aktive Adresse. Der Decoder ist bitweise korrekt; eine Vertauschung der Byte-Reihenfolge würde den in `CHANGELOG.md` Abschnitt 0.4.0 behobenen Fehler zurückbringen. Seit 0.6.4 werden „Konfigurierte IP“ und „Aktive IP (verbinden)“ getrennt angezeigt, und Netzwerklesen ist gesperrt, wenn die angezeigte Host-Zeile nicht mehr zum verbundenen Endpoint passt.

**UNBEKANNT:** Ob der Cube die aktive Adresse zusätzlich über UDP-Opcode `N` (`GetNetworkAddress`, `CubeUdpProxy.java:79-90`) zuverlässig meldet; das wurde nicht gegen Hardware geprüft. Die aktive Adresse wird daher aus dem verbundenen Endpoint abgeleitet, nicht geraten.

## 19. Wartungsbefehle 0.6.4 (nicht an Hardware ausgeführt)

**FAKT (Quelle):** `decompiled/controller/sources/de/eq3/max/al/local/update/CubeUdpOpcode.java:10` definiert `Reboot('R')`; `ResetGatewayCubeCommand.java:11-12` sendet `a:` ohne ACK-Erwartung. `src/MaxCube.Protocol/Commands/CubeCommands.cs:276-284` bildet das bereits ab.

**FAKT (Implementierung):** Seit 0.6.4 liegen beide Befehle hinter Wartungs-UI, eigener Checkbox, Vorschau, separater Bestätigung, Operation Gate und Audit-Eintrag. Der Reboot wird genau einmal per Unicast an den verbundenen Endpoint gesendet (`CubeMaintenanceGateway.RebootAsync`), der Werksreset läuft über die bestehende Command-Queue (`CubeGateway.ResetGatewayAsync`). Es gibt keinen automatischen Aufruf, keinen Broadcast und keine Wiederholung.

**UNBEKANNT:** Die tatsächliche Hardwarewirkung von `a:` und `R` am Original-Cube wurde **nicht** ausgeführt, um die installierte Konfiguration nicht zu zerstören. Vor einem Feldeinsatz ist ein gezielter Test an einem Ersatz-Cube erforderlich; die Quellbelege ersetzen keine Hardwareprüfung.

## 20. Release 0.6.4

**FAKT:** PR [#17](https://github.com/Ebenhoeh80/xplat-maxcube/pull/17) wurde als Squash `52dc39a` in `main` gemergt; alle sieben PR-Checks waren grün. Der annotierte Tag `v0.6.4` zeigt auf den Merge-Commit. Der Release-Lauf `45792581012` war grün; das Release [v0.6.4](https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.6.4) enthält `xplat-maxcube-0.6.4-win-x64.zip` (SHA-256 `da40f485e3d070a61e99f9bc35217812013364d7f480e3fe3817f7aa27c00104`) und `xplat-maxcube-0.6.4-linux-x64.zip` (SHA-256 `3a514e0058fd2d715cb35895e207b2132c9371e5a2ff748cbe1cfdf5792e8ba3`).

**FAKT:** Beide heruntergeladenen Pakete liefen fensterlos mit `SELFCHECK OK … 0.6.4 … SQLite ok` (Windows 10.0.26300, Debian GNU/Linux 13 trixie). Lokal: Build 0/0, 495/495 Tests grün auf Windows und Debian 13.

**UNBEKANNT:** Eine erneute Avalonia-Sichtprüfung aller sechs Sprachen unter echter Last und eine Muttersprachlerprüfung der Übersetzungen stehen weiter aus; der fensterlose Selbsttest ersetzt sie nicht.

## 21. Trennung beim Beenden 0.6.5

**FAKT (Nutzerbericht und Lokalprotokoll 26.11.2026):** Der Nutzer meldete, die App habe sich beim Schließen nicht sauber vom Cube getrennt; der Cube sei danach unerreichbar gewesen und habe auf ein Timeout gewartet. In `%LOCALAPPDATA%\MaxCube\logs\maxcube-20261126.log` folgt auf „Verbindung hergestellt.“ um 09:48:38 bis zum nächsten App-Start um 11:02:58 **keine** Trennungszeile. Die manuellen Trennversuche um 11:16:43 ergaben „Verbindung zum Cube getrennt.“ + „Disconnected.“ und sind damit protokolliert.

**FAKT (Ursache):** Der Tray-Eintrag „Beenden“ rief `desktop.Shutdown()` auf (`App.axaml.cs:92`, Stand 0.6.4). In Avalonia 11.3.23 ist das ein forcierter Shutdown, der `ShutdownRequested` nicht auslöst. Der einzige Cleanup-Handler hing aber an diesem Event (`App.axaml.cs:62-74`): `provider.DisposeAsync()` und damit `CubeGateway.DisposeAsync()` → `q:` wurden beim Tray-Exit nie ausgeführt. Bei aktivem `closeToTray` war der Tray-Exit sogar der einzige normale Beendigungsweg (`docs/RUNBOOK.md:37-39`). Zusätzlich wartete das Gateway nach `q:` nicht auf EOF, sondern schloss den Socket sofort; der Herstellerclient liest dagegen explizit bis `null` (`DisconnectCubeCommand.java:15-19`).

**FAKT (Fix):** Der Tray-Eintrag ruft jetzt `desktop.TryShutdown()`; ein zweites `ShutdownRequested` bricht das laufende Cleanup nicht mehr ab. `CubeApplicationService` ist `IAsyncDisposable` und stoppt vor dem Gateway den Reconnect-Loop sowie die Gateway-Event-Abos, ohne ein zweites `q:` zu schreiben. Das Gateway wartet nach `q:` maximal 200 ms auf EOF, schließt den Socket auch bei hängender Queue in jedem Pfad und verhindert Connect nach Dispose (`ObjectDisposedException`). Die äußere Shutdown-Kappe wurde auf 3 s angehoben, damit die Summe der Innenbudgets den Socket-Close nicht abschneidet.

**FAKT (Verifikation):** Neue hardwarefreie Regressionstests prüfen `q:` + genau einen EOF-Read, genau ein `q:` über zwei Disposes, Ablehnung von Connect nach Dispose, Service-Entkopplung vom Gateway-Event und den Tray-Exit-Quellpfad. Build 0/0; Windows und Debian 13 (WSL2) **501/501** Tests, `SELFCHECK OK … 0.6.5 … SQLite ok` auf beiden Systemen. **INFERENZ:** Der zuvor beobachtete Cube-Timeout ist mit dem fehlenden `q:` und dem ausbleibenden EOF-Warten konsistent; ein Hardware-Gegenbeweis liegt nicht vor.

**UNBEKANNT:** Ob der physische Cube nach `q:` tatsächlich EOF liefert und die Session sofort freigibt, wurde nicht gemessen. Ein harter Prozess-Kill bleibt ohne `q:`.

## 22. Sprachwechsel-Reste 0.6.5

**FAKT (Ursache):** Ein als `object` an `string.Format` übergebenes `LocalizedValue` wurde beim Re-Render nicht erneut lokalisiert: `L("ErrorWithCode", errorPrefix, code)` fror den Prefix über `ToString()` ein (`MainWindowViewModel.cs:1139-1142`, `MainWindowViewModel.Admin.cs:94-95`). Nach de→en→fr blieb im Fehlerdialog ein deutscher Prefix stehen, während `ErrorHint` korrekt wechselte. Zwei Wochenprofil-Fehler setzten außerdem `new LocalizedValue(exception.Message)` ohne Renderfunktion. `Localizer.ApplyCulture` nutzte `CultureInfo.GetCultureInfo`, was bei `InvariantGlobalization=true` (`Directory.Build.props:12`) keine echten Kulturen liefert – die angekündigten Zahlen-/Datumsformate blieben invariant.

**FAKT (Fix):** `L(...)` wertet `LocalizedValue`-Argumente beim Re-Render in der aktuellen Sprache aus. Wochenprofil-Fehler laufen über denselben lokalisierten Code-Helfer wie andere Fehler; mehrere Protokollzeilen nutzen vorhandene Katalogkeys. `ApplyCulture` setzt auf eine beschreibbare Kopie der invarianten Kultur mit sprachspezifischen Dezimal-/Gruppentrennzeichen und Kurzdatumsmuster – ohne ICU-Voraussetzung. Protokoll- und Berechnungspfade bleiben explizit invariant.

**FAKT (Verifikation):** Regressionstests für Fehlerdialog de→en→fr und Zahlenformate aller sechs Sprachen grün; 501/501 Tests auf Windows und Debian 13. **FAKT (bewusst nicht umgesetzt):** Ein kompletter Prozess-Neustart bei Sprachwechsel wurde verworfen: er würde die unbestätigte Schreibvorschau (`_pendingWrite`), Dirty-Baselines und getippte Werte verwerfen, den Cube-Endpoint nicht automatisch wiederherstellen und die rohen Audit-/Diagnosetexte trotzdem nicht übersetzen.

**UNBEKANNT:** Die Avalonia-Sichtprüfung aller sechs Sprachen und eine Muttersprachlerprüfung stehen weiter aus. Audit- und Diagnosetexte bleiben historische Rohtexte in der Sprache ihrer Entstehung.

## 23. Release 0.6.5

**FAKT:** PR [#20](https://github.com/Ebenhoeh80/xplat-maxcube/pull/20) wurde als Squash `5af4edd` in `main` gemergt; alle sieben PR-Checks waren grün. Der annotierte Tag `v0.6.5` zeigt auf diesen Merge-Commit und wurde erst nach dem Merge erstellt. Der Release-Lauf `45803317941` war grün; das Release [v0.6.5](https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.6.5) enthält `xplat-maxcube-0.6.5-win-x64.zip` (SHA-256 `6163152c75eea9b83a4508d022be9959242aefe4d19708b418d52a901115e36b`) und `xplat-maxcube-0.6.5-linux-x64.zip` (SHA-256 `2e16bb6df70d35fe571db8af39bd5fdaebf6cdef10bc3a99c529b820fa98b36b`).

**FAKT:** Beide heruntergeladenen Pakete liefen fensterlos mit `SELFCHECK OK … 0.6.5 … SQLite ok` (Windows 10.0.26300, Debian GNU/Linux 13 trixie). Lokal: Build 0 Warnungen/0 Fehler, **501/501** Tests grün auf Windows und Debian 13.

**UNBEKANNT:** Ob der physische Cube nach `q:` tatsächlich EOF liefert und die Session sofort freigibt, blieb wie in §21 ungemessen. Eine Avalonia-Sichtprüfung aller sechs Sprachen und eine Muttersprachlerprüfung stehen weiter aus; der fensterlose Selbsttest ersetzt sie nicht. Audit- und Diagnosetexte bleiben historische Rohtexte.

## 24. nmap-Frage und lokalisierter Verbindungsfehler 0.6.6

**FAKT (Gremium 3/3):** Auf die Frage, ob beim Verbinden `nmap -p 62910 <Cube-IP>` eingebaut werden soll, rieten Technik/Code, Betrieb/Sicherheit und Release/Strategie einheitlich ab. Bei einem rein lesenden Bediener-Schritt außerhalb der App ist ebenfalls nur der Platzhalter `<Cube-IP>` zu verwenden, nie eine fest in der App oder Doku verdrahtete Adresse. Der vorhandene TCP-Connect mit 30-s-Grenze und anschließendem `H:`/`L:`/`C:`/`M:`-Handshake ist die maßgebliche Prüfung (`TcpCubeTransport.cs:23-59`, `CubeGateway.cs:103-106`); ein Portscan beweist nur „Port offen“, nicht die Cube-Funktion. `nmap` kommt im Repo nicht vor; die App verspricht Betrieb ohne Administratorrechte (`Program.cs:12`) und der Selbsttest bleibt hardwarefrei (`Program.cs:118`). Die Bediener-Checks „IP/Ping/TCP 62910 prüfen“ stehen bereits in `docs/RUNBOOK.md:168` und `docs/TROUBLESHOOTING.md:64-65`.

**FAKT (Ursache der Dialog-Lücke):** Bis 0.6.5 zeigte der Dialog bei Verbindungsfehlern ohne MAX-Code nur den generischen Hinweis; die genaue Ursache (z. B. „Cannot connect to cube at …“, „Timed out connecting …“) stand nur im Protokoll und im Datenstatus (`MainWindowViewModel.cs:1148-1166`, Stand 0.6.5).

**FAKT (Fix 0.6.6):** Sechs bekannte Verbindungsursachen werden über Katalogschlüssel in allen Sprachen angezeigt: Timeout, nicht erreichbarer Endpoint mit Host/Port, fehlender Handshake, ungültiger Handshake, nicht unterstützte Firmware und bereits bestehende Verbindung. Die Zuordnung nutzt nur feste Hinweise, keine englische Ausnahmeausgabe; `LocalizedValue` bleibt sprachwechselfähig. Ein Wechsel zu DE/EN/FR/IT/NL/PL rendert den sichtbaren Text ohne Neustart neu.

**FAKT (Verifikation):** Build 0/0; Windows und Debian 13 (WSL2) **507/507** Tests grün; `SELFCHECK OK … 0.6.6 … SQLite ok` auf beiden Systemen. Neue Regressionstests prüfen sechs Ursachen auf Deutsch und nach Sprachwechsel, jeweils ohne Rohtext im Dialog.

**FAKT (Release):** PR [#23](https://github.com/Ebenhoeh80/xplat-maxcube/pull/23) wurde als Squash `05fa4c6` gemergt, alle sieben Checks waren grün; der annotierte Tag `v0.6.6` zeigt auf den Merge-Commit und wurde erst danach erstellt. Der Release-Lauf `45845522904` und das Release [v0.6.6](https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.6.6) sind veröffentlicht. `xplat-maxcube-0.6.6-win-x64.zip` hat SHA-256 `8565d463dadfb3f1768ed4fff62a15ee52f9d05f32a40e953f7f7bb785e01ffd`, `xplat-maxcube-0.6.6-linux-x64.zip` SHA-256 `aefb701ee6074873bc1bb898da20d3dd73b526447ebb5881af33dd2ad68a9e80`; beide Hashes stimmen mit den GitHub-Digests überein, und beide heruntergeladenen Pakete liefen fensterlos mit `SELFCHECK OK … 0.6.6 … SQLite ok` (Windows 10.0.26300, Debian GNU/Linux 13 trixie). Der Doku-Nachtrag der Belege erfolgt ohne neues Tag.

**UNBEKANNT (Stand 0.6.6):** Der nmap-Befehl wurde nicht ausgeführt; die Reaktion des Original-Cube auf einen halboffenen SYN-/connect-Scan ohne `q:` blieb ungemessen. Die Avalonia-Sichtprüfung wurde in 0.6.7 automatisiert und ist in §25 geklärt; die Muttersprachlerprüfung der sechs Sprachen steht weiter aus. Der Scan bleibt als lesender Bediener-Schritt außerhalb der App optional; er darf nie parallel zur einen Cube-TCP-Session laufen.

## 25. Sprachwechsel und Session-Release 0.6.7

**FAKT (Avalonia-Ursache):** Die VM-Tests waren grün, obwohl die Oberfläche deutsch blieb. Ein Headless-Render-Test mit dem echten `MainWindow` und `FluentTheme` zeigte: `{Binding Loc[Schlüssel]}` wird durch `PropertyChanged("Item[]")` des `Localizer` nicht neu ausgewertet; auch `Item[Schlüssel]` und eine bloße Benachrichtigung der VM-Eigenschaft `Loc` mit demselben Objekt genügen nicht. Erst ein neues Objekt auf der gebundenen Eigenschaft aktualisiert alle Texte (`HeadlessBindingProbeTests`, temporär; dauerhaft `HeadlessLanguageTests.cs`). Der Fix bindet die XAML an `Labels` und ersetzt dieses Objekt in `OnLanguageChanged` (`MainWindowViewModel.Admin.cs:367-374`), während der interne `Localizer` für Tray und Kind-Viewmodels stabil bleibt.

**FAKT (Sichtprüfung jetzt hardwarefrei automatisiert):** Der Headless-Test rendert den echten `MainWindow` mit Fluent-Theme und prüft DE→EN für „Verbinden“/`Connect`, „Trennen“/`Disconnect`, Reiter „Geräte“/`Devices`, Überschrift „Gerät“/`Device` und Gerätetyp „Heizkörperthermostat“/`Heating thermostat`. Eine Theory wiederholt die Gerätetexte für EN, FR, IT, NL und PL. Damit ist die frühere UNBEKANNT-Markierung „Avalonia-Sichtprüfung“ aufgehoben. Die Muttersprachlerprüfung bleibt offen.

**FAKT (Hardwaresonde 26.11.2026):** Eine lesende Protokollsonde an `<cube-ip>:62910` mit `H:`-Handshake, anschließendem `q:` und EOF-Lesen ergab:

| Messung | Ergebnis |
|---|---|
| Connect + `H:` | 0,344 s; `H:<cube-serial>,…` |
| EOF nach `q:` | ja, 0,009 s; Restzeile `M:00,01,VgIGAQlFc3N6aW1tZXI…` |
| erneuter Connect nach 2 s | 0,289 s, neuer `H:`-Handshake, EOF erneut in 0,010 s |
| harter Close ohne `q:` | erneuter Connect nach 2 s in 0,299 s, EOF nach `q:` in 0,016 s |

Der Cube gab in dieser einen rohen Sonde die TCP-Session unmittelbar frei; ein mehrsekündiges Halten der Session nach `q:` oder nach hartem Close war **in dieser Sonde** nicht reproduzierbar. Der App-Cleanup sendet `q:` genau einmal, wartet begrenzt auf EOF und schließt den Socket (`CubeGateway.cs:234-255`, `CubeGatewayTests.cs:35-62`). Der Shutdown läuft über `TryShutdown()` und damit über `ShutdownRequested` (`App.axaml.cs:62-76,94-96`). ~~**INFERENZ:** Eine beobachtete Verzögerung nach dem Schließen stammt daher eher aus der App/Sitzungsebene (z. B. Reconnect-Backoff oder eine zweite Instanz mit der einen Cube-Session) als aus einem Cube-Session-Timeout.~~ **Korrektur 18:36 Uhr:** Diese Verallgemeinerung ist durch den App-Pfad widerlegt; siehe §26. Die Tabellenwerte selbst bleiben als Beleg für die rohe Einzelsonde gültig.

**FAKT (Linux-Desktop):** Der Nutzer bestätigte am 26.11.2026 ausdrücklich: „Linux Desktop funktiojniert auch“. Damit ist der frühere UNBEKANNT-Punkt zum nativen Linux-Desktop außerhalb WSLg geklärt; automatisiert geprüft bleiben weiterhin Build, Selbsttest und Paketstart unter Debian 13 (WSL2).

**FAKT (Release):** PR [#25](https://github.com/Ebenhoeh80/xplat-maxcube/pull/25) wurde als Squash `d452d82` gemergt, alle sieben Checks waren grün; der annotierte Tag `v0.6.7` zeigt auf den Merge-Commit und wurde erst danach erstellt. Der Release-Lauf `45853761096` und das Release [v0.6.7](https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.6.7) sind veröffentlicht. `xplat-maxcube-0.6.7-win-x64.zip` hat SHA-256 `8e9fdec601730e4c6231c5b26c092aa1e0f339009e66ef7e9756728096c7a977`, `xplat-maxcube-0.6.7-linux-x64.zip` SHA-256 `4d8ae381e054b1d5343a9a598905ea47b97c1cf0e0d4bf75b09d187681c358fd`; beide Hashes stimmen mit den GitHub-Digests überein, und beide heruntergeladenen Pakete liefen fensterlos mit `SELFCHECK OK … 0.6.7 … SQLite ok` (Windows 10.0.26300, Debian GNU/Linux 13 trixie). Der Doku-Nachtrag der Belege erfolgt ohne neues Tag.

**UNBEKANNT:** Die Reaktion des Original-Cube auf einen nmap-Scan ohne `q:` wurde weiterhin nicht gemessen; sie ist für den Verbindungs- und Reconnect-Pfad nicht relevant. Eine Muttersprachlerprüfung der sechs Sprachen steht aus. Audit-, Log-, Diagnose- und Strukturtexte bleiben historische Rohtexte und werden nicht nachträglich übersetzt.

## 26. App-Trennung blockiert die Cube-Session (0.6.8)

**FAKT (Nutzerbericht und Lokallog):** Am 26.11.2026 um 17:19:26 Uhr verband der Nutzer per Schaltfläche, trennte um 17:19:35 und erneut um 17:19:47 Uhr; um 17:20:11 Uhr meldete die App `Cube unter <Cube-IP>:62910 nicht erreichbar - IP/Port prüfen und andere Clients trennen. (CubeTransportException)` (`maxcube-20261126.log:76-82`). Die zwei Trennzeilen pro Klick sind erwartungskonform (`MainWindowViewModel.cs:657` und `:1192`). Der Nutzer meldete: „habe per schaltfläche verbunden und danach getrennt. danach war wieder kein connect möglich. jetzt ist er wieder nicht mehr erreichabr.“

**FAKT (eigene lesende Sonden 17:21–18:00 Uhr):** Ping auf den Cube 2/2, 3–4 ms; TCP 62910 von Windows und WSL jeweils `connect timeout`, auch nach 30 s und nach weiteren 120 s. `Get-NetTCPConnection` und `ps`/`ss` zeigten keinen lokalen Halter der Verbindung. Der Nutzer bestätigte: „Alles zu – Cube hängt“. Damit ist die rohe Einzelsonde aus §25 **nicht** auf den App-Trennpfad übertragbar.

**FAKT (Ursache im Code):** Der Cube sendet nach `q:` eine Abschlusszeile (z. B. `M:00,01,…`) und erst danach EOF (`HARDWARE-VERIFY.md:383`). Die bisherige `AwaitDisconnectEofAsync` las genau **eine** Zeile mit 200-ms-Budget. Damit konnte die Abschlusszeile als EOF missverstanden und der Socket vor dem echten EOF geschlossen werden. Der Fix in `CubeGateway.cs:453-474` liest innerhalb eines gemeinsamen 200-ms-Budgets alle Zeilen bis zum echten EOF, bevor der Socket geschlossen wird.

**FAKT (Hardware-Gegenprobe 18:36 Uhr):** Nach der Nutzer-Rückmeldung „ist wieder erreichbar“ lief der opt-in-Test `Hardware_disconnect_releases_the_only_cube_session` (`CubeGatewayTests.cs:97-125`) mit `MAXCUBE_HARDWARE_ENDPOINT=<host>:62910` **1/1 grün** (2 s): zwei vollständige Zyklen `H:`-Handshake + Zustandslesen bis `L:` → `q:` → EOF → Socket-Close → erneuter Connect. Der Endpoint kommt ausschließlich aus der Umgebungsvariable; im Code ist keine feste Adresse verdrahtet. Es wurden keine Konfigurations-, Schreib-, Reboot- oder Werksresetbefehle gesendet; `nmap` wurde nicht verwendet.

**FAKT (Verifikation):** Build 0 Warnungen/0 Fehler; Debian 13 (WSL2) **514/514** Tests ohne und **515/515** mit gesetztem Hardware-Endpoint. PR [#27](https://github.com/Ebenhoeh80/xplat-maxcube/pull/27) hat **7/7** Checks grün. Wiederholbar mit:

```bash
MAXCUBE_HARDWARE_ENDPOINT=<host>:62910 dotnet test tests/MaxCube.Infrastructure.Tests/MaxCube.Infrastructure.Tests.csproj --no-restore --filter FullyQualifiedName~Hardware_disconnect_releases_the_only_cube_session
```

Ohne die Variable ist der Test ein No-op, damit CI und Entwicklerrechner kein Gerät voraussetzen. **INFERENZ:** Der EOF-Drain ist die Ursache der Wiedererreichbarkeit; ein Beweis gegen andere, gleichzeitige Effekte (z. B. Stromreset durch den Nutzer) ist aus dem Test allein nicht ableitbar. **UNBEKANNT:** Die Reaktion des Cube auf einen nmap-Scan ohne `q:` bleibt ungemessen und ist für den App-Pfad nicht relevant.

**FAKT (Release):** PR [#27](https://github.com/Ebenhoeh80/xplat-maxcube/pull/27) wurde als Squash `2b88567` in `main` gemergt, alle sieben Checks waren grün; der annotierte Tag `v0.6.8` zeigt erst danach auf den Merge-Commit. Der Release-Lauf `45870498515` und das Release [v0.6.8](https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.6.8) sind veröffentlicht. `xplat-maxcube-0.6.8-win-x64.zip` hat SHA-256 `1d6c9b83f5e3c0905e35cec2a9cecaf47b8bd35db0bb5d00fa8fb27711907612`, `xplat-maxcube-0.6.8-linux-x64.zip` SHA-256 `3f1d4ecb21cfbf2d877c4c2120b2f4ab65420c4785a597b672d7c07516086e00`; beide Hashes stimmen mit den GitHub-Digests überein, und beide heruntergeladenen Pakete liefen fensterlos mit `SELFCHECK OK … 0.6.8 … SQLite ok` (Windows 10.0.26300, Debian GNU/Linux 13 trixie; Exitcode 0 je). Der Doku-Nachtrag erfolgt ohne neues Tag.

## 27. Quality-Sweep: Hardware-Gegenprobe und Desktop-Sichtprüfung (27.11.2026)

**FAKT (freigegebener Endpoint):** Der Nutzer stellte den Cube unter `<cube-ip>:62910` exklusiv zur Verfügung (HA-Integration bewusst deaktiviert). Der opt-in-Test `Hardware_disconnect_releases_the_only_cube_session` (`CubeGatewayTests.cs:97-125`) lief damit **1/1 grün** (2 s): zwei vollständige Zyklen `H:`-Handshake + Zustandslesen bis `L:` → `q:` → EOF → Socket-Close → erneuter Connect. Rein lesend; keine Konfigurations-, Schreib-, Reboot- oder Werksresetbefehle, kein `nmap`. Der Endpoint kam ausschließlich aus `MAXCUBE_HARDWARE_ENDPOINT`; im Code ist weiterhin keine feste Adresse verdrahtet.

**FAKT (Desktop-Darstellung):** Nach Installation des `Microsoft.WindowsDesktop.App 10.0.15` startete `MaxCube.UI.Desktop.exe` (0.6.8) fensterbar mit Titel `MAX! Cube - Lokale App 0.6.8`. Ein `PrintWindow`-Screenshot wurde per Windows-OCR ausgewertet und zeigte die gerenderte Oberfläche: Host `<cube-ip>`, Port `62910`, Schaltflächen `Cube suchen`, `Verbinden`, `Trennen`, `Cache laden`, die Tabs `Räume`, `Wochenprofil`, `Haus`, `Konfiguration`, `Geräte`, `Cube`, `Status`, `Hilfe`, `Einstellungen`, `Über` sowie `Solltemperatur 21`, `ECO`, `Comfort`, `Temporary (1 h)`, `Nicht vom Cube gelesen`. Beleg: Screenshot (Sitzungsartefakt, nicht repo-versioniert). **Restrisiko:** OCR bestätigt Text und Struktur, aber keine Pixelgenauigkeit, Farben oder Layout bei anderen Fenstergrößen/Sprachen.

**FAKT (Gesamtsuite):** Windows und Debian 13 (WSL2) je **519/519** Tests grün, Build 0 Warnungen/0 Fehler, `--selfcheck` `OK`; GitHub-CI und CodeQL auf `main` grün. Details in `CHANGELOG.md`.

## 28. Nutzerbestätigung 27.11.2026: Linux-Optik und Sprachprüfung

**FAKT (Nutzer, 27.11.2026):** Die Optik der Desktop-App unter Linux wurde geprüft und „augenscheinlich ok“ befunden. Damit ist der visuelle Eindruck auf dem echten Linux-Desktop bestätigt. Tray-Sonderfälle und „Schließen versteckt Fenster" wurden dabei nicht ausdrücklich geprüft; die protokollspezifische Prüfung bleibt offen (§9 in `ARCHITECTURE.md`).

**FAKT (Nutzer, 27.11.2026):** Die Muttersprachlerprüfung ist für Deutsch und Englisch abgeschlossen: beide Fassungen sind ok. Für Französisch, Italienisch, Niederländisch und Polnisch erwartet der Nutzer Rückmeldung über Issues oder PRs; diese vier Sprachen bleiben bewusst OFFEN. Die älteren `UNBEKANNT`-Vermerke in den vorherigen Abschnitten zu „sechs Sprachen" sind damit nur noch für FR/IT/NL/PL aktuell; die deutsche Fassung bleibt maßgeblich.

## 29. Release 0.7.0: Audit-Aufbewahrung, Quell-Tags und Diagnose-Zeitpunkte (27.11.2026)

**FAKT (Umbau):** PR [#36](https://github.com/Ebenhoeh80/xplat-maxcube/pull/36) wurde als Squash
`fcae393` in `main` gemergt. Der Umbau ergänzt `audit.retentionDays` (1..365, Default 30),
sprachneutrale Audit-Quell-Tags (`user`, `session`, `reconnect`, `system`) und die Zeitpunkte
„Letzte Verbindung“, „Cube unerreichbar“ und „Reconnect erfolgreich“ im lokalen
Diagnosebericht. Das SQLite-Schema blieb bei Version 1.

**FAKT (Verifikation):** Windows und Debian 13 (WSL2) je Build 0 Warnungen/0 Fehler und
**529/529** Tests grün (Domain 64, Application 86, Protocol 198, Infrastructure 68, UI 113),
`--selfcheck` `OK` mit 0.7.0. Sechs neue Avalonia-Headless-Fälle prüfen das gerenderte
Aufbewahrungs-Label in allen Sprachen. Der opt-in Hardwaretest
`Hardware_disconnect_releases_the_only_cube_session` lief mit
`MAXCUBE_HARDWARE_ENDPOINT=<host>:62910` **1/1 grün**; keine Schreibkommandos, kein `nmap`.
Alle sieben PR-Checks (Analyze actions/csharp, CodeQL, Windows/Linux Build-and-Test und
Publish) waren grün.

**FAKT (Release):** Der annotierte Tag `v0.7.0` zeigt auf `fcae393`; der Release-Lauf
`45963363720` war erfolgreich. Die Release-Notes wurden aus dem zweisprachigen Abschnitt
`CHANGELOG.md` erzeugt. `xplat-maxcube-0.7.0-win-x64.zip` hat SHA-256
`85c3007f536dac11e7cf1e6f0baf633791c768682dbe9c457f914eb4488f7706`,
`xplat-maxcube-0.7.0-linux-x64.zip` SHA-256
`09cf927ffcedf67a3bf465de178a903cb95d3e204c1d49d4d34bc8c87b1b6421`. Beide Digests stimmen
mit der GitHub-API überein; beide heruntergeladenen Pakete liefen fensterlos mit
`SELFCHECK OK … 0.7.0 … SQLite ok` (Windows 10.0.26300, Debian GNU/Linux 13 trixie; Exitcode 0
je). **Doku-Nachtrag ohne neues Tag.**

## 30. Version 0.8.0: hardwarefreie Abschlussprüfung (27.11.2026)

**BEOBACHTUNG (Finalstand):** Windows 10 und Debian 13 (WSL2, SDK 10.0.404) bauen mit
**0 Warnungen / 0 Fehler** und laufen **553/553** hardwarefreie Tests grün: Domain 64,
Application 90, Protocol 200, Infrastructure 69, UI 130. Der UI-Test prüft im Avalonia-
Headless-Host das Drop-Ziel und den eigenen Drag-Griff; weitere Fälle sichern 5-Minuten-
Raster, Reihenfolge, Doppelzeiten, 13-Punkte-Grenze, freie `Temporary`-Endzeit, die
tablokalen Raumauswahlen und den Schreib-Gate von Wake-up bei gepufferten/veralteten Werten. `dotnet format --verify-no-changes`, die NuGet-Schwachstellenprüfung
(inklusive transitiver Pakete) und das Parsing beider Workflow-YAMLs sind grün. `actionlint`
war in dieser Umgebung nicht verfügbar; die GitHub-Action-Analyse war im PR [#38](https://github.com/Ebenhoeh80/xplat-maxcube/pull/38) grün.

**BEOBACHTUNG (Pakete):** Die selbstständigen Publish-Pakete für `win-x64` und `linux-x64`
meldeten `--selfcheck` `OK` mit Version 0.8.0 und `SQLite ok` (Exitcode 0). Der SHA-256-Schritt
des Release-Workflows wurde in WSL mit drei Dateien nachgefahren (`sha256sum -c`: grün).
Die Digests sind reine Prüfsummen, keine Signaturbehauptung.

**FAKT (bewusst nicht ausgeführt):** Für die neue Benutzeraktion `WakeupCommand` (`z:`) wurde
kein Hardware-Schreibtest hinzugefügt. Die Aktion ist nur über die ausdrücklich bestätigte
Oberflächenhandlung erreichbar und wird nie automatisch in andere Schreibpfade eingebettet.
`A:` bestätigt nur die Annahme durch den Cube, nicht die fachliche Wirkung an Geräten. Es wurde
kein `nmap` eingesetzt und keine nicht freigegebene Hardware angesprochen.

**FAKT (Release):** PR [#38](https://github.com/Ebenhoeh80/xplat-maxcube/pull/38) wurde als
Squash `641b436248e3b236bd53ddbe22a669ef5c77945a` gemergt; alle sieben Checks waren grün.
Der annotierte Tag `v0.8.0` zeigt auf den Merge-Commit und wurde erst danach erstellt. Der
Release-Lauf `45977502002` und das Release
[v0.8.0](https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.8.0) sind veröffentlicht.
`xplat-maxcube-0.8.0-win-x64.zip` hat SHA-256
`163a94253545b3261d1ff116a25d5b7be68e3e9d59e4d2daa210301e48af6936`,
`xplat-maxcube-0.8.0-linux-x64.zip` SHA-256
`b940c8b51a7b689c16108e86ee07fd163312c1869a9bb91d948f7bc6ba2c13e9`; beide Digests stimmen
mit `SHA256SUMS.txt` und der GitHub-API überein (`sha256sum -c`: grün). Beide heruntergeladenen
Pakete liefen fensterlos mit `SELFCHECK OK … 0.8.0 … SQLite ok` (Windows 10.0.26300,
Debian GNU/Linux 13 trixie; Exitcode 0 je). Die Release-Notes stammen aus dem Abschnitt
`## [0.8.0]` des `CHANGELOG.md`. **Doku-Nachtrag ohne neues Tag.**

## 31. Version 0.8.1: Korrektur des Temporary-Datumsfelds (27.11.2026)

**FAKT (Fehler):** Im Räume- und Haus-Reiter zeigte das Datumsfeld der `Temporary`-Endzeit
`System.InvalidCastException: Could not convert '11/27/2026 00:00:00' (System.DateTime) to
'System.Nullable`1[System.DateTimeOffset]'` (Nutzer-Screenshot, Raum „<room-name>“). **Ursache
(Code):** `DatePicker.SelectedDate` ist in Avalonia 12 ein `DateTimeOffset?`, die Property
`MainWindowViewModel.TemporaryEndDate` war `DateTime?`. **Fix:** Property auf `DateTimeOffset?`
umgestellt; Zeit und Offset bleiben beim Datumswechsel erhalten.

**BEOBACHTUNG (Prüfung):** Neuer Headless-Test rendert das echte Fenster und prüft Picker-Wert,
Validierungsfehler und Zurückschreiben. Windows 10 und Debian 13 (WSL2): Build 0/0,
**554/554** Tests (UI 131), `dotnet format --verify-no-changes` Exit 0, keine anfälligen Pakete,
Publish + `--selfcheck` `OK` mit 0.8.1. Kein Cube-Zugriff, kein `nmap`.

**FAKT (Release):** PR [#40](https://github.com/Ebenhoeh80/xplat-maxcube/pull/40) wurde als
Squash `1498134237d556fded6d7f013ac8455b538d9e1e` gemergt (sieben Checks grün); der annotierte Tag
`v0.8.1` zeigt auf den Merge-Commit. Release-Lauf `45983196495`,
[Release v0.8.1](https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.8.1).
`xplat-maxcube-0.8.1-win-x64.zip` SHA-256
`884e668f082bbbd2b6224b77bedbe10ca69918766a60dc4af95a5384a36c909f`,
`xplat-maxcube-0.8.1-linux-x64.zip` SHA-256
`431bc24e8ce32d4c2a425fad23633f488594cd05107b2cb53a3330e911e0d7a6`; beide stimmen mit
`SHA256SUMS.txt` überein (`sha256sum -c` grün). Beide heruntergeladenen Pakete liefen mit
`SELFCHECK OK … 0.8.1 … SQLite ok` (Windows 10.0.26300, Debian GNU/Linux 13; Exitcode 0 je).

## 32. Version 0.8.2: UDP-Race im Nutzerprotokoll (27.11.2026)

**FAKT (Eingabe):** Das Nutzerprotokoll vom 27.11.2026 enthält um 11:48:08 einen
`InvalidOperationException`- und um 11:48:17 einen `SocketException`-Fehler mit dem Prefix
„Netzwerkkonfiguration fehlgeschlagen". Beide Zeilen stammen aus `MainWindowViewModel.RunAsync`
mit `errorPrefix = L("ErrNetwork")`, also aus einer expliziten Netzwerkaktion, nicht aus dem
leisen Reiter-Read (`TryReadAsync` schreibt nur WARN/Status).

**FAKT (Code):** Der Auto-Read des Cube-Reiters ruft `ReloadAsync` auf; dabei ist `_current`
zwischen `DisconnectAsync` und `ConnectAsync` kurz null. `CanAdmin` war nur an `IsBusy` und
`IsConnected` gebunden; der leise Read setzt `IsBusy` nicht. `UdpNetworkConfigurator`,
`UdpDiscoveryTransport` und `CubeMaintenanceGateway` banden alle ohne Sperre denselben lokalen
UDP-Port 23272. Die Retry-Schleife fing `SocketException` beim Senden/Empfangen nicht ab.

**INFERENZ (Ablauf):** Ein Klick auf „Netzwerk lesen" während des Auto-Reads läuft in die
Trenn-/Verbindungslücke und erzeugt die `InvalidOperationException`. Ein zweiter Versuch kollidiert
mit dem noch laufenden UDP-Read auf Port 23272 und erzeugt die `SocketException`. Die Klicks selbst
sind nicht protokolliert; der Ablauf ist aus Code und Zeitstempeln abgeleitet.

**FAKT (Maßnahmen):** `IsCubeAutoReading` sperrt Admin-Befehle und den `RunAsync`-Pfad für
explizite Aktionen, solange der leise Read läuft. Ein prozessweites `UdpPortGate` serialisiert
Discovery, Netzwerkkonfiguration und Reboot auf Port 23272. Bind- und Empfangsfehler werden als
`CubeCommunicationFailedException` mit Ursache gewrappt. Das Log enthält jetzt Aktionsstart,
Ausnahmetyp plus Detail (`SocketError`/nativer Code) und WARN je fehlgeschlagenem
Auto-Read-Abschnitt. Kein neues Paket, kein Hardware-Schreibzugriff, kein `nmap`.

**BEOBACHTUNG (Verifikation):** Windows 10 und Debian 13 (WSL2): Build 0 Warnungen/0 Fehler,
**558/558** Tests (Domain 64, Application 90, Protocol 200, Infrastructure 71, UI 133),
`dotnet format --verify-no-changes` Exit 0, NuGet-Audit ohne Funde, YAML beider Workflows
geparst, `--selfcheck` `OK` mit 0.8.2 in Debug- und Publish-Ausgaben auf beiden Systemen.
Vier Regressionstests belegen parallele UDP-Lesungen, Portkonflikt als
`CubeCommunicationFailedException`, blockierte Admin-Befehle während des Auto-Reads und
Exception-Detail im Log. **UNBEKANNT:** die tatsächlichen Klicks, der `SocketErrorCode` im
Originalprotokoll und die Hardware-Antwort auf UDP 23272; die Kausalität bleibt daher INFERENZ,
die Race-Beseitigung ist jedoch hardwarefrei bewiesen.

**FAKT (Release):** PR [#42](https://github.com/Ebenhoeh80/xplat-maxcube/pull/42) wurde als
Squash `574c2d265b881292c6051e17e8db8145fc6e6d45` gemergt (sieben Checks grün); der annotierte Tag
`v0.8.2` zeigt auf den Merge-Commit. Release-Lauf `45991073744`,
[Release v0.8.2](https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.8.2).
`xplat-maxcube-0.8.2-win-x64.zip` SHA-256
`8400335318a36e7c3bbe7bc47389e18bcc0d1118afd6c5f5e135e58c05439f76`,
`xplat-maxcube-0.8.2-linux-x64.zip` SHA-256
`172615969a9c83cfd9d5d34f8c1e80a7e6deb0b26a6e911b4e76eec0e0001c3f`; beide stimmen mit
`SHA256SUMS.txt` überein (`sha256sum -c` grün). Beide heruntergeladenen Pakete liefen mit
`SELFCHECK OK … 0.8.2 … SQLite ok` (Windows 10.0.26300, Debian GNU/Linux 13; Exitcode 0 je).

## 33. Version 0.8.3: Protokoll-Labels und UDP-Timeouts (27.11.2026)

**FAKT (Eingabe):** Das zweite Nutzerprotokoll vom 27.11.2026 beginnt um 12:45:09 mit App 0.8.2.
Discovery läuft 12:45:13–15 erfolgreich, die TCP-Verbindung steht ab 12:45:17. Um 12:45:27
startet der leise Cube-Reiter-Read; um 12:45:39 steht
`Netzwerk: CubeCommunicationFailedException: The cube did not answer the UDP request.`,
unmittelbar danach aber `Aktion abgeschlossen.`. Der explizite Netzwerkleseversuch um
12:45:42 endet um 12:45:52 mit derselben Exception. Klickzeiten, Stacktrace und
`SocketErrorCode` fehlen.

**FAKT (Log-Code):** `MainWindowViewModel.RunAsync` schrieb den Aktionsstart als
`L("ActionStarted", errorPrefix)`. Dadurch entstanden die gemeldeten Zeilen
„Aktion gestartet: Cube-Suche fehlgeschlagen“ und „Aktion gestartet: Verbindung fehlgeschlagen“.
Dieselbe Methode schrieb nach `quiet`-Reads immer `OkAction`, auch wenn `TryReadAsync` gerade
eine WARN für einen Abschnitt protokolliert hatte. Beide Zeilen sind eindeutig dem Code
zuzuordnen; die Ursache der UDP-Timeouts ist daraus nicht ableitbar.

**FAKT (UDP-Code):** Beide Fehler laufen durch `UdpNetworkConfigurator.RequestAsync`: fünf
Versuche mit je 2 s auf dem festen lokalen Port 23272, Unicast an den gespeicherten Endpoint.
Die 10 s bzw. 12 s der Protokolle passen zu ausgeschöpften Zeitfenstern. Der identische
Außentext entsteht sowohl bei Timeout als auch bei verworfener Antwort; der innere Grund
wurde bisher nicht protokolliert. Der Originalclient verlangt vor `c`/`C` ausdrücklich
`assertNotConnected()` (`decompiled/.../LocalController.java`, `getNetworkConfiguration`/
`setNetworkConfiguration`); unsere App las dagegen nur im verbundenen Zustand. Der Original-
UDP-Proxy bleibt innerhalb eines 2-s-Fensters empfangsbereit, wenn ein Datagramm verworfen
wird (`decompiled/.../CubeUdpProxy.java`).

**INFERENZ:** Die stärkste, aber hardwaremäßig nicht bewiesene Ursache ist, dass der Cube
UDP-Konfigurationszugriffe bei aktiver TCP-Session nicht beantwortet. Die Korrelation
stimmt mit der Timeline und dem Originalcode überein; ein Portkonflikt ist durch die
konkrete Fehlermeldung ausgeschlossen, da er einen anderen Text erzeugt hätte.

**FAKT (Maßnahmen):** Explizite Aktionen erhalten jetzt echte Aktionsnamen; ohne Name erscheint
ein neutraler Starttext. Leise Reads schreiben keinen generischen Abschluss mehr. Logdetails
enthalten die verketteten inneren Ausnahmen. `CubeApplicationService.ReadNetworkConfigurationAsync`
sichert Serial und Endpoint, trennt die TCP-Session vor der `c`-Anfrage und verbindet in einem
`finally`-Block wieder, auch bei Fehler und Abbruch. Die UDP-Empfangsschleife bleibt im selben
Zeitfenster, wenn ein Datagramm fremd oder fehlerhaft ist. Nur lesende Zugriffe wurden umgestellt;
Schreiben behält Bestätigung, Gate und Audit. Kein Hardwarezugriff, kein `nmap`, kein `z:`-Test.

**BEOBACHTUNG (Verifikation):** Windows 10 und Debian 13 (WSL2): Build 0 Warnungen/0 Fehler,
**564/564** Tests (Domain 64, Application 92, Protocol 200, Infrastructure 72, UI 136),
`dotnet format --verify-no-changes` Exit 0, NuGet-Audit ohne Funde, YAML beider Workflows
geparst, `--selfcheck` `OK` mit 0.8.3 in Debug- und selbstständigen Publish-Ausgaben auf
beiden Systemen. Sechs neue Regressionstests belegen Aktionsnamen, innere Ursache, keinen
falschen Erfolg nach leisem Fehler, TCP-freies UDP-Lesen mit Wiederverbindung bei Erfolg und
Fehler sowie das Verwerfen fehlerhafter Datagramme im selben Zeitfenster. **UNBEKANNT:**
ob der Cube tatsächlich wegen der TCP-Session schwieg, ob der Endpunkt und die Seriennummer
im Kundenlog übereinstimmten und welcher innere Fehler vorlag. Die Maßnahmen sind hardwarefrei
belegt, die Hardwarekausalität bleibt INFERENZ.

**FAKT (Release):** PR [#44](https://github.com/Ebenhoeh80/xplat-maxcube/pull/44) wurde als
Squash `24eac2dd918d2443a0022f605e9d884d37a6f713` gemergt (sieben Checks grün); der annotierte Tag
`v0.8.3` zeigt auf den Merge-Commit. Release-Lauf `45997414559`,
[Release v0.8.3](https://github.com/Ebenhoeh80/xplat-maxcube/releases/tag/v0.8.3).
`xplat-maxcube-0.8.3-win-x64.zip` SHA-256
`4ed5f84bf166c1ac2a4cdec9abbd538e35add7aca94cbbc10892bd35b88031de`,
`xplat-maxcube-0.8.3-linux-x64.zip` SHA-256
`eebe21d6c40619ae527e6348198788ce7808892f038e2df91955c05788259213`; beide stimmen mit
`SHA256SUMS.txt` überein (`sha256sum -c` grün). Beide heruntergeladenen Pakete liefen mit
`SELFCHECK OK … 0.8.3 … SQLite ok` (Windows 10.0.26300, Debian GNU/Linux 13; Exitcode 0 je).
Auch in diesem Schritt erfolgte kein Hardwarezugriff, kein `nmap` und kein Schreibtest.

## 19. Befunde 04./05.12.2026: Einzelgerät-Sollwert und Verbindungsverlust

- **Raumbefehl wirkt auf Nachbarräume (BEOBACHTUNG):** Raumbefehle (Flag 04 mit Master-Adresse) haben mehrfach Nachbarräume verändert.
- **Einzelgerät-Sollwert (BEOBACHTUNG, Konfidenz mittel):** Frame 0x40 mit Flag 00, Modusbit Manuell (Bit 6) und Temperatur in Byte 10 hat den Zielwert übernommen; in 2 Befehlen keine Nachbaränderung. Stichprobe 2, nicht wiederholt. Umsetzung: SetDeviceSetPointCommand (src/MaxCube.Protocol/Commands/RoomCommands.cs).
- **Verbindungsverlust (BEOBACHTUNG):** In seltenen Fällen verlieren alle Geräte gleichzeitig das Initialized-Bit (Bit 1) im L:-Block. Die App zeigt solche Geräte als „Verbindung verloren“ (DeviceStateInfo.LinkLost, src/MaxCube.Protocol/State/CubeStateAssembler.cs). Ursache unbekannt.
- **Sitzungsdauer (CODE):** Die App hält die TCP-Sitzung zwischen den Abrufen offen. Keine Änderung in diesem Schritt, siehe offene Punkte.
- **Offen:** Byte 9 (Raum-ID) bleibt beim Einzelgerätebefehl 0, wie im getesteten Frame; Wiederholung auf der Hardware; Ursache des Verbindungsverlusts; Freigabe der Sitzung nach jedem Abruf.

## 34. Leere `M:`-Zeile und gemerktes Layout (18.12.2026)

**FAKT (Log):** Das Tageslog meldete beim Verbinden `CubeCommunicationFailedException: M: line has 0 arguments instead of 3.` (`nachweise/2026-12-18-verbindungsfehler-leere-m-metadata.md`).

**FAKT (Herstellercode):** `CubeConnection.java:172-180` verarbeitet eine `M:`-Zeile nur bei genau drei Argumenten und ignoriert sie sonst. Eine leere Zeile ist damit kein Verbindungsfehler, sondern „keine Metadaten“.

**FAKT (rein lesende Sonde):** Die Initialfolge war `H:`, `M:` (leer), `C:`, `L:` (leer). Es wurden ausschließlich Lesekommandos und zum Abschluss `q:` gesendet; keine Konfigurations-, Reboot- oder Reset-Befehle, kein `nmap`.

**FAKT (Endverifikation mit gepatchter Bibliothek):** Ein lokaler Treiber mit denselben `CubeConnectionOptions` wie die App und dem Loader aus dem vorhandenen SQLite-Cache meldete `connect: ok`, `rooms=6, devices=9`, `room with setpoint=6`, `disconnect: ok`. Die Cache-Datei wurde dafür in eine temporäre Kopie dupliziert; die Originaldatei blieb unberührt. Der Opt-in-Test `Hardware_disconnect_releases_the_only_cube_session` bestand ebenfalls (zwei Verbindungen hintereinander, je mit sauberer `q:`-Trennung). Seriennummer, IP und Cache-Inhalte werden hier nicht wiedergegeben.

**INFERENZ:** Der Cube meldet in dieser Sitzung keine Metadaten, wohl aber eine Konfigurationszeile. Die angezeigten Räume und Geräte stammen aus dem letzten gültigen Cache, nicht aus einer frischen `M:`-Antwort. Die App ist damit wieder bedienbar; ob der Cube seine Struktur dauerhaft verloren hat oder nur diese Sitzung keine Metadaten sendet, bleibt UNBEKANNT.

**FAKT (Abschlussverifikation):** Die app-maxcube-Suite ist mit 633/633 Tests grün (Domain 67, Application 114, Infrastructure 83, Protocol 208, UI 161); `dotnet format --verify-no-changes`, `--selfcheck` und der Hardware-End-to-End-Test mit Cache-Loader sind ebenfalls grün. Die HA-Suite bleibt mit 249 bestanden und 2 xfailed grün; Ruff ist sauber.

**FAKT (Schreibschutz):** Bei leerem M: ist `_sessionMetadata == null`. Die Anwendung setzt `LayoutSource=RememberedLayout` oder `CacheUnavailable` und sperrt Strukturbefehle bereits vor Radio/Metadata-Aufruf. Ein Cache-Restore prüft Seriennummer, leeres Ziel, Duplikate und Raumlimit; ein Cache-Lesefehler darf den vorhandenen SQLite-Snapshot nicht mit einem leeren Zustand überschreiben.

**RISIKO / OFFEN:** Würde der Cube absichtlich alle Räume löschen und dabei weiterhin leere Metadaten senden, würde das gemerkte Layout sie wieder anzeigen. Strukturänderungen sind in dieser Sitzung weiterhin gesperrt, weil `_sessionMetadata` null bleibt; ein Schreiben auf Basis gecachter Metadaten findet nicht statt. `M:00,01,` bleibt unverändert als dreiteilige Zeile mit leerem Payload akzeptiert; dafür gibt es keine Hardwareevidenz. Kein Push, Tag oder Release.
