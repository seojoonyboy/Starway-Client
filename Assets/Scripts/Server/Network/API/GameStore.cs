using System;
using Snowballs.Network.Dto;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.API
{
	/// <summary>
	/// GameStore
	/// </summary>
	public static class GameStore
	{

		/// 추천 상점 인앱 상품 구매 프로세스 전 체크
		/// <summary>
		/// <para>추천 상점 인앱 상품 구매 프로세스 전 구매 가능 여부를 체크 한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void InAppRecommendCheck(RequestDto<StoreBuyDto> data, Action<ResponseDto<AcquiredItemDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/store/check/recommend]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<StoreBuyDto, AcquiredItemDto>(BestHTTP.HTTPMethods.Post, "/api/store/check/recommend", data, (response) =>
			{
				cb(response);
			});
		}

		/// 다이아몬드 인앱 상품 구매 프로세스 전 체크
		/// <summary>
		/// <para>다이아몬드 인앱 상품 구매 프로세스 전 구매 가능 여부를 체크 한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void InAppDiamondCheck(RequestDto<StoreBuyDto> data, Action<ResponseDto<AcquiredItemDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/store/check/diamond]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<StoreBuyDto, AcquiredItemDto>(BestHTTP.HTTPMethods.Post, "/api/store/check/diamond", data, (response) =>
			{
				cb(response);
			});
		}

		/// 인앱 팝업상점 상품 구매 프로세스 전 체크
		/// <summary>
		/// <para>인앱 팝업상점 상품 구매 프로세스 전 구매 가능 여부를 체크 한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void InAppPopUpCheck(RequestDto<StoreBuyDto> data, Action<ResponseDto<AcquiredItemDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/store/check/popup]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<StoreBuyDto, AcquiredItemDto>(BestHTTP.HTTPMethods.Post, "/api/store/check/popup", data, (response) =>
			{
				cb(response);
			});
		}

		/// 추천 상점 구매
		/// <summary>
		/// <para>추천 상점 구매 정보를 서버에 전달 한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void BuyFromRecommend(RequestDto<StoreBuyDto> data, Action<ResponseDto<AcquiredItemDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/store/recommend]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<StoreBuyDto, AcquiredItemDto>(BestHTTP.HTTPMethods.Post, "/api/store/recommend", data, (response) =>
			{
				cb(response);
			});
		}

		/// 골드 상점 구매
		/// <summary>
		/// <para>골드 상점 구매 정보를 서버에 전달 한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void BuyGold(RequestDto<StoreBuyDto> data, Action<ResponseDto<AcquiredItemDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/store/gold]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<StoreBuyDto, AcquiredItemDto>(BestHTTP.HTTPMethods.Post, "/api/store/gold", data, (response) =>
			{
				cb(response);
			});
		}

		/// 다이아몬드 상점 구매
		/// <summary>
		/// <para>다이아몬드 상점 구매 정보를 서버에 전달 한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void BuyDiamond(RequestDto<StoreBuyDto> data, Action<ResponseDto<AcquiredItemDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/store/diamond]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<StoreBuyDto, AcquiredItemDto>(BestHTTP.HTTPMethods.Post, "/api/store/diamond", data, (response) =>
			{
				cb(response);
			});
		}

		/// 마일리지 상점 구매
		/// <summary>
		/// <para>마일리지 상점 구매 정보를 서버에 전달 한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void BuyByMileage(RequestDto<MileageStoreBuyDto> data, Action<ResponseDto<AcquiredItemDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/store/mileage]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<MileageStoreBuyDto, AcquiredItemDto>(BestHTTP.HTTPMethods.Post, "/api/store/mileage", data, (response) =>
			{
				cb(response);
			});
		}

		/// 팝업 상점 구매
		/// <summary>
		/// <para>팝업 상점 구매 정보를 서버에 전달 한다.</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void BuyFromPopUp(RequestDto<StoreBuyDto> data, Action<ResponseDto<AcquiredItemDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/store/popup]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<StoreBuyDto, AcquiredItemDto>(BestHTTP.HTTPMethods.Post, "/api/store/popup", data, (response) =>
			{
				cb(response);
			});
		}
	}
}
