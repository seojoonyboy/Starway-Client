using System.Collections.Generic;
using UnityEngine;

using TMPro;

namespace Snowballs.Client.View
{
    public class MyCardRhythmDeckNormalView : View
    {
        [SerializeField] private List<MyCardMainLeaderView> leaders;

        [SerializeField] private TMP_Text autoText;
        [SerializeField] private TMP_Text releaseText;
        [SerializeField] private TMP_Text bottomInfoTitleText;
        
        [Header("리듬 하단부 정보 관련 텍스트")] [Space(10)] 
        
        [SerializeField] private TMP_Text decrease;
        [SerializeField] private TMP_Text decreaseScore;
        
        [SerializeField] private TMP_Text plus;
        [SerializeField] private TMP_Text plusScore;
        
        [SerializeField] private TMP_Text totalLevel;
        [SerializeField] private TMP_Text totalLevelScore;
        
        bool isBindEvent = false;

        public enum EVENT
        {
            Equip,
            Card,

            AutoEquip,
            Release,
        }

        public class Param
        {
            public List<MyCardMainLeaderView.Param> items;
            
            public string shieldText;
            public string shieldScoreText;
            
            public string criticalText;
            public string criticalScoreText;
            
            public string noteLevelText;
            public string noteLevelScoreText;
        }

        public void Start()
        {
            this.autoText.text = LocaleController.GetSystemLocale(152);
            this.releaseText.text = LocaleController.GetSystemLocale(153);
            this.bottomInfoTitleText.text = LocaleController.GetSystemLocale(40679);
        }

        public void Refresh(Param param)
        {
            for (int i = 0; i < leaders.Count; i++)
            {
                this.leaders[i].Refresh(param.items[i]);

                if (!isBindEvent)
                {
                    this.leaders[i].BindEvent(MyCardMainLeaderView.EVENT.Equip, (evt, arg) =>
                    {
                        CommonProcessController.PlayButtonSound();
                        this.DoEvent(EVENT.Equip, arg);
                    });

                    this.leaders[i].BindEvent(MyCardMainLeaderView.EVENT.Card, (evt, arg) =>
                    {
                        CommonProcessController.PlayButtonSound();
                        this.DoEvent(EVENT.Card, arg);
                    });
     
                }
            }

            this.SetBottomInfo(param);
            
            isBindEvent = true;

        }
        
        public void SetBottomInfo(Param param)
        {
            this.decrease.text = param.shieldText;
            this.decreaseScore.text = param.shieldScoreText;
            
            this.plus.text = param.criticalText;
            this.plusScore.text = param.criticalScoreText;
            
            this.totalLevel.text = param.noteLevelText;
            this.totalLevelScore.text = param.noteLevelScoreText;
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
    }
}
