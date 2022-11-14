using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>카드 꾸미기 결과 정보</para>
	/// </summary>
	[Serializable]
	public class GachaPartsResponseDto
	{
		/// <summary>카드 정보</summary>
		public SonCardDto card;
		/// <summary>변동된 아이템 정보</summary>
		public AcquiredItemDto item;
		/// <summary>
		/// <para>카드 꾸미기 결과 정보</para>
		/// </summary>
		/// <param name="card">카드 정보</param>
		/// <param name="item">변동된 아이템 정보</param>
		public GachaPartsResponseDto(SonCardDto card, AcquiredItemDto item)
		{
			this.card = card;
			this.item = item;
		}
	}
}
