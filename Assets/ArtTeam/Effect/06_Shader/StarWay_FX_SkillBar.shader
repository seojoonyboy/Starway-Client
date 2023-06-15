// Made with Amplify Shader Editor v1.9.1.5
// Available at the Unity Asset Store - http://u3d.as/y3X 
Shader "StarWay_FX/SkillBar"
{
	Properties
	{
		_Tex_01_distort01("Tex_01_distort01", 2D) = "white" {}
		_Tex_01_distort01_Panner_xy("Tex_01_distort01_Panner_xy", Vector) = (0,0,0,0)
		_Tex_01_distort01_Panner_time("Tex_01_distort01_Panner_time", Float) = 0
		_Tex_01_distort01_Tiling("Tex_01_distort01_Tiling", Vector) = (1,1,0,0)
		_Tex_01_distort01_power("Tex_01_distort01_power", Float) = 0
		_Tex_01_distort02("Tex_01_distort02", 2D) = "white" {}
		_Tex_01_distort02_Panner_xy("Tex_01_distort02_Panner_xy", Vector) = (0,0,0,0)
		_Tex_01_distort02_Panner_time("Tex_01_distort02_Panner_time", Float) = 0
		_Tex_01_distort02_Tiling("Tex_01_distort02_Tiling", Vector) = (1,1,0,0)
		_Tex_01_distort02_power("Tex_01_distort02_power", Float) = 0
		_Tex_01("Tex_01", 2D) = "white" {}
		_Tex_01_Tiling("Tex_01_Tiling", Vector) = (1,1,0,0)
		_Tex_01_Panner_xy(" Tex_01_Panner_xy", Vector) = (0,0,0,0)
		_Tex_01_Panner_time(" Tex_01_Panner_time", Float) = 0
		_Tex_01_power(" Tex_01_power", Float) = 1
		_Tex_01_opacity(" Tex_01_opacity", Float) = 1
		_Tex_02("Tex_02", 2D) = "white" {}
		_Tex_02_Tiling("Tex_02_Tiling", Vector) = (1,1,0,0)
		_Tex_02_Panner_xy(" Tex_02_Panner_xy", Vector) = (0,0,0,0)
		_Tex_02_Panner_time(" Tex_02_Panner_time", Float) = 0
		_Tex_02_power(" Tex_02_power", Float) = 1
		_Tex_02_opacity(" Tex_02_opacity", Float) = 1
		_Tex_mask("Tex_mask", 2D) = "white" {}
		_Color0("Color 0", Color) = (0,0,0,0)
		_Color_3vec("Color_3vec", Vector) = (0,0,0,0)
		_Main_intensity("Main_intensity", Float) = 0
		[HideInInspector] _texcoord( "", 2D ) = "white" {}
		[HideInInspector] __dirty( "", Int ) = 1
	}

	SubShader
	{
		Tags{ "RenderType" = "Transparent"  "Queue" = "Transparent+0" "IsEmissive" = "true"  }
		Cull Off
		ZWrite Off
		Blend SrcAlpha One , SrcAlpha One
		
		CGINCLUDE
		#include "UnityShaderVariables.cginc"
		#include "UnityPBSLighting.cginc"
		#include "Lighting.cginc"
		#pragma target 3.0
		struct Input
		{
			float2 uv_texcoord;
			float4 vertexColor : COLOR;
		};

		uniform float _Main_intensity;
		uniform float4 _Color0;
		uniform float3 _Color_3vec;
		uniform sampler2D _Tex_01;
		uniform float _Tex_01_Panner_time;
		uniform float2 _Tex_01_Panner_xy;
		uniform float2 _Tex_01_Tiling;
		uniform sampler2D _Tex_01_distort01;
		uniform float _Tex_01_distort01_Panner_time;
		uniform float2 _Tex_01_distort01_Panner_xy;
		uniform float2 _Tex_01_distort01_Tiling;
		uniform float _Tex_01_distort01_power;
		uniform sampler2D _Tex_01_distort02;
		uniform float _Tex_01_distort02_Panner_time;
		uniform float2 _Tex_01_distort02_Panner_xy;
		uniform float2 _Tex_01_distort02_Tiling;
		uniform float _Tex_01_distort02_power;
		uniform float _Tex_01_power;
		uniform float _Tex_01_opacity;
		uniform sampler2D _Tex_02;
		uniform float _Tex_02_Panner_time;
		uniform float2 _Tex_02_Panner_xy;
		uniform float2 _Tex_02_Tiling;
		uniform float _Tex_02_power;
		uniform float _Tex_02_opacity;
		uniform sampler2D _Tex_mask;

		inline half4 LightingUnlit( SurfaceOutput s, half3 lightDir, half atten )
		{
			return half4 ( 0, 0, 0, s.Alpha );
		}

		void surf( Input i , inout SurfaceOutput o )
		{
			float mulTime48 = _Time.y * _Tex_01_Panner_time;
			float2 uv_TexCoord50 = i.uv_texcoord * _Tex_01_Tiling;
			float mulTime81 = _Time.y * _Tex_01_distort01_Panner_time;
			float2 uv_TexCoord77 = i.uv_texcoord * _Tex_01_distort01_Tiling;
			float2 panner82 = ( mulTime81 * _Tex_01_distort01_Panner_xy + uv_TexCoord77);
			float mulTime85 = _Time.y * _Tex_01_distort02_Panner_time;
			float2 uv_TexCoord78 = i.uv_texcoord * _Tex_01_distort02_Tiling;
			float2 panner86 = ( mulTime85 * _Tex_01_distort02_Panner_xy + uv_TexCoord78);
			float2 panner46 = ( mulTime48 * _Tex_01_Panner_xy + ( float4( uv_TexCoord50, 0.0 , 0.0 ) + ( ( tex2D( _Tex_01_distort01, panner82 ) * _Tex_01_distort01_power ) * ( tex2D( _Tex_01_distort02, panner86 ) * _Tex_01_distort02_power ) ) ).rg);
			float4 temp_cast_3 = (_Tex_01_power).xxxx;
			float mulTime52 = _Time.y * _Tex_02_Panner_time;
			float2 uv_TexCoord54 = i.uv_texcoord * _Tex_02_Tiling;
			float2 panner51 = ( mulTime52 * _Tex_02_Panner_xy + uv_TexCoord54);
			float4 temp_cast_4 = (_Tex_02_power).xxxx;
			float4 tex2DNode45 = tex2D( _Tex_mask, i.uv_texcoord );
			float4 temp_output_73_0 = ( ( pow( tex2D( _Tex_01, panner46 ) , temp_cast_3 ) * _Tex_01_opacity ) + ( pow( tex2D( _Tex_02, panner51 ) , temp_cast_4 ) * _Tex_02_opacity ) + tex2DNode45 );
			o.Emission = ( _Main_intensity * _Color0 * float4( _Color_3vec , 0.0 ) * ( temp_output_73_0 * i.vertexColor ) ).rgb;
			o.Alpha = ( i.vertexColor.a * ( temp_output_73_0 * tex2DNode45 ) ).r;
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
				float2 customPack1 : TEXCOORD1;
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
				o.customPack1.xy = customInputData.uv_texcoord;
				o.customPack1.xy = v.texcoord;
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
				surfIN.uv_texcoord = IN.customPack1.xy;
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
Node;AmplifyShaderEditor.VertexColorNode;65;701.4815,-100.6545;Inherit;False;0;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;67;729.4815,171.3455;Inherit;False;2;2;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;66;773.4815,-239.6545;Inherit;False;2;2;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.ColorNode;71;530.5799,-528.5115;Float;False;Property;_Color0;Color 0;24;0;Create;True;0;0;0;False;0;False;0,0,0,0;0,0,0,0;True;0;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.RangedFloatNode;70;584.5799,-610.5115;Float;False;Property;_Main_intensity;Main_intensity;26;0;Create;True;0;0;0;False;0;False;0;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.Vector3Node;69;509.5799,-338.5115;Float;False;Property;_Color_3vec;Color_3vec;25;0;Create;True;0;0;0;False;0;False;0,0,0;0,0,0;0;4;FLOAT3;0;FLOAT;1;FLOAT;2;FLOAT;3
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;72;933.5799,78.48853;Inherit;False;2;2;0;FLOAT;0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;68;917.5799,-413.5115;Inherit;False;4;4;0;FLOAT;0;False;1;COLOR;0,0,0,0;False;2;FLOAT3;0,0,0;False;3;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.StandardSurfaceOutputNode;0;1158.275,-161.4857;Float;False;True;-1;2;ASEMaterialInspector;0;0;Unlit;StarWay_FX/SkillBar;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;Off;2;False;;0;False;;False;0;False;;0;False;;False;0;Custom;0.5;True;True;0;True;Transparent;;Transparent;All;12;all;True;True;True;True;0;False;;False;0;False;;255;False;;255;False;;0;False;;0;False;;0;False;;0;False;;0;False;;0;False;;0;False;;0;False;;False;2;15;10;25;False;0.5;True;8;5;False;;1;False;;8;5;False;;1;False;;0;False;;0;False;;0;False;0;0,0,0,0;VertexOffset;True;False;Cylindrical;False;True;Relative;0;;0;-1;-1;-1;0;False;0;0;False;;-1;0;False;;0;0;0;False;0.1;False;;0;False;;False;15;0;FLOAT3;0,0,0;False;1;FLOAT3;0,0,0;False;2;FLOAT3;0,0,0;False;3;FLOAT;0;False;4;FLOAT;0;False;6;FLOAT3;0,0,0;False;7;FLOAT3;0,0,0;False;8;FLOAT;0;False;9;FLOAT;0;False;10;FLOAT;0;False;13;FLOAT3;0,0,0;False;11;FLOAT3;0,0,0;False;12;FLOAT3;0,0,0;False;14;FLOAT4;0,0,0,0;False;15;FLOAT3;0,0,0;False;0
Node;AmplifyShaderEditor.RangedFloatNode;53;-1180.358,134.6815;Float;False;Property;_Tex_02_Panner_time; Tex_02_Panner_time;20;0;Create;True;0;0;0;False;0;False;0;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.Vector2Node;74;-1242.904,-113.0693;Float;False;Property;_Tex_02_Tiling;Tex_02_Tiling;18;0;Create;True;0;0;0;False;0;False;1,1;0,0;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.Vector2Node;55;-1058.463,-17.7499;Float;False;Property;_Tex_02_Panner_xy; Tex_02_Panner_xy;19;0;Create;True;0;0;0;False;0;False;0,0;0,0;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.SimpleTimeNode;52;-958.3575,135.6815;Inherit;False;1;0;FLOAT;1;False;1;FLOAT;0
Node;AmplifyShaderEditor.TextureCoordinatesNode;54;-1063.358,-138.3186;Inherit;False;0;-1;2;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT2;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.PannerNode;51;-777.3925,-18.12399;Inherit;False;3;0;FLOAT2;0,0;False;2;FLOAT2;0,0;False;1;FLOAT;1;False;1;FLOAT2;0
Node;AmplifyShaderEditor.SamplerNode;44;-603.8164,-13.43871;Inherit;True;Property;_Tex_02;Tex_02;17;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.RangedFloatNode;58;-485.5858,215.2342;Float;False;Property;_Tex_02_power; Tex_02_power;21;0;Create;True;0;0;0;False;0;False;1;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;57;-472.7838,-257.2611;Float;False;Property;_Tex_01_power; Tex_01_power;15;0;Create;True;0;0;0;False;0;False;1;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;62;-128.9679,-224.0778;Float;False;Property;_Tex_01_opacity; Tex_01_opacity;16;0;Create;True;0;0;0;False;0;False;1;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.PowerNode;59;-285.5858,35.23409;Inherit;True;False;2;0;COLOR;0,0,0,0;False;1;FLOAT;1;False;1;COLOR;0
Node;AmplifyShaderEditor.PowerNode;56;-262.7839,-453.2611;Inherit;True;False;2;0;COLOR;0,0,0,0;False;1;FLOAT;1;False;1;COLOR;0
Node;AmplifyShaderEditor.RangedFloatNode;63;-184.9678,261.9222;Float;False;Property;_Tex_02_opacity; Tex_02_opacity;22;0;Create;True;0;0;0;False;0;False;1;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;61;50.0321,-354.0778;Inherit;False;2;2;0;COLOR;0,0,0,0;False;1;FLOAT;0;False;1;COLOR;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;60;-9.967844,93.92196;Inherit;False;2;2;0;COLOR;0,0,0,0;False;1;FLOAT;0;False;1;COLOR;0
Node;AmplifyShaderEditor.RangedFloatNode;49;-1155.784,-289.2611;Float;False;Property;_Tex_01_Panner_time; Tex_01_Panner_time;14;0;Create;True;0;0;0;False;0;False;0;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.Vector2Node;47;-1033.889,-441.6925;Float;False;Property;_Tex_01_Panner_xy; Tex_01_Panner_xy;13;0;Create;True;0;0;0;False;0;False;0,0;0,0;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.SimpleTimeNode;48;-933.7836,-288.2611;Inherit;False;1;0;FLOAT;1;False;1;FLOAT;0
Node;AmplifyShaderEditor.PannerNode;46;-752.8187,-442.0666;Inherit;False;3;0;FLOAT2;0,0;False;2;FLOAT2;0,0;False;1;FLOAT;1;False;1;FLOAT2;0
Node;AmplifyShaderEditor.SamplerNode;43;-572.5717,-478.1186;Inherit;True;Property;_Tex_01;Tex_01;11;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SimpleTimeNode;81;-2055.533,-621.5881;Inherit;False;1;0;FLOAT;1;False;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;79;-2382.536,-622.5881;Float;False;Property;_Tex_01_distort01_Panner_time;Tex_01_distort01_Panner_time;3;0;Create;True;0;0;0;False;0;False;0;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.PannerNode;82;-1957.318,-786.8943;Inherit;False;3;0;FLOAT2;0,0;False;2;FLOAT2;0,0;False;1;FLOAT;1;False;1;FLOAT2;0
Node;AmplifyShaderEditor.TextureCoordinatesNode;77;-2178.82,-962.6502;Inherit;False;0;-1;2;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT2;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.TextureCoordinatesNode;50;-1159.784,-895.261;Inherit;True;0;-1;2;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT2;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SimpleAddOpNode;90;-860.939,-657.9952;Inherit;False;2;2;0;FLOAT2;0,0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.Vector2Node;75;-1387.945,-971.1798;Float;False;Property;_Tex_01_Tiling;Tex_01_Tiling;12;0;Create;True;0;0;0;False;0;False;1,1;0,0;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.Vector2Node;80;-2260.641,-775.0198;Float;False;Property;_Tex_01_distort01_Panner_xy;Tex_01_distort01_Panner_xy;2;0;Create;True;0;0;0;False;0;False;0,0;0,0;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.Vector2Node;92;-2490.744,-989.0798;Float;False;Property;_Tex_01_distort01_Tiling;Tex_01_distort01_Tiling;4;0;Create;True;0;0;0;False;0;False;1,1;0,0;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;89;-1272.468,-596.6252;Inherit;False;2;2;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.TextureCoordinatesNode;78;-2436.244,-403.9358;Inherit;False;0;-1;2;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT2;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SimpleTimeNode;85;-2262.708,-74.8745;Inherit;False;1;0;FLOAT;1;False;1;FLOAT;0
Node;AmplifyShaderEditor.PannerNode;86;-2097.493,-263.6802;Inherit;False;3;0;FLOAT2;0,0;False;2;FLOAT2;0,0;False;1;FLOAT;1;False;1;FLOAT2;0
Node;AmplifyShaderEditor.Vector2Node;84;-2492.813,-250.3057;Float;False;Property;_Tex_01_distort02_Panner_xy;Tex_01_distort02_Panner_xy;7;0;Create;True;0;0;0;False;0;False;0,0;0,0;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.RangedFloatNode;83;-2577.708,-61.87451;Float;False;Property;_Tex_01_distort02_Panner_time;Tex_01_distort02_Panner_time;8;0;Create;True;0;0;0;False;0;False;0;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.Vector2Node;91;-2720.712,-454.7249;Float;False;Property;_Tex_01_distort02_Tiling;Tex_01_distort02_Tiling;9;0;Create;True;0;0;0;False;0;False;1,1;0,0;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.SamplerNode;88;-1868.942,-291.1897;Inherit;True;Property;_Tex_01_distort02;Tex_01_distort02;6;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;93;-1529.546,-163.1985;Inherit;False;2;2;0;COLOR;0,0,0,0;False;1;FLOAT;0;False;1;COLOR;0
Node;AmplifyShaderEditor.SamplerNode;87;-1768.668,-803.1265;Inherit;True;Property;_Tex_01_distort01;Tex_01_distort01;1;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;96;-1452.916,-681.3624;Inherit;False;2;2;0;COLOR;0,0,0,0;False;1;FLOAT;0;False;1;COLOR;0
Node;AmplifyShaderEditor.RangedFloatNode;94;-1637.193,-53.72727;Inherit;False;Property;_Tex_01_distort02_power;Tex_01_distort02_power;10;0;Create;True;0;0;0;False;0;False;0;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;95;-1591.58,-562.7686;Inherit;False;Property;_Tex_01_distort01_power;Tex_01_distort01_power;5;0;Create;True;0;0;0;False;0;False;0;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleAddOpNode;73;237.3819,-107.1024;Inherit;True;3;3;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;2;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.WireNode;100;243.6521,205.9546;Inherit;False;1;0;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.SamplerNode;45;260.6455,370.9722;Inherit;True;Property;_Tex_mask;Tex_mask;23;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.WireNode;101;474.0795,181.4761;Inherit;False;1;0;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.TextureCoordinatesNode;76;-6.948799,386.8661;Inherit;False;0;-1;2;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT2;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
WireConnection;67;0;73;0
WireConnection;67;1;45;0
WireConnection;66;0;73;0
WireConnection;66;1;65;0
WireConnection;72;0;65;4
WireConnection;72;1;67;0
WireConnection;68;0;70;0
WireConnection;68;1;71;0
WireConnection;68;2;69;0
WireConnection;68;3;66;0
WireConnection;0;2;68;0
WireConnection;0;9;72;0
WireConnection;52;0;53;0
WireConnection;54;0;74;0
WireConnection;51;0;54;0
WireConnection;51;2;55;0
WireConnection;51;1;52;0
WireConnection;44;1;51;0
WireConnection;59;0;44;0
WireConnection;59;1;58;0
WireConnection;56;0;43;0
WireConnection;56;1;57;0
WireConnection;61;0;56;0
WireConnection;61;1;62;0
WireConnection;60;0;59;0
WireConnection;60;1;63;0
WireConnection;48;0;49;0
WireConnection;46;0;90;0
WireConnection;46;2;47;0
WireConnection;46;1;48;0
WireConnection;43;1;46;0
WireConnection;81;0;79;0
WireConnection;82;0;77;0
WireConnection;82;2;80;0
WireConnection;82;1;81;0
WireConnection;77;0;92;0
WireConnection;50;0;75;0
WireConnection;90;0;50;0
WireConnection;90;1;89;0
WireConnection;89;0;96;0
WireConnection;89;1;93;0
WireConnection;78;0;91;0
WireConnection;85;0;83;0
WireConnection;86;0;78;0
WireConnection;86;2;84;0
WireConnection;86;1;85;0
WireConnection;88;1;86;0
WireConnection;93;0;88;0
WireConnection;93;1;94;0
WireConnection;87;1;82;0
WireConnection;96;0;87;0
WireConnection;96;1;95;0
WireConnection;73;0;61;0
WireConnection;73;1;60;0
WireConnection;73;2;100;0
WireConnection;100;0;101;0
WireConnection;45;1;76;0
WireConnection;101;0;45;0
ASEEND*/
//CHKSM=2AF6E73392C1EEB5EA6B2AC7F7273441988D4003