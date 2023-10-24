using System;
using Snowballs.Network.Dto;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.API
{
	/// <summary>
	/// GameRank
	/// </summary>
	public static class GameRank
	{

		/// 랭킹 조회
		/// <summary>
		/// <para>상위 랭킹 100위까지의 정보와 플레이어의 랭킹을 조회한다.</para>
		/// <para>플레이어의 랭킹이 1000위 밖이면 -1로 전달한다.</para>
		/// </summary>
		/// <param name="cb">응답 결과</param>
		public static void GetRank100(Action<ResponseDto<RankDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Get):/api/rank]</color> ");
#endif
			SBHttp.RequestAPI<RankDto>(BestHTTP.HTTPMethods.Get, "/api/rank", (response) =>
			{
				cb(response);
			});
		}

		/// 스코어 모드 랭킹 조회
		/// <summary>
		/// <para>상위 랭킹 100위까지의 정보와 플레이어의 스코어모드 랭킹을 조회한다.</para>
		/// <para>플레이어의 랭킹이 1000위 밖이면 -1로 전달한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void GetScoreRank100(RequestDto<CodeDto> data, Action<ResponseDto<ScoreRankDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/rank/score]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<CodeDto, ScoreRankDto>(BestHTTP.HTTPMethods.Post, "/api/rank/score", data, (response) =>
			{
				cb(response);
			});
		}

		/// 개인 시즌 랭킹 정보 요청
		/// <summary>
		/// <para>개인 시즌 랭킹 정보를 요청한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void SeasonRank(RequestDto<CodeDto> data, Action<ResponseDto<SeasonScoreRankDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/rank/score/season]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<CodeDto, SeasonScoreRankDto>(BestHTTP.HTTPMethods.Post, "/api/rank/score/season", data, (response) =>
			{
				cb(response);
			});
		}

		/// 리듬 모드 랭킹 조회
		/// <summary>
		/// <para>리듬 모드 랭킹을 조회한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void GetRhythm(RequestDto<CodeDto> data, Action<ResponseDto<RhythmRankDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/rank/rhythm]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<CodeDto, RhythmRankDto>(BestHTTP.HTTPMethods.Post, "/api/rank/rhythm", data, (response) =>
			{
				cb(response);
			});
		}
	}
}
