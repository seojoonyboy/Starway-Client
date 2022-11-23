using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>스테이지 진행 결과</para>
	/// </summary>
	[Serializable]
	public class StageScoreResultDto
	{
		/// <summary>스테이지 시작했을 때 전달받은 고유 번호</summary>
		public Int32 stageStartNo;
		/// <summary>결과 종류      (클리어, 실패, 포기)</summary>
		public StageScoreState resultKind;
		/// <summary>점수</summary>
		public Int32 score;
		/// <summary>이동 횟수</summary>
		public Int32 move;
		/// <summary>스테이지 이동 횟수</summary>
		public Int32 stageMove;
		/// <summary>스테이지 이어하기 이동 횟수</summary>
		public Int32 stageChanceMove;
		/// <summary>지워진 블럭들</summary>
		public StageBlockDto[] removeBlocks;
		/// <summary>플레이 타임(ms)</summary>
		public Int64 playTime;
		/// <summary>
		/// <para>스테이지 진행 결과</para>
		/// </summary>
		/// <param name="stageStartNo">스테이지 시작했을 때 전달받은 고유 번호</param>
		/// <param name="resultKind">결과 종류      (클리어, 실패, 포기)</param>
		/// <param name="score">점수</param>
		/// <param name="move">이동 횟수</param>
		/// <param name="stageMove">스테이지 이동 횟수</param>
		/// <param name="stageChanceMove">스테이지 이어하기 이동 횟수</param>
		/// <param name="removeBlocks">지워진 블럭들</param>
		/// <param name="playTime">플레이 타임(ms)</param>
		public StageScoreResultDto(Int32 stageStartNo, StageScoreState resultKind, Int32 score, Int32 move, Int32 stageMove, Int32 stageChanceMove, StageBlockDto[] removeBlocks, Int64 playTime)
		{
			this.stageStartNo = stageStartNo;
			this.resultKind = resultKind;
			this.score = score;
			this.move = move;
			this.stageMove = stageMove;
			this.stageChanceMove = stageChanceMove;
			this.removeBlocks = removeBlocks;
			this.playTime = playTime;
		}
	}
}
