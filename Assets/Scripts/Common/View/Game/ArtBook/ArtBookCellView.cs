using Snowballs.Client.Foundation;
using Snowballs.Client.Type;
using Snowballs.Client.View;
using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ArtBookCellView : EnhancedScrollerCellView
{
    [SerializeField] private Button button;
    [SerializeField] private RawImage background;

    [SerializeField] private Image topBackground;
    [SerializeField] private SpriteMulti topBackgroundSprites;

    [SerializeField] private Image topSpecialBackground;
    [SerializeField] private SpriteMulti topSpecialBackgroundSprites;

    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text specialTitle;

    [SerializeField] private TMP_Text level;

    [SerializeField] private GameObject lockImage;

    [SerializeField] private GameObject progress;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private GameObject complete;
    [SerializeField] private GameObject lobby;

    [SerializeField] private GameObject redDot;

    public GameObject TopBackgroundObj => this.topBackground.gameObject;
    public GameObject BackgroundObj => this.background.gameObject;

    public delegate Param OnGetParamDelegate(ArtBookCellView view, int dataIndex);
    OnGetParamDelegate onGetParamDelegate;

    public delegate void OnClickDelegate(ArtBookCellView view, int dataIndex);
    OnClickDelegate onClickDelegate;

    public enum EVENT
    {
        Item,
    }

    public class Param
    {
        public MagazineType type;

        public bool isAvailable;
        public bool isSetLobby;
        public bool isClear;

        public string progress;

        public string title;
        public string level;
        public WWWFile.DownloadPath background;

        public bool isRedDot;
    }
    public override void RefreshCellView()
    {
        if (this.onGetParamDelegate != null)
        {
            var p = this.onGetParamDelegate(this, this.dataIndex);
            this.lobby.gameObject.SetActive(p.isSetLobby);
            this.lockImage.gameObject.SetActive(!p.isAvailable);

            this.button.interactable = p.isAvailable;

            if (p.isAvailable)
            {
                if (p.type == MagazineType.Level)
                {
                    this.topBackground.sprite = this.topBackgroundSprites.GetSprite(0);
                    this.title.color = Color.white;
                    this.level.color = Color.white;
                }
                else
                {
                    this.topSpecialBackground.sprite = this.topSpecialBackgroundSprites.GetSprite(0);
                    this.title.color = Color.white;
                }
                    this.redDot.gameObject.SetActive(p.isRedDot);
                
            }
            else
            {
                if (p.type == MagazineType.Level)
                {
                    this.topBackground.sprite = this.topBackgroundSprites.GetSprite(1);
                    this.title.color = new Color(215 / 255f, 215 / 255f, 215 / 255f);
                    this.level.color = Color.black;
                }
                else
                {
                    this.topSpecialBackground.sprite = this.topSpecialBackgroundSprites.GetSprite(1);
                    this.title.color = new Color(255 / 255f, 255 / 255f, 255 / 255f);
                }

                this.redDot.gameObject.SetActive(false);
            }

            if (p.type == MagazineType.Level)
            {
                this.topBackground.gameObject.SetActive(true);
                this.topSpecialBackground.gameObject.SetActive(false);

                this.title.text = p.title;

            }
            else
            {
                this.topBackground.gameObject.SetActive(false);
                this.topSpecialBackground.gameObject.SetActive(true);

                this.specialTitle.text = p.title;
            }

            this.background.SetTexture(p.background, true);
 
            this.level.text = p.level;

            if(p.isClear)
            {
                this.complete.SetActive(true);
                this.progress.SetActive(false);
            }
            else
            {
                this.complete.SetActive(false);
                this.progress.SetActive(true);

                this.progressText.text = p.progress;
            }


        }
    }

    bool isInstantiate;

    public void SetData(OnGetParamDelegate onGetParamDelegate, OnClickDelegate onClickDelegate)
    {
        if (this.isInstantiate)
        {
            this.RefreshCellView();
            return;
        }

        this.onGetParamDelegate = onGetParamDelegate;
        this.onClickDelegate = onClickDelegate;

        this.isInstantiate = true;
        this.RefreshCellView();

    }

    public void OnClickItem(GameObject go)
    {

        if (this.onClickDelegate != null)
        {
            CommonProcessController.PlayButtonSound();
            this.onClickDelegate(this, this.dataIndex);
        }
    }

}
