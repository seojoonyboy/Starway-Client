using Assets.Scripts.Particle;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Ext.Event;
using com.snowballs.SWHJ.type;
using EnhancedUI.EnhancedScroller;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Razor.Parser.SyntaxTree;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.TextCore.Text;
using static Assets.Scripts.Particle.MoveEffect;

public class ProfilePopup : Popup, IEnhancedScrollerDelegate
{
    private const string myCardFilterPopupPath = "MyCardFilterPopup";
    private const string profileManagePath = "Profile/ProfileSetting/ProfileManagePopup";

    public static ProfilePopup instance = null;
    [SerializeField] private EnhancedScroller scroller;
    public EnhancedScroller _scroller => this.scroller;

    // 스크롤에서 생성되어지는 프리팹
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
    [SerializeField] private ProfileManagePopup profileManagePopup;
    public ProfileManagePopup _profileManagePopup => this.profileManagePopup;

    [SerializeField] private ProfileRowCellView profileRowCellView;
    public ProfileRowCellView _profileRowCellView => this.profileRowCellView;
    // 한줄에 아이템 개수.
    [SerializeField] private int numberOfCellsPerRow = 4;
    public int NumberOfCellsPerRow
    {
        get
        {
            return this.numberOfCellsPerRow;
        }
    }
    // 기본 Cell의 높이 값.
    [SerializeField] private float cellHeight = 172.0f;
    [SerializeField] private int screenMaxCount = 0;
    // 정렬 여부 저장
    public static int profileSortCount = 2;

    Dictionary<FilterType, List<int>> profileList = new Dictionary<FilterType, List<int>>();

    [SerializeField] private GameObject filterCheck;
    [SerializeField] private GameObject filterPlus;
    [SerializeField] private GameObject shadowImage;

    // 정렬된 데이터들을 저장하는 리스트
    private List<Params> _data;
    public List<Params> data => this._data;

    public List<ProfileSon> profilePools = new List<ProfileSon>();

    private List<int> selectMember = new List<int>();

    Action setDataCallback { set; get; }
    Action<List<Params>, Params> dataAddCallback { set; get; }

    Params otherPlayerItem;
    ProfileManagePopup.Params manageParams;

    public enum ProfileSortType
    {
        ProfileGet = 0,
        ProfileNotGet,
        ProfileNone,
    }
    public enum EVENT
    {
        Click,
        Equip,
    }
    public new class Params : Popup.Params
    {
        public Int32 profileCode;
        public Int32 desLocale;
        public int profileIndex;
        public bool isLocked;
        public bool isEquipped;
        public bool isExist;
        public WWWFile.DownloadPath path;
        public int artistCode;
    }
    public override void OnOpen()
    {
        var param = paramBuffer;
        instance = this;

        this.scroller.Delegate = this;

        base.OnOpen();
        
        SetData();

        screenMaxCount = scroller.EndDataIndex * 4;
    }
    
