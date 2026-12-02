// 036: vệt sáng quét qua thân xe vừa rửa sạch. Vẽ chồng lên đúng lưới xe, cộng sáng; _T chạy từ đuôi vệt sang đầu kia.
Shader "SqueakyLane/Car Shine"
{
    Properties
    {
        _Color ("Màu", Color) = (1, 1, 0.96, 1)
        _T ("Vị trí vệt", Float) = -2
        _Centre ("Tâm xe", Vector) = (0, 0, 0, 0)
        _Width ("Nửa bề rộng vệt", Range(0.05, 1)) = 0.34
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+20" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Blend SrcAlpha One
            ZWrite Off
            ZTest LEqual
            Offset -2, -2

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;
            float _T, _Width;
            float4 _Centre;

            struct v2f
            {
                float4 pos : SV_POSITION;
                float along : TEXCOORD0;
            };

            v2f vert(float4 vertex : POSITION)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(vertex);
                float3 offset = mul(unity_ObjectToWorld, vertex).xyz - _Centre.xyz;
                // Vệt nghiêng: đi theo phương ngang, ngả dần theo chiều cao và chiều sâu.
                o.along = offset.x + offset.y * 0.9 + offset.z * 0.5;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float wide = saturate(1 - abs(i.along - _T) / _Width);
                // Vạch mảnh đi sau vệt chính cho ánh bóng sắc hơn.
                float thin = saturate(1 - abs(i.along - _T + 0.55) / 0.12);
                return fixed4(_Color.rgb, saturate(wide * wide * 0.95 + thin * 0.55) * _Color.a);
            }
            ENDCG
        }
    }
}
