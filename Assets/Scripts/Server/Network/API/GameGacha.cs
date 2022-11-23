using System;
using Snowballs.Network.Dto;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.API
{
	/// <summary>
	/// GameGacha
	/// </summary>
	public static class GameGacha
	{

		/// Son 카드 뽑기
		/// <summary>
		/// <para>무작위로 Son 카드를 뽑는다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void SonCardGacha(RequestDto<GachaCardBuyDto> data, Action<ResponseDto<AcquiredItemDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/gacha/son/card]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<GachaCardBuyDto, AcquiredItemDto>(BestHTTP.HTTPMethods.Post, "/api/gacha/son/card", data, (response) =>
			{
				cb(response);
			});
		}

		/// Son카드 꾸미기
		/// <summary>
		/// <para>무작위로 파츠를 뽑거나 교환한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void SonPartsGacha(RequestDto<GachaPartsBuyDto> data, Action<ResponseDto<SonGachaPartsResponseDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/gacha/son/parts]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<GachaPartsBuyDto, SonGachaPartsResponseDto>(BestHTTP.HTTPMethods.Post, "/api/gacha/son/parts", data, (response) =>
			{
				cb(response);
			});
		}

		/// 소원 보상 아이템 교환
		/// <summary>
		/// <para>가챠로 받은 소원 보상 아이템을 교환한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void SonCeiling(RequestDto<CeilingDto> data, Action<ResponseDto<AcquiredItemDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/gacha/son/ceiling]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<CeilingDto, AcquiredItemDto>(BestHTTP.HTTPMethods.Post, "/api/gacha/son/ceiling", data, (response) =>
			{
				cb(response);
			});
		}

		/// 카드 뽑기 (< v1.1.100)
		/// <summary>
		/// <para>무작위로 카드를 뽑는다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void CardGacha_deprecated(RequestDto<GachaCardBuyDto> data, Action<ResponseDto<AcquiredItemDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/gacha/card]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<GachaCardBuyDto, AcquiredItemDto>(BestHTTP.HTTPMethods.Post, "/api/gacha/card", data, (response) =>
			{
				cb(response);
			});
		}

		/// 카드 꾸미기 (< v1.1.100)
		/// <summary>
		/// <para>무작위로 파츠를 뽑거나 교환한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void PartsGacha_deprecated(RequestDto<GachaPartsBuyDto> data, Action<ResponseDto<GachaPartsResponseDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/gacha/parts]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<GachaPartsBuyDto, GachaPartsResponseDto>(BestHTTP.HTTPMethods.Post, "/api/gacha/parts", data, (response) =>
			{
				cb(response);
			});
		}
	}
}
