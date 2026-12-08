# Roadmap

Solo estimate, 30-35 h/week. Team of 3 cuts roughly in half.

| Week | Milestone | Deliverable | Done when |
|---|---|---|---|
| 1 | Foundation | Repo, Unity 6 project, MCP, scene, build script | APK builds and launches |
| 2-3 | Core loop | Grid, plots, plant, grow, harvest, save/load, offline catch-up | Restart keeps farm; timers correct |
| 4-5 | Economy | Inventory, silo/barn, shop, coins, XP, levels, HUD | Buy field, plant, sell, level up |
| 6-7 | Animals + production | 3 animals, 4 buildings, queues | Feed gives product; queue works |
| 8-9 | Orders + meta | Truck orders, NPC shop, land expansion, tutorial | Tutorial completes; order pays |
| 10-12 | Art pass | Models, animations, environment, UI, VFX, audio | 60+ assets, one style, 60 fps mid device |
| 13-14 | Local services | Save hardening, notifications, settings, ru/en, optional ads/IAP | Backup restore works; build < 150 MB |
| 15-16 | Polish | Balance, optimization, QA, store assets, closed testing | Crash-free 99.5%, ANR < 0.5% |

## Current state

Done in repository:
- Unity 6 project skeleton, Android ARM64 build.
- Blender MCP connected. 34 low-poly FBX assets: 18 crop stages, 3 animals, 6 buildings, 7 props.
- Runtime art loading with `ArtLibrary`, primitive fallback.
- Offline save with checksum, backup, and version field.
- Local clock with monotonic guard.
- Crop, animal, production, order, inventory, XP, plot expansion, seed buying logic.
- Tutorial state machine: plant, wait, harvest, sell, orders, feed, collect, buy field.
- Tutorial world pointer above the current field or chicken.
- Settings panel: sound/music toggles, reset progress, version.
- Procedural audio: click, plant, harvest, feed, collect, craft, coin, level up.
- Animal idle motion: chicken peck, cow sway, pig wiggle.
- Local Android notifications for ready crops, animals and production; test button in settings.
- 8 EditMode tests, all passing.
- Editor setup, shader inclusion, Android SDK/NDK/JDK configuration, APK build menu.
- Verified on Android emulator API 37: cold start, planting, 2-minute growth, harvest, save.

Known gaps:
- No Blender animation clips; characters use procedural bob and rotation.
- Music toggle is wired but there is no music track.
- Notifications use approximate scheduling; no exact-alarm permission.
- No localization, ads, IAP.
- UI needs landscape polish and safe-area handling.
- Art needs texture atlas and LOD pass.

Next:
- Playtest order delivery and animal feeding.
- Add tutorial state machine.
- Add local notifications and settings.
- Replace primitives with Blender/CC0 art.
- Balance pass and device matrix test.
