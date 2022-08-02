using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>구독 정보</para>
	/// </summary>
	[Serializable]
	public class SubscriptionDto
	{
		/// <summary>구독 중인지 여부</summary>
		public Boolean isMembership;
		/// <summary>1개월 구독 보상 수령 여부</summary>
		public Boolean isReceived1Month;
		/// <summary>12개월 구독 보상 수령 여부</summary>
		public Boolean isReceived12Month;
		/// <summary>구독 누적 개월 수</summary>
		public Int32 cumMonth;
		/// <summary>구독 중인 시트 코드 (구독 중이 아닐 때 0)</summary>
		public Int32 code;
		/// <summary>받은 보상 MembershipCumReward 코드 리스트</summary>
		public Int32[] rewards;
		/// <summary>구독이 만료되는 시간(IOS 8601)</summary>
		public String expiredAt;
		/// <summary>
		/// <para>구독 정보</para>
		/// </summary>
		/// <param name="isMembership">구독 중인지 여부</param>
		/// <param name="isReceived1Month">1개월 구독 보상 수령 여부</param>
		/// <param name="isReceived12Month">12개월 구독 보상 수령 여부</param>
		/// <param name="cumMonth">구독 누적 개월 수</param>
		/// <param name="code">구독 중인 시트 코드 (구독 중이 아닐 때 0)</param>
		/// <param name="rewards">받은 보상 MembershipCumReward 코드 리스트</param>
		/// <param name="expiredAt">구독이 만료되는 시간(IOS 8601)</param>
		public SubscriptionDto(Boolean isMembership, Boolean isReceived1Month, Boolean isReceived12Month, Int32 cumMonth, Int32 code, Int32[] rewards, String expiredAt)
		{
			this.isMembership = isMembership;
			this.isReceived1Month = isReceived1Month;
			this.isReceived12Month = isReceived12Month;
			this.cumMonth = cumMonth;
			this.code = code;
			this.rewards = rewards;
			this.expiredAt = expiredAt;
		}
	}
}
