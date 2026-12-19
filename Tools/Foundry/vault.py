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

from mathutils import Vector
from math import sqrt
R = rng.uniform
pick = rng.choice

def strip(a,b,c):
    for i in range(len(a)):
        face([a[i-1],a[i],b[i],b[i-1]],c)

def loft(profiles, colors, n=10):
    """Waist, shoulders and crown as individually drafted sections."""
    prev=None
    for i,(x,y,z,w,d) in enumerate(profiles):
        pts=[(x+w*sin(tau*(j+.5)/n),y,z+d*cos(tau*(j+.5)/n)) for j in range(n)]
        if prev: strip(prev,pts,colors[(i-1)%len(colors)])
        else: face(pts,colors[0])
        prev=pts
    face(prev,colors[-1])

def branch(start,end,r,s,c,n=6):
    a,b=map(Vector,(start,end))
    axis=(b-a).normalized()
    u=axis.orthogonal().normalized()
    v=u.cross(axis)
    radial=[u*cos(tau*i/n)+v*sin(tau*i/n) for i in range(n)]
    solid([a+p*r for p in radial],[b+p*s for p in radial],c)

def crest(outline,z,depth,c):
    solid([(x,y,z) for x,y in outline],[(x,y,z+depth) for x,y in outline],c)

def shape(x,y,z,rx,ry,rz,c,n=7):
    loft([(x,y-ry,z,rx*.15,rz*.15),(x,y-ry*.28,z,rx,rz),
          (x+.12*rx,y+ry*.43,z,rx*.91,rz*.91),(x,y+ry,z,rx*.33,rz*.33)],[c],n)

def loop(x,z,r,width,height,c,steps=64):
    for i in range(steps):
        face([(x+s*cos(a),height,z+s*sin(a)) for s,a in [(r,tau*i/steps),(r+width,tau*i/steps),(r+width,tau*(i+1)/steps),(r,tau*(i+1)/steps)]],c)

def leaf(x,y,z,size,a,c):
    face([(x+s*size*cos(a+b),y+j*size,z+s*size*sin(a+b))
          for s,b,j in [(0,0,0),(.47,.57,.09),(1,0,.13),(.52,-.57,.08)]],c)

import sys
if "--relics" in sys.argv:
    exec((root/"Tools/Foundry/relics.py").read_text())
    sys.exit(0)

def floor(moon):
    rng.seed(711)
    base='1e223a' if moon else '35484c'
    hues=['454659','535266','45495f','3c425b','464761'] if moon else ['87857b','908f81','828482','7a807c','949387']
    post(0,-1.04,0,8.16,1,base,64)
    # Clipped ashlar with hand-cut corners and a catching edge.
    for j in range(-8,9):
        for i in range(-6,7):
            x=(i+(j%2)*.5)*1.48
            z=j*.995
            if x*x+z*z>8.57**2: continue
            w,d=.73,.488
            a,b=R(.04,.16),R(.04,.11)
            pts=[(-w,-d+a),(-w+a,-d),(w-b,-d),(w,-d+b),(w,d-a),(w-a,d),(-w+b,d),(-w,d-b)]
            def row(f,h):
                return [(x+u*f,h,z+v*f) for u,v in pts]
            # Sink edges beyond the parapet.
            if x*x+z*z>7.49**2: continue
            strip(row(1,-.038),row(.972,0),base)
            face(row(.972,0),pick(hues))
    border='8a6b49' if moon else '725a43'
    for j in range(48):
        a=tau*j/48
        tile(7.08,8.16,a+.002,a+tau/48-.002,.018,pick(hues),.21)
        if j%3==0:
            block(7.72*cos(a),.024,7.72*sin(a),.26,.016,.26,border,a+.785)
    for r,w in [(2.22,.048),(2.32,.026),(3.19,.04),(6.8,.064),(7.15,.052),(7.99,.067)]:
        loop(0,0,r,w,.025,border)
    for i in range(12):
        a=tau*i/12
        for r in (2.29,6.88):
            block(r*cos(a),.029,r*sin(a),.174,.009,.174,trim,a+.785)
        for sign in (-1,1):
            prev=None
            for k in range(14):
                t=k/13
                r=.68+2.5*t
                q=a+sign*.22*sin(t*pi)**1.5
                v=(r*cos(q),.03,r*sin(q))
                if prev: branch(prev,v,.022,.022,border,4)
                prev=v
        block(3.22*cos(a),.033,3.22*sin(a),.144,.01,.144,gold,a+.785)
    for r,w in [(.51,.054),(.66,.027)]: loop(0,0,r,w,.034,gold,36)
    for i in range(36):
        a=tau*i/36
        block(2.71*cos(a),.028,2.71*sin(a),.24 if i%3==0 else .1,.01,.045,border,a)
    finish('MoonDial' if moon else 'Dial')

