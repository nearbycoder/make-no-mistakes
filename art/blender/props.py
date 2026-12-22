"""Every prop in the game. Run: blender -b -P art/blender/props.py [-- name name ...]  (add --sheet for a contact sheet)"""
import sys, os, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *

A = {}
def asset(f): A[f.__name__] = f; return f
R = random.Random(4096)

# ------------------------------------------------------------------ office
@asset
def desk():
    prism(rounded(1.6, .8, .04), .032, "wood", (0, 0, .73), (90, 0, 0), bevel=.006)
    for x in (-.72, .72):
        box((.05, .62, .04), (x, 0, .02), "white"); box((.05, .05, .68), (x, .22, .37), "white"); box((.05, .05, .68), (x, -.22, .37), "white")
        box((.05, .5, .04), (x, 0, .7), "white")
    box((1.36, .018, .34), (0, .3, .52), "white")
    box((.4, .56, .56), (.46, .02, .06), "beige", base=True)
    for i in range(3):
        box((.37, .02, .165), (.46, -.27, .16 + i * .185), "beige", .006); box((.13, .02, .014), (.46, -.288, .2 + i * .185), "metal", .005)

@asset
def partition():
    box((1.7, .045, 1.2), (0, 0, .06), "fabric", .01, base=True)
    box((1.74, .06, .035), (0, 0, 1.275), "metal"); box((1.74, .06, .05), (0, 0, .035), "metal")
    for x in (-.86, .86): box((.03, .06, 1.27), (x, 0, .65), "metal")

@asset
def chair():
    for i in range(5):
        a = TAU * i / 5 + .3; c, s = math.cos(a), math.sin(a)
        tube([(0, 0, .12), (c * .16, s * .16, .115), (c * .29, s * .29, .085)], .02, "black", radii=[.028, .022, .016], seg=8)
        cyl(.032, .024, (c * .3 + s * .018, s * .3 - c * .018, .034), "rubber", rot=(90, 0, math.degrees(a)), seg=14)
        cyl(.032, .024, (c * .3 - s * .018, s * .3 + c * .018, .034), "rubber", rot=(90, 0, math.degrees(a)), seg=14)
    cyl(.028, .28, (0, 0, .26), "metal_dark"); box((.24, .24, .035), (0, 0, .41), "black")
    box((.5, .5, .085), (0, 0, .475), "fabric", .038, 4)
    tube([(0, .2, .42), (0, .31, .46), (0, .31, .62), (0, .28, .75)], .02, "black")
    box((.45, .07, .54), (0, .26, .84), "fabric", .033, 4, rot=(-7, 0, 0))
    for x in (-.29, .29):
        tube([(x * .8, .04, .42), (x, .04, .46), (x, .04, .67)], .014, "black"); box((.06, .27, .03), (x, .0, .69), "rubber", .013, 3)

@asset
def monitor():
    box((.6, .03, .36), (0, 0, .33), "black", .01, 3); box((.4, .035, .22), (0, .025, .33), "black", .015, 3)
    panel(.57, .32, (0, -.0165, .336)); box((.03, .004, .008), (.27, -.016, .163), "led", .001)
    box((.05, .025, .2), (0, .035, .13), "metal_dark"); prism(rounded(.24, .18, .04), .012, "metal_dark", (0, .02, .006), (90, 0, 0), bevel=.003)

@asset
def keyboard():
    box((.44, .14, .016), (0, 0, .008), "white", .005)
    for r in range(5):
        for c in range(14):
            if r == 0 and 3 < c < 9: continue
            box((.026, .022, .01), (-.2 + c * .0305, -.052 + r * .026, .019), "beige" if c in (0, 13) or r == 4 else "white", .003, 1)
    box((.15, .022, .01), (-.02, -.052, .019), "white", .003, 1)

@asset
def mouse(): ball(.032, (0, 0, .012), "white", (1, 1.7, .62)); box((.005, .024, .004), (0, .03, .0295), "black", 0, rot=(-24, 0, 0))

@asset
def mug():
    lathe([(.03, 0), (.038, .004), (.041, .02), (.041, .095), (.0385, .097), (.036, .094), (.036, .07), (0.0001, .068)], "ceramic")
    tube([(.04, 0, .078), (.066, 0, .076), (.071, 0, .05), (.058, 0, .026), (.04, 0, .022)], .0055, "ceramic", seg=8)
    cyl(.0355, .002, (0, 0, .079), "soil", bevel=0)

@asset
def papers():
    for i in range(9): box((.21, .297, .003), (R.uniform(-.008, .008), R.uniform(-.008, .008), .0015 + i * .0031), "paper", 0, rot=(0, 0, R.uniform(-5, 5)))


@asset
def cabinet():
    box((.45, .6, 1.3), (0, 0, 0), "beige", .01, base=True)
    for i in range(4):
        box((.41, .02, .295), (0, -.303, .17 + i * .315), "beige", .008); box((.14, .025, .018), (0, -.32, .25 + i * .315), "metal", .006); box((.09, .006, .04), (0, -.314, .14 + i * .315), "paper", .001)

@asset
def whiteboard():
    panel(2.3, 1.15, (0, -.022, 0), "art"); box((2.4, .03, 1.25), (0, 0, 0), "white", .004)
    for z in (-.625, .625): box((2.44, .05, .035), (0, 0, z), "metal")
    for x in (-1.22, 1.22): box((.035, .05, 1.28), (x, 0, 0), "metal")
    box((1.2, .09, .02), (0, -.05, -.65), "metal")
    for x, m in ((-.3, "red"), (-.12, "black"), (.1, "green")): cyl(.009, .13, (x, -.06, -.631), m, rot=(0, 90, 0), seg=10)

@asset
def frame():
    """Poster frame, 0.8 x 1.1."""
    panel(.76, 1.06, (0, -.012, 0), "art")
    for z in (-.55, .55): box((.84, .035, .04), (0, 0, z), "wood_dark", .006)
    for x in (-.4, .4): box((.04, .035, 1.14), (x, 0, 0), "wood_dark", .006)

