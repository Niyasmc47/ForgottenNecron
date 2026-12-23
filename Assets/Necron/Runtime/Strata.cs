using UnityEngine;

namespace Necron
{
    public sealed partial class Ledger
    {
        public int cleared,mode,depth,shards,trophies,attuned;
        public bool compact;
        public int OpenMode=>Mathf.Min(4,OpenFloor);
        public int OpenFloor=>Mathf.Max(wins>0?1:0,cleared);
        public bool CanVisit(int floor)=>floor>=0 && floor<=OpenFloor && floor<=5;
        public void Victory(int floor)
        {
            wins++;
            if(floor==5) depth=Mathf.Min(depth+1,1000000);
            else cleared=Mathf.Max(cleared,floor+1);
        }
    }

    public static class Strata
    {
        public static readonly string[] Names={"Bell Vault","Night Vault","Spore Court","Ember Foundry","Prism Keep","Endless"};
        public static readonly string[] Clues={"Learn the gates","Sniper lanes","Ranged packs","Eclipse pressure","Elite patrols","Beat your record"};
        public static readonly int[] Floor={0x46515e,0x364073,0x33524c,0x633937,0x514777};
        public static readonly int[] Trim={0xffc35b,0x76abff,0x97ef86,0xff753d,0x72ecff};
        public static readonly Kind[,] Packs={
            {Kind.Husk,Kind.Hound,Kind.Seer,Kind.Sentinel},
            {Kind.Sniper,Kind.Hound,Kind.Warden,Kind.Sentinel},
            {Kind.Seer,Kind.Reaper,Kind.Seer,Kind.Warden},
            {Kind.Warden,Kind.Bulwark,Kind.Charger,Kind.Sniper},
            {Kind.Bulwark,Kind.Warden,Kind.Sniper,Kind.Sentinel}};
        public static readonly Kind[,] Support={
            {Kind.Husk,Kind.Hound,Kind.Husk,Kind.Hound},
            {Kind.Hound,Kind.Hound,Kind.Seer,Kind.Hound},
            {Kind.Hound,Kind.Seer,Kind.Sniper,Kind.Bulwark},
            {Kind.Hound,Kind.Seer,Kind.Warden,Kind.Sentinel},
            {Kind.Sniper,Kind.Reaper,Kind.Cantor,Kind.Warden}};
    }
}
