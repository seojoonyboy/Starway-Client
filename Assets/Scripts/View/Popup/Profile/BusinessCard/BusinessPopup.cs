using Assets.Scripts.Particle;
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
using System.Web.Mvc;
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

    private int maxCount;
    public int _maxCount => this.maxCount;

    BusinessCellView.OnEventListener onEventListener;

    public enum SortType
    {
        Get=0,
        NotGet,
        None,
    }
    public static int sortCount=-1;

    public static Int32 afterEquip = -1;

    public override void OnOpen()
    {
        instance = this;

        this.scroller.Delegate = this;

        base.OnOpen();
        TextSetting();
        SetData();
        MoveEffect.ScreenChangeEffect(MoveEffect.SCENETYPE.POPUPFADE, 1.0f,bg);
    }


    public void SetData()
    {
        //PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        
        IDCardInfoStorage idCardStorage = GameStorage.Instance.GetStorage<IDCardInfoStorage>();

        var idCardPools = idCardStorage.GetIDCardist();

        //int[] profilePlayerDtoCodes = playerStorage.Profiles;
        //List<ProfileResource> myProfileResources = new List<ProfileResource>();
        //foreach (int playerDtoCode in profilePlayerDtoCodes)
        //{
        //    var profileResourceData = profileStorage.GetProfileResourceData(playerDtoCode);
        //    if (profileResourceData != null) myProfileResources.Add(profileResourceData);
        //}
        InitList();
        //for (int i = 0; i < idCardPools.Count; i++)
        //{
        //    Params otherPlayerItem = new Params();
        //    otherPlayerItem.profileCode = idCardPools[i].Code;
        //    otherPlayerItem.profileIndex = idCardPools[i].OderIndex;

        //    otherPlayerItem.imagePath = idCardStorage.GetIDCardImagePath(idCardPools[i].Code);

        //    WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
        //        WWWFile.TYPE.Bytes, String.Empty, otherPlayerItem.imagePath);
        //    otherPlayerItem.path = downloadPath;

        //    TextureController.GetTexture(otherPlayerItem.path, false, (boolRes, texture) =>
        //    {
        //        otherPlayerItem.tex = texture;
        //    });
        //    _data.Add(otherPlayerItem);
        //}
        //for (int i = 0; i < idCardPools.Count; i++)
        //{
        //    Params otherPlayerItem = new Params();
        //    otherPlayerItem.profileCode = idCardPools[i].Code;
        //    otherPlayerItem.profileIndex = idCardPools[i].OderIndex;

        //    otherPlayerItem.imagePath = idCardStorage.GetIDCardImagePath(idCardPools[i].Code);

        //    WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
        //        WWWFile.TYPE.Bytes, String.Empty, otherPlayerItem.imagePath);
        //    otherPlayerItem.path = downloadPath;

        //    TextureController.GetTexture(otherPlayerItem.path, false, (boolRes, texture) =>
        //    {
        //        otherPlayerItem.tex = texture;
        //    });
        //    _data.Add(otherPlayerItem);
        //}
        //for (int i = 0; i < idCardPools.Count; i++)
        //{
        //    Params otherPlayerItem = new Params();
        //    otherPlayerItem.profileCode = idCardPools[i].Code;
        //    otherPlayerItem.profileIndex = idCardPools[i].OderIndex;

        //    otherPlayerItem.imagePath = idCardStorage.GetIDCardImagePath(idCardPools[i].Code);

        //    WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
        //        WWWFile.TYPE.Bytes, String.Empty, otherPlayerItem.imagePath);
        //    otherPlayerItem.path = downloadPath;

        //    TextureController.GetTexture(otherPlayerItem.path, false, (boolRes, texture) =>
        //    {
        //        otherPlayerItem.tex = texture;
        //    });
        //    _data.Add(otherPlayerItem);
        //}
        //for (int i = 0; i < idCardPools.Count; i++)
        //{
        //    Params otherPlayerItem = new Params();
        //    otherPlayerItem.profileCode = idCardPools[i].Code;
        //    otherPlayerItem.profileIndex = idCardPools[i].OderIndex;

        //    otherPlayerItem.imagePath = idCardStorage.GetIDCardImagePath(idCardPools[i].Code);

        //    WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
        //        WWWFile.TYPE.Bytes, String.Empty, otherPlayerItem.imagePath);
        //    otherPlayerItem.path = downloadPath;

        //    TextureController.GetTexture(otherPlayerItem.path, false, (boolRes, texture) =>
        //    {
        //        otherPlayerItem.tex = texture;
        //    });
        //    _data.Add(otherPlayerItem);
        //}
        //for (int i = 0; i < idCardPools.Count; i++)
        //{
        //    Params otherPlayerItem = new Params();
        //    otherPlayerItem.profileCode = idCardPools[i].Code;
        //    otherPlayerItem.profileIndex = idCardPools[i].OderIndex;

        //    otherPlayerItem.imagePath = idCardStorage.GetIDCardImagePath(idCardPools[i].Code);

        //    WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
        //        WWWFile.TYPE.Bytes, String.Empty, otherPlayerItem.imagePath);
        //    otherPlayerItem.path = downloadPath;

        //    TextureController.GetTexture(otherPlayerItem.path, false, (boolRes, texture) =>
        //    {
        //        otherPlayerItem.tex = texture;
        //    });
        //    _data.Add(otherPlayerItem);
        //}
        //for (int i = 0; i < idCardPools.Count; i++)
        //{
        //    Params otherPlayerItem = new Params();
        //    otherPlayerItem.profileCode = idCardPools[i].Code;
        //    otherPlayerItem.profileIndex = idCardPools[i].OderIndex;

        //    otherPlayerItem.imagePath = idCardStorage.GetIDCardImagePath(idCardPools[i].Code);

        //    WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
        //        WWWFile.TYPE.Bytes, String.Empty, otherPlayerItem.imagePath);
        //    otherPlayerItem.path = downloadPath;

        //    TextureController.GetTexture(otherPlayerItem.path, false, (boolRes, texture) =>
        //    {
        //        otherPlayerItem.tex = texture;
        //    });
        //    _data.Add(otherPlayerItem);
        //}
        for (int i = 0; i < idCardPools.Count; i++)
        {
            Params otherPlayerItem = new Params();
            otherPlayerItem.profileCode = idCardPools[i].Code;
            otherPlayerItem.profileIndex = idCardPools[i].OderIndex;

            otherPlayerItem.imagePath = idCardStorage.GetIDCardImagePath(idCardPools[i].Code);

            WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, String.Empty, otherPlayerItem.imagePath);
            otherPlayerItem.path = downloadPath;

            TextureController.GetTexture(otherPlayerItem.path, false, (boolRes, texture) =>
            {
                otherPlayerItem.tex = texture;
            });

            // 임시 테스트
            if (otherPlayerItem.profileIndex == 1)
            {
                otherPlayerItem.isEquipped = false;
                otherPlayerItem.isLocked = true;
            }
            else
            {
                otherPlayerItem.isLocked = false;
                otherPlayerItem.isEquipped = false;
            }
            _data.Add(otherPlayerItem);



            switch (sortCount)
            {
                case (int)SortType.Get:
                    filterPlus.SetActive(false);
                    filterCheck.SetActive(true);
                    if (_data[i].isLocked == false)
                    {
                        if (otherPlayerItem.profileCode == GameStorage.PlayerStorage.idCard.Code)
                        {
                            otherPlayerItem.isEquipped = true;
                        }
                        getData.Add(_data[i]);
                    }
                    if(getData.Count>24)
                    {
                        shadowImage.SetActive(true);
                    }
                    else
                    {
                        shadowImage.SetActive(false);
                    }
                    break;
                case (int)SortType.NotGet:
                    if (_data[i].isLocked == true)
                    {
                        notGetData.Add(_data[i]);
                    }
                    filterPlus.SetActive(false);
                    filterCheck.SetActive(true);
                    if (notGetData.Count > 24)
                    {
                        shadowImage.SetActive(true);
                    }
                    else
                    {
                        shadowImage.SetActive(false);
                    }
                    break;
                default:
                    if (otherPlayerItem.profileCode == GameStorage.PlayerStorage.idCard.Code)
                    {
                        otherPlayerItem.isEquipped = true;
                    }
                    filterPlus.SetActive(true);
                    filterCheck.SetActive(false);
                    if (_data.Count > 24)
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
        
       
        this.maxCount = idCardPools.Count;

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
                    if (p.profileCode == GameStorage.PlayerStorage.idCard.Code)
                    {
                        p.isEquipped = true;
                    }
                    getData.Add(p);
                }
                break;
            case (int)SortType.NotGet:
                filterPlus.SetActive(false);
                filterCheck.SetActive(true);
                if (p.isLocked)
                {
                    notGetData.Add(p);
                }
                break;
            default:
                filterPlus.SetActive(true);
                filterCheck.SetActive(false);
                data.Add(p);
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
                // pass in a reference to our data set with the offset for this cell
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
    public void TextSetting()
    {
        // 헤더 버튼 39->수정
        string headText = String.Empty;

        switch (LocaleController.GetPlayerLocale())
        {
            case "ko":
                headText = SBDataSheet.Instance.SystemLocale[39].KoKR;
                break;
            case "en":
                headText = SBDataSheet.Instance.SystemLocale[39].EnUS;
                break;
            case "jp":
                headText = SBDataSheet.Instance.SystemLocale[39].JaJP;
                break;
        }
        headerText.text = headText;

        // 확인 버튼 //추후 나오면 수정
        string confirmText = String.Empty;

        switch (LocaleController.GetPlayerLocale())
        {
            case "ko":
                confirmText = SBDataSheet.Instance.SystemLocale[10302].KoKR;
                break;
            case "en":
                confirmText = SBDataSheet.Instance.SystemLocale[10302].EnUS;
                break;
            case "jp":
                confirmText = SBDataSheet.Instance.SystemLocale[10302].JaJP;
                break;
        }
        yesBtnText.text = confirmText;

        // 필터 버튼 // 10302->수정 
        string filterText = String.Empty;

        switch (LocaleController.GetPlayerLocale())
        {
            case "ko":
                filterText = SBDataSheet.Instance.SystemLocale[10302].KoKR;
                break;
            case "en":
                filterText = SBDataSheet.Instance.SystemLocale[10302].EnUS;
                break;
            case "jp":
                filterText = SBDataSheet.Instance.SystemLocale[10302].JaJP;
                break;
        }
        sideContext.text = filterText;
    }
    public void InitList()
    {
        _data = new List<Params>();
        notGetData = new List<Params>();
        getData = new List<Params>();
    }

    public new class Params : Popup.Params
    {
        public Int32 profileCode;
        public int profileIndex;
        public Texture2D tex;
        public string imagePath;
        public bool isLocked;
        public bool isEquipped;
        public WWWFile.DownloadPath path;
    }
}