def bell(x,y,z,k):
    rows=[(0,.8),(.09,.88),(.18,.87),(.26,.76),(.32,.72),(.49,.62),(1.1,.54),(1.19,.56),(1.28,.55),(1.43,.37),(1.54,.17)]
    loft([(x,y+k*h,z,k*r,k*r) for h,r in rows],[trim,gold,trim,gold,trim,'956134',gold,'785138',gold,trim],16)
    post(x,y-.28*k,z,.146*k,.33*k,gold,8)
    for i in range(12):
        a=tau*i/12
        post(x+.6*k*cos(a),y+.56*k,z+.6*k*sin(a),.05*k,.36*k,light,4,.3)

def tower(x,z,h,r,c):
    for y,a,b,d in [(-3,r*1.37,3.32,iron),(.32,r*1.27,.23,c),(.55,r*1.08,.16,trim),(.71,r,h,c),(h+.71,r*1.12,.15,gold),(h+.86,r*1.23,.2,c),(h+1.06,r*1.33,.16,iron)]:
        post(x,y,z,a,b,d,8,rot=pi/8)
    for s in (-1,1):
        block(x+s*r*.33,.77,z-r*.93,r*.085,h-.12,.046,trim)
    return h+1.22

def lantern(x,z,h):
    post(x,-1,z,.43,1+h,iron,6)
    post(x,h,z,.54,.14,trim,6)
    post(x,h+.14,z,.33,.58,'fff29a',6)
    for i in range(6):
        a=i*pi/3
        post(x+.33*cos(a),h+.13,z+.33*sin(a),.034,.61,trim,4)
    post(x,h+.72,z,.61,.37,iron,6,.24)
    post(x,h+1.09,z,.135,.19,gold,6,.03)

