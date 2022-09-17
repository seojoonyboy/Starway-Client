using System;
using Snowballs.Network.Dto;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.API
{
	/// <summary>
	/// GameSubscription
	/// </summary>
	public static class GameSubscription
	{

		/// 구독 정보 요청
		/// <summary>
		/// <para>접속 중에 구독 정보가 변경되었을 경우 요청해서 정보를 갱신한다.</para>
		/// </summary>
		/// <param name="cb">응답 결과</param>
		public static void GetSubscription(Action<ResponseDto<SubscriptionDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Get):/api/subscription]</color> ");
#endif
			SBHttp.RequestAPI<SubscriptionDto>(BestHTTP.HTTPMethods.Get, "/api/subscription", (response) =>
			{
				cb(response);
			});
		}

		/// 구독 혜택 갱신
		/// <summary>
		/// <para>접속 중에 구독 혜택이 변경된 정보를 갱신한다.</para>
		/// </summary>
		/// <param name="cb">응답 결과</param>
		public static void GetRenew(Action<ResponseDto<AcquiredItemDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Get):/api/subscription/renew]</color> ");
#endif
			SBHttp.RequestAPI<AcquiredItemDto>(BestHTTP.HTTPMethods.Get, "/api/subscription/renew", (response) =>
			{
				cb(response);
			});
		}

		/// 구매 복원
		/// <summary>
		/// <para>구독 내용 중 적용되지 않은 보상 정보를 체크해서 보상을 지급한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void Restore(RequestDto<String> data, Action<ResponseDto<String>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/subscription/restore]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<String, String>(BestHTTP.HTTPMethods.Post, "/api/subscription/restore", data, (response) =>
			{
				cb(response);
			});
		}
	}
}
