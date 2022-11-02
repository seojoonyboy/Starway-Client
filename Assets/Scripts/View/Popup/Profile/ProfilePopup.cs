using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.type;
using EnhancedUI.EnhancedScroller;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Data.SqlTypes;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.Razor.Parser.SyntaxTree;
using System.Windows.Forms.VisualStyles;
using UnityEngine;

public class ProfilePopup :Popup,IEnhancedScrollerDelegate
{
    public static ProfilePopup instance = null;
    [SerializeField] private EnhancedScroller scroller;
    public EnhancedScroller _scroller => this.scroller;

    // 스크롤에서 생성되어지는 프리팹
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;

    // 한줄에 아이템 개수.
    [SerializeField] private int numberOfCellsPerRow = 4;

    private List<Params> _data;
    private List<Params> profileGetData;
    private List<Params> profileNotGetData;
    public List<Params> data => this._data;

    private List<Params> dataGroup;
    private List<Params> getDataGroup;
    private List<Params> notGetDataGroup;

    Dictionary<FilterType, List<int>> profileList = new Dictionary<FilterType, List<int>>();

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

    ProfileCellView.OnEventListener onEventListener;

    public enum ProfileSortType
    {
        ProfileGet = 0,
        ProfileNotGet,
        ProfileNone,
    }
    public enum ProfileMemberType
    {
        HJ=0,
        JH,
        MG,
        SAN,
        SH,
        WY,
        YH,
        YS,
        SIZE,
    }
    public static int profileSortCount = -1;
    public static bool[] profileMemberCount = new bool[8];

    public static int profilePreviousEquip = -1;
    public static int profileAfterEquip = -1;

    public static int profileConfirmEquip = -1;

    public List<int> checkList;

    bool dataCheck = false;
    bool getDataCheck = false;
    bool notGetDataCheck = false;

    public override void OnOpen()
    {
        instance = this;

        this.scroller.Delegate = this;
        for (int i = 0; i < 8; i++)
        {
            profileMemberCount[i] = false;
        }
        base.OnOpen();

        SetData();
    }


