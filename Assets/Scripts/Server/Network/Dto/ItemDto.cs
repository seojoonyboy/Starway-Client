using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// ItemDto
	/// </summary>
	[Serializable]
	public class ItemDto
	{
		/// <summary>아이템 코드</summary>
		public Int32 code;
		/// <summary>아이템 타입</summary>
		public Int32 type;
		/// <summary>해당 아이템 타입의 시트 코드</summary>
		public Int32 connectCode;
		/// <summary>소유 중인 값</summary>
		public Int64 value;
		/// <summary>마지막으로 변경 된 시간(IOS 8601)</summary>
		public String updatedAt;
		/// <summary>메시지</summary>
		public String message;
		/// <summary>충전 기준 시간(IOS 8601)</summary>
		public String chargeReferenceTime;
		/// <summary>활성화 된 시간(IOS 8601)</summary>
		public String activatedAt;
		/// <summary>끝나는 시간(IOS 8601)</summary>
		public String endedAt;
		/// <summary>
		/// ItemDto
		/// </summary>
		/// <param name="code">아이템 코드</param>
		/// <param name="type">아이템 타입</param>
		/// <param name="connectCode">해당 아이템 타입의 시트 코드</param>
		/// <param name="value">소유 중인 값</param>
		/// <param name="updatedAt">마지막으로 변경 된 시간(IOS 8601)</param>
		public ItemDto(Int32 code, Int32 type, Int32 connectCode, Int64 value, String updatedAt)
		{
			this.code = code;
			this.type = type;
			this.connectCode = connectCode;
			this.value = value;
			this.updatedAt = updatedAt;
		}
	}
}
