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
    """1.2 x .6, set flush into the ceiling grid: a thin white rim and a bright diffuser with a faint seam."""
    for y in (-.29, .29): box((1.2, .02, .016), (0, y, -.006), "white", .002)
    for x in (-.59, .59): box((.02, .6, .016), (x, 0, -.006), "white", .002)
    bm = bmesh.new()
    bm.faces.new([bm.verts.new(v) for v in ((-.58, -.28, -.004), (-.58, .28, -.004), (.58, .28, -.004), (.58, -.28, -.004))])
    from kit import _add
    _add(bm, "light"); box((.004, .56, .003), (0, 0, -.006), "white", 0)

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

# ------------------------------------------------------------------ version 2: the other floors
@asset
def telephone():
    """An office desk telephone; the handset is separate (telephone_handset) so that it can be lifted."""
    prism([(-.09, 0), (.09, 0), (.09, .075), (-.09, .035)], .2, "black", rot=(0, 0, 90), bevel=.008, seg=3)
    for r in range(4):
        for c in range(3): box((.018, .014, .008), (.012 + c * .026, -.052 + r * .024, .047 + r * .0052), "beige", .002, 1, rot=(12.5, 0, 0))
    panel(.075, .03, (.038, .046, .0735), "led_green", rot=(-77, 0, 0)); box((.055, .19, .012), (-.062, 0, .058), "black", .004, rot=(12.5, 0, 0)); box((.012, .02, .006), (.085, .07, .072), "led_red", .002)
    tube([(-.09, -.06, .03), (-.13, -.08, .012), (-.12, .02, .01), (-.1, .09, .012), (-.09, .07, .03)], .004, "black", seg=8)

@asset
def telephone_handset():
    tube([(0, -.075, .012), (0, -.045, .024), (0, .045, .024), (0, .075, .012)], .013, "black", seg=14); [lathe([(.0001, 0), (.024, .001), (.027, .008), (.024, .02), (.0001, .022)], "black", (0, y, -.004), seg=24) for y in (-.082, .082)]

@asset
def conveyor():
    """Two metres of belt that runs along X."""
    box((2, .62, .02), (0, 0, .8), "rubber", .002); box((2, .6, .02), (0, 0, .66), "rubber", .002)
    for y in (-.34, .34): box((2, .05, .19), (0, y, .74), "metal", .008); box((2, .02, .03), (0, y * 1.09, .74), "yellow", .003)
    for i in range(10): cyl(.055, .6, (-.9 + i * .2, 0, .73), "metal_dark", rot=(90, 0, 0), seg=20)
    for x in (-.8, .8):
        for y in (-.3, .3): box((.05, .05, .66), (x, y, 0), "metal_dark", .004, base=True); cyl(.045, .02, (x, y, .01), "rubber")
        box((.03, .56, .03), (x, 0, .2), "metal_dark")

@asset
def track():
    """Two metres of railway along Y."""
    for i in range(4): box((1.5, .2, .1), (0, -.75 + i * .5, .03), "wood_dark", .012)
    for x in (-.45, .45): box((.1, 2, .02), (x, 0, .09), "metal_dark", .003); box((.022, 2, .07), (x, 0, .13), "metal_dark", .002); box((.05, 2, .025), (x, 0, .172), "metal", .006, 3)

@asset
def trolley():
    """A small tram. It comes towards you along its front."""
    prism(rounded(1.5, 2.3, .22, 8), 2.6, "red", (0, 0, 1.5), bevel=.03, seg=3); box((1.56, 2.66, .12), (0, 0, .42), "metal_dark", .02); box((1.54, 2.64, .1), (0, 0, 1.22), "beige", .01)
    for y in (-1.31, 1.31): box((1.12, .02, .74), (0, y, 1.86), "glass", .01); box((1.18, .016, .8), (0, y * .997, 1.86), "metal", .02); [cyl(.1, .06, (x, y, .86), "light", rot=(90, 0, 0), seg=24) for x in (-.5, .5)]; [cyl(.125, .04, (x, y * .997, .86), "metal", rot=(90, 0, 0), seg=24) for x in (-.5, .5)]
    for x in (-.755, .755): [box((.02, .66, .7), (x, -.82 + i * .82, 1.88), "glass", .006) for i in range(3)]
    for x in (-.45, .45): [cyl(.2, .08, (x, y, .38), "metal_dark", rot=(0, 90, 0), seg=28) for y in (-.8, .8)]
    box((1.1, 1.8, .1), (0, 0, 2.68), "metal", .03); box((.9, .1, .22), (0, -1.36, .5), "metal_dark", .02)

@asset
def lever_base():
    box((.5, .34, .06), (0, 0, 0), "metal_dark", .01, base=True); [box((.03, .3, .34), (x, 0, .06), "metal", .008, base=True) for x in (-.09, .09)]; cyl(.03, .24, (0, 0, .3), "metal_dark", rot=(0, 90, 0))

@asset
def lever_arm():
    """Pivot at the bottom."""
    box((.05, .025, .86), (0, 0, 0), "metal", .006, base=True); cyl(.026, .22, (0, 0, .92), "red", bevel=.01, seg=24); tube([(0, -.05, .78), (0, -.075, .86), (0, -.06, 1.0)], .006, "metal", seg=8)

@asset
def flight_case():
    """Nigel."""
    box((.52, .3, .36), (0, 0, .02), "black", .012, 3, base=True)
    for x in (-.26, .26):
        for y in (-.15, .15): box((.022, .022, .36), (x, y, .02), "metal", .004, base=True)
        for z in (.025, .375): box((.022, .31, .022), (x, 0, z), "metal", .004)
    for y in (-.15, .15): [box((.53, .022, .022), (0, y, z), "metal", .004) for z in (.025, .26, .375)]
    [ball(.022, (x, y, z), "metal", seg=12) for x in (-.26, .26) for y in (-.15, .15) for z in (.025, .375)]; [box((.05, .012, .07), (x, -.158, .262), "metal", .004) for x in (-.15, .15)]
    tube([(-.08, 0, .385), (-.07, 0, .43), (.07, 0, .43), (.08, 0, .385)], .011, "rubber", seg=12); box((.17, .004, .08), (0, -.152, .15), "paper", .001); box((.02, .006, .02), (.2, -.152, .2), "led2", .002); [box((.05, .05, .02), (x, y, 0), "rubber", .004, base=True) for x in (-.2, .2) for y in (-.1, .1)]

@asset
def balloon():
    n = 40; lathe([(max(.0001, .53 * math.sin(a) * (1 - .2 * (math.cos(a) + 1) / 2) * (1 - .12 * max(0, math.cos(a)) ** 2)), .66 - .66 * math.cos(a) * (1 if math.cos(a) > 0 else .8)) for a in (math.pi * i / n for i in range(n + 1))], "red", seg=72); lathe([(.0001, -.03), (.035, -.032), (.02, -.005), (.05, .02)], "red", seg=20)

@asset
def headset():
    prism(rounded(.19, .11, .035), .08, "black", (0, -.06, 0), bevel=.02, seg=4); [cyl(.02, .004, (x, -.102, .012), "metal_dark", rot=(90, 0, 0), seg=20) for x in (-.05, .05)]; box((.06, .003, .004), (0, -.101, -.028), "led", .001)
    tube([(-.095, -.03, 0), (-.105, .05, .01), (0, .125, .02), (.105, .05, .01), (.095, -.03, 0)], .012, "fabric", seg=8)

@asset
def plate(): lathe([(.0001, .004), (.05, .003), (.08, .005), (.125, .018), (.128, .021), (.125, .023), (.08, .011), (.0001, .009)], "ceramic", seg=48)

