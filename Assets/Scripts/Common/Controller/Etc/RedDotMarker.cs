using Snowballs.Client.Ext.Event;
using Unity.VisualScripting;
using UnityEngine;

namespace Snowballs.Client.Controller.Etc
{
    public class RedDotMarker : MonoBehaviour
    {
        public GameObject redDotObj;
        public GameObject innerNew;

        public string[] args;
        
        private void Awake()
        {
            BroadcastTunnel<string, string[]>.Add("Snowballs.Client.RefreshRedDot", OnRefresh);
        }

        private void OnEnable()
        {
            SBDebug.Log("RedDotMarker from : " + transform.name);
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
            BroadcastTunnel<string, string[]>.Remove("Snowballs.Client.RefreshRedDot", OnRefresh);
        }

        private void OnAddRedDotEvent(string[] args)
        {
            this.OnRefresh();
        }
        
        private void OnRemoveRedDotEvent(string[] args)
        {
            this.OnRefresh();
        }

        private void DoActive()
        {
            if(this.redDotObj == null) return;
            this.redDotObj.SetActive(true);
            if(this.innerNew != null)
            this.innerNew.SetActive(true);
        }

        private void DoDeactive()
        {
            if(this.redDotObj == null) return;
            this.redDotObj.SetActive(false);
            if (this.innerNew != null)
            this.innerNew.SetActive(false);
        }
    }
}
