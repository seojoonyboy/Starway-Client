using Assets.Scripts.Particle;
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
using UnityEngine;
using UnityEngine.TextCore.Text;

public class ProfilePopup :Popup,IEnhancedScrollerDelegate
{
    public static ProfilePopup instance = null;
    [SerializeField] private EnhancedScroller scroller;
    public EnhancedScroller _scroller => this.scroller;

    // 스크롤에서 생성되어지는 프리팹
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;

    // 한줄에 아이템 개수.
    [SerializeField] private int numberOfCellsPerRow = 4;
    public int NumberOfCellsPerRow
    {
        get
        {
            return this.numberOfCellsPerRow;
        }
    }
    Dictionary<FilterType, List<int>> profileList = new Dictionary<FilterType, List<int>>();

    [SerializeField] private GameObject filterCheck;
    [SerializeField] private GameObject filterPlus;

    // 기본 Cell의 높이 값.
    [SerializeField] private float cellHeight = 172.0f;

    private int maxCount;
    public int _maxCount => this.maxCount;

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
    // 정렬 여부 저장
    public static int profileSortCount = -1;
    public static bool[] profileMemberCount = new bool[8];

    // 장착 여부 저장
    public static int profileAfterEquip = -1;

    // 정렬된 데이터들을 저장하는 리스트
    private List<Params> _data;
    private List<Params> profileGetData;
    private List<Params> profileNotGetData;
    public List<Params> data => this._data;
    public List<Params> getData => this.profileGetData;

    [SerializeField] private GameObject bg;
    [SerializeField] private GameObject shadowImage;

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

