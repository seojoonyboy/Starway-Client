using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>수령할 보상 정보</para>
	/// </summary>
	[Serializable]
	public class PassReceiveDto
	{
		/// <summary>패스 코드</summary>
		public Int32 code;
		/// <summary>전체 수령 여부</summary>
		public Boolean isAll;
		/// <summary>보상 코드</summary>
		public Int32 rewardCode;
		/// <summary>받을 보상이 일반 보상인지 프리미엄 보상인지 여부</summary>
		public Boolean isPremium;
		/// <summary>
		/// <para>수령할 보상 정보</para>
		/// </summary>
		/// <param name="code">패스 코드</param>
		/// <param name="isAll">전체 수령 여부</param>
		public PassReceiveDto(Int32 code, Boolean isAll)
		{
			this.code = code;
			this.isAll = isAll;
		}
	}
}
