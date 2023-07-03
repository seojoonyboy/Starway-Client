using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class CardSmallView : CardView
    {
        new public class Params : CardView.Params
        {
            //public int index;
        }

        //[SerializeField] private Text Index;

        public void OnRefresh(Params p)
        {
            base.OnRefresh();
        }
    }
}

