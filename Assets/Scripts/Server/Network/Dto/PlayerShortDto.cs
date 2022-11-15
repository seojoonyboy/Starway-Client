using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>조회 결과</para>
	/// </summary>
	[Serializable]
	public class PlayerShortDto
	{
		/// <summary>플레이어 UID</summary>
		public UInt32 uid;
		/// <summary>플레이어 이름(닉네임)</summary>
		public String name;
		/// <summary>플레이어 스테이지 레벨</summary>
		public Int32 stageLevel;
		/// <summary>플레이어 챌린지 레벨</summary>
		public Int32 challengeLevel;
		/// <summary>장착된 프로필 이미지 코드</summary>
		public Int32 profile;
		/// <summary>대표카드</summary>
		public CardDto[] delegateCards;
		/// <summary>대표 Son카드</summary>
		public SonCardDto[] delegateSonCards;
		/// <summary>대표 화보 사진</summary>
		public UInt32 delegatePhoto;
		/// <summary>대표 화보 사진의 매거진 종류      (스테이지, 스페셜)</summary>
		public MagazineKind delegatePhotoKind;
		/// <summary>보유한 카드 종류 수</summary>
		public UInt32 collectCount;
		/// <summary>
		/// <para>조회 결과</para>
		/// </summary>
		/// <param name="uid">플레이어 UID</param>
		/// <param name="name">플레이어 이름(닉네임)</param>
		/// <param name="stageLevel">플레이어 스테이지 레벨</param>
		/// <param name="challengeLevel">플레이어 챌린지 레벨</param>
		/// <param name="profile">장착된 프로필 이미지 코드</param>
		/// <param name="delegateCards">대표카드</param>
		/// <param name="delegateSonCards">대표 Son카드</param>
		/// <param name="delegatePhoto">대표 화보 사진</param>
		/// <param name="delegatePhotoKind">대표 화보 사진의 매거진 종류      (스테이지, 스페셜)</param>
		/// <param name="collectCount">보유한 카드 종류 수</param>
		public PlayerShortDto(UInt32 uid, String name, Int32 stageLevel, Int32 challengeLevel, Int32 profile, CardDto[] delegateCards, SonCardDto[] delegateSonCards, UInt32 delegatePhoto, MagazineKind delegatePhotoKind, UInt32 collectCount)
		{
			this.uid = uid;
			this.name = name;
			this.stageLevel = stageLevel;
			this.challengeLevel = challengeLevel;
			this.profile = profile;
			this.delegateCards = delegateCards;
			this.delegateSonCards = delegateSonCards;
			this.delegatePhoto = delegatePhoto;
			this.delegatePhotoKind = delegatePhotoKind;
			this.collectCount = collectCount;
		}
	}
}
