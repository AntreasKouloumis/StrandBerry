"""The water bucket in two layers, and the fish hook: blender -b --factory-startup -P bucket.py -- OUT_FOLDER SAMPLES
bucket_back.png is the inside with the rope handle. bucket_front.png is the wood in front, with an opening where the water shows.
The game draws the water between the two. The opening is .bucketIn in Game.uss.
"""
import sys, os, math
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *

LOW, HIGH = -1.7, 1.35      # The bucket
SILL, LINTEL = -1.4, 1.1    # The opening
STEP = math.radians(15)


def radius(z): return .98 + .1 * z / 1.35


def stave(k, low, high, m, thick=.09):
    """One plank of the wall. Number 0 is at the front."""
    v, n = [], 4; a0, a1 = (k - .485) * STEP, (k + .485) * STEP
    for z in (low, high):
        for r in (radius(z), radius(z) - thick):
            for i in range(n + 1):
                a = a0 + (a1 - a0) * i / n; v.append((r * math.sin(a), -r * math.cos(a), z))
    w = n + 1; f = []
    for i in range(n): f += [(i, i + 1, 2 * w + i + 1, 2 * w + i), (w + i + 1, w + i, 3 * w + i, 3 * w + i + 1), (i + 1, i, w + i, w + i + 1), (2 * w + i, 2 * w + i + 1, 3 * w + i + 1, 3 * w + i)]
    f += [(0, 2 * w, 3 * w, w), (n, w + n, 3 * w + n, 2 * w + n)]
    o = mesh(v, f, m, False); q = o.modifiers.new('b', 'BEVEL'); q.width = .022; q.segments = 3


def hoop(z, m, first, last):
    v, n = [], 60
    for i in range(n + 1):
        a = first + (last - first) * i / n
        for dz in (-.075, .075):
            r = radius(z + dz) + .02; v.append((r * math.sin(a), -r * math.cos(a), z + dz))
    o = mesh(v, [(i * 2, i * 2 + 2, i * 2 + 3, i * 2 + 1) for i in range(n)], m)
    q = o.modifiers.new('s', 'SOLIDIFY'); q.thickness = .05; q.offset = 1
    q = o.modifiers.new('b', 'BEVEL'); q.width = .012; q.segments = 2


def view():
    studio(); e = .12
    camera((0, -12 * math.cos(e), .0 + 12 * math.sin(e)), (0, 0, 0), 3.7)


a = sys.argv[sys.argv.index('--') + 1:]
for name in ('bucket_back', 'bucket_front', 'hook'):
    reset()
    woods = [mat(c, .5, .08, .3, 5, (4, 4, .5), d) for c, d in (('#b5743c', '#9c5f2e'), ('#c4834a', '#aa6c37'), ('#a96a35', '#925729'))]
    inside, steel, rope = mat('#edcf9f', .7, 0, .15, 5, (4, 4, .5), '#e2bf8a'), mat('#6d7a80', .3, .4), mat('#d9b36c', .7, 0, .5, 14)
    out = os.path.join(os.path.abspath(a[0]), name + '.png')
    if name == 'hook':
        steel = mat('#c9d3d8', .2, .6)
        tube(spline([(0, 0, .8), (0, 0, .1), (.02, 0, -.35), (.25, 0, -.68), (.55, 0, -.5), (.6, 0, -.1)], 14), lambda t: .075 if t < .85 else .075 * (1 - (t - .85) / .16), steel)
        tube(spline([(.6, 0, -.12), (.5, 0, -.2), (.4, 0, -.34)], 6), lambda t: .05 * (1 - t) + .008, steel)
        tube([(.13 * math.cos(q), 0, .92 + .13 * math.sin(q)) for q in (k / 24 * math.tau for k in range(24))], .05, steel, True)
        studio(); camera((0, -12, 0), (0, 0, .15), 2.0)
        render(out, 192, 192, int(a[1])); continue
    if name == 'bucket_back':
        for k in range(24):
            if 6 < k < 18: stave(k, LOW, HIGH, inside)
        hoop(HIGH - .13, steel, math.radians(95), math.radians(265))
        ball((0, 0, LOW + .1), (.8, .8, .04), inside)
        R = radius(1.2) + .05
        tube(spline([(-R, 0, 1.2), (-R * .86, .02, 1.58), (-R * .45, .04, 1.8), (0, .05, 1.86), (R * .45, .04, 1.8), (R * .86, .02, 1.58), (R, 0, 1.2)], 12), .06, rope)
    else:
        for k in range(-6, 7):
            m = woods[k % 3]
            if abs(k) > 3: stave(k, LOW, HIGH, m)
            else: stave(k, LOW, SILL, m); stave(k, LINTEL, HIGH, m)
        for z in (LOW + .15, HIGH - .13): hoop(z, steel, math.radians(-95), math.radians(95))
        for s in (-1, 1): ball((s * (radius(1.2) + .06), 0, 1.2), (.1, .1, .1), steel)
    view(); render(out, 520, 740, int(a[1]))
