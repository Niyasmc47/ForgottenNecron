"""Build the Bell Vault in metres. Author in X/right, Y/up, Z/north."""
import bpy, bmesh, json, random
from pathlib import Path
from math import sin, cos, tau, pi
root = Path(__file__).resolve().parents[2]
out = root/'Builds/Foundry'
out.mkdir(parents=True, exist_ok=True)
(root/'ArtSource').mkdir(exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
rng = random.Random(718)
materials = {}
parts = []
vertices, faces, colors = [], [], []
slate, iron, trim, gold, light = '344259','202738','80603b','bc9053','ffe5a6'
cyan, red = '38fbe4','ff4735'

def face(points, color):
    start = len(vertices)
    vertices.extend((x,-z,y) for x,y,z in points)
    faces.append(tuple(range(start,len(vertices))))
    colors.append(color)

def finish(name):
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(vertices, [], faces)
    obj = bpy.data.objects.new(name,mesh)
    bpy.context.collection.objects.link(obj)
    palette = list(dict.fromkeys(colors))
    for c in palette:
        if c not in materials:
            mat = bpy.data.materials.new(c)
            mat.diffuse_color = [((int(c[i:i+2],16)/255)**2.2) for i in (0,2,4)]+[1]
            materials[c] = mat
        mesh.materials.append(materials[c])
    for f,c in zip(mesh.polygons,colors):
        f.material_index = palette.index(c)
    bm=bmesh.new()
    bm.from_mesh(mesh)
    bmesh.ops.remove_doubles(bm,verts=list(bm.verts),dist=0.00001)
    bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
    bm.to_mesh(mesh)
    bm.free()
    mesh.update()
    mesh.calc_loop_triangles()
    data = []
    for t in mesh.loop_triangles:
        data.append(int(palette[t.material_index],16))
        for i in reversed(t.vertices):
            x,y,z = mesh.vertices[i].co
            data.extend(round(v*10000) for v in (x,z,-y))
    parts.append(dict(name=name, data=data))
    print(name,len(data)//10)
    vertices.clear()
    faces.clear()
    colors.clear()

def solid(a,b,c):
    face(a,c)
    face(b[::-1],c)
    for i in range(len(a)):
        face([a[i-1],a[i],b[i],b[i-1]],c)

def post(x,y,z,r,h,c,n=8,top=1,depth=1,dx=0,dz=0,rot=0):
    def ring(k):
        s = r*(top if k else 1)
        return [(x+dx*k+s*cos(tau*i/n+rot), y+h*k, z+dz*k+s*depth*sin(tau*i/n+rot)) for i in range(n)]
    solid(ring(0),ring(1),c)

def block(x,y,z,w,h,d,c,a=0):
    def rect(t):
        return [(x+u*cos(a)-v*sin(a),y+t,z+u*sin(a)+v*cos(a)) for u,v in
                [(-w/2,-d/2),(w/2,-d/2),(w/2,d/2),(-w/2,d/2)]]
    solid(rect(0),rect(h),c)

def tile(r,R,a,b,y,c,h=.025):
    count = max(1,round((b-a)*18))
    def ring(t):
        return [(s*cos(q),t,s*sin(q)) for s,order in [(r,range(count+1)),(R,reversed(range(count+1)))] for i in order for q in [a+(b-a)*i/count]]
    solid(ring(y-h),ring(y),c)

post(0,-.62,0,9.25,.59,iron,64)
post(0,-.05,0,1.06,.05,slate,32)
for j,(inner,outer,n) in enumerate([(1.07,2.17,12),(2.2,3.5,16),(3.54,4.84,24),(4.87,6.22,30),(6.25,7.63,36),(7.66,8.2,48),(8.25,9.15,48)]):
    for i in range(n):
        a=tau*(i+.5*(j%2))/n
        color=rng.choice(['37445a','39485d','354358','3e4b60','3a465b'] if j<5 else ['242e43','283349','30384b'])
        tile(inner,outer,a+.012/inner,a+tau/n-.012/inner,0 if j<6 else .13,color,.20)
for r in [1,2.12,2.25,7.65,8.09,8.29,9.02]:
    for i in range(16):
        tile(r,r+.045,i*pi/8,(i+1)*pi/8,.145 if r>8.2 else .012,trim)
for i in range(32):
    a=i*pi/16
    block(7.87*cos(a),.015,7.87*sin(a),.30 if i%4==0 else .12,.012,.08,gold,a)
for i in range(8):
    a=i*pi/4
    r=1.97 if i%2==0 else 1.46
    pts=[(s*cos(a+b),.022,s*sin(a+b)) for s,b in [(.32,0),(.77,.34),(r,0),(.77,-.34)]]
    face(pts[:3],trim)
    face([pts[0],pts[2],pts[3]],'564b42')
    block(2.27*cos(a),.02,2.27*sin(a),.21,.02,.21,gold,a+pi/4)
post(0,.01,0,.32,.03,gold,8)
post(0,.04,0,.24,.02,iron,8)
finish('Dial')

for i in range(32):
    a=tau*i/32
    x,z=10*cos(a),10*sin(a)
    h=rng.uniform(.3,1.15) if z<0 else rng.uniform(1.7,2.6)
    block(x,-1,z,1.45,h+1,1.93,iron,a)
    block(x,h,z,1.55,.18,1.91,slate,a)
    for k in range(4):
        s=rng.uniform(9.2,11.6)
        post(s*cos(a+.04*k),-.9,s*sin(a+.04*k),rng.uniform(.25,.68),rng.uniform(.5,1.5),'283249',5,.65)
for i in range(16):
    a=tau*i/16
    x,z=9.55*cos(a),9.55*sin(a)
    h=(4.3 if i%2 else 3.35) if z>-.2 else .65
    for y,r,t,c in [(-.6,.98,.93,iron),(.33,.87,.18,slate),(.51,.70,.10,trim),(.61,.63,h,slate),(h+.61,.68,.16,trim),(h+.77,.81,.24,iron),(h+1.01,.85,.12,slate)]:
        post(x,y,z,r,t,c,8,rot=pi/8)
    if z>0:
        for side in (-1,1):
            block(x+side*.27*cos(a+pi/2)-.574*cos(a),.9,z+side*.27*sin(a+pi/2)-.574*sin(a),.075,h-.5,.06,trim,a)
        post(x,h+1.13,z,.51,1.15,iron,4,.01)
    if i%2==0 and i!=12:
        bx,bz=8.71*cos(a),8.71*sin(a)
        for y,r,t,c,s in [(.13,.51,.22,trim,.68),(.35,.29,.53,iron,1),(.88,.26,.29,gold,1.9),(1.17,.52,.1,trim,1)]:
            post(bx,y,bz,r,t,c,8,s)
        for k in range(4):
            post(bx+rng.uniform(-.15,.15),1.27,bz+rng.uniform(-.15,.15),.23,rng.uniform(.44,1.08),'ff942b',5,.014,dx=.14)
        post(bx,1.26,bz,.32,.63,'fff29a',6,.01)
for i in range(95):
    a=rng.uniform(0,tau)
    r=rng.uniform(8.38,9.17)
    post(r*cos(a),.12,r*sin(a),rng.uniform(.05,.22),rng.uniform(.07,.27),rng.choice([iron,slate,'495269']),5,.72)
# Hanging votives and the split bell above the sealed north exit.
for side in (-1,1):
    for i in range(4):
        x=side*(1.32+i*.47)
        z=9.21-.12*i
        block(x,1.1,z,.42,2.82-.22*i,.39,'293449')
        block(x,1.24,z-.2,.056,2.41-.22*i,.054,trim)
        post(x,3.94-.22*i,z,.26,.4,gold,4,.02)
    for k in range(5):
        block(side*.97,.55+k*.68,8.97,.29,.62,.56,slate)
    for k in range(7):
        a=k*pi/14
        block(side*1.06*cos(a),3.74+1.04*sin(a),8.98,.29,.32,.42,trim)
    for i in range(3):
        x=side*(4.56+i*.31)
        z=7.57-.22*i
        h=.28+i*.09
        post(x,.14,z,.09,h,light,6)
        post(x,h+.14,z,.07,.18,'fff29a',5,.01)
for a in [.16,.96,2.18,2.97]:
    x,z=9.23*cos(a),9.23*sin(a)
    block(x,2.83,z,1.04,.08,.12,trim,a-pi/2)
    for k in range(-2,3):
        offset=k*.19
        low=1.04+.13*abs(k)
        block(x-offset*sin(a),low,z+offset*cos(a),.192,2.8-low,.05,'603046',a-pi/2)
        block(x-offset*sin(a)-.04*cos(a),low+.11,z+offset*cos(a)-.04*sin(a),.19,.07,.05,gold,a-pi/2)
# Paired bronze bands, dark mouth and a luminous clapper.
for y,r,h,c,top in [(2.28,.8,.18,gold,.92),(2.46,.74,.45,trim,.67),(2.91,.51,.41,gold,.96),(3.32,.49,.32,trim,.38),(3.64,.13,.72,gold,.95)]:
    post(0,y,8.54,r,h,c,12,top)
post(0,1.99,8.45,.19,.34,'fff29a',8)
finish('Ribs')

# Lightweight ember group. The vertex shader supplies the rising motion.
for a in [0,pi/4,pi/2,3*pi/4,pi,5*pi/4,7*pi/4]:
    for k in range(12):
        x=8.71*cos(a)+rng.uniform(-.35,.35)
        z=8.71*sin(a)+rng.uniform(-.28,.28)
        post(x,rng.uniform(1.55,3.45),z,.023,.077,'ffbc64',3,.03)
finish('Embers')

for hero in [True,False]:
    name='Keeper' if hero else 'Husk'
    metal='e2ecf1' if hero else '973649'
    cool='718ba4' if hero else '50253d'
    coat='0d797e' if hero else '6c233d'
    accent=cyan if hero else red
    # Articulated cuirass, split tassets and layered pauldrons.
    post(0,.53,0,.39,.52,iron,8,.86,.81)
    for side in (-1,1):
        for i in range(3):
            x=side*(.32-.035*i)
            post(x,.51+i*.105,0,.2,.14,cool if i!=2 else metal,5,.86,1.42)
    post(0,.79,0,.405,.15,trim,10,1,.85)
    block(0,.81,.337,.19,.125,.04,gold)
    for i in range(3):
        post(0,.94+i*.121,0,.34+i*.038,.145,metal if i==2 else cool,8,1.12,.8)
    post(0,1.32,0,.42,.093,gold if hero else trim,10,.78,.94)
    post(0,1.4,0,.33,.12,coat,10,.96)
    for side in (-1,1):
        x=side*.47
        post(x,1.13,0,.215,.17,iron,6)
        post(x,1.215,0,.271,.095,gold,6)
        post(x,1.31,0,.28,.2,metal,6,.63,dx=.031*side)
        post(x,1.51,0,.162,.06,trim,6,.88)
        if not hero:
            post(x,1.55,0,.11,.32,light,5,.01,dx=.16*side)
    finish(name)
    # Head origin at neck. Turquoise horsehair or a broken double crown.
    post(0,.01,0,.317,.39,metal,10,1.05)
    post(0,.4,0,.333,.182,metal,10,.51)
    post(0,.375,0,.353,.052,trim,10)
    block(0,.15,.286,.502,.195,.105,iron)
    block(0,.241,.35,.43,.052,.028,accent)
    block(0,.095,.362,.065,.34,.052,gold)
    for side in (-1,1):
        post(side*.223,.018,.188,.102,.224,cool,5,1.14)
        if hero:
            post(side*.307,.245,0,.089,.32,gold,5,.03,dx=side*.055,dz=-.156)
        else:
            post(side*.25,.27,0,.163,.27,trim,5,.85,dx=side*.178)
            post(side*.428,.54,0,.139,.31,light,5,.55,dx=side*.096,dz=-.10)
            post(side*.524,.85,-.1,.078,.205,light,5,.01,dx=-.062*side,dz=.05)
    if hero:
        for i in range(6):
            post(0,.47-.078*i,-.104*i,.119,.33-.028*i,cyan if i<3 else coat,6,.8,dz=-.22)
    else:
        post(0,.535,0,.135,.34,gold,4,.032)
    finish(name+'Helm')
    post(0,.015,.067,.167,.32,iron,6,.98,1.37)
    post(0,.245,0,.195,.215,cool,6,.86)
    post(0,.443,0,.167,.115,metal,6,.88)
    post(0,.337,0,.182,.042,trim,6)
    finish(name+'Boot')
    post(0,-.39,0,.135,.39,cool,8)
    post(0,-.45,0,.162,.106,gold,6)
    post(0,-.59,.034,.14,.17,iron,6)
    finish(name+'Arm')
    # Cape rings are welded, then skinned in the Unity authoring step.
    for j in range(8):
        def row(i):
            t=i/8
            return [(k*(.114+.064*t),1.39-1.09*t+.052*abs(k)*t,-.295-.32*t-(k%2)*.056) for k in range(-3,4)]
        a,b=row(j),row(j+1)
        for k in range(6):
            c=gold if j==7 or k in (0,5) and j==0 else coat
            if k in (2,3) and j in (2,3,4): c=accent
            face([a[k],a[k+1],b[k+1],b[k]],c)
    finish(name+'Mantle')
    if hero:
        for z,r,c in [(0,.484,gold),(.036,.422,coat),(.068,.297,iron),(.096,.181,cyan)]:
            def plate(t):
                return [(r*cos(i*pi/4),r*1.29*sin(i*pi/4),t) for i in range(8)]
            solid(plate(z),plate(z+.04),c)
        block(0,-.48,.135,.045,.95,.025,gold)
        finish('Ward')
    post(0,-.24,0,.069,.53,trim,6)
    post(0,-.3,0,.104,.112,gold,6,.56)
    block(0,.206,0,.59,.093,.14,gold)
    post(0,.25,0,.145,1.16,'e3faff' if hero else 'cb805c',4,.79,.52)
    post(0,1.41,0,.115,.31,light,4,.01,.52)
    block(0,.31,.075,.046,.91,.015,accent)
    for side in (-1,1):
        if hero:
            post(.234*side,.24,0,.081,.18,gold,4,.02,dx=side*.1)
        else:
            post(.19*side,.87,0,.245,.62,iron,4,.73,.65,dx=side*.17)
            post(.36*side,1.49,0,.181,.31,gold,4,.01,.65)
    finish(name+'Blade')
face([(-1,0,0),(1,0,0),(1,0,1),(-1,0,1)],'ffffff')
finish('Lane')
for name,start,end,inner in [('Mark',0,tau,.93),('Sweep',-1.25,1.25,.84),('Disk',0,tau,.005)]:
    for i in range(48):
        a=start+(end-start)*i/48
        b=start+(end-start)*(i+1)/48
        face([(r*sin(t),0,r*cos(t)) for r,t in [(inner,a),(1,a),(1,b),(inner,b)]],'ffffff')
    finish(name)
(out/'vault.json').write_text(json.dumps(dict(parts=parts),separators=(',',':')))
for i,obj in enumerate(bpy.context.scene.objects):
    if obj.name not in ('Dial','Ribs','Embers'):
        obj.location.x=14+i*2
# Write a scene library without user workspaces or file-browser history.
bpy.context.scene.name = "Bell Vault"
bpy.data.libraries.write(str(root/'ArtSource/Vault.blend'), {bpy.context.scene},
                         fake_user=True, compress=True)
