"""Turns rendered pictures into the files the game uses.

blender -b --factory-startup -P pack.py -- IN_FOLDER PROJECT_FOLDER
Copies the pictures, and makes the pale seat, the soft shade and the layers of the app icon.
"""
import bpy, sys, os, glob, shutil
import numpy as np

src, project = sys.argv[sys.argv.index('--') + 1:]
art, icons = (os.path.join(project, 'Assets', 'StrandBerry', *p) for p in (('Resources', 'StrandBerry', 'Art'), ('Icons',)))


def load(path):
    im = bpy.data.images.load(path); w, h = im.size
    return np.array(im.pixels[:], dtype=np.float32).reshape(h, w, 4)


def save(path, a):
    im = bpy.data.images.new('x', a.shape[1], a.shape[0], alpha=True)
    im.pixels.foreach_set(np.ascontiguousarray(a, dtype=np.float32).ravel())
    im.filepath_raw = path; im.file_format = 'PNG'; im.save()


def resize(a, n):
    """Exact area average, with colours weighted by their alpha."""
    a = a.astype(np.float64).copy(); a[..., :3] *= a[..., 3:]
    for _ in range(2):
        c = np.concatenate([np.zeros((1,) + a.shape[1:]), np.cumsum(a, 0)]); e = np.linspace(0, len(a), n + 1)
        k = np.minimum(e.astype(int), len(a) - 1); f = (e - k)[:, None, None]
        a = (np.diff(c[k] * (1 - f) + c[k + 1] * f, axis=0) * n / len(a)).swapaxes(0, 1)
    a[..., :3] = np.where(a[..., 3:] > 1e-6, a[..., :3] / np.maximum(a[..., 3:], 1e-6), 0)
    return a


for f in glob.glob(os.path.join(src, '*.png')):
    if not os.path.basename(f).startswith(('StrandBerry', 'raft_seat')): shutil.copy(f, art)
for f in glob.glob(os.path.join(src, '*.webp')): save(os.path.join(art, os.path.basename(f)[:-5] + '.png'), load(f))

plan = load(os.path.join(src, 'raft_seat.png')); plan[..., :3] = 1
save(os.path.join(art, 'raft_plan.png'), plan)

y, x = np.mgrid[-1:1:32j, -1:1:128j]
shade = np.zeros((32, 128, 4)); shade[..., :3] = (.42, .25, .08); shade[..., 3] = np.clip(1.15 - np.sqrt(x * x + y * y), 0, 1) ** 1.2 * .5
save(os.path.join(art, 'shade.png'), shade)

# The white disc behind the number of a finished seat.
y, x = np.mgrid[-1:1:128j, -1:1:128j]
spot = np.ones((128, 128, 4)); spot[..., 3] = np.clip((.98 - np.sqrt(x * x + y * y)) * 64, 0, 1)
save(os.path.join(art, 'spot.png'), spot)

# Android cuts its icons down to the middle two thirds, so the character stays inside of them.
berry, back = load(os.path.join(src, 'StrandBerry.png')), np.array([1, 0xc9 / 255, 0x3c / 255, 1])


def placed(size, part, colour=None):
    n = round(size * part); b = resize(berry, n); o = np.zeros((size, size, 4)); p = (size - n) // 2
    if colour is not None: b[..., :3] = colour
    o[p:p + n, p:p + n] = b
    return o


def over(size, part):
    f = placed(size, part); o = f[..., 3:] * f + (1 - f[..., 3:]) * back; o[..., 3] = 1
    return o


save(os.path.join(icons, 'icon.png'), over(1024, .84))
save(os.path.join(icons, 'iconBack.png'), np.broadcast_to(back, (432, 432, 4)))
save(os.path.join(icons, 'iconFront.png'), placed(432, .58))
save(os.path.join(icons, 'iconMono.png'), placed(432, .58, 1))
for n in (24, 128, 384): save(os.path.join(src, f'StrandBerry {n}.png'), resize(berry, n))
