using System;
using Snowballs.Network.Dto;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.API
{
	/// <summary>
	/// Auth
	/// </summary>
	public static class Auth
	{

		/// API AccessToken 요청
		/// <summary>
		/// <para>API 접근을 위한 액세스 토큰을 요청한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void GetToken(RequestDto<AuthDto> data, Action<ResponseDto<JWTDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/auth/token]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<AuthDto, JWTDto>(BestHTTP.HTTPMethods.Post, "/api/auth/token", data, (response) =>
			{
				cb(response);
			});
		}

		/// 통합계정 연결을 위한 URL을 요청
		/// <summary>
		/// <para>통합계정 연결 페이지 URL을 요청한다.</para>
		/// </summary>
		/// <param name="cb">응답 결과</param>
		public static void GetSSOConnectUrl(Action<ResponseDto<String>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Get):/api/auth/sso/connect]</color> ");
#endif
			SBHttp.RequestAPI<String>(BestHTTP.HTTPMethods.Get, "/api/auth/sso/connect", (response) =>
			{
				cb(response);
			});
		}

		/// 통합계정 정보 URL을 요청
		/// <summary>
		/// <para>통합계정 정보 페이지 URL을 요청한다.</para>
		/// </summary>
		/// <param name="cb">응답 결과</param>
		public static void GetSSOMyUrl(Action<ResponseDto<String>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Get):/api/auth/sso/my]</color> ");
#endif
			SBHttp.RequestAPI<String>(BestHTTP.HTTPMethods.Get, "/api/auth/sso/my", (response) =>
			{
				cb(response);
			});
		}

		/// 탈퇴 URL을 요청
		/// <summary>
		/// <para>계정 탈퇴를 위한 URL을 요청한다.</para>
		/// </summary>
		/// <param name="cb">응답 결과</param>
		public static void GetSSOLeaveUrl(Action<ResponseDto<String>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Get):/api/auth/sso/leave]</color> ");
#endif
			SBHttp.RequestAPI<String>(BestHTTP.HTTPMethods.Get, "/api/auth/sso/leave", (response) =>
			{
				cb(response);
			});
		}
	}
}
