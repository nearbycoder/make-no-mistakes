# Art

Everything visible is either modelled by a script here, or scanned by somebody generous and released as CC0. You only need these scripts to change the art: the results are already in `game/Assets`.

You need Blender 5.3 or newer, and Python with Pillow and numpy. Run everything from the top of the repository.

| Script | What it does |
| --- | --- |
| `fetch_polyhaven.py` | Downloads the scanned objects, textures and skies from Poly Haven. |
| `prep_textures.py`, then `tune_textures.py` | Packs the textures for Unity and evens out their brightness, so that a wall is the colour it was asked to be. |
| `blender/import_scans.py` | Shrinks the scanned objects to a sensible size and exports them. |
| `blender/props.py` | Models everything else: desks, doors, tombstones, the lift, the machine, the plug. `blender -b -P art/blender/props.py -- mug chair` makes only those. |
| `blender/human.py` | Makes Sam, with [MPFB](https://static.makehumancommunity.org/mpfb.html) and its CC0 clothes. Needs the MPFB add-on and its asset packs. |
| `blender/icon.py` | Renders the app icon. |
| `posters/build.mjs` | Draws the posters, signs and screens in headless Chrome. |
| `city.py` | Draws the lights outside Sam's window. |