@asset
def sign():
    """Wide wall sign, 1.6 x 0.5."""
    box((1.64, .03, .54), (0, 0, 0), "metal_dark", .008); panel(1.6, .5, (0, -.0165, 0), "art")

@asset
def big_screen():
    box((3.3, .09, 1.95), (0, 0, 0), "black", .02, 3); panel(3.2, 1.8, (0, -.047, 0), "screen")

@asset
def counter():
    box((2.4, .6, .86), (0, 0, .06), "wood", .006, base=True); box((2.4, .52, .08), (0, .03, 0), "black", .004, base=True); box((2.46, .66, .04), (0, 0, .94), "white", .01, 3)
    for i in range(4): box((.58, .02, .78), (-.9 + i * .6, -.305, .47), "wood", .006); box((.015, .03, .2), (-.66 + i * .6, -.325, .68), "metal", .006)

@asset
def coffee_machine():
    box((.34, .42, .46), (0, 0, 0), "black", .03, 4, base=True); box((.26, .06, .16), (0, -.2, .13), "metal_dark", .01); box((.3, .16, .03), (0, -.24, .015), "metal", .008)
    panel(.2, .12, (0, -.212, .37)); 
    for x in (-.04, .04): cyl(.014, .05, (x, -.24, .23), "metal", seg=12)
    lathe([(.09, 0), (.11, .02), (.12, .16), (.115, .17)], "glass", (0, .05, .46)); ball(.012, (.13, -.21, .37), "red")

@asset
def cooler():
    box((.32, .34, .98), (0, 0, 0), "white", .03, 4, base=True); box((.22, .03, .2), (0, -.165, .72), "black", .01)
    for x, m in ((-.05, "led"), (.05, "red")): box((.03, .05, .025), (x, -.19, .78), m, .006)
    lathe([(.06, 0), (.07, .05), (.13, .09), (.135, .2), (.128, .215), (.135, .23), (.135, .36), (.11, .4), (.03, .41)], "glass", (0, 0, .97), seg=28)

@asset
def printer():
    box((.6, .55, .5), (0, 0, 0), "beige", .015, base=True); box((.62, .56, .3), (0, 0, .52), "white", .025, 3, base=True); box((.5, .3, .02), (0, -.33, .56), "beige", .006, rot=(8, 0, 0))
    box((.56, .5, .07), (0, .01, .83), "metal_dark", .015, 3, base=True); panel(.15, .08, (.18, -.283, .74)); box((.21, .28, .004), (0, -.33, .578), "paper", 0, rot=(8, 0, 4)); ball(.012, (-.24, -.285, .75), "red")

@asset
def light_panel():
    box((1.24, .64, .05), (0, 0, -.02), "white", .006); 
    bm = bmesh.new(); 
    f = bm.faces.new([bm.verts.new(v) for v in ((-.57, -.27, -.047), (-.57, .27, -.047), (.57, .27, -.047), (.57, -.27, -.047))])
    from kit import _add
    _add(bm, "light")

@asset
def vent():
    box((.6, .6, .02), (0, 0, -.01), "white", .004)
    for i in range(7): box((.5, .035, .012), (0, -.21 + i * .07, -.025), "metal", .002, 1, rot=(35, 0, 0))

@asset
def window():
    """2.4 x 1.7, blinds half down, with a glowing 'outside'."""
    panel(2.3, 1.6, (0, .05, 0), "light")
    for z in (-.83, .83): box((2.5, .14, .06), (0, 0, z), "white")
    for x in (-1.22, 0, 1.22): box((.06, .12, 1.7), (x, 0, 0), "white")
    box((2.6, .24, .04), (0, -.08, -.88), "white", .01)
    for i in range(18): box((2.32, .045, .003), (0, -.01, .78 - i * .055), "white", 0, rot=(28, 0, 0))

@asset
def doorframe():
    """For a 1.1 x 2.2 opening in a 0.2 wall."""
    for x in (-.59, .59): box((.1, .28, 2.24), (x, 0, 0), "trim", .008, base=True)
    box((1.28, .28, .1), (0, 0, 2.25), "trim", .008)

@asset
def door():
    """Hinge on the origin; the leaf runs along Unity +X (Blender -X)."""
    box((1.06, .05, 2.17), (-.54, 0, .01), "wood", .004, base=True)
    for z, h in ((.62, .9), (1.62, .8)):
        for y in (-.026, .026): box((.78, .008, h), (-.54, y, z), "wood", .004)
    for y in (-1, 1):
        cyl(.026, .012, (-.98, y * .032, 1.02), "brass", rot=(90, 0, 0)); tube([(-.98, y * .035, 1.02), (-.98, y * .075, 1.02), (-.95, y * .08, 1.02), (-.86, y * .08, 1.02)], .01, "brass", seg=10)

@asset
def fire_door():
    box((1.06, .06, 2.17), (-.54, 0, .01), "green", .004, base=True); box((.9, .05, .07), (-.54, -.07, 1.05), "metal", .02, 3)
    for x in (-.15, -.93): box((.08, .09, .12), (x, -.06, 1.05), "metal_dark", .01)
    box((.3, .07, .5), (-.54, 0, 1.6), "glass", .004)

@asset
def exit_sign(): box((.6, .1, .24), (0, 0, 0), "green", .015, 3); panel(.56, .2, (0, -.052, 0), "art"); cyl(.012, .16, (0, 0, .2), "metal")