@asset
def dishwasher():
    [box(s, p, "white", .008, 3) for s, p in (((.6, .02, .84), (0, .29, .43)), ((.02, .6, .84), (-.29, 0, .43)), ((.02, .6, .84), (.29, 0, .43)), ((.6, .6, .03), (0, 0, .84)), ((.6, .6, .08), (0, 0, .04)))]
    box((.55, .56, .72), (0, .01, .46), "metal", .001) if False else None; box((.56, .02, .72), (0, .275, .46), "metal", .002); [box((.006, .55, .72), (x, 0, .46), "metal", .001) for x in (-.277, .277)]
    box((.6, .03, .1), (0, -.3, .79), "black", .008); box((.58, .7, .025), (0, -.63, .1), "white", .008); box((.5, .56, .01), (0, -.6, .118), "metal", .002)
    for z, y in ((.2, -.42), (.52, -.02)):
        for i in range(9): tube([(-.24 + i * .06, y - .25, z), (-.24 + i * .06, y + .25, z)], .0028, "metal", seg=6, smooth=0); [tube([(-.24 + i * .06, y - .2 + k * .1, z), (-.24 + i * .06, y - .2 + k * .1, z + .07)], .0024, "metal", seg=6, smooth=0) for k in range(5)]
        for yy in (-.25, 0, .25): tube([(-.25, y + yy, z), (.25, y + yy, z)], .0032, "metal", seg=6, smooth=0)

@asset
def sink_unit():
    """A kitchen run: two metres of cupboards with a sink and a tap."""
    box((2.4, .58, .84), (0, .01, .04), "white", .004, base=True); box((2.4, .54, .08), (0, .03, 0), "black", .002, base=True)
    for i in range(4): box((.59, .02, .76), (-.9 + i * .6, -.29, .47), "white", .006, 3); box((.16, .02, .012), (-.9 + i * .6, -.31, .8), "metal", .004)
    [box(s, p, "stone", .006) for s, p in (((.7, .62, .04), (-.85, 0, .9)), ((1.1, .62, .04), (.65, 0, .9)), ((.6, .1, .04), (-.2, -.26, .9)), ((.6, .14, .04), (-.2, .24, .9)))]
    [box(s, p, "metal", .004) for s, p in (((.6, .012, .2), (-.2, -.206, .82)), ((.6, .012, .2), (-.2, .166, .82)), ((.012, .38, .2), (-.494, -.02, .82)), ((.012, .38, .2), (.094, -.02, .82)), ((.6, .38, .01), (-.2, -.02, .725)))]
    tube([(-.2, .23, .92), (-.2, .23, 1.16), (-.2, .17, 1.25), (-.2, .08, 1.24), (-.2, .05, 1.17)], .014, "metal", seg=14); [cyl(.02, .03, (x, .23, .935), "metal") for x in (-.3, -.1)]

@asset
def sand_pit():
    """Three by three metres, with sand that somebody has already played in."""
    from kit import _add
    from mathutils import noise as N
    bm = bmesh.new(); n = 60; g = [[bm.verts.new((-1.5 + 3 * i / n, -1.5 + 3 * j / n, .2 + .05 * N.noise(Vector((i * .09, j * .09, 0))) + .02 * N.noise(Vector((i * .3, j * .3, 4))))) for i in range(n + 1)] for j in range(n + 1)]
    for j in range(n):
        for i in range(n): bm.faces.new((g[j][i], g[j][i + 1], g[j + 1][i + 1], g[j + 1][i]))
    _add(bm, "f_sand", (0, 0, 0))
    for a in range(4): box((3.3, .16, .3), (0 if a % 2 == 0 else (1.57 if a == 1 else -1.57), 0 if a % 2 else (1.57 if a == 0 else -1.57), .15), "wood", .015, 3, rot=(0, 0, 90 * (a % 2)))

def _tower(x, y, r, h):
    lathe([(r * 1.12, 0), (r, h), (r * .9, h + .001), (.0001, h)], "f_sand", (x, y, 0), seg=28); [box((r * .42, r * .3, r * .4), (x + math.cos(TAU * i / 6) * r * .82, y + math.sin(TAU * i / 6) * r * .82, h), "f_sand", .008, 2, rot=(0, 0, 360 * i / 6 + 90), base=True) for i in range(6)]

@asset
def castle_one(): _tower(0, 0, .12, .24)

@asset
def castle_two():
    [_tower(x, y, .1, .2) for x in (-.3, .3) for y in (-.25, .25)]; [box((.44, .1, .12), (0, y, 0), "f_sand", .012, base=True) for y in (-.25, .25)]; [box((.1, .34, .12), (x, 0, 0), "f_sand", .012, base=True) for x in (-.3, .3)]

@asset
def castle_flag(): cyl(.004, .34, (0, 0, .17), "wood", seg=10, bevel=0); prism([(0, 0), (.15, .045), (0, .09)], .003, "red", (.003, 0, .24), bevel=0)

@asset
def neuron():
    """A thought. The bulb is separate (neuron_bulb) so that it can be lit."""
    tube([(0, 0, .13), (0, 0, 2.4)], .004, "black", seg=6, smooth=0); lathe([(.03, .09), (.034, .1), (.03, .15), (.008, .16)], "brass", seg=24)
    for i in range(9): a = TAU * i / 9; tube([(math.cos(a) * .115, math.sin(a) * .115, .02), (math.cos(a) * .2, math.sin(a) * .2, -.03 + .05 * math.sin(i * 2.1)), (math.cos(a + .3) * .31, math.sin(a + .3) * .31, .05 * math.cos(i * 1.7))], .004, "brass", seg=6, radii=[.007, .004, .0015])

@asset
def neuron_bulb():
    """A glowing filament inside a glass globe. The filament is the first material, which is the one the story brightens."""
    ball(.028, (0, 0, .02), "led2", seg=20)
    for i in range(7): a = TAU * i / 7; tube([(0, 0, .02), (math.cos(a) * .045, math.sin(a) * .045, .045 * math.sin(i * 2.3)), (math.cos(a + .6) * .082, math.sin(a + .6) * .082, .05 * math.cos(i * 1.9))], .0035, "led2", seg=6, radii=[.006, .0035, .0018])
    ball(.12, (0, 0, 0), "glass", seg=36)

@asset
def dial_plate(): prism(rounded(.3, .36, .02), .02, "metal", (0, .01, 0), bevel=.004); [box((.004, .004, .024), (math.sin(math.radians(-130 + i * 26)) * .1, -.002, math.cos(math.radians(-130 + i * 26)) * .1 + .03), "black", 0, rot=(0, -130 + i * 26, 0)) for i in range(11)]

@asset
def dial_knob(): cyl(.062, .045, (0, -.022, 0), "black", rot=(90, 0, 0), seg=40, bevel=.006); box((.008, .006, .045), (0, -.046, .032), "white", .001)

@asset
def lectern():
    box((.5, .4, .05), (0, 0, 0), "wood_dark", .01, base=True); prism([(-.19, .05), (.19, .05), (.23, 1.02), (-.23, 1.02)], .3, "wood_dark", bevel=.01); box((.62, .46, .04), (0, -.02, 1.07), "wood", .01, 3, rot=(14, 0, 0)); box((.62, .03, .05), (0, -.24, 1.03), "wood", .008)
    tube([(.2, .1, 1.1), (.2, .06, 1.28), (.16, -.06, 1.38)], .006, "black", seg=8); ball(.022, (.155, -.075, 1.385), "black", (1, 1.5, 1), seg=16)

@asset
def theatre_seat():
    box((.52, .1, .6), (0, .2, .42), "w_velvet", .04, 4, rot=(-8, 0, 0), base=True); box((.48, .46, .12), (0, -.03, .42), "w_velvet", .045, 4); [box((.06, .5, .62), (x, .02, 0), "wood_dark", .015, 3, base=True) for x in (-.29, .29)]

@asset
def curtain():
    """Two metres wide, five tall. Gathers in thirteen folds."""
    from kit import _add
    bm = bmesh.new(); n, m = 130, 10; g = [[bm.verts.new((-1 + 2 * i / n, .09 * math.sin(i / n * TAU * 6.5) * (1 - .35 * j / m) + .02 * math.sin(i * .9), 5 * j / m)) for i in range(n + 1)] for j in range(m + 1)]
    for j in range(m):
        for i in range(n): bm.faces.new((g[j][i], g[j][i + 1], g[j + 1][i + 1], g[j + 1][i]))
    _add(bm, "w_velvet", (0, 0, 0))

