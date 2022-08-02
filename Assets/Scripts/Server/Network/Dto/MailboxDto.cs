using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>해당 카드 뽑기 회차에 획득한 아이템 정보</para>
	/// </summary>
	[Serializable]
	public class MailboxDto
	{
		/// <summary>우편 리스트</summary>
		public PostDto[] posts;
		/// <summary>읽지 않은 우편 수</summary>
		public Int32 count;
		/// <summary>
		/// <para>해당 카드 뽑기 회차에 획득한 아이템 정보</para>
		/// </summary>
		/// <param name="posts">우편 리스트</param>
		/// <param name="count">읽지 않은 우편 수</param>
		public MailboxDto(PostDto[] posts, Int32 count)
		{
			this.posts = posts;
			this.count = count;
		}
	}
}
