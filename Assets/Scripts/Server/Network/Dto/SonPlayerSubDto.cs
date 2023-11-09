using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>Son플레이어 추가 정보</para>
	/// </summary>
	[Serializable]
	public class SonPlayerSubDto
	{
		/// <summary>총 페이지 수</summary>
		public Int32 totalPage;
		/// <summary>현재 페이지</summary>
		public Int32 currentPage;
		/// <summary>아이템 리스트</summary>
		public ItemDto[] items;
		/// <summary>스테이지 클리어 보상 매거진 메시지 리스트</summary>
		public MagazineDto[] magazineMessages;
		/// <summary>카드 리스트</summary>
		public CardDto[] cards;
		/// <summary>Son카드 리스트</summary>
		public SonCardDto[] sonCards;
		/// <summary>Son테마 리워드 리스트</summary>
		public Int32[] sonThemeRewards;
		/// <summary>스코어 모드 스테이지 올 클리어 리워드 리스트</summary>
		public Int32[] stageScoreAllClearRewards;
		/// <summary>스코어 모드 시즌 리워드 리스트</summary>
		public Int32[] stageScoreSeasonRewards;
		/// <summary>리듬 곡 기록 정보 리스트</summary>
		public RhythmDto[] rhythms;
		/// <summary>리듬 곡 즐겨찾기 정보 리스트</summary>
		public Int64[] rhythmFavorite;
		/// <summary>리소스 카운팅 내역</summary>
		public CountingDto[] countings;
		/// <summary>소원(천장) 획득 내역</summary>
		public CodeValueDto[] ceilings;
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
		/// <summary>팝업 스토어</summary>
		public StorePopUpDto[] storePopUps;
		/// <summary>
		/// <para>Son플레이어 추가 정보</para>
		/// </summary>
		/// <param name="totalPage">총 페이지 수</param>
		/// <param name="currentPage">현재 페이지</param>
		/// <param name="items">아이템 리스트</param>
		/// <param name="magazineMessages">스테이지 클리어 보상 매거진 메시지 리스트</param>
		/// <param name="cards">카드 리스트</param>
		/// <param name="sonCards">Son카드 리스트</param>
		/// <param name="sonThemeRewards">Son테마 리워드 리스트</param>
		/// <param name="stageScoreAllClearRewards">스코어 모드 스테이지 올 클리어 리워드 리스트</param>
		/// <param name="stageScoreSeasonRewards">스코어 모드 시즌 리워드 리스트</param>
		/// <param name="rhythms">리듬 곡 기록 정보 리스트</param>
		/// <param name="rhythmFavorite">리듬 곡 즐겨찾기 정보 리스트</param>
		/// <param name="countings">리소스 카운팅 내역</param>
		/// <param name="ceilings">소원(천장) 획득 내역</param>
		/// <param name="dailyEvents">일일 보상 이벤트 리스트</param>
		/// <param name="missions">활성화된 미션 리스트</param>
		/// <param name="subscription">구독 정보</param>
		/// <param name="buffs">활성화된 버프 리스트</param>
		/// <param name="storePopUps">팝업 스토어</param>
		public SonPlayerSubDto(Int32 totalPage, Int32 currentPage, ItemDto[] items, MagazineDto[] magazineMessages, CardDto[] cards, SonCardDto[] sonCards, Int32[] sonThemeRewards, Int32[] stageScoreAllClearRewards, Int32[] stageScoreSeasonRewards, RhythmDto[] rhythms, Int64[] rhythmFavorite, CountingDto[] countings, CodeValueDto[] ceilings, DailyDto[] dailyEvents, MissionDto[] missions, SubscriptionDto subscription, BuffDto[] buffs, StorePopUpDto[] storePopUps)
		{
			this.totalPage = totalPage;
			this.currentPage = currentPage;
			this.items = items;
			this.magazineMessages = magazineMessages;
			this.cards = cards;
			this.sonCards = sonCards;
			this.sonThemeRewards = sonThemeRewards;
			this.stageScoreAllClearRewards = stageScoreAllClearRewards;
			this.stageScoreSeasonRewards = stageScoreSeasonRewards;
			this.rhythms = rhythms;
			this.rhythmFavorite = rhythmFavorite;
			this.countings = countings;
			this.ceilings = ceilings;
			this.dailyEvents = dailyEvents;
			this.missions = missions;
			this.subscription = subscription;
			this.buffs = buffs;
			this.storePopUps = storePopUps;
		}
	}
}
