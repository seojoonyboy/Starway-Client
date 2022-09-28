Shader "LimitlessGlitch/Glitch12"
{
	HLSLINCLUDE

	#include "Packages/com.unity.postprocessing/PostProcessing/Shaders/StdLib.hlsl"
	uniform sampler2D _MainTex;
	uniform sampler2D _Mask;
	uniform float _FadeMultiplier;

	float amount;
	float linesAmount;
	float speed;
	float fade;
	float randAmount;
	int stop;
	#define q(x,p) (floor((x)/(p))*(p))
	#define TILE_SIZE 16.0
	float wow;
	float Amount = 1.0;
	float mod(float x, float y) {
		return   x - y * floor(x / y);
	}
	float2 fmod(float2 a, float2 b)
	{
		float2 c = frac(abs(a / b)) * abs(b);
		return (a < 0) ? -c : c;   /* if ( a < 0 ) c = 0-c */
	}
	float4 rgb2hsv(float4 c)
	{
		float4 K = float4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
		float4 p = lerp(float4(c.bg, K.wz), float4(c.gb, K.xy), step(c.b, c.g));
		float4 q = lerp(float4(p.xyw, c.r), float4(c.r, p.yzx), step(p.x, c.r));

		float d = q.x - min(q.w, q.y);
		float e = 1.0e-10;
		return float4(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x,1);
	}

	float4 hsv2rgb(float4 c)
	{
		float4 K = float4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
		float4 p = abs(frac(c + K) * 6.0 - K);
		return c.z * lerp(K, clamp(p - K, 0.0, 1.0), c.y);
	}

	float4 posterize(float4 color, float steps)
	{
		return floor(color * steps) / steps;
	}

	float quantize(float n, float steps)
	{
		return floor(n * steps) / steps;
	}

	float4 downsample(sampler2D sampl, float2 uv, float pixelSize)
	{
		return tex2D(sampl, uv - fmod(uv, float2(pixelSize, pixelSize)));
	}

	float rand(float n)
	{
		return frac(sin(n) * 43758.5453123);
	}

	float noise(float p)
	{
		float fl = floor(p);
		float fc = frac(p);
		return lerp(rand(fl), rand(fl + 1.0), fc);
	}

	float rand(float2 n)
	{
		return frac(sin(dot(n, float2(12.9898, 4.1414))) * 43758.5453);
	}

	float noise(float2 p)
	{
		float2 ip = floor(p);
		float2 u = frac(p);
		u = u * u * (3.0 - 2.0 * u);

		float res = lerp(
			lerp(rand(ip), rand(ip + float2(1.0, 0.0)), u.x),
			lerp(rand(ip + float2(0.0, 1.0)), rand(ip + float2(1.0, 1.0)), u.x), u.y);
		return res * res;
	}

	float4 edge(sampler2D sampl, float2 uv, float sampleSize)
	{
		float dx = sampleSize / _ScreenParams.x;
		float dy = sampleSize / _ScreenParams.y;
		return (
			lerp(downsample(sampl, uv - float2(dx, 0.0), sampleSize), downsample(sampl, uv + float2(dx, 0.0), sampleSize), mod(uv.x, dx) / dx) +
			lerp(downsample(sampl, uv - float2(0.0, dy), sampleSize), downsample(sampl, uv + float2(0.0, dy), sampleSize), mod(uv.y, dy) / dy)
			) / 2.0 - tex2D(sampl, uv);
	}

	float4 distort(sampler2D sampl, float2 uv, float edgeSize)
	{
		float2 pixel = float2(1.0,1.0) / _ScreenParams.xy;
		float4 field = rgb2hsv(edge(sampl, uv, edgeSize));
		float2 distort = pixel * sin((field.rb) * PI * 2.0);
		float shiftx = noise(float2(quantize(uv.y + 31.5, _ScreenParams.y / speed) * _Time.y, frac(_Time.y) * 300.0));
		float shifty = noise(float2(quantize(uv.x + 11.5, _ScreenParams.x / speed) * _Time.y, frac(_Time.y) * 100.0));
		float4 rgb = tex2D(sampl, uv + (distort + (pixel - pixel / 2.0) * float2(shiftx, shifty) * (50.0 + 100.0 * linesAmount)) * linesAmount);
		float4 hsv = rgb2hsv(rgb);
		hsv.y = mod(hsv.y + shifty * pow(Amount, 5.0) * 0.25, 1.0);
		return posterize(hsv2rgb(hsv), floor(lerp(256.0, pow(1.0 - hsv.z - 0.5, 2.0) * 64.0 * shiftx + 4.0, 1.0 - pow(1.0 - Amount, 5.0))));
	}

	float4 Frag(VaryingsDefault i) : SV_Target
	{
float2 uv = i.texcoord;
if (stop == 1)return tex2D(_MainTex, uv);

Amount = amount;
wow = clamp(mod(noise(_Time.y + uv.y), 1.0), 0.0, 1.0) * 2.0 - 1.0;
if (_FadeMultiplier > 0)
{
	float alpha_Mask = step(0.0001, tex2D(_Mask, uv).r);
	Amount *= alpha_Mask;
	fade *= alpha_Mask;
}

float time = floor(_Time.x * 228);
float temp_rand = clamp(rand(float2(time, time)), 0.001, 1);
float4 col = tex2D(_MainTex, uv);
if (temp_rand > randAmount) {
	return lerp(col, distort(_MainTex, uv, 8.0), fade);
}
else {
	return col;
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