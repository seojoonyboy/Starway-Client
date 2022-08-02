using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>랭킹 정보 요청에 대한 응답</para>
	/// </summary>
	[Serializable]
	public class RankDto
	{
		/// <summary>플레이어 랭킹 정보</summary>
		public RankPlayerDto player;
		/// <summary>상위 랭킹 100명</summary>
		public RankPlayerDto[] players;
		/// <summary>
		/// <para>랭킹 정보 요청에 대한 응답</para>
		/// </summary>
		/// <param name="player">플레이어 랭킹 정보</param>
		/// <param name="players">상위 랭킹 100명</param>
		public RankDto(RankPlayerDto player, RankPlayerDto[] players)
		{
			this.player = player;
			this.players = players;
		}
	}
}
