using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>우편 수령 버튼 종류</para>
	/// <para>(버튼 없음, 확인, URI 이동 후 버튼 유지, URI 이동 후 삭제, 아이템 수령 후 삭제, 광고)</para>
	/// </summary>
	[Serializable]
	public enum PostActionType	{
		/// <summary>NONE: 0</summary>
		NONE = 0,
		/// <summary>CONFIRM: 1</summary>
		CONFIRM = 1,
		/// <summary>URI_ALWAYS_ON: 2</summary>
		URI_ALWAYS_ON = 2,
		/// <summary>URI_AFTER_DELETE: 3</summary>
		URI_AFTER_DELETE = 3,
		/// <summary>ITEM_RECEIVE: 4</summary>
		ITEM_RECEIVE = 4,
		/// <summary>AD: 5</summary>
		AD = 5,
	}
}
