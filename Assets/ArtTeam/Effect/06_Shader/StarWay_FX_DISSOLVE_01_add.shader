// Made with Amplify Shader Editor v1.9.1.5
// Available at the Unity Asset Store - http://u3d.as/y3X 
Shader "StarWy_FX/DISSOLVE_01_add"
{
	Properties
	{
		_Main_tex("Main_tex", 2D) = "white" {}
		_Main_intensity("Main_intensity", Float) = 2
		_Main_Color1("Main_Color 1", Color) = (0,0,0,0)
		_Main_Color_3vec("Main_Color_3vec", Vector) = (1.65,1.55,0.88,0)
		_Dissolve_tex_01("Dissolve_tex_01", 2D) = "white" {}
		_Dissolving("Dissolving", Range( 0 , 1)) = 0.5341348
		[Toggle]_ToggleSwitch3("Toggle Switch3", Float) = 0
		_Dissolve_tex_tiling("Dissolve_tex_tiling", Vector) = (1,1,0,0)
		[HideInInspector] _texcoord( "", 2D ) = "white" {}
		[HideInInspector] __dirty( "", Int ) = 1
	}

	SubShader
	{
		Tags{ "RenderType" = "Transparent"  "Queue" = "Transparent+0" "IsEmissive" = "true"  }
		Cull Back
		ZWrite Off
		Blend SrcAlpha One , SrcAlpha One
		
		CGPROGRAM
		#include "UnityShaderVariables.cginc"
		#pragma target 3.0
		#pragma surface surf Unlit keepalpha addshadow fullforwardshadows 
		#undef TRANSFORM_TEX
		#define TRANSFORM_TEX(tex,name) float4(tex.xy * name##_ST.xy + name##_ST.zw, tex.z, tex.w)
		struct Input
		{
			float4 uv_texcoord;
			float4 vertexColor : COLOR;
		};

		uniform float3 _Main_Color_3vec;
		uniform sampler2D _Main_tex;
		uniform sampler2D _Dissolve_tex_01;
		uniform float2 _Dissolve_tex_tiling;
		uniform float _ToggleSwitch3;
		uniform float _Dissolving;
		uniform float4 _Main_Color1;
		uniform float _Main_intensity;

		inline half4 LightingUnlit( SurfaceOutput s, half3 lightDir, half atten )
		{
			return half4 ( 0, 0, 0, s.Alpha );
		}

		void surf( Input i , inout SurfaceOutput o )
		{
			float2 panner24 = ( 1.0 * _Time.y * float2( 0,0 ) + i.uv_texcoord.xy);
			float4 uvs_TexCoord55 = i.uv_texcoord;
			uvs_TexCoord55.xy = i.uv_texcoord.xy * _Dissolve_tex_tiling;
			float ifLocalVar61 = 0;
			if( tex2D( _Dissolve_tex_01, uvs_TexCoord55.xy ).r <= (( _ToggleSwitch3 )?( uvs_TexCoord55.z ):( _Dissolving )) )
				ifLocalVar61 = 0.0;
			else
				ifLocalVar61 = 1.0;
			float4 temp_output_26_0 = ( pow( tex2D( _Main_tex, panner24 ) , 1.5 ) * ifLocalVar61 );
			o.Emission = ( ( float4( _Main_Color_3vec , 0.0 ) * temp_output_26_0 * _Main_Color1 ) * i.vertexColor * _Main_intensity ).rgb;
			o.Alpha = 1;
		}

		ENDCG
	}
	Fallback "Diffuse"
	CustomEditor "ASEMaterialInspector"
}
/*ASEBEGIN
Version=19105
Node;AmplifyShaderEditor.TextureCoordinatesNode;23;-699.7552,-739.1948;Inherit;False;0;-1;2;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT2;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.PannerNode;24;-495.0977,-736.3446;Inherit;False;3;0;FLOAT2;0,0;False;2;FLOAT2;0,0;False;1;FLOAT;1;False;1;FLOAT2;0
Node;AmplifyShaderEditor.RangedFloatNode;56;-1648.766,-506.8466;Float;True;Property;_Dissolving;Dissolving;7;0;Create;True;0;0;0;False;0;False;0.5341348;0;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.SamplerNode;58;-1327.468,-735.9952;Inherit;True;Property;_Dissolve_tex_01;Dissolve_tex_01;5;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.RangedFloatNode;60;-1266.338,-331.5913;Float;False;Constant;_Float11;Float 11;2;0;Create;True;0;0;0;False;0;False;0;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.SamplerNode;22;-314.7117,-737.6766;Inherit;True;Property;_Main_tex;Main_tex;1;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.ToggleSwitchNode;59;-1324.427,-511.8034;Float;False;Property;_ToggleSwitch3;Toggle Switch3;9;0;Create;True;0;0;0;False;0;False;0;True;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;57;-1266.287,-411.9917;Float;False;Constant;_Float10;Float 10;2;0;Create;True;0;0;0;False;0;False;1;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.ConditionalIfNode;61;-1051.756,-560.4693;Inherit;True;False;5;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;0;False;3;FLOAT;0;False;4;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.PowerNode;29;-128.4977,-493.4402;Inherit;True;False;2;0;COLOR;0,0,0,0;False;1;FLOAT;1.5;False;1;COLOR;0
Node;AmplifyShaderEditor.Vector3Node;28;141.7388,-725.1989;Float;False;Property;_Main_Color_3vec;Main_Color_3vec;4;0;Create;True;0;0;0;False;0;False;1.65,1.55,0.88;1.65,1.55,0.88;0;4;FLOAT3;0;FLOAT;1;FLOAT;2;FLOAT;3
Node;AmplifyShaderEditor.ColorNode;70;143.4178,-558.2021;Float;False;Property;_Main_Color1;Main_Color 1;3;0;Create;True;0;0;0;False;0;False;0,0,0,0;0,0,0,0;True;0;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.VertexColorNode;18;330.7173,-101.4919;Inherit;False;0;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;27;367.1584,-610.1319;Inherit;False;3;3;0;FLOAT3;0,0,0;False;1;COLOR;0,0,0,0;False;2;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.RangedFloatNode;30;326.0812,-820.5459;Float;False;Property;_Main_intensity;Main_intensity;2;0;Create;True;0;0;0;False;0;False;2;2;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;15;534.9574,-430.9625;Inherit;True;3;3;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;2;FLOAT;0;False;1;COLOR;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;19;552.2114,106.4936;Inherit;False;2;2;0;FLOAT;0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.StandardSurfaceOutputNode;0;766.6925,-241.3839;Float;False;True;-1;2;ASEMaterialInspector;0;0;Unlit;StarWy_FX/DISSOLVE_01_add;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;Back;2;False;;0;False;;False;0;False;;0;False;;False;0;Custom;0.5;True;True;0;True;Transparent;;Transparent;All;12;all;True;True;True;True;0;False;;False;0;False;;255;False;;255;False;;0;False;;0;False;;0;False;;0;False;;0;False;;0;False;;0;False;;0;False;;False;2;15;10;25;False;0.5;True;8;5;False;;1;False;;8;5;False;;1;False;;0;False;;0;False;;0;False;0;0,0,0,0;VertexOffset;True;False;Cylindrical;False;True;Relative;0;;0;-1;-1;-1;0;False;0;0;False;;-1;0;False;;0;0;0;False;0.1;False;;0;False;;False;15;0;FLOAT3;0,0,0;False;1;FLOAT3;0,0,0;False;2;FLOAT3;0,0,0;False;3;FLOAT;0;False;4;FLOAT;0;False;6;FLOAT3;0,0,0;False;7;FLOAT3;0,0,0;False;8;FLOAT;0;False;9;FLOAT;0;False;10;FLOAT;0;False;13;FLOAT3;0,0,0;False;11;FLOAT3;0,0,0;False;12;FLOAT3;0,0,0;False;14;FLOAT4;0,0,0,0;False;15;FLOAT3;0,0,0;False;0
Node;AmplifyShaderEditor.TextureCoordinatesNode;55;-1653.514,-814.657;Inherit;True;0;-1;4;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT4;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.Vector2Node;71;-1896.233,-810.9476;Inherit;False;Property;_Dissolve_tex_tiling;Dissolve_tex_tiling;11;0;Create;True;0;0;0;False;0;False;1,1;1,1;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;26;33.93444,-196.5792;Inherit;True;2;2;0;COLOR;0,0,0,0;False;1;FLOAT;0;False;1;COLOR;0
Node;AmplifyShaderEditor.TextureCoordinatesNode;20;-1257.224,-211.021;Inherit;True;0;-1;4;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT4;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.RangedFloatNode;10;-1256.131,77.74043;Float;True;Property;_Prograss;Prograss;8;0;Create;True;0;0;0;False;0;False;0.5341348;0;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.SamplerNode;1;-921.8347,-175.4083;Inherit;True;Property;_Dissolve_tex_02;Dissolve_tex_02;6;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.RangedFloatNode;17;-860.7047,229.9958;Float;False;Constant;_Float2;Float 2;2;0;Create;True;0;0;0;False;0;False;0;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.ToggleSwitchNode;21;-918.7937,49.78366;Float;False;Property;_particle_on;particle_on;10;0;Create;True;0;0;0;False;0;False;1;True;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;16;-860.6547,149.5954;Float;False;Constant;_Float1;Float 1;2;0;Create;True;0;0;0;False;0;False;1;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.ConditionalIfNode;2;-646.1233,1.117728;Inherit;True;False;5;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;0;False;3;FLOAT;0;False;4;FLOAT;0;False;1;FLOAT;0
WireConnection;24;0;23;0
WireConnection;58;1;55;0
WireConnection;22;1;24;0
WireConnection;59;0;56;0
WireConnection;59;1;55;3
WireConnection;61;0;58;1
WireConnection;61;1;59;0
WireConnection;61;2;57;0
WireConnection;61;3;60;0
WireConnection;61;4;60;0
WireConnection;29;0;22;0
WireConnection;27;0;28;0
WireConnection;27;1;26;0
WireConnection;27;2;70;0
WireConnection;15;0;27;0
WireConnection;15;1;18;0
WireConnection;15;2;30;0
WireConnection;19;0;18;4
WireConnection;19;1;26;0
WireConnection;0;2;15;0
WireConnection;55;0;71;0
WireConnection;26;0;29;0
WireConnection;26;1;61;0
WireConnection;1;1;20;0
WireConnection;21;0;10;0
WireConnection;21;1;20;3
WireConnection;2;0;1;1
WireConnection;2;1;21;0
WireConnection;2;2;16;0
WireConnection;2;3;17;0
WireConnection;2;4;17;0
ASEEND*/
//CHKSM=F3D05BAE9B3328DA8A3A93876C70D993923F22D3