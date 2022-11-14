using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>대표 Son카드를 설정하기 위한 정보</para>
	/// </summary>
	[Serializable]
	public class CardDelegateListDto
	{
		/// <summary>카드 코드</summary>
		public CardDelegateDto[] list;
		/// <summary>
		/// <para>대표 Son카드를 설정하기 위한 정보</para>
		/// </summary>
		/// <param name="list">카드 코드</param>
		public CardDelegateListDto(CardDelegateDto[] list)
		{
			this.list = list;
		}
	}
}