    public void SetData()
    {
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        ProfileSonStorage profileStorage = GameStorage.Instance.GetStorage<ProfileSonStorage>();

        profilePools = profileStorage.GetProfileList();
        _data = new List<Params>();
        _data.Clear();

        foreach (var allList in profilePools)
        {
            otherPlayerItem = new Params();
            otherPlayerItem.profileCode = allList.Code;
            otherPlayerItem.profileIndex = allList.OderIndex;
            otherPlayerItem.desLocale = allList.DesLocale;
            otherPlayerItem.artistCode = allList.ArtistCode;
            otherPlayerItem.isExist = allList.GetArtistInfoSonArtistInfoUse();
            otherPlayerItem.path = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, String.Empty, profileStorage.GetProfileImagePath(allList.Code));

            otherPlayerItem.isLocked = !playerStorage.CheckMyProfile(otherPlayerItem.profileCode);

            if (otherPlayerItem.isExist)
            {
                CheckFilterIcon(profileSortCount == 2 && selectMember.Count.Equals(0), !(profileSortCount == 2 && selectMember.Count.Equals(0)));
                FilterCheck(otherPlayerItem, dataAddCallback);
            }
        }
        this.scroller.ReloadData();
    }

    public void CheckFilterIcon(bool checkPlus, bool checkIcon)
    {
         filterPlus.SetActive(checkPlus);
         filterCheck.SetActive(checkIcon);
    }
    public void FilterCheck(Params p, Action<List<Params>, Params> callback = null) 
    {
        switch (profileSortCount)
        {
            case (int)ProfileSortType.ProfileGet when !p.isLocked:
                DataAdd(data, p);
                break;
            case (int)ProfileSortType.ProfileNotGet when p.isLocked:
                DataAdd(data, p);
                break;
            case (int)ProfileSortType.ProfileNone:
                DataAdd(data, p);
                break;
            default:
                break;
        }
    }
    public void DataAdd(List<Params> Data, Params p)
    {
        p.isEquipped = p.profileCode.Equals(GameStorage.PlayerStorage.PlayerDto.profile);
        if (selectMember.Count.Equals(0))
        {
            Data.Add(p);
        }
        else
        {
            for (var j = 0; j < selectMember.Count; j++)
            {
                if (p.artistCode.Equals(selectMember[j] + 1))
                    Data.Add(p);
            }
        }
        shadowImage.SetActive(Data.Count > screenMaxCount);
    }
    
    
    public void OpenProfileFilter() 
    {
        MyCardFilterPopup.Params param = new MyCardFilterPopup.Params();

        param = ViewController.GetMyProfileFilterParam(this.profileList);
      
        var popup = Popup.Load(myCardFilterPopupPath, param, (popup, result) =>
        { 
            if (result.isOnOk)
            {
                var filterPopup = (MyCardFilterPopup)popup;

                var param = filterPopup.GetParam();

                this.profileList = param.selectedList;
  
                if (param.selectedList.TryGetValue(FilterType.Grade, out List<int> des))
                {
                    profileSortCount = des.Count.Equals(0) ? 2 : des[0];
                    CheckFilterIcon(des.Count.Equals(0), !des.Count.Equals(0));
                    ProfileSortSetting(param, setDataCallback);   
                }
                selectMember.Clear();
            }
        });

    }
    public void ProfileSortSetting(MyCardFilterPopup.Params param, Action callback = null)
    {
        if (param.selectedList.TryGetValue(FilterType.Member, out List<int> selMember) && !selMember.Count.Equals(0))
        {
            foreach (var member in selMember)
            {
                selectMember.Add(member);
            }
        }
        SetData();
    }
    public int GetNumberOfCells(EnhancedScroller scroller) => Mathf.CeilToInt((float)_data.Count / (float)NumberOfCellsPerRow);
    
    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex) => cellHeight;

    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        ProfileCellView cellView = scroller.GetCellView(cellViewPrefab) as ProfileCellView;

        var di = dataIndex * this.numberOfCellsPerRow;

        cellView.name = "Cell " + (di).ToString() + " to " + ((di) + this.numberOfCellsPerRow - 1).ToString();

        cellView.SetData(_data, di);

        return cellView;
    }

    public void EquipProfile(ProfileManagePopup.Params param)
    {
        foreach (var dataInfo in this.data)
        {
            dataInfo.isEquipped = false;
        }

        var targetIndex = this.profilePools.FindIndex(a => a.Code.Equals(param.profileCode));
        GameStorage.PlayerStorage.PlayerDto.profile = this.profilePools[targetIndex].Code;
        param.isEquipped = true;

        var dataIndex = this.data.FindIndex(a => a.profileCode.Equals(param.profileCode));
        this.data[dataIndex].isEquipped = true;

        this._scroller.ReloadData();
    }

    public void ClickProfile(ProfileRowCellView.Params _data)
    {
        manageParams = new ProfileManagePopup.Params();
        manageParams = (ProfileManagePopup.Params)ViewController.LoadParam(myinfoType.Profile, manageParams, _data);
        
        Popup.Load(profileManagePath, manageParams, (popup, result) => 
        {
        });
    }
    

    public override void OnTriggerX()
    {
        base.OnTriggerX();
        
        GoodsView.Instance.Hide();
    }

    public override void OnTriggerOk()
    {
        base.OnTriggerOk();
        
        GoodsView.Instance.Hide();
    }
}