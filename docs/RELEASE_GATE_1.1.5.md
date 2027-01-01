# Release-Gate 1.1.5

**Stand:** 2027-01-01

## Freigabestatus

**EMPFOHLUNG: FREIGABE nach vollständigem CI-/Test-/Live-Readback-Gate.**

Die 1.1.5 enthält einen UI-/Validierungsfix für Wochenprogramm-Grenzen und eine professionelle API-/Lessons-Learned-Dokumentation. Kein Tag und kein öffentliche Veröffentlichung vor Abschluss aller Gates.

## Vier-Perspektiven-Gremium

### 1. Integrationstechnik

- Eindeutige Protokoll-/Domain-/UI-Trennung bleibt erhalten.
- Wochenpunkt-Resize läuft über `TryMovePoint`/`TryResizePoint` und wird vor jeder Collection-Mutation gegen `DayProfile.Validate` geprüft.
- `00:00` bleibt der feste Tagesabschluss; schnelle ±5-Schritte dürfen nicht über Mitternacht laufen.
- 640/640 Lösungstests waren lokal grün; 167/167 UI-Tests im vollständigen Lauf enthalten.
- Windows- und Linux-CI sowie Publish-Pfade sind in der Release-Workflowmatrix vorhanden.
- **Freigabe:** bedingt durch grünes CI-/Format-/Selfcheck-Gate.

### 2. Live-/Hardware-Reife

- Live-Readback 2027-01-01:
  - Cube-TCP erreichbar.
  - 11-Feld-`H:` mit Firmware `0113`, Duty Cycle `07`, freie Slots `32`.
  - Initiales und explizites `l:` liefern nutzbare `L:`-Antworten.
  - `M:` vollständig, 6 Räume und 9 Geräte wurden aus Live-Metadaten aufgebaut.
  - 7 Heizkörperthermostate und 2 Wandthermostate sichtbar.
- Reversible Sollwertprobe:
  - Ausgang `20,5 °C`.
  - Ziel `21,0 °C` gesendet.
  - Nach 6 Sekunden per neuem Cube-Readback `21,0 °C` bestätigt.
  - Ausgang `20,5 °C` wieder gesendet.
  - Nach 6 Sekunden per neuem Cube-Readback `20,5 °C` bestätigt.
- Keine Reset-, Factory-Reset-, Geräte-Lösch-, Firmware-, Netzwerk- oder Wochenprogramm-Schreibaktion ausgeführt.
- 8–13-Schaltpunkt-Live-Ack bleibt als bekannte Hardwaregrenze offen; der Fix verändert keine zweite-Telegramm-Semantik.
- **Freigabe:** APPROVE für den 1.1.5-UI-/Validierungsfix. Live-Probe des 8–13-Punkt-Profiles bleibt eigenes Folgepaket.

### 3. Security-/API-Reife

- Keine HTTP-/REST-/MCP-Fläche in der App; Cube-TCP/UDP bleibt der einzige externe Gerätekanal.
- Keine Credentials oder Produkt-Cloudverbindung.
- Firmware- und Factory-Reset-Pfade bleiben sicherheitskritisch und außerhalb des normalen Releases.
- Schreibaktionen verwenden Confirmation-/Gate-/Audit-Pfade.
- Öffentliche Dokumentation enthält keine Seriennummern, Funkadressen oder privaten Raum-/Gerätenamen.
- **Freigabe:** APPROVE; kein Secret-/Credential-Rotationsbedarf.

### 4. Gesamt-Schaubild

- Nutzen: weniger fehleranfällige Wochenprogramm-Grenzen und vollständige API-/Lessons-Learned-Dokumentation.
- Risiko: bestehende Live-Hardwaregrenze für 8–13-Schaltpunkt-Ack, keine neue Gefahr durch den 1.1.5-Fix.
- Reversibilität: UI-/Validierungsänderung vollständig per Branch/PR rücksetzbar; Live-Sollwertprobe wurde reversibel bestätigt.
- Keine bekannte P0-Funktionalität wird entfernt.
- **Gesamtfreigabe:** APPROVE für Release 1.1.5 nach erfolgreichem CI-/Publish-/SHA-/Attestation-/Post-Readback-Gate.

## Öffentlicher Post-Readback

- **Tag/Release:** `v1.1.5`, veröffentlicht 2027-01-01, kein Draft/Prerelease.
- **Assets:** Linux- und Windows-ZIP sowie `SHA256SUMS.txt` vorhanden.
- **SHA-256:** Linux `55dbb518…e661`, Windows `882c692e…a0065d7`; beide lokal gegen die heruntergeladenen Dateien verifiziert.
- **Live-Post-Readback:** TCP erreichbar, `H:/M:/C:/L:/l:` liefern weiterhin nutzbare Daten; letzter Readback `Duty=0c`, freie Slots `32`.
- **Status:** Die 1.1.5 ist öffentlich veröffentlicht und die Release-Artefakte sind identitäts- und digest-belegt.

## Verbleibende Punkte

- Live-Ack des 7+6-/8–13-Schaltpunkt-Profiles.
- Inclusion/Gerätezuordnung mit realem Pairingfenster.
- Live-Verifikation weiterer abgeleiteter Opcodes.
- Native Desktop-/Cross-Platform-Qualitätsfeinheiten bleiben reguläre Folgeaufgaben.
