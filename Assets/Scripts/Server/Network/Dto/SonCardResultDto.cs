using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>카드 꾸미기 후 변경된 플레이어 아이템 정보</para>
	/// </summary>
	[Serializable]
	public class SonCardResultDto
	{
		/// <summary>변경된 카드 정보</summary>
		public SonCardDto card;
		/// <summary>스테이지 시작으로 변동된 아이템 정보</summary>
		public AcquiredItemDto item;
		/// <summary>
		/// <para>카드 꾸미기 후 변경된 플레이어 아이템 정보</para>
		/// </summary>
		/// <param name="card">변경된 카드 정보</param>
		/// <param name="item">스테이지 시작으로 변동된 아이템 정보</param>
		public SonCardResultDto(SonCardDto card, AcquiredItemDto item)
		{
			this.card = card;
			this.item = item;
		}
	}
}
