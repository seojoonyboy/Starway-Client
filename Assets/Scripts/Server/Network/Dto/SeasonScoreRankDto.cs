using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>시즌 랭킹 정보 요청에 대한 응답</para>
	/// </summary>
	[Serializable]
	public class SeasonScoreRankDto
	{
		/// <summary>플레이어 해당 시즌 합산 점수</summary>
		public Int32 score;
		/// <summary>플레이어 해당 시즌 합산 점수 랭킹 정보</summary>
		public Int32 rank;
		/// <summary>플레이어 해당 시즌 합산 점수 상위 퍼센테이지 정보</summary>
		public String rate;
		/// <summary>해당 시즌 스테이지 랭킹 정보</summary>
		public SeasonStageScoreRankDto[] stages;
		/// <summary>
		/// <para>시즌 랭킹 정보 요청에 대한 응답</para>
		/// </summary>
		/// <param name="score">플레이어 해당 시즌 합산 점수</param>
		/// <param name="rank">플레이어 해당 시즌 합산 점수 랭킹 정보</param>
		/// <param name="rate">플레이어 해당 시즌 합산 점수 상위 퍼센테이지 정보</param>
		/// <param name="stages">해당 시즌 스테이지 랭킹 정보</param>
		public SeasonScoreRankDto(Int32 score, Int32 rank, String rate, SeasonStageScoreRankDto[] stages)
		{
			this.score = score;
			this.rank = rank;
			this.rate = rate;
			this.stages = stages;
		}
	}
}
