using System;
using System.Collections.Generic;
using System.Linq;

using Snowballs.Client.Model;
using Snowballs.Client.View;
using Snowballs.Client.Scene;
using Snowballs.Client.Type;
using Snowballs.Client.Ext.Event;
using Snowballs.Client.View.Profile;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;

namespace Snowballs.Client.Controller.Profile
{
    public class ProfileController
    {
        private static ProfileController instance;

        public static ProfileController Instance => instance ??= new ProfileController();
        

        private ProfileSortType state = ProfileSortType.ProfileNone;
        private int beforeEquipNum = -1;

        // 전체 데이터 리스트
        private List<ProfileSon> profilePools = new();

        // 필터에 넘겨줄 저장 리스트
        private Dictionary<FilterType, List<int>> profileList = new();

        // 표시된 실질적 리스트
        public List<Params> data { get; private set; }

        // 필터 리스트 
        private readonly List<int> selectMember = new();

        private ProfilePopup myProfileView;
        private ProfileManagePopup myProfileSelectView;

        private CompleteCallback completeCallback;

        public delegate void CompleteCallback(bool isOk);

        public enum ProfileSortType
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
            ProfileController.instance ??= new ProfileController();

            ProfileController.instance.data = new List<Params>();

            ProfileController.instance.Start(callback);
        }

        private static void Close() => ProfileController.instance = null;

        private void Complete(bool isOk)
        {
            var callback = this.completeCallback;
            callback?.Invoke(isOk);

            this.completeCallback = null;

            ProfileController.Close();
        }

        private void Start(CompleteCallback callback)
        {
            this.completeCallback = callback;

            this.Refresh();

            const string myProfilePopupPath = "Profile/ProfileSetting/ProfilePopup";

            this.myProfileView = (ProfilePopup)Popup.Load(myProfilePopupPath, this.GetMyMyProfileViewParam(),
                (_, result) =>
                {
                    state = result.isOnOk || result.isOnX ? ProfileSortType.ProfileNone : ProfileSortType.ProfileGet;
                    if (result.isOnOk)
                    {
                        // 서버통신
                        ProcessTapjoy();
                    }
                    else
                    {
                        if (beforeEquipNum != -1)
                        {
                            // Esc 예외처리
                            GameStorage.PlayerStorage.PlayerDto.profile = beforeEquipNum;
                        }
                    }

                    this.Complete(result.isOnOk);
                },
                (_) =>
                {
                    this.myProfileView.BindEvent(ProfilePopup.EVENT.ClickFilter,
                        (_, _) => { this.OpenProfileFilterPopup(); });
                });
        }

        private void Refresh()
        {
            var profileStorage = GameStorage.Instance.GetStorage<ProfileSonStorage>();
            var playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

            this.profilePools = profileStorage.GetProfileList();
            this.data.Clear();

            SetData(profileStorage, playerStorage);

            if (myProfileView != null)
            {
                myProfileView.Scroller.ReloadData();
            }
        }

        private void SetData(ProfileSonStorage profileStorage, PlayerStorage playerStorage)
        {
            foreach (var allList in profilePools)
            {
                Params otherPlayerItem = new()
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

                // 데이터 구분
                switch (state)
                {
                    case ProfileSortType.ProfileGet when !otherPlayerItem.isLocked:
                        this.AddData(this.data, otherPlayerItem);
                        break;
                    case ProfileSortType.ProfileNotGet when otherPlayerItem.isLocked:
                        this.AddData(this.data, otherPlayerItem);
                        break;
                    case ProfileSortType.ProfileNone:
                        this.AddData(this.data, otherPlayerItem);
                        break;
                }
            }
        }

