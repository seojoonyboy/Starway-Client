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
	}
}
