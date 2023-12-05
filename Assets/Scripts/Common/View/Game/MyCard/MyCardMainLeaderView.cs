using UnityEngine;
using UnityEngine.UI;

using Snowballs.Client.Foundation;
using Snowballs.Client.Type;

using TMPro;

namespace Snowballs.Client.View
{
    public class MyCardMainLeaderView : View
    {
        public enum EVENT
        {
            Equip,
            Card,
        }


        public class Param
        {
            public string index;
            public bool isEquip;
            public CardGradeType grade;
            public CardSmallView.Params cardParam;
            public WWWFile.DownloadPath skillIcon;
            public string level;
        }

        [SerializeField] TMP_Text index;

        [SerializeField] private GameObject on;
        [SerializeField] private GameObject off;
        [SerializeField] private GameObject[] stars;

        //사용하지 않음
        [SerializeField] Image grade;
        [SerializeField] SpriteMulti gradeSprites;

        [SerializeField] Image gradeJewel;
        [SerializeField] SpriteMulti gradeJewelSprites;
        //사용하지 않음

        [SerializeField] RawImage skill;
        [SerializeField] private CardSmallView card;

        [SerializeField] private TMP_Text level;

        public void Refresh(Param param)
        {
            if (this.index != null)
            {
                this.index.text = param.index;
            }

            if(param.isEquip)
            {
                this.on.SetActive(true);
                this.off.SetActive(false);

                var gradeIndex = (int)param.grade - 1;

                if (this.stars != null)
                {
                    for (int i = 0; i < this.stars.Length; i++)
                    {
                        if (i < (int)param.grade)
                        {
                            this.stars[i].gameObject.SetActive(true);
                        }
                        else
                        {
                            this.stars[i].gameObject.SetActive(false);
                        }
                    }
                }

                this.grade.sprite = this.gradeSprites.GetSprite(gradeIndex);
                this.gradeJewel.sprite = this.gradeJewelSprites.GetSprite(gradeIndex);

                // 스킬은 어쩌지? 빌트인 리소스인가? 아니면 나중에 다운받나?
                if (this.skill != null)
                {
                    this.skill.SetTexture(param.skillIcon, true);
                }

                if (this.level != null)
                {
                    this.level.text = param.level;
                }

                this.card.Refresh(param.cardParam);
            }
            else
            {
                this.on.SetActive(false);
                this.off.SetActive(true);
            }
        }

        public void OnClickEquip(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Equip, go);
        }

        public void OnClickCard(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Card, go);
        }
    }
}