using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;

using Snowballs.Util;
using Snowballs.Client.Scene;
using Snowballs.Client.Type;
using Snowballs.Client.Model;
using Snowballs.Client.View;
using Snowballs.Client.Controller;
using Snowballs.Client.Ext.Event;
using Snowballs.Client.Foundation;
using MissionType = Snowballs.Client.Type.MissionType;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Network.API;
using Snowballs.Network.Dto;

#if UNITY_IOS
using Unity.Advertisement.IosSupport;
using UnityEngine.iOS;
#endif
/// <summary>
///  공통으로 처리해야하는 함수 추가해서 사용.
/// </summary>
public static class CommonProcessController
{

#if UNITY_IOS
    public static void CheckAppTrackingTransparency(Action callback)
    {
        // check with iOS to see if the user has accepted or declined tracking
        ATTrackingStatusBinding.AuthorizationTrackingStatus status = ATTrackingStatusBinding.GetAuthorizationTrackingStatus();
        Version currentVersion = new Version(Device.systemVersion);
        Version ios14 = new Version("14.5");

        Debug.Log("status : " + status);
        Debug.Log("currentVersion : " + currentVersion.ToString());

        if (status == ATTrackingStatusBinding.AuthorizationTrackingStatus.NOT_DETERMINED && currentVersion >= ios14)
        {
            Debug.Log("Unity iOS Support: Requesting iOS App Tracking Transparency native dialog.");
            ATTrackingStatusBinding.RequestAuthorizationTracking(AuthorizationTrackingReceived);
        }
        else
        {
            callback();
        }
    }

    public static void AuthorizationTrackingReceived(int status)
    {
        Debug.LogFormat("Tracking status received: {0}", status);
    }

#endif



    public static void BuyDiamond(StoreStorage.DiamondStoreData data, string sku, string purchaseData, string appAccountToken, PurchaseController.OnResponseFromGameServerCallback cb)
    {
        var networkManager = GameScene.Instance.NetworkManager;

        // 플레이어의 DiaStore 해당 코드 상품 구매 카운트.
        // 서버에게 넘겨줄 RequestDto<StoreBuyDto> 반환
        var (requestDto, buyNo) = GetDiaRequestDto(data, purchaseData, appAccountToken);

        networkManager.BuyDiamond(requestDto, (response) =>
        {
            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
            {
                // BuyDiamond에 성공했으니 finishTransaction 처리.
                cb(response, buyNo, data.Code);
            }
            else
            {
                cb(response, buyNo, data.Code);
            }
        });
    }

    public enum AckType
    {
        None = 0,
        Recommend = 1,
        Diamond = 2,
        Gold = 3,
        Mileage = 4,
        StagePurchase = 5,
        PopupStore = 6,
    }

    public static void Ack(AckType ackType, int buyNo, int dataCode, PurchaseController.OnAckResponseFromGameServerCallback cb)
    {
        string resource = string.Empty;

        switch (ackType)
        {
            case AckType.Recommend:
                resource = "RecommendStore";
                break;

            case AckType.Diamond:
                resource = "DiaStore";
                break;

            case AckType.Gold:
                resource = "GoldStore";
                break;

            case AckType.Mileage:
                resource = "MileageStore";
                break;

            case AckType.StagePurchase:
                resource = "StagePurchaseInfo";
                break;
            
            case AckType.PopupStore:
                resource = "PopUpStore";
                break;
        }

        HistoryDto dto = new HistoryDto(resource, buyNo);

        RequestDto<HistoryDto> requestDto = new RequestDto<HistoryDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
        var networkManager = GameScene.Instance.NetworkManager;
        networkManager.Ack(requestDto, ackResponse =>
        {
            if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
            {
                switch (ackType)
                {
                    case AckType.Recommend:
                        GameStorage.PlayerStorage.UpdateRecommendCount(dataCode);
                        break;

                    case AckType.Diamond:
                        GameStorage.PlayerStorage.UpdateDiaCount(dataCode);
                        break;

                    case AckType.Gold:
                        GameStorage.PlayerStorage.UpdateGoldCount(dataCode);
                        break;

                    case AckType.Mileage:
                        GameStorage.PlayerStorage.UpdateMileageCount(dataCode);
                        break;

                    case AckType.StagePurchase:
                        GameStorage.PlayerStorage.UpdateStagePurchaseCount(dataCode);
                        break;
                    
                    case AckType.PopupStore:
                        GameStorage.PlayerStorage.UpdatePopupStoreCount(dataCode);
                        break;
                }
                cb(ackResponse);
            }
            else
            {
                cb(ackResponse);
            }
        });
    }

    public static void BuyGold(StoreStorage.GoldStoreData data, PaymentItem currencyItem, PurchaseController.OnResponseFromGameServerCallback cb)
    {
        var networkManager = GameScene.Instance.NetworkManager;

        // 플레어의 골드 바이 토탈 카운트.
        int buyNo = (int)GameStorage.Instance.GetStorage<PlayerStorage>().GetGoldStoreCounting(data.Code).total + 1;

        Debug.Log("buyNo = " + buyNo);
        StoreBuyDto dto = new StoreBuyDto(data.Code, 0, buyNo, false, (int)currencyItem, GameStorage.PlayerStorage.GetCurrencyItemValue(currencyItem), string.Empty, string.Empty);

        RequestDto<StoreBuyDto> requestDto = new RequestDto<StoreBuyDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
        networkManager.BuyGold(requestDto, (response) =>
        {
            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
            {
                GameStorage.PlayerStorage.ConsumeGoods(currencyItem, data.GoodsPrice);
                cb(response, buyNo, data.Code);
            }
            else
            {
                cb(response, buyNo, data.Code);
            }
        });
    }

    public static void BuyByMileage(StoreStorage.MileageStoreData data, PaymentItem currencyItem, PurchaseController.OnResponseFromGameServerCallback cb)
    {
        var networkManager = GameScene.Instance.NetworkManager;

        // 플레어의 마일리지 바이 토탈 카운트.
        int buyNo = (int)GameStorage.Instance.GetStorage<PlayerStorage>().GetMileageStoreCounting(data.Code).total + 1;

        Debug.Log("buyNo = " + buyNo);
        MileageStoreBuyDto dto = new MileageStoreBuyDto(data.Code, GameStorage.StoreStorage.CurrentMileageStoreCode, buyNo, (int)currencyItem, GameStorage.PlayerStorage.GetCurrencyItemValue(currencyItem));

        RequestDto<MileageStoreBuyDto> requestDto = new RequestDto<MileageStoreBuyDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
        networkManager.BuyByMileage(requestDto, (response) =>
        {
            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
            {
                GameStorage.PlayerStorage.ConsumeGoods(currencyItem, data.GoodsPrice);
                cb(response, buyNo, data.Code);
            }
            else
            {
                cb(response, buyNo, data.Code);
            }
        });
    }


