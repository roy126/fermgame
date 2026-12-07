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
- Unity project skeleton.
- Offline save with checksum and backup.
- Local clock with monotonic guard.
- Crop, animal, production, order, inventory, XP, plot expansion logic.
- Primitive 3D prototype and uGUI HUD.
- EditMode tests.
- Editor setup and Android build menu.

Next:
- Run Unity import, fix compile errors, run tests.
- Create and save prototype scene.
- Device build and playtest.
- Replace primitives with Blender/CC0 art.
- Tutorial state machine.
- Notifications and settings.
- Art pass and balance.