@asset
def ticket_machine():
    box((.44, .36, 1.45), (0, 0, 0), "green", .03, 4, base=True); panel(.34, .24, (0, -.185, 1.16), "screen"); box((.36, .01, .26), (0, -.178, 1.16), "black", .005); box((.16, .03, .03), (0, -.19, .86), "metal_dark", .006); box((.1, .12, .002), (0, -.24, .855), "paper", 0, rot=(18, 0, 0)); cyl(.03, .02, (.12, -.19, .95), "red", rot=(90, 0, 0))

@asset
def solar_panel():
    """Two by four metres; you can stand on it."""
    box((2, 4, .05), (0, 0, 0), "metal_dark", .008)
    for i in range(4):
        for j in range(8): box((.47, .47, .012), (-.735 + i * .49, -1.715 + j * .49, .03), "solar", .004, 1)
    box((2.06, .05, .08), (0, -2, 0), "metal", .008); box((2.06, .05, .08), (0, 2, 0), "metal", .008); [box((.05, 4.04, .08), (x, 0, 0), "metal", .008) for x in (-1.01, 1.01)]; cyl(.06, 1.4, (0, 0, -.7), "metal"); box((.3, 3.4, .06), (0, 0, -.06), "metal")

@asset
def truss():
    """Two metres of space-station girder along Y."""
    c = [(-.3, -.3), (.3, -.3), (.3, .3), (-.3, .3)]
    for x, z in c: tube([(x, -1, z), (x, 1, z)], .025, "metal", seg=10, smooth=0)
    for k in range(5): y = -1 + k * .5; [tube([(c[i][0], y, c[i][1]), (c[(i + 1) % 4][0], y, c[(i + 1) % 4][1])], .016, "metal", seg=8, smooth=0) for i in range(4)]
    for k in range(4): y = -1 + k * .5; [tube([(c[i][0], y, c[i][1]), (c[(i + 1) % 4][0], y + .5, c[(i + 1) % 4][1])], .011, "metal", seg=6, smooth=0) for i in range(4)]

@asset
def space_module():
    """A walk-on container for servers: four by two and a half metres of deck."""
    box((4, 2.6, .3), (0, 0, -.3), "white", .03, 3, base=True); box((3.9, 2.5, .02), (0, 0, 0), "f_antislip", .003); [box((4.04, .06, .12), (0, y, -.08), "yellow", .01) for y in (-1.3, 1.3)]; [box((.06, 2.64, .12), (x, 0, -.08), "yellow", .01) for x in (-2, 2)]
    for x in (-1.5, 0, 1.5): cyl(.3, .5, (x, 0, -.55), "gold", seg=28, bevel=.02)

@asset
def reactor():
    """The vessel. Three metres across, five tall."""
    lathe([(1.6, 0), (1.6, .3), (1.35, .4), (1.35, 3.4), (1.5, 3.5), (1.5, 3.8), (1.2, 4.3), (.7, 4.6), (.0001, 4.7)], "metal", seg=64); [lathe([(1.36, z), (1.44, z + .02), (1.44, z + .14), (1.36, z + .16)], "metal_dark", seg=64) for z in (.8, 1.7, 2.6)]
    for i in range(20): a = TAU * i / 20; cyl(.045, .12, (math.cos(a) * 1.42, math.sin(a) * 1.42, 3.86), "metal_dark", seg=6, bevel=.004)
    for i in range(7): a = TAU * i / 7; cyl(.07, .9, (math.cos(a) * .5, math.sin(a) * .5, 4.9), "brass", seg=20)
    for a in (40, 140, 220, 320): c, s = math.cos(math.radians(a)), math.sin(math.radians(a)); tube([(c * 1.3, s * 1.3, 2.9), (c * 2.1, s * 2.1, 2.9), (c * 2.4, s * 2.4, 2.4), (c * 2.4, s * 2.4, .1)], .17, "metal", seg=20); [cyl(.23, .06, (c * 2.4, s * 2.4, z), "metal_dark", seg=24) for z in (.1, 1.5)]

@asset
def reactor_window(): cyl(.34, .08, (0, 0, 0), "metal_dark", rot=(90, 0, 0), seg=36); cyl(.27, .1, (0, 0, 0), "led", rot=(90, 0, 0), seg=36)

@asset
def control_desk():
    """Two metres of 1970s control room."""
    prism([(-.45, 0), (.4, 0), (.4, 1.35), (.28, 1.35), (.12, .92), (-.45, .8)], 2, "w_green", rot=(0, 0, 90), bevel=.012, seg=3)
    for i in range(6): cyl(.075, .02, (-.82 + i * .33, .2, 1.13), "white", rot=(70, 0, 0), seg=28); cyl(.085, .014, (-.82 + i * .33, .204, 1.128), "black", rot=(70, 0, 0), seg=28); box((.004, .006, .06), (-.82 + i * .33, .187, 1.14), "red", 0, rot=(-20, 24 * (i - 2), 0))
    R.seed(5)
    for i in range(16): box((.03, .03, .012), (-.9 + i * .12, .03, .905), R.choice(("led_red", "led_green", "led2", "beige")), .003, rot=(12, 0, 0))

@asset
def toggle_base(): prism(rounded(.16, .24, .015), .02, "metal", bevel=.003, rot=(90, 0, 0)); lathe([(.05, .01), (.05, .03), (.03, .04), (.0001, .04)], "metal_dark", seg=28)

@asset
def toggle_arm(): tube([(0, 0, 0), (0, 0, .13)], .012, "metal", seg=14, smooth=0); ball(.03, (0, 0, .145), "red", seg=24)

@asset
def stopwatch():
    lathe([(.0001, 0), (.035, 0), (.04, .004), (.04, .014), (.036, .018), (.0001, .018)], "metal", seg=48); lathe([(.0001, .0181), (.033, .0185), (.0001, .0186)], "white", seg=48); box((.0014, .026, .001), (0, .01, .0195), "red", 0); cyl(.007, .014, (0, .046, .009), "metal", rot=(90, 0, 0), seg=16); cyl(.01, .008, (0, .056, .009), "red", rot=(90, 0, 0), seg=16)
    for i in range(12): a = TAU * i / 12; box((.0014, .005, .0006), (math.sin(a) * .028, math.cos(a) * .028, .0192), "black", 0, rot=(0, 0, -math.degrees(a)))

@asset
def cheque(): box((1.1, .012, .5), (0, .008, .25), "paper", .002); panel(1.08, .48, (0, .001, .25), "art")

@asset
def nameplate(): prism(rounded(.42, .13, .012), .01, "brass", bevel=.002); panel(.38, .1, (0, -.0056, 0), "art")

@asset
def bench_judge():
    box((3.4, 1, 1.25), (0, 0, 0), "wood_dark", .02, 3, base=True); box((3.6, 1.15, .07), (0, 0, 1.28), "wood", .015, 3); [box((.72, .03, .8), (-1.3 + i * .867, -.505, .62), "wood", .012) for i in range(4)]; lathe([(.035, 0), (.06, .01), (.055, .025), (.0001, .03)], "wood", (.9, -.2, 1.315), seg=24); cyl(.03, .1, (.72, -.25, 1.35), "wood", rot=(0, 90, 20), seg=20, bevel=.006); cyl(.009, .24, (.62, -.29, 1.35), "wood", rot=(0, 90, 20), seg=12)

@asset
def bridge_tower():
    """Clifton-ish: a stone arch, twelve metres high, that a road goes through."""
    for x in (-2.6, 2.6): prism([(-1.1, 0), (1.1, 0), (.8, 10.4), (-.8, 10.4)], 2.4, "stone", (x, 0, 0), bevel=.05); box((2.5, 2.8, .5), (x, 0, 0), "stone", .05, base=True); [box((2, 2.6, .18), (x, 0, z), "stone", .03) for z in (4, 7.6)]
    box((7.2, 2.2, 1.7), (0, 0, 10.3), "stone", .05, base=True); box((7.8, 2.8, .4), (0, 0, 12), "stone", .06, base=True); box((7.4, 2.4, .3), (0, 0, 8.1), "stone", .04)
    lathe([(1.8, 0), (1.8, 1.2), (1.6, 1.2), (1.6, 0)], "stone", (0, 0, 8.3), seg=32, rot=(90, 0, 0)) if False else None

