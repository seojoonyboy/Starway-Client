using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

using System.Diagnostics;
using System.Linq;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Unity.VisualScripting;
using UnityEngine.UI;
using Debug = UnityEngine.Debug;
using Random = UnityEngine.Random;

namespace com.snowballs.SWHJ.client.view
{
    public class LoadingIndicator : View
    {
        [SerializeField] float rotateSpeed = 5;

        [SerializeField] private GameObject loadingGaugeObj;
        [SerializeField] private Image portraitImage;
        public Image PortraitImage => this.portraitImage;
      
        public static LoadingIndicator instance;

        static Stopwatch sw;

        [SerializeField] private float _survivalTime=0;
        public float survivalTime
        {
            get
            {
                return this._survivalTime;
            }
        }
        
        private Dictionary<int, Texture2D> loadingIndicatorPortraitDict;


        float rotate;

        void Awake()
        {
            sw = new Stopwatch();
          
            if (LoadingIndicator.instance == null)
            {
                LoadingIndicator.instance = this;
                LoadingIndicator.instance.InActive();
            }
        }

        public void InitPortraitDict()
        {
            if(SBDataSheet.Instance.IndicatorInfoSon == null) return;
            
            this.loadingIndicatorPortraitDict = new Dictionary<int, Texture2D>();

            var indicatorInfoSons = SBDataSheet.Instance.IndicatorInfoSon.Values;
            int index = 0;
            foreach (IndicatorInfoSon indicatorInfoSon in indicatorInfoSons)
            {
                string texturePath = LocaleController.GetIndicatorInfoLocalePath(indicatorInfoSon);
                WWWFile.DownloadPath downloadPath =
                    new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, String.Empty, texturePath);

                var copyIndex = index;
                TextureController.GetTexture(downloadPath, false, (isSuccess, texture) =>
                {
                    if(isSuccess)
                        this.loadingIndicatorPortraitDict.Add(copyIndex, texture);
                });

                index++;
            }
        }

        public Texture2D GetRandomPortraitTexture()
        {
            if (this.loadingIndicatorPortraitDict == null) return null;
            
            int rndIndex = Random.Range(0, this.loadingIndicatorPortraitDict.Count - 1);
            return this.loadingIndicatorPortraitDict[rndIndex];
        }

        public static void Show()
        {
            if(LoadingIndicator.instance != null)
            {
                sw.Reset();

                var targetTexture = LoadingIndicator.instance.GetRandomPortraitTexture();
                if (targetTexture != null)
                {
                    LoadingIndicator.instance.portraitImage.sprite = Sprite.Create(
                        targetTexture,
                        new Rect(0.0f, 0.0f, targetTexture.width, targetTexture.height),
                        new Vector2(0.5f, 0.5f)
                    );
                }
                LoadingIndicator.instance.Active();
                
                sw.Start();
            }
        }
        public static void Hide()
        {
            if (LoadingIndicator.instance != null)
            {
                LoadingIndicator.instance.InActive();
                sw.Stop();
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
        // Ȱ��ȭ ���� üũ �Լ�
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
