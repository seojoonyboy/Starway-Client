// Made with Amplify Shader Editor v1.9.1.5
// Available at the Unity Asset Store - http://u3d.as/y3X 
Shader "StarWay_FX/WAVE_02_alp"
{
	Properties
	{
		_INTEN("INTEN", Range( 1 , 10)) = 1
		_Color0("Color 0", Color) = (1,0.629899,0,0)
		_cloud_d2("cloud_d 2", 2D) = "white" {}
		_main_tex_tiling("main_tex_tiling", Vector) = (1,1,0,0)
		_Progrsess("Progrsess", Range( 0 , 1)) = 0
		_linemask1("line mask 1", 2D) = "white" {}
		_TextureSample0("Texture Sample 0", 2D) = "white" {}
		_wingcloud2("wing cloud 2", 2D) = "white" {}
		[Toggle]_particle_switch("particle_switch", Float) = 1
		_fx_l_loop_11("fx_l_loop_11", 2D) = "white" {}
		[HideInInspector] _texcoord( "", 2D ) = "white" {}
		[HideInInspector] __dirty( "", Int ) = 1
	}

	SubShader
	{
		Tags{ "RenderType" = "Transparent"  "Queue" = "Transparent+0" "IgnoreProjector" = "True" "IsEmissive" = "true"  }
		Cull Off
		CGINCLUDE
		#include "UnityShaderVariables.cginc"
		#include "UnityPBSLighting.cginc"
		#include "Lighting.cginc"
		#pragma target 3.0
		#undef TRANSFORM_TEX
		#define TRANSFORM_TEX(tex,name) float4(tex.xy * name##_ST.xy + name##_ST.zw, tex.z, tex.w)
		struct Input
		{
			float4 uv_texcoord;
			float4 vertexColor : COLOR;
		};

		uniform float4 _Color0;
		uniform sampler2D _TextureSample0;
		uniform sampler2D _wingcloud2;
		uniform float _INTEN;
		uniform float2 _main_tex_tiling;
		uniform float _particle_switch;
		uniform float _Progrsess;
		uniform sampler2D _cloud_d2;
		uniform sampler2D _linemask1;
		uniform float4 _linemask1_ST;
		uniform sampler2D _fx_l_loop_11;
		uniform float4 _fx_l_loop_11_ST;

		inline half4 LightingUnlit( SurfaceOutput s, half3 lightDir, half atten )
		{
			return half4 ( 0, 0, 0, s.Alpha );
		}

		void surf( Input i , inout SurfaceOutput o )
		{
			float2 panner32 = ( 1.0 * _Time.y * float2( 0,1 ) + i.uv_texcoord.xy);
			float2 panner25 = ( 1.0 * _Time.y * float2( 0,0.4 ) + ( i.uv_texcoord.xy + ( tex2D( _wingcloud2, panner32 ).r * 0.1 ) ));
			float4 tex2DNode22 = tex2D( _TextureSample0, panner25 );
			o.Emission = ( ( _Color0 * tex2DNode22.r * _INTEN ) * i.vertexColor ).rgb;
			float4 uvs_TexCoord2 = i.uv_texcoord;
			uvs_TexCoord2.xy = i.uv_texcoord.xy * _main_tex_tiling;
			float2 panner3 = ( 1.0 * _Time.y * float2( 0,0.25 ) + uvs_TexCoord2.xy);
			float lerpResult8 = lerp( pow( uvs_TexCoord2.y , (0.5 + ((( _particle_switch )?( uvs_TexCoord2.z ):( _Progrsess )) - 0.0) * (0.0 - 0.5) / (1.0 - 0.0)) ) , tex2D( _cloud_d2, panner3 ).r , 0.3262585);
			float ifLocalVar4 = 0;
			if( lerpResult8 <= 0.6941177 )
				ifLocalVar4 = 1.0;
			else
				ifLocalVar4 = 0.0;
			float lerpResult33 = lerp( ifLocalVar4 , pow( tex2DNode22.r , 4.0 ) , 0.2);
			float2 uv_linemask1 = i.uv_texcoord * _linemask1_ST.xy + _linemask1_ST.zw;
			float2 uv_fx_l_loop_11 = i.uv_texcoord * _fx_l_loop_11_ST.xy + _fx_l_loop_11_ST.zw;
			o.Alpha = ( i.vertexColor.a * ( ( ifLocalVar4 * lerpResult33 ) * ( tex2D( _linemask1, uv_linemask1 ) * tex2D( _fx_l_loop_11, uv_fx_l_loop_11 ) ) ) ).r;
		}

		ENDCG
		CGPROGRAM
		#pragma surface surf Unlit alpha:fade keepalpha fullforwardshadows 

		ENDCG
		Pass
		{
			Name "ShadowCaster"
			Tags{ "LightMode" = "ShadowCaster" }
			ZWrite On
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 3.0
			#pragma multi_compile_shadowcaster
			#pragma multi_compile UNITY_PASS_SHADOWCASTER
			#pragma skip_variants FOG_LINEAR FOG_EXP FOG_EXP2
			#include "HLSLSupport.cginc"
			#if ( SHADER_API_D3D11 || SHADER_API_GLCORE || SHADER_API_GLES || SHADER_API_GLES3 || SHADER_API_METAL || SHADER_API_VULKAN )
				#define CAN_SKIP_VPOS
			#endif
			#include "UnityCG.cginc"
			#include "Lighting.cginc"
			#include "UnityPBSLighting.cginc"
			sampler3D _DitherMaskLOD;
			struct v2f
			{
				V2F_SHADOW_CASTER;
				float4 customPack1 : TEXCOORD1;
				float3 worldPos : TEXCOORD2;
				half4 color : COLOR0;
				UNITY_VERTEX_INPUT_INSTANCE_ID
				UNITY_VERTEX_OUTPUT_STEREO
			};
			v2f vert( appdata_full v )
			{
				v2f o;
				UNITY_SETUP_INSTANCE_ID( v );
				UNITY_INITIALIZE_OUTPUT( v2f, o );
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO( o );
				UNITY_TRANSFER_INSTANCE_ID( v, o );
				Input customInputData;
				float3 worldPos = mul( unity_ObjectToWorld, v.vertex ).xyz;
				half3 worldNormal = UnityObjectToWorldNormal( v.normal );
				o.customPack1.xyzw = customInputData.uv_texcoord;
				o.customPack1.xyzw = v.texcoord;
				o.worldPos = worldPos;
				TRANSFER_SHADOW_CASTER_NORMALOFFSET( o )
				o.color = v.color;
				return o;
			}
			half4 frag( v2f IN
			#if !defined( CAN_SKIP_VPOS )
			, UNITY_VPOS_TYPE vpos : VPOS
			#endif
			) : SV_Target
			{
				UNITY_SETUP_INSTANCE_ID( IN );
				Input surfIN;
				UNITY_INITIALIZE_OUTPUT( Input, surfIN );
				surfIN.uv_texcoord = IN.customPack1.xyzw;
				float3 worldPos = IN.worldPos;
				half3 worldViewDir = normalize( UnityWorldSpaceViewDir( worldPos ) );
				surfIN.vertexColor = IN.color;
				SurfaceOutput o;
				UNITY_INITIALIZE_OUTPUT( SurfaceOutput, o )
				surf( surfIN, o );
				#if defined( CAN_SKIP_VPOS )
				float2 vpos = IN.pos;
				#endif
				half alphaRef = tex3D( _DitherMaskLOD, float3( vpos.xy * 0.25, o.Alpha * 0.9375 ) ).a;
				clip( alphaRef - 0.01 );
				SHADOW_CASTER_FRAGMENT( IN )
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
	CustomEditor "ASEMaterialInspector"
}
/*ASEBEGIN
Version=19105
Node;AmplifyShaderEditor.TextureCoordinatesNode;31;-847.6472,1202.601;Inherit;False;0;-1;2;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT2;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.CommentaryNode;14;-1610.075,-687.3961;Inherit;False;352;165;111;1;13;;1,1,1,1;0;0
Node;AmplifyShaderEditor.Vector2Node;19;-1295.24,-20.05689;Float;False;Property;_main_tex_tiling;main_tex_tiling;3;0;Create;True;0;0;0;False;0;False;1,1;1,1;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.PannerNode;32;-584.5793,1216.092;Inherit;False;3;0;FLOAT2;0,0;False;2;FLOAT2;0,1;False;1;FLOAT;1;False;1;FLOAT2;0
Node;AmplifyShaderEditor.SamplerNode;28;-363.67,1180.678;Inherit;True;Property;_wingcloud2;wing cloud 2;7;0;Create;True;0;0;0;False;0;False;-1;None;ca613ca83f91a044a84d653d4ac54800;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.RangedFloatNode;30;-38.20758,1374.606;Float;False;Constant;_Float4;Float 4;7;0;Create;True;0;0;0;False;0;False;0.1;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.TextureCoordinatesNode;2;-1036.54,-122.9216;Inherit;True;0;-1;4;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT4;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.RangedFloatNode;13;-1560.075,-637.3961;Float;False;Property;_Progrsess;Progrsess;4;0;Create;True;0;0;0;False;0;False;0;0;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.TextureCoordinatesNode;24;-357.3877,879.0793;Inherit;False;0;-1;2;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT2;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;29;-23.03064,1238.013;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.ToggleSwitchNode;37;-1313.8,-462.1437;Float;False;Property;_particle_switch;particle_switch;8;0;Create;True;0;0;0;False;0;False;1;True;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.TFHCRemapNode;12;-963.5333,-470.3627;Inherit;False;5;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;1;False;3;FLOAT;0.5;False;4;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleAddOpNode;27;-97.22919,953.0224;Inherit;False;2;2;0;FLOAT2;0,0;False;1;FLOAT;0;False;1;FLOAT2;0
Node;AmplifyShaderEditor.SamplerNode;1;-538.6646,-190.8793;Inherit;True;Property;_cloud_d2;cloud_d 2;2;0;Create;True;0;0;0;False;0;False;-1;None;7e032a0c6637ab54d9dcb9e215a6aa04;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.PowerNode;10;-573.0665,-451.7842;Inherit;True;False;2;0;FLOAT;0;False;1;FLOAT;1;False;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;9;-189.0087,-112.7124;Float;False;Constant;_Float3;Float 3;2;0;Create;True;0;0;0;False;0;False;0.3262585;0;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.LerpOp;8;-123.2633,-363.0639;Inherit;True;3;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;5;-449.6862,170.1382;Float;False;Constant;_Float0;Float 0;2;0;Create;True;0;0;0;False;0;False;0.6941177;0;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.SamplerNode;22;343.8195,854.8436;Inherit;True;Property;_TextureSample0;Texture Sample 0;6;0;Create;True;0;0;0;False;0;False;-1;None;5ea3c7c15bdfef44fb9a69b488ede993;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.RangedFloatNode;6;-324.6862,253.1382;Float;False;Constant;_Float1;Float 1;2;0;Create;True;0;0;0;False;0;False;0;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;7;-315.6862,333.1382;Float;False;Constant;_Float2;Float 2;2;0;Create;True;0;0;0;False;0;False;1;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.PowerNode;26;671.0132,862.4539;Inherit;True;False;2;0;FLOAT;0;False;1;FLOAT;4;False;1;FLOAT;0
Node;AmplifyShaderEditor.ConditionalIfNode;4;189.6611,147.9585;Inherit;True;False;5;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;0;False;3;FLOAT;0;False;4;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;34;437.3383,659.6013;Float;False;Constant;_Float5;Float 5;7;0;Create;True;0;0;0;False;0;False;0.2;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.SamplerNode;42;62.97751,619.9995;Inherit;True;Property;_fx_l_loop_11;fx_l_loop_11;9;0;Create;True;0;0;0;False;0;False;-1;None;e515976a3c77da847bbeb8c979a9b998;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.LerpOp;33;723.0328,539.7759;Inherit;True;3;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SamplerNode;20;16.94551,413.0093;Inherit;True;Property;_linemask1;line mask 1;5;0;Create;True;0;0;0;False;0;False;-1;None;11f676603744a1349847b43b71d248ac;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;35;543.2039,167.0974;Inherit;True;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;40;766.1764,-473.9692;Float;False;Property;_INTEN;INTEN;0;0;Create;True;0;0;0;False;0;False;1;3.96;1;10;0;1;FLOAT;0
Node;AmplifyShaderEditor.ColorNode;15;440.2473,-538.3897;Float;False;Property;_Color0;Color 0;1;0;Create;True;0;0;0;False;0;False;1,0.629899,0,0;0.1226415,0.05829057,0,0;True;0;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;41;346.1682,527.8669;Inherit;False;2;2;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;21;807.885,286.0279;Inherit;False;2;2;0;FLOAT;0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.VertexColorNode;16;646.1105,-27.64991;Inherit;False;0;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;39;655.8532,-310.9305;Inherit;True;3;3;0;COLOR;0,0,0,0;False;1;FLOAT;0;False;2;FLOAT;0;False;1;COLOR;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;17;851.1255,-60.3833;Inherit;False;2;2;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;18;871.7994,141.1854;Inherit;False;2;2;0;FLOAT;0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.StandardSurfaceOutputNode;0;1130.275,-148.4857;Float;False;True;-1;2;ASEMaterialInspector;0;0;Unlit;StarWay_FX/WAVE_02_alp;False;False;False;False;False;False;False;False;False;False;False;False;False;False;True;False;False;False;False;False;False;Off;2;False;;0;False;;False;0;False;;0;False;;False;0;Transparent;0.5;True;True;0;False;Transparent;;Transparent;All;12;all;True;True;True;True;0;False;;False;0;False;;255;False;;255;False;;0;False;;0;False;;0;False;;0;False;;0;False;;0;False;;0;False;;0;False;;False;2;15;10;25;False;0.5;True;2;5;False;;10;False;;0;0;False;;0;False;;0;False;;0;False;;0;False;0;0,0,0,0;VertexOffset;True;False;Cylindrical;False;True;Relative;0;;-1;-1;-1;-1;0;False;0;0;False;;-1;0;False;;0;0;0;False;0.1;False;;0;False;;False;15;0;FLOAT3;0,0,0;False;1;FLOAT3;0,0,0;False;2;FLOAT3;0,0,0;False;3;FLOAT;0;False;4;FLOAT;0;False;6;FLOAT3;0,0,0;False;7;FLOAT3;0,0,0;False;8;FLOAT;0;False;9;FLOAT;0;False;10;FLOAT;0;False;13;FLOAT3;0,0,0;False;11;FLOAT3;0,0,0;False;12;FLOAT3;0,0,0;False;14;FLOAT4;0,0,0,0;False;15;FLOAT3;0,0,0;False;0
Node;AmplifyShaderEditor.PannerNode;3;-735.7067,-161.7427;Inherit;False;3;0;FLOAT2;0,0;False;2;FLOAT2;0,0.25;False;1;FLOAT;1;False;1;FLOAT2;0
Node;AmplifyShaderEditor.PannerNode;25;79.04931,890.311;Inherit;False;3;0;FLOAT2;0,0;False;2;FLOAT2;0,0.4;False;1;FLOAT;1;False;1;FLOAT2;0
WireConnection;32;0;31;0
WireConnection;28;1;32;0
WireConnection;2;0;19;0
WireConnection;29;0;28;1
WireConnection;29;1;30;0
WireConnection;37;0;13;0
WireConnection;37;1;2;3
WireConnection;12;0;37;0
WireConnection;27;0;24;0
WireConnection;27;1;29;0
WireConnection;1;1;3;0
WireConnection;10;0;2;2
WireConnection;10;1;12;0
WireConnection;8;0;10;0
WireConnection;8;1;1;1
WireConnection;8;2;9;0
WireConnection;22;1;25;0
WireConnection;26;0;22;1
WireConnection;4;0;8;0
WireConnection;4;1;5;0
WireConnection;4;2;6;0
WireConnection;4;3;7;0
WireConnection;4;4;7;0
WireConnection;33;0;4;0
WireConnection;33;1;26;0
WireConnection;33;2;34;0
WireConnection;35;0;4;0
WireConnection;35;1;33;0
WireConnection;41;0;20;0
WireConnection;41;1;42;0
WireConnection;21;0;35;0
WireConnection;21;1;41;0
WireConnection;39;0;15;0
WireConnection;39;1;22;1
WireConnection;39;2;40;0
WireConnection;17;0;39;0
WireConnection;17;1;16;0
WireConnection;18;0;16;4
WireConnection;18;1;21;0
WireConnection;0;2;17;0
WireConnection;0;9;18;0
WireConnection;3;0;2;0
WireConnection;25;0;27;0
ASEEND*/
//CHKSM=B617596E4BE002F55306146C6C3BF5CD7CA6C0DF