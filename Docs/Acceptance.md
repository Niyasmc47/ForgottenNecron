# Initial foundation log • 2026-12-19

This is the initial baseline. See [Phase 2 QA](Phase2.md) for the newer controls, release build and test results.

## Initial observations

Unity 6000.7.1f1, URP 17.7.0, CLI 1.4.0, Pipeline 1.2.0. The clean Phase 0 scene was a baseline only. Before this work the editor had subsequently logged a GLCore LightmapIndirectIntegration buffer limit error at MainRayGenShader. It recurred after the Linux switch. There is one outstanding Console error. No lightmaps are used here. Investigate separately before baking. The first scene assembly also exposed illegal MaterialPropertyBlock construction in a MonoBehaviour field initializer. Moved allocation to first use and verified the regenerated scene.

| Check | Recorded result |
|---|---|
| EditMode | 8 passed. Idle, distance and cooldown, rim, wrong direction, vulnerability and defense, victory at 30/60/120 simulation steps per second. |
| PlayMode | 1 passed. Load the real scene, check camera, cues, shader, telegraph and decreasing HUD. |
| Camera | Inspected 51° and 43° Editor views. Selected 46° provisionally and inspected it in the Web player. |
| Development Web | build_9cb5f9607736 succeeded, 52.559 s, 95,719,501 bytes reported, zero build warnings or errors. Phase 0 reported 94,849,344 bytes. Neither is a release transfer measurement. |
| Chromium localhost, 960 × 600 canvas | 0 errors, 11 warnings. Four ReadPixels stalls, six audio autoplay warnings before interaction and one light-cookie format fallback. AudioContext resumed. |
| Browser inputs | Hold J to defeat with foe at 24 HP. Retry, enable Q, tap J and dodge backward during first windup to win with 50 HP. Separate pointer test reduced enemy HP to 72. Escape paused. |
| Browser scheduling | 120 requestAnimationFrame intervals during mouse combat, median 16.7 ms, p95 33.4 ms, mean 22.08 ms. This measures callback spacing, not GPU work or presented game frames. Stable 60 FPS unproven. |
| Audio | Eight mono PCM files present with sample peaks from −10.26 to −7.58 dBFS. Combined output and listening pending. |
| Repository | 72 unique asset GUIDs, no missing or orphan metadata. Packages, ProjectSettings and original assets compared to pre-work copies. |

Local evidence lives in ignored Builds/Evidence. Entry, telegraph, impact (danger), defeat, result and pause PNGs are real canvas captures. BuildStatus.json is the local Pipeline summary. The active target was restored to StandaloneLinux64, auto tick disabled, Web server stopped and BellVault left open. The original build list still selects SampleScene.

## Reproduce from the project root

Use an open idle editor with saved scenes. Run the tests, wait for each switch to finish successfully and confirm the active target before building. The commands below assume the original target was Linux. Check for Unity settings drift after either switch. Preserve pre-existing edits.

```sh
vault_unity() { unity command --project-path "$PWD" "$@"; }
vault_unity test run --mode editor --filter Necron
vault_unity test run --mode playmode --filter Necron --async-tests true --wait
vault_unity build.target switch --target WebGL --confirm true
vault_unity build.target switch_status
vault_unity build run --target WebGL --output-path Builds/BellVault --options '["Development","DetailedBuildReport"]' --scenes '["Assets/Necron/Scenes/BellVault.unity"]' --confirm true --wait
vault_unity build.target switch --target StandaloneLinux64 --confirm true
vault_unity build.target switch_status
vault_unity console get --level error
python3 -m http.server 18474 --bind 127.0.0.1 --directory Builds/BellVault
```

Open http://127.0.0.1:18474/ in Chromium and use the controls in Handover. For the timing sample, record 121 consecutive animation callback timestamps after initiating an attack. Sort the 120 differences and report median, mean and nearest-rank p95. Repeat on hardware with the browser renderer recorded before drawing performance conclusions.

## Gates still required

- For each change, pass the full project tests, check Console and browser errors against the known baseline, confirm no settings drift and smoke-test first load, restart, pause, resume and loss of focus. Resolve or formally disposition outstanding engine errors before release.
- Before expanding combat, observe five new players. At least four should identify the smash boundary and evade without coaching by attempt three. Check every edge, readable tells without sound, correct action facing, dash cooldown and grounded feet at slow speed. Require human art, feel and audio review.
- For the slice, test 1,000 seeds per biome for reachability, safe spawns and valid reward routes. Verify every reward transaction once across restart, migration, corrupt and interrupted saves. Test two full runs without duplicated or lost grants.
- Profile three warmed 60-second runs at 1280 × 720 on the target laptop, representative maximum encounter, browser release build. Target median 60 FPS, p95 frame interval ≤18 ms and p99 ≤33.4 ms. Inspect CPU, GPU, frame allocations, draws, overdraw, voice count and memory growth over ten retries. No repeated combat allocations from game scripts. Record cold transfer and time to control on a documented connection. Set content budgets from these measurements.
- Before release, check desktop browser compatibility, native builds, keyboard and controller navigation, readable small windows, mute and reduced motion, recoverable saves, licensing, identifiers and release name.

## Workflow references consulted

Unity CLI build-run-test.md and playmode-verification-loop.md. Pipeline connectivity.md, commands/build-and-compilation.md, scripts.md, scenes.md, assets-and-files.md, editor-lifecycle-and-observability.md, capture.md and runtime.md. Craft references included art-direction.md, scene-lighting.md, camera-rigs.md, character-motion.md, playable-loop.md, game-feel.md, vfx.md, game-audio.md and visual-scorecard.md. Unity documentation consulted for [URP volumes](https://docs.unity3d.com/6000.7/Documentation/Manual/urp/Volumes.html), [bloom](https://docs.unity3d.com/6000.7/Documentation/Manual/urp/post-processing-bloom.html), [orthographic size](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Camera-orthographicSize.html) and [one-shot playback](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/AudioSource.PlayOneShot.html). This first combat scene uses a direct orthographic rig and simple shaders. No Cinemachine, cloud, telemetry or post-processing dependency was added.
