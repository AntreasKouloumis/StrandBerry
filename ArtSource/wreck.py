"""What the sea left at the wreck, and the crown of the winner: blender -b --factory-startup -P wreck.py -- OUT_FOLDER SAMPLES"""
import sys, os, math
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *


def block(at, size, m, rot=(0, 0, 0), bevel=.035):
    x, y, z = size
    o = mesh([(a * x, b * y, c * z) for a in (-1, 1) for b in (-1, 1) for c in (-1, 1)], [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)], m, False)
    o.location, o.rotation_euler = at, rot
    b = o.modifiers.new('b', 'BEVEL'); b.width = bevel; b.segments = 3
    return o


def paints():
    return (mat('#8a7358', .75, 0, .5, 5, (.6, 5, 5), '#6b553d'), mat('#a08a6a', .75, 0, .5, 5, (.6, 5, 5), '#7f6a4c'), mat('#5a4a3a', .7, 0, .3, 5),
            mat('#59626b', .45, .1, .3, 9, None, '#8a5a3c'), mat('#4c9a55', .6, .05), mat('#f1e4cf', .6, .05), mat('#1d1712', .9, 0))


def weed(points, m):
    """A strand of seaweed that hangs over an edge."""
    tube(spline(points, 8), lambda t: .075 * (1 - t * .65), m)


def crate():
    grey, pale, dark, iron, green, shell, black = paints()
    block((0, 0, 0), (.86, .74, .7), black)
    # Old boards, each a little crooked, and one is broken off.
    for k in range(4):
        z, m, t = -.6 + k * .4, (grey, pale)[k % 2], (.02, -.03, .035, -.02)[k]
        if k == 2:
            block((-.52, -.78, z), (.36, .05, .175), m, (0, .1, 0)); block((.62, -.78, z - .02), (.26, .05, .175), m, (0, -.13, 0))
        else: block((0, -.78, z), (.9, .05, .175), m, (0, t, 0))
        block((-.9, 0, z), (.05, .76, .175), (pale, grey)[k % 2], (t, 0, 0))
    for x in (-.88, .88): block((x, -.84, 0), (.13, .05, .84), dark)
    block((-.96, .66, 0), (.05, .13, .84), dark); block((-.96, -.7, 0), (.05, .1, .84), dark)
    for k in range(4): block((0, -.62 + k * .43, .83 + .015 * (k % 2)), (.99, .195, .06), (pale, grey)[k % 2], (0, 0, (.02, -.03, .02, 0)[k]))
    for x in (-.88, .88):
        for z in (-.72, .72): block((x, -.9, z), (.2, .035, .15), iron); ball((x, -.94, z), (.05, .03, .05), dark, seg=16)
    tube([(-.8, -.9, -.62), (.8, -.9, .62)], .05, iron)
    weed([(-.2, .1, .93), (-.3, -.5, .97), (-.36, -.9, .86), (-.3, -.95, .4), (-.42, -.93, .02)], green)
    weed([(0, .1, .93), (-.05, -.55, .97), (-.1, -.9, .84), (-.02, -.95, .5)], green)
    for x, z, r in ((.62, .3, .1), (.74, .16, .07), (.5, .2, .06)): ball((x, -.86, z), (r, r * .8, r), shell, seg=20)


def barrel():
    grey, pale, dark, iron, green, shell, black = paints()
    def r(z): return .66 + .2 * math.cos(z * 1.35)
    n = 16
    for k in range(n):
        a = k / n * math.tau; v = []; f = []
        for i in range(13):
            z = -.98 + i / 12 * 1.96
            for q, e in ((-.47, 0), (.47, 0), (.47, -.09), (-.47, -.09)):
                b = a + q * math.tau / n; v.append(((r(z) + e) * math.sin(b), -(r(z) + e) * math.cos(b), z))
        for i in range(12):
            for j in range(4): f.append((i * 4 + j, i * 4 + (j + 1) % 4, i * 4 + 4 + (j + 1) % 4, i * 4 + 4 + j))
        f += [(0, 1, 2, 3), (48, 49, 50, 51)]
        if k not in (1,): mesh(v, f, mat(('#8a6a48', '#9d7c55', '#765a3c')[k % 3], .75, 0, .4, 5, (5, 5, .6), '#5f4830'), False)
    ball((0, 0, 0), (.6, .6, .85), black)
    lathe([(0, .84), (.4, .84), (.7, .84)], pale, 48, 2)
    for z in (-.72, -.3, .3, .72): tube([((r(z) + .02) * math.cos(a), (r(z) + .02) * math.sin(a), z) for a in (j / 60 * math.tau for j in range(60))], .055, iron, True)
    weed([(.1, 0, .92), (-.1, -.6, 1.02), (-.24, -.84, .8), (-.2, -.93, .3), (-.34, -.93, -.05)], green)
    for x, z, q in ((.45, -.1, .1), (.55, -.26, .07), (.36, -.25, .06)): ball((x, -.76, z), (q, q, q), shell, seg=20)