        TextSetting();
        SetData();
        MoveEffect.ScreenChangeEffect(MoveEffect.SCENETYPE.POPUPFADE, 1.0f, bg);
    }
    public void SetData()
    {
        //PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        //int[] profilePlayerDtoCodes = playerStorage.Profiles;
        //List<ProfileResource> myProfileResources = new List<ProfileResource>();
        ProfileSonStorage profileStorage = GameStorage.Instance.GetStorage<ProfileSonStorage>();

        //foreach (int playerDtoCode in profilePlayerDtoCodes)
        //{
        //    var profileResourceData = profileStorage.GetProfileResourceData(playerDtoCode);
        //    if (profileResourceData != null) myProfileResources.Add(profileResourceData);
        //}


        var profilePools = profileStorage.GetProfileList();

        InitList();

        for (int i = 0; i < profilePools.Count; i++)
        {
            Params otherPlayerItem = new Params();
            otherPlayerItem.profileCode = profilePools[i].Code;
            otherPlayerItem.profileIndex = profilePools[i].OderIndex;
            otherPlayerItem.desLocale = profilePools[i].DesLocale;
            otherPlayerItem.artistCode = profilePools[i].ArtistCode;

            //var targetProfile = myProfileResources.Find(x => x.Code == profilePools[i].Code);
            //otherPlayerItem.profileCode = targetProfile != null ? targetProfile.Code : 0;

            otherPlayerItem.imagePath = profileStorage.GetProfileImagePath(profilePools[i].Code);

            WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, String.Empty, otherPlayerItem.imagePath);
            otherPlayerItem.path = downloadPath;

            TextureController.GetTexture(otherPlayerItem.path, false, (boolRes, texture) =>
            {
                otherPlayerItem.tex = texture;
            });
            
            // 임시 테스트
            if (otherPlayerItem.profileIndex == 2 || otherPlayerItem.profileIndex == 3)
            {
                otherPlayerItem.isEquipped = false;
                otherPlayerItem.isLocked = true;
            }
            else
            {
                otherPlayerItem.isLocked = false;
                otherPlayerItem.isEquipped = false;
            }

            FilterCheck(otherPlayerItem);
        }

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

            FilterCheck(otherPlayerItem);
        }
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

            FilterCheck(otherPlayerItem);
        }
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

            FilterCheck(otherPlayerItem);
        }
        this.maxCount = profilePools.Count;


        this.scroller.ReloadData();
    }

    public void FilterCheck(Params p)
    {
        switch (profileSortCount)
        {
            case (int)ProfileSortType.ProfileGet:
                if (!p.isLocked)
                {
                    // 필터창 활성화
                    filterPlus.SetActive(false);
                    filterCheck.SetActive(true);
                    // 프로필 고른것과 연동
                    if (p.profileCode == GameStorage.PlayerStorage.PlayerDto.profile)
                    {
                        p.isEquipped = true;
                    }
                    // 멤버 필터 체크
                    for (int j = 0; j < (int)ProfileMemberType.SIZE; j++)
                    {
                        switch (profileMemberCount[j])
                        {
                            case true:
                                getDataCheck = true;
                                if (p.artistCode == j)
                                {
                                    profileGetData.Add(p);
                                }
                                break;
                        }
                    }
                    // 체크된 멤버가 없으면
                    if (!getDataCheck)
                    {
                        profileGetData.Add(p);
                    }
                }
                if (profileGetData.Count > 40)
                {
                    shadowImage.SetActive(true);
                }
                else
                {
                    shadowImage.SetActive(false);
                }
                break;
            case (int)ProfileSortType.ProfileNotGet:
                if (p.isLocked)
                {
                    filterPlus.SetActive(false);
                    filterCheck.SetActive(true);
                    if (p.profileCode == GameStorage.PlayerStorage.PlayerDto.profile)
                    {
                        p.isEquipped = true;
                    }
                    for (int j = 0; j < (int)ProfileMemberType.SIZE; j++)
                    {
                        switch (profileMemberCount[j])
                        {
                            case true:
                                notGetDataCheck = true;
                                if (p.artistCode == j)
                                    profileNotGetData.Add(p);
                                break;
                        }
                    }
                    if (!notGetDataCheck)
                    {
                        profileNotGetData.Add(p);
                    }
                }
                if (profileNotGetData.Count > 40)
                {
                    shadowImage.SetActive(true);
                }
                else
                {
                    shadowImage.SetActive(false);
                }
                break;
            default:
                filterPlus.SetActive(false);
                filterCheck.SetActive(true);
                if (p.profileCode == GameStorage.PlayerStorage.PlayerDto.profile)
                {
                    p.isEquipped = true;
                }

                for (int j = 0; j < (int)ProfileMemberType.SIZE; j++)
                {
                    switch (profileMemberCount[j])
                    {
                        case true:
                            dataCheck = true;
                            if (p.artistCode == j)
                                data.Add(p);
                            break;
                    }
                }
                if (!dataCheck)
                {
                    data.Add(p);
                    filterPlus.SetActive(true);
                    filterCheck.SetActive(false);
                }
                if (data.Count > 40)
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
        switch (profileSortCount)
        {
            case (int)ProfileSortType.ProfileGet:
                    return Mathf.CeilToInt((float)profileGetData.Count / (float)NumberOfCellsPerRow);
                break;
            case (int)ProfileSortType.ProfileNotGet:
                    return Mathf.CeilToInt((float)profileNotGetData.Count / (float)NumberOfCellsPerRow);
                break;
            default:
                    return Mathf.CeilToInt((float)_data.Count / (float)NumberOfCellsPerRow);
                break;
        }
    }
    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        return cellHeight;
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
                    cellView.SetData(profileGetData, di);
                break;
            case (int)ProfileSortType.ProfileNotGet:
                    cellView.SetData(profileNotGetData, di);
                break;
            default:
                    cellView.SetData(_data, di);
                break;
        }
        // return the cell to the scroller
        return cellView;
    }
    // 첫번째 FilterPopup 호출
    public void OpenProfileFilter() 
    {
        RefreshCheckData();

        MyCardFilterPopup.Params param = new MyCardFilterPopup.Params();

        param = ViewController.GetMyProfileFilterParam(this.profileList);
      
        var popup = Popup.Load("MyCardFilterPopup", param, (popup, result) =>
        { 
            if (result.isOnOk)
            {
                for (int j = 0; j < (int)ProfileMemberType.SIZE; j++)
                {
                    profileMemberCount[j] = false;
                }
                var filterPopup = (MyCardFilterPopup)popup;

                var param = filterPopup.GetParam();

                if (param.selectedList.TryGetValue(FilterType.Grade, out List<int> des))
                {
                    // 아무것도 선택 안됬을때
                    if (des.Count == 0)
                    {
                        filterPlus.SetActive(true);
                        filterCheck.SetActive(false);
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
        if (param.selectedList.TryGetValue(FilterType.Member, out List<int> selMember))
        {
            if (selMember.Count == 0)
            {
                for (int i = 0; i < (int)ProfileMemberType.SIZE; i++)
                {
                    profileMemberCount[i] = false;
                }
                SetData();
            }
            else
            {
                for (int i = 0; i < selMember.Count; i++)
                {
                    switch (selMember[i])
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
    public void RefreshCheckData()
    {
        for (int j = 0; j < (int)ProfileMemberType.SIZE; j++)
        {
            dataCheck = false;
            notGetDataCheck = false;
            getDataCheck = false;
            profileMemberCount[j] = false;
        }
    }
    public void InitList()
    {
        _data = new List<Params>();
        profileGetData = new List<Params>();
        profileNotGetData = new List<Params>();
    }
    public void TextSetting()
    {
        string header= String.Empty;

        switch (LocaleController.GetPlayerLocale())
        {
            case "ko":
                header = SBDataSheet.Instance.SystemLocale[10300].KoKR;
                break;
            case "en":
                header = SBDataSheet.Instance.SystemLocale[10300].EnUS;
                break;
            case "jp":
                header = SBDataSheet.Instance.SystemLocale[10300].JaJP;
                break;
        }
        headerText.text = header;

        // 확인 버튼
        string confirmText = String.Empty;

        switch (LocaleController.GetPlayerLocale())
        {
            case "ko":
                confirmText = SBDataSheet.Instance.SystemLocale[10304].KoKR;
                break;
            case "en":
                confirmText = SBDataSheet.Instance.SystemLocale[10304].EnUS;
                break;
            case "jp":
                confirmText = SBDataSheet.Instance.SystemLocale[10304].JaJP;
                break;
        }
        yesBtnText.text = confirmText;

        // 필터 버튼 // 10302->수정 
        string filterText = String.Empty;

        switch (LocaleController.GetPlayerLocale())
        {
            case "ko":
                filterText = SBDataSheet.Instance.SystemLocale[10308].KoKR;
                break;
            case "en":
                filterText = SBDataSheet.Instance.SystemLocale[10308].EnUS;
                break;
            case "jp":
                filterText = SBDataSheet.Instance.SystemLocale[10308].JaJP;
                break;
        }
        sideContext.text = filterText;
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

