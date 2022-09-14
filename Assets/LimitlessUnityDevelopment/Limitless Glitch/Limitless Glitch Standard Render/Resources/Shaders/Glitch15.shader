Shader "LimitlessGlitch/Glitch15"
{
	HLSLINCLUDE

	#include "Packages/com.unity.postprocessing/PostProcessing/Shaders/StdLib.hlsl"
		uniform sampler2D _Mask;
	uniform float _FadeMultiplier;
	uniform sampler2D _MainTex;

	float interlaceIntesnsity = 0.01;
	float dropoutIntensity = 0.1;
	float rand(float n) { return frac(sin(n) * 43758.5453123); }

	float noise(float p) {
		float fl = floor(p);
		float fc = frac(p);
		return lerp(rand(fl), rand(fl + 1.0), fc);
	}

	float blockyNoise(float2 uv, float threshold, float scale, float seed)
	{
		float scroll = floor(_Time.x + sin(11.0 * _Time.x) + sin(_Time.x)) * 0.77;
		float2 noiseUV = uv.yy / scale + scroll;
		float noise2 = tex2D(_MainTex, noiseUV).r;
		float id = floor(noise2 * 20.0);
		id = noise(id + seed) - 0.5;
		if (abs(id) > threshold)
			id = 0.0;
		return id;
	}

	float4 Frag(VaryingsDefault i) : SV_Target
	{
		float rgbIntesnsity = 0.1 + 0.1 * sin(_Time.x * 3.7);
		float displaceIntesnsity = 0.2 + 0.3 * pow(sin(_Time.x * 1.2), 5.0);
		float2 uv = i.texcoord;
		float displace = blockyNoise(uv + float2(uv.y, 0.0), displaceIntesnsity, 25.0, 66.6);
		displace *= blockyNoise(uv.yx + float2(0.0, uv.x), displaceIntesnsity, 111.0, 13.7);
		uv.x += displace;
		float2 offs = 0.1 * float2(blockyNoise(uv.xy + float2(uv.y, 0.0), rgbIntesnsity, 65.0, 341.0), 0.0);
		float colr = tex2D(_MainTex, uv - offs).r;
		float colg = tex2D(_MainTex, uv).g;
		float colb = tex2D(_MainTex, uv + offs).b;
		float lines = frac(i.texcoord.y / 3.0);
		float4 mask = float4(3.0, 0.0, 0.0,0.0);
		if (lines > 0.333)
			mask = float4(0.0, 3.0, 0.0,0.0);
		if (lines > 0.666)
			mask = float4(0.0, 0.0, 3.0,3.0);
		float maskNoise = blockyNoise(uv, interlaceIntesnsity, 90.0, _Time.x) * max(displace, offs.x);
		if (_FadeMultiplier > 0)
		{
			float alpha_Mask = step(0.0001, tex2D(_Mask,uv).r);
			maskNoise *= alpha_Mask;
		}

		maskNoise = 1.0 - maskNoise;
		if (maskNoise == 1.0)
			mask = float4(1.0, 1.0, 1.0,1.0);
		float dropout = blockyNoise(uv, dropoutIntensity, 11.0, _Time.x) * blockyNoise(uv.yx, dropoutIntensity, 90.0, _Time.x);
		mask *= (1.0 - 5.0 * dropout);
		return float4(mask * float4(colr, colg, colb,(colr + colg + colb) / 3));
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