@asset
def bridge_deck():
    """Four metres of roadway along Y, with its railings."""
    box((3.4, 4, .12), (0, 0, -.06), "wood_dark", .004)
    for i in range(16): box((3.36, .21, .02), (0, -1.875 + i * .25, .008), "wood", .006, 1)
    for x in (-1.75, 1.75):
        box((.12, 4, .4), (x, 0, -.2), "metal", .008); box((.07, 4, .05), (x, 0, 1.15), "metal", .008); box((.04, 4, .04), (x, 0, .16), "metal", .004); [box((.022, .022, 1.02), (x, -1.9 + i * .2, .13), "metal", .002, 1, base=True) for i in range(20)]
    [box((3.6, .14, .3), (0, y, -.25), "metal", .008) for y in (-1.3, 0, 1.3)]

@asset
def toll_booth():
    box((1.3, 1.3, 1), (0, 0, 0), "w_green", .01, base=True); box((1.6, 1.6, .1), (0, 0, 2.3), "w_green", .02, base=True); lathe([(1.05, 0), (.5, .4), (.0001, .55)], "metal_dark", (0, 0, 2.4), seg=4, rot=(0, 0, 45)); [box((.08, .08, 1.35), (x, y, 1), "white", .008, base=True) for x in (-.6, .6) for y in (-.6, .6)]; box((1.4, .3, .05), (0, -.75, 1), "wood", .01)

@asset
def robot():
    """The home robot, standing, arms by its sides."""
    [cyl(.055, .14, (x, 0, .06), "white", seg=24, rot=(90, 0, 0)) for x in (-.11, .11)]; [box((.1, .24, .07), (x, -.03, .01), "black", .025, 4, base=True) for x in (-.11, .11)]
    for x in (-.11, .11): tube([(x, .01, .08), (x, .015, .45), (x * .95, 0, .84)], .05, "white", seg=18, radii=[.045, .055, .075]); ball(.058, (x, -.005, .46), "metal_dark", seg=20)
    box((.3, .19, .15), (0, 0, .85), "metal_dark", .05, 5); box((.4, .24, .44), (0, 0, 1.15), "white", .09, 6); box((.18, .02, .06), (0, -.121, 1.2), "led", .01, 3); cyl(.045, .1, (0, 0, 1.41), "metal_dark")
    ball(.115, (0, 0, 1.55), "white", (1, 1.08, 1.25), seg=32); ball(.108, (0, -.024, 1.555), "black", (.98, 1.05, 1.05), seg=32)
    for x in (-1, 1): ball(.068, (x * .245, 0, 1.3), "metal_dark", seg=20); tube([(x * .25, 0, 1.29), (x * .285, 0, 1.05), (x * .29, -.03, .82)], .04, "white", seg=16, radii=[.052, .042, .036]); ball(.044, (x * .286, 0, 1.05), "metal_dark", seg=16); box((.05, .08, .1), (x * .29, -.035, .77), "metal_dark", .018, 3); [tube([(x * .29 + dx, -.04, .73), (x * .29 + dx, -.05, .68), (x * .285 + dx, -.062, .645)], .009, "metal_dark", seg=8) for dx in (-.018, 0, .018)]

@asset
def robot_hand():
    """What you see when you are the robot. Pivot at the wrist, reaching along the front."""
    cyl(.045, .26, (0, .16, 0), "white", rot=(90, 0, 0), seg=28, bevel=.01); box((.1, .11, .045), (0, -.02, 0), "metal_dark", .015, 4); box((.085, .09, .008), (0, -.02, .026), "white", .003)
    for i, x in enumerate((-.036, -.012, .012, .036)): tube([(x, -.07, 0), (x, -.12, .012), (x, -.16, -.004)], .009, "metal_dark", seg=12, radii=[.011, .009, .007]); ball(.0115, (x, -.12, .012), "metal", seg=12)
    tube([(.05, 0, -.005), (.08, -.04, -.01), (.07, -.09, -.014)], .01, "metal_dark", seg=12)

@asset
def gpu_tray(): box((.44, .7, .06), (0, 0, .03), "metal", .004); [box((.09, .25, .03), (-.15 + i * .1, y, .07), "black", .003) for i in range(4) for y in (-.16, .16)]; box((.44, .01, .06), (0, -.355, .03), "black", .003); [box((.01, .004, .01), (-.18 + i * .03, -.361, .03), "led_green", 0) for i in range(6)]

@asset
def owl():
    """A family of these is the last thing you lose."""
    ball(.16, (0, 0, .2), "green", (1, .9, 1.25), seg=32); ball(.1, (0, -.09, .17), "lemon", (.95, .6, 1.1), seg=28); [ball(.058, (x, -.115, .315), "white", (1, .5, 1), seg=24) for x in (-.055, .055)]; [ball(.03, (x, -.142, .31), "black", (1, .5, 1), seg=20) for x in (-.05, .05)]; prism([(-.022, 0), (.022, 0), (0, -.035)], .04, "yellow", (0, -.16, .285)); [ball(.06, (x, 0, .2), "green", (.4, .9, 1.6), seg=20, rot=(0, 12 * (1 if x > 0 else -1), 0)) for x in (-.16, .16)]; [box((.03, .06, .015), (x, -.06, 0), "yellow", .005, base=True) for x in (-.05, .05)]

@asset
def fountain():
    lathe([(2, 0), (2, .42), (1.94, .46), (1.8, .46), (1.76, .4), (1.76, .16), (.0001, .16)], "marble", seg=72); lathe([(.34, .16), (.3, .3), (.16, .5), (.13, 1.05), (.2, 1.16), (.95, 1.34), (1, 1.42), (.94, 1.42), (.2, 1.26), (.0001, 1.25)], "marble", seg=56); lathe([(.1, 1.25), (.09, 1.75), (.14, 1.82), (.5, 1.93), (.53, 1.99), (.48, 1.99), (.1, 1.9), (.0001, 1.89)], "marble", seg=48); ball(.13, (0, 0, 2.08), "gold", seg=28)

@asset
def fountain_water():
    lathe([(.0001, .37), (1.77, .37)], "water", seg=64); lathe([(.0001, 1.4), (.94, 1.4)], "water", seg=48); lathe([(.0001, 1.975), (.49, 1.975)], "water", seg=40)

@asset
def cutout():
    """A cardboard person. The picture goes on the front."""
    box((.7, .012, 1.75), (0, .008, .02), "cardboard", .002, 1, base=True); panel(.69, 1.73, (0, .001, .895), "art"); prism([(0, 0), (.36, 0), (0, .9)], .012, "cardboard", (0, .02, .02), rot=(0, 0, 90)); box((.5, .3, .015), (0, .1, 0), "cardboard", .002, 1, base=True)

@asset
def book():
    """Lies flat, cover up, the spine to the left of a reader."""
    box((.155, .225, .034), (.002, 0, .02), "paper", .002); box((.166, .24, .004), (0, 0, .0375), "art", .001, 1); box((.166, .24, .004), (0, 0, .002), "cardboard", .001, 1); box((.005, .24, .036), (-.081, 0, .02), "cardboard", .002, 1); panel(.164, .238, (0, 0, .0402), "art", rot=(-90, 0, 0))

@asset
def book_scanner():
    """The end of every book. Its mouth is on the front."""
    box((2.2, 1.3, .9), (0, 0, 0), "metal_dark", .04, 4, base=True); box((2.2, 1.3, .8), (0, 0, 1.24), "metal_dark", .04, 4, base=True); box((2.1, 1, .36), (0, .1, .89), "black", .004, base=True); [box((.14, 1.3, .36), (x, 0, .89), "metal_dark", .01, base=True) for x in (-1.03, 1.03)]
    box((1.86, .5, .04), (0, -.8, .88), "rubber", .01); [box((.04, .54, .1), (x, -.8, .88), "metal", .01) for x in (-.95, .95)]; box((1.84, .02, .05), (0, -.655, 1.2), "led_red", .004); [box((.05, .02, .32), (-.8 + i * .2, -.62, 1.07), "rubber", .004) for i in range(9)]
    for i in range(5): box((.05, .012, .05), (-.8 + i * .12, -.655, 1.8), ("led_red", "led2", "led_green", "led", "led_red")[i], .004)
    cyl(.18, .7, (.6, .2, 2.3), "metal"); cyl(.24, .06, (.6, .2, 2.62), "metal_dark")

