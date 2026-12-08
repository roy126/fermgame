# Art Pipeline

## Source

- Blender file: `Art/Blender/FermGame.blend`
- Blender 5.3.
- MCP for Blender connected on `localhost:9876`.
- Exports: `Assets/_Project/Resources/Art/{Crops,Animals,Buildings,Props}`.
- Unity loads models with `Resources.Load` through `ArtLibrary`.

## Style

Cozy low-poly. Flat shading. Warm palette. Original shapes, no Hay Day copies.

Palette:
- leaf `#2F801E`
- leaf light `#57A329`
- wheat gold `#E6A824`
- soil `#4D2E14`
- wood `#85522A`
- roof red `#943324`
- roof blue `#385F80`
- cream `#EDD19E`
- metal `#8C9499`

## Asset list

Crops, 3 stages each: wheat, corn, carrot, pumpkin, soybean, sugarcane. 18 FBX.
Animals: chicken, cow, pig. 3 FBX.
Buildings: feedmill, bakery, dairy, sugarmill, farmhouse, barn. 6 FBX.
Props: tree, fence, crate, barrel, rock, well, haybale. 7 FBX.

## Blender rules

- 1 unit = 1 metre.
- Origin at base centre, Z = 0.
- Apply transforms before export.
- Flat shading.
- Join each asset into one mesh with material slots.
- Export FBX: `FBX_SCALE_ALL`, forward `-Z`, up `Y`.
- Keep source `.blend` outside `Assets` so Unity does not import it.

## Unity rules

- Resources path: `Art/Crops/wheat_stage2`, `Art/Animals/chicken`, `Art/Buildings/bakery`, `Art/Props/tree`.
- Missing model falls back to primitive in `FarmView`.
- Crop stage selection: 0-34% stage 0, 34-67% stage 1, 67-100% stage 2.
- Crop labels placed above model bounds.
- Building models scaled 0.85 in Unity to fit the 4.6 m spacing.
- Animal hitbox is a `BoxCollider` on the root, not mesh collider.

## Bounds check

Menu `FermGame > Setup > Check Art Bounds`. Logs every `Resources/Art` prefab size.

Current sizes:
- crops 0.2-1.5 m tall.
- chicken 0.75 x 1.0 x 0.84 m.
- cow 0.92 x 1.35 x 2.26 m.
- pig 0.84 x 0.96 x 1.79 m.
- buildings 3.4-6.8 m tall.
- tree 2.9 x 3.85 x 2.0 m.

## Next art steps

- Add animation clips: chicken idle/peck, cow idle/eat, pig idle.
- Add wheat/corn sway shader or simple animation.
- Add LODs for trees and buildings.
- Add texture atlas or palette material to reduce draw calls.
- Add decals, ground variation, flowers.
