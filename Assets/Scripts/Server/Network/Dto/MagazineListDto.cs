using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>스페셜 매거진과 스테이지 매거진 사진 뒷면에 기록된 메시지 리스트</para>
	/// </summary>
	[Serializable]
	public class MagazineListDto
	{
		/// <summary>매거진 사진 리스트</summary>
		public MagazineDto[] stages;
		/// <summary>매거진 사진 리스트</summary>
		public MagazineDto[] specials;
		/// <summary>
		/// <para>스페셜 매거진과 스테이지 매거진 사진 뒷면에 기록된 메시지 리스트</para>
		/// </summary>
		/// <param name="stages">매거진 사진 리스트</param>
		/// <param name="specials">매거진 사진 리스트</param>
		public MagazineListDto(MagazineDto[] stages, MagazineDto[] specials)
		{
			this.stages = stages;
			this.specials = specials;
		}
	}
}
