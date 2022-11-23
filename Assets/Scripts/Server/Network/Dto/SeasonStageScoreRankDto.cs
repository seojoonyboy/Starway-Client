using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// SeasonStageScoreRankDto
	/// </summary>
	[Serializable]
	public class SeasonStageScoreRankDto
	{
		/// <summary>스테이지 코드</summary>
		public Int32 stage;
		/// <summary>플레이어 해당 스테이지 랭킹 정보</summary>
		public Int32 rank;
		/// <summary>플레이어 해당 스테이지 상위 퍼센테이지 정보</summary>
		public String rate;
		/// <summary>
		/// SeasonStageScoreRankDto
		/// </summary>
		/// <param name="stage">스테이지 코드</param>
		/// <param name="rank">플레이어 해당 스테이지 랭킹 정보</param>
		/// <param name="rate">플레이어 해당 스테이지 상위 퍼센테이지 정보</param>
		public SeasonStageScoreRankDto(Int32 stage, Int32 rank, String rate)
		{
			this.stage = stage;
			this.rank = rank;
			this.rate = rate;
		}
	}
}
