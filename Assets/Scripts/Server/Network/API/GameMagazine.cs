using System;
using Snowballs.Network.Dto;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.API
{
	/// <summary>
	/// GameMagazine
	/// </summary>
	public static class GameMagazine
	{

		/// 매거진 사진 뒷면 메시지 리스트
		/// <summary>
		/// <para>스테이지 매거진 사진 뒷면에 기록된 메시지 리스트를 요청한다.</para>
		/// </summary>
		/// <param name="cb">응답 결과</param>
		public static void GetList(Action<ResponseDto<MagazineMessageListDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Get):/api/magazine/messages]</color> ");
#endif
			SBHttp.RequestAPI<MagazineMessageListDto>(BestHTTP.HTTPMethods.Get, "/api/magazine/messages", (response) =>
			{
				cb(response);
			});
		}

		/// 매거진 사진 뒷면 메시지 작성
		/// <summary>
		/// <para>스테이지 매거진 사진 뒷면에 메시지를 작성한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void SetMessage(RequestDto<MagazineMessageDto> data, Action<ResponseDto<String>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/magazine/message]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<MagazineMessageDto, String>(BestHTTP.HTTPMethods.Post, "/api/magazine/message", data, (response) =>
			{
				cb(response);
			});
		}
	}
}
