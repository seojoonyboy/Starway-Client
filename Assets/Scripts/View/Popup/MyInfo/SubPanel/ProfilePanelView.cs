using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Ext.Event;
using com.snowballs.SWHJ.presenter;
using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;
using UnityEngine;

namespace com.snowballs.SWHJ.view
{
    public class ProfilePanelView : MyInfoSubPanelView
    {
        [SerializeField] private GameObject itemPrefab;
        [SerializeField] private Transform itemParent;
        public override void Refresh()
        {
            base.Refresh();
            
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            ProfileSonStorage profileStorage = GameStorage.Instance.GetStorage<ProfileSonStorage>();
            
            var profilePools = profileStorage.GetProfileList();

            foreach (Transform item in itemParent)
            {
                Destroy(item.gameObject);
            }

            //플레이어가 보유중인 프로필 코드
            int[] profilePlayerDtoCodes = playerStorage.Profiles;
            List<ProfileResource> myProfileResources = new List<ProfileResource>();
            foreach (int playerDtoCode in profilePlayerDtoCodes)
            {
                var profileResourceData = profileStorage.GetProfileResourceData(playerDtoCode);
                if(profileResourceData != null) myProfileResources.Add(profileResourceData);
            }

            var profileList = profileStorage.GetProfileList();
            
            //프로필 전체 Pool // 인덱스 접근하기 위해 for문 변경
            //foreach (Profile data in profilePools)
            for (int i = 0; i < profilePools.Count; i++)
                {
                if (SBTime.Instance.ServerTime < profilePools[i].DT_ProfileOpen)
                {
                    continue;
                }

                GameObject obj = Instantiate(itemPrefab, itemParent);
                ProfileView profileView = obj.GetComponent<ProfileView>();
            
                ProfileView.Params p = new ProfileView.Params();

                p.code = profilePools[i].Code;

                var targetProfile = myProfileResources.Find(x => x.Code == profilePools[i].Code);

                if (i == 1)
                {
                    p.isHave = true;
                    p.isEquipped = true;
                }
                else
                {
                    p.isHave = targetProfile != null;
                    p.isEquipped = false;
                }
                
                p.profileCode = targetProfile != null ? targetProfile.Code : null;
                p.imagePath = profileStorage.GetProfileImagePath(profilePools[i].Code);
                
                profileView.Refresh(p, this.OnClickProfile);
            }
        }

        Popup infoPopup;
        public void SetPopup(Popup pop)
        {
            infoPopup = pop;
        }

        private void OnClickProfile(ProfileView.Data data)
        {
            ProfileManagePopup.Params p = new ProfileManagePopup.Params();
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            
            p.profileCode = data.code;
            int descLocaleCode = SBDataSheet.Instance.Profile[p.profileCode].DesLocale;
            string localeDescText = String.Empty;
            if (playerStorage.Locale == "ko")
            {
                localeDescText = SBDataSheet.Instance.CardProfileLocale[descLocaleCode].KoKR;
            }
            else if (playerStorage.Locale == "en")
            {
                localeDescText = SBDataSheet.Instance.CardProfileLocale[descLocaleCode].EnUS;
            }
            else
            {
                localeDescText = SBDataSheet.Instance.CardProfileLocale[descLocaleCode].KoKR;
            }
            
            if (!data.isLocked)
            {
                bool isMyProfileClicked = playerStorage.PlayerDto.profile == p.profileCode;
                if (isMyProfileClicked)
                {
                    p.Code = 5;
                    p.contextArgs = new string[] { localeDescText };
                    p.contextLocaleCode = 10303;
                    p.buttonTextcode = 10304;
                    p.texture = data.texture;
                    p.isLocked = data.isLocked;
                    p.isEquipped = data.isEquipped;
                }
                else
                {
                    p.Code = 6;
                    p.contextArgs = new string[] { localeDescText };
                    p.contextLocaleCode = 10305;
                    p.buttonTextcode = 10306;
                    p.texture = data.texture;
                    p.isLocked = data.isLocked;
                    p.isEquipped = data.isEquipped;
                }

                infoPopup.Hide();
                Popup.Load("Profile/ProfileManagePopup", p, (popup, result) =>
                {
                    infoPopup.Show();
                    if (result.isOnOk)
                    {
                        if (!isMyProfileClicked)
                        {
                            if (data.profileCode.HasValue)
                            {
                                var networkManager = GameScene.Instance.NetworkManager;

                                CodeIndexDto[] codeValueDtos = new CodeIndexDto[1]
                                {
                                     new CodeIndexDto(data.profileCode.Value, 0)
                                };
                                SonPlayerEquipDto codeDto = new SonPlayerEquipDto(false, EquipType.PROFILE, EquipKind.SON_PROFILE, codeValueDtos);
                                RequestDto<SonPlayerEquipDto> req = new RequestDto<SonPlayerEquipDto>(0, codeDto,Guid.NewGuid().ToString(),SBTime.Instance.ISOServerTime);
                                networkManager.Equip(req, dto =>
                                {
                                    TapjoyUnity.Tapjoy.TrackEvent("UserAction", "change_profile", 1);

                                    playerStorage.PlayerDto.profile = data.profileCode.Value;
 
                                    Toast.Active(string.Format(LocaleController.GetSystemLocale(110), LocaleController.GetLocale(SBDataSheet.Instance.ProfileSon[GameStorage.PlayerStorage.EquipedProfile].GetArtistInfoSonByArtistCode().GetArtistLocaleSonByNameLocle())), 0.8f);

                                    CommonProcessController.PlayVoice(AudioController.VoiceBundle.ProfileEquip);
                                    BroadcastTunnel<string, int>.Notify("com.snowballs.SWHJ.ProfileChanged", data.code);
                                });
                            }
                        }
                    }
                });
            }
            else
            {
                p.Code = 4;
                p.contextArgs = new string[] { localeDescText };
                p.contextLocaleCode = 10301;
                p.buttonTextcode = 10302;
                p.texture = data.texture;
                p.isLocked = data.isLocked;
                p.isEquipped = data.isEquipped;

                infoPopup.Hide();
                Popup.Load("Profile/ProfileManagePopup", p, (popup, result) =>
                {
                    infoPopup.Show();
                    if (result.isOnOk)
                    {
                    
                    }
                });
            }
        }
    }
}
