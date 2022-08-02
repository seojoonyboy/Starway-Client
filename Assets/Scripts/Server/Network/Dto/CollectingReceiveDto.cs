using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// CollectingReceiveDto
	/// </summary>
	[Serializable]
	public class CollectingReceiveDto
	{
		/// <summary>수집 이벤트 코드</summary>
		public Int32 code;
		/// <summary>수집 보상 코드</summary>
		public Int32 rewardCode;
		/// <summary>
		/// CollectingReceiveDto
		/// </summary>
		/// <param name="code">수집 이벤트 코드</param>
		/// <param name="rewardCode">수집 보상 코드</param>
		public CollectingReceiveDto(Int32 code, Int32 rewardCode)
		{
			this.code = code;
			this.rewardCode = rewardCode;
		}
	}
}
