# Probe 001: gain formula and SAPI session (task 1.1)

## Result

- Decision: the simple ratio `session = min(1, target / master)` ships, documented as approximate (design decision 2 fallback).
- Loopback measurement was not run. It needs the master volume set to 100% and 50% and audible test tones on the maintainer's device, which the developer role must not do (it would change personal audio settings and play physical audio). No harness was built for it (one-run, no-harness-rounds rule).
- SAPI speech following the process session volume: not measured. Both players are in-process winmm/SAPI streams of the same tray process, so they are expected to share the process's default session; unverified. If the maintainer hears speech at a different loudness than the tone, the design fallback applies (also set `SpVoice.Volume`); nothing is added speculatively because applying both would double-attenuate if SAPI follows the session.

## What was checked

- Read-only: the new Core Audio helper (`WindowsVolume.ReadEndpoint`) read the default render endpoint through `bell-tower doctor` with a disposable data directory and level 50%: master 30%, not muted, next session volume 100% (master below target, so the alert follows the master). This proves the endpoint interop; it does not set any volume.
- `SetSessionVolume` was not executed (it is only reached by a real playback).

## Maintainer verification (not performed)

With a dev build and level 50%, Test sound at master 100%, 76% and 35% should sound like the device at 50%, about 50%, and 35% (no change from the master). Compare tone and spoken phrase loudness. Record loudness observations here; if they deviate, the formula would need the endpoint dB-based gain from design decision 2.
