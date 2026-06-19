Shader "Custom/Water/Simple Water"
{
    Properties
    {
        [Header(Water Colors)]
        _ShallowColor("Shallow Water Color", Color) = (0.0, 0.7, 0.8, 0.8)
        _DeepColor("Deep Water Color", Color) = (0.0, 0.2, 0.5, 1.0)
        _FogColor("Fog Color", Color) = (0.1, 0.4, 0.6, 1.0)
        _Smoothness("Smoothness", Range(0, 1)) = 0.8
        
        [Header(Wave Animation)]
        _WaveAmplitude("Wave Amplitude", Float) = 0.3
        _WaveFrequency("Wave Frequency", Float) = 1.0
        _WaveSpeed("Wave Speed", Float) = 1.0
        _Wavelength("Wavelength", Float) = 2.0
        _WavelengthVariation("Wavelength Variation", Float) = 0.5
        _Wavelength2("Secondary Wavelength", Float) = 1.0

        [Header(Specular)]
        [ToggleUI] _SpecularEnabled("Enable Specular Highlight", Float) = 0.0

        [Header(Fog)]
        [ToggleUI] _FogEnabled("Enable Fog", Float) = 0.0
        _FogDensity("Fog Density", Float) = 0.3
        _UnderWaterFogDensity("Underwater Fog Density", Float) = 0.5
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
            
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            
            CBUFFER_START(UnityPerMaterial)
                float4 _ShallowColor;
                float4 _DeepColor;
                float4 _FogColor;
                float _Smoothness;
                float _WaveAmplitude;
                float _WaveFrequency;
                float _WaveSpeed;
                float _Wavelength;
                float _WavelengthVariation;
                float _Wavelength2;
                float _SpecularEnabled;
                float _FogEnabled;
                float _FogDensity;
                float _UnderWaterFogDensity;
            CBUFFER_END
            
            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };
            
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };
            
            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                
                float3 posWS = TransformObjectToWorld(input.positionOS.xyz);
                
                // Wave animation with wavelength control.
                // Spatial frequency is inversely proportional to wavelength (k ~ 1 / L).
                float waveFreq = _WaveFrequency / max(_Wavelength, 0.1);
                // Decorrelate the secondary wave so its crests don't align with the primary.
                float wavelength2 = _Wavelength2 * (1.0 + _WavelengthVariation);
                float waveFreq2 = _WaveFrequency / max(wavelength2, 0.1);
                float wave = sin(posWS.x * waveFreq + _Time.y * _WaveSpeed) * _WaveAmplitude;
                wave += sin(posWS.z * waveFreq2 * 0.7 + _Time.y * _WaveSpeed * 0.8) * _WaveAmplitude * 0.5;
                
                posWS.y += wave;
                
                output.positionCS = TransformWorldToHClip(posWS);
                output.positionWS = posWS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = input.uv;
                
                return output;
            }
            
            float4 frag(Varyings input) : SV_Target
            {
                float3 viewDir = normalize(GetWorldSpaceViewDir(input.positionWS));
                float3 normalWS = normalize(input.normalWS);
                
                // Fresnel effect
                float fresnel = pow(1.0 - abs(dot(normalWS, viewDir)), 5.0);
                
                // Depth based color
                float depthFade = exp(-abs(input.positionWS.y) * _FogDensity);
                float4 waterColor = lerp(_DeepColor, _ShallowColor, depthFade);
                
                // Specular highlight
                Light mainLight = GetMainLight();
                float3 halfDir = normalize(mainLight.direction + viewDir);
                float specular = pow(saturate(dot(normalWS, halfDir)), 32.0);
                
                // Combine
                float4 finalColor = waterColor;
                // Specular highlight (the bright "white circle") — optional, off by default
                finalColor.rgb += specular * 0.5 * _SpecularEnabled;
                // Fog effect (optional — controlled by _FogEnabled toggle)
                float3 foggedColor = lerp(_FogColor.rgb, finalColor.rgb, saturate(depthFade * _UnderWaterFogDensity));
                finalColor.rgb = lerp(finalColor.rgb, foggedColor, _FogEnabled);
                finalColor.a = waterColor.a + fresnel * 0.3;
                
                return finalColor;
            }
            ENDHLSL
        }
    }
    
    Fallback "Hidden/InternalErrorShader"
}
