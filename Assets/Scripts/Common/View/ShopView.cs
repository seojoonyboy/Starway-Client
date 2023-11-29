using System.Collections.Generic;
using Snowballs.Client.View;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Snowballs.Client.View
{
    public class ShopView : View
    {
        [SerializeField] private ShopMileagePanelView mileagePanelView;
        
        [SerializeField] private GameObject mileageHelp;
        public GameObject MileageHelp => this.mileageHelp;
        
        [SerializeField] private ScrollRect resourceScroll;
        public ScrollRect ResourceScroll => this.resourceScroll;
        
        [SerializeField] private ScrollRect mileageScroll;
        public ScrollRect MileageScroll => this.mileageScroll;
        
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
        
        [SerializeField] private GameObject toggleBar;                  //SWAT
        [SerializeField] private List<GameObject> bar;                  //SWEB

        public void SetText(string recommendText, string resourceText, string mileageText)
        {
            this.recommendTextOff.text = this.recommendTextOn.text = recommendText;
            this.resourceTextOff.text = this.resourceTextOn.text = resourceText;
            this.mileageTextOff.text = this.mileageTextOn.text = mileageText;
        }
        public void OnClickRecommendPanelBtn()
        {
            this.DoEvent(ToggleType.Recommend, this.recommendPanelBtn.gameObject);
        }
        
        public void OnClickResourcePanelBtn()
        {
            this.DoEvent(ToggleType.Resource, this.resourcePanelBtn.gameObject);
        }

        public void OnClickMileagePanelBtn()
        {
            this.DoEvent(ToggleType.Mileage, this.mileageToggleBtn.gameObject);
        }

        private void TurnOffList()
        {
            foreach (var barObj in bar)
            {
                barObj.SetActive(false);
            }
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
                    switch (CommonProcessController.GetNameString())
                    {
                        case CommonProcessController.KWONEUNBIINFO:
                        case CommonProcessController.IKONINFO: 
                            TurnOffList();
                            bar[0].SetActive(true);
                            break;
                        
                        default:
                            this.toggleBar.transform.Find("On").transform
                                .DOLocalMove(new Vector3(390, 0, 0), 0.5f).SetEase(Ease.OutCubic);
                            break;
                    }
                    break;
                case ToggleType.Resource:
                    switch (CommonProcessController.GetNameString())
                    {
                        case CommonProcessController.KWONEUNBIINFO:
                        case CommonProcessController.IKONINFO: 
                            TurnOffList();
                            bar[1].SetActive(true);
                            break;
                        
                        default:
                            this.toggleBar.transform.Find("On").transform
                                .DOLocalMove(new Vector3(0, 0, 0), 0.5f).SetEase(Ease.OutCubic);
                            break;
                    }
                    break;
                case ToggleType.Recommend:
                    switch (CommonProcessController.GetNameString())
                    {
                        case CommonProcessController.KWONEUNBIINFO:
                        case CommonProcessController.IKONINFO: 
                            TurnOffList();
                            bar[2].SetActive(true);
                            break;
                        
                        default:
                            this.toggleBar.transform.Find("On").transform
                                .DOLocalMove(new Vector3(-390, 0, 0), 0.5f).SetEase(Ease.OutCubic);
                            break;
                    }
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
        
        public override void Refresh()
        {
         
        }
    }
}
