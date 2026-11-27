// 028: bóng đổ đúng dáng vật, ép phẳng xuống mặt bãi theo một hướng nắng cố định (không cần đèn hay shadow map).
// Vẽ lại lưới của vật một lần nữa; stencil giữ cho chỗ nhiều mặt chồng nhau không bị đậm lên.
Shader "SqueakyLane/Planar Shadow"
{
    Properties
    {
        _Color ("Shadow", Color) = (0.07, 0.08, 0.2, 0.34)
        _Cast ("Cast per unit height (x, z)", Vector) = (0.5, -0.45, 0, 0)
        _MinHeight ("Skip parts lower than", Float) = 0.07
    }
    SubShader
    {
        Tags { "Queue" = "Transparent-60" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Stencil
            {
                Ref 4
                ReadMask 4
                WriteMask 4
                Comp NotEqual
                Pass Replace
            }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Offset -2, -2
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 vertex : SV_POSITION; float height : TEXCOORD0; };

            fixed4 _Color;
            float4 _Cast;
            float _MinHeight;
            // Cao độ mặt bãi trong thế giới; BoardView đặt khi dựng bãi.
            float _SqlShadowY;
            // Bảng dev tắt bóng để so sánh; mặc định 0 là bật.
            float _SqlShadowOff;

            v2f vert(appdata v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                v2f o;
                float3 world = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.height = world.y - _SqlShadowY;
                float up = max(o.height, 0);
                world.x += _Cast.x * up;
                world.z += _Cast.y * up;
                world.y = _SqlShadowY;
                o.vertex = mul(UNITY_MATRIX_VP, float4(world, 1));
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // Phần sát mặt đất (thảm màu, vạch) không đổ bóng lên chính nó để màu cổng vẫn đọc đúng.
                clip(i.height - _MinHeight);
                clip(.5 - _SqlShadowOff);
                return _Color;
            }
            ENDCG
        }
    }
}
