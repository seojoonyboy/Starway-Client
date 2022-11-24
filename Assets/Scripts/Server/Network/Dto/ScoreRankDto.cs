using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>스코어모드 랭킹 정보 요청에 대한 응답</para>
	/// </summary>
	[Serializable]
	public class ScoreRankDto
	{
		/// <summary>플레이어 랭킹 정보</summary>
		public ScoreRankPlayerDto player;
		/// <summary>상위 랭킹 100명</summary>
		public ScoreRankPlayerDto[] players;
		/// <summary>
		/// <para>스코어모드 랭킹 정보 요청에 대한 응답</para>
		/// </summary>
		/// <param name="player">플레이어 랭킹 정보</param>
		/// <param name="players">상위 랭킹 100명</param>
		public ScoreRankDto(ScoreRankPlayerDto player, ScoreRankPlayerDto[] players)
		{
			this.player = player;
			this.players = players;
		}
	}
}