def chest():
    grey, pale, dark, iron, green, shell, black = paints()
    red, gold = mat('#7d3b2a', .6, .05, .4, 5, (.6, 5, 5), '#5b2a1e'), mat('#e2ab3a', .35, .3, .2, 8, None, '#9c6a24')
    for k in range(3): block((0, 0, -.72 + k * .34), (1.02, .7, .165), red, (0, (.015, -.02, .01)[k], 0))
    n = 9
    for k in range(n):      # The round lid, made of boards.
        a = math.pi * (k + .5) / n
        block((0, .72 * math.cos(a), .2 + .62 * math.sin(a)), (1.04, .14, .05), red, (a - math.pi / 2, 0, 0))
    for x in (-1, 1): ball((x * .96, 0, .2), (.06, .68, .6), red)
    for x in (-.78, 0, .78):
        tube([(x, .77 * math.cos(math.pi * j / 20), .2 + .68 * math.sin(math.pi * j / 20)) for j in range(21)], .075, iron)
        block((x, -.74, -.35), (.08, .035, .52), iron)
    block((0, -.78, .16), (1.05, .04, .05), iron)
    block((0, -.84, .02), (.19, .07, .23), gold); ball((0, -.92, .06), (.05, .03, .05), black, seg=20); block((0, -.92, -.04), (.02, .02, .07), black, bevel=.005)
    weed([(.4, 0, .9), (.46, -.5, .74), (.42, -.84, .36), (.5, -.88, -.1), (.4, -.86, -.4)], green)
    for x, z, q in ((-.5, -.5, .1), (-.38, -.62, .07), (-.6, -.65, .06)): ball((x, -.74, z), (q, q, q), shell, seg=20)


def plank():
    """One broken board. The game throws many of them when a crate breaks."""
    grey, pale, dark, iron, green, shell, black = paints()
    top = [(1.2, -.3), (.95, -.16), (1.35, -.04), (.9, .08), (1.25, .2), (1.0, .3)]
    p = top + [(-1.0, .3), (-1.3, .16), (-.9, .05), (-1.25, -.1), (-1.05, -.3)]
    n = len(p); v = [(x, -.08, z) for x, z in p] + [(x, .08, z) for x, z in p]
    mesh(v, [tuple(range(n)), tuple(range(n, 2 * n))] + [(i, (i + 1) % n, n + (i + 1) % n, n + i) for i in range(n)], mat('#a98f6c', .75, 0, .5, 5, (.6, 5, 5), '#7f6a4c'), False)
    for x in (-.6, .6): ball((x, -.1, 0), (.06, .04, .06), iron, seg=16)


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
for name, make, look, mid, span, size in (('crate_0', crate, (-.5, -1, .45), .05, 3.0, 384), ('crate_1', barrel, (-.3, -1, .4), .02, 2.75, 384), ('crate_2', chest, (-.42, -1, .42), -.02, 2.95, 384),
                                          ('plank', plank, (-.1, -1, .3), 0, 2.9, 256), ('crown', crown, (0, -1, .3), .15, 2.7, 256)):
    reset(); make(); studio()
    camera(Vector(look).normalized() * 12 + Vector((0, 0, mid)), (0, 0, mid), span)
    render(os.path.join(os.path.abspath(a[0]), name + '.png'), size, size, int(a[1]))
