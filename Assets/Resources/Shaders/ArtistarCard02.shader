Shader "Artistar/Card02"
{
    Properties
    {
        _GlassTex ("Glass", 2D) = "black" {}
        _GlassTilt ("Glass Tilt", Range(-1, 1)) = 0
        _PortraitTex ("Portrait", 2D) = "black" {}
        _PortraitTiltX ("Portrait Tilt X", Range(-1, 1)) = 0
        _PortraitTiltY ("Portrait Tilt Y", Range(-1, 1)) = 0
        _MaskTex ("Mask", 2D) = "black" {}
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }

        CGPROGRAM
        #pragma surface surf Standard alpha:fade
        #pragma target 2.0

        sampler2D _GlassTex;
        sampler2D _PortraitTex;
        sampler2D _MaskTex;
        float _GlassTilt;
        float _PortraitTiltX, _PortraitTiltY;

        struct Input
        {
            float2 uv_GlassTex;
            float2 uv_PortraitTex;
            float2 uv_MaskTex;
        };

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            fixed4 glass = tex2D(_GlassTex, float2(IN.uv_GlassTex.x - _GlassTilt, IN.uv_GlassTex.y));
            fixed4 portrait = tex2D(_PortraitTex, float2(IN.uv_PortraitTex.x + _PortraitTiltX, IN.uv_PortraitTex.y + _PortraitTiltY));
            fixed4 mask = tex2D(_MaskTex, IN.uv_MaskTex);
            fixed4 emission = 0;

            // 마스크 처리하고 사용
            emission = lerp(lerp(0, glass, mask.a), emission, emission.a);
            emission = lerp(lerp(0, portrait, mask.a), emission, emission.a);

            o.Emission = emission.rgb;
            o.Alpha = emission.a;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
