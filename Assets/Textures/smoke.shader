Shader "Custom/URP_Smoke"
{
    Properties
    {
        _MainColor("Main Color", Color) = (0.8, 0.8, 0.8, 1)
        _NoiseScale("Noise Scale", Float) = 3.0
        _Speed("Flow Speed", Float) = 0.5
        _Density("Smoke Density", Range(0, 1)) = 0.5
        _Transparency("Transparency", Range(0, 1)) = 0.5
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        LOD 200
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
{
    Name "SmokePass"
            Tags { "LightMode" = "UniversalForward" }

    HLSLPROGRAM
            #pragma vertex vert
#pragma fragment frag
# include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

struct Attributes
{
    float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

struct Varyings
{
    float4 positionHCS : SV_POSITION;
                float3 worldPos : TEXCOORD0;
                float2 uv : TEXCOORD1;
            };

CBUFFER_START(UnityPerMaterial)
                float4 _MainColor;
float _NoiseScale;
float _Speed;
float _Density;
float _Transparency;
CBUFFER_END

            // Simple 3D noise function
            float hash(float3 p)
{
    p = frac(p * 0.3183099 + 0.1);
    p *= 17.0;
    return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
}

float noise3D(float3 p)
{
    float3 i = floor(p);
    float3 f = frac(p);
    f = f * f * (3.0 - 2.0 * f);

    float n000 = hash(i + float3(0, 0, 0));
    float n100 = hash(i + float3(1, 0, 0));
    float n010 = hash(i + float3(0, 1, 0));
    float n110 = hash(i + float3(1, 1, 0));
    float n001 = hash(i + float3(0, 0, 1));
    float n101 = hash(i + float3(1, 0, 1));
    float n011 = hash(i + float3(0, 1, 1));
    float n111 = hash(i + float3(1, 1, 1));

    return lerp(
        lerp(lerp(n000, n100, f.x), lerp(n010, n110, f.x), f.y),
        lerp(lerp(n001, n101, f.x), lerp(n011, n111, f.x), f.y),
        f.z
    );
}

Varyings vert(Attributes IN)
{
    Varyings OUT;
    OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
    OUT.worldPos = TransformObjectToWorld(IN.positionOS.xyz);
    OUT.uv = IN.uv;
    return OUT;
}

half4 frag(Varyings IN) : SV_Target
            {
                float time = _Time.y * _Speed;

// move noise upwards over time
float3 pos = IN.worldPos * _NoiseScale + float3(0, time, 0);

float n = noise3D(pos) * 2 - 1;
float intensity = saturate(1 - abs(n) * _Density);

half4 color = _MainColor;
color.a = intensity* (1 - _Transparency);

                return color;
            }
            ENDHLSL
        }
    }

    FallBack "Transparent/Diffuse"
}
