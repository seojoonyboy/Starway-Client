using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// PostDto
	/// </summary>
	[Serializable]
	public class PostDto
	{
		/// <summary>고유 번호</summary>
		public Int64 no;
		/// <summary>제목</summary>
		public String title;
		/// <summary>내용</summary>
		public String content;
		/// <summary>우편 종류      (메시지, 공지, 이벤트, 아이템, 상품 수령, 광고)</summary>
		public PostType type;
		/// <summary>우편 수령 버튼 종류      (버튼 없음, 확인, URI 이동 후 버튼 유지, URI 이동 후 삭제, 아이템 수령 후 삭제, 광고)</summary>
		public PostActionType action;
		/// <summary>URI 링크</summary>
		public String uri;
		/// <summary>첨부 아이템</summary>
		public Int32 item;
		/// <summary>첨부 아이템 수량</summary>
		public Int64 quantity;
		/// <summary>만료일(IOS 8601)</summary>
		public String expiredAt;
		/// <summary>
		/// PostDto
		/// </summary>
		/// <param name="no">고유 번호</param>
		/// <param name="title">제목</param>
		/// <param name="content">내용</param>
		/// <param name="type">우편 종류      (메시지, 공지, 이벤트, 아이템, 상품 수령, 광고)</param>
		/// <param name="action">우편 수령 버튼 종류      (버튼 없음, 확인, URI 이동 후 버튼 유지, URI 이동 후 삭제, 아이템 수령 후 삭제, 광고)</param>
		/// <param name="uri">URI 링크</param>
		/// <param name="item">첨부 아이템</param>
		/// <param name="quantity">첨부 아이템 수량</param>
		/// <param name="expiredAt">만료일(IOS 8601)</param>
		public PostDto(Int64 no, String title, String content, PostType type, PostActionType action, String uri, Int32 item, Int64 quantity, String expiredAt)
		{
			this.no = no;
			this.title = title;
			this.content = content;
			this.type = type;
			this.action = action;
			this.uri = uri;
			this.item = item;
			this.quantity = quantity;
			this.expiredAt = expiredAt;
		}
	}
}
