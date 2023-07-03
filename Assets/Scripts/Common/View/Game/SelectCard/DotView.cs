using com.snowballs.SWHJ.client.view;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.view
{
    public class DotView : View
    {

        [SerializeField] private GameObject on;
        [SerializeField] private GameObject off;


        public void RefreshDot(bool isOn)
        {
            if(isOn)
            {
                this.on.SetActive(true);
                this.off.SetActive(false);
            }
            else
            {
                this.on.SetActive(false);
                this.off.SetActive(true);
            }
        }
    }
}
