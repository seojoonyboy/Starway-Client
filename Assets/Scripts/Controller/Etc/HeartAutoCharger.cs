using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.Ext.Event;
using com.snowballs.SWHJ.presenter;
using com.snowballs.SWHJ.type;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;
using TMPro;
using Unity.Notifications.Android;
using Unity.VisualScripting;
using UnityEngine.UI;

/// <summary>
/// 하트 남은 시간은 시간을 분으로 환산하여 표시
/// 무제한 하트 발동중인 경우 하트 영역에 무제한 표시 + 무제한 하트의 남은 시간을 텍스트에 표시
/// 무제한 하트가 발동중이 아니고, 남은 하트 수가 5개 이하일 때 충전까지 남은 시간을 텍스트에 표시
/// 남은 하트가 99개 이상일 때는 99+ 로 표시
/// 무제한 하트 발동중인 경우 추가로 무제한 하트를 얻는 경우 남은 시간을 늘려준다. (새로 발동되는 양만큼..)
/// (optional) 하트가 MAX 또는 무제한 하트 발동중인 경우 + 아이콘 제거
/// </summary>
public class HeartAutoCharger : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI heartAmountText;
    [SerializeField] private TextMeshProUGUI heartTimerText;

    [SerializeField] private Image heartIcon;
    [SerializeField] private Sprite unlimitedHeartImage;
    [SerializeField] private Sprite normalHeartImage;

    private int chargeTime;             //하트 충전 걸리는 시간
    private int chargeAmount;           //하트 한번에 몇개씩 충전할지
    private int chargeStandard;         //하트 충전 시작 기준

    private bool isOpened = false;
    
    public void OnOpen()
    {
        this.isOpened = true;
        BroadcastTunnel<string, int>.Add("com.snowballs.SWHJ.AddActiveItem", this.OnConsumeItemEvent);
        BroadcastTunnel<string, int>.Add("com.snowballs.SWHJ.AddUsableItem", this.OnConsumeItemEvent);
        BroadcastTunnel<string, int>.Add("com.snowballs.SWHJ.SceneChange", this.OnConsumeItemEvent);
    }

    private void OnConsumeItemEvent(int paymentItem)
    {
        if(!this.isOpened) return;
        
        Debug.Log("Heart 관련 ConsumeItem Event 감지됨");
        try
        {
            this.CheckCondition();
        }
        catch (Exception) { }
    }

    private void CheckCondition()
    {
        if(SceneController.currentSceneSceneId < SceneController.Scene.Lobby) return;
        
        if(!this.isOpened) return;
        if(this.gameObject == null || !this.gameObject.activeInHierarchy) return;

        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        
        Debug.Log("<color=orange>HeartAutoCharger CheckCondition</color>");
        int heartItemProductionCode = (int)PaymentItem.Heart;
        int timeChargeInfoCode = SBDataSheet.Instance.UsableItemInfo[heartItemProductionCode].TimeChargeInfo;
        this.chargeTime = SBDataSheet.Instance.TimeChargeItemInfo[timeChargeInfoCode].ChargeTime;
        this.chargeAmount = SBDataSheet.Instance.TimeChargeItemInfo[timeChargeInfoCode].ChargeValue;
        this.chargeStandard = SBDataSheet.Instance.TimeChargeItemInfo[timeChargeInfoCode].ChargeMaxValue;

        if(playerStorage.ActiveItems == null) return;
        var unlimitedHeartItems = playerStorage.ActiveItems.ToList().FindAll(x => (x.code == 1) && (SBTime.Instance.dtoTimeToServerTime(x.endedAt) >= SBTime.Instance.ServerTime));
        //무제한 하트가 존재하는 경우
        if (unlimitedHeartItems.Count > 0)
        {
            DateTime endTimeDT = SBTime.Instance.dtoTimeToServerTime(unlimitedHeartItems[0].endedAt);
            if(endTimeDT <= SBTime.Instance.UTCServerTime){ return; }
            Debug.Log("<color=yellow>HEART 무제한 하트 감지되었고, endedAt : " + endTimeDT + "</color>");
            
            this.BeginUnlimitedHeartRemainTimer(endTimeDT);
        }
        //무제한 하트가 존재하지 않음
        else
        {
            this.heartIcon.sprite = this.normalHeartImage;
            
            if (playerStorage.Heart < this.chargeStandard)
            {
                //충전을 하기 시작한 서버 시간
                var dtoChargeRefTime = SBTime.Instance
                    .dtoTimeToServerTime(playerStorage.HeartDto.chargeReferenceTime);

                this.BeginHeartAutoChargeTimer(dtoChargeRefTime);
            }
            else
            {
                this.StopTimer();
                if (playerStorage.Heart >= this.chargeStandard)
                {
                    this.heartTimerText.text = "MAX";
                }
                
                if (playerStorage.Heart > 99)
                {
                    this.heartAmountText.text = "99+";
                }
                else
                {
                    this.heartAmountText.text = playerStorage.Heart.ToString();
                }
            }
        }
    }

    Coroutine timerCoroutine1 = null;
    Coroutine timerCoroutine2 = null;
    //타이머 정지
    public void StopTimer()
    {
        if(this == null) return;
        
        if (timerCoroutine1 != null) StopCoroutine(timerCoroutine1);
        if (timerCoroutine2 != null) StopCoroutine(timerCoroutine2);
    }

    //하트 자동충전에 대한 타이머 (endTime값은 asset 정보로 전달)
    public void BeginHeartAutoChargeTimer(DateTime serverBeginTime)
    {
        //이미 동작중인 경우 기존꺼를 멈추고 다시 시작한다.
        this.StopTimer();
        
        CancellableSignal signal = new CancellableSignal(() => { return this == null; });
        if (!gameObject.activeInHierarchy) return;

        
        this.timerCoroutine1 = StartCoroutine(HeartAutoChargeRemainingTimeTask(signal, serverBeginTime));

        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        
        if (playerStorage.Heart > 99)
        {
            this.heartAmountText.text = "99+";
            this.heartTimerText.text = "MAX";
        }
        else
        {
            this.heartAmountText.text = playerStorage.Heart.ToString();
        }

        this.heartIcon.sprite = this.normalHeartImage;
        Debug.Log("<color=yellow>HEART 자동충전 동작시킵니다.</color>");
    }
    
    //하트 무제한 남은시간에 대한 타이머 (endTimer값은 PlayerDto 값 전달)
    public void BeginUnlimitedHeartRemainTimer(DateTime endTime)
    {
        //이미 동작중인 경우 기존꺼를 멈추고 다시 시작한다.
        this.StopTimer();
        
        CancellableSignal signal = new CancellableSignal(() => { return this == null; });
        if (!gameObject.activeInHierarchy) return;
        
        this.timerCoroutine2 = StartCoroutine(UnlimitedHeartRemainingTimeTask(signal, endTime));
        
        this.heartAmountText.text = String.Empty;
        this.heartIcon.sprite = this.unlimitedHeartImage;
        Debug.Log("<color=yellow>HEART 무제한 타이머 동작시킵니다.</color>");
    }

    //하트 자동충전에 대한 코루틴
    IEnumerator HeartAutoChargeRemainingTimeTask(CancellableSignal signal, DateTime serverBeginTime)
    {
        yield return null;

        DateTime endTime = serverBeginTime.AddSeconds(this.chargeTime);
        var wfef = new WaitForEndOfFrame();
        
        DateTime now = serverBeginTime;
        TimeSpan remainingTime;
        do
        {
            if (!gameObject.activeInHierarchy) { yield break; }

            
            now = SBTime.Instance.ServerTime;
        
            if (now <= endTime)
            {
                remainingTime = endTime - now;
                this.UpdateRemainingTimeText(remainingTime);
            }
            else
            {
                Debug.Log("HeartAutoChargeRemainingTimeTask 타임아웃!");
                PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
                playerStorage.Heart += this.chargeAmount;

                Debug.Log("AddSec : " + this.chargeTime);
                DateTime nextDateTime = SBTime.Instance.UTCServerTime;
                playerStorage.HeartDto.chargeReferenceTime = nextDateTime.ToString("o");
                this.heartAmountText.text = playerStorage.Heart.ToString();
                
                this.CheckCondition();
            }
            
            yield return wfef;
            if (CancellableSignal.IsCanceled(signal)) { yield break; }
        }
        while (now <= endTime);
    }
    
    /// <summary>
    /// 남은 시간
    /// </summary>
    /// <param name="signal"></param>
    /// <param name="endTime"></param>
    /// <returns></returns>
    IEnumerator UnlimitedHeartRemainingTimeTask(CancellableSignal signal, DateTime endTime)
    {
        var wfef = new WaitForEndOfFrame();

        DateTime now;
        TimeSpan remainingTime;
        do
        {
            if(!gameObject.activeSelf) { yield break; }
            now = SBTime.Instance.ServerTime;

            if (now <= endTime)
            {
                remainingTime = endTime - now;
                this.UpdateRemainingTimeText(remainingTime);
            }
            else
            {
                this.StopTimer();
                this.CheckCondition();
            }
            
            yield return wfef;
            if (CancellableSignal.IsCanceled(signal)) { yield break; }
        }
        while (now <= endTime);
    }

    private void UpdateRemainingTimeText(TimeSpan remainTime)
    {
        string output = string.Format("{0:D2}:{1:D2}", (int)remainTime.TotalMinutes, remainTime.Seconds);
        this.heartTimerText.text = output;
    }

    private void OnDestroy()
    {
        if(this.timerCoroutine1 != null) StopCoroutine(this.timerCoroutine1);
        if(this.timerCoroutine2 != null) StopCoroutine(this.timerCoroutine2);
        
        BroadcastTunnel<string, int>.Remove("com.snowballs.SWHJ.AddActiveItem", this.OnConsumeItemEvent);
        BroadcastTunnel<string, int>.Remove("com.snowballs.SWHJ.AddUsableItem", this.OnConsumeItemEvent);
        BroadcastTunnel<string, int>.Remove("com.snowballs.SWHJ.SceneChange", this.OnConsumeItemEvent);
    }

    private const string channel_id = "heartChange";
    private int channel_index = -1;
    private void ScheduleHeartFullNotification(int seconds, string localeHeaderText, string localeContext)
    {
        var channel = new AndroidNotificationChannel()
        {
            Id = channel_id,
            Name = "Default Channel",
            Importance = Importance.Default,
            Description = "Generic notifications"
        };
        
        AndroidNotificationCenter.RegisterNotificationChannel(channel);
        
        var notification = new AndroidNotification();
        notification.Title = localeHeaderText;
        notification.Text = localeContext;
        notification.FireTime = System.DateTime.Now.AddSeconds(seconds);
        
        this.channel_index = AndroidNotificationCenter.SendNotification(notification, channel_id);
    }

    private void CancelNotification()
    {
        if(this.channel_index != -1)
            AndroidNotificationCenter.CancelNotification(this.channel_index);
    }
}
