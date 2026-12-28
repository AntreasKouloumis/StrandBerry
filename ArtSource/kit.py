"""Shared Blender helpers: materials, meshes, lights and rendering for all StrandBerry art."""
import bpy, bmesh, math
from mathutils import Vector


def rgb(h):
    """Hex colour to the linear values Blender uses."""
    c = [int(h[i:i + 2], 16) / 255 for i in (1, 3, 5)]
    return [x / 12.92 if x <= .04045 else ((x + .055) / 1.055) ** 2.4 for x in c] + [1]


def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    s = bpy.context.scene
    s.render.engine = 'CYCLES'
    s.render.film_transparent = True
    s.view_settings.view_transform = 'Standard'
    s.render.image_settings.file_format = 'PNG'
    s.render.image_settings.color_mode = 'RGBA'
    s.render.use_stamp_date = s.render.use_stamp_time = s.render.use_stamp_filename = False
    s.cycles.use_denoising = True
    try:
        p = bpy.context.preferences.addons['cycles'].preferences
        p.compute_device_type = 'OPTIX'
        p.get_devices()
        for d in p.devices: d.use = True
        s.cycles.device = 'GPU'
    except Exception as e:
        print('CPU render:', e)
    w = s.world = bpy.data.worlds.new('w')
    w.use_nodes = True
    w.node_tree.nodes['Background'].inputs[0].default_value = (.94, .97, 1, 1)
    w.node_tree.nodes['Background'].inputs[1].default_value = .6
    return s


def light(at, power, size, colour=(1, 1, 1)):
    d = bpy.data.lights.new('l', 'AREA')
    d.energy, d.size, d.color = power, size, colour
    o = bpy.data.objects.new('l', d)
    o.location = at
    o.rotation_euler = (-Vector(at)).to_track_quat('-Z', 'Y').to_euler()
    bpy.context.collection.objects.link(o)


def studio():
    """Large key from the upper left, soft fill, thin rim from behind."""
    light((-4, -6, 6), 470, 4, (1, .97, .92))
    light((5, -6, 1), 90, 5)
    light((3, 5, 5), 260, 3)


def mat(colour, rough=.32, coat=.22, bump=0, scale=8, stretch=None, second=None):
    m = bpy.data.materials.new('m')
    m.use_nodes = True
    n, l = m.node_tree.nodes, m.node_tree.links
    b = n['Principled BSDF']
    b.inputs['Base Color'].default_value = rgb(colour)
    b.inputs['Roughness'].default_value = rough
    b.inputs['Coat Weight'].default_value = coat
    b.inputs['Coat Roughness'].default_value = .18
    b.inputs['Subsurface Weight'].default_value = .12
    b.inputs['Subsurface Radius'].default_value = (.25, .12, .08)
    if bump or second:
        t, mp, nz = n.new('ShaderNodeTexCoord'), n.new('ShaderNodeMapping'), n.new('ShaderNodeTexNoise')
        mp.inputs['Scale'].default_value = stretch or (1, 1, 1)
        nz.inputs['Scale'].default_value = scale
        l.new(t.outputs['Object'], mp.inputs[0]); l.new(mp.outputs[0], nz.inputs['Vector'])
        if bump:
            bp = n.new('ShaderNodeBump')
            bp.inputs['Strength'].default_value = bump
            l.new(nz.outputs[0], bp.inputs['Height']); l.new(bp.outputs[0], b.inputs['Normal'])
        if second:
            mx = n.new('ShaderNodeValToRGB')
            mx.color_ramp.elements[0].position, mx.color_ramp.elements[1].position = .38, .62
            mx.color_ramp.elements[0].color, mx.color_ramp.elements[1].color = rgb(colour), rgb(second)
            l.new(nz.outputs[0], mx.inputs[0]); l.new(mx.outputs[0], b.inputs['Base Color'])
    return m


def fade(m, low, high, z0, z1):
    """Vertical colour change on a material, in object height."""
    n, l = m.node_tree.nodes, m.node_tree.links
    t, s, r, c = n.new('ShaderNodeTexCoord'), n.new('ShaderNodeSeparateXYZ'), n.new('ShaderNodeMapRange'), n.new('ShaderNodeValToRGB')
    r.inputs[1].default_value, r.inputs[2].default_value = z0, z1
    c.color_ramp.elements[0].color, c.color_ramp.elements[1].color = rgb(low), rgb(high)
    l.new(t.outputs['Object'], s.inputs[0]); l.new(s.outputs[2], r.inputs[0]); l.new(r.outputs[0], c.inputs[0])
    l.new(c.outputs[0], n['Principled BSDF'].inputs['Base Color'])
    return m


def mesh(verts, faces, m, smooth=True):
    d = bpy.data.meshes.new('m')
    d.from_pydata([tuple(v) for v in verts], [], faces)
    b = bmesh.new(); b.from_mesh(d); bmesh.ops.recalc_face_normals(b, faces=b.faces); b.to_mesh(d); b.free()
    if smooth: d.polygons.foreach_set('use_smooth', [True] * len(d.polygons))
    o = bpy.data.objects.new('o', d)
    d.materials.append(m)
    bpy.context.collection.objects.link(o)
    return o


