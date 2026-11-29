// 029: bóng của vật 3D trong phố: vẽ lại lưới, ép xuống mặt đất theo hướng nắng (cùng hướng bóng xe).
// Stencil giữ cho chỗ nhiều vật chồng bóng không bị đậm lên; bóng ở xa nhạt dần.
Shader "SqueakyLane/Town Shadow"
{
    Properties
    {
        _Color ("Bóng", Color) = (0.25, 0.17, 0.36, 0.34)
        _Cast ("Đổ theo mỗi ô cao (x, z)", Vector) = (0.62, -0.5, 0, 0)
        _FadeNear ("Bắt đầu nhạt, ô tính từ đường", Float) = 1.7
        _FadeFar ("Nhạt hẳn, ô tính từ đường", Float) = 5.6
    }
    SubShader
    {
        Tags { "Queue" = "Transparent-60" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Stencil { Ref 8 ReadMask 8 WriteMask 8 Comp NotEqual Pass Replace }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Offset -2, -2
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; };
            struct v2f { float4 pos : SV_POSITION; float height : TEXCOORD0; float2 ground : TEXCOORD1; };

            fixed4 _Color;
            float4 _Cast, _Ring;
            float _FadeNear, _FadeFar, _GroundY;
            float _SqlShadowOff;

            v2f vert(appdata v)
            {
                v2f o;
                float3 p = v.vertex.xyz;
                o.height = p.y - _GroundY;
                float up = max(o.height, 0);
                p.x += _Cast.x * up;
                p.z += _Cast.y * up;
                p.y = _GroundY + 0.012;
                o.ground = p.xz;
                o.pos = UnityObjectToClipPos(float4(p, 1));
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // Mảng lát sát đất không đổ bóng.
                clip(i.height - 0.04);
                clip(0.5 - _SqlShadowOff);
                float2 away = max(abs(float2(i.ground.x, i.ground.y * _Ring.z)) - _Ring.xy, 0);
                fixed4 colour = _Color;
                colour.a *= 1 - 0.7 * smoothstep(_FadeNear, _FadeFar, length(away));
                return colour;
            }
            ENDCG
        }
    }
}
