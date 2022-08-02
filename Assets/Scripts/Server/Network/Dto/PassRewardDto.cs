using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// PassRewardDto
	/// </summary>
	[Serializable]
	public class PassRewardDto
	{
		/// <summary>보상 코드</summary>
		public Int32 code;
		/// <summary>일반 보상 받았는지 유무</summary>
		public Boolean normal;
		/// <summary>프리미엄 보상 받았는지 유무</summary>
		public Boolean premium;
		/// <summary>
		/// PassRewardDto
		/// </summary>
		/// <param name="code">보상 코드</param>
		/// <param name="normal">일반 보상 받았는지 유무</param>
		/// <param name="premium">프리미엄 보상 받았는지 유무</param>
		public PassRewardDto(Int32 code, Boolean normal, Boolean premium)
		{
			this.code = code;
			this.normal = normal;
			this.premium = premium;
		}
	}
}