@asset
def vault_door():
    box((1.3, .16, 2.3), (-.65, 0, 0), "metal_dark", .02, 3, base=True); box((1.1, .05, 2.1), (-.65, -.09, .1), "metal", .015, 3, base=True)
    tube([(math.cos(a * TAU / 14) * .24 - .65, -.24, 1.15 + math.sin(a * TAU / 14) * .24) for a in range(14)], .018, "brass", closed=True, smooth=3); cyl(.05, .2, (-.65, -.17, 1.15), "brass", rot=(90, 0, 0))
    for i in range(5): a = TAU * i / 5; tube([(-.65, -.24, 1.15), (-.65 + math.cos(a) * .24, -.24, 1.15 + math.sin(a) * .24)], .012, "brass")
    for z in (.4, 1.15, 1.9):
        for x in (-1.32, .02): cyl(.05, .09, (x, 0, z), "metal", rot=(0, 90, 0))
    for x in (-.2, -1.1):
        for z in (.25, .75, 1.55, 2.05): ball(.022, (x, -.115, z), "brass", (1, .5, 1), 10)

@asset
def vault_frame():
    for x in (-.8, .8): box((.3, .4, 2.4), (x, 0, 0), "metal_dark", .02, 3, base=True)
    box((1.9, .4, .35), (0, 0, 2.52), "metal_dark", .02, 3)
    for x in (-.8, .8):
        for i in range(8): ball(.025, (x, -.2, .15 + i * .32), "metal", (1, .5, 1), 10)

@asset
def kiosk():
    cyl(.24, .04, (0, 0, .02), "metal_dark", seg=32); tube([(0, 0, .03), (0, .03, .5), (0, .02, .98)], .05, "white", radii=[.07, .045, .06], seg=16)
    prism(rounded(.62, .3, .06), .06, "white", (0, -.02, 1.06), (62, 0, 0), bevel=.012, seg=3)
    box((.5, .035, .3), (0, .16, 1.42), "white", .015, 3); panel(.46, .26, (0, .1405, 1.42), "art"); box((.06, .03, .26), (0, .16, 1.2), "metal_dark")




@asset
def button_big():
    """A satisfying button. The cap is button_cap."""
    cyl(.17, .05, (0, 0, .025), "metal_dark", seg=36, bevel=.012); lathe([(.135, .045), (.15, .05), (.15, .075), (.13, .08), (.122, .06)], "metal", seg=36)
@asset
def button_cap(): lathe([(.118, 0), (.12, .05), (.112, .075), (.08, .092), (.04, .1), (.0001, .102)], "red", seg=36)

@asset
def pedestal():
    lathe([(.3, 0), (.31, .03), (.24, .07), (.19, .12), (.17, .5), (.18, .88), (.23, .95), (.25, .98), (.25, 1.02), (.0001, 1.02)], "metal_dark", seg=40); lathe([(.196, .1), (.2, .115), (.19, .13)], "brass", seg=40); lathe([(.19, .86), (.196, .875), (.19, .89)], "brass", seg=40)




# ------------------------------------------------------------------ boardroom and executive floor
@asset
def board_table():
    o = [(math.copysign(abs(math.cos(t)) ** .55, math.cos(t)) * 2.6, math.copysign(abs(math.sin(t)) ** .75, math.sin(t)) * .8) for t in [TAU * i / 48 for i in range(48)]]
    prism(o, .05, "wood_dark", (0, 0, .74), (90, 0, 0), bevel=.012, seg=3); prism([(x * .93, z * .82) for x, z in o], .006, "leather", (0, 0, .767), (90, 0, 0), bevel=0)
    for x in (-1.5, 1.5): lathe([(.42, 0), (.44, .03), (.2, .08), (.14, .2), (.16, .5), (.3, .7), (.34, .72)], "wood_dark", (x, 0, 0), seg=32)

@asset
def ceo_chair():
    for i in range(5): a = TAU * i / 5 + .3; tube([(0, 0, .12), (math.cos(a) * .2, math.sin(a) * .2, .11), (math.cos(a) * .36, math.sin(a) * .36, .05)], .024, "brass", radii=[.035, .028, .02]); ball(.04, (math.cos(a) * .36, math.sin(a) * .36, .04), "black", seg=12)
    cyl(.035, .3, (0, 0, .27), "brass"); box((.66, .64, .17), (0, 0, .5), "leather", .075, 5)
    box((.64, .16, 1.05), (0, .3, 1.02), "leather", .075, 5, rot=(-6, 0, 0)); box((.5, .13, .22), (0, .3, 1.48), "leather", .062, 5, rot=(-6, 0, 0))
    for x in (-.35, .35): box((.12, .52, .1), (x, -.02, .74), "leather", .045, 4); box((.07, .1, .2), (x, -.16, .62), "brass", .01); box((.07, .1, .2), (x, .16, .62), "brass", .01)
    for i in range(3):
        for j in range(3): ball(.014, (-.17 + j * .17, .235 - .018 * i + .0, .82 + i * .22), "brass", (1, .5, 1), 10)
    for x in (-.2, 0, .2): lathe([(.0001, .1), (.014, .05), (.03, .012), (.03, 0), (.0001, 0)], "gold", (x, .37, 1.62), seg=12)

@asset
def exec_desk():
    box((2.4, 1.1, .06), (0, 0, .75), "wood_dark", .015, 3); box((2.0, .7, .008), (0, 0, .784), "leather", .002)
    for x in (-.85, .85): box((.6, .96, .72), (x, 0, 0), "wood_dark", .012, base=True); [box((.52, .02, .19), (x, .49, .15 + i * .215), "wood", .008) or box((.12, .03, .018), (x, .51, .15 + i * .215), "brass", .006) for i in range(3)]
    box((1.12, .03, .5), (0, -.4, .45), "wood_dark", .004); [box((.5, .02, .5), (x, -.485, .4), "wood", .01) for x in (-.85, .85)]

