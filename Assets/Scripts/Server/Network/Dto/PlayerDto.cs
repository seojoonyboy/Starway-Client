using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>플레이어 정보</para>
	/// </summary>
	[Serializable]
	public class PlayerDto
	{
		/// <summary>플레이어 UID</summary>
		public UInt32 uid;
		/// <summary>플레이어 이름(닉네임)</summary>
		public String name;
		/// <summary>언어</summary>
		public String locale;
		/// <summary>장착된 프로필 이미지 코드</summary>
		public Int32 profile;
		/// <summary>소유하고 있는 프로필 이미지 코드 리스트</summary>
		public Int32[] profiles;
		/// <summary>대표카드</summary>
		public CardDto[] delegateCards;
		/// <summary>대표 화보 사진</summary>
		public UInt32 delegatePhoto;
		/// <summary>대표 화보 사진의 매거진 종류      (스테이지, 스페셜)</summary>
		public MagazineKind delegatePhotoKind;
		/// <summary>보유한 카드 종류 수</summary>
		public UInt32 collectCount;
		/// <summary>스테이지 연속 클리어 수</summary>
		public UInt32 stageContinuousClear;
		/// <summary>사용 가능한 소지 아이템</summary>
		public UsableItemDto[] usableItems;
		/// <summary>활성화 된 아이템</summary>
		public ActiveItemDto[] activeItems;
		/// <summary>리소스 카운팅 내역</summary>
		public CountingDto[] countings;
		/// <summary>스테이지 진행 상황</summary>
		public StageDto[] stages;
		/// <summary>일일 보상 이벤트 리스트</summary>
		public DailyDto[] dailyEvents;
		/// <summary>활성화된 미션 리스트</summary>
		public MissionDto[] missions;
		/// <summary>패스 진행 상황</summary>
		public PassDto pass;
		/// <summary>구독 정보</summary>
		public SubscriptionDto subscription;
		/// <summary>활성화된 버프 리스트</summary>
		public BuffDto[] buffs;
		/// <summary>
		/// <para>플레이어 정보</para>
		/// </summary>
		/// <param name="uid">플레이어 UID</param>
		/// <param name="name">플레이어 이름(닉네임)</param>
		/// <param name="locale">언어</param>
		/// <param name="profile">장착된 프로필 이미지 코드</param>
		/// <param name="profiles">소유하고 있는 프로필 이미지 코드 리스트</param>
		/// <param name="delegateCards">대표카드</param>
		/// <param name="delegatePhoto">대표 화보 사진</param>
		/// <param name="delegatePhotoKind">대표 화보 사진의 매거진 종류      (스테이지, 스페셜)</param>
		/// <param name="collectCount">보유한 카드 종류 수</param>
		/// <param name="stageContinuousClear">스테이지 연속 클리어 수</param>
		/// <param name="usableItems">사용 가능한 소지 아이템</param>
		/// <param name="activeItems">활성화 된 아이템</param>
		/// <param name="countings">리소스 카운팅 내역</param>
		/// <param name="stages">스테이지 진행 상황</param>
		/// <param name="dailyEvents">일일 보상 이벤트 리스트</param>
		/// <param name="missions">활성화된 미션 리스트</param>
		/// <param name="subscription">구독 정보</param>
		/// <param name="buffs">활성화된 버프 리스트</param>
		public PlayerDto(UInt32 uid, String name, String locale, Int32 profile, Int32[] profiles, CardDto[] delegateCards, UInt32 delegatePhoto, MagazineKind delegatePhotoKind, UInt32 collectCount, UInt32 stageContinuousClear, UsableItemDto[] usableItems, ActiveItemDto[] activeItems, CountingDto[] countings, StageDto[] stages, DailyDto[] dailyEvents, MissionDto[] missions, SubscriptionDto subscription, BuffDto[] buffs)
		{
			this.uid = uid;
			this.name = name;
			this.locale = locale;
			this.profile = profile;
			this.profiles = profiles;
			this.delegateCards = delegateCards;
			this.delegatePhoto = delegatePhoto;
			this.delegatePhotoKind = delegatePhotoKind;
			this.collectCount = collectCount;
			this.stageContinuousClear = stageContinuousClear;
			this.usableItems = usableItems;
			this.activeItems = activeItems;
			this.countings = countings;
			this.stages = stages;
			this.dailyEvents = dailyEvents;
			this.missions = missions;
			this.subscription = subscription;
			this.buffs = buffs;
		}
	}
}
