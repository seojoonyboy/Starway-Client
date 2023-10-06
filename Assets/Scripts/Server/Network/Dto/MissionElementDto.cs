using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// MissionElementDto
	/// </summary>
	[Serializable]
	public class MissionElementDto
	{
		/// <summary>미션 코드</summary>
		public Int32 code;
		/// <summary>미션 진행 카운트</summary>
		public Int32 count;
		/// <summary>보상 수령 여부</summary>
		public Boolean isReceived;
		/// <summary>
		/// MissionElementDto
		/// </summary>
		/// <param name="code">미션 코드</param>
		/// <param name="count">미션 진행 카운트</param>
		/// <param name="isReceived">보상 수령 여부</param>
		public MissionElementDto(Int32 code, Int32 count, Boolean isReceived)
		{
			this.code = code;
			this.count = count;
			this.isReceived = isReceived;
		}
	}
}
