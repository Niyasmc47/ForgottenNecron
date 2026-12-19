# Phase 4 • The Bell Vault

A · Starting from db6f4f2. Depths owns the walkable plan. Masonry builds static meshes in hall and corridor chunks. The simulation uses shared world coordinates and tests the hero footprint on the same plan. Each draft opens a gate in place. Move east with D to cross the bridge, retreat through cleared rooms, or reach the exit beyond the boss. Combat locks to the current hall. Projectiles stop at its boundary and disband with the encounter. The camera follows the player and looks toward nearby threats. The Vault shader cuts foreground geometry near characters. Original procedural geometry uses existing project shaders and Blender attachments.

A · e47dd2b • 34 edit and two play tests passed including three complete walks to the exit.

B · The map shows cleared rooms in green, new paths in gold, and a white position marker. T marks treasure north of the first hall, ! marks a challenge south of the second and B marks the revealed boss. A narrow passage leads north from the third room. Its marker appears only on discovery. Reach the chest to collect it. Clearing the optional fight or taking treasure pays once per run. Knight, Mage, Base and Powers are display names. Legacy role values remain in their original order.

B · 60c5ea1 • 35 edit, two play tests. Side passages and retained room state exercised.

C · Six roles use distinct stats and skills. Knight counters heal. Ranger gains precision and fires a fan. Mage freezes groups. Assassin dashes for critical hits and leaps up to six metres. Necromancer kills charge a mobile soul hunter. Engineer hits accelerate a stationary turret's cooldown. Companions expire with their encounter. Their models reuse original hood and beacon meshes. The first migration extends the three original role records and six weapon records in place. Existing role and item IDs stay unchanged. 38 edit and two play tests passed including complete simulated and integrated routes for all six roles.

C · bde8a4f. D extends the catalog to 18 IDs. Weapon details and behaviors are in Arsenal and Skirmish. The inventory cycles through three pages. The four armor slots are class-specific. Each item has a shared permanent rank. Equip the same piece again to remove it. Only one item per slot contributes to attributes. Head, chest, feet and accessory each have two options. Original mesh families are shared, with scale, handling and effects varied by weapon. The equipment screen shows armor as text and rarity color. Full wearable meshes remain future art work.
