Shader "LimitlessGlitch/Glitch17"
{
	HLSLINCLUDE

	#include "Packages/com.unity.postprocessing/PostProcessing/Shaders/StdLib.hlsl"
	uniform sampler2D _MainTex;
	uniform sampler2D _Mask;
	uniform float _FadeMultiplier;

	uniform float Size1;
	uniform float Speed;
	uniform float Strength;
	uniform float Fade;
	float randAmount;
	uniform float rgb_split;
	int stop;

	float mod(float x, float y) {
		return   x - y * floor(x / y);
	}
	float hash(float n)
	{
		n = mod(n, 64.0);
		return frac(sin(n) * 43758.5453);
	}

	float noise(float2 p)
	{
		return hash(p.x + p.y * 57.0);
	}
	float rand(float2 n)
	{
		return frac(sin(dot(n, float2(12.9898, 4.1414))) * 43758.5453);
	}

	float2 cell(float2 cell)
	{
		return float2(noise(cell) + cos(cell.y) * 0.3, noise(cell * 0.3) + sin(cell.x) * 0.3);
	}
	float3 voronoiNoize2(float2 t, float pw)
	{
		float2 p = floor(t);
		float3 nn = float3(1e10, 1e10, 1e10);
		float wsum = 0.0;
		float3 cl = float3(0.0, 0.0, 0.0);

		for (int y = -1; y < 2; y += 1)
			for (int x = -1; x < 2; x += 1)
			{
				float2 q = float2(float(x), float(y)) + p;
				float2 q2 = q - floor(q / 8.0) * 8.0;
				float2 c = q + cell(q2);
				float2 r = c - t;
				float cos1 = 0.5 + 0.5 * cos((q2.x + q2.y * 119.0) * 8.0);
				float d = dot(r, r);
				float w = pow(smoothstep(0.0, 1.0, 1.0 - abs(r.x)), pw) * pow(smoothstep(0.0, 1.0, 1.0 - abs(r.y)), pw);
				cl += float3(cos1, cos1, cos1) * w;
				wsum += w;
				nn = lerp(float3(q2, d), nn, step(nn.z, d));
			}
		return pow(cl / wsum, float3(0.5, 0.5, 0.5)) * 2;
	}

	float3 voronoiNoize(float2 t)
	{
		float3 v1 = voronoiNoize2(t * 0.25, 16.0);
		return v1 * (0.0 + 1.0 * voronoiNoize2(t * 0.5 + v1.xy, 2.0))
			+ voronoiNoize2(t * 0.5, 4.0) * 0.5;
	}

	float4 Frag(VaryingsDefault i) : SV_Target
	{
		 float2 uv = i.texcoord;
		 if (stop == 1)return tex2D(_MainTex, uv);
		 if (_FadeMultiplier > 0)
		 {
			 float alpha_Mask = step(0.0001, tex2D(_Mask, uv).r);
			 Fade *= alpha_Mask;
		 }
		 float time = _Time.x * Speed;
		 float2 t = uv + (float2(sin(time), cos(time)) - time * 2.0) * 0.4;
		 float size = 32.2;
		 float2 tt = frac((t) * 0.5) * size;
		 float4 col = float4(0.0, 0.0, 0.0, 0.0);
		 float2 off = voronoiNoize(tt * Size1 + 90).rg;

		 col.r = tex2D(_MainTex, clamp(uv + (1 - off + 0 * rgb_split) * Strength, 0.0, 1.0)).r;//ge
		 col.g = tex2D(_MainTex, clamp(uv + (1 - off + 1 * rgb_split) * Strength, 0.0, 1.0)).g;//de
		 col.b = tex2D(_MainTex, clamp(uv + (1 - off + 2 * rgb_split) * Strength, 0.0, 1.0)).b;//fe
		 col.a = tex2D(_MainTex, clamp(uv + (1 - off + 3 * rgb_split) * Strength, 0.0, 1.0)).a;//ee
		 float timeS = floor(_Time.x * 228);
		 float temp_rand = clamp(rand(float2(timeS, timeS)), 0.001, 1);
		 float4 col1 = tex2D(_MainTex, uv);
		 if (temp_rand > randAmount) {
			 return lerp(col1, col, Fade);
		 }
		 else {
			 return col1;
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