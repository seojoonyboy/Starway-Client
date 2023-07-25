using DG.Tweening;
using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
namespace com.snowballs.SWHJ.client.view
{
    public class MyCardDeckBattleView : View
    {
        List<MyCardMainLeaderView> cellViews;

        [SerializeField] private MyCardMainLeaderView temp;

        [SerializeField] private GameObject parent;

        bool isBindEvent = false;


        [SerializeField] private GameObject viewObj;

        [SerializeField] private GameObject lineBarObj;

        [SerializeField] private TMP_Text scoreModeTitle;
        [SerializeField] private TMP_Text scoreModeSubTitle;
        [SerializeField] private TMP_Text blockScoreTitle;
        [SerializeField] private TMP_Text blockScoreSubTitle;

        [SerializeField] private TMP_Text cardDecoTitle;
        [SerializeField] private TMP_Text cardDecoScore;

        [SerializeField] private TMP_Text themeTitle;
        [SerializeField] private TMP_Text themeScore;

        [SerializeField] private TMP_Text totalTitle;
        [SerializeField] private TMP_Text totalScore;

        [SerializeField] private TMP_Text levelUpScoreTitle;
        [SerializeField] private TMP_Text levelUpScore;

        [SerializeField] private TMP_Text autoText;
        [SerializeField] private TMP_Text releaseText;

        [SerializeField] private GameObject scoreModeButtonOn;
        [SerializeField] private GameObject blockScoreButtonOn;

        [SerializeField] private GameObject scoreModeButtonOff;
        [SerializeField] private GameObject blockScoreButtonOff;

        ViewState state = ViewState.BonusScore;

        public enum ViewState
        {
            BonusScore,
            BlockScore,
        }

        public enum EVENT
        {
            Equip,
            Card,

            AutoEquip,
            Release,

            BonusScore,
            BlockScore,
        }

        public class Param
        {
            public List<MyCardMainLeaderView.Param> items;

            public string scoreModeTitle;
            public string blockScoreTitle;

            public string cardDecoTitle;
            public string cardDecoScore;

            public string themeTitle;
            public string themeScore;

            public string totalTitle;
            public string totalScore;

            public string levelUpScoreTitle;
            public string levelUpScore;
        }
        public void Start()
        {
            // this.autoText.text = LocaleController.GetSystemLocale(152);
            // this.releaseText.text = LocaleController.GetSystemLocale(153);
        }

        public void Refresh(Param param)
        {
            if (cellViews == null)
            {
                cellViews = new List<MyCardMainLeaderView>();

                for (int i = 0; i < param.items.Count; i++)
                {
                    var go = Instantiate(temp.gameObject);
                    go.transform.gameObject.SetActive(true);
                    go.name = (i+1).ToString();
                    go.transform.SetParent(parent.transform);
                    go.transform.localPosition = Vector3.zero;
                    go.transform.localRotation = Quaternion.identity;
                    go.transform.localScale = Vector3.one;//new Vector3(0.5f, 0.5f, 0.5f);

                    var item = go.GetComponent<MyCardMainLeaderView>();

                    cellViews.Add(item);

                    item.Refresh(param.items[i]);

                    if (!isBindEvent)
                    {
                        this.cellViews[i].BindEvent(MyCardMainLeaderView.EVENT.Equip, (evt, arg) =>
                        {
                            CommonProcessController.PlayButtonSound();
                            this.DoEvent(EVENT.Equip, arg);
                        });

                        this.cellViews[i].BindEvent(MyCardMainLeaderView.EVENT.Card, (evt, arg) =>
                        {
                            CommonProcessController.PlayButtonSound();
                            this.DoEvent(EVENT.Card, arg);
                        });

                    }
                }

                isBindEvent = true;
            }
            else
            {
                for (int i = 0; i < param.items.Count; i++)
                {
                    cellViews[i].Refresh(param.items[i]);
                }
            }

            if(this.scoreModeTitle != null)
            {
                this.scoreModeTitle.text = param.scoreModeTitle;
            }

            if (this.scoreModeSubTitle != null)
            {
                this.scoreModeSubTitle.text = param.scoreModeTitle;
            }

            if (this.blockScoreTitle != null)
            {
                this.blockScoreTitle.text = param.blockScoreTitle;
            }

            if (this.blockScoreSubTitle != null)
            {
                this.blockScoreSubTitle.text = param.blockScoreTitle;
            }

            //this.scoreModeTitle.text = this.scoreModeSubTitle.text = param.scoreModeTitle;
            //this.blockScoreTitle.text = this.blockScoreSubTitle.text = param.blockScoreTitle;

            this.cardDecoTitle.text = param.cardDecoTitle;
            this.cardDecoScore.text = param.cardDecoScore;

            this.themeTitle.text = param.themeTitle;
            this.themeScore.text = param.themeScore;

            this.totalTitle.text = param.totalTitle;
            this.totalScore.text = param.totalScore;

            this.levelUpScoreTitle.text = param.levelUpScoreTitle;
            this.levelUpScore.text = param.levelUpScore;
        }

