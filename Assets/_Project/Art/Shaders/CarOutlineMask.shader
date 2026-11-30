// 030: đánh dấu các điểm ảnh thuộc thân một xe (stencil bit 3–7; bóng đổ dùng bit 2) để viền chỉ vẽ ngoài đường bao,
// không lọt nét vào trong thân. Vẽ sau toàn bộ vật đục, trước các lượt viền.
Shader "SqueakyLane/Car Outline Mask"
{
    Properties
    {
        _Ref ("Stencil của xe", Float) = 8
    }
    SubShader
    {
        Tags { "Queue" = "Geometry+1" "RenderType" = "Opaque" }
        Pass
        {
            ZWrite Off
            ZTest LEqual
            ColorMask 0
            Offset -1, -1
            Cull Back
            Stencil
            {
                Ref [_Ref]
                WriteMask 248
                Comp Always
                Pass Replace
            }

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float4 vert(float4 vertex : POSITION) : SV_POSITION { return UnityObjectToClipPos(vertex); }
            half4 frag() : SV_Target { return 0; }
            ENDCG
        }
    }
}
