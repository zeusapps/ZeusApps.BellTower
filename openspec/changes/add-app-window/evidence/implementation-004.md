# Implementation 004 (DEV-FIX2)

Baseline 0e5fa81. Nothing committed, no live checks.

- **ANALYSIS-002 residual.** `NativeNameControl.UseBellTowerName` now branches on `NativeNameCapability.For(session.Provider).Supported` (Codex: enable through `SetEnabled`; otherwise release the native title only). The unknown-provider `ArgumentException` guard is removed, as in `SetEnabled`.
- **ANALYSIS-021.** In `UpdateDiscovery.CheckAsync` the non-forced "disabled" and "attempted within a day" returns now come before the cached `RetryAfter` return, so automatic checks that are off or not due no longer report the cached retry. A forced check still reports "GitHub requested a later retry.".

Checks: build clean; full suite 1900/1900 on the final run (one earlier run had two unrelated flakes, `ConsoleTitleProcessTests` and `CodexSharedRuntimeServiceTests`, that passed on rerun); format verify passed; identity `diff=25cc28dadda1 untracked=35/0682d3a6d5de`.
