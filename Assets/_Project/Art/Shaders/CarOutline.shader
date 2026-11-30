// 030: viền ngoài đường bao của xe. Phồng lưới đã làm mượt pháp tuyến theo pixel màn hình, bỏ chỗ trùng thân của
// chính xe đó (stencil). Đẩy nhẹ về phía camera để mặt bãi không nuốt viền ở mép dưới.
Shader "SqueakyLane/Car Outline"
{
    Properties
    {
        _Color ("Màu viền", Color) = (0.17, 0.13, 0.25, 1)
        _Width ("Độ rộng (pixel trên 1080 dòng)", Range(0, 10)) = 2.4
        _Bias ("Đẩy về camera (đơn vị)", Range(0, 0.5)) = 0.14
        _Ref ("Stencil của xe", Float) = 8
    }
    SubShader
    {
        Tags { "Queue" = "Geometry+3" "RenderType" = "Opaque" }
        Pass
        {
            ZWrite On
            ZTest LEqual
            Cull Off
            Stencil
            {
                Ref [_Ref]
                ReadMask 248
                Comp NotEqual
            }

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            half4 _Color;
            float _Width;
            float _Bias;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            float4 vert(appdata v) : SV_POSITION
            {
                float3 viewPos = UnityObjectToViewPos(v.vertex.xyz);
                viewPos.z += _Bias;
                float4 clipPos = mul(UNITY_MATRIX_P, float4(viewPos, 1));
                float3 normalVS = mul((float3x3)UNITY_MATRIX_V, UnityObjectToWorldNormal(v.normal));
                float4 clipNormal = mul(UNITY_MATRIX_P, float4(normalVS, 0));
                float2 direction = (clipNormal.xy * clipPos.w - clipPos.xy * clipNormal.w) * _ScreenParams.xy;
                direction *= rsqrt(max(dot(direction, direction), 0.0001));
                float width = _Width * _ScreenParams.y / 1080.0;
                clipPos.xy += direction * (2.0 * width * clipPos.w / _ScreenParams.xy);
                return clipPos;
            }

            half4 frag() : SV_Target
            {
                return _Color;
            }
            ENDCG
        }
    }
}
