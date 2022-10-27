using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using EnhancedUI.EnhancedScroller;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

public class BeforeStartScoreModePopup : Popup
{
    [SerializeField] private HorizontalScrollSnap horizontalScrollSnap;
    [SerializeField] private BeforeStartScroeModeStageScroller stageViewScroller;
    
    [SerializeField] private GameObject seasonInfoView;
    [SerializeField] private Transform content;
    
    public new class Params : Popup.Params { }

    public override void OnOpen()
    {
        base.OnOpen();
        
        Params pB = this.paramBuffer as Params;
        this.SetDummyData();
        StartCoroutine(this.SetDummyStageData());
    }

    private void SetDummyData()
    {
        //item 0
        {
            GameObject infoViewObj = Instantiate(seasonInfoView, content);
            SeasonInfoView infoView = infoViewObj.GetComponent<SeasonInfoView>();
            SeasonInfoView.Param viewParam = new SeasonInfoView.Param();
            viewParam.itemIndex = 0;
            viewParam.headerText = "The World 시즌 1";
            viewParam.seasonTerm = "진행 기간 : 2022.10.01 ~ 2022.10.08";
            viewParam.seasonCalcTerm = "정산 기간 : 2022.10.09 ~ 2022.10.16";
            viewParam.state = SeasonInfoView.State.END;
            infoView.Refresh(viewParam);
            
            this.horizontalScrollSnap.AddChild(infoViewObj);
        }

        //item 1
        {
            GameObject infoViewObj = Instantiate(seasonInfoView, content);
            SeasonInfoView infoView = infoViewObj.GetComponent<SeasonInfoView>();
            SeasonInfoView.Param viewParam = new SeasonInfoView.Param();
            viewParam.itemIndex = 1;
            viewParam.headerText = "The World 시즌 2";
            viewParam.seasonTerm = "진행 기간 : 2022.10.17 ~ 2022.10.24";
            viewParam.seasonCalcTerm = "정산 기간 : 2022.10.24 ~ 2022.10.30";
            viewParam.state = SeasonInfoView.State.ACTIVE;
            infoView.Refresh(viewParam);
            
            this.horizontalScrollSnap.AddChild(infoViewObj);
        }

        this.horizontalScrollSnap.StartingScreen = 1;
    }

    private IEnumerator SetDummyStageData()
    {
        string[] stageFiles = System.IO.Directory.GetFiles(AssetPathController.PATH_FOLDER_SCOREMODE_STAGEFILES.ToString(), "*.json");
        
        List<BeforeStartScroeModeStageScroller.Data> data = new List<BeforeStartScroeModeStageScroller.Data>();
        Coroutine[] coroutines = new Coroutine[stageFiles.Length];
        
        for (int i = 0; i < stageFiles.Length; i++)
        {
            string fileFullPath = stageFiles[i];
            coroutines[i] = StartCoroutine(_SubTask(fileFullPath, i));
        }
        
        foreach (Coroutine routine in coroutines)
        {
            yield return routine;
        }

        this.stageViewScroller.scoreModePopup = this;
        this.stageViewScroller.Refresh(data);

        IEnumerator _SubTask(string stageFullPath, int dataIndex)
        {
            bool isFinished = false;
            
            System.IO.FileInfo fi = null;
            
            BeforeStartScroeModeStageScroller.Data newData = new BeforeStartScroeModeStageScroller.Data();
            newData.headerText = "레벨 " + dataIndex;
            newData.rank1ScoreText = "Score : 999,999,999";
            newData.myScoreText = "Score : 1,500";
            
            newData.tweenType = Ease.OutQuint;
            newData.collapsedSize = 100;
            newData.expandedSize = 400;

            newData.isExpanded = false;
            
            try
            {
                fi = new System.IO.FileInfo(stageFullPath);
                var fileName = System.IO.Path.GetFileName(fi.FullName);
                
                string imageFullPath = AssetPathController.PATH_FOLDER_ASSET_THUMBNAILE_IMAGES + System.IO.Path.GetFileNameWithoutExtension(fileName) + ".png";
                if (System.IO.File.Exists(imageFullPath))
                {
                    WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                        WWWFile.TYPE.Bytes, 
                        String.Empty,  
                        imageFullPath
                    );

                    TextureController.GetTexture(downloadPath, false, (boolRes, texture) =>
                    {
                        newData.thumbnailTexture = texture;
                        isFinished = true;
                    });
                }
            }
            catch (System.IO.FileNotFoundException e)
            {
                isFinished = true;
                SBDebug.LogWarning(e.Message);
            }
            
            yield return new WaitUntil(() => isFinished);

            data.Add(newData);
        }
        yield return null;
    }

    public override void OnTriggerOk()
    {
        base.OnTriggerOk();
    }
}
