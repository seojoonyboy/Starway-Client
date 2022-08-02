Shader "Artistar/Card03"
{
    Properties
    {
        _BackgroundTex ("Background", 2D) = "black" {}
        _BackgroundTiltX ("Background Tilt X", Range(-1, 1)) = 0
        _BackgroundTiltY ("Background Tilt Y", Range(-1, 1)) = 0
        _MaskTex ("Mask", 2D) = "black" {}
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }

        CGPROGRAM
        #pragma surface surf Standard alpha:fade
        #pragma target 2.0

        sampler2D _BackgroundTex;
        sampler2D _MaskTex;
        float _BackgroundTiltX, _BackgroundTiltY;

        struct Input
        {
            float2 uv_BackgroundTex;
            float2 uv_MaskTex;
        };

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            fixed4 background = tex2D(_BackgroundTex, float2(IN.uv_BackgroundTex.x + _BackgroundTiltX, IN.uv_BackgroundTex.y + _BackgroundTiltY));
            fixed4 mask = tex2D(_MaskTex, IN.uv_MaskTex);
            fixed4 emission = 0;

            // 마스크 처리하고 사용
            emission = lerp(lerp(0, background, mask.a), emission, emission.a);

            o.Emission = emission.rgb;
            o.Alpha = emission.a;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
