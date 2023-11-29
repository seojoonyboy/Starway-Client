using System;
using System.Collections;
using UnityEngine;
using Snowballs.Client.Model;
using Snowballs.Client.Ext.Event;
using Snowballs.Client.Type;
using Snowballs.Sheets;
using Snowballs.Util;
using TMPro;

namespace Snowballs.Client.Etc
{
    public class RhythmTicketAutoCharger : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI rhythmTicketAmountText;
        [SerializeField] private TextMeshProUGUI rhythmTicketTimerText;

        private int chargeTime; //리듬티켓 충전 걸리는 시간
        private int chargeAmount; //리듬티켓 한번에 몇개씩 충전할지
        private int chargeStandard; //리듬티켓 충전 시작 기준

        private bool isOpened = false;

        // Todo : PlayerStorage에 아직 RhyThmTicket에 관한 정보가없어서 추후에 다시 작업

        public void OnOpen()
        {
            if (this.isOpened)
                return;

            BroadcastTunnel<string, int>.Add("com.snowballs.SWHJ.AddActiveItem", this.OnConsumeItemEvent);
            BroadcastTunnel<string, int>.Add("com.snowballs.SWHJ.AddUsableItem", this.OnConsumeItemEvent);

            this.isOpened = true;
        }

        private void OnEnable()
        {
            if (!this.isOpened)
                return;

            SBDebug.Log("RhythmTicketAutoCharger OnEnable ~~ ");
            this.CheckCondition();
        }

        private void OnConsumeItemEvent(int paymentItem)
        {
            if (!this.isOpened) return;

            Debug.Log("리듬티켓 관련 ConsumeItem Event 감지됨");
            try
            {
                this.CheckCondition();
            }
            catch (Exception)
            {
            }
        }

        public void CheckCondition()
        {
            StopAllCoroutines();

            if (SceneController.currentSceneSceneId < SceneController.Scene.SelectLobby) return;

            if (!this.isOpened) return;
            if (this.gameObject == null) return;

            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            if (playerStorage.ActiveItems == null) return;

            Debug.Log("<color=orange>RhythmTicketAutoCharger CheckCondition</color>");
            int rhythmTicketItemProductionCode = (int)PaymentItem.RhythmTicket;
            int timeChargeInfoCode = SBDataSheet.Instance.UsableItemInfo[rhythmTicketItemProductionCode].TimeChargeInfo;
            this.chargeTime = SBDataSheet.Instance.TimeChargeItemInfo[timeChargeInfoCode].ChargeTime;
            this.chargeAmount = SBDataSheet.Instance.TimeChargeItemInfo[timeChargeInfoCode].ChargeValue;
            this.chargeStandard = SBDataSheet.Instance.TimeChargeItemInfo[timeChargeInfoCode].ChargeMaxValue;

            if (playerStorage.RhythmTicket < this.chargeStandard)
            {
                // 충전을 하기 시작한 서버 시간
                // 추후에 리듬으로 수정
                var dtoChargeRefTime = SBTime.Instance
                    .dtoTimeToServerTime(playerStorage.RhythmTicketDto.chargeReferenceTime);

                // 추후에 리듬으로 수정
                this.BeginRhythmTicketAutoChargeTimer(dtoChargeRefTime);
            }
            else
            {
                // 추후에 리듬으로 수정
                this.StopTimer();
                if (playerStorage.RhythmTicket >= this.chargeStandard)
                {
                    this.rhythmTicketTimerText.text = "MAX";
                }

                if (playerStorage.RhythmTicket > 99)
                {
                    this.rhythmTicketAmountText.text = "99+";
                }
                else
                {
                    this.rhythmTicketAmountText.text = playerStorage.RhythmTicket.ToString();
                }
            }
        }

        //하트 자동충전에 대한 타이머 (endTime값은 asset 정보로 전달)
        public void BeginRhythmTicketAutoChargeTimer(DateTime serverBeginTime)
        {
            //이미 동작중인 경우 기존꺼를 멈추고 다시 시작한다.
            this.StopTimer();

            CancellableSignal signal = new CancellableSignal(() => { return this == null; });
            if (!gameObject.activeInHierarchy) return;


            this.timerCoroutine1 = StartCoroutine(RhythmTicketAutoChargeRemainingTimeTask(signal, serverBeginTime));

            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

            if (playerStorage.RhythmTicket > 99)
            {
                this.rhythmTicketAmountText.text = "99+";
                this.rhythmTicketTimerText.text = "MAX";
            }
            else
            {
                this.rhythmTicketAmountText.text = playerStorage.RhythmTicket.ToString();
            }

            Debug.Log("<color=yellow>RhythmTicket 자동충전 동작시킵니다.</color>");
        }

        Coroutine timerCoroutine1 = null;

        //타이머 정지
        public void StopTimer()
        {
            if (this == null) return;

            if (timerCoroutine1 != null) StopCoroutine(timerCoroutine1);
        }

        IEnumerator RhythmTicketAutoChargeRemainingTimeTask(CancellableSignal signal, DateTime serverBeginTime)
        {
            yield return null;

            DateTime endTime = AddInterval(serverBeginTime);

            var wfef = new WaitForEndOfFrame();

            DateTime now = serverBeginTime;
            TimeSpan remainingTime;
            do
            {
                if (!gameObject.activeInHierarchy)
                {
                    yield break;
                }

                now = SBTime.Instance.ServerTime;

                // if(!this.hasFocus) yield break;

                if (now <= endTime)
                {
                    remainingTime = endTime - now;
                    this.UpdateRemainingTimeText(remainingTime);
                }
                else
                {
                    SBDebug.Log("RhythmTicketAutoChargeRemainingTimeTask 타임아웃!");
                    PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
                    playerStorage.RhythmTicket += this.chargeAmount;

                    SBDebug.Log("AddSec : " + this.chargeTime);
                    DateTime nextDateTime = SBTime.Instance.UTCServerTime;

                    SBDebug.Log(string.Format("playerStorage.RhythmTicketDto.chargeReferenceTime : {0}", nextDateTime));
                    SBDebug.Log(string.Format("playerStorage.RhythmTicketDto.nextDateTime.ToString('o') : {0}",
                        nextDateTime.ToString("o")));

                    this.rhythmTicketAmountText.text = playerStorage.RhythmTicket.ToString();

                    this.CheckCondition();
                }

                yield return wfef;
                if (CancellableSignal.IsCanceled(signal))
                {
                    yield break;
                }
            } while (now <= endTime);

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
            this.rhythmTicketTimerText.text = output;
        }

        private void OnDisable()
        {
            if (!this.isOpened)
                return;

            SBDebug.Log("RhythmTicketAutoCharger OnDisable!!!");
            StopTimer();
        }
    }
}
