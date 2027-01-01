# Release Gate 1.1.5

**Status:** 2027-01-01

## Release status

**RECOMMENDATION: APPROVE after complete CI, publish, checksum and post-readback gates.**

Version 1.1.5 contains a UI/validation fix for weekly-program boundaries and a professional API/Lessons-Learned documentation pass. No tag or public publication occurs before all gates are complete.

## Four-perspective board

### 1. Integration technology

- Domain/protocol/UI separation remains intact.
- Weekly-point resize uses `TryMovePoint`/`TryResizePoint` and validates through `DayProfile.Validate` before collection mutation.
- `00:00` remains the fixed end point; quick ±5 operations cannot wrap across midnight.
- 640/640 solution tests passed locally; 167/167 UI tests are covered in the solution run.
- Windows/Linux CI and publish matrix are present.
- **Decision:** APPROVE, subject to final CI and format gates.

### 2. Live/hardware readiness

- Live readback 2027-01-01:
  - Cube TCP reachable.
  - 11-field `H:` with firmware `0113`, duty cycle `07`, 32 free slots.
  - Initial and explicit `l:` responses returned usable `L:` frames.
  - `M:` complete; 6 rooms and 9 devices assembled from live metadata.
  - 7 heating thermostats and 2 wall thermostats observed.
- Reversible setpoint probe:
  - Initial `20.5 °C`.
  - `21.0 °C` requested.
  - Confirmed at `21.0 °C` through a new Cube readback after 6 seconds.
  - Restored `20.5 °C`.
  - Confirmed at `20.5 °C` through a new Cube readback after 6 seconds.
- No reset, factory reset, deletion, firmware, network or weekly-program write was performed.
- 8–13 switch-point live acknowledgement remains a known hardware follow-up, not a change in the 1.1.5 fix.
- **Decision:** APPROVE for the 1.1.5 UI/validation change. Live 8–13-point profile acceptance remains a separate package.

### 3. Security/API readiness

- No HTTP/REST/MCP surface; Cube TCP/UDP is the only external device channel.
- No credentials or manufacturer cloud connection.
- Firmware and factory-reset paths remain excluded from normal release use.
- Radio writes use confirmation/gate/audit behavior.
- Public documentation contains no serial numbers, RF addresses or private room/device names.
- **Decision:** APPROVE; no credential or secret rotation required.

### 4. Overall assessment

- Benefit: safer weekly-program boundaries and complete API/Lessons-Learned documentation.
- Risk: existing 8–13 switch-point acceptance gap, not introduced by 1.1.5.
- Reversibility: UI/validation changes are branch/PR reversible; live setpoint change was reversed and read back.
- No known P0 functionality is removed.
- **Overall decision:** APPROVE for release 1.1.5 after CI, publish, SHA/attestation and post-readback gates.

## Public post-readback

- **Tag/release:** `v1.1.5`, published 2027-01-01, not draft/prerelease.
- **Assets:** Linux and Windows ZIP plus `SHA256SUMS.txt` present.
- **SHA-256:** Linux `55dbb518…e661`, Windows `882c692e…a0065d7`; both verified locally against downloaded files.
- **Live post-readback:** TCP reachable; `H:/M:/C:/L:/l:` continue to return usable data; latest readback `Duty=0c`, 32 free slots.
- **Status:** 1.1.5 is published and the release artifacts are identity- and digest-evidenced.

## Remaining items

- Live 7+6/8–13 switch-point acknowledgement.
- Inclusion and device assignment with a real pairing window.
- Live verification of additional inferred opcodes.
- Native desktop/cross-platform quality follow-ups.
