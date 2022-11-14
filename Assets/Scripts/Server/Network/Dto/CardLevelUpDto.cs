using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>Son카드 레벨 상승을 위한 Son카드와 경험치 아이템 정보</para>
	/// </summary>
	[Serializable]
	public class CardLevelUpDto
	{
		/// <summary>카드 코드</summary>
		public Int32 code;
		/// <summary>레벨 업에 사용할 경험치 아이템</summary>
		public VariationItemDto[] levelUpItems;
		/// <summary>
		/// <para>Son카드 레벨 상승을 위한 Son카드와 경험치 아이템 정보</para>
		/// </summary>
		/// <param name="code">카드 코드</param>
		/// <param name="levelUpItems">레벨 업에 사용할 경험치 아이템</param>
		public CardLevelUpDto(Int32 code, VariationItemDto[] levelUpItems)
		{
			this.code = code;
			this.levelUpItems = levelUpItems;
		}
	}
}