    public static void BuyChance(StagePurchaseInfo data, PaymentItem currencyItem, PurchaseController.OnResponseFromGameServerCallback cb)
    {
        var networkManager = GameScene.Instance.NetworkManager;

        // 플레어의 마일리지 바이 토탈 카운트.
        int buyNo = (int)GameStorage.Instance.GetStorage<PlayerStorage>().GetStagePurchaseCounting(data.Code).total + 1;

        Debug.Log("buyNo = " + buyNo);
        StageChanceDto dto = new StageChanceDto(data.Code, buyNo, GameStorage.PlayerStorage.GetCurrencyItemValue(currencyItem));

        RequestDto<StageChanceDto> requestDto = new RequestDto<StageChanceDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
        networkManager.BuyChance(requestDto, (response) =>
        {
            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
            {
                GameStorage.PlayerStorage.ConsumeGoods(currencyItem, data.PriceValue);
                cb(response, buyNo, data.Code);
            }
            else
            {
                cb(response, buyNo, data.Code);
            }
        });
    }




    public static void BuyFromRecommend(
        StoreStorage.RecommendStoreData data, 
        PaymentItem currencyItem, 
        string sku, 
        string purchaseData, 
        string appAccountToken, 
        PurchaseController.OnResponseFromGameServerCallback cb)
    {
        var networkManager = GameScene.Instance.NetworkManager;
        
        // 서버에게 넘겨줄 RequestDto<StoreBuyDto> 반환
        var (requestDto,buyNo) = GetRecommendRequestDto(data, currencyItem, sku, purchaseData, appAccountToken);

        networkManager.BuyFromRecommend(requestDto, (response) =>
        {
            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
            {
                if ((RecommendProductType)data.StoreData.GoodsType == RecommendProductType.Pass)
                {
                    //PlayerStorage 갱신 [프리미엄 구독 상태로 변경]
                    PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
                    playerStorage.PlayerSubDto.pass.isPremium = true;
                
                    //EventStorage 갱신 [프리미엄 구독 상태로 변경]
                    EventStorage eventStorage = GameStorage.Instance.GetStorage<EventStorage>();
                    var targetEventData = eventStorage.GetPassEventData(playerStorage.PlayerSubDto.pass.code);
                    targetEventData.passDto.isPremium = true;
                }

                // BuyFromRecommend 성공했으니 finishTransaction 처리.
                cb(response, buyNo, data.Code);
            }
            else
            {
                cb(response, buyNo, data.Code);
            }
        });
    }

    public static void BuyFromPopUp(
        PopupStoreStorage.PopupStoreData data, 
        PaymentItem currencyItem, 
        string sku,
        string purchaseData, 
        string appAccountToken, 
        PurchaseController.OnResponseFromGameServerCallback cb)
    {
        var networkManager = GameScene.Instance.NetworkManager;
        
        // 서버에게 넘겨줄 RequestDto<StoreBuyDto> 반환
        var (requestDto,buyNo) = GetPopupStoreRequestDto(data, currencyItem, sku, purchaseData, appAccountToken);

        networkManager.BuyFromPopUp(requestDto, (response) =>
        {
            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
            {
                // BuyFromRecommend 성공했으니 finishTransaction 처리.
                cb(response, buyNo, data.Code);
            }
            else
            {
                cb(response, buyNo, data.Code);
            }
        });
    }

    private static void SetInAppCode(string sku,PaymentItem currencyItem,out bool isInApp, out int currencyItemValue, out int beforeCurrencyValue)
    {
        isInApp = false;
        currencyItemValue = 0;
        beforeCurrencyValue = 0;
        
        // 인앱 상품이다.
        if (!string.IsNullOrEmpty(sku))
        {
            isInApp = true;
#if UNITY_IOS
           // appAccountToken = Guid.NewGuid().ToString();
          //  PurchaseController.SetApplicationUsername(appAccountToken);
#endif
        }
        // 인앱상품이 아니다.
        else
        {
            currencyItemValue = (int)currencyItem;
            beforeCurrencyValue = GameStorage.PlayerStorage.GetCurrencyItemValue(currencyItem);
        }
    }
    
    private static int GetMemberShipCode(StoreStorage.RecommendStoreData data,string sku)
    {
        int membershipCode = 0;
        
        if ((RecommendProductType)data.StoreData.GoodsType == RecommendProductType.Subscription)
        {
            var memberShipList = SBDataSheet.Instance.GetMembershipInfoListByBundle(data.Code);
            foreach (MembershipInfo mebership in memberShipList)
            {
                if (Application.platform == RuntimePlatform.Android)
                {
                    if (mebership.GoogleSku.Equals(sku))
                    {
                        membershipCode = mebership.Code;
                        break;
                    }
                }
                else if (Application.platform == RuntimePlatform.IPhonePlayer)
                {
                    if (mebership.AppleSku.Equals(sku))
                    {
                        membershipCode = mebership.Code;
                        break;
                    }
                }
            }
        }
        return membershipCode;
    }
    
    public static (RequestDto<StoreBuyDto>,int) GetRecommendRequestDto(
        StoreStorage.RecommendStoreData data, 
        PaymentItem currencyItem, 
        string sku, 
        string purchaseData, 
        string appAccountToken)
    {
        var membershipCode = GetMemberShipCode(data, sku);
        int buyNo = (int)GameStorage.Instance.GetStorage<PlayerStorage>().GetRecommendStoreCounting(data.Code).total + 1;
        
        Debug.Log("buyNo = " + buyNo);
        
        SetInAppCode(sku, currencyItem, out var isInApp, out var currencyItemValue, out var beforeCurrencyValue);
            
        StoreBuyDto dto = new StoreBuyDto(data.Code, membershipCode, buyNo, isInApp, currencyItemValue, beforeCurrencyValue, purchaseData, appAccountToken);
        RequestDto<StoreBuyDto> requestDto = new RequestDto<StoreBuyDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
        return (requestDto, buyNo);
    }

    public static (RequestDto<StoreBuyDto>, int) GetPopupStoreRequestDto(
        PopupStoreStorage.PopupStoreData data,
        PaymentItem currencyItem, 
        string sku, 
        string purchaseData, 
        string appAccountToken)
    {
        int buyNo = (int)GameStorage.PlayerStorage.GetPopupStoreCounting(data.Code).total + 1;
        
        SBDebug.Log(string.Format("PopupStore code {0}, buyNo : {1}", data.Code, buyNo));
        
        SetInAppCode(sku, currencyItem, out var isInApp, out var currencyItemValue, out var beforeCurrencyValue);
        
        StoreBuyDto dto = new StoreBuyDto(
            data.Code, 
            0, 
            buyNo, 
            isInApp, 
            currencyItemValue, 
            beforeCurrencyValue,
            purchaseData, 
            appAccountToken
        );
        
        RequestDto<StoreBuyDto> requestDto = new RequestDto<StoreBuyDto>(
            0,
            dto, 
            Guid.NewGuid().ToString(), 
            SBTime.Instance.ISOServerTime
        );
        
        return (requestDto, buyNo);
    }
    
