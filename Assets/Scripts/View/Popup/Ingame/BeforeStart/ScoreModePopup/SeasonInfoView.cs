using System.Collections;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SeasonInfoView : MonoBehaviour
{
    [SerializeField] private GameObject dimmedObj;
    
    [SerializeField] private TextMeshProUGUI headerText;
    [SerializeField] private TextMeshProUGUI seasonTermText;
    [SerializeField] private TextMeshProUGUI seasonCalcTermText;

    [SerializeField] private Button getRewardButton;
    [SerializeField] private Button seasonInfoDetailViewButton;
    [SerializeField] private Button seasonEndNotiButton, seasonCalcNotiButton;
    [SerializeField] private Button leftArrowButton, rightArrowButton;
    
    public class Param
    {
        public bool isDummyData = true;
        
        //TODO Asset Table에서 해당 BattleModeInfo의 값을 전달
        public int itemIndex = 0;

        public ScoreModeInfoSon data;
        
        public string headerText;
        public string seasonTerm;
        public string seasonCalcTerm;

        public State state;
    }

    public void Refresh(Param p)
    {
        if (p.isDummyData)
        {
            //텍스트 처리
            {
                this.headerText.text = p.headerText;
                this.seasonTermText.text = p.seasonTerm;
                this.seasonCalcTermText.text = p.seasonCalcTerm;
            }
        }
        else
        {
            int eventLocaleCode = p.data.NameLocale;
            string headerLocaleText = LocaleController.GetEventLocale(eventLocaleCode);
            
            this.headerText.text = headerLocaleText;
            this.seasonTermText.text = "진행 기간 : " + p.data.DT_StartAt + " - " + p.data.DT_EndAt;
            this.seasonCalcTermText.text = "정산 기간 : " + p.data.DT_EndAt + " - " + p.data.DT_AdjustEndAt;
        }

        //화살표 처리
        {
            if (p.itemIndex == 0)
            {
                this.leftArrowButton.gameObject.SetActive(false);
                this.rightArrowButton.gameObject.SetActive(true);
            }
            else
            {
                this.leftArrowButton.gameObject.SetActive(true);
                this.rightArrowButton.gameObject.SetActive(false);
            }
        }
        
        seasonInfoDetailViewButton.onClick.RemoveAllListeners();
        seasonInfoDetailViewButton.onClick.AddListener(() => this.OnClickSeasonDetailButton(p.data.Code));
        
        //버튼 활성화 유무 처리
        this.SetState(p.state);
    }

    private void OnClickSeasonDetailButton(int scoreModeInfoCode)
    {
        SeasonDetailPopup.Params p = new SeasonDetailPopup.Params();
        p.scoreModeInfoCode = scoreModeInfoCode;
        Popup.Load("Ingame/SeasonDetail/SeasonDetailPopup", p, (popup, result) =>
        {
            
        });
    }

    private void SetState(State state)
    {
        this.Reset();
        
        switch (state)
        {
            case State.ACTIVE:
                this.seasonInfoDetailViewButton.gameObject.SetActive(true);
                break;
            case State.CALCULATE:
                this.seasonInfoDetailViewButton.gameObject.SetActive(true);
                this.seasonCalcNotiButton.gameObject.SetActive(true);
                break;
            case State.END:
                this.seasonInfoDetailViewButton.gameObject.SetActive(true);
                this.seasonEndNotiButton.gameObject.SetActive(true);
                this.dimmedObj.SetActive(true);
                break;
        }
    }

    private void Reset()
    {
        this.seasonInfoDetailViewButton.gameObject.SetActive(false);
        this.seasonCalcNotiButton.gameObject.SetActive(false);
        this.dimmedObj.SetActive(false);
    }

    public enum State
    {
        ACTIVE,     //현재 진행중
        CALCULATE,  //정산중
        END,        //종료
    }
}
