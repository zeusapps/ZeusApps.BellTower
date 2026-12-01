# Design

## Context

All alert audio leaves the tray through `AudioQueue` (STA worker thread, one playback at a time) into `WindowsAudioSink.Play`, which plays the tone with `System.Media.SoundPlayer` and then speaks with `SAPI.SpVoice`, both in the tray process. Bell Tower sets no volume today. Configuration lives in `AppConfig` via `ConfigStore`; the sink already receives a fresh `AppConfig` per playback through the queue. Core Audio COM interop already exists for the microphone probe (`WindowsMicrophoneActivitySource`), including `ISimpleAudioVolume` declarations. See proposal.md for motivation and specs/notification-volume/spec.md for behavior.

## Goals / Non-Goals

**Goals:**
- One small interop helper that reads the default render endpoint's master volume and mute and sets the tray process's own session volume.
- Apply once per playback, before the tone starts, on the audio worker thread.

**Non-Goals:**
- Endpoint volume change callbacks or re-applying mid-alert.
- Restoring the previous session volume after playback (the next playback sets it again).
- PCM gain or tone loudness normalization.

## Decisions

1. **Session volume, not PCM scaling.** `ISimpleAudioVolume::SetMasterVolume` on the process's default session (obtained through `IAudioSessionManager::GetSimpleAudioVolume(null, false)` on the default render endpoint) attenuates both SoundPlayer and SAPI output with one call. Scaling WAV samples would not cover SAPI speech and would need a second mechanism (`SpVoice.Volume`). Alternative rejected: changing the endpoint volume, which affects every application and conflicts with call protection.

2. **Gain formula.** `session = min(1, gain(target) / gain(master))`, where `gain(x)` is the amplitude the endpoint produces with its slider at `x`. If the endpoint slider scalar and the session volume use the same scale, this reduces to `min(1, target / master)`. If the endpoint slider is audio-tapered, `gain` is derived from the endpoint's dB reading (`GetMasterVolumeLevel`) and its range. Task 1 is a short probe that measures which one holds on this machine (loopback RMS of a test tone at master 100% with session 0.5 vs master 50% with session 1.0). The probe picks the formula; it does not change the spec, the controls or the tasks. If neither matches cleanly, the simple ratio ships and the approximation is documented.

   Outcome (2026-12-01, [probe-002](evidence/probe-002.md) and the maintainer's listening test [manual-001](evidence/manual-001.md)): the endpoint slider is audio-tapered and the session volume is linear amplitude ([Session Volume Controls](https://learn.microsoft.com/en-us/windows/win32/coreaudio/session-volume-controls)), so the simple ratio played alerts too loud. On the maintainer's device the endpoint amplitude is `slider^1.745` within measurement noise from 10% to 95% (-96..0 dB range). Shipped formula: `session = min(1, (target / master)^1.75)`, documented as dB-matched on this Windows curve and approximate on endpoints whose taper differs.

3. **Same session for tone and speech.** Both players run in the tray process and default to the process's default audio session. The probe also confirms SAPI speech lands in that session (its loudness follows the session volume). If SAPI turns out to open a separate session, the fallback is setting `SpVoice.Volume` to the same ratio (×100) as well; no other change.

4. **Policy in Core, interop in Tray.** A pure function `NotificationVolume.SessionLevel(int? target, float master, bool muted)` returns the session volume or null for Off/no-op; it is the single tested policy shared by the sink and `doctor`. The Windows helper only reads and writes values. When Off, the sink does not touch the session at all, so Off is exactly today's behavior.

5. **Config shape.** `AppConfig.NotificationVolume` as `int?` (null = Off, 10..100 step 10). Out-of-range persisted values are treated as Off. CLI `volume` follows the existing `ToggleVoiceCommand` pattern and is added to the tray-invocation command list next to `toggle-voice`.

6. **Diagnostics without IPC.** `doctor` reads the endpoint in its own process and reports master, mute and the computed session level for the next alert. No tray-to-doctor state file. A failed application in the tray writes one `LocalLog` code with the reason and never blocks the alert.

## Risks / Trade-offs

- [Endpoint scale differs per device/driver] → probe decides the formula; residual mismatch documented as approximate in `docs/compatibility.md`.
- [Volume Mixer slider for Bell Tower is overwritten at each alert] → documented in README; Off restores hands-off behavior.
- [Master changes during an alert] → applies from the next alert; documented limitation.
- [Bluetooth absolute volume or exclusive-mode endpoints] → still multiplicative through the master volume reading; not separately tested.

## Migration Plan

None. The setting is absent in existing configurations, which means Off. Older versions ignore the unknown field through `AdditionalData`.
