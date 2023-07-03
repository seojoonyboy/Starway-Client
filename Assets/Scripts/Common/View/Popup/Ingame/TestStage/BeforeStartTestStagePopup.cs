using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using com.snowballs.SWHJ.presenter;
using EnhancedUI.EnhancedScroller;
using Newtonsoft.Json.Linq;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using UnityEngine;

public class BeforeStartTestStagePopup : Popup, IEnhancedScrollerDelegate
{
    private List<BeforeStartTestStageRowGroupView.Params> _data;
    public float cellViewSize;
    
    [SerializeField] private EnhancedScroller scroller;
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;

    private string NORMAL_STAGE_PATH;
    private string STARWAY_STAGE_PATH;

    private List<string> normalStagePaths;
    private List<string> starWayStagePaths;

    [SerializeField] private GameObject step1Modal;
    [SerializeField] private GameObject step2Modal;

    public new class Params : Popup.Params
    {
        
    }

    public override void OnOpen()
    {
        this.NORMAL_STAGE_PATH = AssetPathController.PATH_FOLDER_ASSETS + "Assets/STAGES/NORMAL/";
        this.STARWAY_STAGE_PATH = AssetPathController.PATH_FOLDER_ASSETS + "Assets/STAGES/STARWAY/";
        
        base.OnOpen();
        
        this.step1Modal.SetActive(true);
        this.step2Modal.SetActive(false);

        this.scroller.Delegate = this;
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

    public void OnClickCategory(int index = 0)
    {
        this.step2Modal.SetActive(true);
        this.LoadData((STAGEMODE)index);
    }

    private void LoadData(STAGEMODE stagemode = STAGEMODE.NORMAL)
    {
        var pB = paramBuffer as Params;
        this._data = new List<BeforeStartTestStageRowGroupView.Params>();

        string[] filePaths;
        List<List<string>> slicedList;
        
        switch (stagemode)
        {
            case STAGEMODE.NORMAL:
                var subDirectories = Directory.GetDirectories(this.NORMAL_STAGE_PATH);
                foreach (string subDirectory in subDirectories)
                {
                    this.normalStagePaths = new List<string>();
                    
                    filePaths = Directory.GetFiles(subDirectory);
                    foreach (string filePath in filePaths)
                    {
                        this.normalStagePaths.Add(filePath);
                    }
                    slicedList = this.normalStagePaths.Slice(4);
                    foreach (var subList in slicedList)
                    {
                        BeforeStartTestStageRowGroupView.Params rowGroupParam = 
                            new BeforeStartTestStageRowGroupView.Params();
                        rowGroupParam.filePaths.AddRange(subList);
                        rowGroupParam.onClick = this.OnClickStageButton;
                        rowGroupParam.stageMode = STAGEMODE.NORMAL;
                        this._data.Add(rowGroupParam);
                    }
                }
                break;
            case STAGEMODE.STARWAY:
                this.starWayStagePaths = new List<string>();
                filePaths = Directory.GetFiles(this.STARWAY_STAGE_PATH);
                foreach (string filePath in filePaths)
                {
                    this.starWayStagePaths.Add(filePath);
                }
                
                slicedList = this.starWayStagePaths.Slice(4);
                foreach (var subList in slicedList)
                {
                    BeforeStartTestStageRowGroupView.Params rowGroupParam = 
                        new BeforeStartTestStageRowGroupView.Params();
                    rowGroupParam.filePaths.AddRange(subList);
                    rowGroupParam.onClick = this.OnClickStageButton;
                    rowGroupParam.stageMode = STAGEMODE.STARWAY;
                    this._data.Add(rowGroupParam);
                }
                break;
        }
        this.scroller.ReloadData();
    }

    private void OnClickStageButton(STAGEMODE stagemode, string path)
    {
        this.OnTriggerOk();
        
        SBDebug.Log($"<color=yellow>On Click Stage Button : {path}</color>");
        string stageNoStr = Path.GetFileNameWithoutExtension(path).Split('_')[1];
        SBDebug.Log($"fileName : {stageNoStr}");

        Int32 stageNo = -1;
        Int32.TryParse(stageNoStr, out stageNo);

        StageMode stageMode = stagemode == STAGEMODE.NORMAL ? StageMode.NORMAL : StageMode.CHALLENGE;
        StageDto stageDto = new StageDto(stageMode, stageNo);
        InGameController.selectedStageNo = stageNo;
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
