"""Original faceted class portraits and glyph atlas. Run from project root."""
import subprocess, math, random
out=['<svg xmlns="http://www.w3.org/2000/svg" width="2048" height="1024">']
def draw(s): out.append(s)
def poly(c,points): draw(f'<polygon fill="#{c}" points="{points}"/>')
def circle(x,y,r,c):draw(f'<circle cx="{x}" cy="{y}" r="{r}" fill="#{c}"/>')
for i,(bright,mid,deep) in enumerate([
    ('ffdd9b','bf623f','601f34'),('9dfcc7','279585','104456'),('a3d6ff','6960bd','30215b'),
    ('ffacbd','c23961','621936'),('c9fe92','6e9a58','21423e'),('ffda85','d47737','68353b')]):
    draw(f'<g transform="translate({512*(i%3)} {512*(i//3)})">')
    draw(f'<clipPath id="a{i}"><rect width="512" height="512"/></clipPath><g clip-path="url(#a{i})">')
    draw(f'<radialGradient id="b{i}" cy="38%" r="59%"><stop stop-color="#{mid}"/><stop offset="1" stop-color="#101925"/></radialGradient><rect width="512" height="512" fill="url(#b{i})"/>')
    for r in [149,157,205]:
        draw(f'<circle cx="256" cy="235" r="{r}" stroke="#{bright}" fill="none" opacity=".55"/>')
    rng=random.Random(i)
    for k in range(52):
        draw(f'<path transform="rotate({k*360/52} 256 235)" d="M256 32v{18 if k%4==0 else 6}" stroke="#{bright}" opacity=".68" stroke-width="2"/>')
    for k in range(74):
        x,y=rng.randrange(512),rng.randrange(512)
        draw(f'<path transform="translate({x} {y})" d="M0 -4L1 -1 4 0 1 1 0 4 -1 1 -4 0 -1 -1Z" fill="#{bright}" opacity=".58"/>')
    black='0a1120'; gold='efbc70'; silver='8ea7b7'
    poly(black,'0,512 17,418 95,341 170,313 198,261 323,256 430,351 480,377 512,512')
    poly(deep,'44,512 98,384 188,303 268,352 369,310 482,512')
    poly(mid,'110,343 165,323 269,389 370,333 345,374 269,430')
    for flip in [False,True]:
        draw('<g transform="translate(512 0) scale(-1 1)">' if flip else '<g>')
        poly('344861','0,459 63,363 156,326 110,458 0,512')
        poly('182a40','0,499 67,391 156,326 91,479')
        poly(gold,'0,448 57,358 156,326 64,370')
        poly('7191a3','63,370 109,352 40,405')
        poly(black,'0,512 94,449 179,378 141,512')
        poly(mid,'0,512 98,466 71,512')
        poly(gold,'116,349 251,477 262,502 218,470')
        draw('</g>')
    poly(gold,'218,407 256,376 294,407 256,463')
    poly(deep,'229,407 256,384 284,407 256,450')
    poly(bright,'239,407 256,389 273,407 256,441')
    poly(mid,'256,389 273,407 256,441')
    poly(deep,'121,297 144,148 207,85 280,64 357,116 393,286 342,330 262,364')
    poly(mid,'121,297 144,148 207,85 280,64 207,155')
    poly(bright,'144,148 207,85 280,64 220,93')
    poly(black,'154,253 215,147 278,107 345,201 360,280 279,345 180,287')
    poly('263142','184,233 267,257 338,216 314,293 272,326 226,303')
    poly(black,'169,218 272,249 351,205 316,258 267,275 184,253')
    if i in [0,5]:
        poly('53687e','144,197 172,125 256,85 342,113 372,191 274,240')
        poly(silver,'144,197 172,125 256,85 231,164 274,240')
        poly('27364b','280,214 326,124 372,191')
        poly(gold,'147,190 272,225 369,178 370,201 275,243 147,213')
        poly('d2dfdd','256,85 280,77 274,218 223,155')
    if i==0:
        poly(mid,'114,115 155,41 242,22 330,40 281,76 191,66')
        poly(bright,'157,43 242,22 330,40 235,35')
        poly(gold,'240,78 278,39 310,77 274,213')
        poly('b97845','278,39 310,77 274,213')
    if i in [1,3]:
        poly(mid,'108,312 135,188 209,120 280,77 360,143 390,245 321,186 275,166 203,214')
        poly(deep,'108,312 209,120 280,77 230,160')
        poly(bright,'121,296 201,205 275,158 321,180 383,233 275,171 219,209')
        poly(deep,'130,291 275,268 366,251 315,318 262,354 178,341')
        poly(mid,'130,291 275,268 366,251 201,316')
        if i==1:
            poly(gold,'116,222 81,81 146,157 173,200')
            poly(bright,'116,222 81,81 138,191')
        else: poly(gold,'305,188 349,145 292,225')
    if i==2:
        poly(deep,'70,240 155,160 221,36 359,16 283,76 381,166 465,176 290,214')
        poly(mid,'70,240 155,160 221,36 359,16 252,61 193,176')
        poly(gold,'70,240 212,175 356,154 465,176 360,166 225,189')
        poly(bright,'244,145 267,80 281,137 270,172')
    if i==4:
        for shift in [0,1]:
            draw('<g transform="translate(512 0) scale(-1 1)">' if shift else '<g>')
            poly('ddd6be','199,186 114,146 76,30 134,112 194,120')
            poly('93847c','199,186 114,146 76,30 121,132')
            draw('</g>')
        poly('eee1cb','181,263 252,272 281,263 354,233 301,293 293,328 242,337 230,309')
        for x in range(248,293,12):poly(black,f'{x},339 {x+2},303 {x+6},333')
    if i==5:
        for x in [229,318]:
            circle(x,230,36,'bd874c');circle(x,230,28,black);circle(x,230,22,'39acb5');circle(x-5,223,11,'b7ffff')
        for x in [148,382]:circle(x,221,33,gold);circle(x,221,24,deep);circle(x,221,12,mid)
    else:
        poly(bright,'203,225 253,244 224,244');poly(bright,'293,241 335,215 319,237')
    if i==0:
        poly(silver,'192,249 274,267 347,238 328,308 278,354 207,312')
        poly('36455d','274,267 347,238 328,308 278,354')
        for x in range(230,321,15):poly(black,f'{x},280 {x+7},278 {x+6},316')
    draw('</g></g>')
