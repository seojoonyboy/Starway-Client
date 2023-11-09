using System;
using Snowballs.Network.Dto;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.API
{
	/// <summary>
	/// GameCard
	/// </summary>
	public static class GameCard
	{

		/// 카드 리스트 (마이너 0 버전)
		/// <summary>
		/// <para>플레이어가 소지한 카드 리스트를 요청한다.</para>
		/// </summary>
		/// <param name="cb">응답 결과</param>
		public static void GetCardList(Action<ResponseDto<CardListDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Get):/api/card]</color> ");
#endif
			SBHttp.RequestAPI<CardListDto>(BestHTTP.HTTPMethods.Get, "/api/card", (response) =>
			{
				cb(response);
			});
		}

		/// 대표 카드 설정
		/// <summary>
		/// <para>플레이어가 소지한 카드 중 특정 카드를 대표카드로 설정한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void SetDelegate(RequestDto<CardDelegateListDto> data, Action<ResponseDto<CardListDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/card/delegate]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<CardDelegateListDto, CardListDto>(BestHTTP.HTTPMethods.Post, "/api/card/delegate", data, (response) =>
			{
				cb(response);
			});
		}

		/// 카드 뒷면 메시지 등록
		/// <summary>
		/// <para>플레이어가 소지한 카드 중 특정 카드의 뒷면에 메시지를 등록한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void SetMessage(RequestDto<CardMessageDto> data, Action<ResponseDto<CardListDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/card/message]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<CardMessageDto, CardListDto>(BestHTTP.HTTPMethods.Post, "/api/card/message", data, (response) =>
			{
				cb(response);
			});
		}

		/// 카드 등급 업
		/// <summary>
		/// <para>플레이어가 소지한 카드 중 특정 카드의 등급을 상승시킨다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void Upgrade(RequestDto<CardUpgradeDto> data, Action<ResponseDto<CardDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/card/upgrage]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<CardUpgradeDto, CardDto>(BestHTTP.HTTPMethods.Post, "/api/card/upgrage", data, (response) =>
			{
				cb(response);
			});
		}

		/// 카드 등급 업 보상 요청
		/// <summary>
		/// <para>플레이어가 소지한 카드의 등급 업 보상을 요청한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void UpgradeReward(RequestDto<CardUpgradeDto> data, Action<ResponseDto<AcquiredItemDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/card/upgrage/reward]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<CardUpgradeDto, AcquiredItemDto>(BestHTTP.HTTPMethods.Post, "/api/card/upgrage/reward", data, (response) =>
			{
				cb(response);
			});
		}

		/// Son카드 뒷면 메시지 등록
		/// <summary>
		/// <para>플레이어가 소지한 Son카드 중 특정 Son카드의 뒷면에 메시지를 등록한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void SetSonMessage(RequestDto<CardMessageDto> data, Action<ResponseDto<String>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/card/son/message]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<CardMessageDto, String>(BestHTTP.HTTPMethods.Post, "/api/card/son/message", data, (response) =>
			{
				cb(response);
			});
		}

		/// Son카드 레벨 업
		/// <summary>
		/// <para>플레이어가 소지한 Son카드 중 특정 Son카드의 레벨을 상승시킨다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void SonLevelUp(RequestDto<CardLevelUpDto> data, Action<ResponseDto<AcquiredItemDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/card/son/levelup]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<CardLevelUpDto, AcquiredItemDto>(BestHTTP.HTTPMethods.Post, "/api/card/son/levelup", data, (response) =>
			{
				cb(response);
			});
		}

		/// Son카드 랭크 업
		/// <summary>
		/// <para>플레이어가 소지한 Son카드 중 특정 Son카드의 랭크를 상승시킨다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void SonRankUp(RequestDto<CodeValueDto> data, Action<ResponseDto<AcquiredItemDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/card/son/rankup]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<CodeValueDto, AcquiredItemDto>(BestHTTP.HTTPMethods.Post, "/api/card/son/rankup", data, (response) =>
			{
				cb(response);
			});
		}

		/// Son카드 등급 업 보상 요청
		/// <summary>
		/// <para>플레이어가 소지한 Son카드의 등급 업 보상을 요청한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void SonRankUpReward(RequestDto<CodeValueDto> data, Action<ResponseDto<AcquiredItemDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/card/son/rankup/reward]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<CodeValueDto, AcquiredItemDto>(BestHTTP.HTTPMethods.Post, "/api/card/son/rankup/reward", data, (response) =>
			{
				cb(response);
			});
		}

		/// 테마 완성 보상 요청
		/// <summary>
		/// <para>플레이어가 소지한 테마 완성 보상을 요청한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void ThemeReward(RequestDto<CodeDto> data, Action<ResponseDto<AcquiredItemDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/card/son/theme/reward]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<CodeDto, AcquiredItemDto>(BestHTTP.HTTPMethods.Post, "/api/card/son/theme/reward", data, (response) =>
			{
				cb(response);
			});
		}

		/// 카드 꾸미기 테두리 선택 또는 초기화
		/// <summary>
		/// <para>플레이어가 소지한 카드 테두리 중 선택한 테두리로 카드를 꾸민다. 0으로 보낼 경우 장착한 테두리를 초기화한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void SetPart(RequestDto<CardPartDto> data, Action<ResponseDto<SonCardResultDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/card/son/part]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<CardPartDto, SonCardResultDto>(BestHTTP.HTTPMethods.Post, "/api/card/son/part", data, (response) =>
			{
				cb(response);
			});
		}
	}
}
