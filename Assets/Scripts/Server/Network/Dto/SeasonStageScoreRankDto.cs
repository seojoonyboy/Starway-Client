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
		/// <summary>1위 점수</summary>
		public Int32 top1Score;
		/// <summary>플레이어 해당 스테이지 점수</summary>
		public Int32 score;
		/// <summary>플레이어 해당 스테이지 랭킹</summary>
		public Int32 rank;
		/// <summary>플레이어 해당 스테이지 상위 퍼센테이지</summary>
		public String rate;
		/// <summary>클리어 시간</summary>
		public Int64 playtime;
		/// <summary>
		/// SeasonStageScoreRankDto
		/// </summary>
		/// <param name="stage">스테이지 코드</param>
		/// <param name="top1Score">1위 점수</param>
		/// <param name="score">플레이어 해당 스테이지 점수</param>
		/// <param name="rank">플레이어 해당 스테이지 랭킹</param>
		/// <param name="rate">플레이어 해당 스테이지 상위 퍼센테이지</param>
		/// <param name="playtime">클리어 시간</param>
		public SeasonStageScoreRankDto(Int32 stage, Int32 top1Score, Int32 score, Int32 rank, String rate, Int64 playtime)
		{
			this.stage = stage;
			this.top1Score = top1Score;
			this.score = score;
			this.rank = rank;
			this.rate = rate;
			this.playtime = playtime;
		}
	}
}
