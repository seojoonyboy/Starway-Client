using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.Ext.Event;
using com.snowballs.SWHJ.presenter;
using com.snowballs.SWHJ.type;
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

                switch ((LobbyIconType)lobbyIconData.LobbyIconType)
                {
                    // 일일 출석인 경우.
                    case LobbyIconType.Attendance:
#region Attendance
                        ButtonViewRefresh();

                        buttonView.AddListener();

                        int dailyEventCode = lobbyIconData.DaillyBonusID;
                        EventStorage storage = GameStorage.Instance.GetStorage<EventStorage>();
                        var eventData = storage.GetDailyEventData(dailyEventCode);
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
#endregion
                        break;

                    //패스 아이콘인 경우
                    case LobbyIconType.Pass:
#region Pass
                        this.lobbyView.SetPassResource(lobbyIconData.PassID, buttonObj);

                        var playerPassInfo = playerStorage.PlayerSubDto.pass;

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
                            if (receivableCount == 0) buttonView.DeActiveNewMark();
                            else buttonView.ActiveNewMark(receivableCount);
                        }

                        ButtonViewRefresh();
#endregion
                        break;
#region Mission
                    // 미션 아이콘인 경우.
                    case LobbyIconType.NormalMission:
                        if ((GameStorage.MissionStorage.DailyMissionData != null && GameStorage.MissionStorage.DailyMissionData.MissionInfoSheetData != null) ||
                            (GameStorage.MissionStorage.WeeklyMissionData != null && GameStorage.MissionStorage.WeeklyMissionData.MissionInfoSheetData != null))
                        {
                            ButtonViewRefresh();

                            buttonView.AddListener();

                            int missionCompleteCount = GameStorage.MissionStorage.RewardableNormalMissionCount;
                            if (missionCompleteCount == 0)
                            {
                                buttonView.DeActiveNewMark();
                            }
                            else
                            {
                                buttonView.ActiveNewMark(missionCompleteCount);
                            }
                        }
                        break;

                    // 이벤트 미션 아이콘인 경우.
                    case LobbyIconType.EventMission:
                        if (GameStorage.MissionStorage.EventMissionDisplayList != null && GameStorage.MissionStorage.EventMissionDisplayList.Count > 0)
                        {
                            ButtonViewRefresh();

                            buttonView.AddListener();

                            int eventMissionCompleteCount = GameStorage.MissionStorage.RewardableEventMissionCount;
                            if (eventMissionCompleteCount == 0)
                            {
                                buttonView.DeActiveNewMark();
                            }
                            else
                            {
                                buttonView.ActiveNewMark(eventMissionCompleteCount);
                            }
                        }
                        break;
#endregion
                    default:
                        ButtonViewRefresh();
                        break;
                }


                void ButtonViewRefresh()
                {
                    buttonViewParams.lobbyIconData = lobbyIconData;
                    buttonViewParams.callback = (clickedCode) => { onClick?.Invoke(clickedCode, lobbyIconData); };
                    buttonViewParams.timeFunc = () => { return SBTime.Instance.ServerTime; };
                    buttonView.Refresh(buttonViewParams);
                }

                //Note. SWAT의 경우 우편함이 상단 UI로 빠짐
                // 우편함일경우
                // if (lobbyIconData.LobbyIconType == 2)
                // {
                //     buttonView.AddListener();
                //
                //     if (GameStorage.MailBoxStorage.UnreadMailBoxCount > 0 && GameStorage.MailBoxStorage.UnreadMailBoxCount > GameStorage.MailBoxStorage.LastMailBoxCount)
                //     {                        
                //         buttonView.ActiveNewMarkWithNoNumber();                                        
                //     }
                //     else
                //     {
                //         if (GameStorage.ADStorage.IsEnable(type.ADType.Message))
                //         {
                //             var now = SBTime.Instance.ServerTime;
                //
                //             if (GameStorage.MailBoxStorage.MessageADViewDate.Year != now.Year && GameStorage.MailBoxStorage.MessageADViewDate.Month != now.Month && GameStorage.MailBoxStorage.MessageADViewDate.Day != now.Day)
                //             {                                
                //                 buttonView.ActiveNewMarkWithNoNumber();                                
                //             }
                //             else
                //             {
                //                 buttonView.DeActiveNewMark();                                                                
                //             }
                //         }
                //         else
                //         {
                //             buttonView.DeActiveNewMark();                            
                //         }
                //     }
                // }
            }
        }
    }
}