@asset
def bookshelf():
    for x in (-1, 1): box((.05, .38, 2.5), (x, 0, 0), "wood_dark", .008, base=True)
    box((2.05, .02, 2.5), (0, .18, 0), "wood_dark", 0, base=True); box((2.16, .44, .08), (0, 0, 2.5), "wood_dark", .02, 3); box((2.12, .42, .1), (0, 0, .05), "wood_dark", .015)
    for s in range(6):
        z = .1 + s * .4; box((1.96, .35, .03), (0, 0, z), "wood_dark", .004); x = -.95
        while x < .9 and s < 6:
            w, h = R.uniform(.025, .065), R.uniform(.22, .32)
            if R.random() < .06: x += .12; continue
            box((w - .003, R.uniform(.19, .25), h), (x + w / 2, -.02, z + .015), R.choice(["red", "fabric", "leather", "green", "beige", "ceramic", "hoodie", "brass", "wood_dark", "white"]), .004, 1, base=True, rot=(0, R.uniform(4, 9) if R.random() < .08 else 0, 0)); x += w

@asset
def keypad():
    box((.34, .06, .5), (0, 0, 0), "metal_dark", .02, 3); panel(.28, .15, (0, -.0315, .14), "screen")
@asset
def keypad_key(): box((.12, .035, .1), (0, 0, 0), "white", .012, 3)


@asset
def lift():
    """Cabin interior 2 x 2 x 2.5, open at the front."""
    box((2.1, 2.1, .06), (0, 0, -.03), "wood_dark", .004); box((2.1, 2.1, .06), (0, 0, 2.53), "metal", .004)
    for x in (-1.03, 1.03):
        box((.06, 2.1, 2.5), (x, 0, 1.25), "wood_dark", .004); [box((.03, .56, 1.0), (x * .965, -.65 + i * .65, z), "wood", .012, 3) for i in range(3) for z in (.68, 1.8)]
        tube([(x * .92, -.85, 1.0), (x * .9, -.8, 1.0), (x * .9, .8, 1.0), (x * .92, .85, 1.0)], .018, "brass")
    box((2.1, .06, 2.5), (0, 1.03, 1.25), "wood_dark", .004); panel(1.5, 1.6, (0, .995, 1.5), "art"); tube([(-.8, .9, 1.0), (.8, .9, 1.0)], .018, "brass", smooth=0)
    lathe([(.6, 2.49), (.64, 2.47), (.56, 2.47), (.55, 2.49)], "brass", seg=48); cyl(.55, .01, (0, 0, 2.49), "light", seg=48, bevel=0)
@asset
def lift_door(): box((.62, .05, 2.3), (0, 0, 0), "brass", .004, base=True); [box((.012, .058, 2.2), (x, 0, .05), "metal_dark", 0, base=True) for x in (-.2, 0, .2)]
@asset
def lift_frame():
    for x in (-.72, .72): box((.2, .34, 2.4), (x, 0, 0), "brass", .015, 3, base=True)
    box((1.7, .34, .28), (0, 0, 2.45), "brass", .015, 3); panel(.5, .16, (0, -.172, 2.45), "screen")

# ------------------------------------------------------------------ the machine
def _shell(r, loc):
    from kit import _add
    ball(r * .97, loc, "black", seg=40); bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=3, radius=r); bmesh.ops.join_triangles(bm, faces=bm.faces[:], angle_face_threshold=3, angle_shape_threshold=3)
    out = bmesh.ops.inset_individual(bm, faces=bm.faces[:], thickness=.022, depth=0); rim = set(out["faces"]); bmesh.ops.delete(bm, geom=list(rim), context="FACES")
    f = bm.faces[:]; e = bmesh.ops.extrude_discrete_faces(bm, faces=f)["faces"]
    for x in e: d = R.choice((.012, .02, .02, .045)); [setattr(v, "co", v.co * (1 + d / r)) for v in x.verts]
    _add(bm, "metal_dark", loc, smooth=False)

@asset
def agi():
    lathe([(3.4, 0), (3.5, .1), (3.4, .3), (2.9, .4), (2.8, .6), (2.3, .72), (2.2, 1.0)], "metal_dark", seg=64); lathe([(2.95, .4), (3.0, .43), (2.95, .47)], "gold", seg=64)
    lathe([(1.5, .9), (1.1, 1.2), (.8, 1.8), (.75, 2.2), (.95, 2.6)], "metal_dark", seg=48); _shell(1.72, (0, 0, 4.1)); 
    cyl(1.02, .14, (0, -1.5, 4.1), "gold", rot=(90, 0, 0), seg=64, bevel=.04); cyl(.9, .06, (0, -1.6, 4.1), "black", rot=(90, 0, 0), seg=64)
    panel(1.2, 1.2, (0, -1.635, 4.1), "screen")
    for r, tilt, w in ((2.35, 14, .1), (2.75, -22, .075), (3.1, 38, .055)):
        pts = [(math.cos(TAU * i / 40) * r, 0, math.sin(TAU * i / 40) * r) for i in range(40)]
        tube(pts, w, "gold", (0, 0, 4.1), (tilt, 0, tilt * 1.3), seg=12, smooth=2, closed=True)
        for i in range(0, 40, 5): ball(w * 1.8, Matrix.Rotation(math.radians(tilt * 1.3), 3, "Z") @ Matrix.Rotation(math.radians(tilt), 3, "X") @ Vector(pts[i]) + Vector((0, 0, 4.1)), "led2", seg=12)
    for i in range(14):
        a = TAU * i / 14 + .12; c, s = math.cos(a), math.sin(a); k = .16 + .05 * (i % 3)
        tube([(c * .7, s * .7, 2.4), (c * 1.5, s * 1.5, 1.7 + .3 * (i % 2)), (c * 2.3, s * 2.3, 1.1), (c * 3.1, s * 3.1, .5), (c * 4.4, s * 4.4, .12), (c * 6.4, s * 6.4, .1)], k * .5, "rubber", seg=10)
    for i in range(8):
        a = TAU * (i + .5) / 8; c, s = math.cos(a) * 2.75, math.sin(a) * 2.75
        box((.5, .5, 1.3), (c, s, .5), "metal_dark", .03, 3, base=True, rot=(0, 0, math.degrees(a) + 90)); box((.36, .52, .05), (c, s, 1.5), "led", .01, base=True, rot=(0, 0, math.degrees(a) + 90)); box((.36, .52, .05), (c, s, 1.2), "led2", .01, base=True, rot=(0, 0, math.degrees(a) + 90))

