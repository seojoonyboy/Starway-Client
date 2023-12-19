using Snowballs.Client.Type;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IronSourceManager : MonoBehaviour
{
    private static IronSourceManager _instance;

    public static IronSourceManager Instance
    {
        get
        {
            if (null == _instance)
            {
                _instance = FindObjectOfType(typeof(IronSourceManager)) as IronSourceManager;
                if (null == _instance)
                {
                    _instance = new GameObject("IronSourceManager").AddComponent<IronSourceManager>();

                }
            }
            return _instance;
        }
    }

    /*public enum ADType
    {
        Shop = 1,
        Message = 2,
        Move = 3,
        Gacha = 4,
    }
    */
    public Action<bool> ResultCallbak;

    public bool IsInitialize = false;

    bool isRewarded = false;

#if UNITY_ANDROID
    public const string prefix = "AOS_";
#else
    public const string prefix = "iOS_";
#endif

    public string CurrentUUID = string.Empty;

    public void Initialize()
    {
        this.AddEvent();

        string appKey = CommonProcessController.GetIronSourceAppKey();

        SBDebug.Log("unity-script: IronSource.Agent.validateIntegration");
        IronSource.Agent.validateIntegration();

        SBDebug.Log("unity-script: unity version" + IronSource.unityVersion());

        // SDK init
        SBDebug.Log("unity-script: IronSource.Agent.init");
        IronSource.Agent.init(appKey);

        IronSource.Agent.SetPauseGame(true);
    }

    public void AddEvent()
    {
        //Add Init Event
        IronSourceEvents.onSdkInitializationCompletedEvent += SdkInitializationCompletedEvent;

        //Add Rewarded Video Events
        IronSourceEvents.onRewardedVideoAdOpenedEvent += RewardedVideoAdOpenedEvent;
        IronSourceEvents.onRewardedVideoAdClosedEvent += RewardedVideoAdClosedEvent;
        IronSourceEvents.onRewardedVideoAvailabilityChangedEvent += RewardedVideoAvailabilityChangedEvent;
        IronSourceEvents.onRewardedVideoAdStartedEvent += RewardedVideoAdStartedEvent;
        IronSourceEvents.onRewardedVideoAdEndedEvent += RewardedVideoAdEndedEvent;
        IronSourceEvents.onRewardedVideoAdRewardedEvent += RewardedVideoAdRewardedEvent;
        IronSourceEvents.onRewardedVideoAdShowFailedEvent += RewardedVideoAdShowFailedEvent;
        IronSourceEvents.onRewardedVideoAdClickedEvent += RewardedVideoAdClickedEvent;
    }

    void OnApplicationPause(bool isPaused)
    {
        if (IsInitialize)
        {
            SBDebug.Log("unity-script: OnApplicationPause = " + isPaused);
            IronSource.Agent.onApplicationPause(isPaused);
        }
    }

    void SdkInitializationCompletedEvent()
    {
        SBDebug.Log("unity-script: I got SdkInitializationCompletedEvent");
        IsInitialize = true;
    }


    void RewardedVideoAvailabilityChangedEvent(bool canShowAd)
    {
        SBDebug.Log("unity-script: I got RewardedVideoAvailabilityChangedEvent, value = " + canShowAd);
    }

    void RewardedVideoAdOpenedEvent()
    {
        SBDebug.Log("unity-script: I got RewardedVideoAdOpenedEvent");
    }

    void RewardedVideoAdRewardedEvent(IronSourcePlacement ssp)
    {
        // ����޴� �Լ�.

        SBDebug.Log("unity-script: I got RewardedVideoAdRewardedEvent, amount = " + ssp.getRewardAmount() + " name = " + ssp.getRewardName());
        this.isRewarded = true;
    }

    void RewardedVideoAdClosedEvent()
    {
        SBDebug.Log("unity-script: I got RewardedVideoAdClosedEvent");

        StartCoroutine(ResultCallback());
    }


    IEnumerator ResultCallback()
    {
        yield return new WaitForSeconds(1f);

        if (this.ResultCallbak != null)
        {
            this.ResultCallbak(this.isRewarded);
            this.ResultCallbak = null;
        }
    }

    void RewardedVideoAdStartedEvent()
    {
        SBDebug.Log("unity-script: I got RewardedVideoAdStartedEvent");
    }

    void RewardedVideoAdEndedEvent()
    {
        SBDebug.Log("unity-script: I got RewardedVideoAdEndedEvent");
    }

    void RewardedVideoAdShowFailedEvent(IronSourceError error)
    {
        SBDebug.Log("unity-script: I got RewardedVideoAdShowFailedEvent, code :  " + error.getCode() + ", description : " + error.getDescription());
    }

    void RewardedVideoAdClickedEvent(IronSourcePlacement ssp)
    {
        SBDebug.Log("unity-script: I got RewardedVideoAdClickedEvent, name = " + ssp.getRewardName());
    }


    public bool IsRewardedVideoAvailable
    {
        get
        {
#if UNITY_EDITOR
            return true;
#else

            if (IsInitialize)
            {
                return IronSource.Agent.isRewardedVideoAvailable();
            }
            else
            {
                return false;
            }
#endif
        }
    }

    public bool IsRewardedVideoPlacementCapped(ADType type)
    {
        if (IsInitialize)
        {
            SBDebug.Log("Enum.GetName(typeof(ADType), type) =" + Enum.GetName(typeof(ADType), type));

            return IronSource.Agent.isRewardedVideoPlacementCapped(Enum.GetName(typeof(ADType), type));
        }
        else
        {
            return false;
        }
    }

    public void ShowRewardedVideo(ADType type, Action<bool> callback)
    {
        if (IsInitialize)
        {
            this.isRewarded = false;

            this.ResultCallbak = callback;
            IronSource.Agent.showRewardedVideo(this.GetPlacementName(type));
        }
        else
        {   
            SBDebug.Log("IronSource is not initialize...");
            callback(false);
        }
    }

    public string GetPlacementName(ADType type)
    {
        string placementName = string.Empty;

        switch (type)
        {
            case ADType.Shop:
                placementName = prefix + "AD_FreeShop";
                break;

            case ADType.Message:
                placementName = prefix + "AD_FreeMail";
                break;

            case ADType.Move:
                placementName = prefix + "AD_FreeMove";
                break;

            case ADType.SonGacha:
                placementName = prefix + "AD_FreeGatcha";
                break;
        }

        return placementName;

    }

}
