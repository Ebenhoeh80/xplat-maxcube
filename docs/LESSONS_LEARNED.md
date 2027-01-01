# Lessons Learned — MAX! Cube Local App

**Stand:** 2027-01-01 · `lokal getestet` / `live verifiziert` getrennt von `INFERENZ`

Dieses Dokument sammelt technische Erkenntnisse, die Datenverlust, Scheinerfolg, unsichere Schreibaktionen oder irreführende Dokumentation verhindern sollen. Ergänzend gelten `API.md`, `ARCHITECTURE.md`, `RUNBOOK.md` und `HARDWARE-VERIFY.md`.

## Evidenzkonvention

- `lokal getestet`: Unit-, UI-, Integrations- oder Loopback-Test.
- `live verifiziert`: tatsächliche Hardwareprüfung.
- `INFERENZ`: aus Quell- oder Protokollstruktur abgeleitet.
- `UNBEKANNT`: nicht nachgewiesen und nicht als Tatsache darzustellen.

## 1. Ein TCP-Client ist eine harte Produktgrenze

Der Cube erlaubt nur einen TCP-Client. Original-App, C#-App und Home Assistant dürfen keine gleichzeitigen Sitzungen halten. `CubeGateway` besitzt deshalb genau einen Transport, eine Queue und einen Sitzungsworker; `OperationGate` serialisiert App-/Gateway-Aktionen. Keine Dauerverbindung zur Latenzoptimierung einführen. **Lokal getestet**.

## 2. UDP-Discovery hängt am lokalen Port

Die Antwortadresse folgt dem lokalen UDP-Senderport. Der Discovery-Transport bindet deshalb `23272`; ein Discovery läuft nur auf Benutzeraktion, nie beim Start. Antwortsignatur, Bootloaderantwort und Response-IP werden geprüft. **Live verifiziert** für die Hardware und **lokal getestet** für Fehlerfälle.

## 3. Leeres M oder L ist kein leerer Erfolg

Bare `M:` bedeutet in der Implementierung fehlende Metadaten, kein gültiges Layout. Leeres oder semantisch ungültiges `L:` darf keine Geräte oder einen vollständigen Zustand erfinden. Cache-Restore ist nur serialgebunden und bei fehlendem live M erlaubt. **Lokal getestet**; leerer Live-`L:`-Readback wiederholt **live verifiziert**.

## 4. Cache ist Recovery-Hilfe, nicht Live-Quelle

SQLite bleibt Cache, Einstellungen und Audit. Live-Daten ersetzen den Cache. Nach Cache-only-Restore bleibt `_sessionMetadata` leer, damit normale Strukturwrites nicht auf einem reinen Cachelayout basieren. Serialmismatch, Duplikate, Room-/Device-Limits und Cachefehler werden vor der Mutation geprüft. **Lokal getestet**; historischer Live-Restore belegt.

## 5. Gesendetes Radiogramm ist keine Geräteannahme

`S:` beschreibt Sendestatus/Discard, nicht sicher die Übernahme am Thermostat. Erfolg bedeutet daher nicht Geräteack. Live-Readback wird nur als Zustandsaktualisierung behandelt. **Livebelege** existieren für 0x40/0x11; vollständige S-Semantik bleibt **UNBEKANNT**.

## 6. Wochenprofile mit 8–13 Punkten brauchen Hardwarebeleg

Lokales Encoding, Raster und zweite Telegrammstruktur reichen nicht als Annahmebeweis. Das 7+6-Format bleibt live offen, solange kein vollständiger Capture-/Readback-Nachweis existiert. 13 Punkte/Tag, 5-Minuten-Raster, festes 00:00 und Duplikatschutz sind **lokal getestet**.

## 7. 00:00 bedeutet 24:00 nur am Tagesende

Domain und UI halten den Tagesabschluss fest. Ein anderer Punkt darf nicht auf 00:00 gezogen werden; Quick ±5 darf nicht über Mitternacht laufen. **Lokal getestet**, konsistent mit Java-/Wire-Vergleich.

## 8. Cancellation darf den Cube-Worker nicht früh freigeben

Eine Cancellation darf nicht einen Async-Lock oder Semaphore freigeben, solange Executor-I/O noch läuft. App-/Gateway-Gate und Worker-Warteschlange werden deshalb getrennt verwaltet. Cancellation-, Shutdown- und Concurrency-Tests sichern die Serialisierung. **Lokal getestet**.

## 9. Shutdown-Cleanup ist Produktverhalten

Fenster- und Tray-Schluss dürfen `q:` und Ressourcen-Cleanup nicht überspringen. Transport, Monitor, Lock und Log werden zeitbegrenzt aufgeräumt. Historisch unvollständiges Cleanup ist dokumentiert. **Lokal getestet**.

## 10. Firmware, Reset und Gerätestärke sind destruktive Grenzen

Firmware schreiben, Werksreset und Gerätelöschen dürfen nicht als normale Radiooperationen behandelt werden. APIs benötigen Bestätigung; öffentliche Texte enthalten keine Full-Payloads oder privaten Identifikatoren. Keine destruktive Aktion ist in diesem Auftrag ausgeführt worden.

## 11. Testzahlen driften nur bei manueller Pflege

Prosa-Testzahlen werden gegen tatsächliche CI-/Testläufe geprüft. Die EN-/DE-Feature- und Entwicklungsdokumente werden gemeinsam aktualisiert. Version-, Language- und Count-Konsistenz müssen automatisiert prüfbar sein. **Lokal getestet**.

## 12. Private Daten und Supportdaten trennen

Seriennummern, Funkadressen, private Raum-/Gerätenamen und IP-Adressen bleiben außerhalb öffentlicher Issues/PRs/Logs. Diagnostics und Report-Export müssen Standardwerte schwärzen oder nur lokal ausgeben. **Lokal getesteter Redaction-Pfad**.

## 13. Readback enthält Zeitpunkt und Istzustand

Ein sofortiger Readback ist keine Hardwarequittung. Der Cube kann den alten Sollwert noch einige Sekunden zeigen. Readback-Doku muss technisch als Zustandsrefresh und nicht als Funksicherheitsnachweis dargestellt werden. Historisch **live verifiziert**.

## 14. Der aktuelle Cube-Zustand blockiert weitere Live-Writes

Der aktuelle Cube liefert H: und C:/M:-Frames, aber kein nutzbares `L:` nach Neustart und Batterieaktion. Deshalb sind keine Sollwert-, Wochenprogramm-, Wake-up- oder Strukturwrites freigegeben. **Live verifiziert** am 2027-01-01, wiederholt mit leerem initialem und explizitem `l:`-L-Refresh.

## Offene Entscheidungen

- Permanente `S:`-/8..13-Punkt-Semantik.
- Inclusion/Gerätezuordnung mit realem Pairingfenster.
- Live-Ack des zweiten Wochenprofil-Telegramms.
- Recovery nach Batterie-/Linkverlust.
- UDP-Netzwerk-Readback und Live-Sicherheit.
