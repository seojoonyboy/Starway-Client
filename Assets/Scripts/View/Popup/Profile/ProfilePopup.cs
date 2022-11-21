using Assets.Scripts.Particle;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.type;
using EnhancedUI.EnhancedScroller;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using System;
using System.Collections.Generic;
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
    [SerializeField] private int screenMaxCount = 0;
    public enum ProfileSortType
    {
        ProfileGet = 0,
        ProfileNotGet,
        ProfileNone,
    }
    public int memberSize = 8;
    // 정렬 여부 저장
    public static int profileSortCount = 2;

    // 장착 여부 저장
    public static int profileAfterEquip = -1;

    // 정렬된 데이터들을 저장하는 리스트
    private List<Params> _data;
    private List<Params> profileGetData;
    private List<Params> profileNotGetData;
    public List<Params> data => this._data;
    public List<Params> getData => this.profileGetData;

    public List<ProfileSon> profilePools = new List<ProfileSon>();

    private List<int> selectMember= new List<int>();

    [SerializeField] private GameObject bg;
    [SerializeField] private GameObject shadowImage;

    public override void OnOpen()
    {
        var param = paramBuffer;
        instance = this;
        
        this.scroller.Delegate = this;

        base.OnOpen();
        
        SetData();
        MoveEffect.ScreenChangeEffect(MoveEffect.SCENETYPE.POPUPFADE, 1.0f, bg);
        screenMaxCount = scroller.EndDataIndex*4;
        SBDebug.Log(screenMaxCount);
    }
    public void SetData()
    {
        
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        ProfileSonStorage profileStorage = GameStorage.Instance.GetStorage<ProfileSonStorage>();

        profilePools = profileStorage.GetProfileList();

        InitList();
        foreach(var allList in profilePools)
        {
            Params otherPlayerItem = new Params();
            otherPlayerItem.profileCode = allList.Code;
            otherPlayerItem.profileIndex = allList.OderIndex;
            otherPlayerItem.desLocale = allList.DesLocale;
            otherPlayerItem.artistCode = allList.ArtistCode;
            otherPlayerItem.imagePath = profileStorage.GetProfileImagePath(allList.Code);
            otherPlayerItem.isExist = allList.GetArtistInfoSonArtistInfoUse();


            WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, String.Empty, otherPlayerItem.imagePath);
            otherPlayerItem.path = downloadPath;

            TextureController.GetTexture(otherPlayerItem.path, false, (boolRes, texture) =>
            {
                otherPlayerItem.tex = texture;
            });

            otherPlayerItem.isLocked = !playerStorage.CheckMyProfile(otherPlayerItem.profileCode);

            if(otherPlayerItem.isExist)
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
                    p.isEquipped = p.profileCode.Equals(GameStorage.PlayerStorage.PlayerDto.profile);

                    if (selectMember.Count.Equals(0))
                    {
                        profileGetData.Add(p);
                    }
                    else
                    {
                        for (int j = 0; j < selectMember.Count; j++)
                        {
                            if (p.artistCode.Equals(selectMember[j] + 1))
                                profileGetData.Add(p);
                        }
                    }
                }
                shadowImage.SetActive(profileGetData.Count > screenMaxCount ? true : false);
                break;
            case (int)ProfileSortType.ProfileNotGet:
                if (p.isLocked)
                {
                    filterPlus.SetActive(false);
                    filterCheck.SetActive(true);
                    
                    p.isEquipped = p.profileCode.Equals(GameStorage.PlayerStorage.PlayerDto.profile);
                    
                    if (selectMember.Count.Equals(0))
                    {
                        profileNotGetData.Add(p);
                    }
                    else
                    {
                        for (int j = 0; j < selectMember.Count; j++)
                        {
                            if (p.artistCode.Equals(selectMember[j] + 1))
                                profileNotGetData.Add(p);
                        }
                    }
                }
                shadowImage.SetActive(profileNotGetData.Count > screenMaxCount ? true : false);
                break;
            default:
                filterPlus.SetActive(false);
                filterCheck.SetActive(true);
                
                p.isEquipped = p.profileCode.Equals(GameStorage.PlayerStorage.PlayerDto.profile);

                filterPlus.SetActive(selectMember.Count.Equals(0));
                filterCheck.SetActive(!selectMember.Count.Equals(0));

                if(selectMember.Count.Equals(0))
                {
                    data.Add(p); 
                }
                else
                {
                    for (int j = 0; j < selectMember.Count; j++)
                    {
                        if (p.artistCode.Equals(selectMember[j] + 1))
                        {
                            data.Add(p);
                        }
                    }
                }
                shadowImage.SetActive(data.Count > screenMaxCount ? true : false);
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

        var di = dataIndex * this.numberOfCellsPerRow;

        cellView.name = "Cell " + (di).ToString() + " to " + ((di) + this.numberOfCellsPerRow - 1).ToString();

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
        return cellView;
    }
    // 첫번째 FilterPopup 호출
    public void OpenProfileFilter() 
    {
        MyCardFilterPopup.Params param = new MyCardFilterPopup.Params();

        param = ViewController.GetMyProfileFilterParam(this.profileList);
      
        var popup = Popup.Load("MyCardFilterPopup", param, (popup, result) =>
        { 
            if (result.isOnOk)
            {
                selectMember.Clear();
                
                var filterPopup = (MyCardFilterPopup)popup;

                var param = filterPopup.GetParam();

                this.profileList = param.selectedList;
  
                if (param.selectedList.TryGetValue(FilterType.Grade, out List<int> des))
                {
                    profileSortCount = des.Count.Equals(0) ? 2 : des[0];
                    filterPlus.SetActive(des.Count.Equals(0));
                    filterCheck.SetActive(!des.Count.Equals(0));
                    ProfileSortSetting(param);   
                }
            }
        });

    }
    public void ProfileSortSetting(MyCardFilterPopup.Params param)
    {
        if (param.selectedList.TryGetValue(FilterType.Member, out List<int> selMember))
        {
            if (!selMember.Count.Equals(0))
            {
                foreach (var member in selMember)
                {
                    selectMember.Add(member);
                }
            }
            SetData();
        }
    }
    public void InitList()
    {
        _data = new List<Params>();
        profileGetData = new List<Params>();
        profileNotGetData = new List<Params>();
    }
    
    public new class Params : Popup.Params
    {
        public Int32 profileCode;
        public Int32 desLocale;
        public int profileIndex;
        public Texture2D tex;
        public bool isLocked;
        public bool isEquipped;
        public bool isExist;
        public string imagePath;
        public WWWFile.DownloadPath path;

        public int artistCode;
       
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