@asset
def toy_bucket():
    lathe([(.0001, .002), (.075, .002), (.1, .17), (.108, .172), (.108, .178), (.096, .178), (.073, .01), (.0001, .01)], "red", seg=36); tube([(-.1, 0, .165), (-.07, 0, .25), (.07, 0, .25), (.1, 0, .165)], .004, "white", seg=10)

@asset
def toy_spade():
    cyl(.011, .2, (0, 0, .2), "yellow"); box((.09, .012, .11), (0, 0, .06), "yellow", .02, 4); cyl(.011, .08, (0, 0, .3), "yellow", rot=(0, 90, 0))

@asset
def coat_stand():
    cyl(.02, 1.7, (0, 0, .9), "wood_dark"); lathe([(.0001, 0), (.22, .01), (.2, .04), (.03, .07), (.0001, .08)], "wood_dark", seg=36); [tube([(0, 0, 1.68), (math.cos(a) * .12, math.sin(a) * .12, 1.66), (math.cos(a) * .17, math.sin(a) * .17, 1.74)], .01, "brass", seg=10) for a in (0, TAU / 4, TAU / 2, TAU * .75)]
    prism([(-.24, .62), (.24, .62), (.21, 1.2), (.17, 1.56), (.05, 1.62), (-.05, 1.62), (-.17, 1.56), (-.21, 1.2)], .14, "fabric", (0, -.1, 0), bevel=.05, seg=4); [tube([(s * .17, -.1, 1.52), (s * .27, -.12, 1.2), (s * .28, -.14, .9)], .05, "fabric", seg=14) for s in (-1, 1)]

@asset
def mattress(): box((1.4, 2, .24), (0, 0, 0), "white", .08, 5, base=True); [box((1.41, .01, .02), (0, y, .12), "w_blue", .003) for y in (-1.0, 1.0)]

@asset
def vent_grille(): [box((.92, .03, .05), (0, 0, z), "metal", .006) for z in (.025, .875)]; [box((.05, .03, .9), (x, 0, .45), "metal", .006) for x in (-.435, .435)]; [box((.84, .012, .05), (0, .006, .11 + i * .078), "metal", .003, rot=(35, 0, 0)) for i in range(10)]

@asset
def pendant():
    """A lampshade the size of an ambition. Hangs from the origin."""
    cyl(.012, 1.2, (0, 0, -.6), "black"); lathe([(.12, -1.2), (.7, -1.75), (.69, -1.75), (.11, -1.21)], "gold", seg=56); ball(.14, (0, 0, -1.5), "lamp", seg=24)

@asset
def robin():
    ball(.042, (0, 0, .062), "wood_dark", (.85, 1.15, .95), seg=28); ball(.034, (0, -.018, .06), "breast", (.86, .9, 1), seg=24); ball(.028, (0, -.03, .1), "wood_dark", seg=24); ball(.022, (0, -.041, .096), "breast", (1, .8, 1), seg=20); [ball(.0042, (x, -.053, .108), "black", seg=12) for x in (-.011, .011)]; cyl(.005, .016, (0, -.066, .1), "black", .0005, rot=(90, 0, 0), seg=12); box((.03, .06, .006), (0, .062, .058), "wood_dark", .003, rot=(18, 0, 0)); [tube([(x, 0, .025), (x, -.004, .004), (x, -.018, .002)], .0018, "wood", seg=6) for x in (-.012, .012)]

@asset
def pan(): lathe([(.0001, .004), (.27, .004), (.285, .02), (.285, .3), (.295, .31), (.275, .31), (.275, .02), (.0001, .016)], "metal", seg=56); lathe([(.0001, .26), (.274, .26)], "soup", seg=40); [tube([(s * .285, -.07, .24), (s * .35, -.06, .25), (s * .35, .06, .25), (s * .285, .07, .24)], .011, "metal", seg=12) for s in (-1, 1)]

# ------------------------------------------------------------------ the good office: fittings, ceilings and glass
FONT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "../../game/Assets/Fonts/Archivo-ExtraBold.ttf")

@asset
def window_big():
    """2.7 x 2.3, slim dark frame with real glass. The origin is the middle of the opening."""
    W, H = 2.7, 2.3
    for x, w in ((-W / 2 + .03, .06), (W / 2 - .03, .06), (-.42, .045), (.55, .045)): box((w, .11, H), (x, .02, 0), "black", .006)
    for z in (-H / 2 + .03, H / 2 - .03): box((W, .11, .06), (0, .02, z), "black", .006)
    box((.93, .09, .045), (-.875, .02, .48), "black", .006); box((.02, .05, .13), (-.46, -.05, .1), "metal", .006)
    box((W + .16, .27, .035), (0, -.1, -H / 2 - .015), "wood", .008, 3); box((W + .02, .2, .03), (0, .1, H / 2 + .012), "white", .003)
    for x in (-W / 2 - .012, W / 2 + .012): box((.03, .2, H + .06), (x, .1, 0), "white", .003)

@asset
def window_glass(): panel(2.6, 2.2, (0, .03, 0), "glass")

@asset
def blind():
    """A roller blind for window_big, a third of the way down. Hangs from its origin."""
    box((2.66, .085, .085), (0, 0, -.04), "black", .012, 3); box((2.56, .004, .72), (0, -.012, -.42), "linen", 0); box((2.56, .016, .028), (0, -.012, -.785), "metal", .006); tube([(1.31, -.02, -.06), (1.31, -.02, -1.25)], .0025, "white", seg=6, smooth=0); ball(.011, (1.31, -.02, -1.26), "white", seg=12)

@asset
def slats():
    """Acoustic timber slats on black felt, 1.2 x 2.7. Stands on the floor, back to the wall."""
    box((1.2, .012, 2.7), (0, 0, 0), "felt_black", 0, base=True)
    for i in range(24): box((.029, .024, 2.7), (-.575 + i * .05, -.018, 0), "wood", .003, 1, base=True)

@asset
def slats_dark():
    box((1.2, .012, 2.7), (0, 0, 0), "felt_black", 0, base=True)
    for i in range(24): box((.029, .024, 2.7), (-.575 + i * .05, -.018, 0), "wood_dark", .003, 1, base=True)

@asset
def pendant_linear():
    """A long office light on two wires, 2.4 m. The origin is on the ceiling, .9 above it."""
    box((2.4, .075, .085), (0, 0, -.9), "black", .01, 3); box((2.36, .055, .012), (0, 0, -.944), "light", .003); box((2.3, .03, .006), (0, 0, -.856), "light_dim", 0)
    for x in (-.95, .95): cyl(.0016, .86, (x, 0, -.43), "metal", seg=6, bevel=0); cyl(.03, .025, (x, 0, -.012), "white", seg=20)
    tube([(-.95, .02, -.02), (-.93, .03, -.4), (-.95, .02, -.86)], .003, "black", seg=6)

@asset
def baffles():
    """Five felt fins on wires, 3 m long. The origin is on the ceiling."""
    for i in range(5):
        y = -.8 + i * .4; prism(rounded(3, .3, .05), .04, "felt", (0, y, -.62), bevel=.008)
        for x in (-1.2, 1.2): cyl(.0014, .47, (x, y, -.235), "metal", seg=6, bevel=0)

@asset
def column():
    """A square concrete column, 3.6 tall, with somebody's bumper guards on."""
    box((.44, .44, 3.6), (0, 0, 0), "stone", .025, 2, base=True); box((.47, .47, .12), (0, 0, 0), "metal_dark", .006, base=True)
    for x in (-1, 1):
        for y in (-1, 1): box((.05, .05, 1.1), (x * .2, y * .2, .14), "black", .012, base=True)

