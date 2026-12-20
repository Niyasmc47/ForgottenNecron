# Phase 5 · Dungeon expansion

Starting point 1487603. The runtime uses the existing BellVault scene and uGUI Expand scaler. Number shortcuts, arrows, Enter and clicks address the same campaign actions.

A · The Base separates the resource strip, navigation, class portrait and XP, attributes, equipment, ability and dungeon entry. Records displays all six class XP values, skill ranks and total runs and wins. The character art and icons share an original atlas. Editor review covered Records, a fresh Ranger and an unarmed Ranger. 59 EditMode and two PlayMode tests.

A verified at 669626c. B uses a pooled sheet of panels, text, controls and original icons for class selection, equipment, forging, settings, run powers and end screens. The inventory buttons above the grid filter by class or sort by rarity. A mint underline marks the selected item. Select the next node in a path or press 1 or 2 to spend a point. The HUD shows current gear, skill readiness, power ranks and defensive cooldowns. Editor review used a disposable session for menu captures. The six-class PlayMode route checks Records and filtered weapon compatibility.

B verified at 6fdb466 with 59 EditMode and two PlayMode passes. C removes the 1280 px player limit and adds fullscreen, loading progress and focus handling. Tools/QA/sizes.cjs exercised the template with the prior Web runtime in Chrome. The canvas measured 1280 × 720, 1920 × 1080, 1365.33 × 767.98 at 1366 × 768, and 1440 × 810 at 1440 × 900. Fullscreen entry and exit passed. Repeat against the new release after integration.
