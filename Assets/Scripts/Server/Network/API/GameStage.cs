using System;
using Snowballs.Network.Dto;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.API
{
	/// <summary>
	/// GameStage
	/// </summary>
	public static class GameStage
	{

		/// 스테이지 관련 상품 구매
		/// <summary>
		/// <para>스테이지 시작 전이나 이동 횟수를 모두 소모 했을 때</para>
		/// <para>스테이지 진행에 도움이 되는 특정 상품을 구매한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void BuyChance(RequestDto<StageChanceDto> data, Action<ResponseDto<AcquiredItemDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/stage/chance]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<StageChanceDto, AcquiredItemDto>(BestHTTP.HTTPMethods.Post, "/api/stage/chance", data, (response) =>
			{
				cb(response);
			});
		}

		/// 스테이지 시작
		/// <summary>
		/// <para>스테이지 시작을 서버에 알린다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void Start(RequestDto<StageStartDto> data, Action<ResponseDto<StageResponseDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/stage/start]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<StageStartDto, StageResponseDto>(BestHTTP.HTTPMethods.Post, "/api/stage/start", data, (response) =>
			{
				cb(response);
			});
		}

		/// 스테이지 결과
		/// <summary>
		/// <para>스테이지 결과를 서버에 보낸다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void Submit(RequestDto<StageResultDto> data, Action<ResponseDto<StageResponseDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/stage/submit]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<StageResultDto, StageResponseDto>(BestHTTP.HTTPMethods.Post, "/api/stage/submit", data, (response) =>
			{
				cb(response);
			});
		}
	}
}
