using System;
using Snowballs.Network.Dto;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.API
{
	/// <summary>
	/// GameAD
	/// </summary>
	public static class GameAD
	{

		/// 광고 체크
		/// <summary>
		/// <para>플레이어가 광고를 볼 수 있는지 체크한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void Check(RequestDto<CodeDto> data, Action<ResponseDto<String>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/ad/check]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<CodeDto, String>(BestHTTP.HTTPMethods.Post, "/api/ad/check", data, (response) =>
			{
				cb(response);
			});
		}

		/// 광고 보상 요청
		/// <summary>
		/// <para>플레이어가 광고 보상을 요청한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void Reward(RequestDto<ADDto> data, Action<ResponseDto<AcquiredItemDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/ad/reward]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<ADDto, AcquiredItemDto>(BestHTTP.HTTPMethods.Post, "/api/ad/reward", data, (response) =>
			{
				cb(response);
			});
		}
	}
}
