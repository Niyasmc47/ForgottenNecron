# Audio • Bell Vault

> See [Phase 4](Explore.md) for current runtime rules and [Handover](Handover.md) for controls. See [Phase 2.5](Study.md) for the approved development baseline. The original design and technical notes below are historical.

The chime motive is built around D and A. A slightly inharmonic strike answers the sword's short filtered-noise pass. An ascending low call announces a slam. A brighter paired chime announces a lane. The cast-metal counter rings above the impact. Victory ascends, defeat settles below the room drone.

Tools/Foundry/sound.py bakes 18 original mono PCM clips from oscillators, deterministic noise and envelopes. Swing and hit each cycle three variations. Vigil is a 16-second original motif. Crypt is a 12-second filtered ambience. Both loops use 22.05 kHz sources. Other cues use 44.1 kHz. The browser may resample them.

VaultMix controls Master, Music, Crypt and Effects through per-source gain. Six rotating one-shot voices limit simultaneous impacts. Music and the room each have a looping source. This allows the same four controls across browser and native playback. There is no UI bus or DSP mastering pass yet. Audio begins on the first combat input after the entry gesture. M toggles mute. Pause with P, choose a gain with Up/Down and change it with Left/Right. The room continues under pause. Settings last for this session.

## Listener checklist

1. Use headphones first at low volume. Enter, move and leave the room playing for 40 seconds. Listen for seams in both loops. Is the bell tune too insistent?
2. Set music to zero, then restore it. Repeat for ambience and effects. Verify mute and resume. Compare on laptop speakers.
3. Hold J, guard a late circle and move sideways on the lane. Can you anticipate each attack by sound alone? Can you distinguish a miss from a hit and a successful counter?
4. Retry ten times. Compare overlapping hits and endings for harshness, repetition and masking. Note timestamps, device and preferred gain changes. Aim for at least 1 dB of true peak headroom in the combined output. Source peaks alone cannot establish this.

Human listening approval remains pending. Do not infer mix quality from automated playback.
