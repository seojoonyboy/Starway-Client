using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// QueueDto
	/// </summary>
	[Serializable]
	public class QueueDto
	{
		/// <summary>대기열 키</summary>
		public String key;
		/// <summary>남은 수</summary>
		public UInt64 remainedNo;
		/// <summary>예상 대기 시간 (초)</summary>
		public UInt64 estimatedTime;
		/// <summary>
		/// QueueDto
		/// </summary>
		/// <param name="remainedNo">남은 수</param>
		public QueueDto(UInt64 remainedNo)
		{
			this.remainedNo = remainedNo;
		}
	}
}
