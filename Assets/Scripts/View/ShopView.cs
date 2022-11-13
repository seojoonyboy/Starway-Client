using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Particle;
using com.snowballs.SWHJ.presenter;
using com.snowballs.SWHJ.view;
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
        
        private ToggleType currentToggleType;

        [SerializeField] private TMP_Text recommendTextOn, recommendTextOff;
        [SerializeField] private TMP_Text resourceTextOn, resourceTextOff;
        [SerializeField] private TMP_Text mileageTextOn, mileageTextOff;

        public void SetText(string recommendText, string resourceText, string mileageText)
        {
            this.recommendTextOff.text = this.recommendTextOn.text = recommendText;
            this.resourceTextOff.text = this.resourceTextOn.text = resourceText;
            this.mileageTextOff.text = this.mileageTextOn.text = mileageText;
        }

        public void OnClickRecommendPanelBtn()
        {
            CommonProcessController.PlayButtonSound();
            mileageHelp.SetActive(false);
            this._Toggle(ToggleType.Recommend);
            particle.Play();
            this.DoEvent(ToggleType.Recommend, this.recommendPanelBtn.gameObject);
            GameScene.Instance.GoodsView.Suggestion();
        }
        
        public void OnClickResourcePanelBtn()
        {
            CommonProcessController.PlayButtonSound();
            mileageHelp.SetActive(false);
            this._Toggle(ToggleType.Resource);
            particle2.Play();
            this.DoEvent(ToggleType.Resource, this.resourcePanelBtn.gameObject);
            GameScene.Instance.GoodsView.Resource();
        }

        public void OnClickMileagePanelBtn()
        {
            CommonProcessController.PlayButtonSound();
            mileageHelp.SetActive(true);
            this._Toggle(ToggleType.Mileage);
            particle3.Play();
            this.DoEvent(ToggleType.Mileage, this.mileageToggleBtn.gameObject);
        }

        public void _Toggle(ToggleType type)
        {
            if(this.currentToggleType == type) return;
            
            this.mileagePanelView.gameObject.SetActive(type == ToggleType.Mileage);
            this.resourcePanelView.gameObject.SetActive(type == ToggleType.Resource);
            this.recommendPanelView.gameObject.SetActive(type == ToggleType.Recommend);

           

            this.mileageToggleBtn.transform.Find("Off").gameObject.SetActive(type != ToggleType.Mileage);
            this.mileageToggleBtn.transform.Find("On").gameObject.SetActive(type == ToggleType.Mileage);

            this.resourcePanelBtn.transform.Find("Off").gameObject.SetActive(type != ToggleType.Resource);
            this.resourcePanelBtn.transform.Find("On").gameObject.SetActive(type == ToggleType.Resource);
            
            this.recommendPanelBtn.transform.Find("Off").gameObject.SetActive(type != ToggleType.Recommend);
            this.recommendPanelBtn.transform.Find("On").gameObject.SetActive(type == ToggleType.Recommend);
            
            switch (type)
            {
                case ToggleType.Mileage:
                    this.mileagePanelView.Refresh();
                    //MoveEffect.MoveXEffect(MoveEffect.MOVEXTYPE.CATRGORY,this.mileageToggleBtn.transform.Find("On").gameObject);
                    //MoveEffect.MoveXEffect(MoveEffect.MOVEXTYPE.ShopParticle, this.mileageToggleBtn.transform.Find("Image").gameObject);
                    break;
                case ToggleType.Recommend:
                    this.recommendPanelView.Refresh();
                    //MoveEffect.MoveXEffect(MoveEffect.MOVEXTYPE.CATRGORY, this.recommendPanelBtn.transform.Find("On").gameObject);
                    //MoveEffect.MoveXEffect(MoveEffect.MOVEXTYPE.ShopParticle, this.recommendPanelBtn.transform.Find("Image").gameObject);
                    break;
                case ToggleType.Resource:
                    this.resourcePanelView.Refresh();
                    //MoveEffect.MoveXEffect(MoveEffect.MOVEXTYPE.CATRGORY, this.resourcePanelBtn.transform.Find("On").gameObject);
                    //MoveEffect.MoveXEffect(MoveEffect.MOVEXTYPE.ShopParticle, this.resourcePanelBtn.transform.Find("Image").gameObject);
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
