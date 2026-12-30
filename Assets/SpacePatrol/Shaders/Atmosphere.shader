Shader "SpacePatrol/Atmosphere"
{
    Properties
    {
        [HDR] _Color("Color", Color) = (0.3,0.6,1,1)
        _Shell("Shell Scale", Float) = 1.12
        _Falloff("Falloff", Range(1,80)) = 26
        _Intensity("Intensity", Range(0,4)) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-50" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One One
            ZWrite Off
            Cull Front
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Color; float _Shell, _Falloff, _Intensity;
            CBUFFER_END
            float4 _SunDirection;
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; };
            Varyings Vert(float4 positionOS : POSITION)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float3 center = TransformObjectToWorld(float3(0, 0, 0));
                float radius = length(TransformObjectToWorld(float3(0.5, 0, 0)) - center) / _Shell;
                float3 dir = normalize(i.positionWS - _WorldSpaceCameraPos);
                float along = dot(center - _WorldSpaceCameraPos, dir);
                float3 closest = _WorldSpaceCameraPos + dir * along - center;
                float height = length(closest) / radius - 1;
                float glow = exp(-max(height, 0) * _Falloff) * smoothstep(_Shell - 1, (_Shell - 1) * 0.55, height);
                float sun = saturate(dot(normalize(closest), normalize(_SunDirection.xyz)) * 0.75 + 0.35);
                return half4(_Color.rgb * glow * sun * sun * _Intensity, 1);
            }
            ENDHLSL
        }
    }
}
