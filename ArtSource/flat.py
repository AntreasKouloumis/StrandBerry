"""Draws the two flat pictures jungle.svg and rays.svg: python flat.py. Export both as 1024 x 1024 PNG with a transparent background."""
import math, os, random
here = os.path.dirname(os.path.abspath(__file__)); r = random.Random(4)
def at(a, d): return f'{500 + d * math.cos(a):.1f} {500 + d * math.sin(a):.1f}'
def leaf(a, base, tip, w, colour, rib):
    mid = (base + tip) / 2; bend = r.uniform(-.09, .09); b = a + bend
    return (f'<path d="M{at(a, base)}Q{at(a - w / mid, mid)} {at(b, tip)}Q{at(a + w / mid, mid)} {at(a, base)}Z" fill="{colour}"/>'
            f'<path d="M{at(a, base)}Q{at(a, mid)} {at(b, tip + 26)}" fill="none" stroke="{rib}" stroke-width="5" stroke-linecap="round"/>')
out = ['<path fill-rule="evenodd" fill="#1d6b45" d="M-300 -300H1300V1300H-300ZM500 60A440 440 0 0 0 500 940A440 440 0 0 0 500 60Z"/>']
for n, base, lo, hi, w, colour, rib in ((22, 560, 255, 330, 105, '#1d6b45', '#175838'), (18, 580, 310, 380, 95, '#27895a', '#1f7049'), (15, 600, 370, 430, 90, '#39a86c', '#2c8c58')):
    for k in range(n): out.append(leaf((k + r.uniform(-.25, .25)) / n * math.tau, base, r.uniform(lo, hi), w, colour, rib))
open(os.path.join(here, 'jungle.svg'), 'w').write('<svg xmlns="http://www.w3.org/2000/svg" viewBox="-300 -300 1600 1600" width="100%" height="100%">' + ''.join(out) + '</svg>')
rays = ''.join(f'<path d="M500 500L{at(k / 14 * math.tau, 720)} {at((k + .5) / 14 * math.tau, 720)}Z"/>' for k in range(14))
open(os.path.join(here, 'rays.svg'), 'w').write('<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1000 1000" width="100%" height="100%" fill="#ffffff">' + rays + '</svg>')
