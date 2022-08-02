using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>변경할 설정 값</para>
	/// </summary>
	[Serializable]
	public class SettingDto
	{
		/// <summary>언어</summary>
		public String locale;
		/// <summary>푸시 허용 여부</summary>
		public Boolean push;
		/// <summary>
		/// <para>변경할 설정 값</para>
		/// </summary>
		/// <param name="locale">언어</param>
		/// <param name="push">푸시 허용 여부</param>
		public SettingDto(String locale, Boolean push)
		{
			this.locale = locale;
			this.push = push;
		}
	}
}
