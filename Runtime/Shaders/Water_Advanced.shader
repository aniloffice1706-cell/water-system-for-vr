Shader "Custom/Water/Realistic Water Advanced"
{
    Properties
    {
        // Basic Properties (same as standard water)
        [Header(Water Colors)]
        _ShallowColor("Shallow Water Color", Color) = (0.0, 0.7, 0.8, 0.8)
        _DeepColor("Deep Water Color", Color) = (0.0, 0.2, 0.5, 1.0)
        _FogColor("Fog Color", Color) = (0.1, 0.4, 0.6, 1.0)
        _SurfaceColor("Surface Color", Color) = (0.5, 0.8, 1.0, 0.6)
        
        [Header(Surface Properties)]
        _NormalMap("Normal Map", 2D) = "bump" {}
        _NormalScale("Normal Scale", Float) = 1.0
        _Smoothness("Smoothness", Range(0.0, 1.0)) = 0.8
        _Metallic("Metallic", Range(0.0, 1.0)) = 0.3
        
        [Header(Wave Animation)]
        _WaveAmplitude("Wave Amplitude", Float) = 0.3
        _WaveFrequency("Wave Frequency", Float) = 1.0
        _WaveSpeed("Wave Speed", Float) = 1.0
        _WaveDirection("Wave Direction", Vector) = (1.0, 0.0, 0.0, 0.0)
        _Wavelength("Wavelength", Float) = 2.0
        _WavelengthVariation("Wavelength Variation", Float) = 0.5
        
        [Header(Secondary Wave)]
        _WaveAmplitude2("Secondary Wave Amplitude", Float) = 0.15
        _WaveFrequency2("Secondary Wave Frequency", Float) = 2.5
        _WaveSpeed2("Secondary Wave Speed", Float) = 0.5
        _WaveDirection2("Secondary Wave Direction", Vector) = (0.0, 0.0, 1.0, 0.0)
        _Wavelength2("Secondary Wavelength", Float) = 1.0

        [Header(Fresnel and Reflection)]
        _FresnelPower("Fresnel Power", Float) = 5.0
        _FresnelStrength("Fresnel Strength", Range(0.0, 1.0)) = 0.5
        _ReflectionIntensity("Reflection Intensity", Range(0.0, 1.0)) = 0.3
        
        [Header(Fog and Depth)]
        [ToggleUI] _FogEnabled("Enable Fog", Float) = 0.0
        _DepthDistance("Depth Fade Distance", Float) = 5.0
        _FogDensity("Fog Density", Float) = 0.3
        _FogFalloff("Fog Falloff", Float) = 1.0
        _UnderWaterFogDensity("Underwater Fog Density", Float) = 0.5
        
        [Header(Foam)]
        _FoamIntensity("Foam Intensity", Range(0.0, 1.0)) = 0.3
        _FoamDistance("Foam Distance", Float) = 0.5
        _FoamTiling("Foam Tiling", Float) = 2.0
        
        [Header(Specular)]
        [ToggleUI] _SpecularEnabled("Enable Specular Highlight", Float) = 0.0
        _SpecularColor("Specular Color", Color) = (1.0, 1.0, 1.0, 1.0)
        _SpecularIntensity("Specular Intensity", Float) = 1.0
        _SpecularRange("Specular Range", Float) = 32.0
        
        [Header(Caustics)]
        _CausticIntensity("Caustic Intensity", Range(0.0, 1.0)) = 0.3
        _CausticScale("Caustic Scale", Float) = 2.0
        _CausticSpeed("Caustic Speed", Float) = 1.0
        
        [Header(Textures)]
        _MainTex("Main Texture", 2D) = "white" {}
        _FoamTex("Foam Texture", 2D) = "white" {}
    }
    
    SubShader
    {
        Tags 
        { 
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
        }
        
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite On
            Cull Back
            
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
            
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/SpaceTransforms.hlsl"
            
            CBUFFER_START(UnityPerMaterial)
                half4 _ShallowColor;
                half4 _DeepColor;
                half4 _FogColor;
                half4 _SurfaceColor;
                half4 _SpecularColor;
                half _NormalScale;
                half _Smoothness;
                half _Metallic;
                half _WaveAmplitude;
                half _WaveFrequency;
                half _WaveSpeed;
                half4 _WaveDirection;
                half _Wavelength;
                half _WavelengthVariation;
                half _WaveAmplitude2;
                half _WaveFrequency2;
                half _WaveSpeed2;
                half4 _WaveDirection2;
                half _Wavelength2;
                half _FresnelPower;
                half _FresnelStrength;
                half _ReflectionIntensity;
                half _FogEnabled;
                half _DepthDistance;
                half _FogDensity;
                half _FogFalloff;
                half _UnderWaterFogDensity;
                half _FoamIntensity;
                half _FoamDistance;
                half _FoamTiling;
                half _SpecularIntensity;
                half _SpecularRange;
                half _SpecularEnabled;
                half _CausticIntensity;
                half _CausticScale;
                half _CausticSpeed;
            CBUFFER_END
            
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            TEXTURE2D(_NormalMap);
            SAMPLER(sampler_NormalMap);
            TEXTURE2D(_FoamTex);
            SAMPLER(sampler_FoamTex);
            
            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 tangentOS : TANGENT;
                float2 uv : TEXCOORD0;
            };
            
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 tangentWS : TEXCOORD2;
                float3 bitangentWS : TEXCOORD3;
                float2 uv : TEXCOORD4;
                float4 screenPos : TEXCOORD5;
                half3 viewDirWS : TEXCOORD6;
            };
            
            #ifndef WATER_PI
            #define WATER_PI 3.14159265359
            #endif

            // Gerstner Wave function.
            // dir       : horizontal (XZ) propagation direction
            // steepness : wave steepness (drives crest sharpness / height), maps from _WaveAmplitude
            // wavelength: spatial period of the wave (distance crest-to-crest in world units)
            // speed     : animation speed multiplier
            float3 GerstnerWave(float2 dir, float steepness, float wavelength, float speed,
                                float3 pos, inout float3 tangent, inout float3 binormal)
            {
                dir = normalize(dir);
                float k = 2.0 * WATER_PI / max(wavelength, 0.0001);  // wavenumber from wavelength
                float c = sqrt(9.8 / k);                              // deep-water phase speed
                float phase = k * (dot(dir, pos.xz) - c * speed * _Time.y);
                float amplitude = steepness / k;                      // physical amplitude
                float phasecos = cos(phase);
                float phasesin = sin(phase);

                tangent += float3(
                    -dir.x * dir.x * (steepness * phasesin),
                    dir.x * (steepness * phasecos),
                    -dir.x * dir.y * (steepness * phasesin)
                );

                binormal += float3(
                    -dir.x * dir.y * (steepness * phasesin),
                    dir.y * (steepness * phasecos),
                    -dir.y * dir.y * (steepness * phasesin)
                );

                return float3(
                    dir.x * (amplitude * phasecos),
                    amplitude * phasesin,
                    dir.y * (amplitude * phasecos)
                );
            }
            
            // Caustics pattern generation
            float GenerateCaustics(float2 uv, float time)
            {
                float caustic = 0.0;
                
                // Multiple overlapping sine waves for caustic pattern
                caustic += sin((uv.x + time * 0.3) * _CausticScale) * 0.5;
                caustic += sin((uv.y + time * 0.4) * _CausticScale * 0.7) * 0.3;
                caustic += sin((uv.x + uv.y + time * 0.25) * _CausticScale * 1.2) * 0.2;
                
                caustic = abs(caustic);
                caustic = smoothstep(0.5, 1.0, caustic);
                
                return caustic;
            }
            
            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                
                float3 posWS = TransformObjectToWorld(input.positionOS.xyz);
                
                // Horizontal propagation directions for each wave train
                float2 waveDir1 = float2(_WaveDirection.x, _WaveDirection.z);
                float2 waveDir2 = float2(_WaveDirection2.x, _WaveDirection2.z);

                // Decorrelate the secondary train so crests don't perfectly align with the primary
                float wavelength2 = _Wavelength2 * (1.0 + _WavelengthVariation);

                float3 tangent = float3(1, 0, 0);
                float3 binormal = float3(0, 0, 1);

                float3 waveDisplacement  = GerstnerWave(waveDir1, _WaveAmplitude,  _Wavelength,  _WaveSpeed,  posWS, tangent, binormal);
                waveDisplacement        += GerstnerWave(waveDir2, _WaveAmplitude2, wavelength2,  _WaveSpeed2, posWS, tangent, binormal);
                
                posWS += waveDisplacement;
                
                output.positionCS = TransformWorldToHClip(posWS);
                output.positionWS = posWS;
                output.uv = input.uv;
                output.screenPos = ComputeScreenPos(output.positionCS);
                
                float3 normalWS = normalize(cross(binormal, tangent));
                output.normalWS = normalWS;
                output.tangentWS = TransformObjectToWorldDir(input.tangentOS.xyz);
                output.bitangentWS = cross(normalWS, output.tangentWS) * input.tangentOS.w;
                output.viewDirWS = GetWorldSpaceNormalizeViewDir(posWS);
                
                return output;
            }
            
            half4 frag(Varyings input) : SV_Target
            {
                // Normalize vectors
                half3 viewDir = normalize(input.viewDirWS);
                half3 normalWS = normalize(input.normalWS);
                Light mainLight = GetMainLight();
                half3 lightDir = normalize(mainLight.direction);
                
                // Normal mapping
                float3 normalMap = UnpackNormal(SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, input.uv * 2.0));
                normalMap.xy *= _NormalScale;
                
                // Blend normal with wave normal
                float3x3 TBN = float3x3(input.tangentWS, input.bitangentWS, normalWS);
                normalWS = normalize(mul(normalMap, TBN));
                
                // Fresnel effect
                half fresnelDot = saturate(dot(normalWS, viewDir));
                half fresnel = pow(1.0 - fresnelDot, _FresnelPower);
                fresnel = lerp(0.0, 1.0, saturate(fresnel * _FresnelStrength));
                
                // Main color based on depth
                half depthFade = exp(-abs(input.positionWS.y) * _FogDensity);
                half4 waterColor = lerp(_DeepColor, _ShallowColor, depthFade);
                
                // Foam based on wave height
                float foam = max(0, sin(input.positionWS.x * _FoamTiling + _Time.y * _WaveSpeed) * 0.5 + 0.5);
                foam *= max(0, sin(input.positionWS.z * _FoamTiling * 0.7 + _Time.y * _WaveSpeed * 0.8) * 0.5 + 0.5);
                foam = step(_FoamDistance, foam) * _FoamIntensity;
                
                // Caustics effect
                float caustic = GenerateCaustics(input.positionWS.xz, _Time.y * _CausticSpeed);
                caustic *= _CausticIntensity * (1.0 - depthFade);
                
                // Specular
                half3 halfDir = normalize(lightDir + viewDir);
                half specDot = saturate(dot(normalWS, halfDir));
                // Specular highlight (the bright "white circle") — optional, off by default
                half specular = pow(specDot, _SpecularRange) * _SpecularIntensity * _SpecularEnabled;
                
                // Surface reflection
                half3 reflection = reflect(-viewDir, normalWS);
                half3 reflectionColor = _SpecularColor.rgb * specular;
                
                // Combine colors
                half4 finalColor = waterColor;
                finalColor.rgb = lerp(finalColor.rgb, _SurfaceColor.rgb, fresnel * _ReflectionIntensity);
                finalColor.rgb += reflectionColor * fresnel;
                finalColor.rgb += foam * half3(1.0, 1.0, 0.8);
                finalColor.rgb += caustic * half3(1.0, 1.0, 0.8);
                
                // Fog effect
                half fogAmount = saturate(depthFade * _UnderWaterFogDensity);
                half3 foggedColor = lerp(_FogColor.rgb, finalColor.rgb, fogAmount);
                finalColor.rgb = lerp(finalColor.rgb, foggedColor, _FogEnabled);
                
                // Alpha with fresnel
                finalColor.a = saturate(waterColor.a + fresnel * 0.3);
                
                return finalColor;
            }
            ENDHLSL
        }
        
        // Shadow pass
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            
            ZWrite On
            ZTest LEqual
            Cull Back
            
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/SurfaceInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            
            float3 _LightDirection;
            
            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };
            
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };
            
            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                float3 posWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                
                output.positionCS = TransformWorldToHClip(ApplyShadowBias(posWS, normalWS, _LightDirection));
                
                #if UNITY_REVERSED_Z
                    output.positionCS.z = min(output.positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #else
                    output.positionCS.z = max(output.positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                
                return output;
            }
            
            half4 frag(Varyings input) : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }
    }
    
    FallBack "Hidden/InternalErrorShader"
}
