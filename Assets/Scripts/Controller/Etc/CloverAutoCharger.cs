using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.Ext.Event;
using com.snowballs.SWHJ.type;
using Snowballs.Sheets;
using Snowballs.Util;
using TMPro;
using UnityEngine.UI;

public class CloverAutoCharger : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI cloverAmountText;
    [SerializeField] private TextMeshProUGUI cloverTimerText;
    
    private int chargeTime;             //클로버 충전 걸리는 시간
    private int chargeAmount;           //클로버 한번에 몇개씩 충전할지
    private int chargeStandard;         //클로버 충전 시작 기준
    
    private bool isOpened = false;
    
    public void OnOpen()
    {
        if (this.isOpened)
            return;

        BroadcastTunnel<string, int>.Add("com.snowballs.SWHJ.AddActiveItem", this.OnConsumeItemEvent);
        BroadcastTunnel<string, int>.Add("com.snowballs.SWHJ.AddUsableItem", this.OnConsumeItemEvent);

        this.isOpened = true;
    }
    
    private void OnConsumeItemEvent(int paymentItem)
    {
        if(!this.isOpened) return;
        if(paymentItem != (int)PaymentItem.Clover) return;

        Debug.Log("Clover 관련 ConsumeItem Event 감지됨");
        try
        {
            this.CheckCondition();
        }
        catch (Exception) { }
    }

    public void CheckCondition()
    {
        StopAllCoroutines();
        
        if(SceneController.currentSceneSceneId < SceneController.Scene.Lobby) return;
        
        if(!this.isOpened) return;
        if(this.gameObject == null || !this.gameObject.activeInHierarchy) return;
        
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        if (playerStorage.ActiveItems == null) return;
        
        Debug.Log("<color=orange>CloverAutoCharger CheckCondition</color>");
        int cloverItemProductionCode = (int)PaymentItem.Clover;
        int timeChargeInfoCode = SBDataSheet.Instance.UsableItemInfo[cloverItemProductionCode].TimeChargeInfo;
        this.chargeTime = SBDataSheet.Instance.TimeChargeItemInfo[timeChargeInfoCode].ChargeTime;
        this.chargeAmount = SBDataSheet.Instance.TimeChargeItemInfo[timeChargeInfoCode].ChargeValue;
        this.chargeStandard = SBDataSheet.Instance.TimeChargeItemInfo[timeChargeInfoCode].ChargeMaxValue;

        if (playerStorage.Clover < this.chargeStandard)
        {
            //충전을 하기 시작한 서버 시간
            var dtoChargeRefTime = SBTime.Instance
                .dtoTimeToServerTime(playerStorage.CloverDto.chargeReferenceTime);

            this.BeginCloverAutoChargeTimer(dtoChargeRefTime);
        }
        else
        {
            this.StopTimer();
            if (playerStorage.Clover >= this.chargeStandard)
            {
                this.cloverTimerText.text = "MAX";
            }

            if (playerStorage.Clover > 99)
            {
                this.cloverAmountText.text = "99+";
            }
            else
            {
                this.cloverAmountText.text = playerStorage.Clover.ToString();
            }
        }
    }
    
    //하트 자동충전에 대한 타이머 (endTime값은 asset 정보로 전달)
    public void BeginCloverAutoChargeTimer(DateTime serverBeginTime)
    {
        //이미 동작중인 경우 기존꺼를 멈추고 다시 시작한다.
        this.StopTimer();

        CancellableSignal signal = new CancellableSignal(() => { return this == null; });
        if (!gameObject.activeInHierarchy) return;


        this.timerCoroutine1 = StartCoroutine(CloverAutoChargeRemainingTimeTask(signal, serverBeginTime));

        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

        if (playerStorage.Clover > 99)
        {
            this.cloverAmountText.text = "99+";
            this.cloverTimerText.text = "MAX";
        }
        else
        {
            this.cloverAmountText.text = playerStorage.Clover.ToString();
        }
        
        Debug.Log("<color=yellow>CLOVER 자동충전 동작시킵니다.</color>");
    }
    
    Coroutine timerCoroutine1 = null;
    //타이머 정지
    public void StopTimer()
    {
        if(this == null) return;

        if (timerCoroutine1 != null) StopCoroutine(timerCoroutine1);
    }
    
    IEnumerator CloverAutoChargeRemainingTimeTask(CancellableSignal signal, DateTime serverBeginTime)
    {
        yield return null;

        DateTime endTime = AddInterval(serverBeginTime);

        var wfef = new WaitForEndOfFrame();

        DateTime now = serverBeginTime;
        TimeSpan remainingTime;
        do
        {
            if (!gameObject.activeInHierarchy) { yield break; }

            now = SBTime.Instance.ServerTime;

            // if(!this.hasFocus) yield break;

            if (now <= endTime)
            {
                remainingTime = endTime - now;
                this.UpdateRemainingTimeText(remainingTime);
            }
            else
            {
                Debug.Log("CloverAutoChargeRemainingTimeTask 타임아웃!");
                PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
                playerStorage.Clover += this.chargeAmount;

                Debug.Log("AddSec : " + this.chargeTime);
                DateTime nextDateTime = SBTime.Instance.UTCServerTime;

                SBDebug.Log(string.Format("playerStorage.CloverDto.chargeReferenceTime : {0}", nextDateTime));
                SBDebug.Log(string.Format("playerStorage.CloverDto.nextDateTime.ToString('o') : {0}", nextDateTime.ToString("o")));

                this.cloverAmountText.text = playerStorage.Clover.ToString();

                this.CheckCondition();
            }

            yield return wfef;
            if (CancellableSignal.IsCanceled(signal)) { yield break; }
        }
        while (now <= endTime);

        DateTime AddInterval(DateTime serverBeginTime)
        {
            var endTime = serverBeginTime.AddSeconds(this.chargeTime);
            while (endTime < SBTime.Instance.ServerTime)
            {
                SBDebug.Log("AddInterval");
                endTime = endTime.AddSeconds(this.chargeTime);
            }

            SBDebug.Log(endTime.ToString("o"));
            return endTime;
        }
    }
    
    private void UpdateRemainingTimeText(TimeSpan remainTime)
    {
        string output = string.Format("{0:D2}:{1:D2}", (int)remainTime.TotalMinutes, remainTime.Seconds);
        this.cloverTimerText.text = output;
    }
}
