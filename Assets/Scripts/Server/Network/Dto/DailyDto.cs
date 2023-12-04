using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>조회한 일일 보상 정보</para>
	/// </summary>
	[Serializable]
	public class DailyDto
	{
		/// <summary>일일 이벤트 시트 코드</summary>
		public Int32 code;
		/// <summary>받은 보상 수</summary>
		public Int32 count;
		/// <summary>오늘 받은 보상의 보상 오픈 위치</summary>
		public Int32 todayReceivedPos;
		/// <summary>오늘 받은 보상의 보상 시트 코드 (0이면 오늘 보상 받지 않음)</summary>
		public Int32 todayReceivedReward;
		/// <summary>오늘 받은 보상 아이템 리스트</summary>
		public CodeValueDto[] todayReceivedItems;
		/// <summary>받은 누적 보상 리스트</summary>
		public Int32[] receivedCumRewards;
		/// <summary>
		/// <para>조회한 일일 보상 정보</para>
		/// </summary>
		/// <param name="code">일일 이벤트 시트 코드</param>
		/// <param name="count">받은 보상 수</param>
		/// <param name="todayReceivedPos">오늘 받은 보상의 보상 오픈 위치</param>
		/// <param name="todayReceivedReward">오늘 받은 보상의 보상 시트 코드 (0이면 오늘 보상 받지 않음)</param>
		/// <param name="todayReceivedItems">오늘 받은 보상 아이템 리스트</param>
		/// <param name="receivedCumRewards">받은 누적 보상 리스트</param>
		public DailyDto(Int32 code, Int32 count, Int32 todayReceivedPos, Int32 todayReceivedReward, CodeValueDto[] todayReceivedItems, Int32[] receivedCumRewards)
		{
			this.code = code;
			this.count = count;
			this.todayReceivedPos = todayReceivedPos;
			this.todayReceivedReward = todayReceivedReward;
			this.todayReceivedItems = todayReceivedItems;
			this.receivedCumRewards = receivedCumRewards;
		}
	}
}
