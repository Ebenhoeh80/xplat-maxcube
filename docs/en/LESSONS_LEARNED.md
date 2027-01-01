# Lessons Learned — MAX! Cube Local App

**Status:** 2027-01-01 · `LOKAL TESTED` / `LIVE VERIFIED` separated from `INFERENCE`

This document captures engineering lessons that prevented or could prevent data loss, false success, unsafe writes or misleading documentation. It complements `API.md`, `ARCHITECTURE.md`, `RUNBOOK.md` and `HARDWARE-VERIFY.md`.

## Evidence convention

- `LOCALLY TESTED`: reproduced in unit/UI/integration tests or a loopback/fake Cube.
- `LIVE VERIFIED`: reproduced against physical Cube hardware.
- `INFERENCE`: derived from source structure or protocol patterns without hardware proof.
- `UNKNOWN`: not established and must not be presented as fact.

## 1. One TCP client is a hard product constraint

**Lesson:** The Cube accepts only one TCP client. The app, original software and Home Assistant must not hold simultaneous sessions.

**Implementation:** `CubeGateway` owns one transport, one command queue and one session worker. `OperationGate` serializes application operations and cancellation.

**Regression:** transport fault, queue purge, disconnect, and `q:` shutdown tests.

**Rule:** no standing connection is introduced for latency gains; it would block competing local clients.

**Evidence:** `LOCALLY TESTED`; UDP/TCP discovery and single-client behaviour were also checked locally.

## 2. UDP discovery is port-sensitive

**Lesson:** Discovery is not a normal ephemerally sourced UDP exchange. The Cube replies to the sender's local port; binding 23272 is part of the protocol contract.

**Implementation:** `UdpDiscoveryTransport` binds UDP 23272 and sends only on explicit discovery.

**Regression:** bind failure, multicast/broadcast request, response signature and bootloader response handling.

**Evidence:** `LIVE VERIFIED` for the physical Cube in `HARDWARE-VERIFY.md`; never send discovery at application startup.

## 3. Empty M or L is not an empty success

**Lesson:** `M:` and `L:` have different meanings. An empty or semantically invalid frame must not synthesize devices or be represented as a complete layout.

**Implementation:** `StateReceiver` interprets bare `M:` as absent metadata and serializes `L:` as raw payload. `CubeGateway` can restore a separately validated serial-bound cache only when live metadata is absent.

**Regression:** bare M, missing M, malformed M, empty L, C-before-M and cache mismatch tests.

**Evidence:** `LIVE VERIFIED` at read-only level for empty initial and refresh `L:`; cache recovery is `LOCALLY TESTED` and has one live historical restore.

## 4. Cache is a recovery aid, not authoritative live state

**Lesson:** A cache must never replace the Cube as Source of Truth or become the basis for normal structure writes.

**Implementation:** SQLite stores the last layout and settings. Live state replaces it. `_sessionMetadata` remains absent after cache-only layout recovery.

**Regression:** cache unavailable, serial mismatch, duplicate room/device IDs, room overflow and populated target rejection.

**Evidence:** `LOCALLY TESTED`, with historical live M-cache restoration.

## 5. A sent radio telegram is not proof of device acceptance

**Lesson:** `S:` is an observation of radio send/discard status, not a guarantee that a thermostat applied the requested value.

**Implementation:** write methods report success after the command path is not discarded, then audit and optionally schedule read-back. `S:` discard status is treated as failure.

**Regression:** discarded status, timeout, queue fault and stale room-write verification tests.

**Evidence:** physical 0x40 and 0x11 observations exist; complete acceptance semantics remain `UNKNOWN` for many frames.

## 6. 8–13 weekly-profile points need more than local tests

**Lesson:** Encoding a second 7+6/second-telegram profile is not enough. The Cube's acceptance and read-back must be hardware-verified.

**Implementation:** 13 points per day are validated locally; the serializer produces at most the existing wire split. Live writing remains blocked by the no-`L:` recovery rule in the current Cube state.

**Regression:** 13-point boundary, 5-minute grid, fixed 00:00 end, duplicate boundaries and wrap tests.

