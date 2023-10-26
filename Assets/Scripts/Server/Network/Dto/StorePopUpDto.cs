using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// StorePopUpDto
	/// </summary>
	[Serializable]
	public class StorePopUpDto
	{
		/// <summary>팝업 상점 코드</summary>
		public Int32 code;
		/// <summary>팝업 상점 구매 횟수</summary>
		public Int32 count;
		/// <summary>팝업 상점 만료 시간(IOS 8601)</summary>
		public String expiredAt;
	}
}
