using System;
using Snowballs.Network.Dto;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.API
{
	/// <summary>
	/// GamePass
	/// </summary>
	public static class GamePass
	{

		/// 패스 정보 요청
		/// <summary>
		/// <para>지정한 코드에 해당하는 패스 정보를 요청한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void GetPass(RequestDto<CodeDto> data, Action<ResponseDto<PassDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/pass]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<CodeDto, PassDto>(BestHTTP.HTTPMethods.Post, "/api/pass", data, (response) =>
			{
				cb(response);
			});
		}

		/// 패스 보상 수령하기
		/// <summary>
		/// <para>지정한 패스의 레벨 또는 전체 보상 아이템을 수령한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void Receive(RequestDto<PassReceiveDto> data, Action<ResponseDto<AcquiredItemDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/pass/receive]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<PassReceiveDto, AcquiredItemDto>(BestHTTP.HTTPMethods.Post, "/api/pass/receive", data, (response) =>
			{
				cb(response);
			});
		}

		/// 골드 보너스 수령하기
		/// <summary>
		/// <para>지정한 패스의 골드 보너스를 수령한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void Bonus(RequestDto<CodeDto> data, Action<ResponseDto<AcquiredItemDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/pass/bonus]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<CodeDto, AcquiredItemDto>(BestHTTP.HTTPMethods.Post, "/api/pass/bonus", data, (response) =>
			{
				cb(response);
			});
		}
	}
}
