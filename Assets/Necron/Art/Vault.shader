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
            struct Input { float4 position : POSITION; float3 normal : NORMAL; float4 color : COLOR; };
            struct Output { float4 position : SV_POSITION; float3 color : COLOR; float3 world : TEXCOORD0; };
            Output vert(Input v)
            {
                Output o;
                o.world = TransformObjectToWorld(v.position.xyz);
                if (v.color.a > .35 && v.color.a < .65) {
                    float t=sin(o.world.y*3.2+_Time.y*2.1);
                    o.world.y+=.26*t;
                    o.world.x+=.12*sin(o.world.z*23+_Time.y*2+t*3);
                }
                o.position = TransformWorldToHClip(o.world);
                float3 n = TransformObjectToWorldNormal(v.normal);
                float key = saturate(dot(n,normalize(float3(-.53,.76,-.48))));
                float rim = saturate(dot(n,normalize(float3(.4,.38,.8))));
                float3 lighting = float3(.39,.47,.63)+key*float3(.89,.88,.85)+rim*float3(.32,.52,.79);
                o.color = lerp(v.color.rgb*lighting,v.color.rgb*1.9,v.color.a);
                return o;
            }
            float4 frag(Output i) : SV_Target
            {
                float2 p = abs(i.world.xz);
                float2 d = p - 6.16;
                float2 e = float2(max(p.x,p.y)-8.71,min(p.x,p.y));
                float f = min(dot(d,d),dot(e,e));
                if(i.world.z<0 && p.x<3) f=dot(d,d);
                float fire = saturate(1-f*.105)*(.968+.024*sin(6*_Time.y+i.world.x)+.008*sin(11*_Time.y));
                float3 c = i.color*(1+float3(2.9,.59,.02)*fire*fire);
                c += float3(.17,.043,.003)*fire*fire*fire*fire*fire;
                c *= 1-.60*smoothstep(8.6,12.2,length(p));
                return float4(c*_Tint.rgb,1);
            }
            ENDHLSL
        }
    }
}
