using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// PartDto
	/// </summary>
	[Serializable]
	public class PartDto
	{
		/// <summary>파츠 코드</summary>
		public Int32 part;
		/// <summary>프레임 코드</summary>
		public Int32 code;
		/// <summary>
		/// PartDto
		/// </summary>
		/// <param name="part">파츠 코드</param>
		/// <param name="code">프레임 코드</param>
		public PartDto(Int32 part, Int32 code)
		{
			this.part = part;
			this.code = code;
		}
	}
}
