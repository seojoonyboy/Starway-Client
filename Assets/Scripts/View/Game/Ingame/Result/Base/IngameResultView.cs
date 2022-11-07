using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view.ingame
{
    public class IngameResultView : View
    {
        [SerializeField] private Button screenButton;
        
        public virtual void Open(){ }
        public virtual void Skip(){ }

        public virtual void OnClickToExit() { }
    }
}
