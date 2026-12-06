# Builds the itch.io cover (630x500) from the game's own sprites.
# Run from the project root: python Promo/make_cover.py Promo/cover_630x500.png 420
# The last argument picks where the starfield is cut from Space.png.
import sys
from PIL import Image, ImageDraw, ImageFont

A = 'Assets/Sprites/'
OUT = sys.argv[1]
W, H = 126, 100          # art pixels; x5 = 630x500
SCALE = 5

def frame(path, w, i=0):
    im = Image.open(A + path).convert('RGBA')
    return im.crop((i * w, 0, i * w + w, im.height))

def trim(im):
    return im.crop(im.getbbox())

canvas = Image.new('RGBA', (W, H), (8, 10, 24, 255))

# starfield from the game's own space background
space = Image.open(A + 'Space.png').convert('RGBA')
sx = int(sys.argv[2]) if len(sys.argv) > 2 else 400
canvas.alpha_composite(space.crop((sx, 120, sx + W, 120 + H)))

def put(im, cx, by):
    """place by bottom centre"""
    canvas.alpha_composite(im, (int(cx - im.width / 2), int(by - im.height)))

# the dream bubble above the sleeper
d0 = ImageDraw.Draw(canvas)
fill, edge = (34, 48, 98, 255), (155, 181, 221, 255)
d0.ellipse((13, 23, 113, 66), fill=fill, outline=edge)
for (x, y, r) in ((55, 71, 2), (60, 76, 1)):
    d0.ellipse((x - r, y - r, x + r, y + r), fill=fill, outline=edge)

# the dream: things from the ship float inside it
put(trim(frame("NPC's/White_Astronout_Idle.png", 24)), 36, 60)
put(trim(frame("NPC's/Idle_Pedro.png", 38)), 90, 61)
put(trim(frame('Collectibles/TheBomb.png', 9)), 58, 44)
put(trim(Image.open(A + 'Collectibles/Green_Card.png').convert('RGBA')), 68, 58)

# the dreamer
put(trim(frame('Character Sprites/CharacterSleeping.png', 38, 0)), 63, 97)

# title, drawn with the game's pixel font without smoothing
font = ImageFont.truetype('Assets/Resources/Fonts/alagard.ttf', 16)
layer = Image.new('RGBA', (W, H), (0, 0, 0, 0))
d = ImageDraw.Draw(layer)
d.fontmode = '1'
text = 'DAYDREAM'
bb = d.textbbox((0, 0), text, font=font)
tx = (W - (bb[2] - bb[0])) // 2 - bb[0]
ty = 4 - bb[1]
outline = (14, 40, 77, 255)
for dx, dy in ((-1, 0), (1, 0), (0, -1), (0, 1), (1, 1), (0, 2), (1, 2)):
    d.text((tx + dx, ty + dy), text, font=font, fill=outline)
d.text((tx, ty), text, font=font, fill=(255, 217, 138, 255))
canvas.alpha_composite(layer)

big = canvas.resize((W * SCALE, H * SCALE), Image.NEAREST).convert('RGB')
big.save(OUT)
print(big.size, 'colors', len(big.getcolors(1 << 16)))
