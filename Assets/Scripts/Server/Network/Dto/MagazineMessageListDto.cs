using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>스테이지 매거진 사진 뒷면에 기록된 메시지 리스트</para>
	/// </summary>
	[Serializable]
	public class MagazineMessageListDto
	{
		/// <summary>매거진 메시지 리스트</summary>
		public MagazineMessageDto[] list;
		/// <summary>
		/// <para>스테이지 매거진 사진 뒷면에 기록된 메시지 리스트</para>
		/// </summary>
		/// <param name="list">매거진 메시지 리스트</param>
		public MagazineMessageListDto(MagazineMessageDto[] list)
		{
			this.list = list;
		}
	}
}
