using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// StageCoordDto
	/// </summary>
	[Serializable]
	public class StageCoordDto
	{
		/// <summary>구분할 수 있는 블럭 고유 번호</summary>
		public Int32 kind;
		/// <summary>좌표 x</summary>
		public Int32 x;
		/// <summary>좌표 y</summary>
		public Int32 y;
		/// <summary>
		/// StageCoordDto
		/// </summary>
		/// <param name="kind">구분할 수 있는 블럭 고유 번호</param>
		/// <param name="x">좌표 x</param>
		/// <param name="y">좌표 y</param>
		public StageCoordDto(Int32 kind, Int32 x, Int32 y)
		{
			this.kind = kind;
			this.x = x;
			this.y = y;
		}
	}
}
