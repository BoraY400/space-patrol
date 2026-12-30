Shader "SpacePatrol/Rings"
{
    Properties { _RingMap("Ring Map", 2D) = "white" {} _Inner("Inner Radius", Range(0,1)) = 0.55 _Brightness("Brightness", Range(0,4)) = 1.4 }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-40" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_RingMap); SAMPLER(sampler_RingMap);
            CBUFFER_START(UnityPerMaterial)
            float _Inner, _Brightness;
            CBUFFER_END
            float4 _SunDirection;
            float4 _PlanetSphere;
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionOS : TEXCOORD0; float3 positionWS : TEXCOORD1; };
            Varyings Vert(float4 positionOS : POSITION)
            {
                Varyings o;
                o.positionOS = positionOS.xyz;
                o.positionWS = TransformObjectToWorld(positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float r = length(i.positionOS.xz) * 2;
                float t = (r - _Inner) / (1 - _Inner);
                clip(t);
                clip(1 - t);
                half4 c = SAMPLE_TEXTURE2D(_RingMap, sampler_RingMap, float2(t, 0.5));
                float3 l = normalize(_SunDirection.xyz);
                float3 rel = i.positionWS - _PlanetSphere.xyz;
                float along = dot(rel, l);
                float dist = length(rel - l * along);
                float shade = along < 0 ? smoothstep(_PlanetSphere.w * 0.97, _PlanetSphere.w * 1.04, dist) : 1;
                return half4(c.rgb * _Brightness * lerp(0.03, 1, shade), c.a);
            }
            ENDHLSL
        }
    }
}
