Shader "Artistar/AlphaMask"
{
    Properties
    {
        _MaskTex ("MaskImage", 2D) = "black" {}
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }

        CGPROGRAM
        #pragma surface surf Standard alpha:fade
        #pragma target 2.0

        sampler2D _MaskTex;
        float _BackgroundTiltX, _BackgroundTiltY;

        struct Input
        {
            float2 uv_BackgroundTex;
            float2 uv_MaskTex;
        };

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            fixed4 mask = tex2D(_MaskTex, IN.uv_MaskTex);
            //fixed4 emission = 0;

            // 마스크 처리하고 사용
            //emission = lerp(mask.a, emission, emission.a);
            
            o.Emission = float3(0,0,0); //emission.rgb;
            o.Alpha = 1.0f - mask.a;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
