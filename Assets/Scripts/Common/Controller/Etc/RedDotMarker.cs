using Snowballs.Client.Ext.Event;
using Snowballs.Client.Model;
using Snowballs.Client.Scene;
using UnityEngine;

namespace Snowballs.Client.Controller.Etc
{
    public class RedDotMarker : MonoBehaviour
    {
        public GameObject redDotObj;
        
        private Param _param;
        
        public class Param
        {
            public GameObject lobbyIconObj;
            public int lobbyIconType;
            
            public Condition condition;

            public RedDotMarker redDotMarker;
            
            public Param(GameObject lobbyIconObj, int lobbyIconType, Condition condition)
            {
                this.lobbyIconObj = lobbyIconObj;
                this.lobbyIconType = lobbyIconType;
                this.condition = condition;
            }
        }
        
        public delegate void Condition(Param p);
        private Condition _condition;
        public void RegisterConditionListener(Param p)
        {
            this._param = p;
            this._param.redDotMarker = this;
            this._condition = p.condition;
        }

        public void RemoveConditionListener(Condition condition)
        {
            this._condition -= condition;
        }
        
        private void Awake()
        {
            BroadcastTunnel<string, int>.Add("Snowballs.Client.RefreshRedDot", OnRefresh);
        }

        public void OnRefresh(int arg)
        {
            this._condition?.Invoke(this._param);
            
            //홈 버튼 레드닷 갱신
            GameScene.Instance.UpdateHomeButtonNewMark();
        }

        private void OnDisable()
        {
            this._condition = null;
            BroadcastTunnel<string, int>.Remove("Snowballs.Client.RefreshRedDot", OnRefresh);
        }

        public void ActiveRedDotMarker()
        {
            this.redDotObj.SetActive(true);
        }

        public void DeactiveRedDotMarker()
        {
            this.redDotObj.SetActive(false);
        }
    }
}
