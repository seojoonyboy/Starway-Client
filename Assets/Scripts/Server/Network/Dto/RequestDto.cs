using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// RequestDto
	/// </summary>
	[Serializable]
	public class RequestDto<T>
	{
		/// <summary>이 데이터로 재요청한 횟수</summary>
		public UInt16 no;
		/// <summary>데이터</summary>
		public T data;
		/// <summary>데이터의 해시 값. 네트워크 등의 문제로 똑같은 패킷을 중복 처리하는 것을 방지하기 위함</summary>
		public String hash;
		/// <summary>클라이언트에서 패킷을 생성한 시간(IOS 8601)</summary>
		public String time;
		/// <summary>
		/// RequestDto
		/// </summary>
		/// <param name="no">이 데이터로 재요청한 횟수</param>
		/// <param name="data">데이터</param>
		/// <param name="hash">데이터의 해시 값. 네트워크 등의 문제로 똑같은 패킷을 중복 처리하는 것을 방지하기 위함</param>
		/// <param name="time">클라이언트에서 패킷을 생성한 시간(IOS 8601)</param>
		public RequestDto(UInt16 no, T data, String hash, String time)
		{
			this.no = no;
			this.data = data;
			this.hash = hash;
			this.time = time;
		}
	}
}
