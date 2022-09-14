Shader "LimitlessGlitch/Glitch11"
{
	HLSLINCLUDE
	#include "Packages/com.unity.postprocessing/PostProcessing/Shaders/StdLib.hlsl"
	uniform sampler2D _MainTex;
	uniform sampler2D _Mask;
	uniform float _FadeMultiplier;

	float amount;
	float linesAmount;
	float speed;

	float mod(float x, float y) {
		return   x - y * floor(x / y);
	}
	float2 fmod(float2 a, float2 b)
	{
		float2 c = frac(abs(a / b)) * abs(b);
		return (a < 0) ? -c : c;   /* if ( a < 0 ) c = 0-c */
	}
float rand(float2 co) {
	return frac(sin(dot(co.xy, float2(12.9898, 78.233))) * 43758.5453);
}

float sample_noise(float2 fragCoord)
{
	float2 uv = fmod(fragCoord + float2(0, 100. * _Time.x), _ScreenParams.xy);
	float value = tex2D(_MainTex, uv).r;
	return pow(abs(value), 7.); 
}

	float4 Frag(VaryingsDefault i) : SV_Target
	{

float2 uv = i.texcoord;
if (_FadeMultiplier > 0)
{
	float alpha_Mask = step(0.0001, tex2D(_Mask, uv).r);
	amount *= alpha_Mask;
}

float2 wobbl = float2(amount * rand(float2(_Time.x, uv.y)), 0.);

float t_val = tan(0.25 * _Time.x*100*speed + uv.y * PI * linesAmount);
float2 tan_off = float2(wobbl.x * min(0., t_val), 0.);

float4 color1 = tex2D(_MainTex, uv + wobbl + tan_off);
float4 color = color1;

float s_val = ((sin(2. * PI * uv.y + _Time.x * 20.) + sin(2. * PI * uv.y)) / 2.)
* .015 * sin(_Time.x);
color += s_val;

float ival = _ScreenParams.y / 10.;
float r = rand(float2(_Time.x, uv.y));
float on = floor(float(uint(uv.y + (_Time.x * r * 100.)) % uint(ival + 1.)) / ival);
float wh = sample_noise(uv) * on;
color = float4(min(1., color.r + wh),
	min(1., color.g + wh),
	min(1., color.b + wh), min(1., color.a + wh));

float vig = 1. - sin(PI * uv.x) * sin(PI * uv.y);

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