def ball(at, size, m, rot=(0, 0, 0), seg=48):
    b = bmesh.new()
    bmesh.ops.create_uvsphere(b, u_segments=seg, v_segments=seg // 2, radius=1)
    d = bpy.data.meshes.new('b'); b.to_mesh(d); b.free()
    d.polygons.foreach_set('use_smooth', [True] * len(d.polygons))
    o = bpy.data.objects.new('b', d)
    d.materials.append(m)
    o.location, o.scale, o.rotation_euler = at, size, rot
    bpy.context.collection.objects.link(o)
    return o


def spline(points, n, closed=False):
    """Catmull-Rom curve through points of any dimension."""
    p, out = [Vector(x) for x in points], []
    k = len(p)
    for i in range(k if closed else k - 1):
        a, b, c, d = (p[(i + j) % k] if closed else p[min(max(i + j, 0), k - 1)] for j in (-1, 0, 1, 2))
        for s in range(n):
            t = s / n
            out.append(.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3))
    if not closed: out.append(p[-1])
    return out


def lathe(profile, m, seg=96, n=8, shape=None):
    """Turn (radius, height) points around the vertical axis. shape can move every point."""
    pr = spline(profile, n)
    v = []
    for r, z in pr:
        for j in range(seg):
            a = j / seg * math.tau
            q = Vector((max(r, 1e-4) * math.sin(a), -max(r, 1e-4) * math.cos(a), z))
            v.append(shape(q) if shape else q)
    f = [(i * seg + j, i * seg + (j + 1) % seg, (i + 1) * seg + (j + 1) % seg, (i + 1) * seg + j) for i in range(len(pr) - 1) for j in range(seg)]
    return mesh(v, f, m)


def tube(points, radius, m, closed=False, seg=14):
    """Rod with round ends. radius is a number or a function of 0..1 along the rod."""
    p = [Vector(x) for x in points]; k = len(p)
    rad = radius if callable(radius) else (lambda t: radius)
    v, f, up = [], [], None
    for i, q in enumerate(p):
        d = (p[(i + 1) % k] - p[i - 1]) if closed else (p[min(i + 1, k - 1)] - p[max(i - 1, 0)])
        d.normalize()
        if up is None: up = d.orthogonal().normalized()
        up = (up - d * up.dot(d)).normalized(); side = d.cross(up)
        r = rad(i / max(k - 1, 1))
        v += [q + (up * math.cos(a) + side * math.sin(a)) * r for a in (j / seg * math.tau for j in range(seg))]
    for i in range(k if closed else k - 1):
        for j in range(seg):
            f.append((i * seg + j, i * seg + (j + 1) % seg, (i + 1) % k * seg + (j + 1) % seg, (i + 1) % k * seg + j))
    o = mesh(v, f, m)
    if not closed:
        for q, t in ((p[0], 0), (p[-1], 1)): ball(q, [rad(t)] * 3, m, seg=20)
    return o


def leaf(base, tip, width, m, lift=.15, thick=.035, side=Vector((1, 0, 0))):
    """Pointed leaf with a fold in the middle, bent upwards by lift."""
    base, tip = Vector(base), Vector(tip); v, f, n = [], [], 14
    ax = (tip - base); s = side - ax.normalized() * side.dot(ax.normalized()); s.normalize(); up = ax.normalized().cross(s)
    if up.z < 0: up = -up
    for i in range(n + 1):
        t = i / n
        c = base + ax * t + up * lift * math.sin(t * math.pi)
        w = width * math.sin(math.pi * min(1, t * .93 + .07)) ** .8
        v += [c - s * w + up * w * .22, c - up * w * .1, c + s * w + up * w * .22]
    for i in range(n):
        a = i * 3; f += [(a, a + 1, a + 4, a + 3), (a + 1, a + 2, a + 5, a + 4)]
    o = mesh(v, f, m)
    q = o.modifiers.new('s', 'SOLIDIFY'); q.thickness = thick; q.offset = 0
    q = o.modifiers.new('b', 'SUBSURF'); q.levels = q.render_levels = 2
    return o


def camera(at, to, scale):
    d = bpy.data.cameras.new('c'); d.type = 'ORTHO'; d.ortho_scale = scale
    o = bpy.data.objects.new('c', d); o.location = at
    o.rotation_euler = (Vector(to) - Vector(at)).to_track_quat('-Z', 'Y').to_euler()
    bpy.context.collection.objects.link(o); bpy.context.scene.camera = o
    return o


def render(path, w, h, samples):
    s = bpy.context.scene
    s.render.resolution_x, s.render.resolution_y, s.cycles.samples = w, h, samples
    s.render.filepath = path
    bpy.ops.render.render(write_still=True)
