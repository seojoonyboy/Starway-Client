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

		/// 매거진 사진 및 뒷면 메시지 리스트 (<v1.1.100)
		/// <summary>
		/// <para>스페셜 매거진과 스테이지 매거진 사진 뒷면에 기록된 메시지 리스트를 요청한다.</para>
		/// </summary>
		/// <param name="cb">응답 결과</param>
		public static void GetList_deprecated(Action<ResponseDto<MagazineListDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Get):/api/magazine]</color> ");
#endif
			SBHttp.RequestAPI<MagazineListDto>(BestHTTP.HTTPMethods.Get, "/api/magazine", (response) =>
			{
				cb(response);
			});
		}

		/// 스테이지 매거진 사진 뒷면 메시지 작성
		/// <summary>
		/// <para>스테이지 매거진 사진 뒷면에 메시지를 작성한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void SetStageMessage(RequestDto<MagazineDto> data, Action<ResponseDto<String>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/magazine/stage/message]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<MagazineDto, String>(BestHTTP.HTTPMethods.Post, "/api/magazine/stage/message", data, (response) =>
			{
				cb(response);
			});
		}

		/// 스페셜 매거진 사진 뒷면 메시지 작성
		/// <summary>
		/// <para>스페셜 매거진 사진 뒷면에 메시지를 작성한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void SetSpecialMessage(RequestDto<MagazineDto> data, Action<ResponseDto<String>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/magazine/special/message]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<MagazineDto, String>(BestHTTP.HTTPMethods.Post, "/api/magazine/special/message", data, (response) =>
			{
				cb(response);
			});
		}

		/// 매거진 사진 뒷면 메시지 리스트 (<= v1.0.3)
		/// <summary>
		/// <para>스테이지 매거진 사진 뒷면에 기록된 메시지 리스트를 요청한다.</para>
		/// </summary>
		/// <param name="cb">응답 결과</param>
		public static void GetListOld_deprecated(Action<ResponseDto<MagazineMessageListDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Get):/api/magazine/messages]</color> ");
#endif
			SBHttp.RequestAPI<MagazineMessageListDto>(BestHTTP.HTTPMethods.Get, "/api/magazine/messages", (response) =>
			{
				cb(response);
			});
		}

		/// 매거진 사진 뒷면 메시지 작성 (<= v1.0.3)
		/// <summary>
		/// <para>스테이지 매거진 사진 뒷면에 메시지를 작성한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void SetMessageOld_deprecated(RequestDto<MagazineMessageDto> data, Action<ResponseDto<String>> cb)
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