    public static (RequestDto<StoreBuyDto>,int) GetDiaRequestDto(StoreStorage.DiamondStoreData data, string purchaseData, string appAccountToken)
    {
        // 플레이어의 DiaStore 해당 코드 상품 구매 카운트.
        int buyNo = (int)GameStorage.Instance.GetStorage<PlayerStorage>().GetDiaStoreCounting(data.Code).total + 1;
        Debug.Log("buyNo = " + buyNo);
        // string appAccountToken = string.Empty;
#if !UNITY_IOS
        //    appAccountToken = Guid.NewGuid().ToString();
        //    PurchaseController.SetApplicationUsername(appAccountToken);
#endif
        StoreBuyDto dto = new StoreBuyDto(data.Code, 0, buyNo, true, 0, 0, purchaseData, appAccountToken);
        RequestDto<StoreBuyDto> requestDto = new RequestDto<StoreBuyDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
        return (requestDto,buyNo);
    }

    public static void SeasonRank(int seasonCode, Action<bool> callback)
    {
        var networkManager = GameScene.Instance.NetworkManager;

        CodeDto dto = new CodeDto(seasonCode);

        RequestDto<CodeDto> requestDto = new RequestDto<CodeDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
        networkManager.SeasonRank(requestDto, (response) =>
        {
            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
            {
                GameStorage.ScoreModeStorage.SetSeasonScoreRankData(seasonCode, response.data);
                callback(true);
            }
            else
            {
                callback(false);
            }
        });
    }


    public static void WeekdailyMission(Action<ResponseCode> callback)
    {
        var networkManager = GameScene.Instance.NetworkManager;

        networkManager.GetWeekdailyMission((response) =>
        {
            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
            {
                GameStorage.MissionStorage.UpdateUserDailyWeeklyMissionData(response.data.list);
                GameStorage.MissionStorage.DailyWeeklyMissionUserDataSetTime = SBTime.Instance.ServerTime;

                callback((ResponseCode)response.code);
            }
            else
            {
                callback((ResponseCode)response.code);
            }
        });
    }


    public static void EventMission(int missionInfoCode, Action<bool> callback)
    {
        var networkManager = GameScene.Instance.NetworkManager;

        CodeDto dto = new CodeDto(missionInfoCode);

        RequestDto<CodeDto> requestDto = new RequestDto<CodeDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

        networkManager.GetEventMission(requestDto, (response) =>
        {
            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
            {
                List<MissionDto> list = new List<MissionDto>();
                list.Add(response.data);

                GameStorage.MissionStorage.UpdateUserEventMissionData(list);

                GameStorage.MissionStorage.EventMissionUserDataSetTime = SBTime.Instance.ServerTime;
                callback(true);
            }
            else
            {
                callback(false);
            }
        });
    }

    /*public static void ReceiveMission(int missionInfoCode, int bundleCode, Action<bool> callback)
    {
        var networkManager = GameScene.Instance.NetworkManager;

        CodeValueDto dto = new CodeValueDto(missionInfoCode, bundleCode);

        RequestDto<CodeValueDto> requestDto = new RequestDto<CodeValueDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

        networkManager.ReceiveMission(requestDto, (response) =>
        {
            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
            {
                //
                callback(true);
            }
            else
            {
                callback(false);
            }
        });
    }*/

    const double MissionRefreshTime = 15d;

    public static void UpdateDailyWeeklyMissionInfo(Action callback, bool isForced = false)
    {
        var now = SBTime.Instance.ServerTime;

        TimeSpan diff = now - GameStorage.MissionStorage.DailyWeeklyMissionUserDataSetTime;

        if (diff.TotalMinutes >= MissionRefreshTime || GameStorage.MissionStorage.DailyWeeklyMissionUserDataSetTime.Day != now.Day || isForced)
        {
            if(now > GameStorage.MissionStorage.DailyMissionData.MissionEndTime || now > GameStorage.MissionStorage.WeeklyMissionData.MissionEndTime)
            {
                GameStorage.MissionStorage.UpdateDailyMissionData();
                GameStorage.MissionStorage.UpdateWeeklyMissionData();
            }

            CommonProcessController.WeekdailyMission((responseCode) =>
            {
                callback();
            });
        }
        else
        {
            callback();
        }
    }

    public static IEnumerator UpdateEventMissionInfo(Action callback, bool isForced = false)
    {
        var now = SBTime.Instance.ServerTime;

        TimeSpan diff = now - GameStorage.MissionStorage.EventMissionUserDataSetTime;

        if (diff.TotalMinutes >= MissionRefreshTime || GameStorage.MissionStorage.EventMissionUserDataSetTime.Day != now.Day || isForced)
        {
            for (int i = 0; i < GameStorage.MissionStorage.EventMissionDisplayList.Count; i++)
            {
                var data = GameStorage.MissionStorage.EventMissionDisplayList[i];

                if(now > data.MissionEndTime)
                {
                    GameStorage.MissionStorage.UpdateEventMissionDataList();
                    break;
                }
            }

            for (int i = 0; i < GameStorage.MissionStorage.EventMissionDisplayList.Count; i++)
            {
                var data = GameStorage.MissionStorage.EventMissionDisplayList[i];

                bool isResult = false;

                CommonProcessController.EventMission(data.MissionInfoSheetData.Code, (response) =>
                {
                    isResult = true;

                    if (!response)
                    {
                        return;
                    }
                });

                while (!isResult)
                {
                    yield return null;
                }
            }

            callback();
        }
        else
        {
            callback();
        }
    }


    public static IEnumerator RequestUpdateEventMissionInfo(Action<bool> callback)
    {
        // 하나라도 실패하면 true 로 됨.
        bool isFailed = false;

        for (int i = 0; i < GameStorage.MissionStorage.EventMissionDisplayList.Count; i++)
        {
            var data = GameStorage.MissionStorage.EventMissionDisplayList[i];

            bool isResult = false;
 
            if(isFailed)
            {
                break;
            }

            CommonProcessController.EventMission(data.MissionInfoSheetData.Code, (response) =>
            {
                isResult = true;

                if (!response)
                {
                    isFailed = true;
                    return;
                }
            });

            while (!isResult)
            {
                yield return null;
            }
        }

        if(isFailed)
        {
            callback(false);
        }
        else
        {
            callback(true);
        }
    }


    public static void PlayButtonSound()
    {
        GameScene.Instance.PlaySoundEffect("Common", 1);
    }

    public static void MuteEffectSound(string sheetName, int id)
    {
        GameScene.Instance.MuteSoundEffect(sheetName, id);
    }

    public static void MuteEffectSoundNoneNull(string sheetName, int id)
    {
#if !RHYTHM_TEST
        GameScene.Instance.MuteSoundEffectNoneNull(sheetName, id);
#endif
    }

    public static void ResetEffectSound()
    {
        GameScene.Instance.ResetSoundEffect();
    }

    public static void PlayTitleVoiceSound(AudioController.LogoVoiceType logoVoiceType, float volume = 1.0f)
    {
        GameScene.Instance.PlayTitleVoiceSound(logoVoiceType, volume);
    }

    public static void PlayTutorialVoiceSound(int artistVoiceBundleCode)
    {
        GameScene.Instance.PlayTutorialVoiceSound(artistVoiceBundleCode);
    }

    public static void PlayEffectSound(string sheetName, int id, float volume = 1.0f)
    {
        GameScene.Instance.PlaySoundEffect(sheetName, id, volume);
    }

