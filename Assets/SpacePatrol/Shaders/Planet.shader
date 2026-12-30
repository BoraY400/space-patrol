Shader "SpacePatrol/Planet"
{
    Properties
    {
        _ColorMap("Color", 2D) = "white" {}
        [Normal] _NormalMap("Normal", 2D) = "bump" {}
        _GlossMap("Gloss", 2D) = "black" {}
        _CloudMap("Clouds", 2D) = "black" {}
        _NormalStrength("Normal Strength", Range(0,3)) = 1
        _Gloss("Gloss", Range(0,2)) = 1
        _CloudAmount("Cloud Amount", Range(0,1)) = 0.6
        _CloudSpeed("Cloud Speed", Float) = 0.002
        _CloudColor("Cloud Color", Color) = (1,1,1,1)
        [HDR] _Atmosphere("Atmosphere", Color) = (0.3,0.6,1,1)
        _AtmospherePower("Atmosphere Power", Range(1,8)) = 3
        [HDR] _SunColor("Sun Color", Color) = (1.7,1.6,1.45,1)
        _Lightning("Lightning", Range(0,3)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+10" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_ColorMap); SAMPLER(sampler_ColorMap);
            TEXTURE2D(_NormalMap); SAMPLER(sampler_NormalMap);
            TEXTURE2D(_GlossMap); SAMPLER(sampler_GlossMap);
            TEXTURE2D(_CloudMap); SAMPLER(sampler_CloudMap);
            CBUFFER_START(UnityPerMaterial)
            half4 _CloudColor, _Atmosphere, _SunColor;
            float _NormalStrength, _Gloss, _CloudAmount, _CloudSpeed, _AtmospherePower, _Lightning;
            CBUFFER_END
            float4 _SunDirection;
            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float4 tangentOS : TANGENT; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float3 positionWS : TEXCOORD1; float3 normalWS : TEXCOORD2; float4 tangentWS : TEXCOORD3; };
            Varyings Vert(Attributes i)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(i.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                VertexNormalInputs n = GetVertexNormalInputs(i.normalOS, i.tangentOS);
                o.normalWS = n.normalWS;
                o.tangentWS = float4(n.tangentWS, i.tangentOS.w);
                o.uv = i.uv;
                return o;
            }
            float Hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            half4 Frag(Varyings i) : SV_Target
            {
                float3 n = normalize(i.normalWS);
                float3 t = normalize(i.tangentWS.xyz);
                float3 b = cross(n, t) * i.tangentWS.w;
                float3 v = GetWorldSpaceNormalizeViewDir(i.positionWS);
                float3 l = normalize(_SunDirection.xyz);
                float3 nts = UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, i.uv), _NormalStrength);
                float3 nm = normalize(nts.x * t + nts.y * b + nts.z * n);
                float ndl = dot(n, l);
                float day = smoothstep(-0.08, 0.22, ndl);
                float lit = saturate(dot(nm, l)) * day;
                half3 albedo = SAMPLE_TEXTURE2D(_ColorMap, sampler_ColorMap, i.uv).rgb;
                half gloss = SAMPLE_TEXTURE2D(_GlossMap, sampler_GlossMap, i.uv).r * _Gloss;
                float2 cuv = i.uv + float2(_Time.y * _CloudSpeed, 0);
                float3 lt = float3(dot(l, t), dot(l, b), 0);
                float shadow = SAMPLE_TEXTURE2D(_CloudMap, sampler_CloudMap, cuv + lt.xy * 0.004).r * _CloudAmount;
                float cloud = saturate(SAMPLE_TEXTURE2D(_CloudMap, sampler_CloudMap, cuv).r * _CloudAmount * 1.3);
                float3 h = normalize(l + v);
                float highlight = pow(saturate(dot(nm, h)), 60) * gloss * day;
                float3 sun = _SunColor.rgb * lerp(half3(1, 0.42, 0.18), half3(1, 1, 1), smoothstep(0.0, 0.35, ndl));
                float3 color = albedo * lit * sun * (1 - shadow * 0.7) + highlight * sun * 0.8;
                color = lerp(color, _CloudColor.rgb * sun * saturate(ndl * 1.1 + 0.05) * day, cloud);
                float fresnel = pow(1 - saturate(dot(n, v)), _AtmospherePower);
                color += _Atmosphere.rgb * fresnel * saturate(ndl * 1.4 + 0.25);
                color = lerp(color, _Atmosphere.rgb * 0.35 * saturate(ndl + 0.2), 0.10);
                if (_Lightning > 0)
                {
                    float2 cell = floor(i.uv * float2(26, 13));
                    float tick = floor(_Time.y * 9 + Hash(cell) * 50);
                    float flash = step(0.988, Hash(cell + tick)) * Hash(cell * 1.7 + tick);
                    float2 f = frac(i.uv * float2(26, 13)) - 0.5;
                    color += half3(0.7, 0.8, 1.0) * flash * exp(-dot(f, f) * 22) * _Lightning * (1 - day * 0.8);
                }
                return half4(clamp(color, 0, 12), 1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
    }
}
