using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.presenter;
using com.snowballs.SWHJ.type;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Util;
using System;
using System.Collections.Generic;
using UnityEngine;
using com.snowballs.SWHJ.Ext.Event;
using Assist = MyProfileAssist;
using Snowballs.Sheets.Data;

public class MyProfileAssist 
{
    private const string myProfileSelectPopupPath = "Profile/ProfileSetting/MyProfileSelectPopup";
    private const string myProfilePopupPath = "Profile/ProfileSetting/MyProfilePopup";
    private const string myCardFilterPopupPath = "MyCardFilterPopup";
    private const int standardData = 2;

    public static Assist Instance = null;
    public static int profileSortCount = standardData;

    public delegate void CompleteCallback(bool isOk);

    CompleteCallback completeCallback;

    private MyProfileView myProfileView;

    Params otherPlayerItem;
    private List<ProfileSon> profilePools = new List<ProfileSon>();

    private List<Params> _data;
    public List<Params> data => this._data;

    private List<int> selectMember = new List<int>();

    private Dictionary<FilterType, List<int>> profileList = new Dictionary<FilterType, List<int>>();

    public enum ProfileSortType
    {
        ProfileGet = 0,
        ProfileNotGet,
        ProfileNone,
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

    public static void Open(CompleteCallback callback = null)
    {
        if (Assist.Instance == null)
            Assist.Instance = new Assist();

        Assist.Instance.Start(callback);
    }

    public static void Close()
    {
        Assist.Instance = null;
    }

    void Complete(bool isOk)
    {
        var callback = this.completeCallback;
        if (callback != null)
            callback(isOk);

        this.completeCallback = null;

        Assist.Close();
    }

    void Start(CompleteCallback callback)
    {
        // 팝업 띄우기전에 서버에서 데이터를 가져와야할경우 이때 서버통신 코드를 넣어서 통신후 팝업을 띄우도록 정보를 가져올수도있다. ex) 랭킹 팝업.

        this.completeCallback = callback;
        
        SetData();


        myProfileView = (MyProfileView)Popup.Load(myProfilePopupPath, this.GetMyMyProfileViewParam(), (popup, result) =>
        {
            // 뭐가 바뀌거나 처리해야할게 있다면 여기서 Model쪽의 데이터를 처리하거나 하면 될듯.
            if (result.isOnOk)
            {
                profileSortCount = standardData;

                var networkManager = GameScene.Instance.NetworkManager;

                CodeIndexDto[] codeValueDtos = new CodeIndexDto[1]
                {
                    new CodeIndexDto(GameStorage.PlayerStorage.PlayerDto.profile, 0)
                };
                SonPlayerEquipDto codeDto = new SonPlayerEquipDto(false, EquipType.PROFILE, EquipKind.SON_PROFILE, codeValueDtos);
                RequestDto<SonPlayerEquipDto> req = new RequestDto<SonPlayerEquipDto>(0, codeDto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
                networkManager.Equip(req, dto =>
                {
                    TapjoyUnity.Tapjoy.TrackEvent("UserAction", "change_profile", 1);

                    CommonProcessController.PlayVoice(AudioController.VoiceBundle.ProfileEquip);

                    Toast.Active(string.Format(LocaleController.GetSystemLocale(110), LocaleController.GetLocale(SBDataSheet.Instance.ProfileSon[GameStorage.PlayerStorage.EquipedProfile].GetArtistInfoSonByArtistCode().GetArtistLocaleSonByNameLocle())), 0.8f);

                    BroadcastTunnel<string, int>.Notify("com.snowballs.SWHJ.ProfileChanged", GameStorage.PlayerStorage.PlayerDto.profile);
                });
            }
            else if (result.isOnX)
            {
                profileSortCount = standardData;
            }

            this.Complete(result.isOnOk);
        }, (popup) =>
        {
            myProfileView.BindEvent(MyProfileView.EVENT.ClickFilter, (e, arg) => { this.OpenProfileFilterPopup(); });
            
            // Bind
        });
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
                CheckFilterIcon(profileSortCount == standardData && selectMember.Count.Equals(0), !(profileSortCount == standardData && selectMember.Count.Equals(0)));
                FilterCheck(otherPlayerItem);
            }
        }
        if (MyProfileView.instance != null)
        {
            MyProfileView.instance._scroller.ReloadData();
        }
    }

    public void CheckFilterIcon(bool checkPlus, bool checkIcon)
    {
        if (MyProfileView.instance != null)
        {
            MyProfileView.instance.FilterPlus.SetActive(checkPlus);
            MyProfileView.instance.FilterCheck.SetActive(checkIcon);
        }
    }
    public void FilterCheck(Params p)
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
        if (MyProfileView.instance != null)
            MyProfileView.instance.ShadowImage.SetActive(Data.Count > MyProfileView.instance.ScreenMaxCount);
    }

    public void ProfileSortSetting(MyCardFilterPopup.Params param)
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

    MyProfileView.Params GetMyMyProfileViewParam()
    {
        MyProfileView.Params param = new MyProfileView.Params();

        param.Code = 123;
        param.yesBtnLocaleCode = 10304;
        param.sideContextLocaleCode = 10308;

        return param;
    }

    public void GetEquiptData(MyProfileSelectView.Params data, MyProfileSelectView myProfileSelectView)
    {
        myProfileSelectView.BindEvent(MyProfileSelectView.EVENT.Equip, (e, arg) => { this.EquipProfile(data); });
    }

    public void OpenProfileSelectPopup(Params icon)
    {
        //popup.Hide();
        var manageParams = new MyProfileSelectView.Params();
        manageParams = (MyProfileSelectView.Params)ViewController.LoadParam(myinfoType.Profile, manageParams, icon);

        Popup.Load(myProfileSelectPopupPath, manageParams, (popup, result) =>
        {
        });
    }

    void EquipProfile(MyProfileSelectView.Params param)
    {
        foreach (var dataInfo in data)
        {
            dataInfo.isEquipped = false;
        }

        var targetIndex = profilePools.FindIndex(a => a.Code.Equals(param.profileCode));
        GameStorage.PlayerStorage.PlayerDto.profile = profilePools[targetIndex].Code;
        param.isEquipped = true;

        var dataIndex = data.FindIndex(a => a.profileCode.Equals(param.profileCode));
        data[dataIndex].isEquipped = true;

        MyProfileView.instance._scroller.ReloadData();
    }
    void OpenProfileFilterPopup()
    {
        MyCardFilterPopup.Params param = new MyCardFilterPopup.Params();

        param = ViewController.GetMyProfileFilterParam(profileList);

        var popup = Popup.Load(myCardFilterPopupPath, param, (popup, result) =>
        {
            if (result.isOnOk)
            {
                var filterPopup = (MyCardFilterPopup)popup;

                var param = filterPopup.GetParam();

                profileList = param.selectedList;

                if (param.selectedList.TryGetValue(FilterType.Grade, out List<int> des))
                {
                    profileSortCount = des.Count.Equals(0) ? standardData : des[0];
                    CheckFilterIcon(des.Count.Equals(0), !des.Count.Equals(0));
                    ProfileSortSetting(param);
                }
                selectMember.Clear();
            }
        });
    }
}