# Probe 002: master slider to dB curve (default render endpoint)

- Date: 2026-12-01 09:43
- Method: silent sweep, `SetMasterVolumeLevelScalar` 0..1 in 0.05 steps, `GetMasterVolumeLevel` read at each; no audio played; master restored to 11%.
- Endpoint range: -96 .. 0 dB, step 0,125

| Slider | dB | Amplitude (10^(dB/20)) |
| --- | --- | --- |
| 0% | -96 | 0 |
| 5% | -45.02 | 0.0056 |
| 10% | -34.75 | 0.0183 |
| 15% | -28.68 | 0.0368 |
| 20% | -24.35 | 0.0606 |
| 25% | -20.99 | 0.0892 |
| 30% | -18.24 | 0.1225 |
| 35% | -15.91 | 0.1602 |
| 40% | -13.89 | 0.2021 |
| 45% | -12.1 | 0.2482 |
| 50% | -10.51 | 0.2982 |
| 55% | -9.06 | 0.3522 |
| 60% | -7.75 | 0.4099 |
| 65% | -6.53 | 0.4713 |
| 70% | -5.41 | 0.5364 |
| 75% | -4.36 | 0.6051 |
| 80% | -3.38 | 0.6773 |
| 85% | -2.47 | 0.7529 |
| 90% | -1.6 | 0.8319 |
| 95% | -0.78 | 0.9143 |
| 100% | 0 | 1 |
