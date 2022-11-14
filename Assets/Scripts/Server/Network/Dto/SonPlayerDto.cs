using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>Son플레이어 정보</para>
	/// </summary>
	[Serializable]
	public class SonPlayerDto
	{
		/// <summary>플레이어 UID</summary>
		public UInt32 uid;
		/// <summary>플레이어 이름(닉네임)</summary>
		public String name;
		/// <summary>언어</summary>
		public String locale;
		/// <summary>장착된 프로필 이미지 코드</summary>
		public Int32 profile;
		/// <summary>대표카드</summary>
		public CardDto[] delegateCards;
		/// <summary>대표 화보 사진</summary>
		public UInt32 delegatePhoto;
		/// <summary>대표 화보 사진의 매거진 종류      (스테이지, 스페셜)</summary>
		public MagazineKind delegatePhotoKind;
		/// <summary>보유한 카드 종류 수</summary>
		public UInt32 collectCount;
		/// <summary>보유한 Son카드 종류 수</summary>
		public UInt32 collectSonCount;
		/// <summary>스테이지 연속 클리어 수</summary>
		public UInt32 stageContinuousClear;
		/// <summary>스테이지 진행 상황</summary>
		public StageDto[] stages;
		/// <summary>
		/// <para>Son플레이어 정보</para>
		/// </summary>
		/// <param name="uid">플레이어 UID</param>
		/// <param name="name">플레이어 이름(닉네임)</param>
		/// <param name="locale">언어</param>
		/// <param name="profile">장착된 프로필 이미지 코드</param>
		/// <param name="delegateCards">대표카드</param>
		/// <param name="delegatePhoto">대표 화보 사진</param>
		/// <param name="delegatePhotoKind">대표 화보 사진의 매거진 종류      (스테이지, 스페셜)</param>
		/// <param name="collectCount">보유한 카드 종류 수</param>
		/// <param name="collectSonCount">보유한 Son카드 종류 수</param>
		/// <param name="stageContinuousClear">스테이지 연속 클리어 수</param>
		/// <param name="stages">스테이지 진행 상황</param>
		public SonPlayerDto(UInt32 uid, String name, String locale, Int32 profile, CardDto[] delegateCards, UInt32 delegatePhoto, MagazineKind delegatePhotoKind, UInt32 collectCount, UInt32 collectSonCount, UInt32 stageContinuousClear, StageDto[] stages)
		{
			this.uid = uid;
			this.name = name;
			this.locale = locale;
			this.profile = profile;
			this.delegateCards = delegateCards;
			this.delegatePhoto = delegatePhoto;
			this.delegatePhotoKind = delegatePhotoKind;
			this.collectCount = collectCount;
			this.collectSonCount = collectSonCount;
			this.stageContinuousClear = stageContinuousClear;
			this.stages = stages;
		}
	}
}