def court():
    forest=['233f39','345644','60814b','8a9945']
    for i in range(82):
        a=R(0,tau)
        r=R(8.33,12.4)
        x,z=r*cos(a),r*sin(a)
        h=R(-.67,.11)
        post(x,-3,z,R(.61,1.47),3+h,pick(['394644','58635a','41544c']),6,.71,dx=.13)
        shape(x,h,z,.74,.23,.72,pick(forest),6)
    for j in range(42):
        a=tau*j/42
        if j in (2,3,9,10,11,12,20,21,30,31,32):continue
        x,z=8.56*cos(a),8.56*sin(a)
        h=R(.08,.55) if z>0 else R(-.5,.04)
        block(x,-2,z,.75,2+h,1.25,'485758',a)
        block(x,h,z,.89,.16,1.24,'9e967c',a)
    # Gatehouse with suspended bell and broken adjoining stair.
    for x in (-2.06,2.06):
        tower(x,8.56,2.63,.62,'70756b')
        for s in [-1,1]:
            branch((x,2.15,8.54),(x+s*1.25,3.55,8.54),.16,.145,'5d3027')
        for j in range(3):
            block(x,.92+j*.47,7.96,.42,.082,.08,'ba6039')
    for y,w,d,c in [(3.42,6.43,.32,'803823'),(3.74,6.92,.12,gold),(3.86,7.15,.27,'293939'),(4.13,6.62,.15,'46555a')]:
        block(0,y,8.61,w,d,1.34,c)
    for x in (-.33,.33):branch((x,2.2,8.65),(x,3.75,8.65),.055,.055,iron)
    bell(0,.59,8.48,1.3)
    for i in range(9):
        block(3.85+i*.59,-.36+i*.22,8.28,.62,.51,2.35,'74786d')
    for x,z,h in [(-7.8,4.7,3.22),(8,4,1.68),(-9.33,.1,2.54),(9.8,-.45,3.26),(-7.76,-4.2,.14),(7.8,-4,.28)]:
        tower(x,z,h,.6,'7f806d')
    for x,z in [(-5.58,6.15),(6.43,5.26),(-8.32,-1.43),(8.32,-1.43),(-6.71,-5.04),(6.71,-5.04)]:
        lantern(x,z,.61)
    finish('Ribs')
    # Twisted bifurcating branches, sweeps of amber and cinnabar foliage.
    for x,z,s,h in [(-9.77,2.21,1,3.25),(10.34,-2.51,-1,2.66),(6.44,7.72,1,2.06),(-8.41,-7.79,-1,2.61)]:
        root=(x,-1,z)
        elbow=(x-.67*s,h*.51,z+.17)
        branch(root,elbow,.83,.49,'452c2a',8)
        for k in range(6):
            a=R(0,tau)
            branch((x,.71,z),(x+cos(a)*1.67,-.13,z+sin(a)*1.67),.27,.08,'452c2a')
        for j in range(6):
            b=(x+s*R(-2.38,1.56),h+R(-.42,.53),z+R(-1.35,1.35))
            branch(elbow,b,.31,.165,'532d29')
            for k in range(3):
                t=(b[0]+R(-1.42,1.4),b[1]+R(.39,1.64),b[2]+R(-1.41,1.4))
                branch(b,t,.151,.061,'6e3928',5)
                shape(*t,R(.78,1.45),.57,1.07,pick(['a93924','bb4922','d85821','ef7b20','e69928']),6)
                for m in range(5):
                    shape(t[0]+R(-1,1),t[1]+R(.16,.56),t[2]+R(-1,1),.47,.29,.51,pick(['f69d24','ffbb42','dc551b','f37420']),5)
    finish('Canopy')
    for i in range(390):
        a=R(0,tau)
        r=R(7.9,9.31)
        x,z=r*cos(a),r*sin(a)
        for j in range(3):
            d=R(-.5,.5)
            face([(x-.071,.05,z),(x+.071,.05,z),(x+d,R(.24,.81),z+R(-.36,.36))],pick(forest))
    for i in range(390):
        a=R(0,tau)
        r=7.96-abs(rng.gauss(0,1.31))
        leaf(r*cos(a),.049,r*sin(a),R(.075,.26),R(0,tau),pick(['ffa734','e47723','b35424','cab051']))
    finish('Orchard')
    for i in range(126):
        leaf(R(-12,12),R(.42,5.66),R(-11,9),R(.048,.16),R(0,tau),'ffa734')
    finish('Embers')

