using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace com.snowballs.SWHJ.client.view
{
    public class FlowTitle : View
    {
        [SerializeField] private TMP_Text firstText;

        [SerializeField] private TMP_Text secondText;

        [SerializeField] private float limitWidth;

        [SerializeField] private float textDistance;

        [SerializeField] private float textManualDistance;

        [SerializeField] private float waitTime;

        [SerializeField] private float movespeed;

        [SerializeField] private bool isCenterText = false;

        [SerializeField] private bool isManualDistance = false;

        [SerializeField] private Vector3 userDirection = Vector3.left;

        Vector3 regenPos = Vector3.zero;
        bool isAnimStart = false;

        readonly Vector2 leftPivot = new Vector2(0f, 0.5f);
        readonly Vector2 centerPivot = new Vector2(0.5f, 0.5f);

        float t = 0.0f;
        float secStart = 0;
        float goal = 0;

        public void SetText(string text)
        {
            this.firstText.alignment = TextAlignmentOptions.MidlineLeft;
            this.firstText.rectTransform.pivot = leftPivot;
            SetAnchoredPositionXY(this.firstText.rectTransform, 0, 0);

            secondText.text = firstText.text = text;

            var textPreferredWidth = firstText.preferredWidth;

            isAnimStart = false;

            if (textPreferredWidth > limitWidth)
            {
                if (isManualDistance)
                {
                    secStart = textManualDistance;
                }
                else
                {
                    secStart = textPreferredWidth + textDistance;
                }

                regenPos = new Vector3(secStart, 0, 0);

                SetAnchoredPositionX(secondText.rectTransform, secStart);
                secondText.gameObject.SetActive(true);
                goal = -secStart;
                t = 0;
                isAnimStart = true;
            }
            else
            {
                if (isCenterText)
                {
                    firstText.alignment = TextAlignmentOptions.Midline;
                    firstText.rectTransform.pivot = centerPivot;
                    SetAnchoredPositionX( firstText.rectTransform, (limitWidth * 0.5f));
                }

                secondText.gameObject.SetActive(false);
            }
        }

        public void SetAlpha(float alpha)
        {
            SetAlpha(this.firstText, alpha);
            SetAlpha(this.secondText, alpha);
        }

        void Update()
        {
            if (!isAnimStart)
                return;

            t += Time.deltaTime;

            if (t < waitTime)
                return;

            firstText.rectTransform.Translate(userDirection * movespeed * Time.deltaTime);
            if (firstText.rectTransform.anchoredPosition.x <= goal)
            {
                firstText.rectTransform.anchoredPosition = regenPos;
            }

            // y 좌표 어긋남 검사
            if (firstText.rectTransform.anchoredPosition.y != regenPos.y)
            {
                // 어긋난 경우 초기 y값으로 재조정
                Vector2 tempPos = firstText.rectTransform.anchoredPosition;
                tempPos.y = regenPos.y;
                firstText.rectTransform.anchoredPosition = tempPos;
            }

            secondText.rectTransform.Translate(userDirection * movespeed * Time.deltaTime);
            if (secondText.rectTransform.anchoredPosition.x <= goal)
            {
                secondText.rectTransform.anchoredPosition = regenPos;
            }

            // y 좌표 어긋남 검사
            if (secondText.rectTransform.anchoredPosition.y != regenPos.y)
            {
                // 어긋난 경우 초기 y값으로 재조정
                Vector2 tempPos = secondText.rectTransform.anchoredPosition;
                tempPos.y = regenPos.y;
                secondText.rectTransform.anchoredPosition = tempPos;
            }
        }

        public static void SetAlpha(TMP_Text widget, float a)
        {
            Color color = widget.color;
            color.a = a;
            widget.color = color;
        }

        public void SetAnchoredPositionXY(RectTransform t, float x, float y)
        {
            Vector2 v = t.anchoredPosition;
            v.x = x;
            v.y = y;
            t.anchoredPosition = v;
        }

        public void SetAnchoredPositionX(RectTransform t, float x)
        {
            Vector2 v = t.anchoredPosition;
            v.x = x;
            t.anchoredPosition = v;
        }
    }
}
