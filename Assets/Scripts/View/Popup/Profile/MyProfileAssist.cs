using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.presenter;
using com.snowballs.SWHJ.type;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Util;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using com.snowballs.SWHJ.Ext.Event;
using Assist = MyProfileAssist;
using Snowballs.Sheets.Data;

public class MyProfileAssist 
{
    private const string myProfileSelectPopupPath = "Profile/ProfileSetting/MyProfileSelectPopup";
    private const string myProfilePopupPath = "Profile/ProfileSetting/MyProfilePopup";
    private const string myCardFilterPopupPath = "MyCardFilterPopup";
    
    private const int standardData = 2;
    private readonly List<int> selectMember = new ();
    
    public static Assist instance;

    private static int profileSortCount = standardData;
    public delegate void CompleteCallback(bool isOk);
    private CompleteCallback completeCallback;
    
    private Params otherPlayerItem;
    
    private List<ProfileSon> profilePools = new ();
    public List<Params> shareData { get; private set; }
    
    private Dictionary<FilterType, List<int>> profileList = new ();

    private MyProfileView myProfileView;
    private MyProfileSelectView myProfileSelectView;
    
    public void SetSelectView(MyProfileSelectView selectView)
    {
        this.myProfileSelectView = selectView;
    }
    private enum ProfileSortType
    {
        ProfileGet = 0,
        ProfileNotGet,
        ProfileNone,
    }
    public class Params : Popup.Params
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
        Assist.instance ??= new Assist();

