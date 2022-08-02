using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>카드 등급 상승 보상을 받기 위한 정보</para>
	/// </summary>
	[Serializable]
	public class CardUpgradeDto
	{
		/// <summary>카드 코드</summary>
		public Int32 code;
		/// <summary>업그레이드할 등급</summary>
		public Int32 grade;
		/// <summary>
		/// <para>카드 등급 상승 보상을 받기 위한 정보</para>
		/// </summary>
		/// <param name="code">카드 코드</param>
		/// <param name="grade">업그레이드할 등급</param>
		public CardUpgradeDto(Int32 code, Int32 grade)
		{
			this.code = code;
			this.grade = grade;
		}
	}
}
