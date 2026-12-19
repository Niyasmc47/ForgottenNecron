# The Bell Vault

> See [Phase 4](Explore.md) for current runtime rules and [Handover](Handover.md) for controls. See [Phase 2.5](Study.md) for the approved development baseline. The original design and technical notes below are historical.
A ruined circular reliquary cut from slate, with stepped brass rings, fractured ribs and vigilant flame.
Blue slate #344259, abyss #101526, aged brass #B38A50, bone #FFE8BC, player turquoise #36E7D9, danger vermilion #FF503C.
Use pale edges against dark recesses. Keep the walking surface quiet. Reserve solid red and cyan marks for action and use shape and motion alongside hue.

## Production path

Use metres, upright Y in Unity, +Z forward and a ground pivot. Work in Blender with Z up. The generator maps coordinates and reverses winding on export. Keep the script authoritative for generated forms. Archive manual sculpts separately before regenerating. The saved Blender scene library contains 20 mesh objects. Append its Bell Vault scene into a clean Blender workspace to inspect the separated parts. It deliberately excludes the author’s workspaces and file browser history.

From the project root, with local edits backed up, regenerate only when changing the art. These operations overwrite generated art and the scene. The builder preserves the existing balance asset.

```sh
flatpak run org.blender.Blender --background --python "$PWD/Tools/Foundry/vault.py"
python3 Tools/Foundry/sound.py
unity command --project-path "$PWD" script recompile --wait
unity command --project-path "$PWD" script eval --code 'Necron.Editor.VaultBuilder.Build();'
```

The ignored Builds/Foundry/vault.json holds triangles and face colors. The builder writes project-native Mesh assets, materials, figures, HUD and scene. For animated replacements retain source meshes, UVs, armature, clips and export settings. Validate unit scale, forward axis, pivots, normals, silhouette, winding, material count, animation bounds and foot contact after import.

Review stills at entry, contact, danger, dash and death from gameplay height and in motion. Compare web and editor at small and large windows. Reject hidden edges, disappearing silhouettes, unclear hit zones or color-only warnings. Review the angular armor, warm sconces and brass compass with a human before expanding this kit.

## Phase 2 studies

The north bell and flanking standards explain the Husk's call. The broken crown echoes the forked bronze weapon. The knight uses a cool crest, a round ward and a brass-edged mantle. Raised arm and visor silhouettes read above the shoulders. Thin accents and embers stay around the rim. The playable disc has no props or hidden obstacles.

Armor plates retain their shape while the shoulder, helmet, weapon, boots and shield turn on separate pivots. The mantle uses a two-bone skin weighted from pinned shoulders to a flexible hem. Follow-through, idle breath and stride drive it. Check weight transfer during turns and overlap at the wrist before treating the animation as final. The method suits cut metal, with more character acting and limb deformation still to explore.
