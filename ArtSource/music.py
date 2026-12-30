"""Makes the background music, one loop for each part of the game. Blender brings numpy, so it runs there:
blender -b --factory-startup -P music.py -- OUT_FOLDER
Every note that rings past the end comes back at the start, so a loop has no seam."""
import os, sys, wave
import numpy as np
RATE = 32000
out = sys.argv[sys.argv.index('--') + 1]
rnd = np.random.default_rng(7)

def hz(n): return 440 * 2 ** ((n - 69) / 12)
def tone(n, sec, parts, decay, attack=.004):
    """parts: (multiple of the pitch, loudness, how much faster it dies)."""
    t = np.arange(int(sec * RATE)) / RATE; v = np.zeros_like(t)
    for m, a, d in parts:
        if hz(n) * m < RATE * .45: v += a * np.sin(2 * np.pi * hz(n) * m * t) * np.exp(-t * decay * d)
    return v * np.minimum(1, t / attack) * np.minimum(1, (sec - t) / .02)
def marimba(n, d): return tone(n, 1.1, ((1, 1, 1), (3.93, .32, 3.5), (9.2, .1, 8)), 5)
def uke(n, d): return tone(n, 1.3, [(k, .9 / k ** 1.25, .7 + k * .35) for k in range(1, 9)], 3.6, .002)
def pizz(n, d): return tone(n, .5, [(k, 1 / k ** 1.5, 1 + k * .3) for k in range(1, 6)], 10, .003)
def bell(n, d): return tone(n, 2.2, ((1, .8, 1), (2.76, .35, 1.8), (5.4, .16, 3)), 2.6)
def bass(n, d): return tone(n, max(.25, d), ((1, 1, 1), (2, .35, 1.6), (3, .12, 2)), 2.4, .008)
def flute(n, d):
    t = np.arange(int((d + .12) * RATE)) / RATE; wob = 1 + .004 * np.sin(2 * np.pi * 5 * t) * np.minimum(1, t / .3)
    ph = 2 * np.pi * np.cumsum(hz(n) * wob) / RATE
    return (np.sin(ph) + .22 * np.sin(2 * ph) + .08 * np.sin(3 * ph)) * np.minimum(1, t / .05) * np.minimum(1, (d + .12 - t) / .12) * .6
def pad(n, d):
    t = np.arange(int((d + .8) * RATE)) / RATE; v = 0
    for det in (-.06, .05): 
        for k in (1, 2, 3, 4): v = v + np.sin(2 * np.pi * hz(n + det) * k * t + k) / k ** 1.7
    return v * np.minimum(1, t / .6) * np.minimum(1, (d + .8 - t) / .8) * .4
def noise(sec, low, high, decay):
    n = int(sec * RATE); f = np.fft.rfft(rnd.standard_normal(n)); q = np.fft.rfftfreq(n, 1 / RATE)
    f[(q < low) | (q > high)] = 0; v = np.fft.irfft(f, n); return v / np.abs(v).max() * np.exp(-np.arange(n) / RATE * decay)
def drum(a, b, sec, decay):
    t = np.arange(int(sec * RATE)) / RATE; return np.sin(2 * np.pi * np.cumsum(b + (a - b) * np.exp(-t * 28)) / RATE) * np.exp(-t * decay) * np.minimum(1, t / .002)
HIT = {'k': drum(150, 52, .4, 9), 'o': drum(330, 205, .3, 13), 'O': drum(250, 140, .35, 11), 's': noise(.09, 5000, 14000, 45) * .5, 'S': noise(.16, 4000, 14000, 24) * .55,
       'c': noise(.2, 900, 5000, 24) * .8, 't': drum(1500, 1100, .06, 60) * .7, 'T': drum(82, 44, .9, 4.5), 'd': drum(900, 1700, .1, 32) * .7}

