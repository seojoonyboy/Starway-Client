using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

namespace com.snowballs.SWHJ.client.view
{
    public class LoadingIndicator : View
    {
        [SerializeField] float rotateSpeed = 5;

        [SerializeField] private GameObject loadingGaugeObj;
      
        static LoadingIndicator instance;


        float rotate;

        void Awake()
        {
            if (LoadingIndicator.instance == null)
            {
                LoadingIndicator.instance = this;
                LoadingIndicator.instance.InActive();
            }
        }

        public static void Show()
        {
            if(LoadingIndicator.instance != null)
            {
                LoadingIndicator.instance.Active();
            }
        }
        public static void Hide()
        {
            if (LoadingIndicator.instance != null)
            {
                LoadingIndicator.instance.InActive();
            }
        }

        public static bool IsShow
        {
            get
            {
                if (LoadingIndicator.instance != null)
                {
                    if (LoadingIndicator.instance.gameObject.activeInHierarchy)
                        return true;
                }

                return false;
            }
        }
        // Test
        public static bool ActiveCheck()
        {
            return LoadingIndicator.instance.gameObject.activeSelf;
        }

        private void FixedUpdate()
        {
            if (this.gameObject.activeInHierarchy)
            {
                this.rotate += this.rotateSpeed;
                if (this.rotate > 360)
                    this.rotate -= 360;

                Quaternion rot = Quaternion.identity;
                rot.eulerAngles = new Vector3(0, 0, this.rotate);
                this.loadingGaugeObj.transform.rotation = Quaternion.Slerp(this.loadingGaugeObj.transform.rotation, rot, 1);
            }
        }


        public void Active()
        {
            this.gameObject.SetActive(true);
            
            /*LoadingIndicator.instance.loadingGaugeObj.transform.DORotate(
                new Vector3(0, 0, 360),
                1.0f,
                RotateMode.FastBeyond360
            ).SetEase(Ease.Linear).SetLoops(-1);*/
        }

        public void InActive()
        {
            this.gameObject.SetActive(false);
        //    LoadingIndicator.instance.loadingGaugeObj.transform.DOKill();
        }

        
    }
}
