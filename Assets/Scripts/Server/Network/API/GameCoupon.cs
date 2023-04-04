using System;
using Snowballs.Network.Dto;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.API
{
	/// <summary>
	/// GameCoupon
	/// </summary>
	public static class GameCoupon
	{

		/// 쿠폰 입력 URL을 요청
		/// <summary>
		/// <para>쿠폰 입력을 위한 URL을 요청한다.</para>
		/// </summary>
		/// <param name="cb">응답 결과</param>
		public static void GetCouponUrl(Action<ResponseDto<String>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Get):/api/coupon]</color> ");
#endif
			SBHttp.RequestAPI<String>(BestHTTP.HTTPMethods.Get, "/api/coupon", (response) =>
			{
				cb(response);
			}, false);
		}
	}
}
