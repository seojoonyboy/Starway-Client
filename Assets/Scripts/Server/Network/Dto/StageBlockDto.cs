using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// StageBlockDto
	/// </summary>
	[Serializable]
	public class StageBlockDto
	{
		/// <summary>블럭 종류</summary>
		public Int32 kind;
		/// <summary>블럭 수</summary>
		public Int32 count;
		/// <summary>
		/// StageBlockDto
		/// </summary>
		/// <param name="kind">블럭 종류</param>
		/// <param name="count">블럭 수</param>
		public StageBlockDto(Int32 kind, Int32 count)
		{
			this.kind = kind;
			this.count = count;
		}
	}
}
