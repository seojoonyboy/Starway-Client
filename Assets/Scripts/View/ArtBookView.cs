using com.snowballs.SWHJ.view;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class ArtBookView : View
    {

        [SerializeField] private ArtBookMainView artBookMainView;

        public ArtBookMainView ArtBookMainView { get { return this.artBookMainView; } }



        [SerializeField] private ArtBookEnjoyView artBookEnjoyView;

        public ArtBookEnjoyView ArtBookEnjoyView { get { return this.artBookEnjoyView; } }

        [SerializeField] private ArtBookAllView artBookAllView;

        public ArtBookAllView ArtBookAllView { get { return this.artBookAllView; } }

        [SerializeField] GameObject top;

        public GameObject Top
        {
            get
            {
                return this.top;
            }
        }
        [SerializeField] private DOTweenAnimation tree;



        /*[SerializeField] private ArtBookScrollView scrollerView;

        public ArtBookScrollView ScrollerView
        {
            get
            {
                return this.scrollerView;
            }
        }*/

        public override void Refresh()
        {
         
        }

        public void OnDragBegin()
        {
            this.tree.DORewind();
            this.tree.DOPlay();
        }

      /*  public void OnClickEnjoyClose(GameObject go)
        {
            this.DoEvent(EVENT.EnjoycClose, go);
        }*/
    }
}
