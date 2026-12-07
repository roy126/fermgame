# FermGame — Game Design

## Pitch

Cozy offline farm for Android. Plant, wait, harvest, feed animals, craft goods, deliver truck orders, expand the farm.

Hay Day is the reference for the loop, not for art, names, UI, or content.

## Core loop

1. Plant a crop on a field.
2. Wait real time.
3. Harvest. One seed returns two crops.
4. Feed animals. Collect eggs, milk, bacon.
5. Process goods in buildings.
6. Deliver truck orders and sell surplus.
7. Spend coins on fields, animals, buildings, storage, land.
8. Level up and unlock more content.

## MVP scope

In:
- 6 crops: wheat, corn, carrot, soybean, sugarcane, pumpkin.
- 3 animals: chicken, cow, pig.
- 4 buildings: Feed Mill, Bakery, Dairy, Sugar Mill.
- Silo and Barn, plot expansion.
- 3 truck orders, refresh on delivery and expiry.
- Local save, offline growth, autosave, backup.
- Primitive art prototype, then cozy low-poly pass.

Out:
- Boat, town, derby, fishing, neighborhood, chat, real-player market.
- Cloud save, accounts, multiplayer.
- Seasonal events, pets, sanctuary.

## Balance v0.1

Prototype values. Tune after first playtest.

| Crop | Level | Time | Sell | XP |
|---|---:|---:|---:|---:|
| Wheat | 1 | 2 min | 3 | 1 |
| Corn | 1 | 5 min | 7 | 1 |
| Carrot | 2 | 10 min | 7 | 2 |
| Soybean | 2 | 20 min | 11 | 2 |
| Sugarcane | 3 | 30 min | 14 | 3 |
| Pumpkin | 4 | 3 h | 32 | 6 |

| Animal | Level | Feed | Product | Time | XP |
|---|---:|---|---|---:|---:|
| Chicken | 1 | 2 wheat | Egg | 10 min | 3 |
| Cow | 2 | 3 wheat | Milk | 1 h | 8 |
| Pig | 3 | 3 carrot | Bacon | 4 h | 20 |

| Building | Level | Recipe | Time | XP |
|---|---:|---|---:|---:|
| Feed Mill | 1 | 2 wheat -> 3 feed | 30 s | 2 |
| Bakery | 1 | 2 wheat -> bread | 1 min | 3 |
| Dairy | 2 | 1 milk -> cream | 2 min | 5 |
| Sugar Mill | 3 | 2 sugarcane -> sugar | 3 min | 6 |

XP to next: `20 + (level - 1) * 15`.
Plot cost: `50 + (plots - 6) * 25`.
Orders: 2-3 item types, 1-3 of each, reward `1.3 * sell value`, XP `2 * count`, expiry 6 h.

## Time

Offline-first. Timers are absolute Unix timestamps.

- Save `LastSeenUtcMs`.
- Clock: `max(wallClock, lastSeen + monotonicDelta)`.
- Backwards clock jump does not rewind progress.
- Forward jump can finish timers early. Accepted for offline MVP.
- Autosave every 10 s, on pause, on quit.
- Save has checksum and `.bak`.

## Progression

Level 1: wheat, corn, chicken, feed mill, bakery.
Level 2: carrot, soybean, cow, dairy.
Level 3: sugarcane, pig, sugar mill.
Level 4: pumpkin.
Cap for MVP: 30.

## UX

- Tap field: plant selected crop or harvest.
- Tap animal: feed or collect.
- Tap building: open production panel.
- Tap order board: open truck orders.
- Bottom bar: crop selector, Orders, Sell, Buy Field.
- Toast for errors and results.
- Landscape, one-hand reach not required.

## Art direction

Cozy low-poly, warm palette, readable silhouettes, soft light. Original IP. No Hay Day assets, names, sounds, or UI copies.

## Metrics for soft launch

- D1 35%+, D7 15%+.
- Session 3-5 min, 3-4 per day.
- Crash-free 99.5%+.
- Cold start under 8 s on mid device.
