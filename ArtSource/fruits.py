"""The eight characters in six moods, and the app icon.

blender -b --factory-startup -P fruits.py -- OUT_FOLDER WIDTH SAMPLES [fruit,fruit] [mood,mood]
blender -b --factory-startup -P fruits.py -- OUT_FOLDER icon SAMPLES

A body is about 2 units wide with its middle at 0. The face looks towards -y.
"""
import sys, os, math, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *
from mathutils import Matrix
from mathutils.bvhtree import BVHTree

HUE = ['#ffb010', '#f0203a', '#68c41c', '#4470fa', '#ff7a10', '#9648e8', '#ff8782', '#94582e']
DEEP = ['#ff8f1a', '#d3163a', '#52ad22', '#2f50dc', '#f56a10', '#7a36c8', '#ff6f7c', '#74431f']
INK = '#1b2530'
LIP = .052          # one lip thickness for every mouth and every fruit


def grooves(m, low, high):
    """Darker colour in the hollows of a relief."""
    n, l = m.node_tree.nodes, m.node_tree.links
    g, r = n.new('ShaderNodeNewGeometry'), n.new('ShaderNodeValToRGB')
    r.color_ramp.elements[0].position, r.color_ramp.elements[1].position = .43, .51
    r.color_ramp.elements[0].color, r.color_ramp.elements[1].color = rgb(low), rgb(high)
    l.new(g.outputs['Pointiness'], r.inputs[0]); l.new(r.outputs[0], n['Principled BSDF'].inputs['Base Color'])
    return m


def round_profile(r, top=0, low=0):
    """A circle. top and low pull the upper and lower tip out (or in, below 0)."""
    p = [(r * math.sin(k / 24 * math.pi), -r * math.cos(k / 24 * math.pi)) for k in range(25)]
    return [(x, z + (top if z > 0 else -low) * math.exp(-(x / .2) ** 2)) for x, z in p]


