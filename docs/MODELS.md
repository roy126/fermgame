# Textured Model Set

Reference sheet: `Art/Blender/contact_sheet_final.png`.
Blender source: `Art/Blender/FermGame.blend`.
Helpers: `Art/Blender/model_helpers.py`.
Sheet composer: `Art/Blender/compose_sheet.py`.

## Export

- FBX: `Assets/_Project/Resources/Art/Textured/{Buildings,Crops,Props,Animals,Vehicles}`
- Embedded textures: enabled.
- 1 unit = 1 metre.
- Origin at base centre.
- Flat shading.
- Materials use generated PNG textures in `Assets/Art/Blender/Textures`.

## Models

Main buildings (5):
`farmhouse`, `barn`, `silo`, `market`, `notice_board`

Production (5):
`bakery`, `dairy`, `sugar_mill`, `textile_mill`, `feed_mill`

Crops (5):
`wheat`, `corn`, `carrot`, `tomato`, `cotton`

Environment (5):
`tree`, `spruce`, `blossom_tree`, `bush`, `rocks`

Farm goods (5):
`crate_apples`, `crate_milk`, `crate_eggs`, `hay_bale`, `barrel`

Decor (5):
`bench`, `lamp`, `flower_cart`, `well`, `windmill`

Fences and paths (5):
`fence_white`, `fence_wood`, `fence_stone`, `path_dirt`, `path_stone`

Transport and animals (5):
`truck`, `tractor`, `cow`, `chicken`, `pig`

Other (2):
`crate`, `gift`

Total: 42.

## Textures

`tex_wood`, `tex_wood_dark`, `tex_red_wood`, `tex_white`, `tex_cream`,
`tex_roof_red`, `tex_roof_dark`, `tex_roof_blue`, `tex_stone`, `tex_brick`,
`tex_metal`, `tex_silo`, `tex_hay`, `tex_soil`, `tex_grass`, `tex_glass`,
`tex_paper`, `tex_fabric_red`, `tex_fabric_white`, `tex_fabric_purple`,
`tex_copper`, `tex_dirt`, `tex_road_stone`, `tex_cow`, `tex_pig`, `tex_chicken`.

## Next

- Review sheet.
- Pick models to integrate into `FarmView`.
- Add animation clips for chicken, cow, pig.
- Add LODs for buildings and trees.
- Merge textures into an atlas before release.
