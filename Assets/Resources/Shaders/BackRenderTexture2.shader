Shader "Artistar/BackRenderTexture2"
{
    Properties
    {
        _TitleTex ("Title", 2D) = "black" {}
        _SignTex ("Sign", 2D) = "black" {}
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }

        CGPROGRAM
        #pragma surface surf Standard alpha:fade
        #pragma target 2.0

        sampler2D _TitleTex;
        sampler2D _SignTex;

        struct Input
        {
            float2 uv_TitleTex;
            float2 uv_SignTex;
        };

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            fixed4 title = tex2D(_TitleTex, IN.uv_TitleTex);
            fixed4 sign = tex2D(_SignTex, IN.uv_SignTex * 1.5f);

            fixed4 emission = 0;
            emission = lerp(title, emission, emission.a);
            emission = lerp(sign, emission, emission.a);

            o.Emission = emission.rgb;
            o.Alpha = emission.a;

        }
        ENDCG
    }
    FallBack "Diffuse"
}
