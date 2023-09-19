using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.type;
using System;
using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardGradeUpPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("카드관리창에서 카드의 등급업을 시도 했을 때 나타납니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("프로필 이미지는 에셋테이블에서 가져옵니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    [Header("Left")]
    [SerializeField] private RawImage leftItemImage;
    [SerializeField] private Image[] leftStars;


    [Header("Right")]
    [SerializeField] private RawImage rightItemImage;
    [SerializeField] private Image[] rightStars;

    [Header("Common")]
    [SerializeField] private Button gradeUpButton;

    [SerializeField] private TMP_Text ratioDesc;
    [SerializeField] private TMP_Text rewardDesc;

    [SerializeField] private RawImage itemImage;
    [SerializeField] private TMP_Text countTitle;
    [SerializeField] private TMP_Text countMaxValue;
    [SerializeField] private TMP_Text countValue;

    [SerializeField] private Color redColor;
    [SerializeField] private Color blueColor;

    public enum ViewType
    {

    }

    public new class Params : Popup.Params
    {
        public WWWFile.DownloadPath itemPath;

        public bool isAvaliable;
        
        public int leftGrade;
        public int rightGrade;

        public string ratioDesc;
        public string rewardDesc;

        public string countTitle;
        public string countMaxValue;
        public string countValue;
    }

    public override void OnOpen()
    {
        Params param = this.paramBuffer as Params;

        base.OnOpen();



        this.leftItemImage.SetTexture(param.itemPath, true);

        for(int i = 0; i < leftStars.Length; i++)
        {
            if(i < param.leftGrade)
            {
                this.leftStars[i].gameObject.SetActive(true);
            }
            else
            {
                this.leftStars[i].gameObject.SetActive(false);
            }
        }



        this.rightItemImage.SetTexture(param.itemPath, true);

        for (int i = 0; i < rightStars.Length; i++)
        {
            if (i < param.rightGrade)
            {
                this.rightStars[i].gameObject.SetActive(true);
            }
            else
            {
                this.rightStars[i].gameObject.SetActive(false);
            }
        }

        this.gradeUpButton.interactable = param.isAvaliable;

        this.countValue.color = (param.isAvaliable) ? this.blueColor : this.redColor;

        this.ratioDesc.text = param.ratioDesc;
        this.rewardDesc.text = param.rewardDesc;


        this.itemImage.SetTexture(param.itemPath, true);
        this.countTitle.text = param.countTitle;
        this.countMaxValue.text = param.countMaxValue;
        this.countValue.text = param.countValue;
    }
}
