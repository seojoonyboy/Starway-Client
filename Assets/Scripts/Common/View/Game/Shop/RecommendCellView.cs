using Assets.Scripts.Particle;
using BestHTTP.Extensions;
using Snowballs.Client.Scene;
using Snowballs.Client.Type;
using DG.Tweening;
using EnhancedUI.EnhancedScroller;
using System.Collections;
using TMPro;
using UnityEngine;
namespace Snowballs.Client.View
{
    public class RecommendCellView : EnhancedScrollerCellView
    {
        public delegate Params OnGetParamDelegate(RecommendCellView view, int dataIndex);
        OnGetParamDelegate onGetParamDelegate;

        public delegate void OnClickDelegate(RecommendCellView view, int dataIndex);
        OnClickDelegate onClickDelegate;

        public delegate void OnDetailDelegate(RecommendCellView view, int dataIndex);
        OnDetailDelegate onDetailDelegate;

        [SerializeField]
        private SubscriptionItemView subscriptionItem;

        [SerializeField]
        private PassPackageItemView passItem;


        [SerializeField]
        private PackageItemView packageItem;

        [SerializeField]
        private GameObject revokeObj;

        [SerializeField]
        private TMP_Text revoke;

        private int activeCount;

        
        public class Params
        {
            public RecommendProductType productType;

            public SubscriptionItemView.Params subscriptionParam;

            public PassPackageItemView.Params passParam;

            public PackageItemView.Params packageParam;

            public string revoke;
        }

        public enum EVENT
        {
            OnPackage,
        }
        
        public override void RefreshCellView()
        {
            if (this.onGetParamDelegate != null)
            {
                var param = this.onGetParamDelegate(this, this.dataIndex);
                
                this.StartEffect();

                switch (param.productType)
                {
                    case RecommendProductType.None:
                        this.subscriptionItem.gameObject.SetActive(false);
                        this.passItem.gameObject.SetActive(false);
                        this.packageItem.gameObject.SetActive(false);
                        this.revokeObj.gameObject.SetActive(true);
                        this.revoke.text = param.revoke;
                        break;

                    case RecommendProductType.Subscription:
                        this.subscriptionItem.gameObject.SetActive(true);
                        this.subscriptionItem.Refresh(param.subscriptionParam);
                        this.passItem.gameObject.SetActive(false);
                        this.packageItem.gameObject.SetActive(false);
                        this.revokeObj.gameObject.SetActive(false);
                        break;

                    case RecommendProductType.Pass:
                        this.passItem.gameObject.SetActive(true);
                        this.passItem.Refresh(param.passParam);
                        this.subscriptionItem.gameObject.SetActive(false);
                        this.packageItem.gameObject.SetActive(false);
                        this.revokeObj.gameObject.SetActive(false);
                        break;

                    case RecommendProductType.Package:
                        this.packageItem.gameObject.SetActive(true);
                        this.packageItem.Refresh(param.packageParam);
                        this.subscriptionItem.gameObject.SetActive(false);
                        this.passItem.gameObject.SetActive(false);
                        this.revokeObj.gameObject.SetActive(false);
                        break;
                }
            }
        }

        bool isInstantiate;

        IEnumerator WaitEffect()
        {
            yield return null;
            var obj = this.gameObject;
            MoveEffect.ShopEffect(MoveEffect.MOVETYPE.Shop, obj, obj.name,(() =>
            {
                if (obj.name.ToInt32() == this.activeCount)
                {
                    ShopScene.effectCheck = true;
                }
            }));
        }

        private void StartEffect()
        {
            var name = this.gameObject.name.ToInt32();
            
            DOTween.Rewind("Shop");
                
            var isEffect = this.activeCount == 0 || name < this.activeCount + 1;
            
            if((isEffect && !ShopScene.effectCheck))
                StartCoroutine(WaitEffect());
        }

        public void SetData(OnGetParamDelegate onGetParamDelegate, OnClickDelegate onClickDelegate, OnDetailDelegate onDetailDelegate,int liveCount = 0)
        {
            if (this.isInstantiate)
            {
                this.activeCount = liveCount;
                this.RefreshCellView();
                return;
            }

            this.onGetParamDelegate = onGetParamDelegate;
            this.onClickDelegate = onClickDelegate;
            this.onDetailDelegate = onDetailDelegate;
            this.activeCount = liveCount;

            this.isInstantiate = true;
            this.RefreshCellView();
        }


        public void OnClickItem(GameObject go)
        {
            if (this.onClickDelegate != null)
            {
                this.onClickDelegate(this, this.dataIndex);
            }
        }

        public void OnClickDetailItem(GameObject go)
        {
            if (this.onDetailDelegate != null)
            {
                this.onDetailDelegate(this, this.dataIndex);
            }
        }
    }
}
