using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>리듬 모드 랭킹 정보 요청에 대한 응답</para>
	/// </summary>
	[Serializable]
	public class RhythmRankDto
	{
		/// <summary>난이도별 랭킹 정보</summary>
		public RhythmDifficultDto[] difficulty;
		/// <summary>
		/// <para>리듬 모드 랭킹 정보 요청에 대한 응답</para>
		/// </summary>
		/// <param name="difficulty">난이도별 랭킹 정보</param>
		public RhythmRankDto(RhythmDifficultDto[] difficulty)
		{
			this.difficulty = difficulty;
		}
	}
}
