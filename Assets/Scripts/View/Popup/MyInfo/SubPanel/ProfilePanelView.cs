using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.Ext.Event;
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
            ProfileStorage profileStorage = GameStorage.Instance.GetStorage<ProfileStorage>();
            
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
            
            //프로필 전체 Pool
            foreach (Profile data in profilePools)
            {
                if (data.Code == 30033)
                {
                    data.ProfileOpen = 1660828440000;
                }

                if (SBTime.Instance.ServerTime < data.DT_ProfileOpen)
                {
                    continue;
                }

                GameObject obj = Instantiate(itemPrefab, itemParent);
                ProfileView profileView = obj.GetComponent<ProfileView>();
            
                ProfileView.Params p = new ProfileView.Params();

                p.code = data.Code;

                var targetProfile = myProfileResources.Find(x => x.Code == data.Code);
                
                p.isHave = targetProfile != null;
                p.profileCode = targetProfile != null ? targetProfile.Code : null;
                p.imagePath = profileStorage.GetProfileImagePath(data.Code);
                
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
                }
                else
                {
                    p.Code = 6;
                    p.contextArgs = new string[] { localeDescText };
                    p.contextLocaleCode = 10305;
                    p.buttonTextcode = 10306;
                    p.texture = data.texture;
                    p.isLocked = data.isLocked;
                }

                infoPopup.Hide();
                Popup.Load("Profile/ProfileManagePopup", p, (popup, result) =>
                {
                    infoPopup.Show();
                    if (result.isOnOk)
                    {
                        if (!isMyProfileClicked)
                        {
                            string timeHash = SBString.GetHash(SBTime.Instance.ServerTime.ToString());;
                            if (data.profileCode.HasValue)
                            {
                                CodeDto codeDto = new CodeDto(data.profileCode.Value);
                                RequestDto<CodeDto> req = new RequestDto<CodeDto>(
                                    1, 
                                    codeDto, 
                                    timeHash, 
                                    timeHash);
                                GamePlayer.ChangeProfile(req, dto =>
                                {
                                    playerStorage.PlayerDto.profile = data.profileCode.Value;
                                    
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
