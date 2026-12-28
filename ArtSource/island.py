"""Writes the three flat backdrops (day, dusk, storm) as SVG: python island.py OUT_FOLDER
Each is 400 x 320 units. Open them in a browser at 1200 x 960 to save the PNG files.
Every thing in the picture is one flat colour: sky, sun, cloud, sea, sand, trunk and leaves."""
import sys, os
COLOURS = {  # sky, sun, cloud, sea, sand, trunk, leaves
    'day': ('#8fdcf5', '#ffe066', '#ffffff', '#1b9fc4', '#f7c36c', '#a4652f', '#1f9a50'),
    'dusk': ('#ffab7d', '#ffe9a3', '#ffd2b5', '#2b7299', '#f3b86c', '#8a4d2b', '#1f7a4d'),
    'storm': ('#4b6c82', '', '#7893a3', '#1c5468', '#b99c6c', '#6b4a33', '#1d5c48')}
LEAVES = ('M74 122C54 88 22 82-6 104 26 104 52 110 74 122Z', 'M74 122C94 88 126 82 154 104 122 104 96 110 74 122Z', 'M74 122C44 114 16 130 8 164 32 140 54 128 74 122Z',
          'M74 122C104 114 132 130 140 164 116 140 94 128 74 122Z', 'M74 122C58 98 64 76 80 64 92 82 90 102 74 122Z')


def cloud(x, y, s, c):
    return f'<g transform="translate({x} {y}) scale({s})" fill="{c}"><rect y="20" width="100" height="26" rx="13"/><circle cx="42" cy="22" r="22"/><circle cx="68" cy="27" r="15"/></g>'


def scene(mode):
    sky, sun, white, sea, sand, trunk, green = COLOURS[mode]
    light = f'<circle cx="364" cy="84" r="23" fill="{sun}"/>' if sun else '<path d="M352 0 322 58H342L326 104 372 42H350L374 0Z" fill="#ffe27a"/>'
    return f'''<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 400 320" width="100%" height="100%"><rect width="400" height="320" fill="{sky}"/>
{light}{cloud(12, 14, .5, white)}{cloud(262, 84, .5, white)}
<rect y="114" width="400" height="206" fill="{sea}"/>
<ellipse cx="190" cy="340" rx="290" ry="104" fill="{sand}"/>
<path d="M50 254C60 214 60 168 70 120H81C74 168 78 214 78 254Q64 262 50 254Z" fill="{trunk}"/>
<g fill="{green}">{''.join(f'<path d="{d}"/>' for d in LEAVES)}</g><g fill="{trunk}"><circle cx="67" cy="127" r="7"/><circle cx="82" cy="127" r="7"/></g></svg>'''


if __name__ == '__main__':
    for m in COLOURS:
        with open(os.path.join(sys.argv[1], f'island_{m}.svg'), 'w') as f: f.write(scene(m))