@asset
def agi_sheet():
    """The very large sheet: a real cloth sim dropped over a stand-in for the machine."""
    from kit import _parts
    ball(3.3, (0, 0, 4.1), "black", seg=32); cyl(3.7, .8, (0, 0, .4), "black", seg=48)
    solids = list(_parts); _parts.clear()
    for o in solids:
        o.modifiers.new("c", "COLLISION"); o.collision.thickness_outer = .05; o.collision.cloth_friction = 12
    bm = bmesh.new(); bmesh.ops.create_circle(bm, cap_ends=True, segments=96, radius=8.4); bm.free()
    bm = bmesh.new(); bmesh.ops.create_grid(bm, x_segments=110, y_segments=110, size=8.2)
    for v in bm.verts:  # squash the square into a disc so the hem is even
        x, y = v.co.x / 8.2, v.co.y / 8.2; v.co.x, v.co.y = x * math.sqrt(1 - y * y / 2) * 8.2, y * math.sqrt(1 - x * x / 2) * 8.2
    me = bpy.data.meshes.new("s"); bm.to_mesh(me); bm.free(); o = bpy.data.objects.new("s", me); bpy.context.collection.objects.link(o); o.location.z = 7.9
    c = o.modifiers.new("cloth", "CLOTH"); st = c.settings; st.quality = 6; st.mass = .4; st.tension_stiffness = 12; st.bending_stiffness = 1.2; st.air_damping = 2; c.collision_settings.distance_min = .04
    c.point_cache.frame_end = 110
    for f in range(1, 111): bpy.context.scene.frame_set(f)
    me2 = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get()))
    bpy.data.objects.remove(o); [bpy.data.objects.remove(s) for s in solids]
    bm = bmesh.new(); bm.from_mesh(me2); bmesh.ops.translate(bm, vec=(0, 0, 7.9), verts=bm.verts); bmesh.ops.smooth_vert(bm, verts=bm.verts, factor=.5, use_axis_x=True, use_axis_y=True, use_axis_z=True)
    for v in bm.verts: v.co.z = max(v.co.z, .03)
    from kit import _add
    p = _add(bm, "cloth"); bpy.context.scene.frame_set(1)


@asset
def stage_light(): box((.3, .34, .4), (0, 0, 0), "black", .03, 3, rot=(-35, 0, 0)); cyl(.15, .16, (0, -.18, -.12), "black", r2=.13, rot=(55, 0, 0), seg=28); cyl(.125, .01, (0, -.25, -.172), "light", rot=(55, 0, 0), seg=28); tube([(-.19, 0, 0), (-.19, 0, .3), (0, 0, .36), (.19, 0, .3), (.19, 0, 0)], .014, "metal_dark")

@asset
def paperclip():
    w, h, r = .5, 1.5, .055
    p = [(-w * .5, 0, -.25), (-w * .5, 0, .45), (-w * .25, 0, .7), (0, 0, .45), (0, 0, -.6), (.14, 0, -.8), (.3, 0, -.6), (.3, 0, .72), (.02, 0, .98), (-.26, 0, .72), (-.26, 0, -.5)]
    p = [(-.12, 0, -.38), (-.12, 0, .3), (0, 0, .44), (.12, 0, .3), (.12, 0, -.56), (-.04, 0, -.72), (-.2, 0, -.56), (-.2, 0, .5), (0, 0, .7), (.2, 0, .5), (.2, 0, -.4)]
    tube([(x * .1, y, z * .1) for x, y, z in p], .0042, "metal", seg=8, smooth=5)
@asset
def paperclip_low():
    arc = lambda r, z, a, b, n: [(r * math.cos(math.radians(a + (b - a) * i / n)), 0, z + r * math.sin(math.radians(a + (b - a) * i / n))) for i in range(n + 1)]
    p = [(-.12, 0, -.34)] + arc(.12, .36, 180, 0, 4) + [(x + .02, y, z) for x, y, z in arc(.14, -.46, 0, -180, 4)][1:] + [(-.16, 0, .4)] + [(x + .02, y, z) for x, y, z in arc(.18, .44, 180, 0, 5)] + [(.2, 0, -.36)]
    tube(p, .026, "clip", seg=5, smooth=0)

# ------------------------------------------------------------------ data centre
@asset
def rack():
    box((.7, 1.1, 2.2), (0, 0, 0), "black", .01, base=True)
    for i in range(14):
        z = .14 + i * .146; box((.6, .03, .125), (0, -.552, z), "metal_dark", .004, 1); m = "led" if R.random() < .72 else "led2"
        for k in range(R.randint(2, 5)): box((.014, .008, .014), (-.25 + k * .034, -.57, z + .02), m if R.random() < .8 else "green", 0)
        box((.22, .008, .05), (.15, -.569, z), "black", 0); 
        if i % 4 == 1: box((.52, .008, .006), (0, -.57, z - .05), m, 0)
    for x in (-.33, .33): box((.03, .05, 2.1), (x, -.56, .05), "metal", .004, base=True)

@asset
def pipe():
    """4 m of coolant pipe along Unity Z."""
    cyl(.14, 4, (0, 0, 0), "ceramic", rot=(90, 0, 0), bevel=0, seg=20); cyl(.14, 4, (.36, 0, 0), "fabric", rot=(90, 0, 0), bevel=0, seg=20)
    for y in (-1.9, 0, 1.9): box((.62, .06, .05), (.18, y, .17), "metal"); [cyl(.17, .08, (x, y, 0), "metal", rot=(90, 0, 0), seg=20) for x in (0, .36)]