def cathedral():
    # A bell-sized astrolabe flanked by a broken arcade, above a luminous chasm.
    for i in range(84):
        x=R(-19,19)
        z=R(7,19)
        if x*x+z*z<94: continue
        y=R(-7,2)
        block(x,-13,z,.88,y+13,1.15,'2e3152')
        post(x,y,z,.71,2,'343557',4,.01)
        for s in (-1,1):
            block(x+s*.19,y-2,z-.59,.081,1.45,.05,'76a6cb')
    for i in range(32):
        a=tau*i/32
        x,z=8.48*cos(a),8.48*sin(a)
        h=.37 if z>0 else -.14
        block(x,-9,z,.75,9+h,1.64,'34324e',a)
        block(x,h,z,.85,.12,1.62,'756b79',a)
        if i%4==0 and z>-.2:
            post(x,h,z,.39,1.77,'57efff',6,.03)
    for x,z,h in [(-8.71,-3.5,1.9),(8.63,-3.68,2.77),(-9.15,1,4.51),(9.23,1.4,4.83),
                  (-6.68,6.48,3.55),(6.84,6.71,3.55),(-2.58,8.85,3.5),(2.58,8.85,3.5)]:
        tower(x,z,h,.61,'4a4667')
        post(x,h+1.22,z,.61,2.19,iron,6,.01)
        for s in (-1,1):
            post(x+s*.44,.55,z-.51,.16,h,'786489',6,.56)
        post(x,.71,z-.59,.105,h-.32,'57efff',4,.14)
    finish('Arcade')
    for x,z in [(-8.9,3.4),(8.9,3.4),(-4.64,7.95),(4.64,7.95),(-10.5,-2.31),(10.5,-2.31)]:
        for s in (-1,1):
            a=(x+1.52*s,.3,z)
            for i in range(1,14):
                t=i/13
                b=(x+s*1.52*(1-t**4),.3+4.96*t,z)
                branch(a,b,.16,.16,'7b7697',5)
                face([(x,a[1],z+.14),(a[0],a[1],z+.14),(b[0],b[1],z+.14),(x,b[1],z+.14)],pick(['413888','5053bd','247d9f','256381']))
                a=b
        for u in [-.78,0,.78]:
            branch((x+u,.31,z),(x+u,4.6-abs(u),z),.062,.062,trim)
            crest([(x+u,1.04),(x+u-.34,2.51),(x+u,4),(x+u+.34,2.51)],z-.13,.03,'70c5dd')
    for r,c,w in [(2.15,trim,.13),(1.94,gold,.057),(1.63,'57efff',.041),(1.44,gold,.055)]:
        for i in range(40):
            branch((r*cos(i*pi/20),2.37+r*sin(i*pi/20),8.41),(r*cos((i+1)*pi/20),2.37+r*sin((i+1)*pi/20),8.41),w,w,c,5)
    for i in range(24):
        a=tau*i/24
        branch((1.51*cos(a),2.37+1.51*sin(a),8.41),(2.23*cos(a),2.37+2.23*sin(a),8.41),.077,.031,gold)
    bell(0,1.47,8.21,1.1)
    for s in (-1,1):branch((s*.3,3,8.21),(s*.3,4.3,8.21),.04,.04,trim)
    finish('Glass')
    for x,z in [(-8,-4.1),(7.74,-4.2),(8.83,-1.6),(-8.64,1.87),(6.8,5.8),(-5.74,6.54),(-10,-9.9),(11,-10)]:
        for k in range(14):
            u=R(-.89,.89)
            y=R(.47,2.53)
            offset=R(-.86,.86)
            post(x+u,-.55,z+offset,R(.19,.46),y+.65,pick(['754596','3c669c','7663d2','4c3992']),5,.59,dx=u*.7)
            post(x+u*1.7,y+.1,z+offset,.17,.63,'76a6cb',5,.01,dx=u*.18)
    for i in range(130):
        a=R(0,tau)
        r=R(8.6,15)
        post(r*cos(a),R(-6,.2),r*sin(a),R(.18,.52),R(.39,1.2),pick(['564679','403755']),5,.33)
    finish('Geode')
    for i in range(165):
        post(R(-13,13),R(-2,5),R(-11,9),R(.008,.033),.079,'57efff',4,.02)
    finish('Stars')

