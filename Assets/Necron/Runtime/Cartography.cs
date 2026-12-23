using UnityEngine;
using UnityEngine.UI;

namespace Necron
{
    public static class Words
    {
        public static string Name(this Role role)=>role switch
        {
            Role.Vanguard=>"Knight", Role.Arcanist=>"Mage", _=>role.ToString()
        };
    }
    sealed class Cartography
    {
        readonly Image[] halls=new Image[8], links=new Image[8];
        readonly Image marker;
        readonly Image[] branches=new Image[4];
        readonly Text caption;
        readonly Transform root;
        static Image Square(Transform parent,float x,float y,float w,float h)
        {
            var image=new GameObject("Map",typeof(RectTransform),typeof(Image)).GetComponent<Image>();
            image.transform.SetParent(parent,false);
            image.rectTransform.sizeDelta=new(w,h);
            image.rectTransform.anchoredPosition=new(x,y);
            image.color=new Color(.07f,.1f,.16f,.9f);
            return image;
        }
        public Cartography(Vault v)
        {
            root=Square(v.hud.transform,0,0,264,152).transform;
            var rt=(RectTransform)root;
            rt.anchorMin=rt.anchorMax=new Vector2(1,1);
            rt.anchoredPosition=new(-155,-153);
            for(int i=0;i<8;i++)
            {
                int j=i<5?i:i-5;
                float x=(j-2)*47, y=i<5?10:i==6?-26:46;
                links[i]=Square(root,i<5?x+23:x,i<5?10:(y+10)/2,i<5?25:4,i<5?4:25);
                links[i].color=new Color(.68f,.5f,.27f);
                var tile=halls[i]=Square(root,x,y,28,18);
                if(i>=4)
                {
                    var text=Object.Instantiate(v.hud.hint,tile.transform);
                    text.rectTransform.anchoredPosition=Vector2.zero;
                    text.fontSize=14;
                    text.text=new[]{"B","T","!","?"}[i-4];
                }
            }
            for(int i=0;i<4;i++) branches[i]=Square(root,0,0,1,1);
            marker=Square(root,0,0,7,7);
            marker.color=Color.white;
            caption=Object.Instantiate(v.hud.hint,root);
            caption.rectTransform.anchoredPosition=new Vector2(0,-59);
            caption.fontSize=14;
            root.gameObject.SetActive(false);
        }
        public void Draw(Expedition run,Vector2 p,bool visible,bool exploring,bool compact)
        {
            if(root.gameObject.activeSelf!=visible) root.gameObject.SetActive(visible);
            if(!visible) return;
            var rectMap=(RectTransform)root;
            rectMap.anchorMin=rectMap.anchorMax=new Vector2(exploring?1:0,1);
            rectMap.anchoredPosition=exploring?new(-155,-153):new(187,-207);
            rectMap.localScale=compact?Vector3.one*.8f:Vector3.one;
            var r=run.Route;
            marker.rectTransform.anchoredPosition=r.Map.Project(p);
            caption.text=run.Challenge?"Challenge Room":r.Map.Label(p,r);
            if(r==previous && cleared==r.Clears && index==r.Index && state==r.State && secret==r.Map.Visited[2] &&
                loot==r.Map.Visited[0] && challenge==r.Map.Visited[1]) return;
            if(previous!=r)
            {
                for(int j=0;j<5;j++)
                {
                    var rect=r.Map.Rooms[j];
                    float x=(j-2)*47;
                    halls[j].rectTransform.anchoredPosition=new(x,10+rect.center.y*1.48f);
                    halls[j].rectTransform.sizeDelta=new(rect.width*1.55f,rect.height*1.48f);
                    links[j].rectTransform.anchoredPosition=new(x+23,10+r.Map.Paths[j].center.y*1.48f);
                    if(j>=3) continue;
                    float y=10+r.Map.Wings[j].center.y*1.48f;
                    halls[5+j].rectTransform.anchoredPosition=new(x,y);
                    links[5+j].rectTransform.anchoredPosition=new(x,(y+10)/2);
                    links[5+j].rectTransform.sizeDelta=new(4,Mathf.Abs(y-10));
                }
            }
            for(int j=0;j<branches.Length;j++)
            {
                var item=branches[j];
                item.gameObject.SetActive(j<r.Map.Extra.Length && r.Clears>(j<2?0:3));
                if(item.gameObject.activeSelf) Fit(item,r.Map.Extra[j],r.Map);
            }
            if(r.Map.Circuit)
            {
                for(int j=0;j<8;j++)
                {
                    Fit(halls[j],j<5?r.Map.Rooms[j]:r.Map.Wings[j-5],r.Map);
                    Fit(links[j],j<5?r.Map.Paths[j]:r.Map.Spurs[j-5],r.Map);
                }
            }
            previous=r; cleared=r.Clears; index=r.Index; state=r.State;
            secret=r.Map.Visited[2]; loot=r.Map.Visited[0]; challenge=r.Map.Visited[1];
            for(int i=0;i<8;i++)
            {
                bool known=i<5?i<=r.Index || i==r.Index+1 && r.State==Gate.Open:
                    i==7?r.Map.Visited[2]:r.Clears>i-5;
                bool done=i<5?i<r.Clears:r.Map.Visited[i-5];
                halls[i].gameObject.SetActive(known);
                links[i].gameObject.SetActive(i<5?i<r.Clears:known);
                halls[i].color=done?new Color(.09f,.56f,.47f):new Color(.58f,.25f,.21f);
            }
        }
        static void Fit(Image item,RectInt rect,Depths map)
        {
            item.rectTransform.anchoredPosition=map.Project(rect.center);
            item.rectTransform.sizeDelta=new(rect.width*1.23f,rect.height*.89f);
            if(item.transform.childCount==0) item.color=new Color(.75f,.55f,.27f);
        }
        Route previous;
        Gate state;
        int cleared,index;
        bool secret,loot,challenge;
    }
}
