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
    """Bright toy colours without grain, as shiny as the fruits."""
    return (mat('#ffa52b', .3, .35), mat('#ffc04a', .3, .35), mat('#e0661a', .3, .35), mat('#12bfd0', .22, .6), mat('#2fd35c', .3, .4), mat('#ff7fb0', .25, .5), mat('#4a1c10', .9, 0))


def weed(points, m):
    """A strand of seaweed that hangs over an edge."""
    tube(spline(points, 8), lambda t: .115 * (1 - t * .5), m)


def crate():
    wood, pale, dark, metal, green, shell, black = paints()
    gold = mat('#ffd84a', .2, .6)
    block((0, 0, 0), (.84, .72, .7), black)
    # Fat boards, each a little crooked, and one is broken off.
    for k in range(3):
        z, m, t = -.54 + k * .54, (wood, pale)[k % 2], (.03, -.04, .045)[k]
        if k == 1:
            block((-.5, -.78, z), (.4, .1, .235), m, (0, .12, 0), .08); block((.64, -.78, z - .02), (.27, .1, .235), m, (0, -.14, 0), .08)
        else: block((0, -.78, z), (.9, .1, .24), m, (0, t, 0), .08)
        block((-.88, 0, z), (.1, .74, .24), (pale, wood)[k % 2], (t, 0, 0), .08)
    for x in (-.88, .88): block((x, -.86, 0), (.17, .1, .86), dark, bevel=.08)
    block((-.95, .68, 0), (.1, .15, .86), dark, bevel=.08)
    for k in range(3): block((0, -.6 + k * .6, .87), (1.06, .285, .1), (pale, wood)[k % 2], (0, 0, (.03, -.03, .02)[k]), .08)
    for x in (-.88, .88):
        for z in (-.7, .7): block((x, -.95, z), (.25, .06, .22), metal, bevel=.06); ball((x, -1.02, z), (.085, .05, .085), gold, seg=24)
    weed([(-.2, .1, 1.0), (-.3, -.5, 1.06), (-.36, -.98, .92), (-.3, -1.04, .4), (-.42, -1.0, .02)], green)
    weed([(.06, .1, 1.0), (.02, -.55, 1.06), (0, -.98, .9), (.08, -1.04, .5)], green)
    for x, z, q in ((.6, .3, .13), (.76, .12, .09), (.48, .14, .08)): ball((x, -.92, z), (q, q * .8, q), shell, seg=24)


def barrel():
    wood, pale, dark, metal, green, shell, black = paints()
    hoop = mat('#2f8cff', .2, .6)
    def r(z): return .64 + .3 * math.cos(z * 1.35)
    n = 11
    paint = [mat(c, .3, .35) for c in ('#d9702c', '#ee8438', '#c95f22')]
    for k in range(n):
        a = k / n * math.tau; v = []; f = []
        for i in range(17):
            z = -.98 + i / 16 * 1.96
            for q, e in ((-.45, -.02), (-.3, .035), (0, .055), (.3, .035), (.45, -.02), (.45, -.1), (-.45, -.1)):
                b = a + q * math.tau / n; v.append(((r(z) + e) * math.sin(b), -(r(z) + e) * math.cos(b), z))
        for i in range(16):
            for j in range(7): f.append((i * 7 + j, i * 7 + (j + 1) % 7, i * 7 + 7 + (j + 1) % 7, i * 7 + 7 + j))
        f += [tuple(range(7)), tuple(range(112, 119))]
        if k != 1:
            o = mesh(v, f, paint[k % 3] if k < n - 1 else paint[1], False)
            b = o.modifiers.new('b', 'BEVEL'); b.width = .025; b.segments = 3; b.limit_method = 'ANGLE'
    ball((0, 0, 0), (.62, .62, .85), black)
    lathe([(0, .84), (.4, .84), (.72, .84)], pale, 48, 2)
    for z in (-.66, .66): tube([((r(z) + .06) * math.cos(a), (r(z) + .06) * math.sin(a), z) for a in (j / 60 * math.tau for j in range(60))], .095, hoop, True)
    tube([((r(0) + .06) * math.cos(a), (r(0) + .06) * math.sin(a), 0) for a in (j / 60 * math.tau for j in range(60))], .095, hoop, True)
    weed([(.0, 0, .92), (-.2, -.6, 1.04), (-.3, -.92, .8), (-.28, -1.08, .3), (-.4, -1.08, -.1)], green)
    for x, z, q in ((.42, -.3, .13), (.58, -.46, .09), (.3, -.46, .08)): ball((x, -.92, z), (q, q, q), shell, seg=24)


