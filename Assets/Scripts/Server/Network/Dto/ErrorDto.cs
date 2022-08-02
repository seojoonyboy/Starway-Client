using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// ErrorDto
	/// </summary>
	[Serializable]
	public class ErrorDto
	{
		/// <summary>서버에서 권장하는 재시작 여부. 클라이언트에서 무시하고 재시작 안 할 수도 있음.</summary>
		public Boolean needRestart;
		/// <summary>재시도 가능 여부. 재시도 불가능한 패킷을 다시 보낼 경우 서버에서 처리하지 않음.</summary>
		public Boolean canRetry;
		/// <summary>서버에서 권장하는 메시지 표시 여부. 클라이언트에서 무시하고 메시지 표시 안 할 수도 있음.</summary>
		public Boolean needPrint;
		/// <summary>
		/// ErrorDto
		/// </summary>
		/// <param name="needRestart">서버에서 권장하는 재시작 여부. 클라이언트에서 무시하고 재시작 안 할 수도 있음.</param>
		/// <param name="canRetry">재시도 가능 여부. 재시도 불가능한 패킷을 다시 보낼 경우 서버에서 처리하지 않음.</param>
		/// <param name="needPrint">서버에서 권장하는 메시지 표시 여부. 클라이언트에서 무시하고 메시지 표시 안 할 수도 있음.</param>
		public ErrorDto(Boolean needRestart, Boolean canRetry, Boolean needPrint)
		{
			this.needRestart = needRestart;
			this.canRetry = canRetry;
			this.needPrint = needPrint;
		}
	}
}