    public static void PlayEffectSound(string sheetName, int id, float delay, float volume = 1.0f)
    {
        GameScene.Instance.PlaySoundEffect(sheetName, id, delay, volume);
    }

    public static void PlayEffectSoundAtZeroIndex(string sheetName, int id, float volume = 1.0f)
    {
        GameScene.Instance.PlaySoundEffectAtZeroIndex(sheetName, id, volume);
    }

    public static void PlayOneShotEffectSound(string sheetName, int id, int index = 0,  float volume = 1.0f)
    {
#if !RHYTHM_TEST
        GameScene.Instance.PlayOneShotSoundEffect(sheetName, id, index, volume);
#endif
    }

    public static void FadeInOutBGM(float duration, float startVolume, float minVolume)
    {
        GameScene.Instance.FadeInOutBGM(duration, startVolume, minVolume);
    }

    public static void PlayEffectSound(string sheetName, int id, Action onFinished)
    {
        GameScene.Instance.PlaySoundEffect(sheetName, id, onFinished);
    }

    public static void PlayVoice(AudioController.VoiceBundle voice, bool isPlayBgm = true)
    {
        GameScene.Instance.PlayVoice(voice, isPlayBgm);
    }

    public enum TimeStringType
    {
        Day,
        DayHour,
        HourMinute,
        Minute,
        MinuteSecond,
        Second,
    }

    public static string GetRemainingString(TimeStringType type)
    {
        string remaining = string.Empty;

        switch (type)
        {
            case TimeStringType.Day:
                remaining = LocaleController.GetSystemLocale(300);// "{0}일 남음";
                break;

            case TimeStringType.DayHour:
                remaining = LocaleController.GetSystemLocale(301); //"{0}일 {1}시간 남음";
                break;

            case TimeStringType.HourMinute:
                remaining = LocaleController.GetSystemLocale(302); //"{0}시간 {1}분 남음";
                break;

            case TimeStringType.Minute:
                remaining = LocaleController.GetSystemLocale(303); //"{0}분 남음";
                break;

            case TimeStringType.MinuteSecond:
                remaining = LocaleController.GetSystemLocale(304); ;// "{0}분 {1}초 남음";
                break;

            case TimeStringType.Second:
                remaining = LocaleController.GetSystemLocale(305);// "{0}초 남음";
                break;
        }

        return remaining;
    }

    public static string GetTitleBGMUri
    {
        get
        {
            string path = String.Empty;
            int bgmCode = 10000;

            if (SBDataSheet.Instance.VoiceResource == null)
            {
                path = GameStorage.TitleBGMFilePath;
            }
            else
            {
                if (!SBDataSheet.Instance.VoiceResource.ContainsCode(bgmCode)) return null;
                
                path = AssetPathController.PATH_FOLDER_ASSETS +
                       SBDataSheet.Instance.VoiceResource[bgmCode].Address;
                path = string.Format("file://{0}", path);
            }

            SBDebug.Log("GetTitleBGMUri : " + path);
            return path;
        }
    }

    public static string GetLobbyBGMUri
    {
        get
        {
            int bgmCode = 10001;
            
            if (!SBDataSheet.Instance.VoiceResource.ContainsCode(bgmCode)) return null;
            
            string path = AssetPathController.PATH_FOLDER_ASSETS +
                          SBDataSheet.Instance.VoiceResource[bgmCode].Address;
            path = string.Format("file://{0}", path);
            
            SBDebug.Log("GetLobbyBGMUri : " + path);
            return path;
        }
    }

    public static string GetCurrentStageBGMUri
    {
        get
        {
            string path;

            if (InGameController.isScoreModeSelected)
            {
                var level = InGameController.selectedScoreStageDto.code;
                int bgmCode = SBDataSheet.Instance.ScoreModeStageSon[level].BGMusic;
                string bgmPath = SBDataSheet.Instance.StageResource[bgmCode].Address;
                
                path = AssetPathController.PATH_FOLDER_ASSETS + bgmPath;
            }
            else
            {
                var level = InGameController.selectedStageDto.level;
                if (InGameController.selectedStageDto.mode == StageMode.NORMAL)
                {
                    int bgmCode = SBDataSheet.Instance.StageInfo[level].BGMusic;
                    string bgmPath = SBDataSheet.Instance.StageResource[bgmCode].Address;

                    path = AssetPathController.PATH_FOLDER_ASSETS + bgmPath;
                }
                //스타웨이, 무한모드
                else
                {
                    int bgmCode = SBDataSheet.Instance.ChallengeStage[level].BGMusic;
                    string bgmPath = SBDataSheet.Instance.StageResource[bgmCode].Address;

                    path = AssetPathController.PATH_FOLDER_ASSETS + bgmPath;
                }
            }
            

#if (UNITY_ANDROID || UNITY_IOS)
            path = string.Format("file://{0}", path);
#endif

            return path;
        }
    }

    public static void OnOpenUri(string Uri, Action callback = null)
    {
        if (Uri == null)
            return;

        // 웹뷰로 띄울때.
        if (Uri.Contains("WebView:"))
        {
            ViewController.OpenWebView(Uri.Replace("WebView:", ""), () =>
            {

            });
            return;
        }
        else
        {
            if (Uri.Contains("http://") || Uri.Contains("https://"))
            {
                Application.OpenURL(Uri);
                return;
            }
        }

        string mainUri = string.Empty;
        string subUri = string.Empty;

        bool isContain = Uri.Contains(":");

        if (isContain)
        {
            string[] subs = Uri.Split(":");

            mainUri = subs[0];
            subUri = subs[1];
        }
        else
        {
            mainUri = Uri;
        }

        switch (mainUri)
        {
            case "PuzzleLobby":
                OpenPuzzleLobbyUri(() => { });
                break;
            
            case "RhythmLobby":
                OpenRhythmLobbyUri();
                break;
            
            case "PackageBanner":
                OpenPackageBannerUri(callback);
                break;
            
            case "Store":
                OnStoreUri(subUri);
                break;

            case "Magazine":
                OnMagazineUri(subUri);
                break;

            case "SpecialMagazine":
                OnSpecialMagazineUri(subUri);
                break;

            case "MyCard":
                OnMyCardUri(subUri);
                break;

            case "CardGacha":
                OnCardGachaUri(subUri);
                break;

            case "MailBox":
                OnMailBoxUri(subUri);
                break;

            case "Notice":
                OnNoticeUri(subUri, callback);
                break;

            case "Fullpopup":
                OnFullPopupUri(subUri, callback);
                break;

            case "NormalMission":
                OnNormalMissionUri(subUri);
                break;

            case "EventMission":
                OnEventMissionUri(subUri);
                break;
            
            case "Attendance":
                int daillyBonusID = -1;
                int.TryParse(subUri, out daillyBonusID);
        
                if(daillyBonusID != -1) OpenAttendancePopup(daillyBonusID);
                break;
            
            case "ScoreMode":
                OpenScoreModeUri();
                break;
            
            case "Pass":
                int passID = -1;
                int.TryParse(subUri, out passID);
                
                if(passID != -1) OpenPassPopup(passID, OnPassResultCallback);
                break;
        }
    }

