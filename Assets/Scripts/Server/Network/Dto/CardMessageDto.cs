using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>Son카드 뒷면 메시지 등록을 위한 정보</para>
	/// </summary>
	[Serializable]
	public class CardMessageDto
	{
		/// <summary>카드 코드</summary>
		public Int32 code;
		/// <summary>뒷면 배경에 지정할 메시지</summary>
		public String message;
		/// <summary>
		/// <para>Son카드 뒷면 메시지 등록을 위한 정보</para>
		/// </summary>
		/// <param name="code">카드 코드</param>
		/// <param name="message">뒷면 배경에 지정할 메시지</param>
		public CardMessageDto(Int32 code, String message)
		{
			this.code = code;
			this.message = message;
		}
	}
}