def body(i):
    skin = mat(HUE[i])
    green, dark, stem = mat('#3cc45c', .38, .2), mat('#22a34a', .38, .2), mat('#8f5a30', .6, 0)
    def stalk(z, lean=.08): tube(spline([(0, 0, z - .1), (lean * .3, 0, z + .15), (lean, 0, z + .34)], 6), lambda t: .06 + .015 * t, stem)
    def one_leaf(z): leaf((.05, 0, z + .1), (1.02, -.2, z + .4), .25, green, .2)

    if i == 0:      # Pineapple: an egg with raised diamonds
        def dia(q):
            a, h = math.atan2(q.x, -q.y), q.z
            u, w = (a * 7 / math.pi + h * 3.3), (a * 7 / math.pi - h * 3.3)
            k = min(abs(math.sin(u * math.pi / 2)), 1) * min(abs(math.sin(w * math.pi / 2)), 1)
            return q * (1 + .075 * k ** .55 * min(1, (1.02 - abs(h)) * 4))
        o = lathe([(.92 * math.sin(k / 24 * math.pi), -1.02 * math.cos(k / 24 * math.pi)) for k in range(25)], grooves(skin, '#ee8c0c', '#ffc428'), 260, 10, dia)
        random.seed(3)
        for ring, (n, out, up, w) in enumerate([(9, .62, .42, .15), (8, .42, .72, .14), (5, .18, .95, .12)]):
            for k in range(n):
                a = (k + ring * .5) / n * math.tau
                d = Vector((math.sin(a), -math.cos(a), 0))
                leaf(Vector((0, 0, .9)) + d * .1, Vector((0, 0, .95 + up)) + d * out, w, (green, dark)[(k + ring) % 2], -.08, side=Vector((-d.y, d.x, 0)))
    elif i == 1:    # Strawberry
        o = lathe([(0, -1.06), (.34, -.97), (.72, -.62), (.98, -.12), (1.08, .35), (.99, .73), (.66, .96), (.2, .98), (0, .92)], skin, 128, 12)
        seed, tree = mat('#ffd34d', .35, .3), tree_of(o)
        for r, (z, n) in enumerate([(.7, 12), (.38, 13), (.04, 13), (-.32, 11), (-.64, 8), (-.88, 5)]):
            for k in range(n):
                a = (k + .5 * (r % 2)) / n * math.tau
                d = Vector((math.sin(a), -math.cos(a), 0))
                p, nm, _, _ = tree.ray_cast(d * 4 + Vector((0, 0, z)), -d)
                if d.y < -.55 and -.75 < z < .6 and abs(p.x) < .74: continue     # the face stays clear
                ball(p, (.05, .03, .075), seed, nm.to_track_quat('-Y', 'Z').to_euler(), 20)
        for k in range(8):
            a = (k + .5) / 8 * math.tau
            d = Vector((math.sin(a), -math.cos(a), 0))
            leaf(Vector((0, 0, .98)), Vector((0, 0, .74 + .08 * (k % 2))) + d * 1.0, .2, (green, dark)[k % 2], .2, .05, Vector((-d.y, d.x, 0)))
        tube(spline([(0, 0, .95), (.02, 0, 1.15), (.1, 0, 1.36)], 6), lambda t: .07 - .012 * t, green)
    elif i == 2:    # Lime
        o = lathe(round_profile(1.04, .12, .06), mat(HUE[2], bump=.04, scale=30), 128, 4)
        stalk(1.1); one_leaf(1.1)
    elif i == 3:    # Blueberry
        o = lathe(round_profile(1.02), skin, 128, 4)
        crown = mat('#2a45c4', .42, .15)
        for k in range(6):
            a = (k + .5) / 6 * math.tau; d = Vector((math.sin(a), -math.cos(a), 0))
            leaf(Vector((0, 0, .9)) + d * .2, Vector((0, 0, 1.24)) + d * .5, .17, crown, -.05, .06, Vector((-d.y, d.x, 0)))
        ball((0, 0, .93), (.24, .24, .06), mat('#1c2f8c'))
    elif i == 4:    # Orange
        o = lathe(round_profile(1.05, -.06), mat(HUE[4], .34, .22, .07, 34), 128, 4)
        stalk(1.0); one_leaf(1.0)
    elif i == 5:    # Grapes around a smooth middle that carries the face
        o = ball((0, -.08, 0), (.92, .92, .92), skin, seg=96)
        for n, z, r, s in [(5, .82, .4, .3), (8, .5, .78, .33), (9, .08, .9, .33), (8, -.34, .78, .33), (6, -.72, .5, .31)]:
            for k in range(n):
                a = (k + (.5 if n % 2 else 0)) / n * math.tau
                if -math.cos(a) * r < -.3 and abs(z) < .6: continue
                ball((math.sin(a) * r, -math.cos(a) * r * .9 + .08, z), [s] * 3, skin)
        ball((0, 0, .92), [.28] * 3, skin); ball((0, 0, -.95), [.26] * 3, skin)
        stalk(1.12, -.18); one_leaf(1.12)
    elif i == 6:    # Peach with a groove from the stalk to the brow
        def groove(q):
            k = math.exp(-(q.x / .1) ** 2) * max(0, min(1, (q.z - .35) * 1.6)) * (1 if q.y < .3 else .3)
            return q * (1 - .1 * k)
        o = lathe(round_profile(1.05, -.1), fade(mat(HUE[6], .42, .12), '#ffc98a', '#ff8088', -.9, .5), 200, 6, groove)
        stalk(.98); one_leaf(.98)
    else:           # Coconut
        o = lathe(round_profile(1.05, .04), mat(HUE[7], .6, .05, .4, 9, (3.5, 3.5, .7), '#ab6a38'), 128, 4)
        hair = mat('#6b3f20', .7, 0); random.seed(5)
        for k in range(15):
            a = k * 2.4; d = Vector((math.sin(a), -math.cos(a), 0)); r = .1 + .32 * random.random()
            leaf(Vector((0, 0, .9)) + d * .12, Vector((0, 0, 1.12 + .3 * random.random())) + d * r, .07, hair, -.03, .04, Vector((-d.y, d.x, 0)))
    foot = mat(DEEP[i])
    for s in (-1, 1): ball((s * .4, -.16, -1.1), (.33, .4, .17), foot, (0, 0, s * .2))
    return o


def tree_of(o):
    bpy.context.view_layer.update()
    v = [o.matrix_world @ x.co for x in o.data.vertices]
    return BVHTree.FromPolygons(v, [tuple(p.vertices) for p in o.data.polygons])