    public static bool isUriAfterClose(string Uri)
    {
        bool isClose = false;


        if (Uri.Contains("http://") || Uri.Contains("https://") || Uri.Contains("WebView:"))
        {
            return false;
        }

        string mainUri = string.Empty;
        string subUri = string.Empty;

        bool isContain = Uri.Contains(":");

        if (isContain)
        {
            string[] subs = Uri.Split(":");

            mainUri = subs[0];
            subUri = subs[1];
        }
        else
        {
            mainUri = Uri;
        }

        switch (mainUri)
        {
            case "Store":
            case "Magazine":
            case "SpecialMagazine":
            case "MyCard":
            case "CardGacha":
            case "ScoreMode":    
            case "PuzzleLobby":
            case "RhythmLobby":    
                isClose = true;
                break;

            default:
                isClose = false;
                break;
        }

        return isClose;
    }

    public static void OpenRhythmLobbyUri()
    {
        LoadingIndicator.Show();
        SceneController.OpenScene(SceneController.Scene.RhythmLobby, () =>
        {
            LoadingIndicator.Hide();
        });
    }

    public static void OpenPuzzleLobbyUri(Action cb)
    {
        LoadingIndicator.Show();
        SceneController.OpenScene(SceneController.Scene.PuzzleLobby, () =>
        {
            LoadingIndicator.Hide();
            cb?.Invoke();
        });
    }

    public static void OnStoreUri(string subUri)
    {
        switch (subUri)
        {
            case "Dia":
                GameStorage.ShopPageType = ShopPageType.Resource;
                break;

            case "Milliage":
                GameStorage.ShopPageType = ShopPageType.Mileage;
                break;
        }

        LoadingIndicator.Show();

        SceneController.OpenScene(SceneController.Scene.Shop, () =>
        {
            LoadingIndicator.Hide();
        });
    }

    public static void OnMagazineUri(string subUri)
    {
        LoadingIndicator.Show();

        SceneController.OpenScene(SceneController.Scene.ArtBook, () =>
        {
            LoadingIndicator.Hide();
        });
    }

    public static void OnSpecialMagazineUri(string subUri)
    {
        LoadingIndicator.Show();

        GameStorage.MagazinePageType = MagazineType.Special;
        SceneController.OpenScene(SceneController.Scene.ArtBook, () =>
        {
            LoadingIndicator.Hide();
        });
    }

    public static void OnMyCardUri(string subUri)
    {
        LoadingIndicator.Show();

        switch (subUri)
        {
            case "Deco":
                GameStorage.MyCardForcedView = MyCardMainView.ViewState.Decoration;
                break;
            
            case "Deck":
                GameStorage.MyCardForcedView = MyCardMainView.ViewState.Deck;
                break;
            
            case "Inven":
                GameStorage.MyCardForcedView = MyCardMainView.ViewState.MyCard;
                break;
        }

        SceneController.OpenScene(SceneController.Scene.MyCard, () =>
        {
            LoadingIndicator.Hide();
        });
    }

    public static void OnCardGachaUri(string subUri)
    {
        LoadingIndicator.Show();

        TextureController.ClearTextures();

        List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();

        pathList.Add(GameStorage.StoreStorage.CardGachaDisplayList[0].ProductImagePath);
        TextureController.PreloadTexture(pathList, (result) =>
        {
            SceneController.OpenScene(SceneController.Scene.SelectCard, () =>
            {
                LoadingIndicator.Hide();
            });
        });
    }

    public static void OnMailBoxUri(string subUri)
    {
        LoadingIndicator.Show();

        GamePost.GetList((response =>
        {
            if (response.code == (int)ResponseCode.OK)
            {
                LoadingIndicator.Hide();
                MailBoxPopup.Params p = new MailBoxPopup.Params();
                p.Code = 1;
                p.adRewardHeaderLocaleCode = 10001;
                p.adRewardDescLocaleCode = 10002;
                p.viewBtnLocaleCode = 10003;
                p.receiveBtnLocaleCode = 10004;
                p.moveBtnLocaleCode = 10005;
                p.footerDescLocaleCode = 10006;
                p.posts = response.data.posts;
                Popup.Load("MailBox/MailBoxPopup", p, (popup, result) => { });
            }
            else
            {
                LoadingIndicator.Hide();
                //response error
            }
        }));
    }

    public static void GetPreloadTextures(SceneController.Scene scene, Action callback)
    {
        List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();

        switch (scene)
        {
            case SceneController.Scene.SelectLobby:

                int equipedProfile = GameStorage.PlayerStorage.EquipedProfile;
                if (equipedProfile != 0)
                {
                    var data = TextureController.GetTexturePath(GameStorage.ProfileSonStorage.GetProfileData(equipedProfile).GetProfileResourceByImage());
                    pathList.Add(data);
                }

                var lobbyIconValues = SBDataSheet.Instance.LobbyIcon.Values.ToList();
                EventStorage eventStorage = GameStorage.Instance.GetStorage<EventStorage>();

                foreach (LobbyIcon lobbyIcon in lobbyIconValues)
                {
                    //일일 이벤트에 대한 필터링
                    if (lobbyIcon.LobbyIconType == 3)
                    {
                        int dailyEventID = lobbyIcon.DaillyBonusID;
                        bool isExist = eventStorage.DailyEventDisplayList.Exists(x => x.dailyDto.code == dailyEventID);

                        if (!isExist)
                            continue;
                        else
                        {
                            pathList.Add(TextureController.GetTexturePath(lobbyIcon.GetLobbyIconResourceByIconBgImage()));
                            pathList.Add(TextureController.GetTexturePath(lobbyIcon.GetLobbyIconResourceByIconImage()));
                            if (lobbyIcon.GetLobbyIconResourceByTimerImage() != null)
                            {
                                pathList.Add(TextureController.GetTexturePath(lobbyIcon.GetLobbyIconResourceByTimerImage()));
                            }
                        }
                    }
                    else if (lobbyIcon.LobbyIconType == 4)
                    {
                        int passID = lobbyIcon.PassID;
                        bool isExist = eventStorage.PassEventDisplayList.Exists(x => x.passDto.code == passID);

                        if (!isExist) 
                            continue;
                        else
                        {
                            pathList.Add(TextureController.GetTexturePath(lobbyIcon.GetLobbyIconResourceByIconBgImage()));
                            pathList.Add(TextureController.GetTexturePath(lobbyIcon.GetLobbyIconResourceByIconImage()));
                            if (lobbyIcon.GetLobbyIconResourceByTimerImage() != null)
                            {
                                pathList.Add(TextureController.GetTexturePath(lobbyIcon.GetLobbyIconResourceByTimerImage()));
                            }
                        }
                    }
                    else if ((LobbyIconType)lobbyIcon.LobbyIconType == LobbyIconType.Package)
                    {
                        if (GameStorage.StoreStorage.RecommendStoreMap[lobbyIcon.ProductID].IsDisplayed(SBTime.Instance.ServerTime))
                        {
                            pathList.Add(TextureController.GetTexturePath(lobbyIcon.GetLobbyIconResourceByIconBgImage()));
                            pathList.Add(TextureController.GetTexturePath(lobbyIcon.GetLobbyIconResourceByIconImage()));
                        }
                    }
                    else if ((LobbyIconType)lobbyIcon.LobbyIconType == LobbyIconType.NormalMission)
                    {
                        pathList.Add(TextureController.GetTexturePath(lobbyIcon.GetLobbyIconResourceByIconBgImage()));
                        pathList.Add(TextureController.GetTexturePath(lobbyIcon.GetLobbyIconResourceByIconImage()));
                    }
                    else if ((LobbyIconType)lobbyIcon.LobbyIconType == LobbyIconType.EventMission)
                    {
                        if (GameStorage.MissionStorage.EventMissionDisplayList != null)
                        {
                            bool isExist = false;

                            for (int i = 0; i < GameStorage.MissionStorage.EventMissionDisplayList.Count; i++)
                            {
                                if (GameStorage.MissionStorage.EventMissionDisplayList[i].IsEventTime)
                                {
                                    isExist = true;

                                    pathList.Add(TextureController.GetTexturePath(lobbyIcon.GetLobbyIconResourceByIconBgImage()));
                                    pathList.Add(TextureController.GetTexturePath(lobbyIcon.GetLobbyIconResourceByIconImage()));

                                    break;
                                }
                            }

                            if (!isExist)
                            {
                                continue;
                            }
                        }
                    }      
                }

                TextureController.PreloadTexture(pathList, (isSuccess) =>
                {
                    if (callback != null)
                        callback();
                });

                break;
        }

      
    }

