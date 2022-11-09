Shader "Artistar/Card01"
{
    Properties
    {
        _DecoTex ("Deco", 2D) = "black" {}
        //_FrameTex ("Frame", 2D) = "black" {}
        _DecoTiltX ("Deco Tilt X", Range(-1, 1)) = 0
        _DecoTiltY ("Deco Tilt Y", Range(-1, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }

        CGPROGRAM
        #pragma surface surf Standard alpha:fade
        #pragma target 2.0

        sampler2D _DecoTex;
        //sampler2D _FrameTex;
        float _DecoTiltX;
        float _DecoTiltY;

        struct Input
        {
            float2 uv_DecoTex;
         //   float2 uv_FrameTex;
        };

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            fixed4 deco = tex2D(_DecoTex, float2(IN.uv_DecoTex.x + _DecoTiltX, IN.uv_DecoTex.y + _DecoTiltY));
          //  fixed4 frame = tex2D(_FrameTex, IN.uv_FrameTex);

            fixed4 emission = 0;
            emission = lerp(deco, emission, emission.a);
           // emission = lerp(frame, emission, emission.a);

            o.Emission = emission.rgb;
            o.Alpha = emission.a;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
