"""Run through vault.py with --relics. Same metre axes and library exporter."""
parts.clear()
bpy.ops.wm.read_factory_settings(use_empty=True)
materials.clear()
violet='ce8bff'
post(0,-.2,0,.052,1.36,trim)
for s in [-1,1]:
    crest([(0,.7),(s*.54,.74),(s*.59,1.35),(s*.22,1.16),(0,1.33)],-.16,.32,slate)
    crest([(0,1.22),(s*.62,1.41),(s*.56,1.12),(0,1.08)],-.18,.36,gold)
shape(0,1,.18,.14,.2,.1,cyan)
finish('Maul')
post(0,-.19,0,.054,.46,trim)
block(0,.18,0,.42,.07,.11,gold)
crest([(-.105,.24),(.11,.24),(.12,.68),(-.08,1.08),(-.14,.54)],-.05,.1,'eeeeff')
finish('Knives')
for s in [-1,1]:
    branch((0,0,0),(0,.5*s,.22),.065,.048,trim)
    branch((0,.5*s,.22),(0,1*s,-.1),.06,.02,gold)
branch((0,-1,-.1),(0,1,-.1),.012,.012,light)
finish('Bow')
block(0,-.05,.29,.15,.13,1.15,trim)
for s in [-1,1]:
    branch((0,0,.68),(s*.64,0,.35),.08,.025,'86caff')
    branch((s*.64,0,.35),(0,0,.12),.012,.012,light)
shape(0,.12,.59,.08,.09,.15,cyan)
finish('Bolt')
post(0,-.6,0,.05,1.7,gold)
for s in [-1,1]:
    branch((0,.86,0),(s*.24,1.52,0),.082,.01,light)
shape(0,1.32,0,.146,.287,.146,violet)
finish('Staff')
for i in range(12):
    a=tau*i/12
    def ray(r):return (r*cos(a),.26+r*sin(a),-.46)
    branch(ray(.77),ray(1.12 if i%3==0 else .91),.09,.01,light)
    b=a+tau/12
    branch(ray(.79),(.79*cos(b),.26+.79*sin(b),-.46),.047,.047,gold)
    shape(*ray(.79),.066,.066,.066,red)
for s in [-1,1]:
    branch((s*.23,.23,0),(s*.37,.97,0),.14,.012,gold)
shape(0,.51,.16,.14,.28,.1,red)
finish('Corona')
for name,c in [('Cowl','399277'),('Veil','aa6dff')]:
    loft([(0,-.16,-.05,.42,.36),(0,.3,0,.39,.37),(0,.61,-.12,.16,.18),(0,.7,-.4,.01,.01)],[c,gold,c])
    crest([(-.31,.21),(0,-.1),(.31,.21),(0,.39)],.32,.045,iron)
    block(0,.164,.38,.32,.04,.035,cyan)
    finish(name)
for r,y,h,c,k in [(.85,0,.13,trim,1),(.71,.13,.54,slate,.78),(.62,.67,.07,gold,1),(.48,.74,.15,iron,.52)]:
    post(0,y,0,r,h,c,8,k)
shape(0,.98,0,.15,.33,.15,cyan)
finish('Beacon')
(out/'relics.json').write_text(json.dumps(dict(parts=parts),separators=(',',':')))
for i,obj in enumerate(bpy.context.scene.objects):obj.location.x=i*3
bpy.context.scene.name='Crown of Hours'
bpy.data.libraries.write(str(root/'ArtSource/Relics.blend'),{bpy.context.scene},fake_user=True,compress=True)
