using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.type;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class GachaResultItemView : View
    {

        [Header("LevelItem")]
        [SerializeField] private GameObject openLevelUpItemCanvas;
        [SerializeField] private GameObject levelItemNew;
        [SerializeField] private RawImage levelItemImage;
        [SerializeField] private TMP_Text levelItemCount;


        [Header("Card")]
        [SerializeField] private GameObject openCardItemCanvas;
        [SerializeField] private CardSmallView cardSmall;

        [SerializeField] private GameObject cardItemNew;

        [SerializeField] private GameObject cardDuplication;
        [SerializeField] private RawImage duplicationItemImage;
        [SerializeField] private TMP_Text duplicationItemCount;

        [SerializeField] private GameObject cardMileage;
        [SerializeField] private TMP_Text cardMileageCount;

        /*public class Params
        {
            public CardLargeView.Params cardParam;

            public WWWFile.DownloadPath itemPath;
            public WWWFile.DownloadPath artistNamePath;

            public string itemName;

            public bool isNew;

            public ItemDataItemType itemType;
            public GachaPopup.CardGachaOpenType openType;

            public string count;
        }*/

        public void Refresh(GachaPopup.GachaItemParam param)
        {
            switch (param.itemType)
            {
                case ItemDataItemType.CardSon:

                    this.openCardItemCanvas.gameObject.SetActive(true);
                    this.openLevelUpItemCanvas.gameObject.SetActive(false);

                    this.cardSmall.Refresh(param.cardSmallParam);

                    this.cardItemNew.gameObject.SetActive(param.isNew);

                    switch (param.openType)
                    {
                        case GachaPopup.CardGachaOpenType.Normal:
                            this.cardDuplication.gameObject.SetActive(false);
                            this.cardMileage.gameObject.SetActive(false);
                            break;

                        case GachaPopup.CardGachaOpenType.Duplication:
                            this.cardDuplication.gameObject.SetActive(true);
                            this.cardMileage.gameObject.SetActive(false);

                            this.duplicationItemImage.SetTexture(param.itemPath);
                            this.duplicationItemCount.text = param.count;
                            break;

                        case GachaPopup.CardGachaOpenType.Max:
                            this.cardDuplication.gameObject.SetActive(false);
                            this.cardMileage.gameObject.SetActive(true);

                            this.cardMileageCount.text = param.count;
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
