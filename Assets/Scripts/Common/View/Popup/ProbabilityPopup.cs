using Snowballs.Client.View;
using System;
using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ProbabilityPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("카드 뽑기 화면에서 뽑기 확률을 클릭 했을 때 나타납니다. ")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("내부에 있는 CardSmall 하나하나 바꿔줘야 합니다. ",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    [SerializeField] private GameObject eventCardView;

    [Serializable]
    public class EventCardParam
    {
        public CardSmallView.Params cardParam;
        public string title;
    }

    [Serializable]
    public class EventCard
    {
        public GameObject obj;
        public CardSmallView card;
        public FlowTitle title;
    }

    [SerializeField] private List<EventCard> eventCards;

    [SerializeField] private ProbabilityCardView cardInfoItem;
    [SerializeField] private ProbabilityItemView itemInfoItem;


    [SerializeField] private Color evenColor;
    [SerializeField] private Color oddColor;


    [SerializeField] private TMP_Text eventCardTitle;

    [SerializeField] private TMP_Text probabilityTitle;
    [SerializeField] private TMP_Text probabilityDetailText;
    [SerializeField] private TMP_Text cardArtistText;
    [SerializeField] private TMP_Text cardNameText;                                 //SWEB
    [SerializeField] private TMP_Text cardThemeText;
    [SerializeField] private TMP_Text cardProbabilityText;

    [SerializeField] private TMP_Text itemText;
    [SerializeField] private TMP_Text itemProbabilityText;

    [SerializeField] private GameObject titleArtist, titleTheme, titleValue;        //SWEB
    [SerializeField] private GameObject titleCardName;                              //SWEB
    
    public new class Params : Popup.Params
    {
        public List<EventCardParam> eventCardList;
        public List<ProbabilityCardView.Params> cardInfoList;
        public List<ProbabilityItemView.Params> itemInfoList;

        public string eventCardTitle;

        public string probabilityTitle;
        public string probabilityDetailText;
        public string cardArtistText;
        public string cardNameText;
        public string cardThemeText;
        public string cardProbabilityText;

        public string itemText;
        public string itemProbabilityText;
    }

    public override void OnOpen()
    {
        base.OnOpen();

        Params param = (Params)this.paramBuffer;


         this.eventCardTitle.text = param.eventCardTitle;

        this.probabilityTitle.text = param.probabilityTitle;
        this.probabilityDetailText.text = param.probabilityDetailText;
        
        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                this.cardNameText.text = param.cardNameText;
                break;
            default:
                this.cardArtistText.text = param.cardArtistText;
                break;
        }

        this.cardThemeText.text = param.cardThemeText;
        this.cardProbabilityText.text = param.cardProbabilityText;

        this.itemText.text = param.itemText;
        this.itemProbabilityText.text = param.itemProbabilityText;


        if (param.eventCardList != null && param.eventCardList.Count > 0)
        {
            for (int i = 0; i < this.eventCards.Count; i++)
            {
                if (i < param.eventCardList.Count)
                {
                    this.eventCards[i].obj.SetActive(true);
                    this.eventCards[i].card.Refresh(param.eventCardList[i].cardParam);
                    this.eventCards[i].title.SetText(param.eventCardList[i].title);
                }
                else
                {
                    this.eventCards[i].obj.SetActive(false);
                }
            }
        }
        else
        {
            this.eventCardView.SetActive(false);
        }



        for (int i = 0; i < param.cardInfoList.Count; i++)
        {
            var item = Instantiate(cardInfoItem, cardInfoItem.transform.parent);
            
            param.cardInfoList[i].color = (i % 2 == 0) ? oddColor : evenColor;
            param.cardInfoList[i].color.a = (i % 2 == 0) ? 255.0f : 0.0f;
            
            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                    param.cardInfoList[i].index = i;
                    param.cardInfoList[i].isEnd = i == param.cardInfoList.Count - 1;
                    break;
            }

            item.GetComponent<ProbabilityCardView>().Refresh(param.cardInfoList[i]);
            item.gameObject.SetActive(true);
        }



        for (int i = 0; i < param.itemInfoList.Count; i++)
        {
            var item = Instantiate(itemInfoItem, itemInfoItem.transform.parent);
            param.itemInfoList[i].color = (i % 2 == 0) ? oddColor : evenColor;

            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                    param.itemInfoList[i].index = i;
                    param.itemInfoList[i].isEnd = i == param.itemInfoList.Count - 1;
                    break;
            }

            item.GetComponent<ProbabilityItemView>().Refresh(param.itemInfoList[i]);
            item.gameObject.SetActive(true);
        }

        /*this.countTitleText.text = param.countTitleText;
        this.eventText.text = param.eventText;
        this.detailProbabilityText.text = param.detailProbabilityText;

        for(int i = 0; i < param.gachaInfo.Count; i++)
        {
            this.percentageCards[i].count.text = param.gachaInfo[i].count;
            this.percentageCards[i].percentage.text = param.gachaInfo[i].percentage;
        }

        if (param.eventCardInfo != null && param.eventCardInfo.Count > 0)
        {
            for (int i = 0; i < this.eventCards.Count; i++)
            {
                if (i < param.eventCardInfo.Count)
                {
                    this.eventCards[i].obj.SetActive(true);
                    this.eventCards[i].artist.SetTexture(param.eventCardInfo[i].artist);
                    this.eventCards[i].title.SetText(param.eventCardInfo[i].title);
                }
                else
                {
                    this.eventCards[i].obj.SetActive(false);
                }
            }
        }
        else
        {
            this.eventView.SetActive(false);
        }

        for (int i = 0; i < param.probabilityInfo.Count; i++)
        {
            var item = Instantiate(setItem, setItem.transform.parent);
            item.transform.Find("Background").GetComponent<Image>().color = (i % 2 == 0) ? oddColor : evenColor;
            item.transform.Find("Title").GetComponent<TMP_Text>().text = param.probabilityInfo[i].title;
            item.transform.Find("Probability").GetComponent<TMP_Text>().text = param.probabilityInfo[i].probability;
            item.gameObject.SetActive(true);
        }*/

        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                this.titleArtist.SetActive(false);
                this.titleCardName.SetActive(true);
                break;
            default:
                this.titleArtist.SetActive(true);
                this.titleCardName.SetActive(false);
                break;
        }
    }
}