def chest():
    wood, pale, dark, metal, green, shell, black = paints()
    red, gold = mat('#f0284a', .28, .4), mat('#ffc62e', .2, .6)
    for k in range(2): block((0, 0, -.62 + k * .46), (1.02, .7, .225), red, (0, (.02, -.02)[k], 0), .08)
    n = 6
    for k in range(n):      # The round lid, made of boards.
        a = math.pi * (k + .5) / n
        block((0, .68 * math.cos(a), .2 + .62 * math.sin(a)), (1.05, .19, .09), red, (a - math.pi / 2, 0, 0), .06)
    for x in (-1, 1): ball((x * .94, 0, .2), (.08, .68, .62), red)
    for x in (-.8, .8):
        tube([(x, .8 * math.cos(math.pi * j / 20), .2 + .74 * math.sin(math.pi * j / 20)) for j in range(21)], .125, gold)
        block((x, -.76, -.34), (.13, .08, .55), gold, bevel=.05)
    block((0, -.78, .16), (1.08, .09, .085), gold, bevel=.05)
    block((0, -.88, .02), (.26, .1, .29), gold, bevel=.08); ball((0, -.99, .07), (.075, .03, .075), black, seg=20); block((0, -.985, -.07), (.03, .02, .1), black, bevel=.01)
    weed([(.4, 0, .98), (.46, -.5, .86), (.42, -.9, .42), (.5, -.96, -.1), (.4, -.94, -.45)], green)
    for x, z, q in ((-.44, -.48, .13), (-.28, -.62, .09), (-.58, -.64, .08)): ball((x, -.8, z), (q, q, q), shell, seg=24)


def plank():
    """One broken board. The game throws many of them when a crate breaks."""
    wood, pale, dark, metal, green, shell, black = paints()
    top = [(1.2, -.36), (.95, -.18), (1.35, -.04), (.9, .1), (1.25, .24), (1.0, .36)]
    p = top + [(-1.0, .36), (-1.3, .18), (-.9, .05), (-1.25, -.12), (-1.05, -.36)]
    n = len(p); v = [(x, -.12, z) for x, z in p] + [(x, .12, z) for x, z in p]
    o = mesh(v, [tuple(range(n)), tuple(range(n, 2 * n))] + [(i, (i + 1) % n, n + (i + 1) % n, n + i) for i in range(n)], wood, False)
    b = o.modifiers.new('b', 'BEVEL'); b.width = .04; b.segments = 3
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
for name, make, look, mid, span, size in (('crate_0', crate, (-.5, -1, .45), .05, 3.2, 384), ('crate_1', barrel, (-.3, -1, .4), .02, 2.8, 384), ('crate_2', chest, (-.42, -1, .42), -.0, 3.15, 384),
                                          ('plank', plank, (-.1, -1, .3), 0, 2.9, 256), ('crown', crown, (0, -1, .3), .15, 2.7, 256)):
    reset(); make(); studio()
    camera(Vector(look).normalized() * 12 + Vector((0, 0, mid)), (0, 0, mid), span)
    render(os.path.join(os.path.abspath(a[0]), name + '.png'), size, size, int(a[1]))
