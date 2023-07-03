using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectAccountPopup : Popup
{
    [SerializeField] private RawImage profile;

    [SerializeField] private TMP_Text nicknameTitle;
    [SerializeField] private TMP_Text uidTitle;
    [SerializeField] private TMP_Text stageTitle;
    [SerializeField] private TMP_Text starwayTitle;

    [SerializeField] private TMP_Text nickname;
    [SerializeField] private TMP_Text uid;
    [SerializeField] private TMP_Text stage;
    [SerializeField] private TMP_Text starway;

    [SerializeField] private TMP_Text bottomText;

    public new class Params : Popup.Params
    {
        public WWWFile.DownloadPath profilePath;

        public string nicknameTitle;
        public string uidTitle;
        public string stageTitle;
        public string starwayTitle;

        public string nickname;
        public string uid;
        public string stage;
        public string starway;

        public string bottomText;
    }

    public override void OnOpen()
    {
        base.OnOpen();

        Params param = (Params)this.paramBuffer;

        if(param.profilePath != null)
            this.profile.SetTexture(param.profilePath);

        this.nicknameTitle.text = param.nicknameTitle;
        this.uidTitle.text = param.uidTitle;
        this.stageTitle.text = param.stageTitle;
        this.starwayTitle.text = param.starwayTitle;


        this.nickname.text = param.nickname;
        this.uid.text = param.uid;
        this.stage.text = param.stage;
        this.starway.text = param.starway;

        this.bottomText.text = param.bottomText;
    }

    public void OnClickChangeOk()
    {
        SBDebug.Log("OnClickChangeOk");
    }
}