# Each path is authored on a 32-unit square.
paths=[
'M16 2A14 14 0 1 0 16.1 2 M16 8L22 16 16 24 10 16Z',
'M3 22L9 8 15 13 20 2 29 10 25 26 13 30Z M15 13L13 30 M20 2L22 13 29 10 M22 13L13 30',
'M16 2L21 12 30 16 21 20 16 30 11 20 2 16 11 12Z',
'M4 28V14A12 12 0 0 1 28 14V28H4 M11 28V14A5 5 0 0 1 21 14V28 M2 19H10 M22 19H30 M16 3V9',
'M5 29V10H27V29Z M10 10V6Q16 0 22 6V10 M5 15H27 M13 14V20H19V14',
'M4 28L16 16 M10 9L19 2 30 13 23 22Z M3 23L9 29',
'M5 28L22 11 M19 4L25 11 30 10 M8 4V12 M4 8H12 M23 20V28 M19 24H27',
'M7 28V13L16 4 25 13V28L16 31Z M7 16L16 20 25 16 M16 20V30',
'M9 3L16 9 23 3 30 9 25 16 23 29H9L7 16 2 9Z M10 15L16 21 22 15',
'M16 22V11 M5 7V16H27V7 M2 2H9V8H2Z M23 2H30V8H23Z M12 22H20V30H12Z',
'M16 2L28 10 23 26 16 30 6 24 4 11Z M16 2V30 M4 11L16 17 28 10',
'M4 8H28 M4 16H28 M4 24H28 M9 4V12 M22 12V20 M14 20V28',
'M7 29V3H26V29Z M3 8H10 M3 16H10 M3 24H10 M14 9H22 M14 15H21',
'M4 28L11 21 M6 14L18 26 M9 17L22 4 29 3 28 10 15 23Z',
'M3 28Q36 20 10 3L3 28 M8 22L29 4 M22 4H29V11',
'M6 29L20 12 M17 9L19 3 26 2 30 8 25 14 19 12Z',
'M5 6L16 2 27 6V16Q26 24 16 30Q6 24 5 16Z M16 7V23',
'M4 27L15 16 M10 11Q27 17 27 2Q32 26 10 22Z',
'M7 12L17 2 15 13 26 12 11 30 15 19 6 19Z',
'M4 11H28V28H4Z M10 11V8A6 6 0 1 1 22 8V11 M16 18V22',
'M2 16H29 M20 7L29 16 20 25',
'M4 17L12 25 28 6',
'M16 29L3 16Q-1 0 16 9Q33 0 29 16Z',
'M6 5H26L21 12V19L28 24V28H6V24L11 19V12Z',
'M7 9H25L28 18 24 26H8L4 18Z M11 6L16 2 21 6 M10 16H22',
'M6 7L16 2 26 7V24L16 30 6 24Z M10 13L16 18 22 13',
'M4 18Q8 2 16 3Q27 4 28 18L22 27H10Z M10 16L16 19 22 16 M16 19V28',
'M11 3H21L19 16 28 22V28H5V20Z M9 9H20 M6 23H26',
'M16 4A12 12 0 1 0 16.1 4 M16 10V16L21 20',
'M2 12L7 25H25L30 12 22 16 16 5 10 16Z M8 29H24',
'M6 6L26 26 M26 6L6 26',
'M6 16H26 M16 6V26']
# Field guide masks. Crown, eyes and jaw vary with the enemy family.
for k in range(15):
    a,b=3+k%5*2,3+k//5*3
    jaw=9+k%4
    paths.append(f'M4 14L{a} 2 16 {b+3} {32-a} 2 28 14 25 24 {32-jaw} 29 {jaw} 29 7 24Z M8 14L14 {b+11} 10 19Z M24 14L18 {b+11} 22 19Z M13 25V22H19V25')
# Medal series with inset symbols and split ribbon.
for k in range(40):
    n=4+k%5
    shape=' '.join(f'{16+11*math.cos(i*math.tau/n):.2f},{13+11*math.sin(i*math.tau/n):.2f}' for i in range(n))
    paths.append(f'M{shape}Z M10 23L8 30 16 26 24 30 22 23 M11 13L16 {6+k//5} 21 13 16 19Z')
for j,p in enumerate(paths):
    draw(f'<path transform="translate({1536+64*(j%8)+3} {64*(j//8)+3}) scale(1.8)" d="{p}" fill="none" stroke="white" stroke-width="2.1" stroke-linecap="round" stroke-linejoin="round"/>')
draw('</svg>')
subprocess.run(['magick','-background','none','svg:-','-depth','8','PNG32:Assets/Necron/Resources/Insignia.png'],input=''.join(out).encode(),check=True)
