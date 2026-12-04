// 029 / 040-f: mặt đất phẳng của phố một lối ra: màu đỉnh, không đèn thật, 1 pass.
// Thêm chỉnh ấm/độ rực/độ tách vỉa-đường nhẹ và hạt đá vỉa hè rất mịn để nền không bị bệt.
Shader "SqueakyLane/Town Ground"
{
    Properties
    {
        _Tint ("Ám màu mặt đất", Color) = (1, 0.99, 0.97, 1)
        _Saturation ("Độ rực mặt đất", Range(0.5, 1.5)) = 1.08
        _Contrast ("Độ tách vỉa và đường", Range(0.8, 1.3)) = 1.04
        _GrainStrength ("Hạt đá vỉa hè", Range(0, 0.12)) = 0.028
        _GrainScale ("Mật độ hạt đá", Float) = 14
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

            struct appdata { float4 vertex : POSITION; fixed4 color : COLOR; };
            struct v2f { float4 pos : SV_POSITION; fixed4 color : COLOR; float2 worldXZ : TEXCOORD0; };

            fixed4 _Tint;
            float _Saturation, _Contrast, _GrainStrength, _GrainScale;

            float hash21(float2 p)
            {
                float3 p3 = frac(float3(p.xyx) * 0.1031);
                p3 += dot(p3, p3.yzx + 33.33);
                return frac((p3.x + p3.y) * p3.z);
            }

            // Nhiễu giá trị nội suy mềm để hạt mịn, không nhấp nháy khi đổi màn hay trên màn hình di động.
            float valueNoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float a = hash21(i);
                float b = hash21(i + float2(1, 0));
                float c = hash21(i + float2(0, 1));
                float d = hash21(i + float2(1, 1));
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.color = v.color;
                o.worldXZ = mul(unity_ObjectToWorld, v.vertex).xz;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 lumaW = float3(0.2126, 0.7152, 0.0722);
                float3 col = i.color.rgb * _Tint.rgb;
                // Đẩy tách nhẹ quanh mức xám giữa (0.22 tuyến tính ≈ 0.5 sRGB) để vỉa, mép vỉa và lòng đường rõ nét.
                col = max((col - 0.22) * _Contrast + 0.22, 0.0);
                float luma = dot(col, lumaW);
                col = max(lerp(luma.xxx, col, _Saturation), 0.0);

                // Hạt đá vỉa hè cực nhẹ (tổng hai cỡ hạt), giữ câu đố luôn là tâm điểm.
                float n1 = valueNoise(i.worldXZ * _GrainScale);
                float n2 = valueNoise(i.worldXZ * (_GrainScale * 2.3) + 17.3);
                float grain = (n1 * 0.65 + n2 * 0.35 - 0.5) * 2.0;
                col *= 1.0 + grain * _GrainStrength;

                return fixed4(col, 1);
            }
            ENDCG
        }
    }
}
