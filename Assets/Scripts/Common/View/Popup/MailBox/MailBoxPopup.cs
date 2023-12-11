using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Particle;
using Snowballs.Client.Model;
using Snowballs.Client.View;
using Snowballs.Client.Ext.Event;
using Snowballs.Client.Foundation;
using Snowballs.Client.Scene;
using Snowballs.Client.Type;
using DG.Tweening;
using EnhancedScrollerDemos.FlickSnap;
using EnhancedUI.EnhancedScroller;
using NaughtyAttributes;
using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Util;
using TMPro;
using UnityEngine;

public class MailBoxPopup : Popup, IEnhancedScrollerDelegate
{
    private List<Item> _data;
    public float cellViewSize;
    
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("로비 상단 UI 우편모양 아이콘 클릭시 나타납니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("MailBoxItem도 같이 수정 해주셔야 합니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
    [SerializeField] private EnhancedScroller scroller;

    [SerializeField] private TextMeshProUGUI footerText;

    [SerializeField] private TextMeshProUGUI noMessageText;

    [SerializeField] private GameObject adItem;
    [SerializeField] private TextMeshProUGUI adHeaderText;
    [SerializeField] private TextMeshProUGUI adContext;
    [SerializeField] private TextMeshProUGUI adViewText;
    [SerializeField] private GameObject mailBox;
    [SerializeField] private GameObject blur;
    [SerializeField] private GameObject contents;

    public float value;

    public new class Params : Popup.Params
    {
        public PostDto[] posts;

        public Int32? adRewardHeaderLocaleCode;
        public Int32? adRewardDescLocaleCode;
        
        public Int32? viewBtnLocaleCode;
        public Int32? receiveBtnLocaleCode;
        public Int32? moveBtnLocaleCode;

        public Int32? footerDescLocaleCode;

        public bool isADAvailable;
    }

    private void Start()
    {
        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO:  
                break;
            default:
                MoveEffect.PopupFadeEffect(mailBox,1f);
                break;
        }
    }

    public override void OnOpen()
    {
        BroadcastTunnel<string, int>.Notify("com.snowballs.SWHJ.OffMailBoxNewMark", 2);
        GameStorage.MailBoxStorage.LastMailBoxCount = GameStorage.MailBoxStorage.UnreadMailBoxCount;
        GameStorage.MailBoxStorage.MessageADViewDate = SBTime.Instance.ServerTime;

        Params pB = this.paramBuffer as MailBoxPopup.Params;

        base.OnOpen();

        scroller.Delegate = this;

        if (pB.posts != null) 
            this.LoadData(pB.posts);

        pB.isADAvailable = GameStorage.ADStorage.IsEnable(ADType.Message);
        

        if (pB.isADAvailable)
        {
            this.adItem.gameObject.SetActive(true);
            this.adHeaderText.text = LocaleController.GetSystemLocale(10001);

            var data = SBDataSheet.Instance.Advertisement[(int)ADType.Message];

            this.adContext.text = string.Format(LocaleController.GetSystemLocale(10002), LocaleController.GetLocale(data.GetItemProductionByItem().GetItemLocaleByNameLocale()), data.Quantity.ConvertCommaString());
            this.adViewText.text = LocaleController.GetSystemLocale(10003);
            //    this.scroller.GetComponent<RectTransform>().sizeDelta = new Vector2(this.scroller.GetComponent<RectTransform>().sizeDelta.x, 0f);
            //this.scroller.GetComponent<RectTransform>().sizeDelta = new Vector2(this.scroller.GetComponent<RectTransform>().sizeDelta.x, value);
            //this.scroller.transform.localPosition = new Vector3(0, 410f, 0);
            this.contents.GetComponent<RectTransform>().offsetMax = new Vector2(this.contents.GetComponent<RectTransform>().offsetMax.x, -210);
        }
        else
        {
            this.adItem.gameObject.SetActive(false);
            this.contents.GetComponent<RectTransform>().offsetMax = new Vector2(this.contents.GetComponent<RectTransform>().offsetMax.x, 0);
            //  this.scroller.GetComponent<RectTransform>().sizeDelta = new Vector2(this.scroller.GetComponent<RectTransform>().sizeDelta.x, 520f);
            //this.scroller.transform.localPosition = new Vector3(0, 660f, 0);
        }

        noMessageText.text = LocaleController.GetSystemLocale(10007);
        footerText.text = LocaleController.GetSystemLocale((pB.footerDescLocaleCode.HasValue) ? pB.footerDescLocaleCode.Value : 10006);

        if (pB.posts.Length > 6)
        {
            blur.SetActive(true);
        }
        else
        {
            blur.SetActive(false);
        }

        if ((pB.posts != null && pB.posts.Length != 0) || pB.isADAvailable)
        {
            noMessageText.gameObject.SetActive(false);
            footerText.gameObject.SetActive(true);
        }
        else
        {
            noMessageText.gameObject.SetActive(true);
            footerText.gameObject.SetActive(false);
        }
    }

