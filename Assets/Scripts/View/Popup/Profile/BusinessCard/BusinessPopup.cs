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
using System.Windows.Forms.VisualStyles;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class BusinessPopup :Popup,IEnhancedScrollerDelegate
{
    public static BusinessPopup instance = null;
    [SerializeField] private EnhancedScroller scroller;
    public EnhancedScroller _scroller => this.scroller;

    // 스크롤에서 생성되어지는 프리팹
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;

    // 한줄에 아이템 개수.
    [SerializeField] private int numberOfCellsPerRow = 3;

    private List<Params> _data;
    public List<Params> data => this._data;

    Dictionary<FilterType, List<int>> BusinessList = new Dictionary<FilterType, List<int>>();

    [SerializeField] private GameObject filterCheck;

    public int NumberOfCellsPerRow
    {
        get
        {
            return this.numberOfCellsPerRow;
        }
    }

    // 기본 Cell의 높이 값.
    [SerializeField] private float cellHeight;

    public float CellHeight
    {
        get
        {
            return this.cellHeight;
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


    public override void OnOpen()
    {
        instance = this;

        this.scroller.Delegate = this;

        base.OnOpen();

        SetData();
    }


    public void SetData()
    {
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        ProfileStorage profileStorage = GameStorage.Instance.GetStorage<ProfileStorage>();

        var profilePools = profileStorage.GetProfileList();

        int[] profilePlayerDtoCodes = playerStorage.Profiles;
        List<ProfileResource> myProfileResources = new List<ProfileResource>();
        foreach (int playerDtoCode in profilePlayerDtoCodes)
        {
            var profileResourceData = profileStorage.GetProfileResourceData(playerDtoCode);
            if (profileResourceData != null) myProfileResources.Add(profileResourceData);
        }
        _data = new List<Params>();
        

        for (int i = 0; i < profilePools.Count; i++)
        {
            Params otherPlayerItem = new Params();
            otherPlayerItem.profileCode = profilePools[i].Code;
            otherPlayerItem.profileIndex = profilePools[i].OderIndex;
            otherPlayerItem.desLocale = profilePools[i].DesLocale;
            if (i == 4 || i == 6 )
            {
                otherPlayerItem.isEquipped = false;
                otherPlayerItem.isLocked = true;
            }
            else
            {
                otherPlayerItem.isLocked = false;
                otherPlayerItem.isEquipped = false;
            }
            otherPlayerItem.imagePath= profileStorage.GetProfileImagePath(profilePools[i].Code);
            
            WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, String.Empty, otherPlayerItem.imagePath);
            otherPlayerItem.path = downloadPath;

            switch(sortCount)
            {
                case (int)SortType.Get:
                    if (otherPlayerItem.isLocked == false)
                    {
                        _data.Add(otherPlayerItem);
                    }
                    filterCheck.SetActive(true);
                    break;
                case (int)SortType.NotGet:
                    if (otherPlayerItem.isLocked == true)
                    {
                        _data.Add(otherPlayerItem);
                    }
                    filterCheck.SetActive(true);
                    break;
                default:
                    _data.Add(otherPlayerItem);
                    filterCheck.SetActive(false);
                    break;
            }
            
        }

        this.maxCount = profilePools.Count;

        this.scroller.ReloadData();

    }

    public int GetNumberOfCells(EnhancedScroller scroller)
    {
        return Mathf.CeilToInt((float)_data.Count / (float)numberOfCellsPerRow) ;
    }

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        return 100f;
    }
    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        BusinessCellView cellView = scroller.GetCellView(cellViewPrefab) as BusinessCellView;

        // data index of the first sub cell
        var di = dataIndex * this.numberOfCellsPerRow;

        cellView.name = "Cell " + (di).ToString() + " to " + ((di) + this.numberOfCellsPerRow - 1).ToString();

        // pass in a reference to our data set with the offset for this cell
        cellView.SetData(_data, di);
        
        // return the cell to the scroller
        return cellView;
    }
    public void OpenBusinessFilter()
    {
        MyCardFilterPopup.Params param = new MyCardFilterPopup.Params();

        param = ViewController.GetBusinessFilterParam(this.BusinessList);

        var popup = Popup.Load("Profile/BusinessCard/BusinessFilterPopup", param, (popup, result) =>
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

    public new class Params : Popup.Params
    {
        public Int32 profileCode;
        public Int32 desLocale;
        public int profileIndex;
        public Texture2D tex;
        public string imagePath;
        public bool isLocked;
        public bool isEquipped;
        public WWWFile.DownloadPath path;
    }
}

