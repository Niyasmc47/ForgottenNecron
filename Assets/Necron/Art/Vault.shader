Shader "Necron/Vault"
{
    Properties { _Tint ("Tint", Color) = (1,1,1,1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Tint;
            CBUFFER_END
            float _Moon, _Journey;
            float4 _Feet;
            struct Input { float4 position : POSITION; float3 normal : NORMAL; float4 color : COLOR; };
            struct Output { float4 position : SV_POSITION; float3 color : COLOR; float3 world : TEXCOORD0; float2 kind:TEXCOORD1; float cover:TEXCOORD2; };
            float hash(float2 p)
            {
                float3 a=frac(p.xyx*float3(.1031,.103,.0973));
                a+=dot(a,a.yzx+33.33);
                return frac((a.x+a.y)*a.z);
            }
            float grain(float2 p)
            {
                float2 u=frac(p);
                float2 b=floor(p);
                u=u*u*(3-2*u);
                return lerp(lerp(hash(b),hash(b+float2(1,0)),u.x),
                    lerp(hash(b+float2(0,1)),hash(b+1),u.x),u.y);
            }
            Output vert(Input v)
            {
                Output o;
                o.world=TransformObjectToWorld(v.position.xyz);
                float role=v.color.a;
                float actor=1-step(.04,abs(role-.25));
                float glow=step(.95,role);
                if(abs(role-.5)<.03)
                {
                    float seed=o.world.z*1.36+o.world.y*.17;
                    o.world+=float3(.85*sin(seed+_Time.y*.65),sin(_Time.y+seed)*.36,.41*cos(_Time.y+seed));
                    glow=.72;
                }
                o.position=TransformWorldToHClip(o.world);
                float3 n=TransformObjectToWorldNormal(v.normal);
                float3 sun=normalize(lerp(float3(-.57,.81,.29),float3(.41,.69,.78),_Moon));
                float k=saturate(dot(n,sun));
                float back=saturate(dot(n,normalize(float3(.42,.37,-.77))));
                float3 ambient=lerp(float3(.29,.4,.52),float3(.38,.26,.61),_Moon);
                float3 lit=lerp(float3(1.39,1.15,.79),float3(.48,1.22,1.94),_Moon);
                float3 c=v.color.rgb;
                float facing=saturate(dot(n,normalize(float3(0,.66,-.75))));
                float rim=pow(1-facing,3)*k;
                float spec=pow(saturate(dot(n,normalize(sun+float3(0,.66,-.75)))),14);
                o.color=c*(ambient+lit*k+back*.39+actor*.16)+
                    actor*(lit*(rim*.29+spec*.22)+float3(.008,.006,.009));
                o.color*=lerp(1,.83,actor);
                o.color=lerp(o.color,c*(c.g>.6 && c.b>.91 ? .86 : 1.54),glow);
                o.kind=float2(actor,glow);
                // Keep foreground foliage and pillars out of the two characters' projection.
                float2 projected=o.world.xz+float2(0,1.15*o.world.y);
                float2 toPlayer=projected-_Feet.xy-float2(0,1.27);
                float2 toHusk=projected-_Feet.zw-float2(0,1.32);
                o.cover=min(dot(toPlayer,toPlayer),dot(toHusk,toHusk));
                return o;
            }
            float occlusion(float2 p)
            {
                float2 axis=lerp(float2(.87,-.5),float2(-.39,-.91),_Moon);
                float u=dot(p,axis);
                float v=p.x*axis.y-p.y*axis.x;
                float2 q=float2((u-.56)*.86,v*1.77);
                return 1-.54*(1-smoothstep(.21,1.26,dot(q,q)))-.35*(1-smoothstep(.04,.62,dot(p,p)));
            }
            float4 frag(Output i):SV_Target
            {
                float2 p=i.world.xz;
                float h=i.world.y;
                if (i.kind.x<.1 && h>.34 && (dot(p,p)>63 || _Journey>.5) && i.cover<3.6)
                    clip(i.cover-2.75-hash(floor(i.position.xy))*.78);
                float r=lerp(length(p),length(p-_Feet.xy)*.50,_Journey);
                float3 color=i.color;
                if(i.kind.x>.9)
                {
                    float bounce=saturate(h*.75);
                    return float4(color*_Tint.rgb*(.70+.30*bounce),1);
                }
                float2 uv=p+h*float2(.32,1);
                float mottling=grain(uv*1.24)+grain(uv*6)*.43+hash(floor(uv*70))*.21;
                float sun=grain(p*.48+float2(4,h*.08))+.23*grain(p*1.8);
                float shaft=smoothstep(-.75,.67,sin(uv.x*.97+uv.y*.74+sun*.66));
                float pool=smoothstep(.28,.95,sun*.7+shaft*.39);
                float3 tint=lerp(float3(.36,.52,.69),float3(1.26,1.01,.71),pool);
                float3 cold=lerp(float3(.55,.46,.88),float3(.79,1.43,1.95),shaft*.61+sun*.29);
                float gate=1-smoothstep(1,4.1,length(p-float2(0,8.4)));
                float2 lamp=abs(float2(abs(p.x)-8.25,p.y+1.43));
                float flare=saturate(1-length(lamp)*.36);
                float3 illumination=lerp(tint,cold,_Moon);
                color*=lerp(illumination*(.77+.35*mottling),float3(1,1,1),max(i.kind.x,i.kind.y));
                float ground=1-smoothstep(.06,.34,abs(h));
                float caustic=grain(uv*.84+float2(0,_Time.y*.055));
                color+=_Moon*ground*float3(.027,.054,.086)*smoothstep(.46,.84,caustic);
                color*=1-ground*(.15+.25*smoothstep(5,8,r));
                color*=lerp(1,occlusion(p-_Feet.xy)*occlusion(p-_Feet.zw),ground);
                color+=lerp(float3(.31,.11,.018),float3(.035,.146,.32),_Moon)*
                    (gate*gate*.82+flare*flare*.73);
                float3 mist=lerp(float3(.095,.245,.26),float3(.12,.085,.32),_Moon);
                float fog=saturate(max(-h*.17,smoothstep(10,21,r)*.86));
                color=lerp(color,mist,fog);
                color+=shaft*shaft*lerp(float3(.047,.031,.007),float3(.013,.021,.061),_Moon)*smoothstep(3,9,r);
                color*=1-.41*smoothstep(8.5,14.5,r);
                return float4(color*_Tint.rgb,1);
            }
            ENDHLSL
        }
    }
}