    public void SetData()
    {
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        ProfileSonStorage profileStorage = GameStorage.Instance.GetStorage<ProfileSonStorage>();

        var profilePools = profileStorage.GetProfileList();

        int[] profilePlayerDtoCodes = playerStorage.Profiles;
        List<ProfileResource> myProfileResources = new List<ProfileResource>();
        foreach (int playerDtoCode in profilePlayerDtoCodes)
        {
            var profileResourceData = profileStorage.GetProfileResourceData(playerDtoCode);
            if (profileResourceData != null) myProfileResources.Add(profileResourceData);
        }
        _data = new List<Params>();
        profileGetData = new List<Params>();
        profileNotGetData = new List<Params>();

        dataGroup = new List<Params>();
        getDataGroup = new List<Params>();
        notGetDataGroup = new List<Params>();
        checkList=new List<int>();


        for (int i = 0; i < profilePools.Count; i++)
        {
            Params otherPlayerItem = new Params();
            otherPlayerItem.profileCode = profilePools[i].Code;
            otherPlayerItem.profileIndex = profilePools[i].OderIndex;
            otherPlayerItem.desLocale = profilePools[i].DesLocale;
            otherPlayerItem.artistCode = profilePools[i].ArtistCode;

            otherPlayerItem.imagePath = profileStorage.GetProfileImagePath(profilePools[i].Code);

            WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, String.Empty, otherPlayerItem.imagePath);
            otherPlayerItem.path = downloadPath;

            TextureController.GetTexture(otherPlayerItem.path, false, (boolRes, texture) =>
            {
                otherPlayerItem.tex = texture;
            });
            

            // 임시 테스트
            if (otherPlayerItem.profileIndex == 4 || otherPlayerItem.profileIndex == 6)
            {
                otherPlayerItem.artistCode = 2;
                otherPlayerItem.isEquipped = false;
                otherPlayerItem.isLocked = true;
            }
            else
            {
                otherPlayerItem.isLocked = false;
                otherPlayerItem.isEquipped = false;
            }
            if (profilePools[i].OderIndex == profileConfirmEquip)
            {
                otherPlayerItem.isEquipped = true;
                BusinessPopup.previousEquip = otherPlayerItem.profileIndex;
            }
            

            switch (profileSortCount)
            {
                case (int)ProfileSortType.ProfileGet:
                    if (otherPlayerItem.isLocked == false)
                    {
                        if (profilePools[i].OderIndex == profileConfirmEquip)
                        {
                            otherPlayerItem.isEquipped = true;
                            BusinessPopup.previousEquip = otherPlayerItem.profileIndex;
                        }
                        for (int j = 0; j < (int)ProfileMemberType.SIZE; j++)
                        {
                            switch (profileMemberCount[j])
                            {
                                case true:
                                    if (otherPlayerItem.artistCode == j)
                                        getDataGroup.Add(otherPlayerItem);
                                    else
                                    {
                                        getDataCheck = true;
                                    }
                                    break;
                            }
                        }
                        if (getDataGroup.Count == 0 && getDataCheck == false)
                        {
                            profileGetData.Add(otherPlayerItem);
                        }
                    }
                    filterCheck.SetActive(true);
                    break;
                case (int)ProfileSortType.ProfileNotGet:
                    if (otherPlayerItem.isLocked == true)
                    {
                        if (profilePools[i].OderIndex == profileConfirmEquip)
                        {
                            otherPlayerItem.isEquipped = true;
                            BusinessPopup.previousEquip = otherPlayerItem.profileIndex;
                        }
                        for (int j = 0; j < (int)ProfileMemberType.SIZE; j++)
                        {
                            switch (profileMemberCount[j])
                            {
                                case true:
                                    if (otherPlayerItem.artistCode == j)
                                        notGetDataGroup.Add(otherPlayerItem);
                                    else
                                    {
                                        notGetDataCheck = true;
                                    }
                                    break;
                            }
                        }
                        if (notGetDataGroup.Count == 0 && notGetDataCheck == false)
                        {
                            profileNotGetData.Add(otherPlayerItem);
                        }
                    }
                    filterCheck.SetActive(true);
                    break;
                default:
                    if (profilePools[i].OderIndex == profileConfirmEquip)
                    {
                        otherPlayerItem.isEquipped = true;
                        BusinessPopup.previousEquip = otherPlayerItem.profileIndex;
                    }
                    
                    for (int j = 0; j < (int)ProfileMemberType.SIZE;j++)
                    {
                        switch (profileMemberCount[j])
                        {
                            case true:
                                if (otherPlayerItem.artistCode == j)
                                    dataGroup.Add(otherPlayerItem);
                                else
                                {
                                    dataCheck = true;
                                }
                                break;
                        }
                    }
                    break;
            }
            if (dataGroup.Count == 0 && dataCheck == false)
            {
                data.Add(otherPlayerItem);
            }
        }


        this.maxCount = profilePools.Count;