@asset
def plug():
    """The plug. There is only the one."""
    box((.62, .46, .7), (0, .1, 0), "white", .12, 5); box((.44, .2, .5), (0, -.15, 0), "white", .06, 4)
    tube([(0, .3, 0), (0, .7, -.02), (0, 1.2, -.3), (.2, 1.9, -.95), (.7, 2.6, -1.15), (1.6, 3.0, -1.15)], .085, "white", seg=14)
    for i in range(5): cyl(.13 - i * .007, .035, (0, .36 + i * .07, 0), "white", rot=(90, 0, 0), seg=20, bevel=.01)
    box((.14, .3, .06), (0, .03, .37), "red", .02, 3)
    box((.07, .34, .19), (0, -.32, .15), "brass", .012); [box((.19, .3, .07), (x, -.3, -.12), "brass", .012) for x in (-.15, .15)]
@asset
def socket():
    box((1.5, .16, 1.5), (0, 0, 0), "white", .05, 4); box((.1, .02, .23), (0, -.081, .15), "black", 0); [box((.23, .02, .1), (x, -.081, -.12), "black", 0) for x in (-.15, .15)]; box((.2, .08, .3), (.5, -.08, .35), "red", .02, 3); [cyl(.04, .02, (x, -.085, 0), "metal", rot=(90, 0, 0)) for x in (-.62, .62)]

@asset
def rail():
    """2 m of handrail."""
    for x in (-.98, 0, .98): cyl(.022, 1.05, (x, 0, .525), "yellow", seg=12)
    for z in (.55, 1.05): cyl(.024, 2, (0, 0, z), "yellow", rot=(0, 90, 0), seg=12)

# ------------------------------------------------------------------ garden
def _stone(shape, w, h, t=.16):
    if shape == "round": o = [(-w / 2, 0), (w / 2, 0)] + [(math.cos(math.pi * i / 14) * w / 2, h - w / 2 + math.sin(math.pi * i / 14) * w / 2) for i in range(15)]
    elif shape == "ogee": o = [(-w / 2, 0), (w / 2, 0), (w / 2, h * .7), (w * .36, h * .76), (w * .3, h * .88), (0, h), (-w * .3, h * .88), (-w * .36, h * .76), (-w / 2, h * .7)]
    else: o = [(-w / 2, 0), (w / 2, 0), (w / 2, h * .93), (w * .42, h), (-w * .42, h), (-w / 2, h * .93)]
    prism(o, t, "stone", (0, 0, .1), bevel=.018, seg=3); box((w + .22, t + .22, .14), (0, 0, 0), "stone", .025, 3, base=True)
@asset
def tomb_round(): _stone("round", .9, 1.25); panel(.74, .74, (0, -.0815, .72), "art")
@asset
def tomb_ogee(): _stone("ogee", 1.0, 1.4); panel(.74, .74, (0, -.0815, .66), "art")
@asset
def tomb_square(): _stone("square", .95, 1.15); panel(.74, .74, (0, -.0815, .68), "art")
@asset
def grave_open():
    for x in (-.62, .62): box((.24, 2.3, .16), (x, 0, 0), "stone", .03, 3, base=True)
    for y in (-1.15, 1.15): box((1.48, .24, .16), (0, y, 0), "stone", .03, 3, base=True)
    ball(.8, (1.55, .1, 0), "soil", (1, 1.4, .55), noise=.22, seed=3)
    tube([(1.5, -.1, .35), (1.42, .1, .9), (1.32, .28, 1.55)], .02, "wood"); box((.24, .03, .3), (1.52, -.15, .3), "metal", .01, rot=(14, 0, 0))



@asset
def fence():
    for i in range(9): prism([(-.045, 0), (.045, 0), (.045, .85), (0, .95), (-.045, .85)], .025, "white", (-.9 + i * .225, 0, .04), bevel=.004)
    for z in (.28, .7): box((2.02, .03, .07), (0, .03, z), "white", .005)



@asset
def field():
    """Rolling hills, flat in the middle where you walk."""
    from kit import _add
    from mathutils import noise as N
    bm = bmesh.new(); bmesh.ops.create_grid(bm, x_segments=90, y_segments=90, size=130)
    for v in bm.verts:
        d = math.hypot(v.co.x, v.co.y); k = max(0, min(1, (d - 16) / 70)); k = k * k * (3 - 2 * k)
        v.co.z = k * (7 + 11 * N.noise(Vector((v.co.x / 46, v.co.y / 46, 3.1))) + 2.5 * N.noise(Vector((v.co.x / 15, v.co.y / 15, 0)))) + .12 * N.noise(v.co / 4)
    _add(bm, "grass")

# ------------------------------------------------------------------ oddities
@asset
def hay_bale(): 
    box((1.0, .5, .45), (0, 0, 0), "hay", .05, 3, base=True); [box((.03, .515, .465), (x, 0, -.005), "ceramic", .01, base=True) for x in (-.25, .25)]
    for i in range(70): 
        f = R.choice((0, 1, 2)); p = (R.uniform(-.5, .5), R.choice((-.25, .25)), R.uniform(.02, .44)) if f == 0 else (R.uniform(-.5, .5), R.uniform(-.25, .25), .45) if f == 1 else (R.choice((-.5, .5)), R.uniform(-.25, .25), R.uniform(.02, .44))
        box((.13, .006, .006), p, "hay", 0, rot=(R.uniform(-40, 40), R.uniform(-40, 40), R.uniform(0, 360)))

@asset
def bucket(): lathe([(.12, 0), (.13, .005), (.17, .28), (.175, .285), (.165, .285), (.125, .02), (.0001, .02)], "metal", seg=28); [tube([(math.cos(i * 1.3) * .05, math.sin(i * 1.3) * .05, .1), (math.cos(i * 1.3) * .1, math.sin(i * 1.3) * .1, .36)], .02, "ceramic", radii=[.008, .028], seg=10, smooth=0) or ball(.035, (math.cos(i * 1.3) * .105, math.sin(i * 1.3) * .105, .39), "leaf", noise=.02, seed=i) for i in range(5)]

