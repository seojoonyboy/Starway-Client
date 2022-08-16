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
        public void Refresh(Params p, Action<int> onClick)
        {
            foreach (LobbyIcon lobbyIconData in p.iconDatas)
            {
                GameObject buttonObj = Instantiate(this.subIconPrefab, transform);
                LobbySubMenuButtonView buttonView = buttonObj.GetComponent<LobbySubMenuButtonView>();
                LobbySubMenuButtonView.Params buttonViewParams = new LobbySubMenuButtonView.Params();
                buttonViewParams.lobbyIconData = lobbyIconData;
                buttonViewParams.callback = (clickedCode) => { onClick?.Invoke(clickedCode); };
                buttonViewParams.timeFunc = () => { return SBTime.Instance.ServerTime; };
                
                //timer 사용여부가 true이면 PassID가 부여되어 있을것임
                if (lobbyIconData.TimerUseBool)
                {
                    //int passID = lobbyIconData.PassID;
                    int passID = 1;
                    buttonViewParams.startAt = SBDataSheet.Instance.PassInfo[passID].DT_StartAt;
                    buttonViewParams.endAt = SBDataSheet.Instance.PassInfo[passID].DT_EndAt;
                }
                // buttonViewParams.endTime = lobbyIconData.
                buttonView.Refresh(buttonViewParams);

                //패스 아이콘인 경우
                if (lobbyIconData.LobbyIconType == 4)
                {
                    int assetPassID = lobbyIconData.PassID;
                    PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();


                    var maxExp = SBDataSheet.Instance.PassInfo[assetPassID].ExpPerLev;
                    var playerPassInfo = playerStorage.PlayerDto.pass;
                    //패스가 유효한 경우
                    if (playerPassInfo.code == assetPassID)
                    {
                        buttonView.UpdateGauge(
                            playerPassInfo.exp, 
                            maxExp
                        );
                    }
                }
            }
        }
    }
}