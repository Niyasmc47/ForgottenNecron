# Phase 2.5 · Bell Vault review

**Accepted for development.** Owner scores out of ten were 8 for movement, combat, environment and VFX, 7 for animation, effects audio, music and overall feel, and 5 for characters. Both studies remain available. The final quality upgrade is mandatory.

## What failed in the original

- The stationary wide camera gave nearly as much screen space to a dark border as the fighters. Bright repeated sconces led the eye around the circle. The central dial and most props had the same flat surface response. Both bodies shared the silhouette of a short stack of cylindrical armor.
- The sword repeated one 700 ms cycle. Its graphic arc appeared in the same plane at every strike. A tap late in recovery could disappear. The original leg phase followed elapsed time, with forward motion even during side travel.
- The hit and swing variations rotated independently. The third sound did not consistently describe a third action. The original 16-second bell line had nearly uniform note spacing. The owner rated the sound around 50 percent. This is the listening baseline. No human listening verdict has been received on the replacements.
- The GLCore lightmapper diagnostic and driver stalls remain separate technical concerns. Neither explains the repeated choreography or art direction.

## Compare the two playable directions

Use V at any time. A is initially selected for review. Final selection is pending.

**A · Gilded Weir.** A gate bell overlooks a broken stair and autumn court. Irregular tree crowns, warm lanterns and fallen leaves frame moss-colored ashlar. Look for the silhouette of the sword against the light stone. Check whether the near branches cut into the fight when approaching the southwest edge.

**B · Starfall Choir.** An astronomical wheel cradles the bell above a violet chasm. Cold stained glass, pointed arches, distant spires and mineral outcrops take the place of the trees and gate. Judge the blue highlights against the Vanguard mantle and ice-colored return stroke. Do the windows distract from the enemy?

The two rooms share collision, rules, UI, the central inlay and the same redesigned fighters. Blender builds tapered armor sections, scalloped shoulder plates, a swept crest, a kite shield, antlered funerary mask, oversize poleaxe and a bell-shaped cuirass. Append the Bell Vault scene library from ArtSource/Vault.blend. The second backdrop is offset for editing. Unity binds and animates the two-bone mantles. Plate, helmet, shoulder, shield and foot poses remain procedural with rigid attachments. There is no fully skinned humanoid or authored foot IK. Shadowing and light shafts are stylized shader approximations. Assess limb intersections, attack weight and foot slide explicitly.

## Combat trial

Use J to face the target, left mouse to direct a swing or Q to toggle proximity attacks. Move to wake the enemy. Try three taps, then hold. A late press can be queued for 170 ms. A link remains available for 420 ms after recovery. Windup locks a direction. Dash or ward cancels the pending hit and breaks the chain. The heavy cut briefly staggers a free Husk, but a committed enemy warning still resolves. A late E returns 18 damage on the circle. Evade the straight Toll instead.

| Strike | Lead to contact | Cycle | Damage | Presentation |
|---|---:|---:|---:|---|
| Crosscut | 92 ms | 425 ms | 17 | Right-to-left, turquoise crescent |
| Return | 123 ms | 490 ms | 21 | Reverse rising sweep, pale blue trail |
| Break | 244 ms | 810 ms | 34 | Raised arm and forward weight shift, vertical gold trail |

The Husk has 150 HP. Contact checks the current reach and locked arc. A miss gets only the swing. Strike-specific impacts, the low enemy vocal, fragments, hit-stop and recoil follow actual outcomes. The finisher has a narrower arc. Reversals use separate acceleration, braking and turn rates. The camera follows a weighted midpoint with damping. At 16:9 the orthographic size changed from 8.7 to 6.83. Help recedes when the duel starts.

## Sound review

Use the same device and master gain for both captures. Listen first with the picture hidden, then watch for contact timing. Rate impact weight, harshness, timing and fatigue separately. Try repeated misses, three landed cuts, a successful guard and Toll. P pauses the duel. Up/Down select a bus, Left/Right change it and M toggles mute. Listen through two 32-second score cycles and check whether the low strings and bell answer become distracting. Listen again with music and ambience each muted in turn.

All 20 WAVs come from Tools/Foundry/sound.py. They use filtered noise, pitched transients, resonant partials and short reflections. The four eight-beat phrases alternate low fifths with a three-note bell answer. The source and Web mix require human listening. Peak tests detect gross level problems only.

## Verification

Run the Phase 2 instructions in [Phase2.md](Phase2.md) with output Builds/StudyWeb and serve with `python3 Tools/QA/serve.py --studies`. Build results and review media stay under ignored Builds. Keep the baseline Builds/VaultRelease separate. Use V between performance passes and keep recording off during timing capture.

### Local review media

Open Builds/Review/index.html directly for the unedited Web player stills, staged Unity model views, H.264 clips and audio-only player. Old.mp4 uses the original release. A.mp4 and B.mp4 use the studies build. Comparison.mp4 concatenates those recordings in order. The first two sequences use the same inputs, followed by an extra close-range attempt in each new study. Camera staging for the character stills was transient in Editor Play Mode. No capture script ships in the player.

### Observations

- Reopened 28 Blender meshes. Checked all 112 project GUIDs for duplicates and orphaned files. The 20 PCM sources peaked between −11.47 and −1.92 dBFS. No external samples used.
- 18/18 EditMode and 1/1 PlayMode tests passed, including input expiry, queue consumption, distinct contact times, stagger, room switching and matching trail stage. The actual court clip includes a complete 111 → 94 → 73 → 39 HP sequence, a victory and a defeat.
- Web release build 5d0132dc93e6 succeeded in 185.75 seconds with 12,201,571 bytes reported, zero build errors and zero build warnings. Both studies are included in that size. Only the selected backdrop is active. The court has 39,880 backdrop triangles and the choir has 31,382, before characters and overlays. The baseline had 25,732. These are authored triangle counts, not measured draws.
- The original GLCore LightmapIndirectIntegration / MainRayGenShader buffer-count error reappeared after restoring Linux. The Editor reported OpenGL 4.5, 16 compute inputs and zero scene lightmaps. The package kernel and includes remain unmodified. There was no shader failure in the player. The existing unused terrain and deferred path stripping messages remain in the Editor log.

### Browser measurements

Desktop Chrome on the RTX 2050 through ANGLE, 1280 × 720. Each study ran 14 scripted duels without video recording. The sample is the time between animation callbacks that submitted WebGL draws. These intervals measure browser pacing. They cannot establish GPU time or displayed frame rate.

| Study | Seconds | Intervals | Mean Hz | Median ms | p95 ms | p99 ms | Max ms | Over 50 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Gilded Weir | 63.163 | 8,442 | 133.65 | 7.0 | 13.9 | 16.7 | 47.1 | 0 |
| Starfall Choir | 63.155 | 5,114 | 80.98 | 16.6 | 18.0 | 18.1 | 34.7 | 0 |

The three earlier Phase 2 runs ranged from 78.84 to 112.45 Hz with p95 between 17.7 and 17.9 ms and two intervals above 50 ms. One pass per study cannot isolate the effect of the art changes. Neither Chrome run reported page errors or browser warnings. Local timing records are in Builds/Review/Court.json and Choir.json.

ComboSlow.mp4 crops the Gilded Weir recording from 8.48 to 10.63 seconds and plays at half speed. Use the full-speed recording for sound and impact timing.
