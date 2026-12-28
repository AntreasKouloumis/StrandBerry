"""The sealed box of a trade: blender -b --factory-startup -P box.py -- OUT_FOLDER SAMPLES"""
import sys, os, math
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *

reset()
wood, dark, rope = mat('#d99a55', .5, .05, .3, 5, (.6, 4, 4), '#c5833f'), mat('#a8652f', .5, .05), mat('#f0473a', .4, .2)


def block(at, size, m):
    x, y, z = size
    o = mesh([(a * x, b * y, c * z) for a in (-1, 1) for b in (-1, 1) for c in (-1, 1)], [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)], m, False)
    o.location = at
    b = o.modifiers.new('b', 'BEVEL'); b.width = .05; b.segments = 4
    return o


for k in range(3): block((0, 0, -.52 + k * .42), (.94, .8, .2), wood)
for x in (-.86, .86):
    for y in (-.74, .74): block((x, y, -.1), (.14, .14, .66), dark)
block((0, 0, .64), (1.08, .94, .13), dark)
for a in ((1, 0), (0, 1)):
    w = (1.1, .97)
    p = [(-w[0] * a[0], -w[1] * a[1], -.7), (-w[0] * a[0], -w[1] * a[1], .72), (0, 0, .79), (w[0] * a[0], w[1] * a[1], .72), (w[0] * a[0], w[1] * a[1], -.7)]
    tube(p, .06, rope)
for s in (-1, 1): tube(spline([(0, 0, .82), (s * .3, -.1, 1.2), (s * .62, -.12, 1.12), (s * .4, -.1, .86), (0, 0, .82)], 10), .06, rope)
ball((0, -.02, .86), (.12, .12, .1), rope)
studio()
at = Vector((-.55, -1, .55)).normalized() * 12
camera(at + Vector((0, 0, .15)), (0, 0, .15), 3.15)
a = sys.argv[sys.argv.index('--') + 1:]
render(os.path.join(os.path.abspath(a[0]), 'box.png'), 384, 384, int(a[1]))
