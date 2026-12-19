# Bell Vault • Phase 2 QA

## Test boundary

Unity 6000.7.1f1, URP 17.7.0, Linux Editor, Pipeline 1.2.0. The arena is a single encounter with two alternating attacks. It does not exercise crowds, inventory, persistence or native builds.

- **EditMode** — 14 passed. Covered waiting, normalized movement and stopping, aim, commitment, attack cancellation, dash distance and cooldown, boundary, immunity, guard success and expiry, lane projection and escape, defeat and victory at 30, 60 and 120 simulation steps per second.
- **PlayMode** — 1 integration test passed. Loads the serialized arena, checks warnings, shrinking health, shader support and skin bones, pauses simulation, restarts, activates guard and verifies independent gains and mute.
- **Art** — inspected 1280 × 720 game views. Shifted status panels away from the north bell and corrected ember motion at wrap. Blender reopened the source library with 20 meshes. The cleaned export produced byte-identical triangle data.
- **Audio** — source peaks for 18 WAVs range from −8.64 to −5.35 dBFS. This is not an assessment of combined loudness or timbre. Follow [the listening checklist](Audio.md).

## Diagnostics

The Linux Editor uses OpenGL 4.5 on the RTX 2050 and reports 16 compute buffer inputs. The SRP Core package's PathTracing/BakeLightmap.cs loads LightmapIndirectIntegration.urtshader. Its GLCore MainRayGenShader compile reports a hard buffer-count limit. The shader uses unified ray tracing, path and lightmap includes and two output buffers. This identifies a backend resource-limit failure. The precise expanded binding count and a working alternate bake backend remain unverified. This may affect indirect lightmap baking. Bell Vault uses procedural lighting, no baked textures and no ray tracing. Do not edit package shaders, disable diagnostics or assume a future bake will work.

The Web profile uses Mobile Forward. The terrain, cluster-deferred and stencil-deferred stripping warnings concern paths unused by this scene. Before adopting terrain or deferred lighting, test those variants separately. Mobile's GrayscaleHigh cookie request required R16_UNorm, which the browser rejected. Switched to URP ColorHigh, whose supported candidates include 32-bit color. No additional cookie lights were added.

The player has no script that requests GPU pixels. Compare the browser startup messages before screenshots with those during a capture-free run. Do not attribute a driver stall to a particular render pass without a trace. No browser security switches or muted diagnostics were used.

## Reproduction

Save any changed scene first. Run the commands in the project root. Wait for each target switch to complete successfully. If a CLI wait times out, inspect the existing operation before retrying. Restore the original settings after target-specific serialization.

```sh
vault_unity() { unity command --project-path "$PWD" "$@"; }
vault_unity test run --mode editor --filter Necron
vault_unity test run --mode playmode --filter Necron --async-tests true --wait
vault_unity build.target switch --target WebGL --confirm true
vault_unity build.target switch_status
vault_unity build run --target WebGL --output-path Builds/VaultRelease --options '["DetailedBuildReport"]' --scenes '["Assets/Necron/Scenes/BellVault.unity"]' --confirm true --wait
vault_unity build.target switch --target StandaloneLinux64 --confirm true
vault_unity build.target switch_status
vault_unity console status
python3 Tools/QA/serve.py
```

## Web release evidence

Build c47edea3b0f7 succeeded in 281.071 s. Unity reported 11,152,675 bytes, zero build warnings and zero build errors. This Brotli release differs from the uncompressed development baseline. Do not use the size difference as an estimate of optimization savings. Loopback load from entry click to loader completion took 778 ms once. Network startup and cold-cache behavior remain unmeasured.

Chromium showed the health strip shorten, the turquoise guard, the red radial slam and the locked Toll lane. Holding J and timing E produced a counter with player HP 100 and enemy HP 78. The lane reduced the player to 50 HP before victory. Pause, music decrement and restart worked. No browser errors, cookie warnings or autoplay warnings were observed. Four ReadPixels warnings remained on software Chromium. Local evidence lives under Builds/Phase2Evidence and is intentionally excluded from Git.

## Representative combat workload

Use Playwright with a 1280 × 720 viewport. Start at http://127.0.0.1:18474/ with the server above. Click Enter, wait for the overlay to disappear and allow startup to settle. Keep automatic attacks off. Use the exported function in Tools/QA/duel.cjs three times. No package install is required by the game. Playwright is a QA tool only.

```js
const measure = require('./Tools/QA/duel.cjs');
for (let run=0; run<3; run++) console.log(await measure(page));
```

Each pass repeats a 60+ second real-time sequence of fresh duels. Hold attack, alternate between guard, backward dash and no early defense, then strafe. The window includes restarts, brief end states, UI, animation, music and combat. No screenshot calls during sampling. Count one interval per animation callback with a WebGL draw submission using page-local instrumentation, removed at the end. Percentiles describe intervals between submissions, not GPU completion or guaranteed display rate. Occasional editor and review tasks ran on the same laptop. Use dedicated profiling before attributing bottlenecks.

| Browser renderer | Duels | Seconds | Draw intervals | Hz | Median ms | p95 ms | p99 ms | Max ms |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| Chromium SwiftShader 1 | 13 | 61.58 | 1478 | 24.00 | 33.4 | 50.1 | 50.1 | 83.4 |
| Chromium SwiftShader 2 | 13 | 61.36 | 1676 | 27.31 | 33.3 | 50.0 | 50.1 | 83.3 |
| Chromium SwiftShader 3 | 13 | 61.38 | 1606 | 26.16 | 33.4 | 50.1 | 66.6 | 83.4 |
| Chrome RTX 2050 1 | 14 | 63.16 | 7103 | 112.45 | 7.0 | 17.7 | 18.0 | 51.7 |
| Chrome RTX 2050 2 | 14 | 63.14 | 4978 | 78.84 | 16.6 | 17.9 | 18.2 | 49.2 |
| Chrome RTX 2050 3 | 14 | 63.14 | 6080 | 96.29 | 7.0 | 17.9 | 18.1 | 50.8 |

The sandboxed desktop Chrome run reported ANGLE on the NVIDIA GeForce RTX 2050. Across 42 rounds, the p95 stayed below 18 ms and p99 below 19 ms. Two intervals exceeded 50 ms. This supports the current single-duel frame budget on this laptop. Stable pacing across content, machines and browser modes remains open. SwiftShader was materially slower, so test a selectable lower render scale for software rendering. Do not change combat density or remove tells for that test.

In a separate Chromium reload, a page-local probe wrapped WebGL 1 and 2 readPixels before any player scripts. It observed zero page calls through startup, stationary defeat and screenshot. Chromium still reported four driver readbacks. The hardware Chrome pass logged no such warning. Browser or compositor behavior is a candidate, and driver-level attribution remains unproven. No player-side readback was identified to remove. Mouse aiming landed a 24-damage strike and the paused mix reflected mute. Human review of audio, silhouettes and feel remains pending.

After the release build, Linux standalone was restored and generated settings changes reverted. The Editor confirmed empty cloud linkage, no dirty scene, auto tick off and one outstanding GLCore lightmapper error. Public commit review excludes private automation, generated outputs and caches. See [handover](Handover.md) for the checkpoint.
