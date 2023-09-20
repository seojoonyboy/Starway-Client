using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using EnhancedUI.EnhancedScroller;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using Snowballs.Sheets;
using com.snowballs.SWHJ.type;
using NaughtyAttributes;
using TMPro;

public class GachaEventRewardPopup : Popup, IEnhancedScrollerDelegate
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("카드 뽑기씬에서 소원 보상을 획득할 때 나타납니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("GachaEventRewardCellViewItem라는 프리팹을 가져와서 사용합니다.\nGachaEventRewardCellViewItem프리팹도 수정 할 필요가 있으면 해야 할 것 같습니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    // 스크롤
    [SerializeField] private EnhancedScroller scroller;

    // 스크롤에서 생성되어지는 프리팹
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;

    // 기본 Cell의 높이 값.
    [SerializeField] private float cellHeight;

    [SerializeField] private TMP_Text periodTitle;

    [SerializeField] private TMP_Text period;
    [SerializeField] private TMP_Text desc;

    GachaEventRewardCellView.OnGetParamDelegate onGetParamDelegate;
    GachaEventRewardCellView.OnClickReceiveDelegate onClickReceiveDelegate;

    public float CellHeight
    {
        get
        {
            return this.cellHeight;
        }
    }

    // 총 아이템 개수.
    private int maxCount;

    
    public new class Params : Popup.Params
    {
        public List<GachaEventRewardCellView.Param> items;
        public string periodTitle;
        public string desc;
        public string period;
        public GachaEventRewardCellView.OnClickReceiveDelegate onClickReceiveDelegate;
    }

    public enum EVENT
    {
        Receive,
    }

    public void Start()
    {
        this.scroller.Delegate = this;
    }

    public override void OnOpen()
    {
        base.OnOpen();
  
        Params param = (Params)this.paramBuffer;

        this.SetData(param);
    }

    public void SetData(Params param)
    {
        var items = param.items;
        this.maxCount = items.Count;
        this.period.text = param.period;
        this.periodTitle.text = param.periodTitle;
        this.desc.text = param.desc;

        this.onClickReceiveDelegate = (view, dataIndex) =>
        {
            param.onClickReceiveDelegate(view, dataIndex);
        };

        this.onGetParamDelegate = (view, dataIndex) =>
        {
            return param.items[dataIndex];
           // int index = cell.Di + dataIndex;
           //  return GetCardParam(index, param.type);
        };
   
        this.scroller.ReloadData();
    }

    public int GetNumberOfCells(EnhancedScroller scroller)
    {
        return this.maxCount;
    }

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        return this.cellHeight;
    }

    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        GachaEventRewardCellView cellView = scroller.GetCellView(cellViewPrefab) as GachaEventRewardCellView;

        cellView.name = dataIndex.ToString();
        cellView.dataIndex = dataIndex;
        cellView.cellIndex = cellIndex;

        // pass in a reference to our data set with the offset for this cell
        cellView.SetData(this.onGetParamDelegate, this.onClickReceiveDelegate);

        // return the cell to the scroller
        return cellView;
    }
}
