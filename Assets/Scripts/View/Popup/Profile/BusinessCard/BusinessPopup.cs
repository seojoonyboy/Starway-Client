using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.type;
using EnhancedUI.EnhancedScroller;
using Snowballs.Sheets.Data;
using System;
using System.Collections.Generic;
using UnityEngine;

public class BusinessPopup :Popup,IEnhancedScrollerDelegate
{
    public static BusinessPopup instance;
    [SerializeField] private EnhancedScroller scroller;
    public EnhancedScroller _scroller => this.scroller;
    
    // 스크롤에서 생성되어지는 프리팹
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;

    // 한줄에 아이템 개수.
    private const int businessNumberOfCellsPerRow = 3;
    [SerializeField] private int maxCount = 24;

    private List<Params> _data;

    public List<Params> data => this._data;
    
    private Dictionary<FilterType, List<int>> BusinessList = new Dictionary<FilterType, List<int>>();
    public List<IDCardInfoSon> idCardPools = new List<IDCardInfoSon>();

    [SerializeField] private GameObject filterCheck;

    // 기본 Cell의 높이 값.
    [SerializeField] private float buscellheight=162.9f;
    [SerializeField] private GameObject filterPlus;
    [SerializeField] private GameObject shadowImage;
    [SerializeField] private int screenCount;
    public static int sortCount=2;
    
    private enum SortType
    {
        Get=0,
        NotGet,
        None,
    }
    public override void OnOpen()
    {
        instance = this;

        this.scroller.Delegate = this;

        this.screenCount = this.screenCount < this.maxCount + 1 ? this.maxCount : scroller.EndDataIndex * businessNumberOfCellsPerRow;
 
        base.OnOpen();
        this.SetData();
    }
    private void SetData()
    {
        var playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        var idCardStorage = GameStorage.Instance.GetStorage<IDCardInfoStorage>();

        this.idCardPools = idCardStorage.GetIDCardist();

        this._data = new List<Params>();
        this._data.Clear();
        // 데이터 셋팅
        foreach (var idCardList in idCardPools)
        {
            var otherPlayerItem = new Params();
            otherPlayerItem.idCode = idCardList.Code;
            otherPlayerItem.idIndex = idCardList.OderIndex;
            otherPlayerItem.imagePath = idCardStorage.GetIDCardImagePath(idCardList.Code);
            otherPlayerItem.desLocale = idCardList.DesLocale;

            WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, String.Empty, otherPlayerItem.imagePath);
            otherPlayerItem.path = downloadPath;

            TextureController.GetTexture(otherPlayerItem.path, false, (_, texture) =>
            {
                otherPlayerItem.tex = texture;
            });

            otherPlayerItem.isLocked= !playerStorage.CheckMyIdCard(otherPlayerItem.idCode);

            this.FilterCheck(otherPlayerItem);
        }

        this.scroller.ReloadData();

    }
    private void FilterCheck(Params p)
    {
        this.filterPlus.SetActive(sortCount==2);
        this.filterCheck.SetActive(sortCount != 2);
        var checkShadow = this.data.Count > this.screenCount;
        switch (sortCount)
        {
            case (int)SortType.Get when !p.isLocked:
                p.isEquipped = p.idCode.Equals(GameStorage.PlayerStorage.PlayerDto.idCard);
                this.data.Add(p);
                this.shadowImage.SetActive(checkShadow);
                break;
            case (int)SortType.NotGet when p.isLocked:
                this.data.Add(p);
                this.shadowImage.SetActive(checkShadow);
                break;
            case (int)SortType.None:
                p.isEquipped = p.idCode.Equals(GameStorage.PlayerStorage.PlayerDto.idCard);
                this.data.Add(p);
                this.shadowImage.SetActive(checkShadow);
                break;
        }
    }
   
    public int GetNumberOfCells(EnhancedScroller scroller) => Mathf.CeilToInt(_data.Count / (float)businessNumberOfCellsPerRow);
    
    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex) => this.buscellheight;
    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        var cellView = scroller.GetCellView(cellViewPrefab) as BusinessCellView;

        var di = dataIndex * businessNumberOfCellsPerRow;

        cellView!.name = "Cell " + (di).ToString() + " to " + ((di) + businessNumberOfCellsPerRow - 1).ToString();

        cellView.SetData(data, di);
       
        return cellView;
    }
    public void OpenBusinessFilter()
    {
        var param = ViewController.GetBusinessFilterParam(this.BusinessList);

        Popup.Load("MyCardFilterPopup", param, (popup, result) =>
        {
            if (result.isOnOk)
            {
                var filterPopup = (MyCardFilterPopup)popup;

                var info = filterPopup.GetParam();

                if (info.selectedList.TryGetValue(FilterType.Grade, out List<int> des))
                {
                    sortCount = des.Count.Equals(0) ? 2 : des[0];
                    this.SetData();
                }
            }
        });

    }
    public new class Params : Popup.Params
    {
        public Int32 idCode;
        public Int32 desLocale;
        public int idIndex;
        public Texture2D tex;
        public string imagePath;
        public bool isLocked;
        public bool isEquipped;
        public WWWFile.DownloadPath path;
    }
}