    public static void OnNormalMissionUri(string subUri)
    {
        // 일일, 주간 미션 팝업 창 오픈.        
        MissionPopup.Params p = new MissionPopup.Params();
        Popup.Load("Mission/MissionPopup", p, (popup, result) => { });
    }

    public static void OpenPassPopup(int passID, Popup.OnResultCallback callback, GameObject passIconObj = null)
    {
        EventStorage eventStorage = GameStorage.Instance.GetStorage<EventStorage>();
        var eventData = eventStorage.GetPassEventData(passID);

        if (eventData == null)
        {
            callback?.Invoke(null, null);
            return;
        }
        
        PassPopup.Params p = new PassPopup.Params();
        p.passDto = eventData.passDto;
        p.passDto.rewards = eventData.playerRewards.ToArray();
        p.passCode = eventData.Code;
        p.passInfo = eventData.passInfo;
        p.passReward = eventData.playerRewards;

        if (passIconObj != null)
            p.passIconObj = passIconObj;
        
        Popup.Load("Event/Pass/PassPopup", p, (popup, result) =>
        {
            callback?.Invoke(popup, result);
        });
    }

    private static void OnPassResultCallback(Popup popup, Popup.Result result)
    {
        if (popup == null || result == null) return;
        
        if (result.args != null)
        {
            bool isReOpen = (bool)result.args;
            if (isReOpen)
            {
                OnPassResultCallback(popup, result);
            }
        }
    }
    
    public static void OpenAttendancePopup(int dailyBonusID)
    {
        var lobbyIconSheetData = SBDataSheet.Instance.LobbyIcon[dailyBonusID];
        if(lobbyIconSheetData == null) return;
        
        AttendanceCheckPopup.Params p = new AttendanceCheckPopup.Params();
        p.notReceiveRewardCommentLocale = SBDataSheet.Instance.DailyBonusInfo[dailyBonusID].DesLocale;
        p.alreadyReceiveRewardCommentLocale = 9997;
        p.bottomHeaderLocale = SBDataSheet.Instance.DailyBonusInfo[dailyBonusID].CumRewardDesLocale;
        p.isCloseBtnNeed = true;
        p.lobbyIconCode = lobbyIconSheetData.Code;
        p.isTimerExist = lobbyIconSheetData.TimerUseBool;
        p.eventCode = dailyBonusID;
        
        EventStorage eventStorage = GameStorage.Instance.GetStorage<EventStorage>();
        var targetEventData = eventStorage.GetDailyEventData(dailyBonusID);
        if(targetEventData == null) return;
        
        p.dailyDto = targetEventData.dailyDto;
        p.dailyBonusInfoData = targetEventData.dailyBonusInfo;
        p.dailyRewardData = targetEventData.dailyRewards;
        p.dailyCumRewardData = targetEventData.dailyCumRewards;
        
        Popup.Load("Event/Attendance/AttendancePopup", p, (popup, result) =>
        {
            if (result.args != null)
            {
                bool isReOpen = (bool)result.args;
                if (isReOpen)
                {
                    PopupRoot.Instance.CloseNoneResultAllPopup();
                }
            }
        });
    }

    public static void OpenScoreModeUri()
    {
        //퍼즐 로비가 아닌 경우, 퍼즐 로비로 이동시킨다.
        if (SceneController.currentSceneSceneId != SceneController.Scene.PuzzleLobby)
        {
            OpenPuzzleLobbyUri(() =>
            {
                CoroutineTaskManager.AddTask(InvokeScoreModeActiveEvent(0.2f));
            });
        }
        else
        {
            OpenPuzzleLobbyUri(() =>
            {
                CoroutineTaskManager.AddTask(InvokeScoreModeActiveEvent(0.0f));
            });
        }

        IEnumerator InvokeScoreModeActiveEvent(float sec)
        {
            yield return new WaitForSeconds(sec);
            BroadcastTunnel<string, int>.Notify("Snowballs.Client.OpenScoreMode", 0);
        }
    }

    public static void OpenPackageBannerUri(Action onClose)
    {
        ViewController.OpenAvailableRecommendPackageListPopup(() =>
        {
            onClose?.Invoke();
        });
    }

    public static void OnEventMissionUri(string subUri)
    {
        // subUri (이벤트 코드) 로 이벤트 미션 팝업 창 오픈.
        EventMissionListPopup.Params p = new EventMissionListPopup.Params();
        MissionStorage missionStorage = GameStorage.Instance.GetStorage<MissionStorage>();

        int index = -1;
        int.TryParse(subUri, out index);
        
        if(index == -1) return;
        //index = 0;
        
        var eventMissionInfoDataList = missionStorage.EventMissionDisplayList;
        if(eventMissionInfoDataList.Count == 0) return;
        
        p.datas = eventMissionInfoDataList[index].Missions;
        p._helpLocale = eventMissionInfoDataList[index].HelpLocale;
        p.titleImage = eventMissionInfoDataList[index].HeaderImage;
        p._bottomLocale = eventMissionInfoDataList[index].BottomLocale;
        p.missionType = MissionType.Event;
        p.missionCode = eventMissionInfoDataList[index].MissionInfoSheetData.Code;

        if (eventMissionInfoDataList[index].IsClearReward)
        {
            p._missionTitle = LocaleController.GetMissionLocale(3);
            p._missionRewardTitleImage = TextureController.GetTexturePath(SBDataSheet.Instance.MissionResource[4]);
            p._missionClear = eventMissionInfoDataList[index].ClearCount.ConvertCommaString();
            p._missionAllClear = eventMissionInfoDataList[index].ClearAllCount.ConvertCommaString();
            p._missionRewardImage = eventMissionInfoDataList[index].ClearRewardImage;
            p._missionRewardTitle = eventMissionInfoDataList[index].ClearRewardTitle;
            p._missionRewardQuantity = eventMissionInfoDataList[index].ClearRewardQuantity.ConvertCommaString();
            p.IsClearRewardBoxItem = eventMissionInfoDataList[index].IsClearRewardBoxItem;
            p.ClearRewardBoxItems = eventMissionInfoDataList[index].ClearRewardBoxItems;
            p.rewardstatus = eventMissionInfoDataList[index].ClearStatus;
        }                                                                
        p.timeFunc = () =>
        {
            return SBTime.Instance.ServerTime;
        };
        p.endTime = eventMissionInfoDataList[index].MissionEndTime;
        p.index = index;
        Popup.Load("Mission/EventMissionListPopup", p, (popup, result) => { });
    }

