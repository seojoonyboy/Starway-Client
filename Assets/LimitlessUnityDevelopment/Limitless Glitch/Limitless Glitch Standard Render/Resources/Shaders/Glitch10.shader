Shader "LimitlessGlitch/Glitch10"
{
	HLSLINCLUDE
#include "Packages/com.unity.postprocessing/PostProcessing/Shaders/StdLib.hlsl"

	uniform sampler2D _MainTex;
	uniform sampler2D _Mask;
	uniform float _FadeMultiplier;

	float width;
	float fade;

	float3 hash3(uint n)
	{
		n = (n << 13U) ^ n;
		n = n * (n * n * 15731U + 789221U) + 1376312589U;
		uint3 k = n * uint3(n, n * 16807U, n * 48271U);
		return float3(k & uint3(0x7fffffffU, 0x7fffffffU, 0x7fffffffU)) / float(0x7fffffff);
	}
	float rand(float2 st)
	{
		return frac(sin(dot(st.xy,
			float2(12.9898, 78.233))) *
			43758.5453123);
	}


	float4 Frag(VaryingsDefault i) : SV_Target
	{
float2 uv = i.texcoord;
uint2 p = uint2(uv);
float4 col = tex2D(_MainTex, uv);
float4 col2 = tex2D(_MainTex, uv + 0.002);
float4 diff = abs(col - col2);
float4 fragColor;
if (_FadeMultiplier > 0)
{
	float alpha_Mask = step(0.0001, tex2D(_Mask, uv).r);
	width /= alpha_Mask;
}

if (diff.r > width) {
	fragColor = float4(rand(0.5 + uv * _Time.x), rand(-0.2 + uv * _Time.x), rand(0.8 + uv * _Time.x),1);
}
else {
	fragColor = col;
}
return lerp(col,fragColor,fade);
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