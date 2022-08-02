using System;
using Snowballs.Network.Dto;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.API
{
	/// <summary>
	/// GameDaily
	/// </summary>
	public static class GameDaily
	{

		/// 일일 보상 정보 요청
		/// <summary>
		/// <para>지정한 코드에 해당하는 일일 보상 정보를 요청한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void GetDaily(RequestDto<CodeDto> data, Action<ResponseDto<DailyDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/daily]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<CodeDto, DailyDto>(BestHTTP.HTTPMethods.Post, "/api/daily", data, (response) =>
			{
				cb(response);
			});
		}

		/// 일일 보상 수령하기
		/// <summary>
		/// <para>지정한 일일 보상 아이템을 수령한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void Receive(RequestDto<DailyReceiveDto> data, Action<ResponseDto<AcquiredItemDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/daily/receive]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<DailyReceiveDto, AcquiredItemDto>(BestHTTP.HTTPMethods.Post, "/api/daily/receive", data, (response) =>
			{
				cb(response);
			});
		}
	}
}
