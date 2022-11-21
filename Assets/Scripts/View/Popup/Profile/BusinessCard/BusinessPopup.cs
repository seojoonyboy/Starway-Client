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
    [SerializeField] private int businessNumberOfCellsPerRow = 3;

    private List<Params> _data;
    private List<Params> getData;
    private List<Params> notGetData;
    public List<Params> data => this._data;
    public List<Params> _getData => this.getData;

    Dictionary<FilterType, List<int>> BusinessList = new Dictionary<FilterType, List<int>>();
    public List<IDCardInfoSon> idCardPools = new List<IDCardInfoSon>();

    [SerializeField] private GameObject filterCheck;

    // 기본 Cell의 높이 값.
    [SerializeField] private float buscellheight=162.9f;
    [SerializeField] private GameObject bg;
    [SerializeField] private GameObject filterPlus;
    [SerializeField] private GameObject shadowImage;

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
    public static int sortCount=-1;
    [SerializeField] private int screenMaxCount = 0;

    public override void OnOpen()
    {
        instance = this;

        this.scroller.Delegate = this;
        
        base.OnOpen();
        SetData();
        MoveEffect.ScreenChangeEffect(MoveEffect.SCENETYPE.POPUPFADE, 1.0f,bg);

        if (screenMaxCount < 25)
        {
            screenMaxCount = 24;
        }
        else
        {
            screenMaxCount = scroller.EndDataIndex * 3;
        }
       
    }


    public void SetData()
    {
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        
        IDCardInfoStorage idCardStorage = GameStorage.Instance.GetStorage<IDCardInfoStorage>();

        idCardPools = idCardStorage.GetIDCardist();

        InitList();
        // 데이터 셋팅
        foreach(var idCardList in idCardPools)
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
            if (!playerStorage.CheckMyIdCard(otherPlayerItem.idCode))
            {
                otherPlayerItem.isLocked = true;
            }
            else
            {
                otherPlayerItem.isLocked = false;
            }

            FilterCheck(otherPlayerItem);
        }

        this.scroller.ReloadData();

    }
    public void FilterCheck(Params p)
    {
        switch (sortCount)
        {
            case (int)SortType.Get:
                filterPlus.SetActive(false);
                filterCheck.SetActive(true);
                if (!p.isLocked)
                {
                    if (p.idCode == GameStorage.PlayerStorage.PlayerDto.idCard)
                    {
                        p.isEquipped = true;
                    }
                    getData.Add(p);
                }
                if (getData.Count > screenMaxCount)
                {
                    shadowImage.SetActive(true);
                }
                else
                {
                    shadowImage.SetActive(false);
                }
                break;
            case (int)SortType.NotGet:
                filterPlus.SetActive(false);
                filterCheck.SetActive(true);
                if (p.isLocked)
                {
                    notGetData.Add(p);
                }
                if (notGetData.Count > screenMaxCount)
                {
                    shadowImage.SetActive(true);
                }
                else
                {
                    shadowImage.SetActive(false);
                }
                break;
            default:
                filterPlus.SetActive(true);
                filterCheck.SetActive(false);
                if (p.idCode == GameStorage.PlayerStorage.PlayerDto.idCard)
                {
                    p.isEquipped = true;
                }
                data.Add(p);
                if (_data.Count > screenMaxCount)
                {
                    shadowImage.SetActive(true);
                }
                else
                {
                    shadowImage.SetActive(false);
                }
                break;
        }
    }

    public int GetNumberOfCells(EnhancedScroller scroller)
    {
        switch (sortCount)
        {
            case (int)SortType.Get:
                return Mathf.CeilToInt((float)getData.Count / (float)businessNumberOfCellsPerRow);
                break;
            case (int)SortType.NotGet:
                return Mathf.CeilToInt((float)notGetData.Count / (float)businessNumberOfCellsPerRow);
                break;
            default:
                return Mathf.CeilToInt((float)_data.Count / (float)businessNumberOfCellsPerRow);
                break;
        }
    }

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        return buscellheight;
    }
    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        BusinessCellView cellView = scroller.GetCellView(cellViewPrefab) as BusinessCellView;

        // data index of the first sub cell
        var di = dataIndex * this.businessNumberOfCellsPerRow;

        cellView.name = "Cell " + (di).ToString() + " to " + ((di) + this.businessNumberOfCellsPerRow - 1).ToString();
        switch (sortCount)
        {
            case (int)SortType.Get:
                cellView.SetData(getData, di);
                break;
            case (int)SortType.NotGet:
                cellView.SetData(notGetData, di);
                break;
            default:
                cellView.SetData(data, di);
                break;
        }

        // return the cell to the scroller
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
                    // 아무것도 선택 안됬을때
                    if (des.Count == 0)
                    {
                        sortCount = -1;
                        SetData();
                    }
                    else
                    {
                        switch (des[0])
                        {
                            case (int)SortType.Get:
                                sortCount = des[0];
                                SetData();
                                break;

                            case (int)SortType.NotGet:
                                sortCount = des[0];
                                SetData();
                                break;

                        }
                        
                    }
                }
            }
        });

    }
    public void InitList()
    {
        _data = new List<Params>();
        notGetData = new List<Params>();
        getData = new List<Params>();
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

