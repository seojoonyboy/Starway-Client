using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.type;
using DG.Tweening;
using System.Drawing;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Sequence = DG.Tweening.Sequence;
using Image = UnityEngine.UI.Image;
using System.Runtime.InteropServices;
using Assets.Scripts.Particle;

namespace com.snowballs.SWHJ.client.view
{
    public class MyCardRowCellView : View
    {
        public enum EVENT
        {
            Item,
        }

        [SerializeField] private CardSmallView card;

        [SerializeField] private Image grade;
        [SerializeField] private SpriteMulti gradeSprites;

        [SerializeField] private Image gradeJewel;
        [SerializeField] private SpriteMulti gradeJewelSprites;

        [SerializeField] private GameObject not;

        [SerializeField] private ExpGaugeView expGauge;


        [SerializeField] private RawImage skill;

        [SerializeField] private Image equip;
        [SerializeField] private SpriteMulti equipSprites;

        [SerializeField] private GameObject redDot;


        [SerializeField] private TMP_Text notText;
        [SerializeField] private float startPos;
        [SerializeField] private float cardNum;

        [SerializeField] private Ease ease;

        Sequence cardSequence;

        public class Params
        {
            public CardGradeType grade;
            public ExpGaugeView.Params expParam;
            public CardSmallView.Params cardParam;

            public WWWFile.DownloadPath skillIcon;

            public bool showSkillIcon;
            public bool isEquip;
            public int equipIndex;

            public bool isRedDot;

            public string notText;
        }
        private void Awake()
        {
            string result = string.Empty;

            string input = this.name;
            int cnt = 1;

            // 카드 선택 팝업에서 오류 나서 일단 임시로 주석처리.
            /*
            if (cnt <= input.Length)
                result = input.Substring(input.Length - cnt, cnt);
            startPos = -400.0f + (float.Parse(result) * -200.0f);

         
            MoveEffect.SlideMoveYFadeEffect(cardSequence,this.gameObject, startPos);
            */
        }
        public void refresh(MyCardRowCellView.Params param)
        {
            if (param.cardParam != null)
            {
                this.card.gameObject.SetActive(true);
                this.card.Refresh(param.cardParam);

                this.grade.sprite = this.gradeSprites.GetSprite((int)param.grade);
                this.grade.gameObject.SetActive(true);

                if (param.grade == CardGradeType.None)
                {
                    this.not.gameObject.SetActive(true);
                    this.gradeJewel.gameObject.SetActive(false);
                    this.expGauge.gameObject.SetActive(false);
                    this.skill.gameObject.SetActive(false);
                    this.equip.gameObject.SetActive(false);

                    this.redDot.gameObject.SetActive(false);

                    this.notText.text = param.notText;
                }
                else
                {
                    this.not.gameObject.SetActive(false);
      
                    this.gradeJewel.gameObject.SetActive(true);
                    this.gradeJewel.sprite = this.gradeJewelSprites.GetSprite((int)param.grade - 1);

                    this.expGauge.gameObject.SetActive(true);
                    this.expGauge.Refresh(param.expParam);

                    this.redDot.gameObject.SetActive(param.isRedDot);

                    if (param.showSkillIcon)
                    {
                        this.skill.gameObject.SetActive(true);
                        this.skill.SetTexture(param.skillIcon, true);
                    }
                    else
                    {
                        this.skill.gameObject.SetActive(false);
                    }

                    if (param.isEquip)
                    {
                        this.equip.gameObject.SetActive(true);
                        this.equip.sprite = this.equipSprites.GetSprite(param.equipIndex);
                    }
                    else
                    {
                        this.equip.gameObject.SetActive(false);
                    }
                }


                //미획득이면 또 처리 추가해줘야함.
                //
                //
            }
            else
            {
                this.card.gameObject.SetActive(false);
                this.not.gameObject.SetActive(false);
                this.grade.gameObject.SetActive(false);
                this.gradeJewel.gameObject.SetActive(false);
                this.expGauge.gameObject.SetActive(false);
                this.skill.gameObject.SetActive(false);
                this.equip.gameObject.SetActive(false);
                this.redDot.gameObject.SetActive(false);
            }
        }

        public void OnCard(GameObject go)
        {
            Debug.Log("######### OnCard #########");
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Item, go);
        }
    }
}
