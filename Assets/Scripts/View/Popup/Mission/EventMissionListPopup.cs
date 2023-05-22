using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.type;
using EnhancedUI.EnhancedScroller;
using Snowballs.Sheets.Data;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static com.snowballs.SWHJ.Foundation.UIExtention;
using static MissionPopup;

public class EventMissionListPopup : Popup, IEnhancedScrollerDelegate
{

    private List<Info> _data;
    public float cellViewSize;

    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
    [SerializeField] private EnhancedScroller scroller;
    [SerializeField] private RawImage titleImage;

    [SerializeField] private TextMeshProUGUI bottomText;
    [SerializeField] private TextMeshProUGUI missionTitle;
    [SerializeField] private TextMeshProUGUI progress;
    [SerializeField] private TextMeshProUGUI missionRewardTitle;
    [SerializeField] private TextMeshProUGUI missionRewardQuantity;

    [SerializeField] private GameObject missionList;

    [SerializeField] private RawImage rewardTitleImage;
    [SerializeField] private RawImage rewardImage;

    [SerializeField] private GameObject receivableButton, notAchieveButton, completButton;

    [SerializeField] private Image MissionScroll_Image;

    [SerializeField] private Sprite[] missionScrollImage;

    public new class Params : Popup.Params
    {
        public List<MissionStorage.MissionBundleData> datas;
        public string _helpLocale;
        public WWWFile.DownloadPath titleImage;
        public string _bottomLocale;
        public string _missionTitle;
        public WWWFile.DownloadPath _missionRewardTitleImage;
        public string _missionClear;        
        public string _missionAllClear;
        public WWWFile.DownloadPath _missionRewardImage;
        public string _missionRewardTitle;
        public string _missionRewardQuantity;
        public bool IsClearRewardBoxItem;
        public List<ItemBox> ClearRewardBoxItems;

        public MissionStatusType rewardstatus;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }


    // Update is called once per frame
    public override void OnOpen()
    {
        base.OnOpen();

        scroller.Delegate = this;
        Params pB = this.paramBuffer as EventMissionListPopup.Params;
        titleImage.SetTexture(pB.titleImage);
        bottomText.text = pB._bottomLocale;
        missionTitle.text = pB._missionTitle;

        if(null == pB._missionTitle)
        {
            missionList.SetActive(false);
            this.scroller.GetComponent<RectTransform>().offsetMin = new Vector2(0, 0);
            this.scroller.GetComponent<RectTransform>().offsetMax = new Vector2(0, 200);          
        }
        else
        {
            rewardTitleImage.SetTexture(pB._missionRewardTitleImage);
            progress.text = pB._missionClear.ToString() + " / " + pB._missionAllClear.ToString();
            rewardImage.SetTexture(pB._missionRewardImage);
            missionRewardTitle.text = pB._missionRewardTitle;
            missionRewardQuantity.text = "X" + pB._missionRewardQuantity;
        }

        switch (pB.rewardstatus)
        {
            case MissionStatusType.NotAchieve:
                MissionScroll_Image.sprite = missionScrollImage[1];
                ToggleButton(notAchieveButton);
                break;
            case MissionStatusType.Receivable:
                MissionScroll_Image.sprite = missionScrollImage[0];
                ToggleButton(receivableButton);
                break;
            case MissionStatusType.Complete:
                MissionScroll_Image.sprite = missionScrollImage[2];
                ToggleButton(completButton);
                break;
            default:
                MissionScroll_Image.sprite = missionScrollImage[1];
                ToggleButton(notAchieveButton);
                break;
        }


        this.LoadData();
    }

    private void ToggleButton(GameObject targetObj)
    {
        this.notAchieveButton.SetActive(this.notAchieveButton == targetObj);
        this.receivableButton.SetActive(this.receivableButton == targetObj);
        this.completButton.SetActive(this.completButton == targetObj);
    }

    private void LoadData()
    {
        _data = new List<Info>();
        Params pB = this.paramBuffer as EventMissionListPopup.Params;
        for (int i = 0; i < pB.datas.Count; i++)
        {
            Info otherPlayerItem = new Info();
            otherPlayerItem.Title = pB.datas[i].Title;
            otherPlayerItem.rewardTitle = pB.datas[i].RewardTitle;
            otherPlayerItem.rewardIcon = pB.datas[i].RewardImage;
            otherPlayerItem.Quantity = pB.datas[i].Quantity.ToString();
            otherPlayerItem.progress = pB.datas[i].ProgressValue.ToString() + " / " + pB.datas[i].MissionCount.ToString();
            otherPlayerItem.rewardTitleImage = pB.datas[i].TitleImage;
            otherPlayerItem.status = pB.datas[i].status;
            otherPlayerItem.IsClearRewardBoxItem = pB.datas[i].IsRewardBoxItem;
            otherPlayerItem.ClearRewardBoxItems = pB.datas[i].RewardBoxItems;

            _data.Add(otherPlayerItem);
        }
    }


    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        // first, we get a cell from the scroller by passing a prefab.
        // if the scroller finds one it can recycle it will do so, otherwise
        // it will create a new cell.
        EventMissionListItemView cellView = scroller.GetCellView(cellViewPrefab) as EventMissionListItemView;

        // set the name of the game object to the cell's data index.
        // this is optional, but it helps up debug the objects in
        // the scene hierarchy.
        cellView.name = "Cell " + dataIndex.ToString();

        // in this example, we just pass the data to our cell's view which will update its UI        

        cellView.SetData(_data[dataIndex], this);

        // return the cell to the scroller
        return cellView;
    }

    public int GetNumberOfCells(EnhancedScroller scroller)
    {
        return _data.Count;
    }

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        return cellViewSize;
    }

    public class Info
    {
        public string Title;
        public string rewardTitle;
        public WWWFile.DownloadPath rewardIcon;
        public WWWFile.DownloadPath rewardImage;
        public WWWFile.DownloadPath rewardTitleImage;
        public string Quantity;
        public string progress;
        public MissionStatusType status;
        public bool IsClearRewardBoxItem;
        public List<ItemBox> ClearRewardBoxItems;
    }

    public void AllClose()
    {
        this.result.args = true;
        this.OnTriggerX();        
    }

    public void Detail()
    {
        EventDetailPopup.Params p = new EventDetailPopup.Params();
        Params pB = this.paramBuffer as EventMissionListPopup.Params;
        p._Help = pB._helpLocale;
        Popup.Load("Mission/EventDetailPopup", p, (popup, result) => { });
    }

    public void OnClickShowReward()
    {
        CommonProcessController.PlayButtonSound();
        RewardShowPopup.Params popup = new RewardShowPopup.Params();

        int code = GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code;
        var data = GameStorage.ScoreModeStorage.GetScoreModeInfo(code);

        Params pB = this.paramBuffer as EventMissionListPopup.Params;

        popup.itemParam = new List<RewardItemView.Param>();
        
        if (pB.IsClearRewardBoxItem)
        {

            for (int i = 0; i < pB.ClearRewardBoxItems.Count; i++)
            {
                var item = pB.ClearRewardBoxItems[i].GetItemProductionByItemProduction();

                RewardItemView.Param itemParam = new RewardItemView.Param();
                itemParam.itemPath = TextureController.GetTexturePath(item.GetItemResourceByIconImage());
                itemParam.itemName = LocaleController.GetLocale(item.GetItemLocaleByNameLocale());
                itemParam.count = string.Format("X{0}", pB.ClearRewardBoxItems[i].ItemQuantity);

                popup.itemParam.Add(itemParam);
            }

            Popup.Load("RewardShowPopup", popup, (pop, result) => { });

        }
    }
}
