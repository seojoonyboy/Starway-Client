using Snowballs.Sheets;
using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using TMPro;
using UnityEngine;

public class EventDetailPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("로비 -> 이벤트미션아이콘클릭 -> 이벤트 배너클릭 -> 물음표아이콘클릭 // 이벤트 내용보기 팝업입니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Space(20)]
    #endregion
    
    // Start is called before the first frame update

    [SerializeField] private TextMeshProUGUI helpText;
    [SerializeField] private TextMeshProUGUI titleText;


    public new class Params : Popup.Params
    {
        public string _Help;
    }

    public override void OnOpen()
    {
        Params pB = this.paramBuffer as EventDetailPopup.Params;
        helpText.text = pB._Help;
        titleText.text = LocaleController.GetMissionLocale(8);
        base.OnOpen();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
