using com.snowballs.SWHJ.client.view;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ProbabilityPopup : Popup
{

    [Serializable]
    class CardCount
    {
        public TMP_Text count;
        public TMP_Text percentage;
    }

    [SerializeField] private List<CardCount> percentageCards;


    [Serializable]
    class EventCard
    {
        public GameObject obj;
        public RawImage artist;
        public FlowTitle title;
    }

    [SerializeField] private GameObject eventView;

    [SerializeField] private List<EventCard> eventCards;


    [Serializable]
    class Probability
    {
        public TMP_Text title;
        public TMP_Text percentage;
    }

    [SerializeField] private List<Probability> ProbabilityInfos;


    [SerializeField] private GameObject setItem;
    public class GachaInfo
    {
        public string count;
        public string percentage;
    }

    public class EventCardInfo
    {

        public WWWFile.DownloadPath artist;
        public string title;
    }

    public class ProbabilityInfo
    {
        public string title;
        public string probability;
    }

    [SerializeField] private Color evenColor;
    [SerializeField] private Color oddColor;


    [SerializeField] private TMP_Text countTitleText;
    [SerializeField] private TMP_Text eventText;
    [SerializeField] private TMP_Text detailProbabilityText;

    public new class Params : Popup.Params
    {
        public List<GachaInfo> gachaInfo;
        public List<EventCardInfo> eventCardInfo;
        public List<ProbabilityInfo> probabilityInfo;

        public string countTitleText;
        public string eventText;
        public string detailProbabilityText;
    }

    public override void OnOpen()
    {
        base.OnOpen();

        Params param = (Params)this.paramBuffer;

        this.countTitleText.text = param.countTitleText;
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
        }

    }
}
