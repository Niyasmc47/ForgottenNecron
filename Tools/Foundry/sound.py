"""Bell Vault score and Foley. Original modal synthesis, no samples."""
from math import sin,cos,exp,pi,tau,tanh
from pathlib import Path
from array import array
import wave, random

audio=Path(__file__).resolve().parents[2]/'Assets/Necron/Audio'
audio.mkdir(exist_ok=True,parents=True)

def bake(name,seconds,peak,room=.18,rate=44100):
    global data,gen,sr
    data=[0.] * round(seconds*rate)
    sr=rate
    gen=random.Random(name)
    def write():
        # Early reflections, then diffuse feedback across four unrelated delays.
        for delay,gain in [(.033,.37),(.061,.28),(.113,.39),(.167,.33),(.247,.27)]:
            lag=round(sr*delay)
            state=0
            for i in range(lag,len(data)):
                state+=.34*(data[i-lag]-state)
                data[i]+=state*room*gain*2.1
        scale=1.14/max(map(abs,data))
        pcm=array('h',(round(tanh(sample*scale)*peak*39800*min(1,i/(.002*sr),(len(data)-1-i)/(.038*sr))) for i,sample in enumerate(data)))
        with wave.open(str(audio/(name+'.wav')),'wb') as f:
            f.setparams((1,2,sr,0,'NONE','NONE'))
            f.writeframes(pcm.tobytes())
    return write

def layer(start,length,body):
    offset=int(start*sr)
    for j in range(min(len(data)-offset,int(length*sr))):
        t=j/sr
        data[offset+j]+=body(t,t/length)*min(1,t*1050,(length-t)*245)

def air(start,length,amp,bass,treble,peak=.18):
    lo=hi=0
    def body(t,u):
        nonlocal lo,hi
        x=gen.uniform(-1,1)
        hi+=treble*(x-hi)
        lo+=bass*(hi-lo)
        return (hi-lo)*amp*exp(-((u-peak)/.217)**2)
    layer(start,length,body)

def note(start,length,f,amp,attack=.004,decay=5,bend=0,vibrato=0):
    def body(t,u):
        phase=f*t+bend*(1-exp(-31*t))/31+vibrato*sin(t*31)
        return amp*sin(tau*phase)*min(1,t/attack)*exp(-t*decay)
    layer(start,length,body)

def metal(at,f,gain):
    for mult,level,k in [(1,.62,6.4),(1.499,.26,7.1),(2.412,.14,10),(3.08,.11,12),(4.77,.055,19)]:
        note(at,.99,f*mult,level*gain,.003,k)

def thump(at,base,amp):
    note(at,.57,base,amp,.002,13,base*2.7)
    note(at,.39,base*1.52,amp*.42,.002,20,base*3.8)
    air(at,.14,amp*1.9,.014,.13,.13)

for i,suffix in enumerate(['','B','C']):
    save=bake('Swing'+suffix,[.39,.47,.62][i],.47,.21)
    air(0,[.23,.31,.50][i],2.45,.014,[.44,.64,.19][i],[.33,.36,.42][i])
    air(.021,.23+.038*i,.78,.12,.85,.22+i*.19)
    note(.01,.41,[189,246,124][i],.14,.052,10,[217,-115,281][i])
    if i==1: metal(.068,988,.095)
    if i==2: air(.18,.33,1.54,.063,.59,.15)
    save()
    save=bake('Hit'+suffix,[.65,.76,1.14][i],.81,.29)
    thump(0,[91,76,54][i],1.12)
    air(0,.084,1.82,.11,.97,.13)
    metal(.004,[552,743,351][i],.83)
    for j in range(4+i*2):
        air(.035+gen.random()*.145,.054,.48,.05,.63,.21)
    if i==2:
        thump(.067,47,.78)
        metal(.039,196,.72)
    save()

