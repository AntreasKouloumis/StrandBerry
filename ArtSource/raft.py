"""The raft at an angle, in pieces that the game puts together.

blender -b --factory-startup -P raft.py -- OUT_FOLDER SAMPLES
Every log is the same picture, moved by STEP. All pictures share one camera and one size,
so their middles belong on the same point. Three logs side by side are one square seat.
Prints the step to the next log and to the row behind, in picture units (0..1 of the width).
"""
import sys, os, math, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *

LOG, HALF, ROW = .44, .74, 1.62      # distance between two logs, half the length of a log, distance between two rows of seats
SPAN = 5.2                 # width of every picture in 3D units
VIEW = Vector((-.62, -1, .62)).normalized()


def log():
    bark = mat('#b06a34', .55, .05, .5, 5, (4, .5, 4), '#8d4f24')
    end, ring = mat('#f3cd92', .5, .05), mat('#c98d4e', .5, .05)
    pr = [(0, -HALF), (.19, -HALF), (.225, -HALF + .04), (.225, 0), (.225, HALF - .04), (.19, HALF), (0, HALF)]
    o = lathe(pr, bark, 48, 3); o.rotation_euler = (math.pi / 2, 0, 0)
    ball((0, -HALF - .005, 0), (.19, .012, .19), end)
    for r in (.14, .08): tube([(math.cos(a) * r, -HALF - .016, math.sin(a) * r) for a in (k / 40 * math.tau for k in range(40))], .011, ring, True)
    # A piece of the two beams on top, long enough to bridge the gap between two seats, and the rope over it.
    beam, rope = mat('#d99a55', .5, .05, .3, 5, (.5, 4, 4), '#c5833f'), mat('#ffe9bd', .7, 0)
    for y in (-.43, .43):
        tube([(-LOG * .85, y, .29), (LOG * .85, y, .29)], .085, beam)
        for s in (-1, 1): tube(spline([(s * .13, y - .15, .17), (s * .07, y - .09, .33), (0, y, .385), (-s * .07, y + .09, .33), (-s * .13, y + .15, .17)], 6), .026, rope)


def seat():
    """A flat square with round corners, for a seat that is still missing."""
    a, b, r = .66, .7, .16
    v = [(sx * (a - r) + r * math.cos(t), sy * (b - r) + r * math.sin(t), .2) for q, (sx, sy) in enumerate(((1, 1), (-1, 1), (-1, -1), (1, -1)))
         for t in ((q + k / 8) * math.pi / 2 for k in range(9))]
    mesh(v, [tuple(range(len(v)))], mat('#ffffff'))


def mast():
    wood, cloth, red = mat('#8a4d25', .5, .05, .3, 5, (4, 4, .5)), mat('#fff6e2', .65, 0), mat('#f0473a', .65, 0)
    tube([(0, 0, .15), (0, 0, 3.05)], .075, wood)
    tube([(-1.0, -.08, 2.72), (1.0, -.08, 2.72)], .05, wood); tube([(-1.08, -.08, 1.0), (1.08, -.08, 1.0)], .05, wood)
    # A square sail full of wind, with two red stripes.
    n = 30
    def at(u, w): return Vector(((u - .5) * (2.0 - .16 * w), -.12 - .62 * math.sin(math.pi * u) ** .8 * math.sin(math.pi * w) ** .8, 1.02 + 1.68 * w))
    for lo, hi, m in ((0, .2, cloth), (.2, .4, red), (.4, .6, cloth), (.6, .8, red), (.8, 1, cloth)):
        v = [at(i / n, lo + (hi - lo) * j / 8) for j in range(9) for i in range(n + 1)]
        o = mesh(v, [(j * (n + 1) + i, j * (n + 1) + i + 1, (j + 1) * (n + 1) + i + 1, (j + 1) * (n + 1) + i) for j in range(8) for i in range(n)], m)
        q = o.modifiers.new('s', 'SOLIDIFY'); q.thickness = .03
    leaf((0, 0, 3.0), (.62, .05, 3.02), .2, red, .1, .03, Vector((0, 0, 1)))


out, samples = os.path.abspath(sys.argv[sys.argv.index('--') + 1]), int(sys.argv[-1])
for name, make in (('raft_log', log), ('raft_seat', seat), ('raft_mast', mast)):
    reset(); make(); studio()
    mid = Vector((0, 0, 1.05))
    c = camera(mid + VIEW * 14, mid, SPAN)
    render(os.path.join(out, name + '.png'), 720, 720, samples)
    bpy.context.view_layer.update()
    r = c.matrix_world.to_3x3().inverted()
    print('PIECE', name, 'step', [round(x / SPAN, 5) for x in (r @ Vector((LOG, 0, 0)))[:2]], 'row', [round(x / SPAN, 5) for x in (r @ Vector((0, ROW, 0)))[:2]], 'deck', [round(x / SPAN, 5) for x in (r @ (Vector((0, 0, .3)) - mid))[:2]])
