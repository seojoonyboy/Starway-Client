using System;
using Snowballs.Network.Dto;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.API
{
	/// <summary>
	/// GameHistory
	/// </summary>
	public static class GameHistory
	{

		/// 서버 처리 결과 요청
		/// <summary>
		/// <para>지난 결과 중에서 서버가 처리한 결과를 요청한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void Check(RequestDto<HistoryDto> data, Action<ResponseDto<AcquiredItemDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/history]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<HistoryDto, AcquiredItemDto>(BestHTTP.HTTPMethods.Post, "/api/history", data, (response) =>
			{
				cb(response);
			});
		}

		/// 확인 응답
		/// <summary>
		/// <para>서버로 결과를 확인했다는 응답을 보낸다.</para>
		/// <para>결과를 확인했다는 요청하지 않을 경우 서버에서</para>
		/// <para>지속적으로 확인하지 않은 결과가 있다는 정보를 내려보낸다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void Ack(RequestDto<HistoryDto> data, Action<ResponseDto<String>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/history/ack]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<HistoryDto, String>(BestHTTP.HTTPMethods.Post, "/api/history/ack", data, (response) =>
			{
				cb(response);
			});
		}
	}
}
