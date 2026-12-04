// 029 / 040-f: vật 3D của phố một lối ra. Ánh sáng giả lập trong shader (không đèn thật, 1 pass):
// mặt sáng ấm nắng, mặt khuất ngả tím/xanh mà giữ độ rực (màu vàng/cam giữ ấm không bị xám bùn),
// mép có viền sáng nắng, đốm bóng gọn ấm, chân tường tối ngả tím để vật bám đất, xa đường dịu nhẹ.
Shader "SqueakyLane/Town Solid"
{
    Properties
    {
        _MainTex ("Palette", 2D) = "white" {}
        _LitTint ("Ánh nắng mặt sáng", Color) = (1, 0.985, 0.945, 1)
        _LitBoost ("Độ sáng mặt đón nắng", Range(0.8, 1.4)) = 1.08
        _ShadeTint ("Mặt khuất sáng nhân với", Color) = (0.62, 0.60, 0.88, 1)
        _WarmShade ("Giữ ấm bóng màu vàng/cam", Color) = (0.84, 0.63, 0.56, 1)
        _ShadeChroma ("Độ rực trong vùng bóng", Range(0, 0.8)) = 0.35
        _Gloss ("Đốm bóng", Range(0, 0.5)) = 0.09
        _RimStrength ("Ánh sáng mép", Range(0, 0.6)) = 0.24
        _GroundAOColor ("Màu tối chân tường", Color) = (0.52, 0.44, 0.74, 1)
        _GroundAOStrength ("Độ tối chân tường", Range(0, 1)) = 0.48
        _GroundAOHeight ("Chiều cao tối chân tường", Range(0.05, 1.2)) = 0.40
        _Haze ("Màu sương ở xa", Color) = (0.64, 0.59, 0.77, 1)
        _Saturation ("Độ rực ở gần", Range(0.5, 1.8)) = 1.14
        _FadeNear ("Bắt đầu bạc, ô tính từ đường", Float) = 3.8
        _FadeFar ("Bạc hẳn, ô tính từ đường", Float) = 9.0
        _Desaturate ("Bớt đậm ở xa", Range(0, 1)) = 0.08
        _HazeAmount ("Ngả sương ở xa", Range(0, 1)) = 0.08
    }
    SubShader
    {
        Tags { "Queue" = "Geometry" "RenderType" = "Opaque" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 normal : TEXCOORD1; float3 local : TEXCOORD2; };

            sampler2D _MainTex;
            fixed4 _LitTint, _ShadeTint, _WarmShade, _GroundAOColor, _Haze;
            float _LitBoost, _ShadeChroma, _Gloss, _RimStrength;
            float _GroundAOStrength, _GroundAOHeight;
            float _Saturation, _FadeNear, _FadeFar, _Desaturate, _HazeAmount;
            // Do SceneThemeView đặt theo màn: nửa bề ngang, nửa bề dọc (trên màn) của vòng đường, sin và cos góc nhìn.
            float4 _Ring;
            float _GroundY;

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.normal = v.normal;
                o.local = v.vertex.xyz;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 lumaW = float3(0.2126, 0.7152, 0.0722);

                float3 base = tex2D(_MainTex, i.uv).rgb;
                float3 n = normalize(i.normal);
                // Nắng từ trên-trái-trước, khớp hướng bóng đổ sang phải (+X) và tách rõ 2 mặt tường + 2 mái dốc.
                float3 light = normalize(float3(-0.58, 0.68, -0.45));
                float2 sc = (_Ring.z + _Ring.w > 0.01) ? _Ring.zw : float2(0.848, 0.530);
                float3 view = float3(0, sc.x, -sc.y);

                float baseLuma = dot(base, lumaW);
                // Viền tối (C.Line) không ăn đốm bóng, viền sáng hay AO chân tường.
                float notOutline = smoothstep(0.035, 0.09, baseLuma);
                float yAbove = i.local.y - _GroundY;
                // Mảng lát sát đất (ô cỏ, lối đi) giữ phẳng sạch, không ăn ánh sáng mép/đốm bóng.
                float flatPad = smoothstep(0.95, 0.99, n.y) * (1.0 - smoothstep(0.01, 0.04, yAbove));

                float ndl = dot(n, light);
                // Chuyển sáng-tối dứt khoát hơn để tách khối rõ, vẫn đủ mềm trên tán cây và vát bo.
                float lit = smoothstep(-0.04, 0.46, ndl);

                // Bóng ngả tím/xanh cho tường trắng, đá, mái xanh; màu vàng/cam giữ sắc ấm để không xám bùn.
                float warmth = saturate((min(base.r, base.g) - base.b) * 1.4 + (base.r - base.b) * 0.45);
                float3 effShade = lerp(_ShadeTint.rgb, _WarmShade.rgb, warmth * 0.45);
                float3 shadowCol = base * effShade;
                float shadowLuma = dot(shadowCol, lumaW);
                shadowCol = max(lerp(shadowLuma.xxx, shadowCol, 1.0 + _ShadeChroma), 0.0);

                float3 litCol = base * _LitTint.rgb * _LitBoost;
                float3 colour = lerp(shadowCol, litCol, lit);

                // Phân tầng trên-dưới: mặt ngửa sáng hơn mặt đứng, gầm tán cây/mái hiên tối rõ khối tròn.
                float upFill = lerp(0.75, 1.02, smoothstep(-0.6, 0.85, n.y));
                colour *= lerp(lerp(1.0, upFill, notOutline), 1.0, flatPad);

                // Đốm bóng satin gọn, ấm (bỏ vệt trắng phấn lớn làm bạc cây và mái).
                float ndh = saturate(dot(n, normalize(light + view)));
                float spec = pow(ndh, 48.0) * _Gloss * lit * notOutline * (1.0 - flatPad);
                colour += float3(1.0, 0.96, 0.84) * spec;

                // Ánh sáng mép (rim) ấm nắng ôm theo cạnh vát và viền tán cây, tránh phủ bệt lên mặt mái phẳng.
                float fresnel = 1.0 - saturate(dot(n, view));
                float rimMask = smoothstep(0.46, 0.88, fresnel) * smoothstep(-0.08, 0.52, ndl)
                    * smoothstep(-0.15, 0.45, n.y) * notOutline * (1.0 - flatPad);
                float3 rimCol = lerp(base * 1.45, float3(1.0, 0.97, 0.84), 0.35);
                colour += rimCol * (_RimStrength * rimMask);

                // Chân tường, gốc cây, đế đài phun tối dần ngả tím để vật "ngồi" chắc xuống đất.
                float h = saturate(yAbove / max(_GroundAOHeight, 0.01));
                float aoT = h * h * (3.0 - 2.0 * h);
                float aoMask = (1.0 - smoothstep(0.55, 0.92, n.y)) * _GroundAOStrength * notOutline;
                float3 aoCol = lerp(_GroundAOColor.rgb, float3(1, 1, 1), aoT);
                colour *= lerp(float3(1, 1, 1), aoCol, aoMask);

                float luma = dot(colour, lumaW);
                colour = max(lerp(luma.xxx, colour, _Saturation), 0.0);

                // Xa đường dịu nhẹ để mắt vẫn tập trung vào bãi xe, không phủ sương trắng đục.
                float2 away = max(abs(float2(i.local.x, i.local.z * sc.x)) - _Ring.xy, 0.0);
                float far = smoothstep(_FadeNear, _FadeFar, length(away));
                float grey = dot(colour, lumaW);
                colour = lerp(colour, grey.xxx, _Desaturate * far);
                colour = lerp(colour, _Haze.rgb, _HazeAmount * far);
                return fixed4(colour, 1);
            }
            ENDCG
        }
    }
}
