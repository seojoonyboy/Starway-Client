using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.type;
using DG.Tweening;
using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class InfiniteModeButtonView : View
    {
        [SerializeField] private Image gaugeValueImage;

        [SerializeField] private TextMeshProUGUI numberText;
        [SerializeField] private TextMeshProUGUI gaugeText;
        [SerializeField] private TextMeshProUGUI levelText;
        
        [SerializeField] private GameObject multipleRewardAlarmObj;
        [SerializeField] private GameObject glowParticleObj;
        [SerializeField] private DOTweenAnimation tweenAnimation;
        private int gaugeMaxValue;
        private int bufferHaveAmount;
        private void Awake()
        {
            this.gaugeMaxValue = SBDataSheet.Instance.StagePurchaseInfo[8].PriceValue;
        }

        private void Start()
        {
            int localeCode = 12000;

            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            if (playerStorage.Locale == "ko")
            {
                this.levelText.text = SBDataSheet.Instance.SystemLocale[localeCode].KoKR;
                this.levelText.text = this.levelText.text.Replace("{0}", "").Trim();
            }
            else
            {
                this.levelText.text = SBDataSheet.Instance.SystemLocale[localeCode].EnUS;
                this.levelText.text = this.levelText.text.Replace("{0}", "").Trim();
            }
        }

        public void UpdateGauge(int haveAmount)
        {
            if (haveAmount > this.gaugeMaxValue)
            {
                gaugeValueImage.fillAmount = 1;
            }
            else
            {
                gaugeValueImage.fillAmount = (float)haveAmount / this.gaugeMaxValue;
            }

            if(haveAmount >= this.gaugeMaxValue) this.SetRewardAvailableState(haveAmount / this.gaugeMaxValue);
            else this.SetRewardUnavailableState();

            this.gaugeText.text = haveAmount + "/" + this.gaugeMaxValue;
            this.bufferHaveAmount = haveAmount;
        }

        public void SetRewardAvailableState(int amount)
        {
            this.multipleRewardAlarmObj.SetActive(true);
            this.glowParticleObj.SetActive(true);
            this.numberText.text = amount.ToString();
        }

        public void SetRewardUnavailableState()
        {
            this.multipleRewardAlarmObj.SetActive(false);
            this.glowParticleObj.SetActive(false);
        }

        public void OnRequestRewardBtn()
        {
            this.tweenAnimation.DORewind();
            this.tweenAnimation.DOPlay();

            if (this.bufferHaveAmount < this.gaugeMaxValue) { return; }
            
            LoadingIndicator.Show();

            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            
            var purchaseInfo = SBDataSheet.Instance.StagePurchaseInfo[8];
            CommonProcessController.BuyChance(purchaseInfo, PaymentItem.InfiniteModeTicket,
                (response, buyNo, dataCode) =>
                {
                    // BuyByMileage 성공.
                    if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                    {
                        CommonProcessController.Ack(CommonProcessController.AckType.StagePurchase, buyNo, dataCode, (ackResponse) =>
                        {
                            // Ack 성공.
                            if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                            {
                                List<VariationItemDto> items = response.data.acquiredItems.ToList().FindAll(x => x.parent != 0);
                                ViewController.OpenRewardPopup(items, () =>
                                {
                                    GameStorage.ItemStorage.GetReward(response.data);
                                });
                                SBDebug.Log("<color=red>무한모드 보상 Ack 성공</color>");
                                this.UpdateGauge(playerStorage.InfiniteModeTicket);
                            }
                            // Ack 실패.
                            else
                            {
                                SBDebug.Log("<color=red>무한모드 보상 Ack 실패</color>");
                            }
                            LoadingIndicator.Hide();
                        });
                    }
                    //  BuyByMileage 실패.
                    else
                    {
                        LoadingIndicator.Hide(); 
                    }
                }
            );
            
            //test code
            // LoadingIndicator.Hide();
            // playerStorage.InfiniteModeTicket -= this.gaugeMaxValue;
            // this.UpdateGauge(playerStorage.InfiniteModeTicket);
        }
    }
}