class Track:
    def __init__(self, bpm, bars, beats=4): self.beat = 60 / bpm; self.beats = beats; self.n = int(round(bars * beats * self.beat * RATE)); self.dry = np.zeros(self.n); self.wet = np.zeros(self.n)
    def put(self, at, v, loud, room=.25):
        i = (int(at * self.beat * RATE) + np.arange(len(v))) % self.n; np.add.at(self.dry, i, v * loud); np.add.at(self.wet, i, v * loud * room)
    def line(self, inst, text, loud, start=0, step=.5, up=0, room=.25, swing=0):
        """text: note numbers, one for each step. '.' is a rest, '-' holds the note before."""
        w = text.replace('|', ' ').split()
        for k, x in enumerate(w):
            if x in '.-': continue
            d = 1
            while k + d < len(w) and w[k + d] == '-': d += 1
            for note in x.split('+'): self.put(start + (k + (swing if k % 2 else 0)) * step, inst(int(note) + up, d * step * self.beat), loud * (1.08 if k % 4 == 0 else .92), room)
    def beatline(self, text, loud, bars, step=.5, room=.12, swing=0):
        w = text.replace(' ', '').replace('|', '')
        for k in range(int(bars * self.beats / step)):
            x = w[k % len(w)]
            if x != '.': self.put((k + (swing if k % 2 else 0)) * step, HIT[x], loud * (1.1 if k % 4 == 0 else .85), room)
    def save(self, name, size=1.1, level=.115):
        t = np.arange(self.n) / RATE; ir = rnd.standard_normal(self.n) * np.exp(-t * 6.9 / size); ir /= np.sqrt((ir ** 2).sum())
        f = np.fft.rfft(ir); q = np.fft.rfftfreq(self.n, 1 / RATE); f *= 1 / (1 + (q / 3500) ** 2)
        v = self.dry + np.fft.irfft(np.fft.rfft(self.wet) * f, self.n)
        v = np.tanh(v * level / np.sqrt((v ** 2).mean()) * 1.05); v *= min(1, .89 / np.abs(v).max())
        with wave.open(os.path.join(out, name + '.wav'), 'wb') as w: w.setnchannels(1); w.setsampwidth(2); w.setframerate(RATE); w.writeframes((v * 32767).astype('<i2').tobytes())
        jump = abs(v[0] - v[-1]); print('TRACK', name, f'{self.n / RATE:.1f} s, peak {np.abs(v).max():.2f}, loudness {np.sqrt((v ** 2).mean()):.3f}, step at the seam {jump:.3f}, biggest step inside {np.abs(np.diff(v)).max():.3f}')