floor(False)
court()
floor(True)
cathedral()
# Interlocking plate profiles, laid out around the joint origins used by the Unity rig.
steel='a0bed1'
ivory='ecf4ea'
bronze='c68236'
teal='057883'
blood='95243e'
wine='401735'
bone='f3d59e'
dark='181529'
for hero in (True,False):
    name='Keeper' if hero else 'Husk'
    shell=steel if hero else wine
    high=ivory if hero else bone
    cloth=teal if hero else blood
    glow=cyan if hero else red
    if hero:
        loft([(0,.54,0,.39,.28),(0,.78,0,.31,.22),(0,1.04,0,.336,.212),
              (0,1.31,.013,.47,.32),(0,1.45,0,.29,.22)],[teal,iron,steel,ivory])
        for s in (-1,1):
            for i in range(3):
                a=.016*i
                crest([(s*.08,.39+a+i*.104),(s*.418,.484+i*.103),(s*.375,.645+i*.097),(s*.063,.63+i*.088)],
                      .184+a,.044,steel if i!=1 else ivory)
            for j in range(3):
                crest([(0,.94+j*.086),(s*.34,1.096+j*.095),(s*.37,1.21+j*.09),(0,1.116+j*.082)],.251+j*.043,.046,steel if j==0 else ivory)
            branch((0,1.08,.413),(s*.297,1.35,.29),.041,.022,gold)
        loft([(0,.771,0,.397,.28),(0,.88,0,.389,.276)],[trim])
        crest([(-.126,.838),(0,.724),(.122,.838),(0,.95)],.28,.05,gold)
        shape(0,1.22,.42,.075,.119,.052,cyan)
        for i in range(4):
            x=-.54-.054*i
            loft([(x,1.157+i*.094,0,.273,.297),(x,1.24+i*.094,0,.268,.276),
                (x+.075,1.35+i*.094,0,.159,.212)],[gold,ivory],8)
            crest([(x+.104,1.23+i*.1),(x-.29,1.24+i*.096),(x-.49,1.48+i*.111),
                   (x-.087,1.371+i*.084)],-.026,.073,ivory if i%2==0 else steel)
        loft([(.502,1.175,0,.278,.288),(.508,1.242,0,.291,.277),(.48,1.41,0,.213,.236),(.461,1.487,0,.09,.131)],[gold,steel,ivory],8)
        for i in range(3):post(0,1.32+i*.062,0,.395-.013*i,.074,teal,10,.966,.89)
    else:
        loft([(0,.205,-.06,.585,.4),(0,.32,-.05,.63,.423),(0,.401,0,.53,.364),
              (0,.925,0,.291,.243),(0,1.285,-.11,.694,.465),(0,1.53,-.11,.52,.33)],
              [bronze,dark,wine,dark,blood],12)
        for s in (-1,1):
            for j in range(4):
                y=.82+.126*j
                crest([(s*.061,y-.096),(s*(.359+j*.063),y+.013),(s*(.36+j*.066),y+.154),(s*.082,y+.02)],
                      .211+j*.043,.083,bronze if j==3 else '904447')
            for i in range(3):
                x=s*(.538+.094*i)
                loft([(x,1.096+.122*i,-.11,.355,.32),(x,1.16+.128*i,-.1,.344,.319),
                      (x-s*.06,1.44+.08*i,-.12,.163,.214)],[bronze,wine if i!=1 else blood],7)
                branch((x,1.338+.074*i,-.113),(x+s*(.141+i*.11),1.687+.132*i,-.27),.159,.007,bone)
        crest([(0,.62),(-.105,1.027),(0,1.315),(.105,1.027)],.41,.055,red)
        bell(0,.577,-.51,.796)
    finish(name)
    if hero:
        loft([(0,.002,.018,.248,.254),(0,.188,.039,.308,.326),(0,.326,.019,.348,.352),
             (0,.404,-.022,.332,.341),(0,.564,-.075,.235,.242),(0,.632,-.078,.097,.098)],
             [steel,dark,bronze,ivory,steel],12)
        for s in (-1,1):
            crest([(s*.057,.006),(s*.254,.035),(s*.313,.335),(s*.146,.282)],.175,.098,ivory)
            crest([(s*.016,.222),(s*.226,.293),(s*.186,.231),(s*.05,.199)],.358,.026,cyan)
            for j in range(3):
                branch((s*.27,.18+.091*j,.035),(s*(.433+.031*j),.347+j*.143,-.186),.066,.009,gold)
        crest([(0,.014),(-.077,.326),(0,.566),(.077,.326)],.337,.102,gold)
        # Curved, swept plume with individual split streamers.
        for j in range(3):
            x=.058*(j-1)
            for i in range(12):
                def edge(k):
                    t=k/12
                    return (x*(1+t),.568+.465*sin(t*pi*.95)-.461*t*t+.043*j,.121-1.18*t-.066*j)
                branch(edge(i),edge(i+1),.086*(1-i/14),.086*(1-(i+1)/14),[teal,cyan,'19c1bd'][j],5)
    else:
        loft([(0,-.111,.181,.119,.154),(0,.072,.115,.235,.224),(0,.316,.015,.37,.341),
              (0,.58,-.046,.321,.325),(0,.736,-.126,.132,.126)],[dark,dark,wine,bronze],9)
        for s in (-1,1):
            crest([(s*.024,-.155),(s*.12,-.066),(s*.269,.181),(s*.155,.212),(s*.046,.154)],.272,.101,bone)
            crest([(0,.269),(s*.356,.372),(s*.273,.62),(0,.506)],.26,.124,bone)
            crest([(s*.054,.201),(s*.256,.342),(s*.136,.211)],.377,.027,red)
            nodes=[(.195,.42,0,.161),(.43,.576,-.039,.139),(.628,.739,-.128,.108),
                   (.642,1.042,-.215,.061),(.521,1.288,-.131,.004)]
            for a,b in zip(nodes,nodes[1:]):
                branch((s*a[0],a[1],a[2]),(s*b[0],b[1],b[2]),a[3],b[3],bone)
            branch((s*.592,.735,-.126),(s*.956,1.05,-.23),.082,.007,bone)
            branch((s*.451,.624,-.018),(s*.455,.994,.041),.067,.002,bronze)
        crest([(0,.111),(-.102,.475),(0,.837),(.102,.475)],.382,.075,bronze)
        shape(0,.487,.485,.033,.112,.039,red,5)
    finish(name+'Helm')
    loft([(0,.015,.117,.165,.289),(0,.14,.114,.176,.294),(0,.237,.041,.141,.167),
          (0,.42,-.024,.157,.159),(0,.54,0,.175,.158),(0,.699,0,.14,.127)],[dark,shell,dark,bronze,dark],8)
    crest([(0,.198),(-.112,.434),(0,.594),(.112,.434)],.143,.038,high)
    finish(name+'Boot')
    loft([(0,.051,0,.133,.157),(0,-.231,0,.109,.111),(0,-.26,0,.174,.16),
          (0,-.426,.039,.132,.137),(0,-.47,.05,.139,.118),(0,-.587,.063,.102,.11)],
         [dark,bronze,shell,gold,dark],8)
    finish(name+'Arm')
    for j in range(10):
        def row(i):
            t=i/10
            return [(k*(.077+.047*t)+.09*t*t,1.383-1.21*t+.093*abs(k)*t-.156*(k%2)*t**4,
                     -.312-.483*t-(k%2)*.054-(0 if hero else .49)) for k in range(-4,5)]
        a,b=row(j),row(j+1)
        for k in range(8):
            c=gold if j==8 or k in (0,7) else cloth
            if (k in (3,4) and 2<=j<=6) or (k in (2,5) and j==3): c=glow
            face([a[k],a[k+1],b[k+1],b[k]],c)
    finish(name+'Mantle')
    if hero:
        for r,z,c in [(1,0,gold),(.914,.054,'123549'),(.751,.105,teal),(.595,.14,'123549')]:
            crest([(0,-.694*r),(-.409*r,-.148*r),(-.471*r,.326*r),(0,.572*r),
                   (.471*r,.326*r),(.409*r,-.148*r)],z,.064,c)
        for s in [-1,1]:
            for j in range(3):
                crest([(0,-.13+j*.11),(s*(.213+.061*j),.017+.127*j),
                       (s*(.225+.064*j),.092+.143*j),(0,-.046+.104*j)],.212,.022,ivory)
        crest([(0,-.488),(-.069,.019),(0,.398),(.069,.019)],.24,.04,gold)
        shape(0,.064,.28,.064,.121,.04,cyan)
        finish('Ward')
    post(0,-.294,0,.079,.594,trim,7)
    shape(0,-.286,0,.098,.124,.11,gold)
    if hero:
        for s in (-1,1):
            crest([(0,.117),(s*.4,.326),(s*.438,.496),(s*.224,.316),(0,.29)],-.087,.174,gold)
        outline=[(0,.22),(-.211,.41),(-.135,.62),(-.113,1.5),(0,1.941),(.113,1.5),(.135,.62),(.211,.41)]
        crest(outline,-.044,.088,ivory)
        for sign in (-1,1):
            face([(0,.291,sign*.102),(.109,1.5,sign*.044),(0,1.941,sign*.044)],steel)
            crest([(0,.38),(-.055,.508),(0,1.666),(.055,.508)],sign*.112,.01,cyan)
    else:
        post(0,.25,0,.066,1.56,trim,7)
        for s in [-1,1]:
            for r,z,c in [(1,-.09,bronze),(.81,.025,wine),(.54,.075,red)]:
                crest([(s*r*x,y) for x,y in [(0,.77),(.331,1.176),(.679,.943),(.539,1.626),(.251,1.928),(.287,1.596),(0,1.463)]],z,.105,c)
        post(0,1.622,0,.122,.63,bone,5,.01)
    finish(name+'Blade')