@asset
def duct_round():
    """4 m of spiral duct along X with two collars. Hangs .3 below its origin."""
    cyl(.19, 4, (0, 0, -.34), "metal", rot=(0, 90, 0), seg=40)
    for i in range(19): cyl(.194, .014, (-1.8 + i * .2, 0, -.34), "metal", rot=(0, 90, 0), seg=28, bevel=0)
    for x in (-1.98, 1.98): cyl(.205, .05, (x, 0, -.34), "metal", rot=(0, 90, 0), seg=40)
    for x in (-1.3, 1.3): box((.03, .4, .004), (x, 0, -.137), "metal_dark", 0); [cyl(.004, .34, (x, y, -.17), "metal", seg=8, bevel=0) for y in (-.197, .197)]
    box((.5, .16, .05), (0, -.17, -.45), "metal_dark", .006, rot=(50, 0, 0)); [box((.46, .012, .012), (0, -.19 + k * .026, -.475 - k * .02), "black", 0, rot=(50, 0, 0)) for k in range(4)]

@asset
def cable_tray():
    """4 m along X of tray, and what it carries."""
    for y in (-.15, .15): box((4, .006, .06), (0, y, -.42), "metal", 0)
    for i in range(20): box((.03, .3, .004), (-1.9 + i * .2, 0, -.448), "metal", 0)
    for k, m in enumerate(("black", "felt_navy", "black", "red", "yellow", "felt_navy", "black", "white")): tube([(-2, -.1 + k * .028, -.436), (-1, -.105 + k * .029 + R.uniform(-.01, .01), -.43), (0, -.1 + k * .028, -.436), (1, -.095 + k * .027 + R.uniform(-.01, .01), -.43), (2, -.1 + k * .028, -.436)], .009, m, seg=7, smooth=3)
    for x in (-1.4, 0, 1.4): box((.03, .34, .012), (x, 0, -.456), "metal_dark", 0); [cyl(.004, .45, (x, y, -.225), "metal", seg=8, bevel=0) for y in (-.165, .165)]

@asset
def sprinklers():
    """4 m of red pipe along X with two heads."""
    cyl(.021, 4, (0, 0, -.16), "red", rot=(0, 90, 0), seg=16, bevel=0)
    for x in (-1, 1): cyl(.03, .07, (x, 0, -.16), "red", rot=(0, 90, 0), seg=16); cyl(.013, .16, (x, 0, -.24), "red", seg=12, bevel=0); cyl(.012, .05, (x, 0, -.335), "brass", seg=12); cyl(.022, .004, (x, 0, -.365), "brass", seg=16, bevel=0); cyl(.005, .16, (x + .1, 0, -.08), "metal", seg=8, bevel=0)

@asset
def smoke_alarm(): cyl(.055, .022, (0, 0, -.011), "white", seg=28); cyl(.04, .026, (0, 0, -.032), "white", .034, seg=28); ball(.0045, (.03, 0, -.046), "led_red", seg=8)

@asset
def diffuser():
    """A square ceiling vent, .6. The origin is on the ceiling."""
    box((.6, .6, .014), (0, 0, -.007), "white", .003)
    for i in range(1, 6): s = .54 - i * .09; [box((s, .008, .022), (0, k * s / 2, -.022), "white", 0, rot=(k * 32, 0, 0)) for k in (-1, 1)]; [box((.008, s, .022), (k * s / 2, 0, -.022), "white", 0, rot=(0, k * -32, 0)) for k in (-1, 1)]; box((s + .06, s + .06, .002), (0, 0, -.0145), "black" if i == 1 else "white", 0)

@asset
def downlight(): lathe([(.05, -.001), (.075, -.001), (.078, -.007), (.055, -.01), (.05, .0)], "white", seg=36); cyl(.05, .003, (0, 0, -.004), "light", seg=28, bevel=0)

@asset
def sofa():
    """Three seats, soft edges, oak legs."""
    for x in (-.85, .85):
        for y in (-.3, .3): cyl(.018, .13, (x, y, .065), "wood_dark", .024, seg=16)
    box((2.02, .84, .13), (0, 0, .195), "boucle", .05, 4)
    for i in (-1, 0, 1): box((.575, .64, .2), (i * .582, -.09, .35), "boucle", .075, 5); box((.57, .25, .46), (i * .582, .235, .62), "boucle", .1, 5, rot=(-9, 0, 0))
    for x in (-.965, .965): box((.2, .86, .46), (x, 0, .37), "boucle", .085, 5)
    box((2.02, .16, .6), (0, .37, .46), "boucle", .07, 5); box((.42, .15, .4), (-.62, .06, .62), "felt_ochre", .07, 5, rot=(-22, 8, 10)); box((.42, .15, .4), (.66, .07, .61), "felt_navy", .07, 5, rot=(-20, -6, -14))

@asset
def armchair():
    """A tub chair on a swivel."""
    cyl(.27, .018, (0, 0, .009), "black", seg=40); cyl(.025, .22, (0, 0, .12), "black", seg=20); lathe([(.05, .2), (.3, .22), (.355, .27), (.355, .36), (.33, .4), (.0001, .41)], "boucle", seg=44); ball(.3, (0, -.03, .42), "boucle", (1, 1, .28), seg=36)
    n, prof = 26, []
    for k in range(n + 1):
        a = math.radians(-32 + 244 * k / n); t = max(0, math.sin(math.pi * k / n)); prof.append((.355 * math.cos(a), .355 * math.sin(a) + .0, .47 + .13 * t ** .6))
    tube(prof, .06, "boucle", seg=18, smooth=2, radii=[.075 + .035 * math.sin(math.pi * k / n) for k in range(n + 1)])
    tube([(x, y, z - .13) for x, y, z in prof], .06, "boucle", seg=18, smooth=2, radii=[.07 + .03 * math.sin(math.pi * k / n) for k in range(n + 1)])

@asset
def low_table():
    """Two round tables that overlap."""
    for x, y, r, h, m in ((-.2, 0, .42, .36, "wood"), (.36, -.16, .28, .46, "black")):
        cyl(r, .028, (x, y, h), m, seg=56, bevel=.008)
        for k in range(3): a = TAU * k / 3 + .4; tube([(x + math.cos(a) * r * .5, y + math.sin(a) * r * .5, h), (x + math.cos(a) * r * .86, y + math.sin(a) * r * .86, .004)], .011, "black", seg=10, smooth=0)

@asset
def arc_lamp():
    cyl(.17, .035, (0, 0, .018), "stone", seg=40, bevel=.01); tube([(0, 0, .03), (0, .02, 1.2), (.1, 0, 1.75), (.5, 0, 2.02), (.95, 0, 1.92), (1.08, 0, 1.76)], .012, "brass", seg=12, smooth=10); lathe([(.03, 1.77), (.1, 1.75), (.19, 1.66), (.215, 1.56), (.208, 1.56), (.18, 1.65), (.09, 1.735), (.02, 1.755)], "black", (1.08, 0, 0), seg=44); ball(.055, (1.08, 0, 1.63), "lamp", seg=20)

@asset
def phone_booth():
    """One person, one call. 1.1 wide, 1 deep, 2.3 tall. The glass is the front."""
    W, D, H, t = 1.1, 1.0, 2.3, .07
    box((W, D, .08), (0, 0, 0), "black", .01, base=True); box((W, D, .1), (0, 0, H - .1), "white", .03, 4, base=True); box((W, t, H - .14), (0, D / 2 - t / 2, .06), "white", .02, 3, base=True)
    for x in (-1, 1): box((t, D - .02, H - .14), (x * (W / 2 - t / 2), 0, .06), "white", .02, 3, base=True); box((.012, D - .16, H - .24), (x * (W / 2 - t - .006), .02, .1), "felt_navy", 0, base=True)
    box((W - .16, .012, H - .24), (0, D / 2 - t - .006, .1), "felt_navy", 0, base=True); box((W - .14, D - .1, .01), (0, 0, .085), "felt_grey", 0); box((W - .14, D - .14, .01), (0, 0, H - .105), "felt_grey", 0)
    for i in range(7): box((.012, .016, H - .3), (-.36 + i * .12, D / 2 - t - .018, .12), "felt_navy", .004, 1, base=True)
    for x in (-1, 1): box((.035, .045, H - .2), (x * .455, -D / 2 + .03, .09), "black", .005, base=True)
    for z in (.105, H - .125): box((.94, .045, .035), (0, -D / 2 + .03, z), "black", .005)
    panel(.88, H - .28, (0, -D / 2 + .03, H / 2), "glass"); tube([(.38, -D / 2 + .005, .95), (.38, -D / 2 - .035, .95), (.38, -D / 2 - .035, 1.25), (.38, -D / 2 + .005, 1.25)], .009, "metal", seg=10, smooth=0)
    box((.78, .34, .03), (0, .22, 1.02), "wood", .008, 3); cyl(.16, .05, (.0, -.12, .68), "leather", seg=32, bevel=.015); cyl(.016, .57, (0, -.12, .38), "black", seg=14); cyl(.17, .015, (0, -.12, .1), "black", seg=32); cyl(.05, .012, (0, 0, H - .117), "light", seg=24, bevel=0); cyl(.012, .02, (.28, .3, 1.05), "red", seg=14); box((.3, .02, .2), (0, .37, 1.4), "black", .006, 2); panel(.28, .18, (0, .3585, 1.4), "screen")

