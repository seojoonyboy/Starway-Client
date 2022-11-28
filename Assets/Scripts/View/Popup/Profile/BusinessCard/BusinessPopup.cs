using Assets.Scripts.Particle;
using BestHTTP.SecureProtocol.Org.BouncyCastle.Asn1.Esf;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.type;
using EnhancedUI.EnhancedScroller;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

public class BusinessPopup :Popup,IEnhancedScrollerDelegate
{
    public static BusinessPopup instance = null;
    [SerializeField] private EnhancedScroller scroller;
    public EnhancedScroller _scroller => this.scroller;
    

    // 스크롤에서 생성되어지는 프리팹
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;

    // 한줄에 아이템 개수.
    [SerializeField] private const int businessNumberOfCellsPerRow = 3;
    [SerializeField] private int maxCount = 24;

    private List<Params> _data;

    public List<Params> data => this._data;


    Dictionary<FilterType, List<int>> BusinessList = new Dictionary<FilterType, List<int>>();
    public List<IDCardInfoSon> idCardPools = new List<IDCardInfoSon>();

    [SerializeField] private GameObject filterCheck;

    // 기본 Cell의 높이 값.
    [SerializeField] private float buscellheight=162.9f;
    [SerializeField] private GameObject filterPlus;
    [SerializeField] private GameObject shadowImage;
    [SerializeField] private int screenCount = 0;
    public static int sortCount=2;

    public float Buscellheight
    {
        get
        {
            return this.buscellheight;
        }
    }

    public enum SortType
    {
        Get=0,
        NotGet,
        None,
    }

    public override void OnOpen()
    {
        instance = this;

        this.scroller.Delegate = this;

        screenCount = screenCount < maxCount + 1 ? maxCount : scroller.EndDataIndex * businessNumberOfCellsPerRow;
 
        base.OnOpen();
        SetData();
    }


    public void SetData()
    {
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        
        IDCardInfoStorage idCardStorage = GameStorage.Instance.GetStorage<IDCardInfoStorage>();

        idCardPools = idCardStorage.GetIDCardist();

        InitList();
        _data.Clear();
        // 데이터 셋팅
        foreach (var idCardList in idCardPools)
        {
            Params otherPlayerItem = new Params();
            otherPlayerItem.idCode = idCardList.Code;
            otherPlayerItem.idIndex = idCardList.OderIndex;
            otherPlayerItem.imagePath = idCardStorage.GetIDCardImagePath(idCardList.Code);
            otherPlayerItem.desLocale = idCardList.DesLocale;

            WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, String.Empty, otherPlayerItem.imagePath);
            otherPlayerItem.path = downloadPath;

            TextureController.GetTexture(otherPlayerItem.path, false, (boolRes, texture) =>
            {
                otherPlayerItem.tex = texture;
            });

            otherPlayerItem.isLocked= !playerStorage.CheckMyIdCard(otherPlayerItem.idCode);

            FilterCheck(otherPlayerItem);
        }

        this.scroller.ReloadData();

    }
    public void FilterCheck(Params p)
    {
        filterPlus.SetActive(sortCount==2);
        filterCheck.SetActive(sortCount != 2);
        switch (sortCount)
        {
            case (int)SortType.Get when !p.isLocked:
                p.isEquipped = p.idCode.Equals(GameStorage.PlayerStorage.PlayerDto.idCard);
                data.Add(p);
                shadowImage.SetActive(data.Count > screenCount);
                break;
            case (int)SortType.NotGet when p.isLocked:
                data.Add(p);
                shadowImage.SetActive(data.Count > screenCount);
                break;
            case (int)SortType.None:
                p.isEquipped = p.idCode.Equals(GameStorage.PlayerStorage.PlayerDto.idCard);
                data.Add(p);
                shadowImage.SetActive(_data.Count > screenCount);
                break;
            default:
                break;
        }
    }
   
    public int GetNumberOfCells(EnhancedScroller scroller) => Mathf.CeilToInt((float)_data.Count / (float)businessNumberOfCellsPerRow);
    
    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex) => buscellheight;
    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        BusinessCellView cellView = scroller.GetCellView(cellViewPrefab) as BusinessCellView;

        var di = dataIndex * businessNumberOfCellsPerRow;

        cellView.name = "Cell " + (di).ToString() + " to " + ((di) + businessNumberOfCellsPerRow - 1).ToString();

        cellView.SetData(data, di);
       
        return cellView;
    }
    public void OpenBusinessFilter()
    {
        MyCardFilterPopup.Params param = new MyCardFilterPopup.Params();

        param = ViewController.GetBusinessFilterParam(this.BusinessList);

        var popup = Popup.Load("MyCardFilterPopup", param, (popup, result) =>
        {
            if (result.isOnOk)
            {
                var filterPopup = (MyCardFilterPopup)popup;

                var param = filterPopup.GetParam();

                if (param.selectedList.TryGetValue(FilterType.Grade, out List<int> des))
                {
                    sortCount = des.Count.Equals(0) ? 2 : des[0];
                    SetData();
                }
            }
        });

    }
    public void InitList()
    {
        _data = new List<Params>();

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

