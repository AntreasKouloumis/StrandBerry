"""The wreck, what the sea left there, and the crown of the winner: blender -b --factory-startup -P wreck.py -- OUT_FOLDER SAMPLES [name,name]"""
import sys, os, math
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *


def block(at, size, m, rot=(0, 0, 0), bevel=.1):
    """A board with fat round edges."""
    x, y, z = size
    o = mesh([(a * x, b * y, c * z) for a in (-1, 1) for b in (-1, 1) for c in (-1, 1)], [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)], m, False)
    o.location, o.rotation_euler = at, rot
    b = o.modifiers.new('b', 'BEVEL'); b.width = min(bevel, min(size) * .95); b.segments = 7
    return o


def paints():
    """The browns of the trade box and the raft, grey iron and dull gold. Nothing here is brighter than the other pictures."""
    return (mat('#d99a55', .45, .1), mat('#c98846', .45, .1), mat('#a8652f', .45, .1), mat('#7c8790', .35, .3), mat('#e3b04b', .3, .35), mat('#3a2010', .9, 0))


def weed(*strands):
    """Seaweed that hangs over an edge: wavy strands with thin ends, in the green of the leaves."""
    greens = mat('#4c8f4a', .4, .2), mat('#5fa453', .4, .2)
    for k, points in enumerate(strands): tube(spline(points, 10), lambda t: (.03 + .095 * (1 - t) ** .45) * min(1, .4 + t * 5), greens[k % 2])


def corals(*all_):
    """Small round corals in a dull pink. Each is a place and its size."""
    pink = mat('#cf8f86', .45, .15)
    for at, r in all_: ball(at, (r, r, r), pink, seg=28)


def crate():
    wood, pale, dark, metal, gold, black = paints()
    block((0, 0, 0), (.8, .72, .74), black)
    for k in range(3):
        z, m = -.54 + k * .54, (wood, pale)[k % 2]
        block((0, -.78, z), (.9, .13, .26), m); block((-.88, 0, z), (.13, .78, .26), m)
        block((0, -.58 + k * .58, .88), (1.02, .28, .13), m)
    for x in (-.86, .86): block((x, -.87, 0), (.19, .13, .86), dark, bevel=.12)
    block((-.97, .7, 0), (.13, .19, .86), dark, bevel=.12)
    for x in (-.86, .86):
        for z in (-.6, .6): ball((x, -1.0, z), (.08, .05, .08), metal, seg=24)
    weed([(-.3, .2, 1.03), (-.34, -.5, 1.08), (-.36, -.93, .92), (-.28, -.98, .5), (-.4, -.97, .12), (-.3, -.97, -.2)],
         [(-.05, .0, 1.03), (-.06, -.55, 1.08), (-.08, -.93, .9), (.0, -.98, .6), (-.08, -.97, .32)],
         [(-.55, .3, 1.03), (-.58, -.5, 1.08), (-.56, -.93, .92), (-.62, -.98, .6)])
    corals(((.52, -.9, -.52), .15), ((.32, -.9, -.64), .1), ((.42, -.9, -.32), .08))


def barrel():
    wood, pale, dark, metal, gold, black = paints()
    def r(z): return .66 + .28 * math.cos(z * 1.35)
    n = 9; paint = (dark, mat('#b87238', .45, .1), mat('#9c5b2a', .45, .1))
    edge = ((-.505, -.04), (-.43, .02), (-.27, .05), (0, .065), (.27, .05), (.43, .02), (.505, -.04), (.43, -.12), (-.43, -.12))
    for k in range(n):
        a = (k + .5) / n * math.tau + .3; v = []; f = []; w = len(edge)
        for i in range(21):
            z = -.98 + i / 20 * 1.96; out = -.05 * max(0, abs(z) - .86) / .12      # Round upper and lower ends.
            for q, e in edge:
                b = a + q * math.tau / n; v.append(((r(z) + e + out) * math.sin(b), -(r(z) + e + out) * math.cos(b), z))
        for i in range(20):
            for j in range(w): f.append((i * w + j, i * w + (j + 1) % w, i * w + w + (j + 1) % w, i * w + w + j))
        f += [tuple(range(w)), tuple(range(20 * w, 21 * w))]
        o = mesh(v, f, paint[k % 3], False)
        b = o.modifiers.new('b', 'BEVEL'); b.width = .03; b.segments = 4; b.limit_method = 'ANGLE'
        o.data.polygons.foreach_set('use_smooth', [True] * (len(f) - 2) + [False] * 2)
    ball((0, 0, 0), (.62, .62, .85), black)
    lathe([(0, .86), (.4, .86), (.72, .86)], wood, 48, 2)
    for z in (-.58, .58): tube([((r(z) + .05) * math.cos(a), (r(z) + .05) * math.sin(a), z) for a in (j / 60 * math.tau for j in range(60))], .1, metal, True)
    weed([(.1, .1, .93), (.0, -.45, 1.0), (-.06, -.76, 1.02), (-.1, -.93, .75), (-.02, -1.07, .3), (-.14, -1.06, -.1), (-.04, -1.04, -.35)],
         [(.3, .1, .93), (.24, -.45, 1.0), (.2, -.72, 1.02), (.2, -.92, .75), (.27, -1.03, .4), (.18, -1.05, .12)],
         [(-.2, .1, .93), (-.26, -.45, 1.0), (-.32, -.7, 1.02), (-.36, -.86, .75), (-.32, -.98, .45)])
    corals(((.5, -.87, -.26), .14), ((.68, -.73, -.34), .1), ((.42, -.94, -.08), .08))


