using System;
using Snowballs.Network.Dto;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.API
{
	/// <summary>
	/// GameRhythm
	/// </summary>
	public static class GameRhythm
	{

		/// 곡 즐겨찾기 지정/해제
		/// <summary>
		/// <para>리듬 모드의 지정한 곡을 즐겨찾기로 지정하거나 해제한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void SetFavorite(RequestDto<CodeValueDto> data, Action<ResponseDto<String>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/rhythm/favorite]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<CodeValueDto, String>(BestHTTP.HTTPMethods.Post, "/api/rhythm/favorite", data, (response) =>
			{
				cb(response);
			});
		}

		/// 리듬 모드 시작
		/// <summary>
		/// <para>리듬 모드 시작을 서버에 알린다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void RhythmStart(RequestDto<RhythmStartDto> data, Action<ResponseDto<RhythmResponseDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/rhythm/start]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<RhythmStartDto, RhythmResponseDto>(BestHTTP.HTTPMethods.Post, "/api/rhythm/start", data, (response) =>
			{
				cb(response);
			});
		}

		/// 리듬 모드 이어하기
		/// <summary>
		/// <para>리듬 모드 이어하기 요청을 서버에 보낸다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void RhythmContinue(RequestDto<RhythmContinueDto> data, Action<ResponseDto<RhythmResponseDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/rhythm/continue]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<RhythmContinueDto, RhythmResponseDto>(BestHTTP.HTTPMethods.Post, "/api/rhythm/continue", data, (response) =>
			{
				cb(response);
			});
		}

		/// 리듬 모드 결과
		/// <summary>
		/// <para>리듬 모드 결과를 서버에 보낸다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void RhythmSubmit(RequestDto<RhythmResultDto> data, Action<ResponseDto<RhythmResponseDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/rhythm/submit]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<RhythmResultDto, RhythmResponseDto>(BestHTTP.HTTPMethods.Post, "/api/rhythm/submit", data, (response) =>
			{
				cb(response);
			});
		}

		/// 리듬 모드 시즌 보상 요청
		/// <summary>
		/// <para>리듬 모드 시즌 보상을 요청한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void SeasonReward(RequestDto<CodeDto> data, Action<ResponseDto<AcquiredItemDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/rhythm/reward/season]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<CodeDto, AcquiredItemDto>(BestHTTP.HTTPMethods.Post, "/api/rhythm/reward/season", data, (response) =>
			{
				cb(response);
			});
		}
	}
}
