using Snowballs.Client.Ext.Event;
using UnityEngine;

namespace Snowballs.Client.Controller.Etc
{
    public class RedDotMarker : MonoBehaviour
    {
        [SerializeField] 
        private GameObject redDotObj;

        public string[] args;
        
        private void Awake()
        {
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
            this.redDotObj.SetActive(true);
        }

        private void DoDeactive()
        {
            this.redDotObj.SetActive(false);
        }
    }
}