save=bake('Guard',.53,.52)
metal(0,582,.56)
metal(.052,872,.61)
air(.01,.32,.77,.05,.63,.36)
save()
save=bake('Counter',1.26,.81,.38)
thump(0,82,1)
metal(0,587,1.35)
metal(.023,880,1.18)
air(.002,.14,1.35,.03,.74,.16)
save()
save=bake('Menu',.32,.27)
note(0,.24,880,.35,.001,29)
note(.021,.25,1320,.26,.002,24)
air(0,.061,.45,.16,.77,.1)
save()
save=bake('Dash',.48,.57)
air(0,.27,2,.007,.23,.39)
air(.072,.33,.67,.08,.94,.28)
note(.035,.4,93,.18,.035,11,221)
save()
for name,base in [('Groan',72),('Hurt',116)]:
    save=bake(name,.69,.48,.25)
    for f in [base,base*1.045,base*.979]:
        layer(0,.54,lambda t,u:tanh(3*sin(tau*(f*t-27*t*t+.085*sin(127*t))))*
              (.68+.26*sin(174*t))*exp(-6*t)*min(1,t*39))
    air(.009,.46,2,.025,.23,.22)
    save()
for name,f in [('Warn',147),('Chime',293.66)]:
    save=bake(name,.86,.64,.34)
    metal(0,f,1.05)
    if name=='Chime':metal(.167,f*1.5,.86)
    air(.09,.68,.86,.033,.29,.74)
    note(0,.74,f*.5,.44,.32,2)
    save()
for name,f in [('Smash',48),('Toll',110)]:
    save=bake(name,1.27,.76,.35)
    thump(0,f,1.15)
    air(.003,.4,2.25,.005,.24,.14)
    if name=='Smash':
        for i in range(12):air(.045+i*.019,.103,.55,.015,.54,.17)
    else: metal(.021,219,1.23)
    save()
for name,notes in [('Clear',[293.66,440,587.33,659.25,880]),('Fall',[220,164.81,146.83,110])]:
    save=bake(name,2.62,.48,.46)
    for j,f in enumerate(notes):
        metal(j*.22,f,.56)
        note(j*.22,1.6,f*.5,.26,.097,1.73)
    save()
save=bake('Crypt',16,.27,.31,22050)
for i in range(8):
    air(i*1.87,3.55,1.4,.002,.029,.52)
    at=i*1.91+gen.uniform(.2,.9)
    note(at,.29,gen.uniform(713,1382),.029,.002,24,-291)
for j in range(4):
    note(j*3.8,4.5,55,.042,1.6,.41,vibrato=.05)
save()

# Four eight-beat phrases. Low bowed fifths support the three-note bell answer.
save=bake('Vigil',32,.34,.51,22050)
def pitch(midi):return 440*2**((midi-69)/12)
for j,root in enumerate([38,34,41,36,38,34,33,38]):
    at=j*4
    for interval,amp in [(0,.32),(7,.12),(12,.145),(19,.048)]:
        for cents in [.997,1.003]:
            f=pitch(root+interval)*cents
            layer(at,4.68,lambda t,u:amp*sin(tau*f*t+.118*sin(27*t))*sin(pi*u)**1.5)
    if j>1:
        for offset in (0,1.54,2.92):thump(at+offset,54,.086 if offset==0 else .043)
for at,midi in [(1,62),(1.75,69),(3,65),(5,64),(6.5,62),(9,57),(10,62),(11.5,65),
                (13,67),(14.75,64),(17,62),(17.75,69),(19,72),(20.5,69),(22,65),
                (23,62),(24.5,61),(26,57),(28,62),(28.75,69),(29.5,62)]:
    f=pitch(midi)
    metal(at,f,.43)
    note(at,2.32,f*.5,.235,.034,1.24,vibrato=.011)
    note(at+.351,1.5,f,.069,.032,2.4)
save()

for name,f in [('Willow',392),('Latch',233),('Cinder',622),('Bastion',98),
               ('Volley',494),('Frost',880),('Regent',73),('Passage',294),('Mint',740)]:
    save=bake(name,.92,.47,.27,22050)
    air(0,.21,.75,.025,.43)
    note(0,.7,f,.45,.005,7,f*.45)
    if name in ['Bastion','Regent','Latch']:thump(.036,f*.56,1)
    if name in ['Frost','Cinder','Passage','Mint']:metal(.09,f*1.5,.46)
    if name in ['Willow','Volley','Latch']:note(.024,.38,f*2,.23,.006,14,-f)
    if name in ['Passage','Mint','Volley']:metal(.17,f*2,.26)
    save()
