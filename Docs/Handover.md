# ForgottenNecron • Phase 4

See [Phase 5](Depth.md) for current changes and verification.

## Start here

Open Assets/Necron/Scenes/BellVault.unity in Unity and press Play. To play a local Web build, run `python3 Tools/QA/serve.py --explore` in the project root and open http://127.0.0.1:18474/. This uses the same origin as Phase 3. Use one tab and the same browser profile to keep progression. A closed run loses its temporary powers and unsettled kills. Keep an independent copy of any important browser profile before clearing browser storage.

The original SampleScene stays in the project build list. Use an explicit BellVault scene override and Builds/ExploreWeb in the [build procedure](Phase2.md). To regenerate art, follow [the provenance guide](Provenance.md). No new art package or third-party audio is required.

## Controls and route

| Input | Action |
|---|---|
| Numbers 1–9, arrows and Enter, or mouse | Menu actions |
| WASD or arrows | Move and explore |
| J or left mouse | Attack nearest enemy or aim at pointer |
| F | Use the class skill |
| Space or left Shift | Dash during combat |
| E or right mouse | Guard a slam late or block a bolt |
| Q | Toggle automatic attacks in range |
| P or Escape | Pause and settings |
| M | Mute in combat |

Choose a class, inspect Inventory, then start a Dungeon Run. Fight in the current hall. Pick a power and walk east across the bridge. Center yourself in the gold-edged passage. Explore north and south where the map shows branches. The white dot tracks you. The map marks cleared halls in green, treasure with T, a challenge with ! and the boss with B. The secret is unmarked until discovered. Walk up to a chest to collect it. You can return through previous rooms without retriggering their fights.

The Hour Regent locks a red circle on your position. Move off it. Dodge sideways across a lane and watch for the two angled bolts in phase two. Guard close slams. Walk east past the boss to return to Base. A win unlocks Night Vault with alternate enemy waves and higher rewards. A single shared layout underlies both variants.

## Classes and weapons

| Class | Mechanics | Weapons |
|---|---|---|
| Knight | Timed counters heal. Bastion stuns. | Dawn oath three-hit sword, Vesper bell heavy cleave, Ash twins leeching daggers, Sun edge greatsword wave |
| Ranger | Precision bonus and piercing Volley | Willow rewards distance, Rime jack pierces and slows, North wind fires paired arrows |
| Mage | White sun freezes groups | Cinder reed fire splash, Spark wand chains, Starfall fires a three-way burst |
| Assassin | Dash grants a critical window. Ambush closes distance. | Thorn pair fast cuts, Half moon circular axe, Adder poison fan |
| Necromancer | Kills charge a mobile soul hunter | Bone key shadow bolts, Last page trades life for spirit deployment |
| Engineer | Hits reduce turret cooldown | Rivet gun rapid shots, Kiln explosive mortar, Arc loom piercing chains |

All weapons are class-bound. Inventory cycles through three pages including locked previews. Earn armor and accessories through play. Equipping a piece replaces the current item in its slot. Skill paths, purchases, respecs, loot odds and power recipes are in [Explore](Explore.md). The older [Phase 3 report](Run.md) describes the source save format and retired menu flow.

## Development priorities

Phase 5 should introduce route generation with tests for reachability, new biome kits, more varied obstacles and enemy navigation, and distinct endgame encounter mechanics. Review class balance and the economy before expanding the reward tables. Phase 6 covers accessibility, UI refinement and any separately approved competitive features. Phase 7 remains mandatory for original character rigs and wearables, animation contact and foot placement, architectural variety, combat effects, audio review and profiling on all release platforms. Plan final balance, regression testing and release preparation there as well. The two Phase 2.5 art studies remain available in the project. Final visual direction is undecided.

Keep local builds, captures, profiles and automation details out of Git. Preserve the empty cloud identifiers and keep servers on localhost.

## Content checklist

The five main halls are Pilgrim’s Gate, Split Orchard, Prism Walk, Oath Bridge and Crown of Hours. Five eastward passages include the exit. Three side paths lead to treasure, a challenge and a secret. Night Vault substitutes Watchtower, Guard Hall and Midnight Crown. The seven enemy types are Husk, Hound, Seer, Sentinel, Sniper, Warden and the Hour Regent.

| Slot | First item | Alternative |
|---|---|---|
| Helmet | Brass guard adds defense | Hawk lens adds critical chance |
| Chest | Hearth mail adds life | Frost plate adds defense and slows attackers |
| Boots | Road shoes add speed | Mist step shortens dash cooldown |
| Accessory | Sun charm adds skill power | Night debt trades 20 HP for healing on critical hits |

A piece at +0 applies its base effect. Each upgrade costs 20 coins and one ore multiplied by the next rank. Each class keeps its own equipped set. Ownership and item ranks are shared.

| Class | First specialization | Second specialization |
|---|---|---|
| Knight | Better counter healing and room stun | Armor and Bastion healing |
| Ranger | Longer-range damage bonus and nine arrows | Speed and a dash reset |
| Mage | Wider splash and mass freeze | Health and burning nova |
| Assassin | Healing dash and longer leap | Longer critical window and Ambush healing |
| Necromancer | Stronger hunter and group damage | Healing kills and a stationary summon |
| Engineer | Faster turret with twin bolts | Healing hits and a mobile drone |

There are twelve run powers. Edge, Tempo, Echo and Well improve damage, attack speed, coverage and skill recovery respectively. The other eight form the four pairs in [Explore](Explore.md). Permanent progression and these temporary benefits are separate. A class can invest three points at a time. Later points have no additional sink yet.

## Progression and limits

Class level caps at 30, regular weapon rank at +8 and skill rank at +5. The XP threshold for level L is 25 × L × (L − 1). Each weapon or skill upgrade costs 24 + 18 × current rank in coins and 1 + current rank in ore. Weapon mastery improves damage every ten kills through 50 kills. A class earns extra life from combined mastery. Six rarities run from Common through Uncommon, Rare, Epic and Legendary to Mythic. Tables for drops, costs, curves, recipes and gear are in the C# catalog and rules files. Changes require a rebuild. There are no randomized stat rolls on duplicate items.

The current encounters support up to two enemies at once. Pursuit uses direct steering with local collision checks. Low posts obstruct movement but allow shots over the top. The Engineer has a turret and an optional mobile drone evolution. There is no separate trap-placement system. Wearables change stats and inventory displays. Several weapon families share models and audio cues. See [the verification report](Explore.md) for migration, profiling, Editor limitations and the Web test scope.
