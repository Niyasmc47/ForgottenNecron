using UnityEngine;

namespace Necron
{
    // Separate Web Audio sources give the same controls on browsers and native players.
    public sealed class VaultMix : MonoBehaviour
    {
        public AudioSource music, ambience;
        public AudioSource[] effects;
        public AudioClip[] clips;
        public AudioClip[] swings, impacts;
        [Range(0,1)] public float master=.76f, score=.36f, room=.34f, sfx=.74f;
        public bool Muted { get; private set; }
        bool started;
        int voice;
        public AudioClip menu,groan;
        public float menuGain=1;
        public void Menu() => Play(menu);

        public void Activate()
        {
            if(started) return;
            started=true;
            Apply();
            music.Play();
            ambience.Play();
        }
        public void Load(Ledger b)
        {
            menuGain=b.options.menu*.1f;
            master=b.gains[0]; score=b.gains[1]; room=b.gains[2]; sfx=b.gains[3]; Muted=b.muted;
            Apply();
        }
        public void Mute() { Muted=!Muted; Apply(); }
        public void Adjust(int bus,float change)
        {
            switch(bus)
            {
                case 0: master=Mathf.Clamp01(master+change); break;
                case 1: score=Mathf.Clamp01(score+change); break;
                case 2: room=Mathf.Clamp01(room+change); break;
                case 3: sfx=Mathf.Clamp01(sfx+change); break;
            }
            Apply();
        }
        void Apply()
        {
            float gain=Muted ? 0:master;
            music.volume=gain*score;
            ambience.volume=gain*room;
            foreach(var channel in effects) channel.volume=gain*sfx*.62f;
        }
        public void ResetVoices()
        {
            foreach(var channel in effects) channel.Stop();
        }
        public void Feedback(Cue events,int cut)
        {
            int stage=Mathf.Clamp(cut-1,0,2);
            for(int i=0;i<10;i++)
            {
                if(((int)events & (1<<i))==0) continue;
                Play(i==0 ? swings[stage] :
                    i==1 ? impacts[stage] : clips[i]);
            }
            if((events & Cue.Counter)!=0 || stage==2 && (events & Cue.Hit)!=0) Play(groan);
        }
        public void Finish(bool won) => Play(clips[won?10:11]);
        public void Play(AudioClip clip,float pitch=1)
        {
            var channel=effects[voice++%effects.Length];
            channel.volume=(Muted?0:master)*(clip==menu?menuGain:sfx)*.62f;
            channel.pitch=pitch;
            channel.clip=clip;
            channel.Play();
        }
    }
}
