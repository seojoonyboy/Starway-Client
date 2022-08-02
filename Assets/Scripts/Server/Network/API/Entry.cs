using System;
using Snowballs.Network.Dto;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.API
{
	/// <summary>
	/// Entry
	/// </summary>
	public static class Entry
	{

		/// 서버 상태 정보
		/// <summary>
		/// <para>API 서버의 상태 정보를 클라이언트로 전달한다.</para>
		/// </summary>
		/// <param name="cb">응답 결과</param>
		public static void Info(Action<ResponseDto<ServerInfoDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Get):/api/info]</color> ");
#endif
			SBHttp.RequestAPI<ServerInfoDto>(BestHTTP.HTTPMethods.Get, "/api/info", (response) =>
			{
				cb(response);
			});
		}
	}
}
