using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>우편 종류</para>
	/// <para>(메시지, 공지, 이벤트, 아이템, 상품 수령, 광고)</para>
	/// </summary>
	[Serializable]
	public enum PostType	{
		/// <summary>MESSAGE: 0</summary>
		MESSAGE = 0,
		/// <summary>NOTICE: 1</summary>
		NOTICE = 1,
		/// <summary>EVENT: 2</summary>
		EVENT = 2,
		/// <summary>ITEM: 3</summary>
		ITEM = 3,
		/// <summary>PURCHASE: 4</summary>
		PURCHASE = 4,
		/// <summary>SUBSCRIPTION: 5</summary>
		SUBSCRIPTION = 5,
		/// <summary>AD: 6</summary>
		AD = 6,
	}
}
