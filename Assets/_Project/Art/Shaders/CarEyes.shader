// 029: đôi mắt hoạt hình trên kính chắn gió, ghép từ các lớp 2D trong một lần vẽ:
// lòng trắng, hai tròng, mí dưới, mí trên (mở / nheo / nhắm). Toạ độ tính bằng pixel của khung 512×256,
// gốc trên trái (phiếu 029-d).
Shader "SqueakyLane/Car Eyes"
{
    Properties
    {
        [NoScaleOffset] _White ("Long trang", 2D) = "white" {}
        [NoScaleOffset] _Mask ("Vung trong gioang", 2D) = "black" {}
        [NoScaleOffset] _Iris ("Trong", 2D) = "black" {}
        [NoScaleOffset] _LidOpen ("Mi mo", 2D) = "black" {}
        [NoScaleOffset] _LidSquint ("Mi nheo", 2D) = "black" {}
        [NoScaleOffset] _LidLower ("Mi duoi", 2D) = "black" {}
        [NoScaleOffset] _LidClosed ("Mi nham", 2D) = "black" {}
        _Paint ("Mau son", Color) = (1,1,1,1)
        _Look ("Liec (px)", Vector) = (0,0,0,0)
        _Lid ("Mi: tren dy, loai, duoi dy", Vector) = (0,0,20,0)
        _Fade ("Do hien", Range(0,1)) = 1
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+20" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        Offset -1, -1

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _White, _Mask, _Iris, _LidOpen, _LidSquint, _LidLower, _LidClosed;
            fixed4 _Paint;
            float4 _Look, _Lid;
            float _Fade;

            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            v2f vert(appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                return o;
            }

            // Mắt trên màn nhỏ hơn hình gốc nhiều lần: dùng mipmap để không răng cưa, kéo nét lên một chút.
            #define Sharpen -0.5

            // Một tròng 192×224 đặt tâm (96,112) vào `center` trên khung chung.
            fixed4 Iris(float2 p, float2 center)
            {
                float2 local = p - (center + _Look.xy - float2(96, 112));
                float2 uv = float2(local.x / 192.0, 1 - local.y / 224.0);
                float inside = step(0, uv.x) * step(uv.x, 1) * step(0, uv.y) * step(uv.y, 1);
                fixed4 c = tex2Dbias(_Iris, float4(uv, 0, Sharpen));
                c.a *= inside;
                return c;
            }

            // Mí trượt dọc: lấy mẫu tại y - dy, kẹp trong khung nên mép đặc lấp kín.
            float2 Slid(float2 uv, float y, float dy)
            {
                return float2(uv.x, 1 - clamp(y - dy, 0.5, 255.5) / 256.0);
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 p = float2(i.uv.x * 512.0, (1 - i.uv.y) * 256.0);
                fixed4 white = tex2D(_White, i.uv);
                float inside = tex2D(_Mask, i.uv).a;
                fixed3 color = white.rgb;

                fixed4 left = Iris(p, float2(179, 150));
                color = lerp(color, left.rgb, left.a * inside);
                fixed4 right = Iris(p, float2(333, 150));
                color = lerp(color, right.rgb, right.a * inside);

                fixed4 lower = tex2Dbias(_LidLower, float4(Slid(i.uv, p.y, _Lid.z), 0, Sharpen));
                float lowerShown = step(p.y - _Lid.z, 255.5);
                color = lerp(color, lower.rgb * _Paint.rgb, lower.a * inside * lowerShown);

                float4 at = float4(Slid(i.uv, p.y, _Lid.x), 0, Sharpen);
                fixed4 upper = _Lid.y > 1.5 ? tex2Dbias(_LidClosed, at) : _Lid.y > 0.5 ? tex2Dbias(_LidSquint, at) : tex2Dbias(_LidOpen, at);
                color = lerp(color, upper.rgb * _Paint.rgb, upper.a * inside);

                return fixed4(color, white.a * _Fade);
            }
            ENDCG
        }
    }
}
