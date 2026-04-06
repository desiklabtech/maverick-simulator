Shader "Custom/LiquidInContainer"
{
    Properties
    {
        _Color("Water Color", Color) = (0.1, 0.5, 0.8, 0.7)
        _Fill("Fill Level (0-1)", Range(0,1)) = 0.5
        _BottomY("Bottom Y", Float) = 0
        _TopY("Top Y", Float) = 1
        _Smooth("Edge Smoothness", Range(0,0.2)) = 0.05
        _FoamColor("Foam Color", Color) = (1,1,1,0.5)
        _FoamThickness("Foam Thickness", Range(0,0.1)) = 0.02
        _ShineIntensity("Shine Intensity", Range(0,1)) = 0.5
        _WaveSpeed("Wave Speed", Range(0,5)) = 1.0
        _WaveScale("Wave Scale", Range(0,2)) = 0.1
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Back
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f {
                float4 pos : SV_POSITION;
                float3 worldPos : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
            };

            float4 _Color;
            float _Fill;
            float _BottomY;
            float _TopY;
            float _Smooth;
            float4 _FoamColor;
            float _FoamThickness;
            float _ShineIntensity;
            float _WaveSpeed;
            float _WaveScale;

            float _TimeValue;

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.worldNormal = normalize(mul((float3x3)unity_ObjectToWorld, v.normal));
                _TimeValue = _Time.y;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float range = max(0.001, _TopY - _BottomY);
                float normY = (i.worldPos.y - _BottomY) / range;

                // tambahkan ripple kecil pada permukaan
                float wave = sin(i.worldPos.x * 5.0 * _WaveScale + _TimeValue * _WaveSpeed) *
                             cos(i.worldPos.z * 5.0 * _WaveScale + _TimeValue * _WaveSpeed) * 0.01;

                float surfaceLevel = _Fill + wave;
                float diff = surfaceLevel - normY;

                // base transparency fade
                float alpha = smoothstep(0.0, -_Smooth, diff);
                if (alpha <= 0.01) discard;

                // warna utama air
                float3 color = _Color.rgb;

                // foam edge (tepi permukaan)
                float foamMask = smoothstep(_FoamThickness, 0.0, abs(diff));
                color = lerp(color, _FoamColor.rgb, foamMask * _FoamColor.a);

                // highlight sederhana
                float3 viewDir = normalize(_WorldSpaceCameraPos - i.worldPos);
                float3 lightDir = normalize(_WorldSpaceLightPos0.xyz);
                float NdotL = saturate(dot(i.worldNormal, lightDir));
                float spec = pow(NdotL, 50) * _ShineIntensity;

                return float4(color + spec, alpha * _Color.a);
            }
            ENDCG
        }
    }

    FallBack "Transparent"
}
