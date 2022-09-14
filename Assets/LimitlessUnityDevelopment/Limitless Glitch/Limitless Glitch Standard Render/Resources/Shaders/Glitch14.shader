Shader "LimitlessGlitch/Glitch14"
{
	HLSLINCLUDE

	#include "Packages/com.unity.postprocessing/PostProcessing/Shaders/StdLib.hlsl"
		uniform sampler2D _Mask;
	uniform float _FadeMultiplier;
	uniform sampler2D _MainTex;
	float amount;
	float speed;

	#define SIN01(a) (sin(a)*0.5 + 0.5)

	float3 rgb2hsv(float3 c)
	{
		float4 K = float4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
		float4 p = lerp(float4(c.bg, K.wz), float4(c.gb, K.xy), step(c.b, c.g));
		float4 q = lerp(float4(p.xyw, c.r), float4(c.r, p.yzx), step(p.x, c.r));

		float d = q.x - min(q.w, q.y);
		float e = 1.0e-10;
		return float3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
	}

	float4 Frag(VaryingsDefault i) : SV_Target
	{
		float2 uv = i.texcoord;
		if (_FadeMultiplier > 0)
		{
			float alpha_Mask = step(0.0001, tex2D(_Mask, uv).r);
			amount *= alpha_Mask;
		}

		float3 hsv = rgb2hsv(tex2D(_MainTex, uv).rgb);
		float angle = hsv.x + atan2(uv.y, uv.x) + _Time.x * speed;
		float2x2 RotationMatrix = float2x2(cos(angle), -sin(angle), sin(angle), cos(angle));
		float4 col = tex2D(_MainTex, uv + mul(RotationMatrix , float2(log(max(SIN01(_Time.x * 0.7) - 0.2, 0.) * amount + 1.), 0)) * hsv.y);
		return float4(col);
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