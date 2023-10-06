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
		/// <summary>점수</summary>
		public Int32 score;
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
		/// <summary>최대 콤보 수</summary>
		public Int32 maxCombo;
		/// <summary>
		/// <para>리듬 모드 진행 결과</para>
		/// </summary>
		/// <param name="rhythmStartNo">리듬 모드 시작했을 때 전달받은 고유 번호</param>
		/// <param name="resultKind">결과 종류      (클리어, 실패, 포기)</param>
		/// <param name="score">점수</param>
		public RhythmResultDto(Int32 rhythmStartNo, RhythmState resultKind, Int32 score)
		{
			this.rhythmStartNo = rhythmStartNo;
			this.resultKind = resultKind;
			this.score = score;
		}
	}
}
