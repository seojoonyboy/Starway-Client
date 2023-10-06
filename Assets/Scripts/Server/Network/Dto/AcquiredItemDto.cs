using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>해당 처리에서 획득한 아이템 정보</para>
	/// </summary>
	[Serializable]
	public class AcquiredItemDto
	{
		/// <summary>획득한 아이템 중 사용 가능 아이템이 있다면 해당 사용 가능 아이템의 정보</summary>
		public ItemDto[] items;
		/// <summary>획득한 아이템 중 사용 가능 아이템이 있다면 해당 사용 가능 아이템의 정보</summary>
		public UsableItemDto[] usableItems;
		/// <summary>획득한 아이템 중 활성화 아이템이 있다면 해당 활성화 아이템의 정보</summary>
		public ActiveItemDto[] activeItems;
		/// <summary>획득한 아이템 중 카드가 있다면 해당 카드의 정보</summary>
		public CardDto[] cards;
		/// <summary>획득한 아이템 중 카드가 있다면 해당 카드의 정보</summary>
		public SonCardDto[] sonCards;
		/// <summary>지불한 아이템 정보</summary>
		public VariationItemDto[] consumeItems;
		/// <summary>획득한 아이템 정보</summary>
		public VariationItemDto[] acquiredItems;
		/// <summary>최대 소지 가능 수량을 초과하여 받지 못한 아이템 정보      (우편함에서는 그대로 수령하지 못한 정보이고, 그외 획득처에서는 우편함으로 이동된 정보로 활용)</summary>
		public VariationItemDto[] notReceivedItems;
		/// <summary>
		/// <para>해당 처리에서 획득한 아이템 정보</para>
		/// </summary>
		/// <param name="acquiredItems">획득한 아이템 정보</param>
		/// <param name="notReceivedItems">최대 소지 가능 수량을 초과하여 받지 못한 아이템 정보      (우편함에서는 그대로 수령하지 못한 정보이고, 그외 획득처에서는 우편함으로 이동된 정보로 활용)</param>
		public AcquiredItemDto(VariationItemDto[] acquiredItems, VariationItemDto[] notReceivedItems)
		{
			this.acquiredItems = acquiredItems;
			this.notReceivedItems = notReceivedItems;
		}
	}
}