    bool isRequesting = false;

    public void RefreshData()
    {
        if (isRequesting)
            return;

        LoadingIndicator.Show();

        isRequesting = true;
        GamePost.GetList((response =>
        {
            isRequesting = false;
            if (response.code == (int)ResponseCode.OK)
            {
                Params pB = this.paramBuffer as MailBoxPopup.Params;
                pB.posts = response.data.posts;
                this.OnOpen();

                LoadingIndicator.Hide();
            }
            else
            {
                LoadingIndicator.Hide();
            }
        }));
    }

    private void LoadData(PostDto[] posts)
    {
        Params pB = this.paramBuffer as MailBoxPopup.Params;
        
        _data = new List<Item>();
        
        for (int i = 0; i < posts.Length; i++)
        {
            Item newItem = new Item();
            newItem.data = posts[i];
            newItem.parentPopup = this;
            newItem.isPostItem = true;
            newItem.timeFunc = () => { return SBTime.Instance.ServerTime; };
            newItem.endTime = SBTime.Instance.dtoTimeToServerTime(posts[i].expiredAt);
            _data.Add(newItem);
        }
    }

    public int GetNumberOfCells(EnhancedScroller scroller)
    {
        return _data.Count;
    }

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        return cellViewSize;
    }

    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        // first, we get a cell from the scroller by passing a prefab.
        // if the scroller finds one it can recycle it will do so, otherwise
        // it will create a new cell.
        MailBoxItemView cellView = scroller.GetCellView(cellViewPrefab) as MailBoxItemView;
        
        // set the name of the game object to the cell's data index.
        // this is optional, but it helps up debug the objects in
        // the scene hierarchy.
        cellView.name = "Cell " + dataIndex.ToString();

        // in this example, we just pass the data to our cell's view which will update its UI
        cellView.SetData(_data[dataIndex]);
        // return the cell to the scroller
        return cellView;
    }

    public void ShowRefreshToast()
    {
        if (isRequesting)
            return;

        Toast.Active(LocaleController.GetSystemLocale(322), 0.8f);
    }

    public void OnClickADShow()
    {
        CommonProcessController.ShowRewardVideo(ADType.Message, (isRewarded) =>
        {
            if (isRewarded)
            {
                // ���� api ��û �߰� ��. �������̸� .

                var networkManager = GameScene.Instance.NetworkManager;

                SBDebug.Log("CurrentUUID = " + IronSourceManager.Instance.CurrentUUID);

                ADDto dto = new ADDto((int)ADType.Message, IronSourceManager.Instance.CurrentUUID);
                RequestDto<ADDto> requestDto = new RequestDto<ADDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                networkManager.ADReward(requestDto, (response) =>
                {
                    if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                    {
                        GameStorage.PlayerStorage.UpdateADInfoCount((int)ADType.Message);

                        HistoryDto dto = new HistoryDto("Advertisement", (int)ADType.Message);

                        RequestDto<HistoryDto> requestDto = new RequestDto<HistoryDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
                        var networkManager = GameScene.Instance.NetworkManager;
                        networkManager.Ack(requestDto, ackResponse =>
                        {
                            if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                            {
                                if (SceneController.currentSceneSceneId == SceneController.Scene.SelectLobby)
                                {
                                    GameScene.unreceivedADReward.Clear();
                                }
                                SBDebug.Log("���� ���� �Ϸ�!!!!!!");

                                ViewController.OpenRewardPopup(response.data, () =>
                                {
                                    // ���� ��ǰ�� �����Ѵ�.            
                                    GameStorage.ItemStorage.GetReward(response.data);

                                    RefreshData();
                                });                     
                            }
                            else
                            {
                                // ���� Ack ����.
                                SBDebug.Log("ADReward Ack Fail.");
                            }
                        });
                    }
                    else
                    {
                        // ���� ��û ����.
                        SBDebug.Log("ADReward Fail.");
                    }
                });
            }
        }, this);
    }
    public override void OnTriggerX()
    {
        base.OnTriggerX();

        //GoodsView.Instance.Hide();
    }
    public override void OnTriggerOk()
    {
        base.OnTriggerOk();

        //GoodsView.Instance.Hide();
    }

    public override void Close()
    {
        base.Close();

        DOTween.Kill("popupFade");
    }

    public class Item
    {
        public MailBoxPopup parentPopup;
        public PostDto data;
        public bool isPostItem;
        
        public Func<DateTime> timeFunc;
        public DateTime endTime;
    }
}
