// Made with Amplify Shader Editor v1.9.1.5
// Available at the Unity Asset Store - http://u3d.as/y3X 
Shader "StarWay_FX_Gauge/01"
{
	Properties
	{
		_main_wave_tex("main_wave_tex", 2D) = "white" {}
		_main_wave_tex_tiling("main_wave_tex_tiling", Vector) = (1,1,0,0)
		_main_wave_tex_panning("main_wave_tex_panning", Vector) = (0,0,0,0)
		_main_wave_high("main_wave_high", Range( 0.3 , 1)) = 0.3
		_main_wave_power("main_wave_power", Range( 0 , 1)) = 0.3
		_main_mask("main_mask", 2D) = "white" {}
		_mian_img_tex("mian_img_tex", 2D) = "white" {}
		_sub_wave_tex("sub_wave_tex", 2D) = "white" {}
		_sub_wave_tex_panning("sub_wave_tex_panning", Vector) = (0,0,0,0)
		_sub_wave_power("sub_wave_power", Float) = 0.01
		_lerp("lerp", Float) = 0.2
		[Toggle]_particle_switch("particle_switch", Float) = 0
		_Progrsess("Progrsess", Range( 0 , 1)) = 0
		[HideInInspector] _texcoord( "", 2D ) = "white" {}
		[HideInInspector] __dirty( "", Int ) = 1
	}

	SubShader
	{
		Tags{ "RenderType" = "Transparent"  "Queue" = "Transparent+0" "IsEmissive" = "true"  }
		Cull Off
		ZWrite Off
		Blend SrcAlpha OneMinusSrcAlpha , SrcAlpha OneMinusSrcAlpha
		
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

		uniform sampler2D _mian_img_tex;
		uniform sampler2D _sub_wave_tex;
		uniform float2 _sub_wave_tex_panning;
		uniform float _sub_wave_power;
		uniform float2 _main_wave_tex_tiling;
		uniform float _particle_switch;
		uniform float _Progrsess;
		uniform sampler2D _main_wave_tex;
		uniform float2 _main_wave_tex_panning;
		uniform float _main_wave_power;
		uniform float _main_wave_high;
		uniform float _lerp;
		uniform sampler2D _main_mask;
		uniform float4 _main_mask_ST;

		inline half4 LightingUnlit( SurfaceOutput s, half3 lightDir, half atten )
		{
			return half4 ( 0, 0, 0, s.Alpha );
		}

		void surf( Input i , inout SurfaceOutput o )
		{
			float2 panner32 = ( 1.0 * _Time.y * _sub_wave_tex_panning + i.uv_texcoord.xy);
			float4 tex2DNode22 = tex2D( _mian_img_tex, ( i.uv_texcoord.xy + ( tex2D( _sub_wave_tex, panner32 ).r * _sub_wave_power ) ) );
			o.Emission = ( tex2DNode22 * i.vertexColor ).rgb;
			float4 uvs_TexCoord2 = i.uv_texcoord;
			uvs_TexCoord2.xy = i.uv_texcoord.xy * _main_wave_tex_tiling;
			float2 panner3 = ( 1.0 * _Time.y * _main_wave_tex_panning + uvs_TexCoord2.xy);
			float lerpResult8 = lerp( pow( uvs_TexCoord2.y , (0.5 + ((( _particle_switch )?( uvs_TexCoord2.z ):( _Progrsess )) - 0.0) * (0.0 - 0.5) / (1.0 - 0.0)) ) , tex2D( _main_wave_tex, panner3 ).r , _main_wave_power);
			float ifLocalVar4 = 0;
			if( lerpResult8 <= _main_wave_high )
				ifLocalVar4 = 1.0;
			else
				ifLocalVar4 = 0.0;
			float lerpResult33 = lerp( ifLocalVar4 , pow( tex2DNode22.r , 4.0 ) , _lerp);
			float2 uv_main_mask = i.uv_texcoord * _main_mask_ST.xy + _main_mask_ST.zw;
			o.Alpha = ( i.vertexColor.a * ( ( ifLocalVar4 * lerpResult33 ) * tex2D( _main_mask, uv_main_mask ) ) ).r;
		}

		ENDCG
		CGPROGRAM
		#pragma surface surf Unlit keepalpha fullforwardshadows 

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
Node;AmplifyShaderEditor.Vector2Node;46;-666.1817,955.827;Float;False;Property;_sub_wave_tex_panning;sub_wave_tex_panning;9;0;Create;True;0;0;0;False;0;False;0,0;1.11,0;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.TextureCoordinatesNode;31;-780.3299,795.4196;Inherit;False;0;-1;2;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT2;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.PannerNode;32;-441.262,865.9107;Inherit;False;3;0;FLOAT2;0,0;False;2;FLOAT2;0.5,-0.3;False;1;FLOAT;1;False;1;FLOAT2;0
Node;AmplifyShaderEditor.SamplerNode;28;-260.3527,880.4966;Inherit;True;Property;_sub_wave_tex;sub_wave_tex;8;0;Create;True;0;0;0;False;0;False;-1;None;7e032a0c6637ab54d9dcb9e215a6aa04;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.RangedFloatNode;30;-238.0903,1129.225;Float;False;Property;_sub_wave_power;sub_wave_power;10;0;Create;True;0;0;0;False;0;False;0.01;0.02;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.CommentaryNode;14;-1610.075,-687.3961;Inherit;False;352;165;111;1;13;;1,1,1,1;0;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;29;62.58668,998.7315;Inherit;True;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.TextureCoordinatesNode;24;-135.0704,731.8979;Inherit;False;0;-1;2;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT2;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.ToggleSwitchNode;37;-1238.8,-456.1437;Float;False;Property;_particle_switch;particle_switch;12;0;Create;True;0;0;0;False;0;False;0;True;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleAddOpNode;27;173.7708,813.0224;Inherit;False;2;2;0;FLOAT2;0,0;False;1;FLOAT;0;False;1;FLOAT2;0
Node;AmplifyShaderEditor.SamplerNode;22;343.8195,854.8436;Inherit;True;Property;_mian_img_tex;mian_img_tex;7;0;Create;True;0;0;0;False;0;False;-1;None;8bb470287375db242a849dd61ea501a3;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.PowerNode;26;671.0132,862.4539;Inherit;True;False;2;0;FLOAT;0;False;1;FLOAT;4;False;1;FLOAT;0
Node;AmplifyShaderEditor.WireNode;45;882.4423,815.5103;Inherit;False;1;0;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;34;104.1016,628.1478;Float;False;Property;_lerp;lerp;11;0;Create;True;0;0;0;False;0;False;0.2;0.2;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.WireNode;44;285.4423,655.5103;Inherit;False;1;0;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;35;543.2039,167.0974;Inherit;True;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SamplerNode;20;-30.84256,370.1673;Inherit;True;Property;_main_mask;main_mask;6;0;Create;True;0;0;0;False;0;False;-1;None;17897da4097018043aef32e612fa4c3e;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.VertexColorNode;16;875.9447,335.0874;Inherit;False;0;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.StandardSurfaceOutputNode;0;1399.109,238.9516;Float;False;True;-1;2;ASEMaterialInspector;0;0;Unlit;StarWay_FX_Gauge/01;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;Off;2;False;;0;False;;False;0;False;;0;False;;False;0;Custom;0.5;True;True;0;True;Transparent;;Transparent;All;12;all;True;True;True;True;0;False;;False;0;False;;255;False;;255;False;;0;False;;0;False;;0;False;;0;False;;0;False;;0;False;;0;False;;0;False;;False;2;15;10;25;False;0.5;True;2;5;False;;10;False;;2;5;False;;10;False;;0;False;;0;False;;0;False;0;0,0,0,0;VertexOffset;True;False;Cylindrical;False;True;Relative;0;;0;-1;-1;-1;0;False;0;0;False;;-1;0;False;;0;0;0;False;0.1;False;;0;False;;False;15;0;FLOAT3;0,0,0;False;1;FLOAT3;0,0,0;False;2;FLOAT3;0,0,0;False;3;FLOAT;0;False;4;FLOAT;0;False;6;FLOAT3;0,0,0;False;7;FLOAT3;0,0,0;False;8;FLOAT;0;False;9;FLOAT;0;False;10;FLOAT;0;False;13;FLOAT3;0,0,0;False;11;FLOAT3;0,0,0;False;12;FLOAT3;0,0,0;False;14;FLOAT4;0,0,0,0;False;15;FLOAT3;0,0,0;False;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;21;956.1398,705.0935;Inherit;True;2;2;0;FLOAT;0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;17;1087.959,183.054;Inherit;True;2;2;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;18;1120.866,504.8624;Inherit;True;2;2;0;FLOAT;0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.LerpOp;33;321.9902,444.9795;Inherit;True;3;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.LerpOp;8;-67.36333,-370.8639;Inherit;True;3;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.PowerNode;10;-573.0665,-451.7842;Inherit;True;False;2;0;FLOAT;0;False;1;FLOAT;1;False;1;FLOAT;0
Node;AmplifyShaderEditor.TFHCRemapNode;12;-953.4733,-494.2553;Inherit;True;5;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;1;False;3;FLOAT;0.5;False;4;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;9;-189.0087,-112.7124;Float;False;Property;_main_wave_power;main_wave_power;5;0;Create;True;0;0;0;False;0;False;0.3;0.117;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.PannerNode;3;-1175.021,53.88377;Inherit;False;3;0;FLOAT2;0,0;False;2;FLOAT2;0,1;False;1;FLOAT;1;False;1;FLOAT2;0
Node;AmplifyShaderEditor.SamplerNode;1;-977.9778,24.74714;Inherit;True;Property;_main_wave_tex;main_wave_tex;1;0;Create;True;0;0;0;False;0;False;-1;None;9773f5a9df5e4af4ebf5e081e8068dd9;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.Vector2Node;43;-1220.534,237.7135;Float;False;Property;_main_wave_tex_panning;main_wave_tex_panning;3;0;Create;True;0;0;0;False;0;False;0,0;0.51,0;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.TextureCoordinatesNode;2;-1484.657,73.84235;Inherit;True;0;-1;4;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT4;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.Vector2Node;19;-1762.485,122.2553;Float;False;Property;_main_wave_tex_tiling;main_wave_tex_tiling;2;0;Create;True;0;0;0;False;0;False;1,1;1,1;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.RangedFloatNode;13;-1567.057,-637.3961;Float;False;Property;_Progrsess;Progrsess;13;0;Create;True;0;0;0;False;0;False;0;0;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.ConditionalIfNode;4;155.681,119.3437;Inherit;True;False;5;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;0;False;3;FLOAT;0;False;4;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;6;-273.6862,202.1382;Float;False;Constant;_Float1;Float 1;2;0;Create;True;0;0;0;False;0;False;0;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;7;-256.6862,361.1382;Float;False;Constant;_Float2;Float 2;2;0;Create;True;0;0;0;False;0;False;1;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;47;-263.3623,282.5071;Inherit;False;Constant;_Float0;Float 0;14;0;Create;True;0;0;0;False;0;False;1;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;5;-419.6862,115.1382;Float;False;Property;_main_wave_high;main_wave_high;4;0;Create;True;0;0;0;False;0;False;0.3;0.641;0.3;1;0;1;FLOAT;0
WireConnection;32;0;31;0
WireConnection;32;2;46;0
WireConnection;28;1;32;0
WireConnection;29;0;28;1
WireConnection;29;1;30;0
WireConnection;37;0;13;0
WireConnection;37;1;2;3
WireConnection;27;0;24;0
WireConnection;27;1;29;0
WireConnection;22;1;27;0
WireConnection;26;0;22;1
WireConnection;45;0;26;0
WireConnection;44;0;45;0
WireConnection;35;0;4;0
WireConnection;35;1;33;0
WireConnection;0;2;17;0
WireConnection;0;9;18;0
WireConnection;21;0;35;0
WireConnection;21;1;20;0
WireConnection;17;0;22;0
WireConnection;17;1;16;0
WireConnection;18;0;16;4
WireConnection;18;1;21;0
WireConnection;33;0;4;0
WireConnection;33;1;44;0
WireConnection;33;2;34;0
WireConnection;8;0;10;0
WireConnection;8;1;1;1
WireConnection;8;2;9;0
WireConnection;10;0;2;2
WireConnection;10;1;12;0
WireConnection;12;0;37;0
WireConnection;3;0;2;0
WireConnection;3;2;43;0
WireConnection;1;1;3;0
WireConnection;2;0;19;0
WireConnection;4;0;8;0
WireConnection;4;1;5;0
WireConnection;4;2;6;0
WireConnection;4;3;7;0
WireConnection;4;4;7;0
ASEEND*/
//CHKSM=62C9B0624F94C2241A3CEB08BE46D47B81FCD529