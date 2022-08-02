using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>확인을 위한 정보</para>
	/// </summary>
	[Serializable]
	public class HistoryDto
	{
		/// <summary>조회할 리소스</summary>
		public String resource;
		/// <summary>조호할 리소스 넘버</summary>
		public Int64 no;
		/// <summary>
		/// <para>확인을 위한 정보</para>
		/// </summary>
		/// <param name="resource">조회할 리소스</param>
		/// <param name="no">조호할 리소스 넘버</param>
		public HistoryDto(String resource, Int64 no)
		{
			this.resource = resource;
			this.no = no;
		}
	}
}
