Shader "Custom/PortalFog"
{
    Properties
    {
        _MainTex ("Source", 2D) = "white" {}
        _FogTint ("Fog color", Color) = (1,1,1,1)
    }
    SubShader
    {
        Pass
        {
            Cull Off
            ZWrite Off
            ZTest Always
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex, _CameraDepthNormalsTexture;
            float4 _MainTex_TexelSize, _FogTint, _ProjectionScale;
            float4x4 _ViewToScreenBox;
            float _Density, _Far;

            half4 frag(v2f_img input) : SV_Target
            {
                half4 color = tex2D(_MainTex, input.uv);
                float2 uv = input.uv;
                #if UNITY_UV_STARTS_AT_TOP
                if (_MainTex_TexelSize.y < 0) uv.y = 1 - uv.y;
                #endif
                float depth = DecodeFloatRG(tex2D(_CameraDepthNormalsTexture, uv).zw);
                if (depth >= 1 || depth <= 0) return color;

                float eyeZ = depth * _Far;
                float2 ndc = uv * 2 - 1;
                #if UNITY_UV_STARTS_AT_TOP
                ndc.y *= _ProjectionParams.x;
                #endif
                float2 viewXY = (ndc + _ProjectionScale.zw) * eyeZ / _ProjectionScale.xy;
                float3 box = mul(_ViewToScreenBox, float4(viewXY, -eyeZ, 1)).xyz;
                // A recursive portal already contains its destination's fog.
                if (all(abs(box) <= 0.501)) return color;
                float d = eyeZ * _Density;
                color.rgb = lerp(_FogTint.rgb, color.rgb, exp(-d * d));
                return color;
            }
            ENDCG
        }
    }
}
