using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>리듬 모드 진행 결과</para>
	/// </summary>
	[Serializable]
	public class RhythmResultDto
	{
		/// <summary>리듬 모드 시작했을 때 전달받은 고유 번호</summary>
		public Int32 rhythmStartNo;
		/// <summary>결과 종류      (클리어, 실패, 포기)</summary>
		public RhythmState resultKind;
		/// <summary>이어하기 횟수</summary>
		public Int32 continueCnt;
		/// <summary>점수</summary>
		public Int32 score;
		/// <summary>플레이 등급</summary>
		public Int32 grade;
		/// <summary>퍼펙트 수</summary>
		public Int32 perfect;
		/// <summary>그레이트 수</summary>
		public Int32 great;
		/// <summary>굿 수</summary>
		public Int32 good;
		/// <summary>배드 수</summary>
		public Int32 bad;
		/// <summary>미스 수</summary>
		public Int32 miss;
		/// <summary>노트 터치 수</summary>
		public RhythmNoteDto[] notes;
		/// <summary>피버 수</summary>
		public Int32 fever;
		/// <summary>최대 콤보 수</summary>
		public Int32 maxCombo;
		/// <summary>곡 플레이 타임</summary>
		public Int32 playTime;
		/// <summary>
		/// <para>리듬 모드 진행 결과</para>
		/// </summary>
		/// <param name="rhythmStartNo">리듬 모드 시작했을 때 전달받은 고유 번호</param>
		/// <param name="resultKind">결과 종류      (클리어, 실패, 포기)</param>
		/// <param name="continueCnt">이어하기 횟수</param>
		/// <param name="score">점수</param>
		/// <param name="grade">플레이 등급</param>
		/// <param name="perfect">퍼펙트 수</param>
		/// <param name="great">그레이트 수</param>
		/// <param name="good">굿 수</param>
		/// <param name="bad">배드 수</param>
		/// <param name="miss">미스 수</param>
		/// <param name="notes">노트 터치 수</param>
		/// <param name="maxCombo">최대 콤보 수</param>
		/// <param name="playTime">곡 플레이 타임</param>
		public RhythmResultDto(Int32 rhythmStartNo, RhythmState resultKind, Int32 continueCnt, Int32 score, Int32 grade, Int32 perfect, Int32 great, Int32 good, Int32 bad, Int32 miss, RhythmNoteDto[] notes, Int32 maxCombo, Int32 playTime)
		{
			this.rhythmStartNo = rhythmStartNo;
			this.resultKind = resultKind;
			this.continueCnt = continueCnt;
			this.score = score;
			this.grade = grade;
			this.perfect = perfect;
			this.great = great;
			this.good = good;
			this.bad = bad;
			this.miss = miss;
			this.notes = notes;
			this.maxCombo = maxCombo;
			this.playTime = playTime;
		}
	}
}
