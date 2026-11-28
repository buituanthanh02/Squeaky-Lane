// 029: vệt sáng nghiêng kéo ngang một nút. Vẽ lại đúng hình nút (lấy alpha của hình) nên viền vệt mềm như viền nút.
// _Center chạy theo bề ngang hình (0 = mép trái, 1 = mép phải); _UVRect là khung UV của hình (kể cả khi gộp atlas).
Shader "SqueakyLane/UI Shine"
{
    Properties
    {
        [PerRendererData] _MainTex ("Hinh nut", 2D) = "white" {}
        _Center ("Vi tri vet", Float) = -1
        _Width ("Be rong vet", Float) = 0.34
        _Slant ("Do nghieng", Float) = 0.2
        _Strength ("Do dam", Range(0,1)) = 0.55
        _UVRect ("Khung UV", Vector) = (0,0,1,1)
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" "PreviewType" = "Plane" "CanUseSpriteAtlas" = "True" }
        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float _Center, _Width, _Slant, _Strength;
            float4 _UVRect;

            struct appdata { float4 vertex : POSITION; fixed4 color : COLOR; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; fixed4 color : COLOR; float2 uv : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.color = v.color;
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 at = (i.uv - _UVRect.xy) / max(_UVRect.zw - _UVRect.xy, 0.0001);
                float distance = abs(at.x - (at.y - 0.5) * _Slant - _Center);
                float stripe = smoothstep(0, 1, saturate(1 - distance / (_Width * 0.5)));
                float shape = tex2D(_MainTex, i.uv).a;
                return fixed4(1, 1, 1, shape * stripe * _Strength * i.color.a);
            }
            ENDCG
        }
    }
}
