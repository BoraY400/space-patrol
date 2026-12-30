Shader "SpacePatrol/LightBeam"
{
    Properties { [HDR] _Color("Color", Color) = (0.5,0.8,1,1) _Intensity("Intensity", Range(0,2)) = 0.2 _Softness("Softness", Range(0.5,6)) = 2.2 }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+20" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One One
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Color; float _Intensity, _Softness;
            CBUFFER_END
            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float3 positionWS : TEXCOORD1; float3 normalWS : TEXCOORD2; };
            Varyings Vert(Attributes i)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(i.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(i.normalOS);
                o.uv = i.uv;
                return o;
            }
            float Hash(float3 p) { p = frac(p * 0.3183 + 0.1); p *= 17; return frac(p.x * p.y * p.z * (p.x + p.y + p.z)); }
            float Noise(float3 x)
            {
                float3 p = floor(x), f = frac(x);
                f = f * f * (3 - 2 * f);
                return lerp(lerp(lerp(Hash(p), Hash(p + float3(1,0,0)), f.x), lerp(Hash(p + float3(0,1,0)), Hash(p + float3(1,1,0)), f.x), f.y),
                    lerp(lerp(Hash(p + float3(0,0,1)), Hash(p + float3(1,0,1)), f.x), lerp(Hash(p + float3(0,1,1)), Hash(p + float3(1,1,1)), f.x), f.y), f.z);
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float3 v = GetWorldSpaceNormalizeViewDir(i.positionWS);
                float edge = pow(saturate(abs(dot(normalize(i.normalWS), v))), _Softness);
                float along = saturate(i.uv.y);
                float fade = pow(saturate(1 - along), 1.6) * smoothstep(0, 0.06, along);
                float smoke = 0.55 + 0.9 * Noise(i.positionWS * 2.3 + float3(_Time.y * 0.12, -_Time.y * 0.08, _Time.y * 0.05)) * Noise(i.positionWS * 5.1 - _Time.y * 0.1);
                float2 screen = GetNormalizedScreenSpaceUV(i.positionCS);
                float scene = LinearEyeDepth(SampleSceneDepth(screen), _ZBufferParams);
                float self = LinearEyeDepth(i.positionCS.z, _ZBufferParams);
                float soft = saturate((scene - self) * 1.6);
                float3 glow = _Color.rgb * edge * fade * smoke * soft * _Intensity;
                return half4(clamp(glow, 0, 0.6), 1);
            }
            ENDHLSL
        }
    }
}