def chords(t, inst, all_, pattern, loud, beats=4, step=.5, room=.25, swing=0):
    """pattern: one character for each step. A digit is a note of the chord, x is the whole chord."""
    per = int(beats / step)
    for b, c in enumerate(all_):
        for k in range(per):
            x = pattern[k % len(pattern)]
            if x == '.': continue
            for j, note in enumerate(c if x == 'x' else [c[int(x) % len(c)] + 12 * (int(x) // len(c))]): t.put(b * beats + (k + (swing if k % 2 else 0)) * step + j * .02, inst(note, step * t.beat), loud, room)
def roots(t, all_, pattern, loud, beats=4, step=.5):
    for b, r in enumerate(all_):
        for k in range(int(beats / step)):
            x = pattern[k % len(pattern)]
            if x != '.': t.put(b * beats + k * step, bass(r + {'1': 0, '5': 7, '8': 12, '4': 5, '3': 4}[x], step * 1.6 * t.beat), loud, .05)
C, F, G, Am, Dm, Em = (60, 64, 67), (60, 65, 69), (59, 62, 67), (60, 64, 69), (62, 65, 69), (59, 64, 67)

# Home: a lazy beach tune with a ukulele and a marimba.
t = Track(104, 8); p = [C, Am, F, G, C, Am, F, G]
chords(t, uke, p, 'x.xx.xxx', .28, swing=.12); roots(t, [36, 33, 41, 43] * 2, '1..51.5.', .75)
t.line(marimba, '76 . 79 . 76 74 72 . | 69 . 72 . 76 - . . | 77 . 76 . 74 72 69 . | 71 . 74 . 79 - . . | 76 . 79 . 84 83 79 . | 81 . 79 . 76 - . . | 77 76 74 . 72 . 69 . | 71 74 72 - - . . .', .55, swing=.12)
t.beatline('s.S.s.Ss', .16, 8, swing=.12); t.beatline('k...o.k...k.o.oO', .32, 8, .25); t.save('home')

# A turn: lighter, so that nobody gets tired of it.
t = Track(96, 8); p = [Am, F, C, G, Am, F, G, C]
chords(t, uke, p, '0.12.1.2', .3); roots(t, [33, 41, 36, 43, 33, 41, 43, 36], '1.....5.', .7)
t.line(marimba, '. . . . 76 . 74 . | 72 . . . . . . . | . . . . 79 . 76 . | 74 . . . . . 71 . | 72 . 76 . 81 . . . | . . 77 . 76 . 72 . | 74 . 71 . 67 . . . | 72 . . . . . . .', .5)
t.beatline('s.s.s.sS', .13, 8); t.beatline('k.....o.', .28, 8); t.save('day')

# Fishing: quick and bouncy, with a small run each time something swims past.
t = Track(132, 8); p = [Dm, Dm, G, G, F, F, Am, Am]
chords(t, pizz, p, '.x.x.x.x', .4); roots(t, [38, 38, 43, 43, 41, 41, 45, 45], '1.5.1.5.', .75)
t.line(marimba, '74 77 81 77 74 . . . | 74 77 81 82 81 . . . | 79 83 86 83 79 . . . | 86 83 79 77 74 . . . | 77 81 84 81 77 . . . | 77 81 84 86 84 . . . | 81 84 88 84 81 . 76 . | 81 79 76 74 73 . . .', .5)
t.beatline('k.c.k.ct', .28, 8); t.beatline('ssSsssSs', .12, 8); t.save('fish', .7)

# Water: drips and bells.
t = Track(88, 8); p = [(60, 67, 74, 76), (57, 64, 72, 76), (53, 60, 69, 76), (55, 62, 71, 74)] * 2
chords(t, bell, p, '0.2.1.3.2.3.1.2.', .3, step=.25, room=.6); roots(t, [36, 33, 41, 43] * 2, '1.......', .7)
t.line(bell, '88 . . 91 . . 86 . | . . 84 . . . . . | 81 . . 84 . . 88 . | . . 86 . . . . . | 88 . . 91 . . 93 . | . . 91 . . . . . | 89 . . 88 . . 84 . | 83 . 86 . . . . .', .3, room=.7)
t.beatline('d......d..d.....', .25, 8, .25, .6); t.beatline('k.......', .22, 8); t.save('water', 2)

# The wreck: tiptoe through a dark ship.
t = Track(108, 8); p = [(57, 60, 64), (57, 60, 63), (57, 60, 62), (56, 59, 64)] * 2
t.line(pizz, '45 . 52 . 51 . 50 . | 45 . 52 . 51 . 48 . | 50 . 53 . 52 . 50 . | 52 . 56 . 52 . 47 . ' * 2, .75, swing=.2)
chords(t, pizz, p, '..x...x.', .32, swing=.2)
t.line(marimba, '. . . . . . . . | . . 69 71 72 . 75 . | 74 . . . . . . . | . . 71 . 68 . 64 . | . . . . . . . . | . . 81 80 81 . 84 . | 77 . 74 . 71 . . . | 68 . 71 . 69 . . .', .42, swing=.2, room=.5)
t.beatline('t...t..tt...t.t.', .2, 8, .25, .4); t.save('wreck', 1.5)

# The jungle: drums far away and a low chord that never settles.
t = Track(84, 8)
for b, c in enumerate([(38, 45, 50), (38, 45, 51)] * 2): 
    for n in c: t.put(b * 8, pad(n, 8 * t.beat), .5, .5)
t.beatline('O..o..O.oo..O...', .45, 8, .25, .5); t.beatline('T.......', .5, 8); t.beatline('s.s.s.s.', .08, 8, .5, .5)
t.line(flute, '. . . . 74 - 75 74 | 69 - - - . . . . | . . . . . . . . | . . . . 81 80 77 - | 74 - - . . . . . | . . 75 - 74 - 70 - | 69 - - - - . . . | . . . . . . . .', .17, room=1); t.save('jungle', 2.6)

# The evening: count the food by the fire.
t = Track(76, 8); p = [(53, 57, 60, 64), (52, 55, 59, 62), (50, 53, 57, 60), (52, 55, 60, 64)] * 2
chords(t, uke, p, '0.1.2.3.', .34, room=.5); roots(t, [41, 40, 38, 36] * 2, '1.......', .7)
t.line(flute, '. . 81 - - 79 76 - | 74 - - - . . . . | . . 77 - - 76 74 - | 72 - - - . . . . | . . 81 - - 84 83 - | 79 - - - . . 76 - | 74 - - 72 69 - - - | 72 - - - - . . .', .3, room=.7)
t.beatline('s...S...', .08, 8); t.save('night', 2)

# The vote and the pact: a clock and a pulse that does not let go.
t = Track(120, 8); p = [(57, 60, 64), (57, 60, 65), (56, 59, 62), (57, 60, 64)] * 2
t.line(bass, '33 33 . 33 33 . 33 . | 29 29 . 29 29 . 29 . | 28 28 . 28 28 . 28 . | 33 33 . 33 33 . 32 . ' * 2, .75)
chords(t, pizz, p, '0121012101210121', .3, step=.25); t.beatline('t...t...', .3, 8, .5, .3); t.beatline('T......T', .45, 8)
t.line(flute, '. . . . . . . . | . . . . . . . . | . . . . . . . . | . . . . . . . . | 76 - - - 77 - - - | 81 - - - 80 - - - | 77 - - - 76 - 74 - | 76 - - - - - . .', .22, room=.7); t.save('vote', 1.4)

# Home at last.
t = Track(126, 8); p = [C, F, G, C, Am, F, G, C]
chords(t, uke, p, 'x.xx.xxx', .3); roots(t, [36, 41, 43, 36, 45, 41, 43, 36], '1.5.1.55', .8)
t.line(marimba, '79 79 79 . 84 . 79 . | 81 81 81 . 84 . 81 . | 83 83 83 . 86 . 83 . | 84 . 88 . 84 . . . | 88 . 84 . 81 . 84 . | 89 . 84 . 81 . 84 . | 86 . 83 . 79 81 83 . | 84 . 88 . 91 . . .', .55); t.line(bell, '84 . . . . . . . ' * 8, .2)
t.beatline('k.c.kkc.', .34, 8); t.beatline('sSsSsSsS', .13, 8); t.save('win')

# Nobody got home.
t = Track(66, 8); p = [(57, 60, 64), (53, 57, 60), (50, 53, 57), (52, 56, 59)] * 2
chords(t, uke, p, '0.1.2.1.', .34, room=.6); roots(t, [33, 41, 38, 40] * 2, '1.......', .7)
t.line(flute, '76 - - 74 72 - 71 - | 69 - - - . . . . | 77 - - 76 74 - 72 - | 71 - - - . . . . | 76 - - 77 81 - 76 - | 72 - - - 69 - . . | 74 - 72 - 71 - 68 - | 69 - - - - - . .', .34, room=.8); t.save('lose', 2.4)

# The newspaper: a ragtime piano in the office of the paper, with a typewriter that rings at the end of each line.
def piano(n, d): return tone(n, 1.2, [(k * (1 + .0004 * k * k), .9 / k ** 1.35, .6 + k * .3) for k in range(1, 10)], 4.2, .002)
def key(n, d): return tone(n, .07, ((1, 1, 1), (2.7, .6, 1.5)), 70, .001) + .5 * noise(.07, 2500, 12000, 90)
t = Track(104, 16); A7, D7, G7, Fd = (61, 64, 67), (60, 62, 66), (59, 62, 65), (60, 63, 66)
p = [C, A7, D7, G7, C, A7, D7, C] + [F, Fd, C, A7, D7, G7, C, G7]
chords(t, piano, p, '..x...x.', .3)
for b, (r, o) in enumerate(zip([36, 33, 38, 43, 36, 33, 38, 36, 41, 42, 43, 45, 38, 43, 36, 43], [43, 40, 45, 38, 43, 40, 43, 43, 36, 39, 40, 40, 45, 38, 43, 38])):
    for beat, n in ((0, r), (2, o)): t.put(b * 4 + beat, piano(n, 1), .6, .1); t.put(b * 4 + beat, bass(n, .5), .35, .05)
t.line(piano, """
76 . 79 76 . 79 84 . 83 84 . 79 76 . 72 . | 73 . 76 79 . 76 81 - - . 79 . 76 . 73 . | 74 . 78 81 . 78 84 . 81 . 78 81 . 78 74 . | 79 . 77 74 . 71 74 - - . 77 . 79 . 80 .
76 . 79 76 . 79 84 . 83 84 . 88 86 . 84 . | 85 . 81 79 . 76 79 - - . 81 . 79 . 76 . | 78 . 81 84 . 81 78 . 77 . 79 83 . 86 83 . | 84 . 79 76 . 79 84 - - . . . 72 . 84 .
81 . 84 81 . 77 81 - 84 . 86 84 . 81 77 . | 78 . 81 84 . 81 78 - 84 . 87 84 . 81 78 . | 79 . 84 88 . 84 79 - 88 . 86 84 . 79 76 . | 85 . 88 85 . 81 79 - - . 76 . 77 . 79 .
78 81 84 81 . 78 74 - 81 . 78 . 74 . 72 . | 71 74 77 79 . 77 74 - 83 . 79 . 77 . 74 . | 72 . 76 79 . 84 88 - 84 . 79 . 76 . 72 . | 74 . 71 74 . 77 79 - - . 77 . 74 . 71 .""", .5, step=.25)
for b in range(16):
    # The typewriter: a run of keys, a rest, and after four bars the bell and the carriage that slides back.
    for k, x in enumerate('x.xx.xx.x.xxx...' if b % 2 == 0 else 'xx.x.xxx..x.x...'):
        if x == 'x' and not (b % 4 == 3 and k > 7): t.put(b * 4 + k * .25, key(93 + (k * 5 + b) % 4, .1), .2, .2)
    if b % 4 == 3: t.put(b * 4 + 2.5, bell(96, 1), .3, .5); t.put(b * 4 + 3, noise(.34, 1200, 7000, 5) * np.linspace(.3, 1, int(.34 * RATE)), .16, .2)
t.beatline('s...S...', .09, 16); t.save('news', .8)
