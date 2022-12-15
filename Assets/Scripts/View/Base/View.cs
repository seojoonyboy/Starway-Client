using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Popup;

namespace com.snowballs.SWHJ.client.view
{
    //Event 처리 관련
    public partial class View : MonoBehaviour
    {

        public Dictionary<int, Action<int, object>> Events { set; get; }

        public void DoEvent<T>(T key, object go = null)
        {
            if (null != this.Events)
            {
                Action<int, object> action;
                int keyi = key.GetHashCode();
                if (this.Events.TryGetValue(keyi, out action))
                {
                    if (null != action)
                        action(keyi, go);
                }
            }
        }

        public void BindEvent<T>(T key, Action<int, object> action)
        {
            if (null == this.Events)
                this.Events = new Dictionary<int, Action<int, object>>();

            this.Events.Add(key.GetHashCode(), action);
        }

        public bool RemoveEvent<T>(T key)
        {
            if (null == this.Events)
                return false;

            bool ret = this.Events.Remove(key.GetHashCode());

            if (0 == this.Events.Count)
                this.Events = null;

            return ret;
        }
    }

    //etc
    public partial class View : MonoBehaviour
    {
        //새로운 구현 추가...
        public ManageParams viewBuffer;
        public void Awake()
        {
            this.viewBuffer = new ManageParams();
        }

        public virtual void Refresh() { }
    }    
}
