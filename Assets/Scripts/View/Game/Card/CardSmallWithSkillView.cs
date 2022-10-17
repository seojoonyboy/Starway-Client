using System;
using System.Collections;
using System.Collections.Generic;
using Snowballs.Sheets;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class CardSmallWithSkillView : CardView
    {
        [SerializeField] 
        private RawImage skillIcon;

        [SerializeField] private Button buttonComp;
        public Button ButtonComp => this.buttonComp;
        
        private Action<Params> onClick;
        private int? skillCode;

        [SerializeField] private Color deActiveColor;
        private Params _params;
        
        private GameObject hitPrefab;
        private GameObject tailPrefab;
        private GameObject flashPrefab;

        [SerializeField] private Texture2D defaultBg;
        public new class Params
        {
            public int? skillCode;
            
            public GameObject hitPrefab;
            public GameObject tailPrefab;
            public GameObject flashPrefab;
            
            public Texture2D skillIconTexture;
            
            public Action<Params> onClick;
            public Transform cardTransform;
        }

        public void Refresh(Params p)
        {
            base.OnRefresh();

            this._params = p;
            this.onClick = p.onClick;
            this.skillCode = p.skillCode;
            this.skillIcon.texture = p.skillIconTexture;

            if ((!this.background.gameObject.activeSelf))
            {
                this.background.gameObject.SetActive(true);
                this.background.texture = this.defaultBg;
            }
            
            this.buttonComp.onClick.AddListener(() =>
            {
                this.onClick?.Invoke(this._params);
            });
        }

        public void SetEmptySlot()
        {
            this.artist.enabled = false;
            this.backgroundSub.enabled = false;
            this.decoration.enabled = false;
            this.LT.enabled = false;
            this.RT.enabled = false;
            this.LB.enabled = false;
            this.RB.enabled = false;
            this.skillIcon.enabled = false;
            
            this.background.gameObject.SetActive(true);
            this.background.texture = this.defaultBg;
        }

        public void Reset()
        {
            this.artist.enabled = true;
            this.backgroundSub.enabled = true;
            this.decoration.enabled = true;
            this.LT.enabled = true;
            this.RT.enabled = true;
            this.LB.enabled = true;
            this.RB.enabled = true;
            this.skillIcon.enabled = true;
            
            this.background.gameObject.SetActive(true);
            this.background.texture = this.defaultBg;
        }

        public void OnClick()
        {
            if(this.skillCode.HasValue)
                this.onClick?.Invoke(_params);
        }
    }
}