@asset
def lockers():
    """Three wide, three high, 1.2 x 1.35. Somebody has labelled every one."""
    box((1.2, .42, 1.29), (0, .01, .06), "black", .004, base=True); box((1.16, .38, .06), (0, 0, 0), "black", 0, base=True); box((1.24, .46, .03), (0, 0, 1.35), "wood", .006, base=True)
    for r in range(3):
        for c in range(3):
            m = ("felt_sage", "white", "white", "felt_sage", "felt_ochre", "white", "white", "felt_sage", "white")[r * 3 + c]; x, z = -.395 + c * .395, .28 + r * .425; box((.383, .018, .412), (x, -.208, z), "enamel_" + ("sage" if m == "felt_sage" else "ochre" if m == "felt_ochre" else "white"), .004)
            cyl(.02, .012, (x + .14, -.221, z), "black", rot=(90, 0, 0), seg=20); box((.09, .003, .028), (x - .1, -.218, z + .15), "paper", 0); [box((.1, .003, .006), (x, -.2175, z - .14 - k * .016), "black", 0) for k in range(4)]

@asset
def shelf_unit():
    """An open divider: black steel, oak shelves. 2.4 x 1.7 x .36."""
    for x in (-1.18, -.4, .4, 1.18):
        for y in (-.16, .16): box((.022, .022, 1.7), (x, y, 0), "black", .002, 1, base=True)
        for z in (.1, 1.68): box((.022, .32, .022), (x, 0, z), "black", .002, 1)
    for z in (.12, .52, .92, 1.32, 1.69): box((2.38, .35, .024), (0, 0, z), "wood", .004)
    for z, x0, n in ((.532, -1.1, 9), (.932, -.3, 8), (.132, .5, 10), (1.332, .55, 6)):
        x = x0
        for i in range(n): w, h = R.uniform(.022, .05), R.uniform(.2, .29); box((w, R.uniform(.17, .22), h), (x + w / 2, R.uniform(-.02, .02), z), R.choice(["felt_sage", "felt_navy", "paper", "leather", "white", "felt_ochre", "felt_rust"]), .003, 1, base=True); x += w + .002
    for x, z in ((-.75, .932), (.0, .132)): box((.34, .26, .24), (x, 0, z), "felt_grey", .02, 3, base=True); box((.1, .012, .03), (x, -.132, z + .15), "leather", .004)
    lathe([(.0001, 0), (.05, 0), (.075, .05), (.07, .13), (.035, .19), (.03, .23), (.038, .24), (.028, .235), (.0001, .2)], "ceramic", (-.05, 0, 1.332), seg=36); lathe([(.0001, 0), (.06, 0), (.085, .06), (.06, .11), (.062, .12), (.05, .115), (.0001, .09)], "black", (.85, 0, .932), seg=36); ball(.07, (-.05, .02, .60), "brass", seg=28)

@asset
def planter():
    """A long planter, 1.6 x .36 x .42, soil in. The plants are somebody else's job."""
    box((1.6, .36, .36), (0, 0, .06), "white", .015, 3, base=True); box((1.52, .3, .06), (0, 0, 0), "black", 0, base=True); box((1.53, .29, .02), (0, 0, .42), "soil", .008); box((1.6, .36, .012), (0, 0, .4), "white", 0)
    for i in range(39): box((.02, .006, .33), (-.76 + i * .04, -.182, .075), "white", .002, 1, base=True)

@asset
def pot_big():
    lathe([(.0001, 0), (.15, 0), (.17, .02), (.215, .4), (.215, .44), (.195, .44), (.19, .4), (.0001, .39)], "white", seg=52); cyl(.19, .01, (0, 0, .4), "soil", seg=40, bevel=0)
    for i in range(36): a = TAU * i / 36; tube([(math.cos(a) * .168, math.sin(a) * .168, .03), (math.cos(a) * .214, math.sin(a) * .214, .41)], .006, "white", seg=6, smooth=0)

@asset
def wall_shelf():
    """Oak shelf with a light under it, 1.8 m, and what people keep on one."""
    box((1.8, .24, .032), (0, -.12, 0), "wood", .006); box((1.7, .02, .008), (0, -.2, -.02), "light", 0)
    for x in (-.7, .7): box((.02, .2, .02), (x, -.1, -.026), "black", .003); box((.02, .02, .16), (x, -.01, -.1), "black", .003)
    for i in range(4): lathe([(.03, 0), (.036, .004), (.04, .08), (.037, .08), (.034, .01), (.0001, .008)], ("ceramic", "felt_sage", "ceramic", "enamel_ochre")[i], (-.75 + i * .115, -.12, .016), seg=26)
    for i in range(3): cyl(.045, .15, (.08 + i * .115, -.12, .016), "glass", seg=26, base=True); cyl(.042, (.1, .06, .13)[i], (.08 + i * .115, -.12, .019), ("soil", "hay", "wood_dark")[i], seg=22, base=True); cyl(.047, .022, (.08 + i * .115, -.12, .166), "wood", seg=26, base=True)
    box((.24, .16, .2), (.68, -.12, .016), "black", .02, 3, base=True); [cyl(.03, .02, (.68 + k * .06, -.205, .1), "metal", rot=(90, 0, 0), seg=16) for k in (-1, 1)]

@asset
def fridge():
    """A drinks fridge with a glass door, .62 x .6 x 1.75."""
    box((.62, .55, 1.75), (0, .02, 0), "black", .015, 3, base=True); box((.54, .02, 1.36), (0, -.25, .3), "light_dim", 0, base=True)
    for k in range(5):
        z = .33 + k * .262; box((.53, .1, .008), (0, -.28, z), "metal", 0)
        for i in range(8): cyl(.029, .115, (-.23 + i * .066, -.29, z + .005), ("felt_sage", "felt_rust", "enamel_ochre", "metal", "felt_navy")[k], seg=18, base=True, bevel=.004); cyl(.024, .003, (-.23 + i * .066, -.29, z + .12), "metal", seg=16, bevel=0)
    for x in (-.29, .29): box((.04, .05, 1.42), (x, -.33, .27), "black", .006, base=True)
    for z in (.28, 1.68): box((.62, .05, .045), (0, -.33, z), "black", .006)
    panel(.54, 1.36, (0, -.335, .98), "glass"); box((.02, .035, .5), (.29, -.37, .95), "metal", .007); box((.62, .05, .2), (0, -.3, .06), "black", .006, base=True)

@asset
def stool():
    cyl(.17, .04, (0, 0, .72), "wood", seg=44, bevel=.012)
    for k in range(4): a = TAU * k / 4 + .78; tube([(math.cos(a) * .11, math.sin(a) * .11, .71), (math.cos(a) * .2, math.sin(a) * .2, .003)], .011, "black", seg=10, smooth=0)
    n = 28; tube([(math.cos(TAU * i / n) * .172, math.sin(TAU * i / n) * .172, .24) for i in range(n)], .007, "black", seg=8, smooth=1, closed=True)

@asset
def pendant_small(): cyl(.045, .02, (0, 0, -.01), "black", seg=24); cyl(.0025, 1.0, (0, 0, -.5), "black", seg=6, bevel=0); lathe([(.02, -1.0), (.04, -1.03), (.05, -1.07), (.15, -1.16), (.165, -1.24), (.158, -1.24), (.14, -1.165), (.03, -1.08)], "enamel_sage", seg=48); ball(.04, (0, 0, -1.19), "lamp", seg=20)