def chest():
    wood, pale, dark, metal, gold, black = paints()
    red = mat('#8c4628', .45, .1), mat('#a05834', .45, .1)
    block((0, 0, -.38), (.96, .64, .46), black, bevel=.1)
    for k in range(2): block((0, 0, -.63 + k * .49), (1.0, .7, .25), red[k], bevel=.1)
    # The round lid, made of five fat boards.
    n = 5; lift = lambda a, r: (r * 1.02 * math.cos(a), .16 + r * .97 * math.sin(a))
    ends = [(x, *lift(math.pi * j / 20, .66)) for x in (-1.0, 1.0) for j in range(21)]
    mesh(ends, [(j, j + 1, 22 + j, 21 + j) for j in range(20)] + [tuple(range(21)), tuple(range(21, 42)), (0, 20, 41, 21)], red[1], False)
    for k in range(n):
        a0, a1 = math.pi * k / n, math.pi * (k + 1) / n; ring = []
        for j in range(9): ring.append(lift(a0 + (a1 - a0) * j / 8, .76))
        for j in range(8, -1, -1): ring.append(lift(a0 + (a1 - a0) * j / 8, .56))
        m = len(ring); v = [(x, y, z) for x in (-1.04, 1.04) for y, z in ring]
        o = mesh(v, [(j, (j + 1) % m, m + (j + 1) % m, m + j) for j in range(m)] + [tuple(range(m)), tuple(range(m, 2 * m))], red[k % 2], False)
        b = o.modifiers.new('b', 'BEVEL'); b.width = .075; b.segments = 6; b.limit_method = 'ANGLE'; b.angle_limit = .7
        o.data.polygons.foreach_set('use_smooth', [True] * m + [False] * 2)
    for x in (-.72, .72):
        tube([(x, .78 * math.cos(math.pi * j / 20), .16 + .73 * math.sin(math.pi * j / 20)) for j in range(21)], .12, gold)
        block((x, -.72, -.38), (.13, .1, .5), gold, bevel=.09)
    block((0, -.76, .12), (1.06, .1, .085), gold, bevel=.08)
    block((0, -.86, .0), (.24, .1, .27), gold, bevel=.09); ball((0, -.965, .05), (.07, .03, .07), black, seg=20); block((0, -.96, -.07), (.03, .02, .1), black, bevel=.01)
    weed([(.38, .2, .97), (.42, -.3, .92), (.4, -.68, .62), (.42, -.88, .25), (.36, -.92, -.1), (.46, -.86, -.45)],
         [(.18, .2, .97), (.2, -.3, .92), (.16, -.68, .62), (.2, -.86, .36)],
         [(-.42, .2, .97), (-.4, -.3, .92), (-.44, -.68, .62), (-.38, -.88, .25), (-.45, -.9, -.05)])
    corals(((-.4, -.72, -.6), .14), ((-.2, -.72, -.7), .1), ((-.28, -.72, -.42), .08))


