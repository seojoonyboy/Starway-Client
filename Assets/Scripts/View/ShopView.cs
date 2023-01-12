using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Particle;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.presenter;
using com.snowballs.SWHJ.view;
using DG.Tweening;
using EnhancedUI.EnhancedScroller;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class ShopView : View
    {
        [SerializeField] private ShopMileagePanelView mileagePanelView;
        public ParticleSystem particle;
        public ParticleSystem particle2;
        public ParticleSystem particle3;
        [SerializeField] GameObject mileageHelp;

        [SerializeField] private ScrollRect resourceScroll;
        [SerializeField] private ScrollRect mileageScroll;
        
        public static bool effectCheck = false;

        // 오직 상점에서만 효과를 나타내기 위한 변수
        public static bool shopCheck = false;

        public static bool recommendCheck = true;
        public static bool mileageCheck = true;
        public static bool goldDiaCheck = true;

        public ShopMileagePanelView MileagePanelView
        {
            get
            {
                return this.mileagePanelView;
            }
        }

        [SerializeField] private ShopResourcePanelView resourcePanelView;
        public ShopResourcePanelView ResourcePanelView
        {
            get
            {
                return this.resourcePanelView;
            }
        }


        [SerializeField] private ShopRecommendPanelView recommendPanelView;
        public ShopRecommendPanelView RecommendPanelView
        {
            get
            {
                return this.recommendPanelView;
            }
        }

        [SerializeField] private Button mileageToggleBtn, resourcePanelBtn, recommendPanelBtn;
        public Button RecommendPanelBtn
        {
            get
            {
                return this.recommendPanelBtn;
            }
        }

        private ToggleType currentToggleType;

        public ToggleType GetCurrentToggleType
        {
            get
            {
                return this.currentToggleType;
            }
        }
        
        [SerializeField] private TMP_Text recommendTextOn, recommendTextOff;
        [SerializeField] private TMP_Text resourceTextOn, resourceTextOff;
        [SerializeField] private TMP_Text mileageTextOn, mileageTextOff;
        [SerializeField] private GameObject toggleBar;

        private void Update()
        {
            
        }

        public void SetText(string recommendText, string resourceText, string mileageText)
        {
            this.recommendTextOff.text = this.recommendTextOn.text = recommendText;
            this.resourceTextOff.text = this.resourceTextOn.text = resourceText;
            this.mileageTextOff.text = this.mileageTextOn.text = mileageText;
        }

        public void OnClickRecommendPanelBtn()
        {
            mileageCheck = true;
            goldDiaCheck = true;
            if (recommendCheck)
            {
                CommonProcessController.PlayButtonSound();
                effectCheck = false;
                mileageHelp.SetActive(false);
                this._Toggle(ToggleType.Recommend);
                this.DoEvent(ToggleType.Recommend, this.recommendPanelBtn.gameObject);
            }
            recommendCheck = false;
        }
        

        public void OnClickResourcePanelBtn()
        {
            mileageCheck = true;
            recommendCheck = true;
            if (goldDiaCheck)
            {
                CommonProcessController.PlayButtonSound();
                resourceScroll.verticalNormalizedPosition = 1;
                shopCheck = true;
                mileageHelp.SetActive(false);
                this._Toggle(ToggleType.Resource);
                this.DoEvent(ToggleType.Resource, this.resourcePanelBtn.gameObject);
            }
            goldDiaCheck = false;
        }

        public void OnClickMileagePanelBtn()
        {
            goldDiaCheck = true;
            recommendCheck = true;
            if (mileageCheck)
            {
                CommonProcessController.PlayButtonSound();
                mileageScroll.verticalNormalizedPosition = 1;
                shopCheck = true;
                mileageHelp.SetActive(true);
                this._Toggle(ToggleType.Mileage);
                this.DoEvent(ToggleType.Mileage, this.mileageToggleBtn.gameObject);
            }
            mileageCheck = false;
        }

        public void _Toggle(ToggleType type)
        {
            if(this.currentToggleType == type) return;
            
            this.mileagePanelView.gameObject.SetActive(type == ToggleType.Mileage);
            this.resourcePanelView.gameObject.SetActive(type == ToggleType.Resource);
            this.recommendPanelView.gameObject.SetActive(type == ToggleType.Recommend);

           
            switch(type)
            {
                case ToggleType.Mileage:
                    this.toggleBar.transform.Find("On").transform.DOLocalMove(new Vector3(390, 0, 0), 0.5f).SetEase(Ease.OutCubic);
                    break;
                case ToggleType.Resource:
                    this.toggleBar.transform.Find("On").transform.DOLocalMove(new Vector3(0, 0, 0), 0.5f).SetEase(Ease.OutCubic);
                    break;
                case ToggleType.Recommend:
                    this.toggleBar.transform.Find("On").transform.DOLocalMove(new Vector3(-390, 0, 0), 0.5f).SetEase(Ease.OutCubic);
                    break;
            }
            
            this.mileageToggleBtn.transform.Find("Off").gameObject.SetActive(type != ToggleType.Mileage);
            this.resourcePanelBtn.transform.Find("Off").gameObject.SetActive(type != ToggleType.Resource);
            this.recommendPanelBtn.transform.Find("Off").gameObject.SetActive(type != ToggleType.Recommend);

            this.mileageToggleBtn.transform.Find("OnText").gameObject.SetActive(type == ToggleType.Mileage);
            this.resourcePanelBtn.transform.Find("OnText").gameObject.SetActive(type == ToggleType.Resource);
            this.recommendPanelBtn.transform.Find("OnText").gameObject.SetActive(type == ToggleType.Recommend);


            switch (type)
            {
                case ToggleType.Mileage:
                    this.mileagePanelView.Refresh();
                    break;
                case ToggleType.Recommend:
                    this.recommendPanelView.Refresh();
                    break;
                case ToggleType.Resource:
                    this.resourcePanelView.Refresh();
                    break;
            }
            
            this.currentToggleType = type;
        }
        
        public enum ToggleType
        {
            Recommend,
            Resource,
            Mileage
        }
        
        public enum EVENT
        {

        }

        public override void Refresh()
        {
         
        }
    }
}