@asset
def sconce():
    """A brass wall light that shines up and down."""
    box((.09, .02, .2), (0, -.01, 0), "brass", .006); cyl(.042, .26, (0, -.07, 0), "brass", seg=32); [cyl(.034, .004, (0, -.07, z), "light", seg=24, bevel=0) for z in (-.131, .131)]

@asset
def switch(): box((.086, .009, .086), (0, -.0045, 0), "white", .003, 2); [box((.024, .008, .04), (x, -.01, 0), "white", .003, 2, rot=(6, 0, 0)) for x in (-.018, .018)]

@asset
def headphones(): tube([(-.08, 0, .1), (-.075, 0, .17), (0, 0, .205), (.075, 0, .17), (.08, 0, .1)], .008, "black", seg=10, smooth=8); [(cyl(.038, .03, (x, 0, .08), "black", rot=(0, 90, 0), seg=28, bevel=.008), cyl(.034, .018, (x * .8, 0, .08), "leather", rot=(0, 90, 0), seg=28, bevel=.007)) for x in (-.085, .085)]; cyl(.055, .012, (0, .0, .006), "wood", seg=32); cyl(.006, .19, (0, 0, .1), "metal", seg=12); box((.05, .03, .012), (0, 0, .192), "wood", .004)

@asset
def bottle(): lathe([(.0001, 0), (.033, 0), (.036, .006), (.036, .17), (.03, .195), (.022, .205), (.022, .215), (.0001, .215)], "enamel_sage", seg=36); cyl(.024, .035, (0, 0, .232), "metal", seg=28); tube([(-.02, 0, .245), (-.022, 0, .275), (.022, 0, .275), (.02, 0, .245)], .004, "metal", seg=8)

@asset
def tower_pc():
    box((.2, .44, .44), (0, 0, .02), "black", .008, base=True); [box((.17, .006, .008), (0, -.221, .07 + i * .02), "metal_dark", 0) for i in range(13)]; box((.05, .004, .006), (0, -.222, .42), "led", 0); [cyl(.014, .02, (x, y, .01), "rubber", seg=12) for x in (-.07, .07) for y in (-.17, .17)]; cyl(.007, .006, (.06, -.221, .4), "metal", rot=(90, 0, 0), seg=14)

@asset
def desk_mat(): prism(rounded(.86, .34, .02), .003, "felt_grey", (0, 0, .0015), (90, 0, 0), bevel=0)

@asset
def logo():
    """The name over the door, in letters you could sue."""
    text("OpenIsh", .6, .03, "black", (0, -.035, 0), font=FONT); text("OpenIsh", .594, .002, "light", (0, -.068, 0), font=FONT)

@asset
def moulding():
    """A picture-frame moulding for a plain wall, 1.2 x 1.7."""
    for x in (-.6, .6): box((.035, .018, 1.7), (x, -.009, 0), "trim", .006, 2); box((.012, .026, 1.68), (x * .985, -.012, 0), "trim", .005, 2)
    for z in (-.85, .85): box((1.235, .018, .035), (0, -.009, z), "trim", .006, 2); box((1.19, .026, .012), (0, -.012, z * .99), "trim", .005, 2)

@asset
def glass_wall():
    """A glass partition, 1.2 x 2.6, with a frosted band. Stands on the floor."""
    for x in (-.6, .6): box((.04, .06, 2.6), (x, 0, 0), "black", .004, base=True)
    for z in (.02, 2.58): box((1.2, .06, .04), (0, 0, z), "black", .004)
    box((1.17, .012, 2.52), (0, 0, .04), "glass", 0, base=True); box((1.16, .014, .3), (0, 0, 1.05), "frost", 0, base=True); box((1.16, .014, .012), (0, 0, 1.4), "frost", 0, base=True)

@asset
def waste_station():
    """Recycling, General, Ideas."""
    for i, m in enumerate(("felt_sage", "white", "felt_ochre")): x = -.42 + i * .42; box((.4, .42, .86), (x, 0, 0), "enamel_" + m.replace("felt_", ""), .012, 3, base=True); box((.28, .02, .1), (x, -.21, .72), "black", .01); box((.4, .42, .02), (x, 0, .865), "wood", .004, base=True)

@asset
def rug_edge(): prism(rounded(3.2, 2.2, .08), .014, "rug", (0, 0, .007), (90, 0, 0), bevel=.004)

@asset
def lab_bench():
    """2.2 x .9 x .84, white top, steel legs, a gantry with sockets and a shelf."""
    box((2.2, .9, .035), (0, 0, .822), "white", .008, 3); [box((.045, .045, .8), (x, y, 0), "metal_dark", .005, base=True) for x in (-1.04, 1.04) for y in (-.4, .4)]; [box((2.1, .04, .04), (0, y, .77), "metal_dark", .004) for y in (-.4, .4)]; [box((.04, .8, .04), (x, 0, .12), "metal_dark", .004) for x in (-1.04, 1.04)]
    box((2.04, .74, .02), (0, 0, .15), "metal", .003); [box((.05, .05, .52), (x, .36, .84), "metal", .005, base=True) for x in (-1, 0, 1)]; box((2.1, .22, .025), (0, .33, 1.36), "white", .005); box((2.1, .05, .1), (0, .37, .93), "white", .008); [box((.12, .012, .07), (-.85 + i * .34, .34, .93), "enamel_white", .004) for i in range(6)]; box((2, .02, .01), (0, .27, 1.342), "light", 0)
    for i, m in enumerate(("glass", "enamel_sage", "glass", "enamel_ochre", "glass")): lathe([(.0001, 0), (.045, 0), (.05, .01), (.05, .1), (.02, .15), (.02, .18), (.0001, .18)] if i % 2 == 0 else [(.0001, 0), (.05, 0), (.05, .12), (.0001, .12)], m, (-.8 + i * .16, .33, 1.373), seg=26)
    [box((.3, .2, .06 + k * .03), (.55 + k * .0, .33, 1.373 + (0, .062)[k]), ("felt_navy", "felt_grey")[k], .008, base=True) for k in (0, 1)]

@asset
def reception():
    """A long curved desk with a fluted front, a stone top and a light round its feet. The visitor's side is the front."""
    n, r = 30, 2.6
    def arc(rr, a): return (math.sin(a) * rr, r - math.cos(a) * rr)
    span = math.radians(66)
    for i in range(n): a = -span / 2 + span * (i + .5) / n; x, y = arc(r, a); cyl(.046, .96, (x, y - .0, .07), "wood", seg=10, bevel=0, base=True)
    for w, d, z0, h, m in ((r + .05, .5, 1.03, .045, "marble"), (r - .02, .4, 0, .06, "light_dim"), (r - .05, .3, .06, .97, "white")):
        bm = bmesh.new(); k = 24
        for j in range(k):
            a, b = -span / 2 - .02 + (span + .04) * j / k, -span / 2 - .02 + (span + .04) * (j + 1) / k; p = [arc(w, a), arc(w, b), arc(w - d, b), arc(w - d, a)]; lo = [bm.verts.new((*q, z0)) for q in p]; hi = [bm.verts.new((*q, z0 + h)) for q in p]
            bm.faces.new(hi); bm.faces.new(lo[::-1]); bm.faces.new((lo[0], lo[1], hi[1], hi[0])); bm.faces.new((lo[2], lo[3], hi[3], hi[2]))
            if j == 0: bm.faces.new((lo[3], lo[0], hi[0], hi[3]))
            if j == k - 1: bm.faces.new((lo[1], lo[2], hi[2], hi[1]))
        bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5); bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        from kit import _add
        _add(bm, m)

if __name__ == "__main__":
    args = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    names = [a for a in args if not a.startswith("--")] or list(A)
    A["sam_dot"] = A["sam_far"]; reset()
    for n in names: R.seed("sam_far" if n == "sam_dot" else n); A[n](); export(n, {"sam_far": .22, "sam_dot": .04}.get(n)); print(f"{n:16s} {MADE[n][1]:6d} tris", flush=True)
    if "--sheet" in args:
        import sheet; sheet.render(MADE, os.environ.get("SHEET", "/tmp/sheet.png"))
