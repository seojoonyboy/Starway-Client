using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Artistar.Puzzle.Core;
using TMPro;
using DG.Tweening;

using UnityEngine;
using UnityEngine.UI.Extensions;

using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using com.snowballs.SWHJ.client.model;
using Newtonsoft.Json.Linq;
using UnityEngine.UI;

public class BeforeStartScoreModeDetailPopup : Popup
{
    [SerializeField] private Image thumbnailImage;

    [SerializeField] private TextMeshProUGUI battleModeHeaderText;
    [SerializeField] private TextMeshProUGUI levelHeaderText;
    
    [SerializeField] private TextMeshProUGUI totalTimeHeaderText;
    [SerializeField] private TextMeshProUGUI totalTimeMissionHeaderText;

    [SerializeField] private TextMeshProUGUI rank1ScoreHeaderText;
    [SerializeField] private TextMeshProUGUI rank1ScoreText;

    [SerializeField] private TextMeshProUGUI myScoreHeaderText;
    [SerializeField] private TextMeshProUGUI myScoreText;

    [SerializeField] private TextMeshProUGUI boosterItemHeaderText;

    [SerializeField] private TextMeshProUGUI timeAttackDashBoardHeaderValueText;
    
    [SerializeField] private TextMeshProUGUI startButtonText;
    [SerializeField] private TextMeshProUGUI autoEquipButtonText;

    [SerializeField] private GameObject timeAttackDashBoard;
    [SerializeField] private GameObject scoreModeDashBoard;
    [SerializeField] private Transform missionIconParent;

    [SerializeField] private BoosterItemView[] boosterItemViews;
    
    private int stageCode;
    private string stageJsonData;
    
    public new class Params : Popup.Params
    {
        public ScoreModeStageSon scoreModeStageSon;
        public string stageJsonData;
        public Texture2D thumbnailTexure;
    }

    public override void OnOpen()
    {
        base.OnOpen();
        
        Params pB = this.paramBuffer as Params;
        this.stageCode = pB.scoreModeStageSon.Code;
        this.stageJsonData = pB.stageJsonData;
        
        this.InitThumbnailImage(pB);
        this.InitLocales(pB);
        this.InitDashBoard(pB);
    }
    
    private void InitDashBoard(Params p)
    {
        JObject obj = JObject.Parse(p.stageJsonData);
        JObject header = obj["header"] as JObject;
        int stageMode = null != header["mode"] ? (int)header["mode"] : 0;
        JArray clears = obj["clears"] as JArray;
        
        var type = p.scoreModeStageSon.StageType;
        bool isTimeAttack = type == 1;
        if (isTimeAttack)
        {
            this.timeAttackDashBoard.SetActive(true);
            this.scoreModeDashBoard.SetActive(false);
            
            int totalSec = (int)clears[3]["total"];
            if (3 < clears.Count)
            {
                this.timeAttackDashBoardHeaderValueText.text = LocaleController
                    .GetSystemLocale(412)
                    .Replace("{0}", totalSec.ToString());
            }
        }
        else
        {
            this.timeAttackDashBoard.SetActive(false);
            this.scoreModeDashBoard.SetActive(true);

            int index = 0;
            foreach (var jToken in clears)
            {
                this.missionIconParent.GetChild(0).gameObject.SetActive(true);
                
                var o = (JObject)jToken;
                Clear clear = new Clear();
                clear.FromJObject(o);

                string iconPath = GameStorage.StageStorage.GetClearIconName(clear.type);
                
                if (!string.IsNullOrEmpty(iconPath) && (clear.total != 0))
                {
                    var texture = Resources.Load(
                        "Blocks/MissionIcon/" + GameStorage.StageStorage.GetClearIconName(clear.type), 
                        typeof(Texture2D)) as Texture2D;
                    if(texture == null) continue;
                    
                    Transform itemTf = this.missionIconParent.GetChild(index);
                    itemTf.gameObject.SetActive(true);
                    itemTf.Find("Icon").GetComponent<Image>().sprite = Sprite.Create(
                        texture, 
                        new Rect(0, 0, texture.width, texture.height), 
                        new Vector2(0, 0)
                    );
                    itemTf.Find("Amount").GetComponent<TextMeshProUGUI>().text = clear.total.ToString();
                }

                index++;
            }
        }
    }

    private void InitLocales(Params p)
    {
        this.battleModeHeaderText.text = LocaleController.GetSystemLocale(400);
        this.levelHeaderText.text = LocaleController.GetSystemLocale(411)
            .Replace("{0}", p.scoreModeStageSon.Code.ToString());

        this.boosterItemHeaderText.text = LocaleController.GetSystemLocale(450);
        this.startButtonText.text = LocaleController.GetSystemLocale(415);
        this.autoEquipButtonText.text = LocaleController.GetSystemLocale(460);

        this.rank1ScoreHeaderText.text = LocaleController.GetSystemLocale(413);
        this.myScoreHeaderText.text = LocaleController.GetSystemLocale(414);
    }

    private void InitThumbnailImage(Params p)
    {
        float width = 515f;
        float height = 625f;
        this.thumbnailImage.sprite = Sprite.Create(
            p.thumbnailTexure, 
            new Rect(0.0f, 0.0f, width, height), 
            new Vector2(0.5f, 0.5f)
        );
    }

    public void OnClickStartBtn()
    {
        result.args = new StartResult(this.stageCode, this.stageJsonData);
        this.OnTriggerOk();
    }

    public class StartResult
    {
        public int stageCode;
        public string stageJsonText;

        public StartResult(int stageCode, string stageJsonText)
        {
            this.stageCode = stageCode;
            this.stageJsonText = stageJsonText;
        }
    }

    public void OnClickCloseBtn()
    {
        this.OnTriggerX();
    }
}
