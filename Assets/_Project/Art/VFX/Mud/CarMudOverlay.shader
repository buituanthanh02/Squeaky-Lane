Shader "SqueakyLane/Car Mud Overlay"
{
    Properties
    {
        [NoScaleOffset] _MudTex ("Mud Mask (linear RGB)", 2D) = "black" {}
        _MudColor ("Mud Brown", Color) = (0.415686, 0.270588, 0.133333, 1)
        _MudDark ("Wet Core", Color) = (0.227451, 0.141176, 0.070588, 1)
        _MudLight ("Dry Edge", Color) = (0.603922, 0.447059, 0.282353, 1)
        _Amount ("Mud Amount", Range(0, 1)) = 1
        _CarFromMesh0 ("Mesh to Car Row X", Vector) = (1, 0, 0, 0)
        _CarFromMesh1 ("Mesh to Car Row Y", Vector) = (0, 1, 0, 0)
        _CarFromMesh2 ("Mesh to Car Row Z", Vector) = (0, 0, 1, 0)
        _CarSize ("Car Bounds (half length, bottom, top, half width)", Vector) = (1, -0.33, 0.35, 0.39)
        _MudSeed ("Splat UV Offset (XY)", Vector) = (0, 0, 0, 0)
    }

    SubShader
    {
        Tags { "Queue"="Transparent-100" "RenderType"="Transparent" "DisableBatching"="True" }
        Pass
        {
            ZWrite Off
            ZTest LEqual
            Offset -1, -1
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Back

            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MudTex;
            half4 _MudColor, _MudDark, _MudLight;
            half _Amount;
            float4 _CarFromMesh0, _CarFromMesh1, _CarFromMesh2;
            float4 _CarSize, _MudSeed;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float3 carPosition : TEXCOORD0;
                half3 carNormal : TEXCOORD1;
                half worldUp : TEXCOORD2;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.carPosition = float3(dot(_CarFromMesh0, v.vertex),
                    dot(_CarFromMesh1, v.vertex), dot(_CarFromMesh2, v.vertex));

                // Các hàng cofactor cho inverse transpose, bỏ độ lớn định thức vì sẽ chuẩn hóa.
                float3 rowX = _CarFromMesh0.xyz;
                float3 rowY = _CarFromMesh1.xyz;
                float3 rowZ = _CarFromMesh2.xyz;
                float3 cofactorX = cross(rowY, rowZ);
                float determinant = dot(rowX, cofactorX);
                float3 normal = float3(dot(cofactorX, v.normal),
                    dot(cross(rowZ, rowX), v.normal), dot(cross(rowX, rowY), v.normal));
                normal *= determinant < 0.0 ? -1.0 : 1.0;
                o.carNormal = normalize(normal);
                o.worldUp = UnityObjectToWorldNormal(v.normal).y;
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                float height = saturate((i.carPosition.y - _CarSize.y)
                    / max(_CarSize.z - _CarSize.y, 0.001));
                float along = i.carPosition.x / max(_CarSize.x, 0.001);
                float across = i.carPosition.z / max(_CarSize.w, 0.001);
                float2 seed = _MudSeed.xy;

                half3 normal = normalize(i.carNormal);
                half3 weights = abs(normal);
                weights *= weights;
                weights *= weights;
                weights /= weights.x + weights.y + weights.z;

                // R: độ dày mảng, G: hạt bùn, B: độ ẩm trong lõi. Mỗi trục lấy mẫu một lần.
                half3 ends = tex2D(_MudTex, float2(across * 0.61, height * 0.68) + seed + float2(0.41, 0.07)).rgb;
                half3 roof = tex2D(_MudTex, float2(along * 0.54, across * 0.48) + seed).rgb;
                half3 sides = tex2D(_MudTex, float2(along * 0.88, height * 0.69) + seed + float2(0.12, 0.47)).rgb;
                half3 mud = ends * weights.x + roof * weights.y + sides * weights.z;

                // Ngưỡng thấp sát gầm và cao hơn ở hông cabin để kính còn lộ.
                half top = smoothstep(0.28h, 0.86h, normal.y);
                half lower = 1.0h - smoothstep(0.13h, 0.65h, height);
                half upperSide = smoothstep(0.60h, 0.94h, height);
                half thickness = mud.r + (mud.g - 0.5h) * 0.07h;
                half threshold = lerp(0.40h - lower * 0.17h + upperSide * 0.18h, 0.53h, top);
                // Hạ Amount nâng ngưỡng, làm mép co về lõi.
                threshold = lerp(threshold, 1.06h, 1.0h - saturate(_Amount));
                half depth = thickness - threshold;
                half feather = clamp(fwidth(thickness) * 0.65h, 0.013h, 0.035h);
                clip(depth);
                half alpha = smoothstep(0.0h, feather, depth) * 0.98h;

                half core = smoothstep(0.05h, 0.25h, depth);
                half wet = core * lerp(0.25h, 0.83h, mud.b);
                half3 brown = lerp(_MudColor.rgb, _MudDark.rgb, wet);
                half3 color = lerp(_MudLight.rgb, brown, smoothstep(0.005h, 0.055h, depth));
                half shade = (0.78h + saturate(i.worldUp) * 0.22h) * lerp(0.86h, 1.04h, mud.g);
                return half4(color * shade, alpha);
            }
            ENDCG
        }
    }
    Fallback Off
}