@asset
def hand():
    """The normal number of fingers, provided you don't count them."""
    lathe([(.42, 0), (.44, .06), (.36, .12), (.34, .8), (.4, .88), (.4, .94), (.0001, .94)], "stone", seg=6); tube([(0, 0, .9), (0, 0, 1.15), (0, 0, 1.35)], .1, "white", radii=[.12, .1, .13], seg=18); ball(.2, (0, 0, 1.5), "white", (1.15, .5, 1.05))
    for i in range(7): a = math.radians(-46 + i * 15.3); L = .36 + .1 * math.cos(a * 1.6); q = [(math.sin(a) * d * 1.0, -.03 * k, 1.5 + math.cos(a) * d) for k, d in ((0, .14), (.5, .2 + L * .5), (2.2, .2 + L))]; tube(q, .04, "white", radii=[.046, .042, .034], seg=12); ball(.034, q[-1], "white", seg=12)
    for s in (-1, 1): q = [(s * .14, 0, 1.42), (s * .3, -.03, 1.48), (s * .37, -.05, 1.62)]; tube(q, .045, "white", radii=[.055, .047, .038], seg=12); ball(.038, q[-1], "white", seg=12)

@asset
def ticket(): box((.5, .4, 1.5), (0, 0, 0), "yellow", .04, 4, base=True); panel(.4, .5, (0, -.202, 1.13), "screen"); box((.3, .04, .04), (0, -.2, .75), "black", .01); box((.52, .42, .12), (0, 0, 0), "black", .02, base=True)
@asset
def console():
    """Red Team terminal."""
    prism([(-.9, 0), (.9, 0), (.8, .9), (-.8, .9)], .7, "metal_dark", bevel=.03, seg=3); box((1.7, .5, .06), (0, -.12, .95), "black", .02, 3, rot=(18, 0, 0)); box((1.9, .16, 1.15), (0, .2, 1.55), "black", .04, 4); panel(1.7, .95, (0, .116, 1.55), "screen")
    for r in range(4): [box((.075, .06, .025), (-.6 + c * .092, -.27 + r * .075, .96 + r * .024), "beige", .008, 1, rot=(18, 0, 0)) for c in range(8)]
@asset
def door_portal():
    """The door marked Deploy, standing on its own."""
    for x in (-.75, .75): box((.18, .3, 2.6), (x, 0, 0), "gold", .02, 3, base=True)
    box((1.9, .34, .24), (0, 0, 2.7), "gold", .02, 3); panel(1.32, 2.55, (0, .05, 1.29), "light"); box((2.4, 1.0, .08), (0, 0, -.02), "white", .02, 3)

# ------------------------------------------------------------------ Sam

@asset
def plinth():
    box((.62, .62, .12), (0, 0, 0), "white", .004, base=True); box((.5, .5, .86), (0, 0, .12), "white", .003, base=True); box((.58, .58, .05), (0, 0, .98), "white", .004, base=True); panel(.36, .18, (0, -.2525, .74), "art")

# ------------------------------------------------------------------ the workforce: a desk-mounted industrial arm, one mesh per joint
@asset
def cobot_base():
    prism(rounded(.2, .2, .03), .018, "metal_dark", (0, 0, .009), (90, 0, 0), bevel=.003); [cyl(.008, .012, (x, y, .022), "metal", seg=6, bevel=0) for x in (-.08, .08) for y in (-.08, .08)]
    lathe([(.066, .018), (.066, .06), (.06, .07), (.06, .12), (.064, .125), (.064, .15), (.055, .158)], "metal", seg=36); cyl(.067, .012, (0, 0, .09), "black", seg=36); tube([(0, .06, .05), (0, .12, .03), (.05, .2, .01), (.2, .3, .006)], .008, "rubber")
@asset
def cobot_upper():
    """Pivot at the shoulder; runs 0.34 up +Z."""
    cyl(.056, .15, (0, 0, 0), "metal", rot=(0, 90, 0), seg=32, bevel=.008); cyl(.045, .012, (.08, 0, 0), "black", rot=(0, 90, 0), seg=32); cyl(.045, .012, (-.08, 0, 0), "metal_dark", rot=(0, 90, 0), seg=32)
    lathe([(.044, .03), (.04, .06), (.038, .28), (.043, .31)], "metal", (.0, 0, 0), seg=32); cyl(.0395, .01, (0, 0, .17), "black", seg=32); cyl(.05, .13, (0, 0, .34), "metal", rot=(0, 90, 0), seg=32, bevel=.008); [cyl(.04, .01, (x, 0, .34), "black", rot=(0, 90, 0), seg=32) for x in (-.069, .069)]
    tube([(.05, .035, .04), (.055, .05, .17), (.05, .035, .3)], .006, "rubber")
@asset
def cobot_fore():
    """Pivot at the elbow; runs 0.3 up +Z."""
    lathe([(.038, .03), (.033, .06), (.03, .24), (.035, .265)], "metal", seg=32); cyl(.04, .1, (0, 0, .3), "metal", rot=(0, 90, 0), seg=32, bevel=.006); [cyl(.032, .008, (x, 0, .3), "metal_dark", rot=(0, 90, 0), seg=32) for x in (-.053, .053)]; cyl(.0315, .008, (0, 0, .15), "black", seg=32); box((.02, .004, .05), (0, -.031, .1), "led", .001)
@asset
def cobot_hand():
    """Pivot at the wrist; a two-finger gripper along +Z."""
    cyl(.033, .05, (0, 0, .045), "metal", seg=28, bevel=.004); box((.1, .04, .035), (0, 0, .087), "black", .005, 3)
    for x in (-.03, .03): prism([(-.009, 0), (.009, 0), (.009, .05), (.003 if x > 0 else .009, .085), (-.009 if x > 0 else -.003, .085)], .022, "metal", (x, 0, .1), bevel=.002); box((.012, .024, .02), (x * .94, 0, .187), "rubber", .004)