**Evidence:** `LOCALLY TESTED`; second-telegram acceptance is `UNKNOWN`.

## 7. 00:00 means 24:00 only at the day end

**Lesson:** `TimeOnly.MinValue` is the wire representation for the end of day, not an ordinary midnight switch point.

**Implementation:** domain validation requires the last point to be 00:00 and UI resize methods preserve that fixed end.

**Regression:** move, resize, quick ±5, duplicate and wrap tests.

**Evidence:** `LOCALLY TESTED` and consistent with the Java protocol comparison.

## 8. Cancellation must not release the Cube worker early

**Lesson:** Releasing an async lock or semaphore when a caller cancels but the executor I/O still runs can overlap a second Cube call.

**Implementation:** application and gateway gates are separate; a dedicated command worker and lock lifecycle keep the Cube session exclusive until I/O ends.

**Regression:** cancellation, shutdown and concurrent queue tests.

**Evidence:** `LOCALLY TESTED`; the implementation is based on a discovered earlier overlap bug.

## 9. Shutdown cleanup is a product behavior

**Lesson:** Tray or window shutdown must not bypass `q:` and resource disposal.

**Implementation:** shutdown explicitly stops the monitor/reconnect path, sends a bounded disconnect and disposes the transport, lock and logs.

**Regression:** tray/window shutdown, timeout and reconnect cleanup tests.

**Evidence:** `LOCALLY TESTED`; the historical lost-cleanup behavior is documented in the runbook.

## 10. Firmware, reset and deletion are destructive boundaries

**Lesson:** Firmware and destructive device operations have brick, configuration-loss and radio consequences. They must not be hidden behind generic write APIs.

**Implementation:** firmware writing remains absent. Reboot/factory-reset/device-delete APIs require explicit confirmed application gates and are excluded from normal automation. The public docs never publish full payloads or private identifiers.

**Regression:** confirmation gates and forbidden/disabled write tests.

**Evidence:** design decision; no live destructive operation is performed or recommended.

## 11. Documentation counts drift unless tests set the contract

**Lesson:** Repeatedly changing test totals in prose creates stale, misleading release material.

**Implementation:** public documentation uses the current solution totals and links to machine-verifiable CI and test output. The DE/EN feature and development documents must be updated together.

**Regression:** version-consistency tests and release diff checks.

**Evidence:** `LOCALLY TESTED`; CI must remain the authority for final counts.

## 12. User names and public evidence must be redacted

**Lesson:** Cube serials, RF addresses, private room names and live IP addresses are support data, not public release metadata.

**Implementation:** diagnostics use a redaction option and public docs use placeholders. Logs and support reports remain local unless the user explicitly exports them.

**Regression:** log/diagnostic redaction tests and secret-pattern checks.

**Evidence:** `LOCALLY TESTED`; no public payload publication is permitted.

## 13. A live read-back must include time and state

**Lesson:** One immediate read is not a Cubeside write confirmation. It can report stale state.

**Implementation:** state refresh and scheduled verification are explicitly described as observations, not hardware confirmation. Time-stamped read-backs are required for write acceptance claims.

**Evidence:** `LIVE VERIFIED` setpoint behavior in historical hardware tests; stale read-back is expected, not a test failure.

## 14. The current Cube state blocks further write recovery

**Lesson:** At the time of this document, the Cube has `M:`/`C:` transport frames but no usable `L:` device telemetry after restart and a radiator-thermostat battery replacement.

**Implementation:** no target, profile, wake-up or metadata write is performed solely because TCP and H: are available.

**Evidence:** `LIVE VERIFIED` read-only probe repeated on 2027-01-01. Empty initial and `l:` refresh `L:` responses remain unchanged.

## Open decisions

- Permanent live confirmation semantics for `S:` and 8–13-point weekly profiles.
- Inclusion and device assignment with a real pairing window.
- 7+6 telegram acceptance and read-back.
- Recovery of radio/thermostat state after battery or link loss.
- Live verification of UDP network configuration and reset protection.
