Shader "LimitlessGlitch/Glitch18"
{
	HLSLINCLUDE

	#include "Packages/com.unity.postprocessing/PostProcessing/Shaders/StdLib.hlsl"
	uniform sampler2D _MainTex;
	uniform sampler2D _Mask;
	uniform float _FadeMultiplier;

	uniform float Speed;
	uniform float fade;
	uniform float randAmount;
	uniform int stop;
	uniform float m_offset;

	float4 mod(float4 x, float4 y) {
		return   x - y * floor(x / y);
	}
	float rand(float n)
	{
		return frac(sin(n) * 43758.5453123);
	}
	float rand(float2 n)
	{
		return frac(sin(dot(n, float2(12.9898, 4.1414))) * 43758.5453);
	}

	float4 Frag(VaryingsDefault i) : SV_Target
	{
		 float2 uv = i.texcoord;
		 float4 color = tex2D(_MainTex , uv);
		 if (stop == 1)return color;
		 if (_FadeMultiplier > 0)
		 {
			 float alpha_Mask = step(0.0001, tex2D(_Mask, uv).r);
			 fade *= alpha_Mask;
		 }

		 float4 col = tex2D(_MainTex , uv);
		 float2 offset = tex2D(_MainTex , uv).xz;
		 float2 uvOff = (uv + offset * m_offset);

		 float4 color2 = tex2D(_MainTex , uvOff);

		 float time = floor(_Time.x * Speed);
		 float temp_rand = clamp(rand(time), 0.001, 1);

		 if (temp_rand > randAmount) {
			 return lerp(color, col * mod(color / color2, 2), fade);
		 }
		 else {
			 return color;
		 }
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