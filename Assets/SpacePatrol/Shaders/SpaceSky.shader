Shader "SpacePatrol/SpaceSky"
{
    Properties { _Nebula("Nebula", 2D) = "black" {} _NebulaStrength("Nebula Strength", Range(0,3)) = 0.7 _Stars("Star Brightness", Range(0,8)) = 3 _Rotation("Rotation", Range(0,360)) = 0 }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off
        ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Nebula); SAMPLER(sampler_Nebula);
            CBUFFER_START(UnityPerMaterial)
            float _NebulaStrength, _Stars, _Rotation;
            CBUFFER_END
            struct Varyings { float4 positionCS : SV_POSITION; float3 dir : TEXCOORD0; };
            Varyings Vert(float4 positionOS : POSITION)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(positionOS.xyz);
                float a = radians(_Rotation);
                o.dir = float3(cos(a) * positionOS.x - sin(a) * positionOS.z, positionOS.y, sin(a) * positionOS.x + cos(a) * positionOS.z);
                return o;
            }
            float3 Hash3(float3 p)
            {
                p = frac(p * float3(0.1031, 0.1030, 0.0973));
                p += dot(p, p.yxz + 33.33);
                return frac((p.xxy + p.yxx) * p.zyx);
            }
            float3 Layer(float3 d, float scale, float density, float size)
            {
                float3 p = d * scale;
                float3 cell = floor(p);
                float3 h = Hash3(cell);
                if (h.x > density) return 0;
                float3 star = normalize(cell + 0.5 + (Hash3(cell + 7.1) - 0.5) * 0.7);
                float px = fwidth(d.x) + fwidth(d.y) + fwidth(d.z);
                float radius = max(size / scale, px * 0.45);
                float dist = length(d - star);
                float bright = pow(h.y, 5) * 3 + 0.12;
                float3 tint = lerp(float3(1.0, 0.72, 0.48), float3(0.62, 0.78, 1.0), h.z);
                return tint * bright * exp(-dist * dist / (radius * radius)) * saturate(size / scale / radius + 0.35);
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float3 d = normalize(i.dir);
                float2 uv = float2(atan2(d.x, d.z) / TWO_PI + 0.5, asin(d.y) / PI + 0.5);
                float3 c = SAMPLE_TEXTURE2D_LOD(_Nebula, sampler_Nebula, uv, 0).rgb;
                c = pow(c, 1.35) * _NebulaStrength;
                c += (Layer(d, 48, 0.05, 0.034) * 2.2 + Layer(d, 105, 0.08, 0.05) + Layer(d, 215, 0.14, 0.09) * 0.5) * _Stars;
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