        this.scroller.ReloadData();
    }

    public int GetNumberOfCells(EnhancedScroller scroller)
    {
        switch (profileSortCount)
        {
            case (int)ProfileSortType.ProfileGet:
                if(getDataGroup.Count != 0 || getDataCheck == true)
                {
                    return Mathf.CeilToInt((float)getDataGroup.Count / (float)NumberOfCellsPerRow);
                }
                else
                {
                    return Mathf.CeilToInt((float)profileGetData.Count / (float)NumberOfCellsPerRow);
                }
                break;
            case (int)ProfileSortType.ProfileNotGet:
                if (notGetDataGroup.Count != 0|| notGetDataCheck==true)
                {
                    return Mathf.CeilToInt((float)notGetDataGroup.Count / (float)NumberOfCellsPerRow);
                }
                else
                {
                    return Mathf.CeilToInt((float)profileNotGetData.Count / (float)NumberOfCellsPerRow);
                }
                break;
            default:
                if (dataGroup.Count != 0 || dataCheck == true)
                {
                    return Mathf.CeilToInt((float)dataGroup.Count / (float)NumberOfCellsPerRow);
                }
                else
                {
                    return Mathf.CeilToInt((float)_data.Count / (float)NumberOfCellsPerRow);
                }
                break;
        }
        
    }

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        return 200f;
    }
    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        ProfileCellView cellView = scroller.GetCellView(cellViewPrefab) as ProfileCellView;

        // data index of the first sub cell
        var di = dataIndex * this.numberOfCellsPerRow;

        cellView.name = "Cell " + (di).ToString() + " to " + ((di) + this.numberOfCellsPerRow - 1).ToString();

        // pass in a reference to our data set with the offset for this cell
        switch (profileSortCount)
        {
            case (int)ProfileSortType.ProfileGet:
                if (getDataGroup.Count != 0 || getDataCheck == true)
                {
                    cellView.SetData(getDataGroup, di);
                }
                else
                {
                    cellView.SetData(profileGetData, di);
                }
                break;
            case (int)ProfileSortType.ProfileNotGet:
                // pass in a reference to our data set with the offset for this cell
                if (notGetDataGroup.Count != 0 || notGetDataCheck == true)
                {
                    cellView.SetData(notGetDataGroup, di);
                }
                else
                {
                    cellView.SetData(profileNotGetData, di);
                }
                break;
            default:
                if (dataGroup.Count != 0 || dataCheck == true)
                {
                    cellView.SetData(dataGroup, di);
                }
                else
                {
                    cellView.SetData(_data, di);
                }
                break;
        }

        // return the cell to the scroller
        return cellView;
    }
    public void OpenProfileFilter()
    {
        for (int j = 0; j < (int)ProfileMemberType.SIZE; j++)
        {
            dataCheck = false;
            notGetDataCheck = false;
            getDataCheck = false;
            profileMemberCount[j] = false;
        }

        MyCardFilterPopup.Params param = new MyCardFilterPopup.Params();

        param = ViewController.GetMyProfileFilterParam(this.profileList);
      
        var popup = Popup.Load("Profile/ProfileSetting/ProfileFilterPopup", param, (popup, result) =>
        { 
            if (result.isOnOk)
            {
                for (int j = 0; j < (int)ProfileMemberType.SIZE; j++)
                {
                    profileMemberCount[j] = false;
                }
                var filterPopup = (MyCardFilterPopup)popup;

                var param = filterPopup.GetParam();

                //checkList.Add(param.selectedList[0]);

                if (param.selectedList.TryGetValue(FilterType.Grade, out List<int> des))
                {
                    // 아무것도 선택 안됬을때
                    if (des.Count == 0)
                    {
                        profileSortCount = -1;
                        ProfileSortSetting(param);
                    }
                    else
                    {
                        switch (des[0])
                        {
                            case (int)ProfileSortType.ProfileGet:
                                profileSortCount = des[0];
                                ProfileSortSetting(param);
                                break;

                            case (int)ProfileSortType.ProfileNotGet:
                                profileSortCount = des[0];
                                ProfileSortSetting(param);
                                break;

                        }
                    }
                }
                
            }
        });

    }
    public void ProfileSortSetting(MyCardFilterPopup.Params param)
    {
        if (param.selectedList.TryGetValue(FilterType.Member, out List<int> dd))
        {
            if (dd.Count == 0)
            {
                for (int i = 0; i < (int)ProfileMemberType.SIZE; i++)
                {
                    profileMemberCount[i] = false;
                }
                SetData();
            }
            else
            {
                for (int i = 0; i < dd.Count; i++)
                {
                    switch (dd[i])
                    {
                        case (int)ProfileMemberType.HJ:
                            profileMemberCount[0] = true;
                            break;
                        case (int)ProfileMemberType.JH:
                            profileMemberCount[1] = true;
                            break;
                        case (int)ProfileMemberType.MG:
                            profileMemberCount[2] = true;
                            break;
                        case (int)ProfileMemberType.SAN:
                            profileMemberCount[3] = true;
                            break;
                        case (int)ProfileMemberType.SH:
                            profileMemberCount[4] = true;
                            break;
                        case (int)ProfileMemberType.WY:
                            profileMemberCount[5] = true;
                            break;
                        case (int)ProfileMemberType.YH:
                            profileMemberCount[6] = true;
                            break;
                        case (int)ProfileMemberType.YS:
                            profileMemberCount[7] = true;
                            break;

                    }
                }
                SetData();
            }
        }
    }

    //MemberSort(profilePools, otherPlayerItem, i, profileGetData);
    public void MemberSort(List<Profile> profilePools, ProfilePopup.Params otherPlayerItem,int i, List<Params> _data,int j)
    {
        switch (profileMemberCount[j])
        {
            case true:
                if(_data[i].artistCode==j)
                    dataGroup.Add(_data[i]);
                break;
        }
    }
    public new class Params : Popup.Params
    {
        public Int32 profileCode;
        public Int32 desLocale;
        public int profileIndex;
        public Texture2D tex;
        public bool isLocked;
        public bool isEquipped;
        public string imagePath;
        public WWWFile.DownloadPath path;

        public int artistCode;
    }
}

