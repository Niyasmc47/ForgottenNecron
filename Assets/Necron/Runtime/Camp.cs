namespace Necron
{
    public sealed partial class Ledger
    {
        public int[] packs=new int[30];
        public int stars,lesson;
        public bool coach;
        public bool Starred(int id)=>(stars&(1<<id))!=0;
        bool PacksValid()
        {
            if(!Range(packs,30,0,18) || (uint)stars>=1<<18 || (uint)lesson>63) return false;
            for(int h=0;h<6;h++)
            {
                int w=packs[h*5]-1;
                if(w>=0 && (ranks?.Length!=18 || ranks[w]<0 || (int)Weapon.All[w].Owner!=h)) return false;
                for(int i=0;i<4;i++)
                {
                    int p=packs[h*5+i+1]-1;
                    if(p>=0 && (w<0 || p>=8 || pieces?.Length!=8 || pieces[p]<0 || (int)Piece.All[p].Slot!=i)) return false;
                }
            }
            return true;
        }
        public bool StorePack()
        {
            if(!Valid() || Held<0) return false;
            packs[hero*5]=Held+1;
            System.Array.Copy(slots,hero*4,packs,hero*5+1,4);
            return true;
        }
        public bool RestorePack()
        {
            if(!Valid() || packs[hero*5]==0) return false;
            equipped[hero]=packs[hero*5]-1;
            System.Array.Copy(packs,hero*5+1,slots,hero*4,4);
            return true;
        }
        public string Tip()=>(lesson&1)==0?"Move with arrows":(lesson&2)==0?"Hold attack to target the nearest foe":
            (lesson&4)==0?"Dash across a warning lane":(lesson&8)==0?"Guard just before a ring fills":
            (lesson&16)==0?"Use your class ability":(lesson&32)==0?"Win to choose a temporary power":"Watch the filling rings and lanes";
    }
    sealed partial class Folio
    {
        void Camp(Campaign c)
        {
            Header(c,"Camp");
            var b=c.Book;
            Plate(-298,16,554,425);
            Say("CLASS LOADOUT",-540,151,419,20,Gold);
            for(int i=0;i<5;i++)
            {
                int id=b.packs[5*b.hero+i]-1,y=97-i*46;
                Art(i==0?13:Slots[i-1],-517,y,30);
                Say(id<0?"Empty":i==0?Weapon.All[id].Name:Piece.All[id].Name,-470,y,385);
            }
            Action("Return",20,0,-231);
            Action(b.coach?"Skip training":"Start training",12,297,-136,375);
            Action("Save current",21,-426,-151,224);
            Action("Equip set",8,-172,-151,224);
            Plate(297,60,553,298);
            Say("TRAINING   /   "+(b.coach?"ACTIVE":"OPTIONAL"),63,159,467,19,Gold);
            Say("Inventory  •  Choose your class weapon and equip it. Use the forge to spend coins and ore.",63,90,467,18,Pale,90);
            Say("Earn XP in combat. Spend level points in the skill tree. Training adds prompts in real fights.",63,4,467,18,Pale,84);
            Say(b.coach?b.Tip():"Start here, then enter a dungeon.",63,-60,467,18,Mint);
        }
    }
}