class Face:
    """Lays eyes, brows and mouth on the front of a body."""
    def __init__(self, o):
        self.tree = tree_of(o)
        self.ink, self.white = mat(INK, .3, .4), mat('#ffffff', .2, .6)

    def on(self, x, z, out=0):
        p = None
        while p is None:        # beside the body: move to its edge
            p, n, _, _ = self.tree.ray_cast(Vector((x, -5, z)), Vector((0, 1, 0)))
            x, z = x * .95, z * .97
        return p + n * out

    def line(self, pts, r=LIP, closed=False, n=10, out=.012):
        return tube([self.on(p.x, p.y, out) for p in (Vector(q) for q in spline(pts, n, closed))], r, self.ink, closed)

    def eye(self, s, size=1, pupil=.145, look=(0, 0), lid=None, tilt=.42):
        x, z = s * .355, .17
        c = self.on(x, z, -.02)
        turn = s * .22
        rx, ry, rz = .285 * size, .16, .335 * size
        ball(c, (rx, ry, rz), self.white, (0, 0, turn))
        def front(dx, dz, out=0):
            u, w = dx / rx, dz / rz
            d = Vector((dx, -ry * math.sqrt(max(0, 1 - u * u - w * w)) - out, dz))
            return c + Vector((d.x * math.cos(turn) - d.y * math.sin(turn), d.x * math.sin(turn) + d.y * math.cos(turn), d.z))
        dx, dz = look[0] - s * .035, look[1]
        ball(front(dx, dz, -.012), (pupil, .045, pupil), self.ink, (0, 0, turn))
        ball(front(dx - pupil * .36, dz + pupil * .4, .022), (pupil * .32, .02, pupil * .32), self.white, (0, 0, turn), 20)
        if lid:
            # The upper part of a slightly larger ball, cut along the brow line.
            b = bmesh.new(); bmesh.ops.create_uvsphere(b, u_segments=64, v_segments=40, radius=1)
            at, slope = .16, s * tilt
            for q in b.verts: q.co = Vector((q.co.x * rx * 1.09, q.co.y * (ry + .035), q.co.z * rz * 1.09))
            bmesh.ops.bisect_plane(b, geom=b.verts[:] + b.edges[:] + b.faces[:], plane_co=(0, 0, at * rz), plane_no=(-slope, 0, 1), clear_inner=True)
            d = bpy.data.meshes.new('lid'); b.to_mesh(d); b.free()
            d.polygons.foreach_set('use_smooth', [True] * len(d.polygons)); d.materials.append(lid)
            o = bpy.data.objects.new('lid', d); o.location = c; o.rotation_euler = (0, 0, turn)
            q = o.modifiers.new('s', 'SOLIDIFY'); q.thickness = .03; q.offset = 1
            bpy.context.collection.objects.link(o)
            # The brow lies on the edge of the lid and is exactly as wide as the eye.
            ex, ey, ez, pts = rx * 1.09, ry + .065, rz * 1.09, []
            for k in range(25):
                u = (k / 12 - 1) * .93 * ex; w = at * rz + slope * u
                y = -ey * math.sqrt(max(.05, 1 - (u / ex) ** 2 - (w / ez) ** 2))
                pts.append(c + Vector((u * math.cos(turn) - y * math.sin(turn), u * math.sin(turn) + y * math.cos(turn), w)))
            tube(pts, .052, self.ink)

    def brow(self, s, z=.70):
        """Raised brow for a worried face. Same shape on every fruit, inner end up."""
        self.line([(s * .19, z), (s * .38, z - .015), (s * .58, z - .10)], .045, out=.02)

    # Both smiles use this lower lip, so they are the same mouth, once closed and once open.
    SMILE = [(-.46, -.30), (-.36, -.475), (-.16, -.60), (.08, -.61), (.32, -.50), (.46, -.30)]

    def smile(self):
        self.line(self.SMILE)

    def laugh(self):
        ring = [Vector(p) for p in spline(self.SMILE, 10)]
        ring += [Vector(p) for p in spline([(.46, -.30), (.23, -.315), (0, -.322), (-.23, -.315), (-.46, -.30)], 8)][1:-1]
        self.fill(ring, '#7c1626', .006)
        # The tongue follows the lower lip.
        low = [Vector((x, -.47 + .03 * math.cos((x - .02) * 9))) for x in [-.2 + .02 * k for k in range(23)]]
        arc = [p for p in ring[:51] if -.21 < p.x < .25 and p.y < -.42]
        self.fill(arc + low[::-1], '#ff6b78', .022)
        tube([self.on(p.x, p.y, .012) for p in ring], LIP, self.ink, True)

    def fill(self, ring, colour, out):
        c = sum(ring, Vector((0, 0))) / len(ring); n, k = len(ring), 6
        v = [self.on(*(c + (p - c) * (j / k)), out) for j in range(1, k + 1) for p in ring] + [self.on(c.x, c.y, out)]
        f = [(j * n + i, j * n + (i + 1) % n, (j + 1) * n + (i + 1) % n, (j + 1) * n + i) for j in range(k - 1) for i in range(n)]
        f += [(k * n, (i + 1) % n, i) for i in range(n)]
        mesh(v, f, mat(colour, .4, .2))


def tint(colour, part):
    """Mixes one colour into everything that is there so far."""
    t = rgb(colour)
    def mix(c): return [c[k] * (1 - part) + t[k] * part for k in range(3)] + [1]
    for m in bpy.data.materials:
        for n in m.node_tree.nodes if m.node_tree else ():
            if n.type == 'BSDF_PRINCIPLED': n.inputs['Base Color'].default_value = mix(n.inputs['Base Color'].default_value)
            if n.type == 'VALTORGB':
                for e in n.color_ramp.elements: e.color = mix(e.color)


