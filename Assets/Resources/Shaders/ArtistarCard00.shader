Shader "Artistar/Card00"
{
    Properties
    {
        _DecoLeftTopTex ("Deco Left Top", 2D) = "black" {}
        _DecoRightTopTex ("Deco Right Top", 2D) = "black" {}
        _DecoLeftBottomTex ("Deco Left Bottom", 2D) = "black" {}
        _DecoRightBottomTex ("Deco Right Bottom", 2D) = "black" {}
        _DecoTiltX ("Deco Tilt X", Range(-1, 1)) = 0
        _DecoTiltY ("Deco Tilt Y", Range(-1, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }

        CGPROGRAM
        #pragma surface surf Standard alpha:fade
        #pragma target 2.0

        sampler2D _DecoLeftTopTex;
        sampler2D _DecoRightTopTex;
        sampler2D _DecoLeftBottomTex;
        sampler2D _DecoRightBottomTex;
        float _DecoTiltX;
        float _DecoTiltY;

        struct Input
        {
            float2 uv_DecoLeftTopTex;
            float2 uv_DecoRightTopTex;
            float2 uv_DecoLeftBottomTex;
            float2 uv_DecoRightBottomTex;
        };

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            fixed4 decoLeftTop = tex2D(_DecoLeftTopTex, float2(IN.uv_DecoLeftTopTex.x + _DecoTiltX, IN.uv_DecoLeftTopTex.y + _DecoTiltY));
            fixed4 decoRightTop = tex2D(_DecoRightTopTex, float2(IN.uv_DecoRightTopTex.x + _DecoTiltX, IN.uv_DecoRightTopTex.y + _DecoTiltY));
            fixed4 decoLeftBottom = tex2D(_DecoLeftBottomTex, float2(IN.uv_DecoLeftBottomTex.x + _DecoTiltX, IN.uv_DecoLeftBottomTex.y + _DecoTiltY));
            fixed4 decoRightBottom = tex2D(_DecoRightBottomTex, float2(IN.uv_DecoRightBottomTex.x + _DecoTiltX, IN.uv_DecoRightBottomTex.y + _DecoTiltY));
            fixed4 emission = 0;

            emission = lerp(decoLeftTop, emission, emission.a);
            emission = lerp(decoRightTop, emission, emission.a);
            emission = lerp(decoLeftBottom, emission, emission.a);
            emission = lerp(decoRightBottom, emission, emission.a);

            o.Emission = emission.rgb;
            o.Alpha = emission.a;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
