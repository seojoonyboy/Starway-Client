using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.presenter;
using com.snowballs.SWHJ.type;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using com.snowballs.SWHJ.Ext.Event;
using Assist = ProfileAssist;
using Snowballs.Sheets.Data;

public class ProfileAssist 
{
    public static Assist instance;
    
    private const int standardData = 2;
    private readonly List<int> selectMember = new ();
    
    private int profileSortCount = standardData;

    private List<ProfileSon> profilePools = new ();
    
    private Dictionary<FilterType, List<int>> profileList = new ();

    private ProfilePopup myProfileView;
    private ProfileManagePopup myProfileSelectView;
    public List<Params> shareData { get; private set; }
    
    private CompleteCallback completeCallback;
    public delegate void CompleteCallback(bool isOk);
    
    public void SetSelectView(ProfileManagePopup selectView)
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
        public bool checkIcon;
    }
    public static void Open(CompleteCallback callback = null)
    {
        Assist.instance ??= new Assist();
        
        Assist.instance.shareData = new List<Params>();

        Assist.instance.Start(callback);
    }
    private static void Close() => Assist.instance = null;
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
        
        const string myProfilePopupPath = "Profile/ProfileSetting/ProfilePopup";
        
        this.myProfileView = (ProfilePopup)Popup.Load(myProfilePopupPath, this.GetMyMyProfileViewParam(), (_, result) =>
        {
            profileSortCount = result.isOnOk || result.isOnX ? Assist.standardData : 0;
            if (result.isOnOk)
            {
                // 서버통신
                ProcessTapjoy();
            }
            this.Complete(result.isOnOk);
        }, (_) =>
        {
            this.myProfileView.BindEvent(ProfilePopup.EVENT.ClickFilter, (_, _) => { this.OpenProfileFilterPopup(); });
        });
    }
    
    private void SetData()
    {
        var profileStorage = GameStorage.Instance.GetStorage<ProfileSonStorage>();
        var playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        
        this.profilePools = profileStorage.GetProfileList();
        this.shareData.Clear();

        SubstituteData(profileStorage, playerStorage);
        
        if (ProfilePopup.instance != null)
        {
            ProfilePopup.instance.Scroller.ReloadData();
        }
    }

    private void SubstituteData(ProfileSonStorage profileStorage,PlayerStorage playerStorage)
    {
        foreach (var allList in profilePools)
        {
            Params otherPlayerItem = new ()
            {
                profileCode = allList.Code,
                profileIndex = allList.OderIndex,
                desLocale = allList.DesLocale,
                artistCode = allList.ArtistCode,
                isExist = allList.GetArtistInfoSonArtistInfoUse(),
                path = new WWWFile.DownloadPath(
                    WWWFile.TYPE.Bytes, String.Empty, profileStorage.GetProfileImagePath(allList.Code))
            };
            otherPlayerItem.isLocked = !playerStorage.CheckMyProfile(otherPlayerItem.profileCode);
            
            if (!otherPlayerItem.isExist) continue;
            otherPlayerItem.checkIcon = profileSortCount.Equals(Assist.standardData) && this.selectMember.Count.Equals(0);

            if (ProfilePopup.instance != null)
            {
                ProfilePopup.instance.CheckFilterIcon(otherPlayerItem.checkIcon);
            }
            
            // 데이터 구분
            switch (profileSortCount)
            {
                case (int)ProfileSortType.ProfileGet when !otherPlayerItem.isLocked:
                    this.DataAdd(this.shareData, otherPlayerItem);
                    break;
                case (int)ProfileSortType.ProfileNotGet when otherPlayerItem.isLocked:
                    this.DataAdd(this.shareData, otherPlayerItem);
                    break;
                case (int)ProfileSortType.ProfileNone:
                    this.DataAdd(this.shareData, otherPlayerItem);
                    break;
            }
        }
    }
    private void DataAdd(List<Params> info, Params p)
    {
        var addData = new Action(() => {info.Add(p); });
        var addSelectingData = new Action(() => {info.AddRange(from t in this.selectMember where p.artistCode.Equals(t + 1) select p); });
        p.isEquipped = p.profileCode.Equals(GameStorage.PlayerStorage.PlayerDto.profile);

        var resultingAction = this.selectMember.Count.Equals(0) ? addData : addSelectingData;

        resultingAction();

        if (ProfilePopup.instance != null)
        {
            ProfilePopup.instance.CheckShadowImage(info);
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
    private ProfilePopup.Params GetMyMyProfileViewParam()
    {
        var param = new ProfilePopup.Params
        {
            Code = 123,
            yesBtnLocaleCode = 10304,
            sideContextLocaleCode = 10308
        };
        return param;
    }
    private void EquipProfile(ProfileManagePopup.Params param)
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

        ProfilePopup.instance.Scroller.ReloadData();
    }
    public void OpenProfileSelectPopup(Params icon)
    {
        var manageParams = new ProfileManagePopup.Params();
        manageParams = (ProfileManagePopup.Params)ViewController.LoadParam(myinfoType.Profile, manageParams, icon);

        const string myProfileSelectPopupPath = "Profile/ProfileSetting/ProfileManagePopup";
        
        Popup.Load(myProfileSelectPopupPath, manageParams,null, (_) =>
        {
            this.myProfileSelectView.BindEvent(ProfileManagePopup.EVENT.Equip, (_, _) => { this.EquipProfile(manageParams); });
        });
    }
    private void OpenProfileFilterPopup()
    {
        var filterParam=ViewController.GetMyProfileFilterParam(profileList);
        
        const string myCardFilterPopupPath = "MyCardFilterPopup";
        
        Popup.Load(myCardFilterPopupPath, filterParam, (popup, result) =>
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
            profileSortCount = desCountCheck ? Assist.standardData : des[0];
            ProfilePopup.instance.CheckFilterIcon(desCountCheck);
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

            //note. Toast Message 작성중 SBDataSheet.Instance.ProfileSon[GameStorage.PlayerStorage.EquipedProfile]가 null인 경우가 있음
            try
            {
                Toast.Active(string.Format(
                    LocaleController.GetSystemLocale(110), 
                    LocaleController.GetLocale(
                        SBDataSheet.Instance.ProfileSon[GameStorage.PlayerStorage.EquipedProfile]
                            .GetArtistInfoSonByArtistCode()
                            .GetArtistLocaleSonByNameLocle())), 0.8f);
            }
            catch(Exception ex){ }

            BroadcastTunnel<string, int>.Notify("com.snowballs.SWAT.ProfileChanged", GameStorage.PlayerStorage.PlayerDto.profile);
        });
    }
}