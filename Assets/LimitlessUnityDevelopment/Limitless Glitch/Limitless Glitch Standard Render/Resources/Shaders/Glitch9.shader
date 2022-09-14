Shader "LimitlessGlitch/Glitch9"
{

		HLSLINCLUDE

#include "Packages/com.unity.postprocessing/PostProcessing/Shaders/StdLib.hlsl"
	uniform sampler2D _MainTex;
		uniform sampler2D _Mask;
		uniform float _FadeMultiplier;



#define q(x,p) (floor((x)/(p))*(p))

	float fade;
	float size;
	float randAmount;
	float light;
	float rand(float2 st)
	{
		return frac(sin(dot(st.xy,
			float2(12.9898, 78.233))) *
			43758.5453123);
	}

	float fractal_noise(float2 fragCoord, float time) {
		float2 uv = fragCoord;

		float split_size_x = 20.0;
		float split_size_y = 100.0;

		float x = floor(uv.x * split_size_x);
		float y = floor(uv.y * split_size_y);
		return rand(float2(x, y) + float2(cos(time), cos(time)));
	}


	float4 Frag(VaryingsDefault i) : SV_Target
	{
float2 uv = i.texcoord;

float time = floor(_Time.x * 228.);
float oi = clamp(rand(float2(time, time)), 0.001, 1);
float4 image = tex2D(_MainTex, uv);
float4 image1 = tex2D(_MainTex, uv);
float4 image2 = tex2D(_MainTex, uv);
float4 image3 = tex2D(_MainTex, uv);

if (_FadeMultiplier > 0)
{
	float alpha_Mask = step(0.0001, tex2D(_Mask, uv).r);
	fade *= alpha_Mask;
}

if (oi > randAmount) {
	float noise = fractal_noise(uv * size, time);

	image1 = tex2D(_MainTex, uv + float2(0.1 * noise, .0)) - float4(.1,.1,.1,.1);
	image2 = tex2D(_MainTex, uv) - float4(.1,.1,.1,.1);
	image3 = tex2D(_MainTex, uv - float2(0.1 * noise, .0)) - float4(.1,.1,.1,.1);
}
float4 frag;
if (light == 1)
frag = float4((image1.x + image.x) / 2, (image2.y + image.y) / 2, (image3.z + image.z) / 2,  (image1.a + image2.a + image3.a) / 3);
else
frag = float4(image1.x, image2.y, image3.z,(image1.a + image2.a + image3.a) / 3);

return lerp(image, frag, fade);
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