    public static void OnNoticeUri(string subUri, Action callback)
    {
        string noticeUrl = GameScene.Instance.NetworkManager.GetNoticeUrl + "?lang=" + GameStorage.PlayerStorage.Locale;
        GameScene.Instance.OpenWebView(noticeUrl, callback);
    }

    public static void OnFullPopupUri(string subUri, Action callback)
    {
        int code = int.Parse(subUri);

        var path = TextureController.GetTexturePath(SBDataSheet.Instance.BannerResource[code]);

        ViewController.OpenFullImagePopup(path, (isOk) =>
        {
            if (callback != null)
            {
                callback();
            }
        });
    }

    public static void ShowRewardVideo(ADType type, Action<bool> callback, Popup pop = null)
    {
        Action action = () =>
        {
            SBDebug.Log("IronSourceManager.Instance.IsRewardedVideoAvailable = " + IronSourceManager.Instance.IsRewardedVideoAvailable);

            var networkManager = GameScene.Instance.NetworkManager;

            CodeDto dto = new CodeDto((int)type);
            RequestDto<CodeDto> requestDto = new RequestDto<CodeDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

            networkManager.ADCheck(requestDto, (response) =>
            {
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    if (IronSourceManager.Instance.IsRewardedVideoAvailable)
                    {
                        SBDebug.Log("IronSourceManager.Instance.IsRewardedVideoPlacementCapped(IronSourceManager.ADType.Gacha) = " + IronSourceManager.Instance.IsRewardedVideoPlacementCapped(type));

                        LoadingIndicator.Show();

                        IronSource.Agent.clearRewardedVideoServerParams();

                     //   IronSourceSegment segment = new IronSourceSegment();
                        Dictionary<string, string> customParams = new Dictionary<string, string>();

                        string uuid = Guid.NewGuid().ToString();

                        SBDebug.Log("uuid 1 = " + uuid);

                        uuid = uuid.Replace("-", "");

                        SBDebug.Log("uuid 2 = " + uuid);

                        IronSourceManager.Instance.CurrentUUID = uuid;

                        customParams.Add("uniqueKey", uuid);
                        customParams.Add("uid", GameStorage.PlayerStorage.PlayerUID);
                        customParams.Add("code", ((int)type).ToString());
                        //  segment.customs = customParams;

                        //  IronSource.Agent.setSegment(segment);
                        IronSource.Agent.setRewardedVideoServerParams(customParams);
             

                        IronSourceManager.Instance.ShowRewardedVideo(type, (isReward) =>
                        {
                            LoadingIndicator.Hide();

                            SBDebug.Log("isReward =" + isReward);

                            if (callback != null)
                                callback(isReward);
                        });
                    }
                    else
                    {
                        if (pop != null)
                            pop.Hide();
                        ViewController.OpenConfirmPopup(75, (isOk) =>
                        {
                            if (pop != null)
                                pop.Show();

                            if (callback != null)
                                callback(false);
                        });
                    }
                }
                else
                {
                    if (pop != null)
                        pop.Hide();
                    ViewController.OpenConfirmPopup(75, (isOk) =>
                    {
                        if (pop != null)
                            pop.Show();

                        if (callback != null)
                            callback(false);
                    });
                }
            });
        };


