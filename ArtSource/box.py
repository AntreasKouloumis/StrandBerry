"""The sealed box of a trade: blender -b --factory-startup -P box.py -- OUT_FOLDER SAMPLES
Makes box.png, and the same box in two parts, box_base.png and box_lid.png, which the game takes apart when it opens.
"""
import sys, os, math
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *


def block(at, size, m):
    x, y, z = size
    o = mesh([(a * x, b * y, c * z) for a in (-1, 1) for b in (-1, 1) for c in (-1, 1)], [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)], m, False)
    o.location = at
    b = o.modifiers.new('b', 'BEVEL'); b.width = .05; b.segments = 4
    return o


def ribbon(points, across, half, m):
    """A flat band along points. across is the direction of its width."""
    p = [Vector(x) for x in points]; v = []
    for i, q in enumerate(p):
        d = (p[min(i + 1, len(p) - 1)] - p[max(i - 1, 0)]).normalized(); w = Vector(across); w = (w - d * w.dot(d)).normalized() * half
        v += [q - w, q + w]
    o = mesh(v, [(i * 2, i * 2 + 1, i * 2 + 3, i * 2 + 2) for i in range(len(p) - 1)], m)
    q = o.modifiers.new('s', 'SOLIDIFY'); q.thickness = .035; q.offset = 0
    q = o.modifiers.new('b', 'BEVEL'); q.width = .01; q.segments = 2
    return o


def base(red, wood, dark, black):
    for k in range(3): block((0, 0, -.52 + k * .42), (.94, .8, .2), wood)
    for x in (-.86, .86):
        for y in (-.74, .74): block((x, y, -.1), (.14, .14, .66), dark)
    block((0, 0, .53), (.8, .66, .02), black)
    for s in (-1, 1): block((0, s * .81, -.1), (.12, .025, .62), red); block((s * .95, 0, -.1), (.025, .12, .62), red)


def lid(red, dark):
    block((0, 0, .64), (1.08, .94, .13), dark)
    # The band goes over the top and down the four edges of the lid, a little above the wood.
    block((0, 0, .785), (1.1, .12, .02), red); block((0, 0, .787), (.12, .96, .02), red)
    for s in (-1, 1): block((0, s * .955, .65), (.12, .02, .15), red); block((s * 1.095, 0, .65), (.02, .12, .15), red)
    # The bow: two round loops, two ends and a knot.
    side = Vector((-.45, -1, 0)).normalized(); along = Vector((1, -.45, 0)).normalized()
    for s in (-1, 1):
        loop = [(0, .87), (.2, 1.06), (.5, 1.24), (.74, 1.16), (.72, .96), (.45, .87), (0, .86)]
        ribbon([along * x * s + Vector((0, 0, z)) for x, z in spline([(a, b) for a, b in loop], 10)], side, .13, red)
        ribbon(spline([(0, 0, .87), (s * .22 - .05, -.26, .9), (s * .36 - .06, -.52, .83), (s * .5 - .06, -.78, .82)], 10), (1, s * .5, 0), .1, red)
    ball((0, 0, .9), (.17, .17, .13), red)


a = sys.argv[sys.argv.index('--') + 1:]
for name, parts in (('box', 'bl'), ('box_base', 'b'), ('box_lid', 'l')):
    reset()
    red, wood, dark, black = mat('#f0473a', .4, .2), mat('#d99a55', .5, .05, .3, 5, (.6, 4, 4), '#c5833f'), mat('#a8652f', .5, .05), mat('#3a2010', .9, 0)
    if 'b' in parts: base(red, wood, dark, black)
    if 'l' in parts: lid(red, dark)
    studio()
    at = Vector((-.55, -1, .55)).normalized() * 12
    camera(at + Vector((0, 0, .2)), (0, 0, .2), 3.2)
    render(os.path.join(os.path.abspath(a[0]), name + '.png'), 384, 384, int(a[1]))
