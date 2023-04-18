using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using UnityEngine;

namespace com.snowballs.Controller
{
    public class IngameCardSkillController : BaseIngameCardSkillController
    {
        [SerializeField] 
        private IngameCardSmallView[] cardSmallViews;

        public override void Init(Params p)
        {
            base.Init(p);

            if(this.leaderCards == null || SBDataSheet.Instance.CardSkill == null) return;

            for (int i = 0; i < this.leaderCards.Count; i++)
            {
                this.cardSmallViews[i].gameObject.SetActive(true);

                if (this.leaderCards[i] == null)
                {
                    this.cardSmallViews[i].SetEmptySlot();
                }
                else
                {
                    int cardID = leaderCards[i].CardData.Code;
                
                    //해당 CardID의 SkillSet을 찾는다.
                    CardInfoSon cardInfo = SBDataSheet.Instance.CardInfoSon[cardID];
                    List<CardSkillSetSon> cardSkillSet = cardInfo.GetCardSkillSet();
                    
                    if(cardSkillSet == null) continue;
                    
                    //SkillSet에서 내 등급에 해당하는 Skill 정보를 찾는다.
                    CardSkillSetSon targetSkillSet = cardSkillSet.Find(
                        x => x.GradeType == (int)leaderCards[i].grade
                    );

                    if(targetSkillSet == null) continue;
                    
                    CardSkill cardSkill = targetSkillSet.GetCardSkillBySkillType();
                    
                    //card image Param 세팅
                    MyCardStorage.CardItem cardItem = new MyCardStorage.CardItem(leaderCards[i].Raw);
                    var cardViewParam = ViewController.GetLargeCardView(cardItem);
                    CardView cardView = this.cardSmallViews[i];
                    cardView.Refresh(cardViewParam);
                    
                    //skill 관련 Param 세팅
                    IngameCardSmallView.Params cardSkillViewParam = new IngameCardSmallView.Params();
                    cardSkillViewParam.onClick = this.OnClickCard;
                    cardSkillViewParam.index = i;
                    cardSkillViewParam.cardSkillCode = cardSkill.Code;
                    cardSkillViewParam.cardSkillSet = targetSkillSet;
                    cardSkillViewParam.ingameController = p.inGameController;
                    // cardSkillViewParam.cardTransform = this.cardWorldPos[i].transform;
                    cardSkillViewParam.cardViewBaseParam = cardViewParam;
                    
                    //skill 관련 프리팹 찾아 전달하기
                    string effectFileLocaleName = "CardSkillEffect_04";
                    //todo. asset string 값 연동
                    effectFileLocaleName = "Fx_SkillBlock";
                    
                    StringBuilder idlePrefabPath = new StringBuilder()
                        .Append("Prefabs/CardSkillEffect/")
                        .Append(effectFileLocaleName)
                        .Append("_Idle");
                    
                    StringBuilder tailPrefabPath = new StringBuilder()
                        .Append("Prefabs/CardSkillEffect/")
                        .Append(effectFileLocaleName)
                        .Append("_Tail");
                    
                    cardSkillViewParam.blockGlowPrefab = Resources.Load(idlePrefabPath.ToString()) as GameObject;
                    cardSkillViewParam.skillTailPrefab = Resources.Load(tailPrefabPath.ToString()) as GameObject;
                    
                    //card skill icon 세팅
                    string localeAddress = SBDataSheet.Instance
                        .CardExtraResource[cardSkill.IconImage]
                        .Address;
                    string fileAddress = AssetPathController.PATH_FOLDER_ASSETS + localeAddress;
                    
                    WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                        WWWFile.TYPE.Bytes, String.Empty, fileAddress);
                    var tmp = i;
                    TextureController.GetTexture(downloadPath, false, (boolRes, texture) =>
                    {
                        if (boolRes)
                        {
                            cardSkillViewParam.skillIconTexture = texture;
                        }
                        
                        localeAddress = SBDataSheet.Instance.ProfileResource[cardInfo.SkillBlockIcon].Address;
                        fileAddress = AssetPathController.PATH_FOLDER_ASSETS + localeAddress;
                        downloadPath = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, String.Empty, fileAddress);
                        TextureController.GetTexture(downloadPath, false, (_boolRes, _texture) =>
                        {
                            if (_boolRes)
                            {
                                cardSkillViewParam.skillBlockTexture = _texture;
                            }

                            int skillBlockFlinkResourceCode = SBDataSheet.Instance
                                .CardGradeSon[targetSkillSet.GradeType]
                                .SkillRange;
                            localeAddress = SBDataSheet.Instance.CardExtraResource[skillBlockFlinkResourceCode].Address;
                            fileAddress = AssetPathController.PATH_FOLDER_ASSETS + localeAddress;
                            downloadPath = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, String.Empty, fileAddress);
                            
                            TextureController.GetTexture(downloadPath, false, (__boolRes, __texture) =>
                            {
                                if (__boolRes)
                                {
                                    cardSkillViewParam.skillBlockBeforeRemoveEffectTexture = __texture;
                                }
                                this.cardSmallViews[tmp].Refresh(cardSkillViewParam);
                            });
                        });
                    });
                }
            }
            
            for (int i = this.leaderCards.Count; i < 3; i++)
            {
                this.cardSmallViews[i].gameObject.SetActive(true);
                this.cardSmallViews[i].SetEmptySlot();
            }
        }

        private void OnClickCard(IngameCardSmallView.Params obj)
        {
            if (BaseController.stageController.isIdling)
                this.onClickCard?.Invoke(obj);
        }
    }
}
