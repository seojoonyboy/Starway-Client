using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

using TMPro;
using com.snowballs.SWHJ.client.view;

public class BeforeStartScoreModeUserInfoView : View
{
    [SerializeField] private Image profileImage;

    [SerializeField] private TextMeshProUGUI userNicknameText;
    [SerializeField] private TextMeshProUGUI totalScoreHeaderText, totalScoreValueText;
    [SerializeField] private TextMeshProUGUI rankHeaderText, rankValueText;
    
    public class Param
    {
        public string userNickname;
        public int scoreValue;
        public int rankValue;
        public int rankPercentage;
    }

    public void Refresh(Param p)
    {
        this.InitLocales(p);
    }

    private void InitLocales(Param p)
    {
        this.totalScoreHeaderText.text = LocaleController.GetSystemLocale(405);
        this.rankHeaderText.text = LocaleController.GetSystemLocale(408);

        string rankLocale1 = LocaleController
            .GetSystemLocale(410)
            .Replace("{0}", p.rankPercentage.ToString());
        string rankLocale2 = LocaleController
            .GetSystemLocale(409)
            .Replace("{0}", p.rankValue.ToString());

        StringBuilder sb = new StringBuilder();
        sb.Append(rankLocale1).Append(" (").Append(rankLocale2).Append(")");
        this.rankValueText.text = sb.ToString();

        this.userNicknameText.text = p.userNickname;
    }
}
