Shader "Artistar/BackRenderTexture"
{
    Properties
    {
        _MainTex ("Main", 2D) = "black" {}
        _BackTex ("Back", 2D) = "black" {}
        _HoloTex ("Holo", 2D) = "black" {}
        _HoloTiltX ("Holo Tilt X", Range(-1, 1)) = 0
        _HoloTiltY ("Holo Tilt Y", Range(-1, 1)) = 0
        _MaskTex ("Mask", 2D) = "black" {}
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }

        CGPROGRAM
        #pragma surface surf Standard alpha:fade
        #pragma target 2.0

        sampler2D _MainTex;
        sampler2D _BackTex;
        sampler2D _HoloTex;
        float _HoloTiltX;
        float _HoloTiltY;
        sampler2D _MaskTex;

        struct Input
        {
            float2 uv_MainTex;
            float2 uv_BackTex;
            float2 uv_HoloTex;
            float2 uv_MaskTex;
        };

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            fixed4 main = tex2D(_MainTex, IN.uv_MainTex);
            fixed4 back = tex2D(_BackTex, IN.uv_BackTex);
            fixed4 holo = tex2D(_HoloTex, float2(IN.uv_HoloTex.x + _HoloTiltX, IN.uv_HoloTex.y + _HoloTiltY));
            fixed4 mask = tex2D(_MaskTex, IN.uv_MaskTex);

            // 마스크 처리하고
            // main = lerp(0, main, mask.a);

            fixed4 emission = 0;
            
            emission = lerp(lerp(0, main, mask.a), emission, emission.a);
            emission = lerp(lerp(0, back, mask.a), emission, emission.a);
            emission = lerp(lerp(0, holo, mask.a), emission, emission.a);

            o.Emission = emission.rgb;
            o.Alpha = emission.a;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
