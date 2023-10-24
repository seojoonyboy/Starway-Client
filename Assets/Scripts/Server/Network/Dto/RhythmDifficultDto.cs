using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// RhythmDifficultDto
	/// </summary>
	[Serializable]
	public class RhythmDifficultDto
	{
		/// <summary>난이도 정보</summary>
		public Int32 difficult;
		/// <summary>플레이어 랭킹 정보</summary>
		public RhythmRankPlayerDto player;
		/// <summary>스페셜 플레이어 랭킹 정보</summary>
		public RhythmRankPlayerDto specialPlayer;
		/// <summary>상위 랭킹 정보</summary>
		public RhythmRankPlayerDto[] players;
		/// <summary>
		/// RhythmDifficultDto
		/// </summary>
		/// <param name="difficult">난이도 정보</param>
		/// <param name="player">플레이어 랭킹 정보</param>
		/// <param name="specialPlayer">스페셜 플레이어 랭킹 정보</param>
		/// <param name="players">상위 랭킹 정보</param>
		public RhythmDifficultDto(Int32 difficult, RhythmRankPlayerDto player, RhythmRankPlayerDto specialPlayer, RhythmRankPlayerDto[] players)
		{
			this.difficult = difficult;
			this.player = player;
			this.specialPlayer = specialPlayer;
			this.players = players;
		}
	}
}
