Shader "LimitlessGlitch/Glitch16"
{
	HLSLINCLUDE

	#include "Packages/com.unity.postprocessing/PostProcessing/Shaders/StdLib.hlsl"
	uniform sampler2D _MainTex;
	uniform sampler2D _Mask;
	uniform float _FadeMultiplier;

	float randAmount;
	float fade;
	int stop;
	float maxiters;
	float speed;
	float rand(float2 n)
	{
		return frac(sin(dot(n, float2(12.9898, 4.1414))) * 43758.5453);
	}

	float4 Frag(VaryingsDefault i) : SV_Target
	{
		 float2 uv = i.texcoord;
		 if (stop == 1)return tex2D(_MainTex, uv);
		 if (_FadeMultiplier > 0)
		 {
			 float alpha_Mask = step(0.0001, tex2D(_Mask,uv).r);
			 fade *= alpha_Mask;
		 }

		 float scaledT = _Time.x * 5.0;
		 float4 color = tex2D(_MainTex, uv);
		 int iters = int(scaledT - float(maxiters) * floor(scaledT / float(maxiters)));
		 for (int i = 0; i < maxiters; i++)
		 {
			 color *= 0.8 + (clamp((float(i < iters)) + (1.0 / float(iters)) * float4(float2(_ScreenParams.x * ddx(color.rg)), float2(_ScreenParams.y * ddy(color.ba)))
				 , 0.0, 1.0) * 0.25);
		 }
		 float timeS = floor(_Time.x * 228 * speed);
		 float temp_rand = clamp(rand(float2(timeS, timeS)), 0.001, 1);
		 float4 col = tex2D(_MainTex, uv);
		 if (temp_rand > randAmount) {
			 return lerp(col, color, fade);
		 }
		 else {
			 return col;

		 }

		 return color;

	}


	ENDHLSL

		SubShader
	{
		Cull Off ZWrite Off ZTest Always

		Pass
		{
			HLSLPROGRAM

				#pragma vertex VertDefault
				#pragma fragment Frag

			ENDHLSL
		}
	}
}