        private void AddData(List<Params> info, Params p)
        {
            p.isEquipped = p.profileCode.Equals(GameStorage.PlayerStorage.PlayerDto.profile);
            if (this.selectMember.Count.Equals(0))
            {
                info.Add(p);
            }
            else
            {
                info.AddRange(from t in this.selectMember where p.artistCode.Equals(t + 1) select p);
            }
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

        public void SetSelectView(ProfileManagePopup selectView)
        {
            this.myProfileSelectView = selectView;
        }

        #region Manage

        private void EquipProfile(ProfileManagePopup.Params param)
        {
            foreach (var dataInfo in this.data)
            {
                dataInfo.isEquipped = false;
            }

            beforeEquipNum = GameStorage.PlayerStorage.PlayerDto.profile;

            var targetIndex = this.profilePools.FindIndex(target => target.Code.Equals(param.profileCode));
            GameStorage.PlayerStorage.PlayerDto.profile = this.profilePools[targetIndex].Code;
            GameStorage.EquipProfileArtistCode = param.artistCode;
            
            param.isEquipped = true;

            var dataIndex = this.data.FindIndex(target => target.profileCode.Equals(param.profileCode));
            this.data[dataIndex].isEquipped = true;

            myProfileView.Scroller.ReloadData();
        }

        public void OpenProfileSelectPopup(Params icon)
        {
            var manageParams = new ProfileManagePopup.Params();
            manageParams = (ProfileManagePopup.Params)ViewController.LoadParam(myinfoType.Profile, manageParams, icon);

            const string myProfileSelectPopupPath = "Profile/ProfileSetting/ProfileManagePopup";

            Popup.Load(myProfileSelectPopupPath, manageParams, null,
                (_) =>
                {
                    this.myProfileSelectView.BindEvent(ProfileManagePopup.Event.Equip,
                        (_, _) => { this.EquipProfile(manageParams); });
                });
        }

        #endregion

        #region Filter

        private void OpenProfileFilterPopup()
        {
            var filterParam = ViewController.GetMyProfileFilterParam(profileList);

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
            // 필터를 다시킬때 저장된 값을 바탕으로 킬 수 있게 
            this.profileList = filterParams.selectedList;
            
            foreach (var list in profileList)
            {
                switch (list.Key)
                {
                    case FilterType.Grade :
                        state = ProfileSortType.ProfileNone;
                        if (list.Value.Count != 0)
                        {
                            state = (ProfileSortType)list.Value[0];
                        }
                        break;
                    case FilterType.Member when list.Value.Count!=0:
                        foreach (var member in list.Value)
                        {
                            this.selectMember.Add(member);
                        }
                        break;
                }
            }

            // 필터 적용 아이콘은 필터 적용할때 바꿔준다.
            myProfileView.SetFilter(state);
            this.Refresh();
            this.selectMember.Clear();
        }

        #endregion

        private void ProcessTapjoy()
        {
            var networkManager = GameScene.Instance.NetworkManager;

            var codeValueDto = new[]
            {
                new CodeIndexDto(GameStorage.PlayerStorage.PlayerDto.profile, 0)
            };
            var codeDto = new SonPlayerEquipDto(false, EquipType.PROFILE, EquipKind.SON_PROFILE, codeValueDto);
            var req = new RequestDto<SonPlayerEquipDto>(0, codeDto, Guid.NewGuid().ToString(),
                SBTime.Instance.ISOServerTime);
            networkManager.Equip(req, _ =>
            {
                CommonProcessController.PlayVoice(AudioController.VoiceBundle.ProfileEquip);

                //note. Toast Message 작성중 SBDataSheet.Instance.ProfileSon[GameStorage.PlayerStorage.EquipedProfile]가 null인 경우가 있음
                try
                {
                    int artistCode = SBDataSheet.Instance.ProfileSon[GameStorage.PlayerStorage.EquipedProfile].ArtistCode;
                    if (artistCode == 1)
                    {
                        Toast.Active(LocaleController.GetSystemLocale(111), 0.8f);
                    }
                    else
                    {
                        Toast.Active(string.Format(
                            LocaleController.GetSystemLocale(110),
                            LocaleController.GetLocale(
                                SBDataSheet.Instance.ProfileSon[GameStorage.PlayerStorage.EquipedProfile]
                                    .GetArtistInfoSonByArtistCode()
                                    .GetArtistLocaleSonByNameLocle())), 0.8f);
                    }
                }
                catch (Exception ex)
                {
                    
                }

                BroadcastTunnel<string, int>.Notify("com.snowballs.SWAT.ProfileChanged",
                    GameStorage.PlayerStorage.PlayerDto.profile);
            });
        }
    }
}