using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using com.snowballs.SWHJ.client.model;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class LobbySubMenu : View
    {
        [SerializeField] private GameObject subIconPrefab;

        public class Params
        {
            public List<LobbyIcon> iconDatas;
        }

        private Action<int> onClick;
        public void Refresh(Params p, Action<int, LobbyIcon> onClick)
        {
            foreach (LobbyIcon lobbyIconData in p.iconDatas)
            {
                //패스 아이콘인 경우
                if (lobbyIconData.LobbyIconType == 4)
                {
                    //해당 아이콘에 대한 패스 정보가 Storage에 있는지 확인
                    EventStorage eventStorage = GameStorage.Instance.GetStorage<EventStorage>();
                    var storagePassInfo = eventStorage.PassEventDisplayList.Find(x => x.passInfo.Code == lobbyIconData.PassID);

                    //있으면 보여준다.
                    if (storagePassInfo != null)
                    {
                        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
                        
                        GameObject buttonObj = Instantiate(this.subIconPrefab, transform);
                        LobbySubMenuButtonView buttonView = buttonObj.GetComponent<LobbySubMenuButtonView>();
                        LobbySubMenuButtonView.Params buttonViewParams = new LobbySubMenuButtonView.Params();
                        
                        buttonViewParams.lobbyIconData = lobbyIconData;
                        buttonViewParams.callback = (clickedCode) => { onClick?.Invoke(clickedCode, lobbyIconData); };
                        
                        var maxExp = storagePassInfo.passInfo.ExpPerLev;
                        var playerPassInfo = playerStorage.PlayerDto.pass;

                        if (lobbyIconData.TimerUseBool)
                        {
                            buttonViewParams.startAt = SBDataSheet.Instance
                                .PassInfo[storagePassInfo.passInfo.Code]
                                .DT_StartAt;
                            buttonViewParams.endAt = SBDataSheet.Instance
                                .PassInfo[storagePassInfo.passInfo.Code]
                                .DT_EndAt;
                        }

                        buttonView.UpdateGauge(
                            playerPassInfo.exp, 
                            maxExp
                        );
                        
                        buttonView.Refresh(buttonViewParams);
                    }
                }
                else
                {
                    GameObject buttonObj = Instantiate(this.subIconPrefab, transform);
                    LobbySubMenuButtonView buttonView = buttonObj.GetComponent<LobbySubMenuButtonView>();
                    LobbySubMenuButtonView.Params buttonViewParams = new LobbySubMenuButtonView.Params();
                    buttonViewParams.lobbyIconData = lobbyIconData;
                    buttonViewParams.callback = (clickedCode) => { onClick?.Invoke(clickedCode, lobbyIconData); };
                    buttonViewParams.timeFunc = () => { return SBTime.Instance.ServerTime; };
                    
                    buttonView.Refresh(buttonViewParams);
                }
            }
        }
    }
}