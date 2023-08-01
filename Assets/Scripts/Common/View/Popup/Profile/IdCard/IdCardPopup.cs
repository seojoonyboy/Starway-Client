using com.snowballs.SWHJ.client.view;
using EnhancedUI.EnhancedScroller;
using System;
using System.Collections.Generic;
using UnityEngine;
using Id = IdCardPopup;

public class IdCardPopup :Popup,IEnhancedScrollerDelegate
{
    public static IdCardPopup instance;
    
    private const int numberOfCellsPerRow = 2;

    [Header("EnhancedScroll")]
    [SerializeField] private EnhancedScroller scroller;
    public EnhancedScroller shareScroller => this.scroller;
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
    
    private List<Params> dataList;
    
    [SerializeField] private int screenCount;
    
    [Header("Icon")]
    [SerializeField] private GameObject filterCheck;
    [SerializeField] private GameObject filterPlus;
    [SerializeField] private GameObject shadowImage;
    
    public new class Params : Popup.Params
    {
        public Int32 idCode;
        public Int32 desLocale;
        public int idIndex;
        public bool isLocked;
        public bool isEquipped;
        public WWWFile.DownloadPath path;
    }

    public enum EVENT
    {
        ClickFilter,
    }
    
    public override void OnOpen()
    {
        Id.instance = this;

        this.scroller.Delegate = this;
        
        base.OnOpen();
        this.Refresh();
    }
    // 이미지 활성화 여부용
    public override void Refresh()
    {
        // 그림자 체크용
        this.screenCount = this.screenCount < IdCardAssist.maxCount + 1 ? IdCardAssist.maxCount : this.scroller.EndDataIndex * Id.numberOfCellsPerRow;
        
        this.dataList=IdCardAssist.instance.dataSetCallback?.Invoke();

        var checkFilter = IdCardAssist.sortCount == IdCardAssist.standardData;
        this.filterPlus.SetActive(checkFilter);         
        this.filterCheck.SetActive(!checkFilter);
        
        var checkShadow = IdCardAssist.instance.shareDataList.Count > this.screenCount;                        
        this.shadowImage.SetActive(checkShadow);                                     

        this.scroller.ReloadData();
    }
    public int GetNumberOfCells(EnhancedScroller scrollerParam) => Mathf.CeilToInt(this.dataList.Count / (float)Id.numberOfCellsPerRow);

    public float GetCellViewSize(EnhancedScroller scrollerParam, int dataIndex)
    {
        const float idCardCellHeight = 120.0f;

        return idCardCellHeight;
    }
    public EnhancedScrollerCellView GetCellView(EnhancedScroller scrollerParam, int dataIndex, int cellIndex)
    {
        var cellView = scrollerParam.GetCellView(cellViewPrefab) as IdCardCellView;

        var di = dataIndex * Id.numberOfCellsPerRow;

        cellView!.name = "Cell " + (di).ToString() + " to " + ((di) + Id.numberOfCellsPerRow - 1).ToString();

        cellView.SetData(this.dataList, di);
       
        return cellView;
    }
    public void OpenFilter(GameObject go) => this.DoEvent(EVENT.ClickFilter, go);
}