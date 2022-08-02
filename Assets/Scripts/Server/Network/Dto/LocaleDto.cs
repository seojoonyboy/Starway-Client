using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// LocaleDto
	/// </summary>
	[Serializable]
	public class LocaleDto
	{
		/// <summary>지역 코드</summary>
		public String region;
		/// <summary>내용</summary>
		public String text;
		/// <summary>
		/// LocaleDto
		/// </summary>
		/// <param name="region">지역 코드</param>
		/// <param name="text">내용</param>
		public LocaleDto(String region, String text)
		{
			this.region = region;
			this.text = text;
		}
	}
}