def ship():
    """The wreck: a fat little ship that leans over, with a hole in its side, a snapped mast and a torn sail."""
    from mathutils import Matrix
    wood, pale, dark, metal, gold, black = paints()
    hull = (mat('#8a4f2a', .45, .1), mat('#a8652f', .45, .1))
    def p(u, v, s):
        """A point of the side: u from the back to the front, v from the bottom to the edge, s for the near or the far side."""
        w = .66 * max(0, 1 - abs(u) ** 2.6) ** .62 * (.22 + .78 * math.sin(min(1, v) * math.pi / 2))
        return Vector((u * (.8 + .42 * v), -s * w, -.62 + .86 * v + .3 * abs(u) ** 2.4 * v))
    def strake(k, first, last, s=1, rows=4):
        """One long round board of the side."""
        edge = [(-.5, -.03), (-.44, .03), (-.25, .07), (0, .085), (.25, .07), (.44, .03), (.5, -.03), (0, -.05)]; c, n = len(edge), 40; v, f = [], []
        for i in range(n + 1):
            t = i / n; u = first + (last - first) * t; thin = min(1, (min(t, 1 - t) * n / 2.2 + .25)) ** .5 if abs(first) < .99 or abs(last) < .99 else 1
            for q, e in edge:
                h = (k + .5 + q * thin) / rows; d = .01
                a = p(u + d, h, s) - p(u - d, h, s); b = p(u, h + d, s) - p(u, h - d, s); o = a.cross(b) * s
                o = o.normalized() if o.length > 1e-9 else Vector((0, -s, 0))
                v.append(p(u, h, s) + o * e * thin)
        for i in range(n):
            for j in range(c): f.append((i * c + j, i * c + (j + 1) % c, i * c + c + (j + 1) % c, i * c + c + j))
        mesh(v, f + [tuple(range(c)), tuple(range(n * c, n * c + c))], hull[k % 2])
    for k in range(4): strake(k, -.99, .99, -1)
    strake(0, -.99, .99); strake(1, -.99, -.5); strake(1, -.06, .99); strake(2, -.99, -.58); strake(2, .04, .99); strake(3, -.99, .34); strake(3, .7, .99)
    v, f, n = [], [], 40        # The dark inside, seen through the hole, and the deck.
    for i in range(n + 1):
        u = -.97 + 1.94 * i / n
        for h, s in ((.02, 1), (.4, 1), (.8, 1), (.8, -1), (.4, -1), (.02, -1)): q = p(u, h, s); v.append((q.x, q.y * .88, q.z))
    for i in range(n):
        for j in range(6): f.append((i * 6 + j, i * 6 + (j + 1) % 6, i * 6 + 6 + (j + 1) % 6, i * 6 + 6 + j))
    mesh(v, f, black)
    block((-.05, .05, .1), (.72, .36, .05), wood, bevel=.045)
    for s in (1, -1):           # The light rail. It is broken where the top board is missing.
        for a, b in (((-1, .32), (.72, 1)) if s > 0 else ((-1, 1),)): tube([p(a + (b - a) * j / 30, 1.03, s) for j in range(31)], .065, wood)
    for x in (-1, 1): tube([p(x * .995, h / 6, 1) + Vector((x * .03, 0, 0)) for h in range(7)], .085, dark)
    # The mast is snapped off, and its yard hangs askew with the rest of the sail.
    tube([(-.12, .05, .1), (-.1, .05, .75), (-.06, .05, 1.42)], .09, dark)
    for x, h in ((-.1, .1), (-.03, .2), (.02, .08)): tube([(x, .05, 1.38), (x + .01, .05, 1.42 + h)], lambda t: .045 - .03 * t, dark)
    yard = lambda t: Vector((-.72 + 1.36 * t, -.1, 1.3 - .3 * t))
    tube([yard(j / 10) for j in range(11)], .06, dark)
    cloth, stripe = mat('#f6ead2', .6, .05), mat('#e0564a', .6, .05)
    low = [(0, .5), (.12, .74), (.22, .52), (.36, .86), (.5, .62), (.62, .8), (.76, .46), (.88, .6), (1, .34)]        # Length of the torn cloth.
    def drop(t): return next(a[1] + (b[1] - a[1]) * (.5 - .5 * math.cos(math.pi * (t - a[0]) / (b[0] - a[0]))) for a, b in zip(low, low[1:]) if t <= b[0] + 1e-9)
    n, r = 60, 14
    for band in range(5):
        a0, v, f = band * 12, [], []
        for i in range(13):
            t = (a0 + i) / n; top = yard(.08 + .84 * t)
            for j in range(r + 1): q = j / r; v.append(top + Vector((.04 * q, -.2 * math.sin(math.pi * min(1, q * .8)) * math.sin(math.pi * (.1 + .8 * t)), -drop(t) * q)))
        for i in range(12):
            for j in range(r): f.append((i * (r + 1) + j, i * (r + 1) + j + 1, (i + 1) * (r + 1) + j + 1, (i + 1) * (r + 1) + j))
        o = mesh(v, f, (cloth, stripe)[band % 2]); q = o.modifiers.new('s', 'SOLIDIFY'); q.thickness = .05
    # Everything leans to the back, as if the ship sat on a rock.
    lean = Matrix.Translation((0, 0, .02)) @ Matrix.Rotation(math.radians(9), 4, 'Y')
    bpy.context.view_layer.update()
    for o in list(bpy.context.scene.objects): o.matrix_world = lean @ o.matrix_world
    # The same block of sea as under the raft with the black sail.
    def wave(x): return -.5 + .055 * math.sin(x * 5.2 + .6)
    sea, foam, n = mat('#3aa9ea', .25, .5), mat('#ffffff', .4, .1), 60; v = []
    for i in range(n + 1):
        x = -1.32 + 2.64 * i / n; v += [(x, -.85, -.86), (x, -.85, wave(x)), (x, .75, wave(x)), (x, .75, -.86)]
    o = mesh(v, [(i * 4 + j, i * 4 + (j + 1) % 4, i * 4 + 4 + (j + 1) % 4, i * 4 + 4 + j) for i in range(n) for j in range(4)] + [(0, 1, 2, 3), tuple(range(n * 4, n * 4 + 4))], sea, False)
    q = o.modifiers.new('b', 'BEVEL'); q.width = .06; q.segments = 5; q.limit_method = 'ANGLE'; q.angle_limit = .8
    tube([(-1.24 + 2.48 * i / n, -.87, wave(-1.24 + 2.48 * i / n) - .1) for i in range(n + 1)], .045, foam)