        public void ChangeView(ViewState state, bool isImmediate = false)
        {
            this.state = state;

            float time = (isImmediate) ? 0 : 0.5f;

            switch (state)
            {
                case ViewState.BonusScore:
                    this.viewObj.transform.DOLocalMove(new Vector3(0, -545f, 0), time).SetEase(Ease.OutCubic);

                    if(this.lineBarObj != null)
                        this.lineBarObj.transform.DOLocalMove(new Vector3(-245, 0, 0), time).SetEase(Ease.OutCubic);

                    if(this.scoreModeTitle != null)
                        this.scoreModeTitle.gameObject.SetActive(true);

                    if (this.scoreModeSubTitle != null)
                        this.scoreModeSubTitle.gameObject.SetActive(false);

                    if (this.blockScoreTitle != null)
                        this.blockScoreTitle.gameObject.SetActive(false);

                    if (this.blockScoreSubTitle != null)
                        this.blockScoreSubTitle.gameObject.SetActive(true);

                    break;

                case ViewState.BlockScore:
                    this.viewObj.transform.DOLocalMove(new Vector3(-3000, -545f, 0), time).SetEase(Ease.OutCubic);

                    if (this.lineBarObj != null)
                        this.lineBarObj.transform.DOLocalMove(new Vector3(245, 0, 0), time).SetEase(Ease.OutCubic);

                    if (this.scoreModeTitle != null)
                        this.scoreModeTitle.gameObject.SetActive(false);

                    if (this.scoreModeSubTitle != null)
                        this.scoreModeSubTitle.gameObject.SetActive(true);

                    if (this.blockScoreTitle != null)
                        this.blockScoreTitle.gameObject.SetActive(true);

                    if (this.blockScoreSubTitle != null)
                        this.blockScoreSubTitle.gameObject.SetActive(false);

                    break;
            }

            this.SetScoreButton(state);
        }

        public void SetScoreButton(ViewState state)
        {
            switch (CommonProcessController.GetNameString())
            {
                // 권은비 이후 부터는 제거
                case CommonProcessController.KWONEUNBIINFO:
                    if (state == ViewState.BonusScore)
                    {
                        this.scoreModeButtonOn.SetActive(true);
                        this.blockScoreButtonOn.SetActive(false);

                        this.scoreModeButtonOff.SetActive(false);
                        this.blockScoreButtonOff.SetActive(true);
                    }
                    else
                    {
                        this.scoreModeButtonOn.SetActive(false);
                        this.blockScoreButtonOn.SetActive(true);

                        this.scoreModeButtonOff.SetActive(true);
                        this.blockScoreButtonOff.SetActive(false);
                    }
                    break;
                // 에이티즈
                default:

                    break;
            }
        }

        public void initView()
        {
            this.state = ViewState.BonusScore;

            if (this.scoreModeTitle != null)
                this.scoreModeTitle.gameObject.SetActive(true);

            if (this.scoreModeSubTitle != null)
                this.scoreModeSubTitle.gameObject.SetActive(false);

            if (this.blockScoreTitle != null)
                this.blockScoreTitle.gameObject.SetActive(false);

            if (this.blockScoreSubTitle != null)
                this.blockScoreSubTitle.gameObject.SetActive(true);

            this.viewObj.transform.localPosition = new Vector3(0, -545f, 0);

            if (this.lineBarObj != null)
                this.lineBarObj.transform.localPosition = new Vector3(-245, 0, 0);

            this.SetScoreButton(state);
        }



        public void OnAutoEquip(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.AutoEquip, go);
        }


        public void OnAllRelease(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Release, go);
        }

        public void OnBonusScore(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.BonusScore, go);
        }

        public void OnBlockScore(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.BlockScore, go);
        }
    }
}
