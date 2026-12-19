"""Deterministic signed mono PCM. No samples or network resources."""
import math, random, struct, wave
from pathlib import Path
from math import sin, exp, tau

audio=Path(__file__).resolve().parents[2]/'Assets/Necron/Audio'
audio.mkdir(parents=True,exist_ok=True)

def bake(name,duration,voice,peak=.54,rate=44100):
    rng=random.Random(name)
    count=round(rate*duration)
    samples=[]
    slow=mid=phase=0
    for i in range(count):
        t=i/rate
        u=t/duration
        white=rng.uniform(-1,1)
        slow+=.011*(white-slow)
        mid+=.22*(white-mid)
        sample=voice(t,u,white,mid,slow)
        samples.append(sample*min(1,t*330,(duration-t)*60))
    scale=32767*peak/max(abs(x) for x in samples)
    with wave.open(str(audio/(name+'.wav')),'wb') as stream:
        stream.setparams((1,2,rate,0,'NONE','NONE'))
        stream.writeframes(struct.pack('<%dh'%count,*(round(x*scale) for x in samples)))

def tone(f,t): return sin(tau*f*t)
def bell(f,t):
    return sum(g*tone(f*r,t)*exp(-k*t) for r,g,k in
               [(1,1,3),(2.013,.44,4.3),(2.752,.21,5.3),(4.28,.13,8),(5.75,.09,12)])

for i,suffix in enumerate(['','B','C']):
    bake('Swing'+suffix,.29,lambda t,u,w,m,s:
         (m+.17*w+.092*tone(690-i*26-735*t,t))*sin(math.pi*u)**3+.05*bell(1150+i*71,t),.46)
    bake('Hit'+suffix,.46,lambda t,u,w,m,s:
         (.7*w+2*m)*exp(-42*t)+tone(81+i*4+136*exp(-37*t),t)*exp(-13*t)+.31*bell(702+41*i,t))
bake('Dash',.39,lambda t,u,w,m,s:(1.2*m+.1*tone(230+410*t,t))*sin(math.pi*u)**2)
bake('Warn',.69,lambda t,u,w,m,s:bell(146,t)+(.18*m+.45*tone(196+33*t,t))*u**2)
bake('Smash',.74,lambda t,u,w,m,s:(tone(58+97*exp(-24*t),t)+m*1.8)*exp(-6*t)+.29*bell(96,t))
bake('Hurt',.42,lambda t,u,w,m,s:(tone(230-260*t,t)+m)*exp(-9*t))
bake('Guard',.4,lambda t,u,w,m,s:.48*bell(588,t)+bell(880,t)*u)
bake('Counter',.76,lambda t,u,w,m,s:bell(587,t)+.7*bell(880,t)+m*exp(-20*t))
bake('Chime',.81,lambda t,u,w,m,s:bell(311,t)+u*bell(466,t*.37)+.18*m*u)
bake('Toll',.68,lambda t,u,w,m,s:(tone(398-340*t,t)+m*2)*exp(-5*t)+.34*bell(156,t))
def phrase(notes,step):
    return lambda t,u,w,m,s:sum(bell(f,t-i*step) for i,f in enumerate(notes) if t>=i*step)
bake('Clear',1.85,phrase([293.66,440,587.33,739.99],.18))
bake('Fall',1.85,phrase([220,164.81,110,73.42],.24))
bake('Crypt',12,lambda t,u,w,m,s: (s+.015*m+.039*tone(55,t)+.026*tone(82.5,t))*
     (1-.3*tone(.25,t))*min(1,t,12-t),.39,22050)
notes=[146.83,220,293.66,261.63,196,164.81,220,110,146.83,220,349.23,329.63,261.63,196,164.81,110]
def score(t,u,w,m,s):
    i=int(t)
    f=notes[i]
    return (bell(f,t-i)*.49+.3*tone(f*.5,t-i)*sin(math.pi*(t-i))**2+
            .26*tone(73.5,t)+.15*tone(110,t)+.08*tone(147,t)) * min(1,t*4,16-t)
bake('Vigil',16,score,.37,22050)
