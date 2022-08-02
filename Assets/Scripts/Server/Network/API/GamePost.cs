using System;
using Snowballs.Network.Dto;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.API
{
	/// <summary>
	/// GamePost
	/// </summary>
	public static class GamePost
	{

		/// 우편 리스트 가져오기
		/// <summary>
		/// <para>읽지 않은 우편 리스트를 가져온다</para>
		/// </summary>
		/// <param name="cb">응답 결과</param>
		public static void GetList(Action<ResponseDto<MailboxDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Get):/api/post]</color> ");
#endif
			SBHttp.RequestAPI<MailboxDto>(BestHTTP.HTTPMethods.Get, "/api/post", (response) =>
			{
				cb(response);
			});
		}

		/// 우편 수령하기
		/// <summary>
		/// <para>지정한 우편을 읽음처리하고 첨부 아이템이 있으면 함께 수령한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void Open(RequestDto<CodeDto> data, Action<ResponseDto<AcquiredItemDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/post/open]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<CodeDto, AcquiredItemDto>(BestHTTP.HTTPMethods.Post, "/api/post/open", data, (response) =>
			{
				cb(response);
			});
		}
	}
}
