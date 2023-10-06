using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>변경할 대표 화보 사진 코드</para>
	/// </summary>
	[Serializable]
	public class MagazineCodeDto
	{
		/// <summary>매거진 종류      (스테이지, 스페셜)</summary>
		public MagazineKind kind;
		/// <summary>매거진 사진 코드</summary>
		public Int32 code;
		/// <summary>
		/// <para>변경할 대표 화보 사진 코드</para>
		/// </summary>
		/// <param name="kind">매거진 종류      (스테이지, 스페셜)</param>
		/// <param name="code">매거진 사진 코드</param>
		public MagazineCodeDto(MagazineKind kind, Int32 code)
		{
			this.kind = kind;
			this.code = code;
		}
	}
}