        Assist.instance.Start(callback);
    }
    private static void Close()
    {
        Assist.instance = null;
    }
    private void Complete(bool isOk)
    {
        var callback = this.completeCallback;
        callback?.Invoke(isOk);

        this.completeCallback = null;

        Assist.Close();
    }
    private void Start(CompleteCallback callback)
    {
        this.completeCallback = callback;
        
        this.SetData();
        
        this.myProfileView = (MyProfileView)Popup.Load(Assist.myProfilePopupPath, this.GetMyMyProfileViewParam(), (_, result) =>
        {
            Assist.profileSortCount = result.isOnOk || result.isOnX ? Assist.standardData : 0;
            if (result.isOnOk)
            {
                ProcessTapjoy();
            }
            this.Complete(result.isOnOk);
        }, (_) =>
        {
            this.myProfileView.BindEvent(MyProfileView.EVENT.ClickFilter, (_, _) => { this.OpenProfileFilterPopup(); });
        });
    }
    
    private void SetData()
    {
        var profileStorage = GameStorage.Instance.GetStorage<ProfileSonStorage>();
        var playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        
        this.profilePools = profileStorage.GetProfileList();
        this.shareData = new List<Params>();
        this.shareData.Clear();

        SubstituteData(profileStorage, playerStorage);
        
        if (MyProfileView.instance != null)
        {
            MyProfileView.instance._scroller.ReloadData();
        }
    }

    private void SubstituteData(ProfileSonStorage profileStorage,PlayerStorage playerStorage)
    {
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

            if (!otherPlayerItem.isExist) continue;
            var checkIcon = Assist.profileSortCount.Equals(Assist.standardData) && this.selectMember.Count.Equals(0);
            
            this.CheckFilterIcon(checkIcon, (profile)=>
            {
                switch (profileSortCount)
                {
                    case (int)ProfileSortType.ProfileGet when !profile.isLocked:
                        this.DataAdd(this.shareData, profile);
                        break;
                    case (int)ProfileSortType.ProfileNotGet when profile.isLocked:
                        this.DataAdd(this.shareData, profile);
                        break;
                    case (int)ProfileSortType.ProfileNone:
                        this.DataAdd(this.shareData, profile);
                        break;
                }
            });
        }
    }
    
    private void CheckFilterIcon(bool checkIcon,Action<Params> callback=null)
    {
        if (MyProfileView.instance != null)
        {
            MyProfileView.instance.FilterPlus.SetActive(checkIcon);
            MyProfileView.instance.FilterCheck.SetActive(!checkIcon);
        }
        callback?.Invoke(otherPlayerItem);
    }
    private void DataAdd(List<Params> info, Params p)
    {
        var addData = new Action(() => {info.Add(p); });
        var addSelectingData = new Action(() => {info.AddRange(from t in this.selectMember where p.artistCode.Equals(t + 1) select p); });
        p.isEquipped = p.profileCode.Equals(GameStorage.PlayerStorage.PlayerDto.profile);

        var resultingAction = this.selectMember.Count.Equals(0) ? addData : addSelectingData;

        resultingAction();

        if (MyProfileView.instance != null)
        {
            MyProfileView.instance.ShadowImage.SetActive(info.Count > MyProfileView.instance.ScreenMaxCount);
        }
    }
    private void ProfileSortSetting(MyCardFilterPopup.Params param)
    {
        if (param.selectedList.TryGetValue(FilterType.Member, out List<int> selMember) && !selMember.Count.Equals(0))
        {
            foreach (var member in selMember)
            {
                this.selectMember.Add(member);
            }
        }
        this.SetData();
    }
    private MyProfileView.Params GetMyMyProfileViewParam()
    {
        var param = new MyProfileView.Params
        {
            Code = 123,
            yesBtnLocaleCode = 10304,
            sideContextLocaleCode = 10308
        };
        return param;
    }
    private void EquipProfile(MyProfileSelectView.Params param)
    {
        foreach (var dataInfo in this.shareData)
        {
            dataInfo.isEquipped = false;
        }

        var targetIndex = this.profilePools.FindIndex(target => target.Code.Equals(param.profileCode));
        GameStorage.PlayerStorage.PlayerDto.profile = this.profilePools[targetIndex].Code;
        param.isEquipped = true;

        var dataIndex = this.shareData.FindIndex(target => target.profileCode.Equals(param.profileCode));
        this.shareData[dataIndex].isEquipped = true;

        MyProfileView.instance._scroller.ReloadData();
    }
    public void OpenProfileSelectPopup(Params icon)
    {
        //popup.Hide();
        var manageParams = new MyProfileSelectView.Params();
        manageParams = (MyProfileSelectView.Params)ViewController.LoadParam(myinfoType.Profile, manageParams, icon);

        Popup.Load(Assist.myProfileSelectPopupPath, manageParams,null, (_) =>
        {
            this.myProfileSelectView.BindEvent(MyProfileSelectView.EVENT.Equip, (_, _) => { this.EquipProfile(manageParams); });
        });
    }
    private void OpenProfileFilterPopup()
    {
        var filterParam=ViewController.GetMyProfileFilterParam(profileList);
        
        Popup.Load(Assist.myCardFilterPopupPath, filterParam, (popup, result) =>
        {
            if (!result.isOnOk) return;
            
            var resultParam = ((MyCardFilterPopup)popup).GetParam();

            CheckSelectedList(resultParam);
                
            this.selectMember.Clear();
        });
    }

    private void CheckSelectedList(MyCardFilterPopup.Params filterParams)
    {
        this.profileList = filterParams.selectedList;
    
        if (filterParams.selectedList.TryGetValue(FilterType.Grade, out var des))
        {
            var desCountCheck = des.Count.Equals(0);
            Assist.profileSortCount = desCountCheck ? Assist.standardData : des[0];
            this.CheckFilterIcon(desCountCheck);
            this.ProfileSortSetting(filterParams);
        }
        this.selectMember.Clear();
    }
    
    private void ProcessTapjoy()
    {
        var networkManager = GameScene.Instance.NetworkManager;

        var codeValueDto = new[]
        {
            new CodeIndexDto(GameStorage.PlayerStorage.PlayerDto.profile, 0)
        };
        var codeDto = new SonPlayerEquipDto(false, EquipType.PROFILE, EquipKind.SON_PROFILE, codeValueDto);
        var req = new RequestDto<SonPlayerEquipDto>(0, codeDto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
        networkManager.Equip(req, _ =>
        {
            TapjoyUnity.Tapjoy.TrackEvent("UserAction", "change_profile", 1);

            CommonProcessController.PlayVoice(AudioController.VoiceBundle.ProfileEquip);

            Toast.Active(string.Format(LocaleController.GetSystemLocale(110), LocaleController.GetLocale(SBDataSheet.Instance.ProfileSon[GameStorage.PlayerStorage.EquipedProfile].GetArtistInfoSonByArtistCode().GetArtistLocaleSonByNameLocle())), 0.8f);

            BroadcastTunnel<string, int>.Notify("com.snowballs.SWAT.ProfileChanged", GameStorage.PlayerStorage.PlayerDto.profile);
        });
    }
}