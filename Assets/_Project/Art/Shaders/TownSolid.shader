// 029: vật 3D của phố một lối ra. Ánh sáng tính ngay trong shader (không đèn): mặt trên sáng, mặt bên ngả tím,
// một đốm bóng nhẹ, tối dần sát đất. Càng xa đường thì càng bớt đậm và ngả sang màu sương.
Shader "SqueakyLane/Town Solid"
{
    Properties
    {
        _MainTex ("Palette", 2D) = "white" {}
        _ShadeTint ("Mặt khuất sáng nhân với", Color) = (0.66, 0.56, 0.78, 1)
        _Gloss ("Đốm bóng", Range(0, 0.5)) = 0.14
        _Haze ("Màu sương ở xa", Color) = (0.722, 0.675, 0.808, 1)
        _Saturation ("Độ rực ở gần", Range(0.5, 1.8)) = 1.32
        _FadeNear ("Bắt đầu bạc, ô tính từ đường", Float) = 2.1
        _FadeFar ("Bạc hẳn, ô tính từ đường", Float) = 6.2
        _Desaturate ("Bớt đậm ở xa", Range(0, 1)) = 0.62
        _HazeAmount ("Ngả sương ở xa", Range(0, 1)) = 0.66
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
            fixed4 _ShadeTint, _Haze;
            float _Gloss, _Saturation, _FadeNear, _FadeFar, _Desaturate, _HazeAmount;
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
                float3 base = tex2D(_MainTex, i.uv).rgb;
                float3 n = normalize(i.normal);
                float3 light = normalize(float3(-0.42, 0.8, -0.42));
                float3 view = float3(0, _Ring.z, -_Ring.w);
                float lit = smoothstep(-0.15, 0.8, dot(n, light));
                float3 colour = lerp(base * _ShadeTint.rgb, base * 1.06, lit);
                colour += pow(saturate(dot(n, normalize(light + view))), 32) * _Gloss;
                // Chân tường và gốc cây tối hơn một chút cho vật "ngồi" xuống đất.
                float ground = lerp(0.82, 1, saturate((i.local.y - _GroundY) / 0.28));
                colour *= lerp(ground, 1, saturate(n.y));
                colour = lerp(dot(colour, float3(0.299, 0.587, 0.114)).xxx, colour, _Saturation);
                float2 away = max(abs(float2(i.local.x, i.local.z * _Ring.z)) - _Ring.xy, 0);
                float far = smoothstep(_FadeNear, _FadeFar, length(away));
                float grey = dot(colour, float3(0.299, 0.587, 0.114));
                colour = lerp(colour, grey.xxx, _Desaturate * far);
                colour = lerp(colour, _Haze.rgb, _HazeAmount * far);
                return fixed4(colour, 1);
            }
            ENDCG
        }
    }
}
