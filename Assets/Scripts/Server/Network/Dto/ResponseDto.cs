using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// ResponseDto
	/// </summary>
	[Serializable]
	public class ResponseDto<T>
	{
		/// <summary>처리 결과 코드</summary>
		public UInt16 code;
		/// <summary>서버 처리가 정상적으로 진행됐을 경우 결과 데이터</summary>
		public T data;
		/// <summary>에러가 발생했을 경우 클라이언트에서 처리할 방식 정의</summary>
		public ErrorDto error;
		/// <summary>서버 처리 시간(IOS 8601)</summary>
		public String time;
		/// <summary>갱신이 필요한 내용</summary>
		public InvokeDto[] invokes;
		/// <summary>
		/// ResponseDto
		/// </summary>
		/// <param name="code">처리 결과 코드</param>
		/// <param name="time">서버 처리 시간(IOS 8601)</param>
		/// <param name="invokes">갱신이 필요한 내용</param>
		public ResponseDto(UInt16 code, String time, InvokeDto[] invokes)
		{
			this.code = code;
			this.time = time;
			this.invokes = invokes;
		}
	}
}
