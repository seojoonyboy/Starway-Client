using Assets.Scripts.Particle;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Snowballs.Client.View
{
    public class Toast : View
    {
        static Toast instance;

        [SerializeField] private GameObject block;
        [SerializeField] private Image background;
        [SerializeField] private TMP_Text message;
        [SerializeField] private Image whiteBackground;

        public static float ShowTime = 3f;
        public static float whiteShowTime = 0.5f;

        public float fadeTime = 0.05f;

        bool isActive = false;
        bool isFade = false;
        float progress; 
        float timeStart;
        float timeLength;
        Action completeCallback;

        void Awake()
        {
            if (Toast.instance == null)
            {
                Toast.instance = this;
                this.gameObject.SetActive(false);
                this.transform.localScale = Vector3.one;
            }            
        }
        public static bool IsActive
        {
            get { return (Toast.instance != null) ? Toast.instance.isActive : false; }
        }

        void Update()
        {
            if (!Toast.IsActive)
                return;

            //this.message.canvasRenderer.SetAlpha(1);
            this.progress = (0 < this.timeLength) ? Mathf.Clamp01((Time.unscaledTime - this.timeStart) / this.timeLength) : 1f;

            if (progress > fadeTime)
            {
                this.whiteBackground.canvasRenderer.SetAlpha(0);
            }

            if (this.isFade)
            {
                float alpha = 1 - this.progress;

                this.background.canvasRenderer.SetAlpha(alpha);
                this.message.canvasRenderer.SetAlpha(alpha);


                if (Math.Abs(this.progress - 1f) < 0.01f)
                    this.Complete();
            }
            else
            {
                if (Math.Abs(this.progress - 1f) < 0.01f)
                    this.Fade();
            }
        }

        public static void Active(string text,  float timeLength, bool isBlock = true, Action callback = null)
        {
            if (Toast.instance == null)
                return;

            Toast.instance.gameObject.SetActive(true);
            
            Toast.instance.block.SetActive(isBlock);

            Toast.instance.isActive = true;
            Toast.instance.isFade = false;

            Toast.instance.background.canvasRenderer.SetAlpha(1f);
            Toast.instance.message.canvasRenderer.SetAlpha(1f);
            Toast.instance.message.text = text;

            Toast.instance.timeStart = Time.unscaledTime;
            Toast.instance.timeLength = timeLength;
            Toast.instance.progress = 0f;

            Toast.instance.completeCallback = callback;
        }

        void Fade()
        {
            this.isFade = true;
            this.timeStart = Time.unscaledTime;
            this.timeLength = 0.2f;
            this.progress = 0f;
        }

        void Complete()
        {
            this.gameObject.SetActive(false);
            this.isActive = false;
            this.progress = 1f;

            if (this.completeCallback != null)
            {
                this.completeCallback();
                this.completeCallback = null;
            }
        }
    }
}
