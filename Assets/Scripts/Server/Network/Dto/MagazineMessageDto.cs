using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>스테이지 매거진 사진 뒷면에 메시지를 작성 정보</para>
	/// </summary>
	[Serializable]
	public class MagazineMessageDto
	{
		/// <summary>매거진 픽쳐 코드</summary>
		public Int32 code;
		/// <summary>뒷면 메시지</summary>
		public String message;
		/// <summary>
		/// <para>스테이지 매거진 사진 뒷면에 메시지를 작성 정보</para>
		/// </summary>
		/// <param name="code">매거진 픽쳐 코드</param>
		/// <param name="message">뒷면 메시지</param>
		public MagazineMessageDto(Int32 code, String message)
		{
			this.code = code;
			this.message = message;
		}
	}
}
