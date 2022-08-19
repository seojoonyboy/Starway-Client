using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using com.snowballs.SWHJ.type;
using com.snowballs.SWHJ.Foundation;

namespace com.snowballs.SWHJ.client.view
{
    public class CardRewardItemView : View
    {
        [SerializeField] private RawImage artist;

        [SerializeField] private FlowTitle title;

        [SerializeField] private GameObject newIcon;
        [SerializeField] private TMP_Text count;

        [SerializeField] private GameObject mileageObj;
        [SerializeField] private TMP_Text mileageCount;

        [SerializeField] private Image border;
        [SerializeField] private SpriteMulti borderSprites;

        [SerializeField] private Image deco;
        [SerializeField] private SpriteMulti decoSprites;

        [SerializeField] private TMP_Text gaugeText;

        [SerializeField] private Image gauge;
        [SerializeField] private SpriteMulti gaugeSprite;

        [SerializeField] private Image gaugeArrow;
        [SerializeField] private SpriteMulti gaugeArrowSprite;

        [SerializeField] private TMP_Text maxText;

        public class Param
        {
            public WWWFile.DownloadPath artistPath;
            public bool isNew;
            public CardGradeType grade;
            public string title;
            public bool isMaxGrade;

            // 최대 카운트.
            public int maxCount;

            // 얻기전 카운트.
           // public int firstCount;

            // 얻은 카운트.
            public int getCount;

            // 얻고난 후 카운트.
            public int currentCount;

            // 모두 얻기 전 카운트.
            public int resultFirstCount;

            // 모두 얻고 난 후 카운트.
           // public int resultFinalCount;

            // MAX등급이라 마일리지인지.
            public bool isMileage;

            // 경험치와 마일리지를 같이 받았을떄.
            public bool isMileageUp;

            // 마일리지 개수.
            public int mileageCount;
        }


        public void RefreshItem(Param param)
        {
            this.artist.SetTexture(param.artistPath, true);

            this.title.SetText(param.title);

            this.newIcon.gameObject.SetActive(param.isNew);
            this.border.sprite = this.borderSprites.GetSprite((int)param.grade - 1);
            this.deco.sprite = this.decoSprites.GetSprite((int)param.grade - 1);

            if (param.isMileage)
            {
                this.count.gameObject.SetActive(false);
                this.mileageObj.gameObject.SetActive(true);
                this.mileageCount.text = string.Format("X {0}", param.mileageCount);
            }
            else
            {
                this.count.gameObject.SetActive(true);
                this.mileageObj.gameObject.SetActive(false);

                this.count.text = string.Format("X {0}", param.getCount);
            }

            if(param.isMaxGrade)
            {
                this.gaugeText.gameObject.SetActive(false);
                this.gauge.gameObject.SetActive(false);
                this.gaugeArrow.gameObject.SetActive(false);
                this.maxText.gameObject.SetActive(true);
            }
            else
            {
                this.gaugeText.gameObject.SetActive(true);
                this.gauge.gameObject.SetActive(true);
                this.gaugeArrow.gameObject.SetActive(true);
                this.maxText.gameObject.SetActive(false);

                this.gaugeText.text = string.Format("{0}/{1}", param.currentCount, param.maxCount);

                if (param.currentCount >= param.maxCount)
                {
                    this.gauge.sprite = this.gaugeSprite.GetSprite(1);
                    this.gaugeArrow.sprite = this.gaugeArrowSprite.GetSprite(1);
                    this.gaugeText.transform.localPosition = new Vector3(12f, -142f, 0f);
                }
                else
                {
                    this.gauge.sprite = this.gaugeSprite.GetSprite(0);
                    this.gaugeArrow.sprite = this.gaugeArrowSprite.GetSprite(0);
                    this.gaugeArrow.gameObject.SetActive(false);
                    this.gaugeText.transform.localPosition = new Vector3(0f, -142f, 0f);
                }

                this.gauge.fillAmount = (float)((float)param.currentCount / (float)param.maxCount);
            }


        }
    }
}
