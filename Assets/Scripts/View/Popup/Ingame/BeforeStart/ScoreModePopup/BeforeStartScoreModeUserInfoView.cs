using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using com.snowballs.SWHJ.client.model;
using UnityEngine;
using UnityEngine.UI;

using TMPro;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Foundation;

public class BeforeStartScoreModeUserInfoView : View
{
    [SerializeField] private RawImage profileImage;

    [SerializeField] private TextMeshProUGUI userNicknameText;
    [SerializeField] private TextMeshProUGUI totalScoreHeaderText, totalScoreValueText;
    [SerializeField] private TextMeshProUGUI rankHeaderText, rankValueText;
    
    public class Param
    {
        public string userNickname;
        public int scoreValue;
        public string rankValue;
        public string rankPercentage;
    }

    public void Refresh(Param p)
    {
        this.InitLocales(p);
        this.InitPortrait();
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

        this.totalScoreValueText.text = p.scoreValue.ConvertCommaString();

        this.userNicknameText.text = p.userNickname;
    }

    private void InitPortrait()
    {
        int equipProfile = GameStorage.PlayerStorage.EquipedProfile;
        ProfileSonStorage profileStorage = GameStorage.Instance.GetStorage<ProfileSonStorage>();
        
        if (equipProfile != 0)
        {
            var profileImagePath = profileStorage.GetProfileImagePath(equipProfile);

            WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, String.Empty, profileImagePath);

            this.profileImage.SetTexture(downloadPath, true);
            /*TextureController.GetTexture(downloadPath, false, (boolRes, texture) =>
            {
                if (boolRes)
                {
                    this.profileImage.sprite = Sprite.Create(
                        texture, 
                        new Rect(0, 0, texture.width, texture.height), 
                        new Vector2(0.5f, 0.5f), 
                        100f
                    );
                }
            });*/
        }
    }
}
