using UnityEngine;

namespace Necron
{
    public sealed partial class Ledger
    {
        // Signed depth selects a branch. The second point evolves the class skill.
        public int[] path=new int[6], refinements=new int[18], runes=new int[18], elements=new int[18];
        public int Points=>Level-1-Mathf.Abs(path[hero]);
        public bool Train(int side)
        {
            if(side==0) { path[hero]=0; return true; }
            if(Mathf.Abs(side)!=1 || Points<=0 || side*path[hero]<0 || Mathf.Abs(path[hero])>=3) return false;
            path[hero]+=side;
            return true;
        }
        public string Branch(int side)
        {
            string[] left={"Counter heals 6 more / Stun all free enemies","Long shots hit harder / Nine arrow fan",
                "Double splash radius / Freeze all free enemies","Dash heals 4 / Ambush twice as far",
                "Stronger hunter / Soul blasts hit the pack","Rapid turret / Fire twin turret bolts"};
            string[] right={"Extra armor / Bastion restores 30 life","Quick feet / Volley resets dash",
                "More life / Cast a burning nova on yourself","Longer critical window / Ambush heals 15",
                "Soul kills heal / Summon a stationary turret","Recover on hit / Deploy a moving drone"};
            return (side<0?left:right)[hero];
        }
        bool Trained()
        {
            if(!Range(path,6,-3,3) || !Range(refinements,18,0,3) ||
                !Range(runes,18,0,2) || !Range(elements,18,0,5)) return false;
            for(int i=0;i<6;i++)
                if(xp[i]<Threshold(Mathf.Abs(path[i])+1)) return false;
            for(int i=0;i<18;i++)
                if(refinements[i]>RefineCap(i) || ranks[i]<0 && (refinements[i]+runes[i]+elements[i])!=0) return false;
            return true;
        }
        public static int RefineCap(int i)=>1+(int)Weapon.All[i].Grade/2;
        public bool Craft(int option)
        {
            if(Held<0 || (uint)option>7 || coins<30 || ore<2) return false;
            if(option==0)
            {
                if(refinements[Held]>=RefineCap(Held) || ranks[Held]==0) return false;
                refinements[Held]++;
            }
            else if(option<=5)
            {
                if(elements[Held]==option || (int)Weapon.All[Held].Element==option && elements[Held]==0) return false;
                elements[Held]=option;
            }
            else
            {
                if(runes[Held]==option-5) return false;
                runes[Held]=option-5;
            }
            coins-=30; ore-=2;
            return true;
        }
        void TrainKit(Kit k,int id)
        {
            k.Branch=path[hero];
            k.Element=elements[id]==0?k.Gear.Element:(Element)elements[id];
            k.Power+=refinements[id]*3;
            if(runes[id]==1) k.Haste+=.15f;
            if(runes[id]==2) k.Drain+=3;
            if(k.Branch>0)
            {
                if(hero==0) k.Armor+=3;
                if(hero==1) k.Speed+=1;
                if(hero==2) k.Life+=25;
            }
        }
    }
}
