using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>조회한 패스 정보</para>
	/// </summary>
	[Serializable]
	public class PassDto
	{
		/// <summary>패스 코드</summary>
		public Int32 code;
		/// <summary>프리미엄 패스 적용 여부</summary>
		public Boolean isPremium;
		/// <summary>보상 현재 레벨</summary>
		public Int32 level;
		/// <summary>패스 현재 레벨의 경험치</summary>
		public Int32 exp;
		/// <summary>패스 전체 경험치</summary>
		public Int32 totalExp;
		/// <summary>레벨 초과로 누적된 보너스 수량</summary>
		public Int32 bonus;
		/// <summary>레벨 초과로 누적된 보너스를 받았는지 여부</summary>
		public Boolean isBonusReceived;
		/// <summary>레벨 초과로 누적된 보너스를 받을 수 있는지 여부</summary>
		public Boolean canReceiveBonus;
		/// <summary>대표카드</summary>
		public PassRewardDto[] rewards;
		/// <summary>
		/// <para>조회한 패스 정보</para>
		/// </summary>
		/// <param name="code">패스 코드</param>
		/// <param name="isPremium">프리미엄 패스 적용 여부</param>
		/// <param name="level">보상 현재 레벨</param>
		/// <param name="exp">패스 현재 레벨의 경험치</param>
		/// <param name="totalExp">패스 전체 경험치</param>
		/// <param name="bonus">레벨 초과로 누적된 보너스 수량</param>
		/// <param name="isBonusReceived">레벨 초과로 누적된 보너스를 받았는지 여부</param>
		/// <param name="canReceiveBonus">레벨 초과로 누적된 보너스를 받을 수 있는지 여부</param>
		/// <param name="rewards">대표카드</param>
		public PassDto(Int32 code, Boolean isPremium, Int32 level, Int32 exp, Int32 totalExp, Int32 bonus, Boolean isBonusReceived, Boolean canReceiveBonus, PassRewardDto[] rewards)
		{
			this.code = code;
			this.isPremium = isPremium;
			this.level = level;
			this.exp = exp;
			this.totalExp = totalExp;
			this.bonus = bonus;
			this.isBonusReceived = isBonusReceived;
			this.canReceiveBonus = canReceiveBonus;
			this.rewards = rewards;
		}
	}
}
