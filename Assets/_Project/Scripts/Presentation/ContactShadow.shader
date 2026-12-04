Shader "SqueakyLane/Contact Shadow"
{
    Properties
    {
        _MainTex ("Radial alpha", 2D) = "white" {}
        _Color ("Shadow", Color) = (0,0,0,0.28)
        _Strength ("Core strength", Range(1,4)) = 1
    }
    SubShader
    {
        Tags { "Queue"="Transparent-50" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Offset -1, -1
        Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 vertex : SV_POSITION; float2 uv : TEXCOORD0; };
            sampler2D _MainTex;
            fixed4 _Color;
            float _Strength;
            v2f vert(appdata v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 color = _Color;
                // 040: _Strength > 1 làm lõi đặc hơn mà viền vẫn mềm; 1 = như cũ.
                color.a *= saturate(tex2D(_MainTex, i.uv).a * _Strength);
                return color;
            }
            ENDCG
        }
    }
}
