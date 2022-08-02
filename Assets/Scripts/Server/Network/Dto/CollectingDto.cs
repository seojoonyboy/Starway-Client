using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// CollectingDto
	/// </summary>
	[Serializable]
	public class CollectingDto
	{
		/// <summary>수집 이벤트 시트 코드</summary>
		public Int32 code;
		/// <summary>현재 레벨</summary>
		public Int32 level;
		/// <summary>현재 레벨 경험치</summary>
		public Int32 exp;
		/// <summary>전체 경험치</summary>
		public Int32 totalExp;
		/// <summary>받은 보상 CollectingEventReward 코드 리스트</summary>
		public Int32[] rewards;
		/// <summary>
		/// CollectingDto
		/// </summary>
		/// <param name="code">수집 이벤트 시트 코드</param>
		/// <param name="level">현재 레벨</param>
		/// <param name="exp">현재 레벨 경험치</param>
		/// <param name="totalExp">전체 경험치</param>
		/// <param name="rewards">받은 보상 CollectingEventReward 코드 리스트</param>
		public CollectingDto(Int32 code, Int32 level, Int32 exp, Int32 totalExp, Int32[] rewards)
		{
			this.code = code;
			this.level = level;
			this.exp = exp;
			this.totalExp = totalExp;
			this.rewards = rewards;
		}
	}
}
