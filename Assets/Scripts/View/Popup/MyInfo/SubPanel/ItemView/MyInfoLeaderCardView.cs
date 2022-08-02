using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.view;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.view
{
    public class MyInfoLeaderCardView : MonoBehaviour
    {
        [SerializeField] private RawImage mainImage;
        [SerializeField] private RawImage bgImage;
        public void Refresh(Parms parms)
        {
            if(parms.smallView == null) return;
            
            if(parms.smallView.artistPath != null)
                mainImage.SetTexture(parms.smallView.artistPath);
        }

        public class Parms
        {
            public CardSmallView.Params smallView;
        }
    }

}
