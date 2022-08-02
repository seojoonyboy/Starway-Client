Shader "Artistar/Card04"
{
    Properties
    {
        _MarkTex ("Deco", 2D) = "black" {}
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }

        CGPROGRAM
        #pragma surface surf Standard alpha:fade
        #pragma target 2.0

        sampler2D _MarkTex;

        struct Input
        {
            float2 uv_MarkTex;
        };

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            fixed4 mark = tex2D(_MarkTex, IN.uv_MarkTex);

            fixed4 emission = 0;
            emission = lerp(mark, emission, emission.a);

            o.Emission = emission.rgb;
            o.Alpha = emission.a;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