def character(i, mood):
    o = body(i)
    if mood == 'hungry': tint('#e9e2d0', .3)
    if mood == 'sick': tint('#7fc043', .25)
    f = Face(o)
    if mood == 'ok':
        for s in (-1, 1): f.eye(s, 1, .155, (.03, -.02))
        f.laugh()
    elif mood == 'sly':
        lid = mat(DEEP[i])
        for s in (-1, 1):
            f.eye(s, 1, .15, (.05, -.07), lid)
        f.smile()
    elif mood == 'scared':
        for s in (-1, 1):
            f.eye(s, 1.1, .085, (0, 0))
            f.brow(s)
        f.line([(-.30, -.52), (-.2, -.43), (-.1, -.52), (0, -.43), (.1, -.52), (.2, -.43), (.30, -.52)])
    elif mood == 'hungry':
        # Begging eyes, the tongue hangs out and the mouth waters.
        for s in (-1, 1):
            f.eye(s, 1.08, .17, (0, .05))
            f.brow(s, .72)
        ring = [Vector((.25 * math.cos(k / 40 * math.tau), -.47 + .15 * math.sin(k / 40 * math.tau))) for k in range(40)]
        f.fill(ring, '#7c1626', .006)
        tube([f.on(p.x, p.y, .012) for p in ring], LIP, f.ink, True)
        tongue = mat('#ff6b78', .3, .4)
        ball(f.on(.03, -.62, .05), (.135, .07, .17), tongue)
        drool = mat('#58cdfa', .08, 1)
        ball(f.on(-.21, -.70, .05), (.05, .045, .10), drool); ball(f.on(-.21, -.93, .05), (.065, .055, .085), drool)
    elif mood == 'sick':
        # Heavy lids, a thermometer, and a plaster with the two marks of the snake.
        lid = mat('#5f9a35')
        for s in (-1, 1): f.eye(s, 1, .13, (0, -.1), lid, -.35)
        f.line([(-.32, -.50), (-.2, -.43), (-.06, -.50), (.08, -.43), (.22, -.50), (.32, -.45)])
        a = f.on(.1, -.46, .03); b = a + Vector((.42, -.42, .16))
        tube([a, b], .05, f.white); ball(b, (.085, .085, .085), mat('#f0203a', .15, .8)); tube([a + (b - a) * .45 + Vector((0, -.045, .02)), b + Vector((0, -.03, .015))], .02, mat('#f0203a'))
        for turn in (.6, -.75):
            ring = []
            for x, z in ((-.2, -.075), (.2, -.075), (.2, .075), (-.2, .075)):
                for k in range(6):
                    t = k / 6; nx, nz = {(-.2, -.075): (.2, -.075), (.2, -.075): (.2, .075), (.2, .075): (-.2, .075), (-.2, .075): (-.2, -.075)}[(x, z)]
                    u, w = x + (nx - x) * t, z + (nz - z) * t
                    ring.append(Vector((-.52 + u * math.cos(turn) - w * math.sin(turn), -.28 + u * math.sin(turn) + w * math.cos(turn))))
            f.fill(ring, '#fff1dc', .035 if turn > 0 else .05)
        for x in (-.56, -.48): ball(f.on(x, -.28, .055), (.022, .015, .022), mat('#f0203a'), seg=16)
    else:
        for s in (-1, 1):
            for k in (-1, 1): f.line([(s * .33 - .15, .15 - .15 * k), (s * .33 + .15, .15 + .15 * k)], .058)
        f.line([(-.24, -.45), (.24, -.45)])


def shoot(path, w, h, samples, scale=3.5, z=.24):
    # A slight turn to the left, so nobody looks stiff.
    bpy.context.view_layer.update()
    for o in bpy.context.scene.objects: o.matrix_world = Matrix.Rotation(math.radians(-13), 4, 'Z') @ o.matrix_world
    studio()
    camera((0, -12, z + 1.5), (0, 0, z), scale)
    render(path, w, h, samples)


a = sys.argv[sys.argv.index('--') + 1:]
out, samples = os.path.abspath(a[0]), int(a[2])
if a[1] == 'icon':
    reset(); character(1, 'sly')
    shoot(os.path.join(out, 'StrandBerry.png'), 1024, 1024, samples, 2.76, .06)
else:
    w = int(a[1])
    for i in [int(x) for x in a[3].split(',')] if len(a) > 3 else range(8):
        for mood in a[4].split(',') if len(a) > 4 else ('ok', 'sly', 'scared', 'dead'):
            reset(); character(i, mood)
            shoot(os.path.join(out, f'fruit_{i}_{mood}.png'), w, round(w * 134 / 120), samples)
