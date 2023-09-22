using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Snowballs.Client.Type;
using com.snowballs.SWHJ.Foundation;

namespace Snowballs.Client.View
{
    public class CardRewardItemView : View
    {
        #region OLD
        /*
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

            // �ִ� ī��Ʈ.
            public int maxCount;

            // ����� ī��Ʈ.
           // public int firstCount;

            // ���� ī��Ʈ.
            public int getCount;

            // ��� �� ī��Ʈ.
            public int currentCount;

            // ��� ��� �� ī��Ʈ.
            public int resultFirstCount;

            // ��� ��� �� �� ī��Ʈ.
           // public int resultFinalCount;

            // MAX����̶� ���ϸ�������.
            public bool isMileage;

            // ����ġ�� ���ϸ����� ���� �޾�����.
            public bool isMileageUp;

            // ���ϸ��� ����.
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
                    this.gaugeText.transform.localPosition = new Vector3(12f, -140f, 0f);
                }
                else
                {
                    this.gauge.sprite = this.gaugeSprite.GetSprite(0);
                    this.gaugeArrow.sprite = this.gaugeArrowSprite.GetSprite(0);
                    this.gaugeArrow.gameObject.SetActive(false);
                    this.gaugeText.transform.localPosition = new Vector3(0f, -140f, 0f);
                }

                this.gauge.fillAmount = (float)((float)param.currentCount / (float)param.maxCount);
            }


        }*/
        #endregion

        [Header("Common")]
        [SerializeField] private RawImage artistNameImage;
        [SerializeField] private TMP_Text itemName;

        [Header("LevelItem")]
        [SerializeField] private GameObject openLevelUpItemCanvas;
        [SerializeField] private GameObject levelItemNew;
        [SerializeField] private RawImage levelItemImage;
        [SerializeField] private TMP_Text levelItemCount;


        [Header("Card")]
        [SerializeField] private GameObject openCardItemCanvas;
        [SerializeField] private CardLargeView cardLage;

        [SerializeField] private GameObject cardDuplication;
        [SerializeField] private RawImage duplicationItemImage;
        [SerializeField] private TMP_Text duplicationItemCount;

        [SerializeField] private GameObject cardMileage;
        [SerializeField] private TMP_Text cardMileageCount;

        [SerializeField] private GameObject cardNew;

        public class Param
        {
            public CardLargeView.Params cardParam;

            public WWWFile.DownloadPath itemPath;
            public WWWFile.DownloadPath artistNamePath;

            public string itemName;

            public bool isNew;

            public ItemDataItemType itemType;
            public GachaPopup.CardGachaOpenType openType;

            public string count;
        }


        public void Refresh(Param param)
        {
            this.artistNameImage.SetTexture(param.artistNamePath, true);
            this.itemName.text = param.itemName;

            switch (param.itemType)
            {
                case ItemDataItemType.CardSon:

                    this.openCardItemCanvas.gameObject.SetActive(true);
                    this.openLevelUpItemCanvas.gameObject.SetActive(false);

                    this.cardLage.Refresh(param.cardParam);

                    switch (param.openType)
                    {
                        case GachaPopup.CardGachaOpenType.Normal:
                            this.cardDuplication.gameObject.SetActive(false);
                            this.cardMileage.gameObject.SetActive(false);

                            this.cardNew.SetActive(true);
                            break;

                        case GachaPopup.CardGachaOpenType.Duplication:
                            this.cardDuplication.gameObject.SetActive(true);
                            this.cardMileage.gameObject.SetActive(false);

                            this.duplicationItemImage.SetTexture(param.itemPath);
                            this.duplicationItemCount.text = param.count;
                            this.cardNew.SetActive(false);
                            break;

                        case GachaPopup.CardGachaOpenType.Max:
                            this.cardDuplication.gameObject.SetActive(false);
                            this.cardMileage.gameObject.SetActive(true);

                            this.cardMileageCount.text = param.count;
                            this.cardNew.SetActive(false);
                            break;
                    }

                    break;

                case ItemDataItemType.LevelUpItem:

                    this.openCardItemCanvas.gameObject.SetActive(false);
                    this.openLevelUpItemCanvas.gameObject.SetActive(true);


                    this.cardDuplication.gameObject.SetActive(false);
                    this.cardMileage.gameObject.SetActive(false);

                    this.levelItemImage.SetTexture(param.itemPath, true);
                    this.levelItemCount.text = param.count;

                    this.levelItemNew.gameObject.SetActive(param.isNew);

                    break;
            }
        }
    }
}