        if (GameStorage.SetBirthDate.AddYears(1) < SBTime.Instance.ServerTime)
        {
            if (pop != null)
                pop.Hide();

            ViewController.OpenBirthDatePopup((isOk) =>
            {
                if (isOk)
                {
                    if (pop != null)
                        pop.Show();

                    action();
                }
                else
                {
                    if (pop != null)
                        pop.Show();

                    if (callback != null)
                        callback(false);
                }
            });
        }
        else
        {
            action();
        }
    }

    public static string GetModeString(StageMode mode)
    {
        switch(mode)
        {
            case StageMode.NORMAL:
                return "Normal";

            case StageMode.CHALLENGE:
                return "Challenge";

            case StageMode.INFINITE:
                return "Infinite";

            case StageMode.HARD:
                return "Hard";

            case StageMode.STARWAY:
                return "Starway";

            default:
                return "Normal";
        }
    }

    public static void DeleteMailBoxCount()
    {
        GameStorage.MailBoxStorage.UnreadMailBoxCount = 0;
        GameStorage.MailBoxStorage.LastMailBoxCount = 0;
    }


    public static void DeleteUserPlayerPrefs()
    {
        PlayerPrefs.DeleteKey("GUEST");
        PlayerPrefs.DeleteKey("REFRESH_TOKEN");
        PlayerPrefs.DeleteKey("REFRESH_TOKEN_EXPIRES_IN");
        PlayerPrefs.DeleteKey("NextWantPlayMode");
        PlayerPrefs.DeleteKey("UID");
        PlayerPrefs.DeleteKey("UserAccountLanguage");
        PlayerPrefs.DeleteKey("IsPushNotification");
        PlayerPrefs.DeleteKey("CardGachaTodayDate");
        PlayerPrefs.DeleteKey("FrameGachaTodayDate");

        PlayerPrefs.DeleteKey("IsFirstSelectedProfile");
        PlayerPrefs.DeleteKey("SelectedTutorialVoiceCode");
        PlayerPrefs.DeleteKey("SelectedTutorialVoiceResourceCode");
    }
    
    public static void OpenTutorialVoiceSelectPopup(Action<bool> cb)
    {
        TutorialVoiceSelectPopup.Params voiceSelectPopupParams = new TutorialVoiceSelectPopup.Params();
        Popup.Load("TutorialVoiceSelect/TutorialVoiceSelectPopup", voiceSelectPopupParams, (popup, result) =>
        {
            GameScene.Instance.TutorialManager.UpdatePortraitTexture();
            cb.Invoke(true);
        });
    }

    /// <summary>
    ///  패키지명으로 해당 프로젝트 정보 가져오는 곳.
    /// </summary>

    public const string KIMHOJOONG = "com.snowballs.sbswkimhj";
    public const string KANGDANIEL = "com.snowballs.sbswkangdaniel";
    public const string ATEEZ = "com.snowballs.sbswateez";
    public const string KWONEUNBI = "com.snowballs.sbswkwoneb";
    public const string IKON = "com.snowballs.sbswikon";

    public const string ATEEZINFO = "ATEEZ";
    public const string KWONEUNBIINFO = "KWONEUNBI";
    public const string IKONINFO = "iKON";
    
    // 패키지 명으로 프로젝트를 구분
    public static string GetNameString()
    {
        string package = Application.identifier;
        switch (package)
        {
            case ATEEZ:
                return ATEEZINFO;
            case KWONEUNBI:
                return KWONEUNBIINFO;
            case IKON:
                return IKONINFO;
            default:
                return ATEEZINFO;
        }
    }
    
    #region GetStoreURL
    /// <summary>
    ///  스토어 URL 을 가져옴.
    /// </summary>
    /// <returns></returns>
    public static string GetStoreURL()
    {
        string url = string.Empty;
        string package = Application.identifier;
        switch (package)
        {
            case KIMHOJOONG:
#if UNITY_IOS
				url = "https://apps.apple.com/app/id1632850800"; // 김호중.
#elif UNITY_ANDROID
                url = "https://play.google.com/store/apps/details?id=com.snowballs.sbswkimhj";  // 김호중.
#endif
                break;

            case KANGDANIEL:
#if UNITY_IOS
				url = "https://apps.apple.com/app/id1637719112"; // 강다니엘.
#elif UNITY_ANDROID
                url = "https://play.google.com/store/apps/details?id=com.snowballs.sbswkangdaniel";  // 강다니엘.
#endif
                break;

            case ATEEZ:
#if UNITY_IOS
				url = "https://apps.apple.com/app/id6443592939"; // 에이티즈.
#elif UNITY_ANDROID
                url = "https://play.google.com/store/apps/details?id=com.snowballs.sbswateez";  // 에이티즈.
#endif
                break;
            case KWONEUNBI:
#if UNITY_IOS
				url = "https://apps.apple.com/app/id6450202251"; // 권은비.
#elif UNITY_ANDROID
                url = "https://play.google.com/store/apps/details?id=com.snowballs.sbswkwoneb";  // 권은비
#endif
                break;

            case IKON:
#if UNITY_IOS
				url = "https://apps.apple.com/app/id6466980749"; // iKON.
#elif UNITY_ANDROID
                url = "https://play.google.com/store/apps/details?id=com.snowballs.sbswikon";  // iKON
#endif
                break;
        }

        return url;
    }
    #endregion


    #region GetIronSourceAppKey
    /// <summary>
    ///  아이언 소스 앱키 가져옴.
    /// </summary>
    /// <returns></returns>
    public static string GetIronSourceAppKey()
    {
        string appKey = string.Empty;
        string package = Application.identifier;
        switch (package)
        {
            case KIMHOJOONG:
#if !SBDebug && !ENABLE_SELECT_SERVER
#if UNITY_ANDROID
        appKey = "15e663b0d";  // [Live] AOS_STARWAY KIMHOJOONG
#elif UNITY_IOS
        appKey = "15e660185";  // [Live] iOS_STARWAY : KIMHOJOONG
#else
        appKey = "unexpected_platform";
#endif

#else   // 개발.
#if UNITY_ANDROID
                appKey = "165d21c3d";  // [Dev] AOS_STARWAY KIMHOJOONG
#elif UNITY_IOS
                appKey = "165d255c5";  // [Dev] iOS_STARWAY KIMHOJOONG
#else
                appKey = "unexpected_platform";
#endif
#endif
                break;

            case KANGDANIEL:
#if !SBDebug && !ENABLE_SELECT_SERVER
#if UNITY_ANDROID
        appKey = "165d8a0a5";  // [Live] STARWAY KANGDANIEL
#elif UNITY_IOS
        appKey = "165d8da2d";  // [Live] STARWAY KANGDANIEL
#else
        appKey = "unexpected_platform";
#endif

#else   // 개발.
#if UNITY_ANDROID
                appKey = "165d7f40d";  // [Dev] STARWAY KANGDANIEL
#elif UNITY_IOS
                appKey = "165d82d95";  // [Dev] STARWAY KANGDANIEL
#else
                appKey = "unexpected_platform";
#endif
#endif
                break;


            case ATEEZ:
#if !SBDebug && !ENABLE_SELECT_SERVER
#if UNITY_ANDROID
        appKey = "16a9e4485";  // [Live] AOS_STARWAY ATEEZ
#elif UNITY_IOS
        appKey = "16a9f2aa5";  // [Live] iOS_STARWAY ATEEZ
#else
        appKey = "unexpected_platform";
#endif

#else   // 개발.
#if UNITY_ANDROID
                appKey = "16a9e0afd";  // [Dev] AOS_STARWAY ATEEZ
#elif UNITY_IOS
                appKey = "16a9eb795";  // [Dev] iOS_STARWAY ATEEZ
#else
                appKey = "unexpected_platform";
#endif
#endif
                break;
            
            case KWONEUNBI:
#if !SBDebug && !ENABLE_SELECT_SERVER
#if UNITY_ANDROID
        appKey = "1a62ef86d";  // [Live] AOS_STARWAY KWONEUNBI
#elif UNITY_IOS
        appKey = "1a62f31f5";  // [Live] iOS_STARWAY KWONEUNBI
#else
        appKey = "unexpected_platform";
#endif

#else   // 개발.
#if UNITY_ANDROID
                appKey = "1a62e855d";  // [Dev] AOS_STARWAY KWONEUNBI
#elif UNITY_IOS
                appKey = "1a62ebee5";  // [Dev] iOS_STARWAY KWONEUNBI
#else
                appKey = "unexpected_platform";
#endif
#endif
                break;
            case IKON:
#if !SBDebug && !ENABLE_SELECT_SERVER
#if UNITY_ANDROID
        appKey = "1bbd34655";  // [Live] AOS_STARWAY iKON
#elif UNITY_IOS
        appKey = "1bbd2d345";  // [Live] iOS_STARWAY iKON
#else
        appKey = "unexpected_platform";
#endif

#else   // 개발.
#if UNITY_ANDROID
                appKey = "1bbd30ccd";  // [Dev] AOS_STARWAY iKON
#elif UNITY_IOS
                appKey = "1bbd299bd";  // [Dev] iOS_STARWAY iKON
#else
                appKey = "unexpected_platform";
#endif
#endif
                break;
        }

        return appKey;
    }
    #endregion


    #region GetResourceAppName
    /// <summary>
    ///  리소스 정보 요청할때 appName을 가져옴.
    /// </summary>
    /// <returns></returns>
    public static string GetResourceAppName()
    {
        string appName = string.Empty;
        string package = Application.identifier;
        switch (package)
        {
            case KIMHOJOONG:
                appName = "SWHJ";
                break;

            case KANGDANIEL:
                appName = "SWKD";
                break;

            case ATEEZ:
                appName = "SWAT";
                break;
            
            case KWONEUNBI:
                appName = "SWEB";
                break;
            
            case IKON:
                appName = "SWIK";
                break;
        }

        return appName;
    }
    #endregion

}
