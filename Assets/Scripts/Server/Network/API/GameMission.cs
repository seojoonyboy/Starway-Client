using System;
using Snowballs.Network.Dto;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.API
{
	/// <summary>
	/// GameMission
	/// </summary>
	public static class GameMission
	{

		/// 일일/주간 미션 리스트 가져오기
		/// <summary>
		/// <para>활성화된 일일/주간 미션 리스트를 가져온다</para>
		/// </summary>
		/// <param name="cb">응답 결과</param>
		public static void GetWeekdaily(Action<ResponseDto<MissionListDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Get):/api/mission/weekdaily]</color> ");
#endif
			SBHttp.RequestAPI<MissionListDto>(BestHTTP.HTTPMethods.Get, "/api/mission/weekdaily", (response) =>
			{
				cb(response);
			});
		}

		/// 이벤트 미션 가져오기
		/// <summary>
		/// <para>일일/주간을 제외한 지정한 미션 정보를 가져온다</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void GetEvent(RequestDto<CodeDto> data, Action<ResponseDto<MissionDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/mission/event]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<CodeDto, MissionDto>(BestHTTP.HTTPMethods.Post, "/api/mission/event", data, (response) =>
			{
				cb(response);
			});
		}

		/// 미션 보상 획득
		/// <summary>
		/// <para>지정한 미션의 보상을 획득한다</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void Receive(RequestDto<CodeValueDto> data, Action<ResponseDto<AcquiredItemDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/mission/receive]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<CodeValueDto, AcquiredItemDto>(BestHTTP.HTTPMethods.Post, "/api/mission/receive", data, (response) =>
			{
				cb(response);
			});
		}
	}
}
