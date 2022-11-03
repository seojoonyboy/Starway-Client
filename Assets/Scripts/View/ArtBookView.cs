using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.presenter;
using com.snowballs.SWHJ.type;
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
        public enum EVENT
        {
            Special,
            Level,
        }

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

        [SerializeField] GameObject bottom;

        public GameObject Bottom
        {
            get
            {
                return this.bottom;
            }
        }

        [SerializeField] private DOTweenAnimation tree;


        [SerializeField] private Image background;

        [SerializeField] private SpriteMulti backgroundSprites;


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

        public void SetBackgdround(MagazineType type)
        {
            this.background.sprite = this.backgroundSprites.GetSprite((int)type - 1);
        }

        public void OnClickSpecial(GameObject go)
        {
            this.DoEvent(EVENT.Special, go);
            GameScene.Instance.RefreshMenuUI(false);
        }
        public void OnClickLevel(GameObject go)
        {
            this.DoEvent(EVENT.Level, go);
        }

    }
}
