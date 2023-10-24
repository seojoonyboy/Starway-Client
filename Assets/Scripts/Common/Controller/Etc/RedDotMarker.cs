using System;
using System.Collections;
using System.Collections.Generic;
using Snowballs.Client.Ext.Event;
using UnityEngine;

namespace Snowballs.Client.Controller.Etc
{
    public class RedDotMarker : MonoBehaviour
    {
        [SerializeField] 
        private GameObject redDotObj;

        public string[] args;
        
        //reddot이 필요한 위치를 파일로 관리한다? [세이브 파일처럼...]
        //퍼즐로비 버튼에 레드닷이 필요한 경우 ( + 어떤 요소에 의해 레드닷 발생하는지 )
        
        //상황
        //Lobby -> MainButtons -> SelectLobby -> 팝업 상점 새롭게 생성된 이유로
        //Lobby -> MailButton -> 새로운 우편이 온 이유로
        
        //SceneController에서 씬 변화 감지한다.
        //Lobby 씬에 왔을 때, (혹은 Lobby 씬 딕셔너리 변화가 생겼을 때) 딕셔너리에 Lobby Key값의 Value가 있는지 확인한다.
        //Value가 존재하면, RedDotMarker 글로벌 이벤트를 발생시킨다.
        //MailButton에서 글로벌 이벤트를 감지하여 RedDot을 활성화 시킨다.
        
        //MailButton을 클릭하여 팝업을 활성화하면 딕셔너리에서
        //Lobby -> MailButton -> 새로운 우편 값을 제거한다. -> 파일로 저장한다.
        
        private void Awake()
        {
            BroadcastTunnel<string, string>.Add("Snowballs.Client.AddRedDot", OnAddRedDotEvent);
            BroadcastTunnel<string, string>.Add("Snowballs.Client.RemoveRedDot", OnRemoveRedDotEvent);
            BroadcastTunnel<string, string[]>.Add("Snowballs.Client.RefreshRedDot", OnRefresh);
        }

        private void Start()
        {
            this.OnRefresh();
        }

        public void OnRefresh()
        {
            if (RedDotRecorder.Instance.IsRedDotExist(args))
            {
                this.DoActive();
            }
            else
            {
                this.DoDeactive();
            }
        }

        public void OnRefresh(string[] args)
        {
            this.OnRefresh();
        }

        private void OnDisable()
        {
            BroadcastTunnel<string, string>.Remove("Snowballs.Client.AddRedDot", OnAddRedDotEvent);
            BroadcastTunnel<string, string>.Remove("Snowballs.Client.RemoveRedDot", OnRemoveRedDotEvent);
        }

        private void OnAddRedDotEvent(string arg)
        {
            
        }
        
        private void OnRemoveRedDotEvent(string arg)
        {
            
        }

        private void DoActive()
        {
            this.redDotObj.SetActive(true);
        }

        private void DoDeactive()
        {
            this.redDotObj.SetActive(false);
        }
    }
}
