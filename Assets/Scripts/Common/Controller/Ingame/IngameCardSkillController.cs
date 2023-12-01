using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using Artistar.Puzzle.Core;
using Snowballs.Client.Etc;
using Snowballs.Client.Model;
using Snowballs.Client.View;
using Snowballs.Client.Ext.Event;
using Cysharp.Threading.Tasks;
using Snowballs.Client.Controller;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using UnityEngine;
using CardSkill = Snowballs.Sheets.Data.CardSkill;

namespace Snowballs.Client.Controller
{
    public class IngameCardSkillController : BaseIngameCardSkillController
    {
        [SerializeField] 
        private PuzzleCard[] puzzleCards;
        private Cell selectedCell;
        private CancellationTokenSource explodeCts;
        public override void Init(Params p)
        {
            base.Init(p);

            explodeCts = new CancellationTokenSource();

            if(this.leaderCards == null || SBDataSheet.Instance.CardSkill == null) return;

            for (int i = 0; i < this.leaderCards.Count; i++)
            {
                this.puzzleCards[i].gameObject.SetActive(true);

                if (this.leaderCards[i] == null)
                {
                    this.puzzleCards[i].SetEmptyCard();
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
                    var cardViewParam = ViewController.GetSmallCardView(cardItem);
                    CardView cardView = this.puzzleCards[i].CardView;
                    cardView.Refresh(cardViewParam);
                    
                    //skill 관련 Param 세팅
                    PuzzleCard.IngameParams cardSkillViewParam = new PuzzleCard.IngameParams();
                    cardSkillViewParam.onClick = this.OnClickCard;
                    cardSkillViewParam.cardIndex = i;
                    cardSkillViewParam.cardSkillCode = cardSkill.Code;
                    cardSkillViewParam.cardSkillSetSon = targetSkillSet;
                    cardSkillViewParam.ingameController = p.inGameController;
                    // cardSkillViewParam.cardTransform = this.cardWorldPos[i].transform;
                    cardSkillViewParam.cardViewParams = cardViewParam;
                    
                    //skill 관련 프리팹 찾아 전달하기
                    string effectFileLocaleName = "CardSkillEffect_04";
                    //todo. asset string 값 연동
                    effectFileLocaleName = "Fx_SkillBlock";
                    
                    StringBuilder idlePrefabPath = new StringBuilder()
                        .Append("Prefabs/CardSkillEffect/Fx_SkillBlock_StarWay");
                    
                    cardSkillViewParam.blockGlowPrefab = Resources.Load(idlePrefabPath.ToString()) as GameObject;
                    cardSkillViewParam.cardSkillDesc = LocaleController.GetCardProfileLocale(cardSkill.DesLocale);
                    cardSkillViewParam.showCardSkillIcon = true;
                    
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
                                this.puzzleCards[tmp].OnRefresh(cardSkillViewParam);
                            });
                        });
                    });
                }
            }
            
            for (int i = this.leaderCards.Count; i < 3; i++)
            {
                this.puzzleCards[i].gameObject.SetActive(true);
                this.puzzleCards[i].SetEmptyCard();
            }
        }

        private void OnClickCard(GameObject cardObj, PuzzleCard.IngameParams obj)
        {
            if (BaseController.stageController.isIdling && !this.ingameController.isGameOverPopupAppeared)
                this.onClickCard?.Invoke(obj);
        }
        
        public void OnClick(
            int cardSlotIndex,
            int cardSkillCode, 
            CardSkillSetSon cardSkillSet, 
            Transform cardPos, 
            GameObject glowPrefab,
            Texture2D skillBlockTexture,
            Texture2D skillBlockBeforeRemoveEffectTexture,
            bool isScoreModeSelected)
        {
            var result = Analyse(cardSkillCode);
        
            Params args = new Params();
            args.cardSlotIndex = cardSlotIndex;
            
            args.match = result;
            args.cardSkillCode = cardSkillCode;
            args.cardSkillSet = cardSkillSet;
        
            args.skillBlockTexture = skillBlockTexture;
            args.skillBlockBeforeRemoveEffectTexture = skillBlockBeforeRemoveEffectTexture;
        
            args.tf = cardPos;
            args.glowPrefab = glowPrefab;
            args.isScoreModeSelected = isScoreModeSelected;
            
            this.AttackCardSkill(args).Forget();
        }

        private bool isSkillCanceled = false;
        
        //인게임 카드 클릭시 [포커스 시작]
        private async UniTask AttackCardSkill(Params args)
        {
            this.isSkillCanceled = false;
            
            List<Cell> cells = getNormalCells();
            this.selectedCell = null;
            if (0 < cells.Count)
            {
                this.stageController.lockInput = true;
                this.puzzleCards[args.cardSlotIndex].ButtonComp.interactable = false;
                this.ingameController.SkillFocusModeOn(
                    this.ingameController.puzzleCards[args.cardSlotIndex], 
                    cells, 
                    () =>
                {
                    SBDebug.Log("Cancel Skill");
                    isSkillCanceled = true;
                    this.stageController.lockInput = false;
                    this.puzzleCards[args.cardSlotIndex].ButtonComp.interactable = true;
                });

                await UniTask.WaitUntil(() => CheckBlock(cells) || isSkillCanceled);


                //카드 스킬 실제 사용
                if (!isSkillCanceled)
                {
                    CommonProcessController.PlayVoice(AudioController.VoiceBundle.UseCardSkill);
                    
                    this.stage.skillFever = 0;
                    this.puzzleCards[args.cardSlotIndex].SetUsedState();
                    this.ingameController.SkillActiveAnim(
                        () =>
                        {
                            SkillLog.Instance.UseCard(args.cardSkillSet);
                            SetCardSkillBlock(BlockType.CardSkill, args, this.selectedCell).Forget();

                            this.puzzleCards[args.cardSlotIndex].transform.localScale = Vector3.one;
                            this.puzzleCards[args.cardSlotIndex].ButtonComp.interactable = true;
                            
                            this.puzzleCards[args.cardSlotIndex].ActiveGlowEffect();
                            
                            //포커스 상태 종료
                            this.ingameController.SkillFocusModeOff();
                        }
                    );
                }
                //카드 스킬 취소
                else
                {
                    this.stageController.isSkillPlaying = false;
                    this.puzzleCards[args.cardSlotIndex].transform.localScale = Vector3.one;
                    this.puzzleCards[args.cardSlotIndex].ButtonComp.interactable = true;
                    
                    BroadcastTunnel<string, int>.Notify("com.snowballs.CancelSkillCard", args.cardSlotIndex);
                    this.ingameController.SkillFocusModeOff();
                }
            }
        }
        
        private bool CheckBlock(List<Cell> cells)
        {
            int row;
            int col;
            if (Input.GetMouseButtonDown(0))
            {
                var ok = this.GetMaxtrixByInput(out row, out col);
                this.selectedCell = null;
                foreach (var normalCells in cells.Where(normalCells => normalCells.row == row && normalCells.col == col))
                {
                    this.selectedCell = this.stage.GetCellSafely(row, col);
                }
            }
            return this.selectedCell != null;
        }
        
        private async UniTask SetCardSkillBlock(BlockType type,Params args,Cell cell)
        {
            StageController sc = this.stageController;

            await UniTask.WaitUntil(() => cell.block != null);
            //yield return new WaitUntil( ()=>cell.block!=null);
            Block oldBlock = cell.block;
            
            oldBlock.state = BlockState.Floating;
            this.selectedCell = null;
            try
            {
                // 기존 블록을 폭파시키고
                BlockController controller = sc.FindBlockController(oldBlock);

                await controller.Explode();
                cell.block = null;

                // 카드 스킬 블록을 생성한 후.
                Block newBlock = Block.FactorySpecial(type);
                newBlock.skillCardIndex = args.cardSlotIndex;
                
                // 셀에 넣어준다.
                newBlock.skillBlockTexture = args?.skillBlockTexture;
                newBlock.skillBlockBeforeRemoveEffectTexture = args?.skillBlockBeforeRemoveEffectTexture;

                var newBlockController = BlockController.Create(newBlock, cell.row, cell.col);
                if (args != null)
                {
                    SkillBlockEffectView skillBlockEffectView = newBlockController
                        .GetComponentInChildren<SkillBlockEffectView>();
                    skillBlockEffectView.ActiveEffect(args.cardSlotIndex);

                    newBlock.cardGrade = args.cardSkillSet.GradeType;
                    newBlock.cardSkillCode = args.cardSkillCode;
                }

                this.stage.AddBlock(cell, newBlock);

            }
            finally
            {
                oldBlock.state = BlockState.Fixed;
                this.stageController.lockInput = false;
            }
            // 정지상태 해제
            this.stageController.isSkillPlaying = false;
        }
    }
}
