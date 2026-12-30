Shader "SpacePatrol/Character"
{
    Properties
    {
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
        [MainColor] _BaseColor("Base Color", Color) = (1,1,1,1)
        [Normal] _BumpMap("Normal Map", 2D) = "bump" {}
        _BumpScale("Normal Strength", Range(0,2)) = 1
        _SpecMap("Specular Map", 2D) = "black" {}
        _SmoothnessBase("Smoothness Base", Range(0,1)) = 0.3
        _SmoothnessScale("Smoothness From Map", Range(0,3)) = 1.4
        _Subsurface("Subsurface", Range(0,1)) = 0.35
        _SubsurfaceColor("Subsurface Color", Color) = (1,0.32,0.18,1)
        _RimPower("Rim Power", Range(1,8)) = 3
        _RimStrength("Rim Strength", Range(0,4)) = 1.2
        _IsHead("Is Head", Float) = 0
        _MarkMap("Mark Map", 2D) = "black" {}
        _MarkGloss("Mark Gloss", Range(-1,1)) = 0
        _Pupil("Pupil Mode", Float) = 0
        _TeethRect("Teeth UV (min, max)", Vector) = (0,0,0,0)
        _TongueRect("Tongue UV (min, max)", Vector) = (0,0,0,0)
        _TeethMode("Teeth Mode", Float) = 0
        _TongueMode("Tongue Mode", Float) = 0
        [NoScaleOffset] _NailMap("Nail Map", 2D) = "black" {}
        _NailMode("Nail Mode", Float) = 0
        [HDR] _EyeGlow("Eye Glow", Color) = (0,0,0,0)
        _Cutoff("Alpha Cutoff", Range(0,1)) = 0.35
        [Enum(UnityEngine.Rendering.CullMode)] _Cull("Cull", Float) = 2
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            Cull [_Cull]
            AlphaToMask On
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma shader_feature_local_fragment _ALPHATEST_ON
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_ATLAS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
            TEXTURE2D(_SpecMap); SAMPLER(sampler_SpecMap);
            TEXTURE2D(_MarkMap); SAMPLER(sampler_MarkMap);
            TEXTURE2D(_NailMap); SAMPLER(sampler_NailMap);
            CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST; half4 _BaseColor; half4 _SubsurfaceColor; half4 _EyeGlow; float4 _TeethRect, _TongueRect; half _TeethMode, _TongueMode, _NailMode;
            half _BumpScale, _SmoothnessBase, _SmoothnessScale, _Subsurface, _RimPower, _RimStrength, _IsHead, _MarkGloss, _Pupil, _Cutoff, _Cull;
            CBUFFER_END
            float _ScanHeight;
            half4 _ScanColor;

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float4 tangentOS : TANGENT; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float3 positionWS : TEXCOORD1; float3 normalWS : TEXCOORD2; float4 tangentWS : TEXCOORD3; half fog : TEXCOORD4; };

            Varyings Vert(Attributes i)
            {
                Varyings o;
                VertexPositionInputs p = GetVertexPositionInputs(i.positionOS.xyz);
                VertexNormalInputs n = GetVertexNormalInputs(i.normalOS, i.tangentOS);
                o.positionCS = p.positionCS;
                o.positionWS = p.positionWS;
                o.normalWS = n.normalWS;
                o.tangentWS = float4(n.tangentWS, i.tangentOS.w * GetOddNegativeScale());
                o.uv = TRANSFORM_TEX(i.uv, _BaseMap);
                o.fog = ComputeFogFactor(p.positionCS.z);
                return o;
            }

            half3 Extra(Light light, half3 n, half3 v, half3 albedo, half rim)
            {
                half ndl = dot(n, light.direction);
                half atten = light.distanceAttenuation * light.shadowAttenuation;
                half wrap = saturate((ndl + 0.45) / 1.45) - saturate(ndl);
                half back = saturate(dot(v, -light.direction) * 0.5 + 0.5);
                half3 sss = _SubsurfaceColor.rgb * albedo * wrap * _Subsurface;
                half3 edge = rim * saturate(ndl + 0.35) * back * _RimStrength;
                return (sss + edge) * light.color * atten;
            }

            half4 Frag(Varyings i, bool front : SV_IsFrontFace) : SV_Target
            {
                half4 tex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv) * _BaseColor;
                half spec = SAMPLE_TEXTURE2D(_SpecMap, sampler_SpecMap, i.uv).r;
                half3 normalTS = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, i.uv), _BumpScale);
                half alpha = 1;
                #if defined(_ALPHATEST_ON)
                alpha = saturate((tex.a - _Cutoff) / max(fwidth(tex.a), 0.0001) + 0.5);
                clip(alpha - 0.02);
                #endif
                half smoothness = saturate(_SmoothnessBase + spec * _SmoothnessScale);
                half3 emission = 0;
                half skin = 1;
                half metal = 0;
                if (_NailMode > 0.5)
                {
                    half nail = SAMPLE_TEXTURE2D(_NailMap, sampler_NailMap, i.uv).r;
                    half tone = dot(tex.rgb, half3(0.3, 0.6, 0.1));
                    half3 blue = tone * half3(0.36, 0.46, 1.25);
                    tex.rgb = lerp(tex.rgb, _NailMode < 1.5 ? blue : half3(0.78, 0.82, 0.86), nail);
                    smoothness = lerp(smoothness, _NailMode < 1.5 ? 0.6 : 0.93, nail);
                    metal = _NailMode < 1.5 ? 0 : nail;
                }
                if (_IsHead > 0.5)
                {
                    float2 d = (i.uv - float2(0.2637, 0.0674)) / 0.0171;
                    float r = length(d);
                    if (r < 6)
                    {
                        skin = 0;
                        smoothness = 0.72;
                        normalTS = half3(0, 0, 1);
                        if (_Pupil > 0.5 && r < 1.05)
                        {
                            float2 dir = d / max(r, 0.001);
                            half3 iris = SAMPLE_TEXTURE2D_LOD(_BaseMap, sampler_BaseMap, float2(0.2637, 0.0674) + dir * max(r, 0.66) * 0.0171, 0).rgb;
                            if (_Pupil < 1.5)
                            {
                                iris = lerp(iris, iris.g * half3(1.9, 1.7, 0.25), 0.85);
                                float w = 0.17 * sqrt(saturate(1 - d.y * d.y / 0.85));
                                iris *= smoothstep(w - 0.05, w + 0.06, abs(d.x));
                                emission = iris * 0.35;
                            }
                            else iris *= smoothstep(0.80, 0.90, r);
                            tex.rgb = lerp(iris, tex.rgb, smoothstep(0.95, 1.05, r));
                        }
                        emission += _EyeGlow.rgb * (smoothstep(1.08, 0.9, r) * smoothstep(0.12, 0.34, r) + 0.16 * exp(-r * 0.7));
                    }
                    else if (_TeethMode > 0.5 && all(i.uv > _TeethRect.xy) && all(i.uv < _TeethRect.zw) && abs(i.uv.x - 0.0685) > 0.0285)
                    {
                        half white = smoothstep(0.22, 0.42, tex.g) * smoothstep(0.55, 0.85, tex.g / max(tex.r, 0.01));
                        half grime = saturate(0.55 + 0.9 * sin(i.uv.x * 900) * sin(i.uv.y * 1300 + i.uv.x * 500));
                        half3 stained = tex.rgb * lerp(half3(0.75, 0.55, 0.28), half3(0.2, 0.13, 0.08), grime);
                        half3 glassy = tex.g * half3(0.28, 0.62, 1.05);
                        tex.rgb = lerp(tex.rgb, _TeethMode < 1.5 ? stained : glassy, white);
                        emission += _TeethMode < 1.5 ? 0 : white * half3(0.02, 0.10, 0.20);
                        smoothness = lerp(smoothness, _TeethMode < 1.5 ? 0.5 : 0.95, white);
                        skin = 0;
                    }
                    else if (_TongueMode > 0.5 && all(i.uv > _TongueRect.xy) && all(i.uv < _TongueRect.zw))
                    {
                        tex.rgb = dot(tex.rgb, half3(0.5, 0.4, 0.1)) * half3(0.75, 0.38, 1.45);
                        skin = 0;
                    }
                    else
                    {
                        half4 mark = SAMPLE_TEXTURE2D(_MarkMap, sampler_MarkMap, i.uv);
                        tex.rgb = lerp(tex.rgb, mark.rgb, mark.a);
                        smoothness = saturate(smoothness + _MarkGloss * mark.a);
                    }
                }
                half3 nrm = i.normalWS * (front ? 1 : -1);
                float3 bitangent = i.tangentWS.w * cross(nrm, i.tangentWS.xyz);
                InputData inputData = (InputData)0;
                inputData.positionWS = i.positionWS;
                inputData.positionCS = i.positionCS;
                inputData.tangentToWorld = half3x3(i.tangentWS.xyz, bitangent, nrm);
                inputData.normalWS = NormalizeNormalPerPixel(TransformTangentToWorld(normalTS, inputData.tangentToWorld));
                inputData.viewDirectionWS = GetWorldSpaceNormalizeViewDir(i.positionWS);
                inputData.shadowCoord = TransformWorldToShadowCoord(i.positionWS);
                inputData.bakedGI = SampleSH(inputData.normalWS);
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
                inputData.shadowMask = half4(1, 1, 1, 1);
                float scan = exp(-abs(i.positionWS.y - _ScanHeight) * 90) + 0.25 * exp(-abs(i.positionWS.y - _ScanHeight) * 14);
                emission += _ScanColor.rgb * scan * _ScanColor.a;
                SurfaceData s = (SurfaceData)0;
                s.albedo = tex.rgb;
                s.metallic = metal;
                s.smoothness = smoothness;
                s.normalTS = normalTS;
                s.occlusion = 1;
                #if defined(_ALPHATEST_ON)
                s.occlusion = 0.2;
                s.smoothness = 0.02;
                skin = 0.35;
                #endif
                s.emission = emission;
                s.alpha = 1;
                half4 color = UniversalFragmentPBR(inputData, s);
                half rim = pow(1 - saturate(dot(inputData.normalWS, inputData.viewDirectionWS)), _RimPower) * skin;
                half3 extra = Extra(GetMainLight(inputData.shadowCoord), inputData.normalWS, inputData.viewDirectionWS, tex.rgb, rim);
                #if defined(_ADDITIONAL_LIGHTS)
                uint count = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Light light = GetAdditionalLight(lightIndex, i.positionWS, half4(1, 1, 1, 1));
                    extra += Extra(light, inputData.normalWS, inputData.viewDirectionWS, tex.rgb, rim);
                LIGHT_LOOP_END
                #endif
                color.rgb += extra;
                color.rgb = MixFog(color.rgb, i.fog);
                return half4(clamp(color.rgb, 0, 12), alpha);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
