using System;
using System.Collections.Generic;
using System.IO;
using com.snowballs.SWHJ.presenter;
using EnhancedUI.EnhancedScroller;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BeforeStartTestStagePopup : Popup, IEnhancedScrollerDelegate
{
    private List<BeforeStartTestStageRowGroupView.Params> _data;
    public float cellViewSize;
    
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;

    private string NORMAL_STAGE_PATH;
    private string STARWAY_STAGE_PATH;

    private List<string> normalStagePaths;
    private List<string> starWayStagePaths;
    
    [SerializeField] 
    private TMPro.TMP_Dropdown dropdownMenu;

    [SerializeField] 
    private TMPro.TMP_InputField inputMenu;

    [SerializeField] 
    private Button startButton;

    [SerializeField] 
    private TMPro.TextMeshProUGUI warningText;
    
    public new class Params : Popup.Params
    {
        
    }

    public override void OnOpen()
    {
        this.NORMAL_STAGE_PATH = AssetPathController.PATH_FOLDER_ASSETS + "Assets/STAGES/NORMAL/";
        this.STARWAY_STAGE_PATH = AssetPathController.PATH_FOLDER_ASSETS + "Assets/STAGES/STARWAY/";
        
        base.OnOpen();
    }

    public int GetNumberOfCells(EnhancedScroller scroller)
    {
        return this._data.Count;
    }

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        return this.cellViewSize;
    }

    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        BeforeStartTestStageRowGroupView cellView = scroller.GetCellView(cellViewPrefab) as BeforeStartTestStageRowGroupView;
        
        cellView.name = "Cell " + dataIndex.ToString();
        cellView.SetData(_data[dataIndex]);
        
        return cellView;
    }

    public void OnClickStartButton()
    {
        var inputField = this.inputMenu.GetComponent<TMP_InputField>();
        int stageNumber = -1;
        var stageType = this.dropdownMenu.value;
        
        int.TryParse(inputField.text, out stageNumber);

        if (stageType == -1)
        {
            warningText.text = "stage 번호를 입력해주세요";
            return;
        }
        
        if(!SBDataSheet.Instance.StageInfo.ContainsCode(stageNumber))
        {
            warningText.text = "해당 stage 파일을 찾을 수 없습니다.";
            return;
        }
        
        string fileFullPath = AssetPathController.PATH_FOLDER_ASSETS + 
                              SBDataSheet.Instance.StageInfo[stageNumber].CollectionAddress;

        if (!File.Exists(fileFullPath))
        {
            warningText.text = "해당 stage 파일을 찾을 수 없습니다.";
            return;
        }
        
        STAGEMODE selectedMode = (STAGEMODE)stageType;
        OnClickStageButton(selectedMode, stageNumber);
    }

    private void OnClickStageButton(STAGEMODE stagemode, int stageNumber)
    {
        this.OnTriggerOk();

        StageMode stageMode = stagemode == STAGEMODE.NORMAL ? StageMode.NORMAL : StageMode.CHALLENGE;
        StageDto stageDto = new StageDto(stageMode, stageNumber);
        InGameController.selectedStageNo = stageNumber;
        InGameController.selectedStageDto = stageDto;
        InGameController.isTestStageMode = true;
        InGameController.isScoreModeSelected = false;
        
        GameScene.Instance.GoodsView.gameObject.SetActive(false);
        GameScene.Instance.MaskController.OnFadeIn(false, () =>
        {
            List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();
                        
            int loadingImageIndex = UnityEngine.Random.Range(1, 16);
            var imagePath = TextureController.GetTexturePath(SBDataSheet.Instance.TutorialResource[loadingImageIndex]);
            pathList.Add(imagePath);

            TextureController.PreloadTexture(pathList, (result) =>
            {
                //로비로 이동
                IngameDesPopup.Params p = new IngameDesPopup.Params();
                p.interval = 2f;
                p.stageLevel = 1;
                p.imagePath = imagePath;

                SceneController.OpenScene(SceneController.Scene.InGame, () =>
                {
                    GameScene.Instance.MaskController.OffMask();
                    Popup.Load("Loading/IngameLoadingPopup", p, (popup, result) =>
                    {
                        GameScene.Instance.sceneCam.enabled = false;
                        InGameController.IsInGameCameraOn = true;
                        
                        GameScene.Instance.UnLockBackButton();
                    });
                });
            });
        });
    }
    
    public enum STAGEMODE
    {
        NORMAL = 0,
        STARWAY = 1
    }
}
