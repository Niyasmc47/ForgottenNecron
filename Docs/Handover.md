# ForgottenNecron • Crown of Hours

Phase 2.5 is the approved development baseline. Gilded Weir remains provisional. Starfall Choir appears in rooms three and five. A final art, animation, audio and accessibility pass remains mandatory.

## Play

Open Assets/Necron/Scenes/BellVault.unity in Unity and press Play. For a local Web release run `python3 Tools/QA/serve.py --run` and visit http://127.0.0.1:18474/ in a desktop browser. The server binds only to loopback. A new browser profile or a different origin has independent storage. Use a single tab.

Choose a calling, inspect the armory and equip a compatible weapon. Descend into Pilgrim's Gate. Defeat all foes and choose a blessing to open the next room. Fight the Regent in the fifth room. Return to the sanctuary and spend the banked rewards. Weapons and abilities have separate upgrades. The armory includes locked previews. Permanent progress is local and survives normal exits. Closing an active run abandons the unsettled room.

| Control | Action |
|---|---|
| Numbers, arrows and Enter, or click | Select menu actions |
| WASD or arrows | Move |
| J or left click | Attack nearest enemy or aim at pointer |
| F | Class skill |
| Q | Toggle automatic attacks in reach, then move to engage |
| E or right click | Ward a slam late or block a bolt |
| Space or left Shift | Dash through danger |
| P or Escape | Pause, adjust audio, reduce FX or retreat |
| M | Mute in combat |
| V | Preview the alternate backdrop |

The gold and blue bars track dash and guard. Move away from Eclipse. Dodge across the pink lane. The second phase adds angled bolts. Keep moving against the seer, whose shots pass over low posts.

## Project map

[Phase 3 rules and validation](Run.md) · [Design](Design.md) · [Architecture](Architecture.md) · [Art](Art.md) · [Audio](Audio.md) · [Provenance](Provenance.md) · [Acceptance](Acceptance.md) · [Phase 2 QA](Phase2.md) · [Phase 2.5 studies](Study.md)

The old Phase 2 implementation was ab8eed6d5e664c3600e2b814598f7eae9d95e616 and its handover was 789ea65ffc14aeb91f44026a738627d5f05a40e8. Keep cloud linkage empty and personal configuration, browser profiles and generated player builds out of Git.

## Next priorities

Phase 4 should balance the three starter builds and economy from human runs, give each weapon dedicated animation and impact sets, then extend class trees, rarities, sockets, infusions and power fusion. Later phases cover procedural routes, difficulty tiers, new biomes and approved competitive features. Phase 7 must revisit the 5/10 character rating, full-body rigs, animation contacts, enemy silhouettes, bespoke architecture, accessibility, sound fatigue, native platforms and sustained frame pacing.