for i in range(13):
    a=R(0,tau)
    m=R(.62,1.6)
    face([(cos(a+b)*r,0,sin(a+b)*r) for r,b in [(.36*m,-.052),(m,0),(.36*m,.052)]],'ffffff')
finish('Splinters')
face([(-1,0,0),(1,0,0),(1,0,1),(-1,0,1)],'ffffff')
finish('Lane')
for name,start,end,inner in [('Mark',0,tau,.93),('Sweep',-1.25,1.25,.84),('Disk',0,tau,.005)]:
    for i in range(48):
        a=start+(end-start)*i/48
        b=start+(end-start)*(i+1)/48
        def edge(t):
            if name!='Sweep':return inner
            return 1-.128*sin(pi*(t-start)/(end-start))
        face([(r*sin(t),0,r*cos(t)) for r,t in [(edge(a),a),(1,a),(1,b),(edge(b),b)]],'ffffff')
        if name=='Sweep' and 8<=i<41:
            face([(r*sin(t),0,r*cos(t)) for r,t in [(.792,a),(.811,a),(.811,b),(.792,b)]],'ffffff')
    finish(name)
(out/'vault.json').write_text(json.dumps(dict(parts=parts),separators=(',',':')))
for i,obj in enumerate(bpy.context.scene.objects):
    if obj.name in ('MoonDial','Arcade','Glass','Geode','Stars'):
        obj.location.x=-35
    elif obj.name not in ('Dial','Ribs','Embers','Orchard','Canopy'):
        obj.location.x=14+i*2
# Write a scene library without user workspaces or file-browser history.
bpy.context.scene.name = "Bell Vault"
bpy.data.libraries.write(str(root/'ArtSource/Vault.blend'), {bpy.context.scene},
                         fake_user=True, compress=True)
