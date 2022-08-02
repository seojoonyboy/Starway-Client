using System;
using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.type;
using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Util;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BoosterItemView : MonoBehaviour
{


    [SerializeField] private Image btnMainImage;
    [SerializeField] private RawImage icon;

    [SerializeField] private GameObject selectedObj;   //사용 선택 아이콘
    [SerializeField] private GameObject buyObj;        //구매 필요 알림 아이콘
    [SerializeField] private GameObject numberObj;     //보유 갯수 아이콘

    [SerializeField] private TextMeshProUGUI numberValue;

    [SerializeField] private Sprite onImage;    //활성화 되었을 때 버튼 이미지
    [SerializeField] private Sprite offImage;   //비활성화 되었을 때 버튼 이미지

    [SerializeField] private GameObject unlimited;
    [SerializeField] private TextMeshProUGUI remainingTime;

    [SerializeField] private Button button;

    private bool isSelected = false;
    public bool IsSelected => this.isSelected;
    private bool hasItem = false;

    public State CountState = State.None;
    
    private Params parmBuffer = null;

    public enum State
    {
        None,
        NotHave, // 소지하고 있지 않음.
        Have,      // 소지 중.
        Unlimited, // 무제한 적용중.
    }

    public class Params
    {
        public int code;    //아이템 코드 값
        public int amount;  //현재 보유 수

        public State state;
        public Func<DateTime> timeFunc;
        public DateTime endTime;

        public Action refresh;

        public Popup pop;
    }

    private void Start()
    {
        if (parmBuffer.state == State.Unlimited)
        {
            this.isSelected = true;
        }
        else
        {
            this.isSelected = false;
        }
    }

    public void OnClick()
    {
        // 수량이 있는가? (없으면 선택불가)
        // 수량이 없는 경우 클릭시 부스터 아이템 구매 유도 팝업
        if(parmBuffer.state == State.Unlimited)
        {
            return;
        }

        if (!hasItem)
        {
            parmBuffer.pop.Hide();
            ViewController.OpenBuyUnlimitedPopup((PaymentItem)this.parmBuffer.code, (isOk) =>
            {
                parmBuffer.pop.Show();

                if (isOk)
                {
                    parmBuffer.refresh();
                }
            });
            /*ConfirmWithIconPopup.Params cwP = new ConfirmWithIconPopup.Params();
            cwP.isCloseBtnNeed = true;
            //slot1 = 십자가
            if (this.parmBuffer.code == (int)PaymentItem.SlotItem1)
            {
                cwP.Code = 35;
                cwP.iconImage = Resources.Load<Sprite>("UI/Ingame/Ico_Ingame_Skill_03");
            }
            //slot2 = 폭탄
            else if (this.parmBuffer.code == (int)PaymentItem.SlotItem2)
            {
                cwP.Code = 36;
                cwP.iconImage = Resources.Load<Sprite>("UI/Ingame/Ico_Ingame_Skill_05");
            }
            //slot3 = 미러볼
            else if (this.parmBuffer.code == (int)PaymentItem.SlotItem3)
            {
                cwP.Code = 37;
                cwP.iconImage = Resources.Load<Sprite>("UI/Ingame/Ico_Ingame_Skill_01");
            }
            
            Popup.Load("System/ConfirmWithIconPopup", cwP, (popup, result) =>
            {
                //구매 한 경우
                if (result.isOnOk)
                {
                    //구매 처리 요청
                    this.RequestBoosterItemsTask(this.parmBuffer.code, () =>
                    {
                        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
                        playerStorage.UpdatePlayerInfo(() =>
                        {
                            this.ActiveToggle();
                        });
                    });
                }
                //구매 취소
                else
                {
                    this.DeActiveToggle();
                }
            });*/
            return;
        }
        
        bool prevSelected = this.isSelected;
        if (prevSelected)
        {
            this.DeActiveToggle();
        }
        else
        {
            this.ActiveToggle();
        }
    }
    
    private void RequestBoosterItemsTask(Int32 itemCode, Action cb)
    {
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

        int stagePurchaseInfoCode = itemCode;
        int buyNo = (int)GameStorage.Instance.GetStorage<PlayerStorage>()
            .GetStagePurchaseCounting(stagePurchaseInfoCode).total + 1;
        long prevCurrencyAmount = playerStorage.Diamond;
        
        StageChanceDto stageChanceDto =
            new StageChanceDto(
                stagePurchaseInfoCode, 
                buyNo, 
                (Int32)prevCurrencyAmount
            );

        ushort stageChangeRequestCount = 0;
        string timeHash = SBString.GetHash(SBTime.Instance.ServerTime.ToString());
        RequestDto<StageChanceDto> stageChanceRequestDto = new RequestDto<StageChanceDto>(
            stageChangeRequestCount, 
            stageChanceDto, 
            timeHash, 
            Guid.NewGuid().ToString()
        );
        
        GameStage.BuyChance(stageChanceRequestDto, (responseDto) =>
        {
            if ((ResponseCode)responseDto.code == ResponseCode.OK)
            {
                var acquiredItems = responseDto.data.acquiredItems;
                if ((acquiredItems != null) && (acquiredItems.Length > 0))
                {
                    CommonProcessController.Ack(
                        CommonProcessController.AckType.StagePurchase, 
                        buyNo, 
                        stagePurchaseInfoCode, 
                        (ackResponse) =>
                        {
                            LoadingIndicator.Hide();
            
                            if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                            {
                                Debug.Log(stagePurchaseInfoCode + "<color=blue> 부스터 아이템 구매 완료</color>");
                                cb?.Invoke();
                            }
                            else
                            {
                                Debug.Log(stagePurchaseInfoCode + "<color=blue>부스터 아이템 구매 실패</color>");
                                cb?.Invoke();
                            }
                        }
                    );
                }
                else
                {
                    LoadingIndicator.Hide();
                }
            }
            else
            {
                LoadingIndicator.Hide();
                Debug.Log("<color=green>부스터 아이템 구매 실패</color>");
                cb?.Invoke();
            }
        });
    }

    private void DeActiveToggle()
    {
        this.isSelected = false;
        this.btnMainImage.sprite = offImage;
        this.selectedObj.SetActive(false);
        
        if (hasItem) NormalMode();
        else BuyMode();

        void BuyMode()
        {
            this.buyObj.SetActive(true);
            this.numberObj.SetActive(false);
        }

        void NormalMode()
        {
            this.buyObj.SetActive(false);
            this.numberObj.SetActive(true);
        }
    }

    private void ActiveToggle()
    {
        this.isSelected = true;
        this.selectedObj.SetActive(true);
        this.btnMainImage.sprite = onImage;
        this.numberObj.SetActive(false);
    }

    public void OnRefresh(Params p)
    {
        this.parmBuffer = p;
        
        this.hasItem = p.amount > 0;

        CountState = p.state;

        if (p.state == State.Unlimited)
        {
            this.unlimited.gameObject.SetActive(true);
            this.btnMainImage.sprite = onImage;
            this.button.interactable = false;

            var now = p.timeFunc();
            var remainingTime = p.endTime - now;

            var signal = new CancellableSignal(() =>
            {
                return this == null;
            });

            CoroutineTaskManager.AddTask(this.RemainingTimeTask(signal, p));
        }
        else
        {
            this.unlimited.gameObject.SetActive(false);

            this.button.interactable = true;

            if (hasItem)
            {
                this.buyObj.SetActive(false);
                this.numberObj.SetActive(true);
                this.numberValue.text = p.amount.ToString();
            }
            else
            {
                this.buyObj.SetActive(true);
                this.numberValue.text = "0";
                this.numberObj.SetActive(false);
            }
        }
    }

    IEnumerator RemainingTimeTask(CancellableSignal signal, Params param)
    {
        var wfef = new WaitForEndOfFrame();

        DateTime now;
        TimeSpan remainingTime;
        do
        {
            now = param.timeFunc();

            if (now <= param.endTime)
            {
                remainingTime = param.endTime - now;
                this.UpdateRemainingTime(remainingTime);
            }
            else
            {
                this.SetEndTime(param);
            }
            yield return wfef;
            if (CancellableSignal.IsCanceled(signal)) { yield break; }
        }
        while (now <= param.endTime);

        this.SetEndTime(param);
    }

    void SetEndTime(Params param)
    {
        this.isSelected = false;
        this.btnMainImage.sprite = offImage;

        if (this.hasItem)
        {
            param.state = State.Have;
        }
        else
        {
            param.state = State.NotHave;
        }

        this.OnRefresh(param);

    }

    void UpdateRemainingTime(TimeSpan time)
    {
        this.remainingTime.text = string.Format("{0:D2}:{1:D2}", (int)Math.Truncate(time.TotalMinutes), time.Seconds);
    }
  
}
