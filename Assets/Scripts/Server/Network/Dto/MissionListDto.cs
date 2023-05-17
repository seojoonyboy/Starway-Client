using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>활성화된 일일/주간 미션 리스트 정보</para>
	/// </summary>
	[Serializable]
	public class MissionListDto
	{
		/// <summary>활성화된 미션 리스트</summary>
		public MissionDto[] list;
		/// <summary>
		/// <para>활성화된 일일/주간 미션 리스트 정보</para>
		/// </summary>
		/// <param name="list">활성화된 미션 리스트</param>
		public MissionListDto(MissionDto[] list)
		{
			this.list = list;
		}
	}
}
