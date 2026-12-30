"""The snake that jumps out of the jungle: blender -b --factory-startup -P snake.py -- OUT_FOLDER SAMPLES
A viper with its jaws apart: a flat arrow head, a dropped lower jaw, skin between them, and two long fangs.
"""
import sys, os, math
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *

reset()
green, dark, gum = mat('#2f9a38', .32, .35), mat('#17591f', .4, .25), mat('#b3273a', .35, .4)
skin, throat, tooth = mat('#7d1626', .5, .2), mat('#1d0308', .9, 0), mat('#fff6df', .2, .6)
eye, black, tongue = mat('#ffd21f', .12, .8), mat('#0b0b0b', .15, .8), mat('#ff4d6a', .3, .4)

HINGE = (.75, 0)            # y and z of the joint of the jaws
UP, DOWN = math.radians(24), math.radians(50)
# Along a jaw, from the joint to the tip: distance, half width, thickness.
UPPER = [(-.5, .7, .55), (0, 1.2, .8), (.5, 1.32, .86), (1.0, 1.12, .74), (1.5, .84, .58), (1.95, .66, .46), (2.2, .46, .3), (2.28, .2, .12)]
LOWER = [(-.4, .7, .4), (0, 1.1, .5), (.5, 1.16, .46), (1.0, .98, .4), (1.5, .74, .34), (1.85, .54, .27), (2.05, .34, .18), (2.1, .12, .08)]


def turn(x, d, z, up):
    """A point on a jaw: d along it, z away from it."""
    a = UP if up else -DOWN
    return (x, HINGE[0] - d * math.cos(a) + z * math.sin(a), HINGE[1] + d * math.sin(a) + z * math.cos(a))


def smooth(rows): return [tuple(p) for p in spline(rows, 6)]


def jaw(rows, up, m, inner=False):
    """The outside is a dome over the jaw line. The inner lining is smaller and hollow."""
    s, v, n = (1 if up else -1), [], 40
    rows = smooth(rows)
    for d, w, h in rows:
        for k in range(n):
            a = k / n * math.tau; c, q = math.cos(a), math.sin(a)
            x = math.copysign(abs(c) ** .8, c) * w * (.84 if inner else 1)
            z = (h * .5 * q if q > 0 else .1 * q) if inner else (h * q if q > 0 else .12 * q)
            if inner: z -= .09
            v.append(turn(x, d * (.96 if inner else 1), z * s, up))
    f = [(i * n + k, i * n + (k + 1) % n, (i + 1) * n + (k + 1) % n, (i + 1) * n + k) for i in range(len(rows) - 1) for k in range(n)]
    f += [tuple(range(n)), tuple(range((len(rows) - 1) * n, len(rows) * n))]
    return mesh(v, f, m)


def width(rows, d):
    r = smooth(rows)
    return min(r, key=lambda p: abs(p[0] - d))[1]


def fang(x, d, length, r, up=True):
    s = -1 if up else 1
    pts = [turn(x, d, 0, up), turn(x * 1.03, d + .1, s * length * .5, up), turn(x * .98, d - .08, s * length, up)]
    tube(spline(pts, 12), lambda t: r * (1 - t) ** .7 + .006, tooth)
    ball(turn(x, d, s * .02, up), (r * 1.6, r * 1.6, r * 1.2), gum)


jaw(UPPER, True, green); jaw(UPPER, True, gum, True)
jaw(LOWER, False, green); jaw(LOWER, False, gum, True)
ball((0, .6, -.25), (1.02, .5, .95), throat)
# The skin that stretches between the jaws at the corners of the mouth.
for s in (-1, 1):
    v, n = [], 10
    for i in range(9):
        d = 1.15 * i / 8
        a, b = Vector(turn(s * width(UPPER, d) * .93, d, 0, True)), Vector(turn(s * width(LOWER, d) * .93, d, 0, False))
        for k in range(n + 1):
            t = k / n; q = a.lerp(b, t); q.y += .75 * d * math.sin(t * math.pi) * .62; v.append(q)
    mesh(v, [(i * (n + 1) + k, i * (n + 1) + k + 1, (i + 1) * (n + 1) + k + 1, (i + 1) * (n + 1) + k) for i in range(8) for k in range(n)], skin).modifiers.new('s', 'SOLIDIFY').thickness = .05
for s in (-1, 1):
    fang(s * .42, 1.85, 1.05, .12); fang(s * .3, 1.8, .42, .065, False)
    for d, x in ((1.45, .55), (1.05, .74), (.65, .88)): fang(s * x, d, .24, .05, False)
    # Eyes deep under hard brows, and nostrils.
    at = Vector(turn(s * .76, 1.3, .66, True))
    ball(at, (.3, .28, .29), eye)
    ball(at + Vector((-s * .05, -.25, -.02)), (.05, .05, .19), black)
    tube(spline([at + Vector((s * x, y, z)) for x, y, z in ((-.36, -.3, .1), (-.14, -.22, .2), (.12, -.12, .32), (.32, .02, .43))], 12), lambda t: .035 + .06 * math.sin(t * math.pi) ** .8, dark)
    ball(turn(s * .2, 2.24, .2, True), (.06, .05, .04), black)
tube(spline([turn(0, .2, .1, False), turn(0, .8, .34, False), turn(.02, 1.3, .32, False)], 12), .08, tongue)
for s in (-1, 1): tube(spline([turn(.02, 1.28, .32, False), turn(s * .1, 1.55, .3, False), turn(s * .25, 1.82, .36, False)], 8), lambda t: .075 * (1 - t * .8), tongue)
for d in (.75, 1.1, 1.45): tube(spline([turn(-.62 + d * .2, d, -.17, True), turn(0, d + .14, -.21, True), turn(.62 - d * .2, d, -.17, True)], 10), .035, skin)
studio()
camera((0, -12, .5), (0, 0, .0), 3.8)
a = sys.argv[sys.argv.index('--') + 1:]
render(os.path.join(os.path.abspath(a[0]), 'snake_bite.png'), 768, 768, int(a[1]))
