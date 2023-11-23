using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>리듬 모드 이어하기 요청 정보</para>
	/// </summary>
	[Serializable]
	public class RhythmContinueDto
	{
		/// <summary>리듬 모드 시작했을 때 전달받은 고유 번호</summary>
		public Int32 rhythmStartNo;
		/// <summary>이어하기 전 점수</summary>
		public Int32 score;
		/// <summary>이어하기 전 퍼펙트 수</summary>
		public Int32 perfect;
		/// <summary>이어하기 전 그레이트 수</summary>
		public Int32 great;
		/// <summary>이어하기 전 굿 수</summary>
		public Int32 good;
		/// <summary>이어하기 전 배드 수</summary>
		public Int32 bad;
		/// <summary>이어하기 전 미스 수</summary>
		public Int32 miss;
		/// <summary>이어하기 전 피버 수</summary>
		public Int32 fever;
		/// <summary>이어하기 전 최대 콤보 수</summary>
		public Int32 maxCombo;
		/// <summary>이어하기가 시작되는 곡 시간</summary>
		public Int32 continueTime;
		/// <summary>이어하기 구매 시도할 때 유저가 소지하고 있던 지불할 아이템 수량</summary>
		public Int32 beforeCurrency;
		/// <summary>
		/// <para>리듬 모드 이어하기 요청 정보</para>
		/// </summary>
		/// <param name="rhythmStartNo">리듬 모드 시작했을 때 전달받은 고유 번호</param>
		/// <param name="score">이어하기 전 점수</param>
		/// <param name="beforeCurrency">이어하기 구매 시도할 때 유저가 소지하고 있던 지불할 아이템 수량</param>
		public RhythmContinueDto(Int32 rhythmStartNo, Int32 score, Int32 beforeCurrency)
		{
			this.rhythmStartNo = rhythmStartNo;
			this.score = score;
			this.beforeCurrency = beforeCurrency;
		}
	}
}
