Shader "Limitless/CustomTexture"
{
	HLSLINCLUDE
#include "Packages/com.unity.postprocessing/PostProcessing/Shaders/StdLib.hlsl"

uniform sampler2D _MainTex;
	sampler2D _CustomTex;
	half fade;
	half alpha;
half _slope; //0.2
half _thresh; //0.8
	float4 Frag(VaryingsDefault i) : SV_Target
	{
		float4 col = tex2D(_MainTex,i.texcoord);
		float4 col2 = tex2D(_CustomTex,i.texcoord);


float4 val = ceil(saturate(col2.g - col2.r - _thresh)) * ceil(saturate(col2.g - col2.b - _thresh));
return lerp(col, col2, col2.a);


		return lerp(col, col2, col2.a);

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