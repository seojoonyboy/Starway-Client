using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// StageItemDto
	/// </summary>
	[Serializable]
	public class StageItemDto
	{
		/// <summary>isActiveItem에 따른 해당 시트 코드      (true: ActiveItemInfo 코드 사용, false: UsableItemInfo 코드 사용)</summary>
		public Int32 code;
		/// <summary>아이템 타입</summary>
		public Boolean isActiveItem;
		/// <summary>
		/// StageItemDto
		/// </summary>
		/// <param name="code">isActiveItem에 따른 해당 시트 코드      (true: ActiveItemInfo 코드 사용, false: UsableItemInfo 코드 사용)</param>
		/// <param name="isActiveItem">아이템 타입</param>
		public StageItemDto(Int32 code, Boolean isActiveItem)
		{
			this.code = code;
			this.isActiveItem = isActiveItem;
		}
	}
}