def plank():
    """One broken board. The game throws many of them when a crate breaks."""
    wood, pale, dark, metal, gold, black = paints()
    top = [(1.2, -.36), (.95, -.18), (1.35, -.04), (.9, .1), (1.25, .24), (1.0, .36)]
    p = top + [(-1.0, .36), (-1.3, .18), (-.9, .05), (-1.25, -.12), (-1.05, -.36)]
    n = len(p); v = [(x, -.12, z) for x, z in p] + [(x, .12, z) for x, z in p]
    o = mesh(v, [tuple(range(n)), tuple(range(n, 2 * n))] + [(i, (i + 1) % n, n + (i + 1) % n, n + i) for i in range(n)], wood, False)
    b = o.modifiers.new('b', 'BEVEL'); b.width = .06; b.segments = 5
    for x in (-.6, .6): ball((x, -.14, 0), (.09, .06, .09), metal, seg=20)


def crown():
    gold, red, blue = mat('#ffc62e', .2, .6), mat('#f0384a', .15, .8), mat('#4f73f2', .15, .8)
    n, k = 160, 5; v, f = [], []
    for i in range(n):
        a = i / n * math.tau; t = abs(((i / n * k) % 1) - .5) * 2; r = .92
        for z in (-.5, .12 + .72 * t ** 1.3): v.append(((r + .1 * (z + .5)) * math.sin(a), -(r + .1 * (z + .5)) * math.cos(a), z))
    for i in range(n): f.append((i * 2, (i + 1) % n * 2, (i + 1) % n * 2 + 1, i * 2 + 1))
    o = mesh(v, f, gold); q = o.modifiers.new('s', 'SOLIDIFY'); q.thickness = .09
    tube([(.95 * math.cos(a), .95 * math.sin(a), -.46) for a in (j / 60 * math.tau for j in range(60))], .1, gold, True)
    for j in range(k):
        a = j / k * math.tau; ball((1.06 * math.sin(a), -1.06 * math.cos(a), .9), (.13, .13, .13), gold)
        b = a + math.pi / k; ball((.98 * math.sin(b), -.98 * math.cos(b), -.14), (.13, .13, .15), (red, blue)[j % 2])


a = sys.argv[sys.argv.index('--') + 1:]
only = a[2].split(',') if len(a) > 2 else None
for name, make, look, mid, span, size in (('crate_0', crate, (-.5, -1, .45), .02, 3.1, 384), ('crate_1', barrel, (-.3, -1, .4), 0, 2.75, 384), ('crate_2', chest, (-.42, -1, .42), 0, 3.05, 384),
                                          ('icon_wreck', ship, (-.05, -1, .2), .36, 2.95, 256), ('plank', plank, (-.1, -1, .3), 0, 2.9, 256), ('crown', crown, (0, -1, .3), .15, 2.7, 256)):
    if only and name not in only: continue
    reset(); make(); studio()
    camera(Vector(look).normalized() * 12 + Vector((0, 0, mid)), (0, 0, mid), span)
    render(os.path.join(os.path.abspath(a[0]), name + '.png'), size, size, int(a[1]))