@asset
def push_plate():
    """Wall or console push button: steel plate, separate cap (push_cap)."""
    prism(rounded(.13, .13, .01), .008, "metal", bevel=.002, rot=(90, 0, 0)); [cyl(.006, .004, (x, y, .005), "metal_dark", seg=12, bevel=0) for x in (-.05, .05) for y in (-.05, .05)]; lathe([(.036, .004), (.038, .012), (.033, .014), (.031, .006)], "metal_dark", seg=36)
@asset
def push_cap(): lathe([(.0305, 0), (.0305, .016), (.028, .0185), (.0001, .019)], "red", seg=36)

@asset
def emdash_bin():
    lathe([(.17, 0), (.18, .006), (.215, .56), (.222, .565), (.216, .57), (.205, .56), (.17, .3), (.0001, .3)], "metal_dark", seg=40)
    for i in range(40): a, r = R.uniform(0, TAU), R.uniform(0, .13); box((.26, .034, .02), (math.cos(a) * r, math.sin(a) * r, R.uniform(.42, .66) - r * .5), "black", .002, 1, rot=(R.uniform(-60, 60), R.uniform(-70, 70), R.uniform(0, 360)))
    for x, y in ((.42, -.12), (.36, -.3), (-.38, -.26), (.1, -.42)): box((.26, .034, .02), (x, y, .01), "black", .002, 1, rot=(0, 0, R.uniform(0, 180)))

@asset
def cake():
    """A lemon drizzle loaf on a slate."""
    from kit import _add
    from mathutils import noise as N
    box((.44, .26, .014), (0, 0, .007), "black", .003); prof = [(-.066, 0), (.066, 0), (.076, .06), (.079, .085), (.07, .108), (.045, .126), (.015, .134), (-.02, .132), (-.05, .122), (-.072, .104), (-.079, .083), (-.076, .058)]
    def loaf(m, grow, lo, hi, z0):
        bm = bmesh.new(); rings = []
        for i in range(41):
            x = lo + (hi - lo) * i / 40; e = min(1, min(i, 40 - i) / 3 + .72); ring = []
            for (y, z) in [(prof[k % 12][0] + (prof[(k + 1) % 12][0] - prof[k % 12][0]) * f, prof[k % 12][1] + (prof[(k + 1) % 12][1] - prof[k % 12][1]) * f) for k in range(12) for f in (0, .33, .66)]:
                v = Vector((x, y * e * (1 + grow), z * (e * .3 + .7) * (1 + grow))); v += Vector((0, y, z)).normalized() * (N.noise(v * 38) * .0035 + N.noise(v * 120) * .0015)
                if z0: drip = z0 + .022 * N.noise(Vector((x * 34, 1 if y > 0 else 9, 0))) ; v.z = max(v.z, drip)
                ring.append(bm.verts.new(v))
            rings.append(ring)
        for a, b in zip(rings, rings[1:]): [bm.faces.new((a[k], a[(k + 1) % 36], b[(k + 1) % 36], b[k])) for k in range(36)]
        bm.faces.new(rings[0][::-1]); bm.faces.new(rings[-1]); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); _add(bm, m, (0, 0, .015))
    loaf("cake", 0, -.15, .15, 0); loaf("icing", .035, -.146, .146, .088)
    for i in range(4): cyl(.024, .004, (-.09 + i * .06, .004 * (-1) ** i, .157), "lemon", rot=(9 * (-1) ** i, 7, 0), seg=28, bevel=.001); cyl(.02, .0046, (-.09 + i * .06, .004 * (-1) ** i, .1572), "icing", rot=(9 * (-1) ** i, 7, 0), seg=28, bevel=0)

@asset
def sam_far():
    """A low-detail Sam at a low-detail desk, drawn thousands of times. Needs .work/sam_low.blend from human.py."""
    from kit import _parts
    f = os.path.join(os.path.dirname(os.path.abspath(__file__)), "../../.work/sam_low.blend")
    with bpy.data.libraries.load(f) as (a, b): b.objects = a.objects
    o = b.objects[0]; bpy.context.collection.objects.link(o)
    for i, m in enumerate(o.data.materials): o.data.materials[i] = mat(next(v for k, v in dict(suit="hoodie", shoe="black", hair="hair", short="hair", brow="hair").items() if k in m.name) if any(k in m.name for k in ("suit", "shoe", "hair", "short", "brow")) else "skin")
    _parts.append(o); box((.46, .46, .07), (0, .06, .42), "fabric", 0); box((.44, .05, .55), (0, .34, .55), "fabric", 0, base=True); box((.06, .06, .4), (0, .06, 0), "black", 0, base=True)
    box((1.6, .8, .04), (0, -.72, .72), "wood", 0); [box((.05, .7, .7), (x, -.72, 0), "metal_dark", 0, base=True) for x in (-.74, .74)]; box((.6, .04, .36), (0, -.95, .9), "black", 0, base=True); panel(.57, .32, (0, -.928, 1.08), "screen", rot=(0, 0, 180)); box((1.7, .05, 1.25), (0, -1.2, 0), "fabric", 0, base=True)

if __name__ == "__main__":
    args = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    names = [a for a in args if not a.startswith("--")] or list(A)
    A["sam_dot"] = A["sam_far"]; reset()
    for n in names: R.seed("sam_far" if n == "sam_dot" else n); A[n](); export(n, {"sam_far": .22, "sam_dot": .04}.get(n)); print(f"{n:16s} {MADE[n][1]:6d} tris", flush=True)
    if "--sheet" in args:
        import sheet; sheet.render(MADE, os.environ.get("SHEET", "/tmp/sheet.png"))
