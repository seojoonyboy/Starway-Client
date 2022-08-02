using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>플레이어 정보</para>
	/// </summary>
	[Serializable]
	public class CardListDto
	{
		/// <summary>카드 리스트</summary>
		public CardDto[] cards;
		/// <summary>
		/// <para>플레이어 정보</para>
		/// </summary>
		/// <param name="cards">카드 리스트</param>
		public CardListDto(CardDto[] cards)
		{
			this.cards = cards;
		}
	}
}
