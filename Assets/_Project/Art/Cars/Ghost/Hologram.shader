// 036: bóng xe lúc xem trước Hoàn tác, vẽ như hình chiếu hologram của chính chiếc xe cũ: trong suốt, viền sáng, vạch quét chạy,
// nhấp nháy, thỉnh thoảng giật ngang và rơi hạt nhiễu. Không đọc ánh sáng cảnh, không đổ bóng, không ghi độ sâu (rẻ cho điện thoại).
// Màu và độ đậm lấy từ _Color (UndoGhosts đặt theo màu xe); các số còn lại chỉnh trên material M_UndoHologram.
Shader "SqueakyLane/Hologram"
{
    Properties
    {
        _Color ("Màu hologram (a = độ đậm)", Color) = (0.45, 0.95, 1, 0.55)
        _RimPower ("Viền sáng: mũ (lớn = viền mảnh)", Range(0.5, 6)) = 2
        _RimBoost ("Viền sáng: độ sáng", Range(0, 3)) = 1.3
        _ScanLines ("Vạch quét: số vạch trên chiều cao màn", Float) = 150
        _ScanSpeed ("Vạch quét: tốc độ trôi (vòng/giây)", Float) = 0.35
        _ScanDepth ("Vạch quét: độ sâu (0 = không vạch)", Range(0, 1)) = 0.4
        _FlickerSpeed ("Nhấp nháy: số lần đổi/giây", Float) = 14
        _FlickerAmount ("Nhấp nháy: biên độ", Range(0, 1)) = 0.22
        _GlitchStrength ("Giật ngang: độ lệch (theo bề rộng màn)", Float) = 0.018
        _GlitchRate ("Giật ngang: nhịp (lần xét/giây)", Float) = 5
        _GlitchChance ("Giật ngang: xác suất mỗi nhịp", Range(0, 1)) = 0.35
        _NoiseAmount ("Hạt nhiễu: mật độ", Range(0, 1)) = 0.18
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;
            half _RimPower, _RimBoost, _ScanLines, _ScanSpeed, _ScanDepth;
            half _FlickerSpeed, _FlickerAmount, _GlitchStrength, _GlitchRate, _GlitchChance, _NoiseAmount;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 normal : TEXCOORD0;
                float4 screen : TEXCOORD1;
            };

            float Hash(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.normal = UnityObjectToWorldNormal(v.normal);

                // Giật ngang: mỗi nhịp xét một lần, trúng xác suất thì cả hình lệch sang bên một đoạn ngắn; mỗi dải đỉnh lệch khác nhau chút.
                float tick = floor(_Time.y * _GlitchRate);
                float fire = step(Hash(float2(tick, 3.7)), _GlitchChance);
                float band = Hash(float2(floor(o.pos.y / max(o.pos.w, 0.0001) * 6.0), tick));
                float side = (Hash(float2(tick, 9.1)) - 0.5) * 2.0;
                o.pos.x += fire * side * (0.6 + band) * _GlitchStrength * 2.0 * o.pos.w;

                o.screen = ComputeScreenPos(o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 sp = i.screen.xy / max(i.screen.w, 0.0001);

                // Viền sáng: điểm nghiêng so với hướng nhìn thì sáng hơn, nên thân xe vẫn đọc ra hình dáng.
                float3 normal = normalize(i.normal);
                float3 toCamera = UNITY_MATRIX_V[2].xyz;
                float rim = pow(1.0 - saturate(dot(normal, toCamera)), _RimPower);

                // Vạch quét chạy từ dưới lên theo màn hình.
                float scan = frac(sp.y * _ScanLines - _Time.y * _ScanSpeed * 8.0);
                float lines = lerp(1.0, smoothstep(0.15, 0.75, scan), _ScanDepth);

                // Nhấp nháy: mỗi nhịp đổi độ sáng một chút, kèm nhịp chậm.
                float flick = 1.0 - _FlickerAmount * Hash(float2(floor(_Time.y * _FlickerSpeed), 1.3));
                flick *= 0.94 + 0.06 * sin(_Time.y * 9.0);

                // Dải sáng ngang chạy ngang thân lúc "nhiễu sóng".
                float tick = floor(_Time.y * _GlitchRate * 2.0);
                float bandId = floor(sp.y * 18.0);
                float bar = step(0.9, Hash(float2(bandId, tick))) * 0.5;

                // Hạt nhiễu lấm tấm, đổi 20 lần mỗi giây.
                float2 cell = floor(sp * _ScreenParams.xy / 3.0);
                float speck = step(1.0 - _NoiseAmount * 0.22, Hash(cell + floor(_Time.y * 20.0))) * 0.55;

                // Pha thường (không cộng sáng) để hình vẫn nổi trên mặt bãi sáng: thân xanh đậm vừa, viền gần trắng.
                float body = 1.05 + rim * _RimBoost;
                float alpha = _Color.a * body * lines * flick + bar * 0.35 + speck * 0.6;
                fixed3 color = lerp(_Color.rgb * 0.55, fixed3(0.8, 1, 1), saturate(rim * 0.85)) + bar * 0.3 + speck * 0.4;
                return fixed4(color, saturate(alpha));
            }
            ENDCG
        }
    }
}
