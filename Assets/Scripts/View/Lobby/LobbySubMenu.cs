using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.Ext.Event;
using com.snowballs.SWHJ.presenter;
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
            public LobbyView lobbyView;
            public List<LobbyIcon> iconDatas;
        }

        private Action<int> onClick;
        private LobbyView lobbyView;
        public void Refresh(Params p, Action<int, LobbyIcon> onClick)
        {
            foreach (Transform tf in transform)
            {
                p.lobbyView.lobbyIconObjs.Remove(tf.gameObject);
                Destroy(tf.gameObject);
            }
            
            this.lobbyView = p.lobbyView;
            
            foreach (LobbyIcon lobbyIconData in p.iconDatas)
            {
                LobbySubMenuButtonView.Params buttonViewParams = new LobbySubMenuButtonView.Params();
                GameObject buttonObj = Instantiate(this.subIconPrefab, transform);
                p.lobbyView.lobbyIconObjs.Add(buttonObj);
                
                LobbySubMenuButtonView buttonView = buttonObj.GetComponent<LobbySubMenuButtonView>();
                
                PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

                buttonView.RemoveListener();
                
                //패스 아이콘인 경우
                if (lobbyIconData.LobbyIconType == 4)
                {
                    this.lobbyView.SetPassResource(lobbyIconData.PassID, buttonObj);
                    
                    var playerPassInfo = playerStorage.PlayerDto.pass;
                    
                    //해당 아이콘에 대한 패스 정보가 Storage에 있는지 확인
                    EventStorage eventStorage = GameStorage.Instance.GetStorage<EventStorage>();
                    var storagePassInfo = eventStorage.PassEventDisplayList.Find(x => x.passInfo.Code == lobbyIconData.PassID);

                    //있으면 보여준다.
                    if (storagePassInfo != null)
                    {
                        var maxExp = storagePassInfo.passInfo.ExpPerLev;
                        // var playerPassInfo = playerStorage.PlayerDto.pass;

                        if (lobbyIconData.TimerUseBool)
                        {
                            buttonViewParams.startAt = SBDataSheet.Instance
                                .PassInfo[storagePassInfo.passInfo.Code]
                                .DT_StartAt;
                            buttonViewParams.endAt = SBDataSheet.Instance
                                .PassInfo[storagePassInfo.passInfo.Code]
                                .DT_EndAt;
                        }


                        buttonViewParams.maxGaugeValue = maxExp;
                        
                        IngameEventStackStorage ingameEventStackStorage =
                            GameStorage.Instance.GetStorage<IngameEventStackStorage>();
                        
                        var peekEvent = ingameEventStackStorage.GetEvent(IngameEventStackStorage.EventType.PassChange) 
                            as IngameEventStackStorage.PassStateChangeEventInfo;

                        if (peekEvent != null)
                        {
                            buttonView.UpdateGauge(
                                peekEvent.prevPassDto.exp, 
                                buttonViewParams.maxGaugeValue
                            );
                        }
                        else
                        {
                            buttonView.UpdateGauge(
                                playerPassInfo.exp, 
                                maxExp
                            );
                        }

                        int receivableCount = eventStorage.GetPassUnReceivedRewardCount(lobbyIconData.PassID);
                        if(receivableCount == 0) buttonView.DeActiveNewMark();
                        else buttonView.ActiveNewMark(receivableCount);
                    }
                }

                buttonViewParams.lobbyIconData = lobbyIconData;
                buttonViewParams.callback = (clickedCode) => { onClick?.Invoke(clickedCode, lobbyIconData); };
                buttonViewParams.timeFunc = () => { return SBTime.Instance.ServerTime; };
                buttonView.Refresh(buttonViewParams);

                

                // 우편함일경우
                if (lobbyIconData.LobbyIconType == 2)
                {
                    buttonView.AddListener();

                    if (GameStorage.MailBoxStorage.UnreadMailBoxCount > 0 && GameStorage.MailBoxStorage.UnreadMailBoxCount > GameStorage.MailBoxStorage.LastMailBoxCount)
                    {                        
                        buttonView.ActiveNewMarkWithNoNumber();
                        if (GameScene.Instance != null)
                        {
                            GameScene.Instance._newMark.gameObject.SetActive(true);
                        }
                    }
                    else
                    {
                        if (GameStorage.ADStorage.IsEnable(type.ADType.Message))
                        {
                            var now = SBTime.Instance.ServerTime;

                            if (GameStorage.MailBoxStorage.MessageADViewDate.Year != now.Year && GameStorage.MailBoxStorage.MessageADViewDate.Month != now.Month && GameStorage.MailBoxStorage.MessageADViewDate.Day != now.Day)
                            {                                
                                buttonView.ActiveNewMarkWithNoNumber();
                                if (GameScene.Instance != null)
                                {
                                    GameScene.Instance._newMark.gameObject.SetActive(true);
                                }
                            }
                            else
                            {
                                buttonView.DeActiveNewMark();
                                if (GameScene.Instance != null)
                                {
                                    GameScene.Instance._newMark.gameObject.SetActive(false);
                                }
                            }
                        }
                        else
                        {
                            buttonView.DeActiveNewMark();
                            if (GameScene.Instance != null)
                            {
                                GameScene.Instance._newMark.gameObject.SetActive(false);
                            }
                        }
                    }
                }

                //일일출석
                if (lobbyIconData.LobbyIconType == 3)
                {
                    buttonView.AddListener();
                    
                    int dailyEventCode = lobbyIconData.DaillyBonusID;
                    EventStorage eventStorage = GameStorage.Instance.GetStorage<EventStorage>();
                    var eventData = eventStorage.GetDailyEventData(dailyEventCode);
                    if (eventData != null)
                    {
                        if (eventData.dailyDto.todayReceivedReward == 0)
                        {
                            BroadcastTunnel<string, int>
                                .Notify("com.snowballs.SWHJ.OnNewMark", buttonView.lobbyIconData.Code);
                        }
                        else
                        {
                            BroadcastTunnel<string, int>
                                .Notify("com.snowballs.SWHJ.OffNewMark", buttonView.lobbyIconData.Code);
                        }
                    }
                }
            }
        }
    }
}