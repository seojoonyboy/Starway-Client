using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using Artistar.Puzzle.Core;
using com.snowballs.Etc;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using Cysharp.Threading.Tasks;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using UnityEngine;
using CardSkill = Snowballs.Sheets.Data.CardSkill;

namespace com.snowballs.Controller
{
    public class IngameCardSkillController : BaseIngameCardSkillController
    {
        [SerializeField] 
        private IngameCardSmallView[] cardSmallViews;
        private Cell selectedCell;
        private CancellationTokenSource explodeCts;
        public override void Init(Params p)
        {
            base.Init(p);

            explodeCts = new CancellationTokenSource();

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
                    cardSkillViewParam.cardSlotIndex = i;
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
                    cardSkillViewParam.cardSkillDesc = LocaleController.GetCardProfileLocale(cardSkill.DesLocale);
                    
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

        private void OnClickCard(GameObject cardObj, IngameCardSmallView.Params obj)
        {
            if (BaseController.stageController.isIdling && !this.ingameController.isGameOverPopupAppeared)
                this.onClickCard?.Invoke(obj);
        }
        
        public void OnClick(
            int cardSlotIndex,
            int cardSkillCode, 
            CardSkillSetSon cardSkillSet, 
            Transform cardPos, 
            GameObject tailPrefab, 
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
            args.tailPrefab = tailPrefab;
            args.isScoreModeSelected = isScoreModeSelected;
            
            this.AttackCardSkill(args).Forget();
        }

        private bool isSkillCanceled = false;
        private async UniTask AttackCardSkill(Params args)
        {
            this.isSkillCanceled = false;
            
            List<Cell> cells = getNormalCells();
            this.selectedCell = null;
            if (0 < cells.Count)
            {
                this.stageController.lockInput = true;
                this.cardSmallViews[args.cardSlotIndex].ButtonComp.interactable = false;
                this.ingameController.SkillFocusModeOn(
                    this.ingameController.CardViews[args.cardSlotIndex], 
                    cells, 
                    () =>
                {
                    SBDebug.Log("Cancel Skill");
                    isSkillCanceled = true;
                    this.stageController.lockInput = false;
                    this.cardSmallViews[args.cardSlotIndex].ButtonComp.interactable = true;
                });

                await UniTask.WaitUntil(() => CheckBlock(cells) || isSkillCanceled);
                this.ingameController.SkillFocusModeOff();

                //스킬 실제 사용시
                if (!isSkillCanceled)
                {
                    this.stage.skillFever = 0;
                    this.cardSmallViews[args.cardSlotIndex].SetUsedState();
                    this.ingameController.SkillActiveAnim(() =>
                    {
                        SkillLog.Instance.UseCard(args.cardSkillSet);
                        SetCardSkillBlock(BlockType.CardSkill, args, this.selectedCell).Forget();

                        this.cardSmallViews[args.cardSlotIndex].transform.localScale = Vector3.one;
                        this.cardSmallViews[args.cardSlotIndex].ButtonComp.interactable = true;
                    });
                }
                else
                {
                    this.stageController.isSkillPlaying = false;
                    this.cardSmallViews[args.cardSlotIndex].transform.localScale = Vector3.one;
                    this.cardSmallViews[args.cardSlotIndex].ButtonComp.interactable = true;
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

                // TODO: 카드스킬 소요됨을 메모리에 넣는다.
                if (args != null)
                {
                    bool isFinishedMove = false;
                    IngameCardSkillEffectView.Params skillEffectParams = new IngameCardSkillEffectView.Params();
                    skillEffectParams.tailPrefab = args.tailPrefab;

                    Vector2 targetPos = GetPositionByMatrix(cell.row, cell.col);
                    skillEffectParams.moveTo = new Vector3(targetPos.x, targetPos.y, 0);

                    skillEffectParams.from = args.tf.gameObject.transform.position;
                    skillEffectParams.parent = sc.transform;

                    GameObject effectPrefab = Resources.Load("Prefabs/Game/Scene/Ingame/Effect") as GameObject;
                    GameObject effectObj = Instantiate(effectPrefab);
                    IngameCardSkillEffectView effectView = effectObj.GetComponent<IngameCardSkillEffectView>();

                    if (args.isScoreModeSelected)
                    {
                        isFinishedMove = true;
                        Destroy(effectObj);
                    }
                    else
                    {
                        effectView.GetComponent<IngameCardSkillEffectView>()
                            .OnMove(skillEffectParams, () =>
                            {
                                isFinishedMove = true;
                                Destroy(effectObj);
                            });
                    }

                    await UniTask.WaitUntil(() => isFinishedMove);
                }
                await controller.Explode();
                cell.block = null;

                // 카드 스킬 블록을 생성한 후.
                Block newBlock = Block.FactorySpecial(type);

                // 셀에 넣어준다.
                newBlock.skillBlockTexture = args?.skillBlockTexture;
                newBlock.skillBlockBeforeRemoveEffectTexture = args?.skillBlockBeforeRemoveEffectTexture;

                var newBlockController = BlockController.Create(newBlock, cell.row, cell.col);
                if (args != null)
                {
                    GameObject glowEffectObj = Instantiate(args.glowPrefab,
                        newBlockController.transform.GetChild(0).transform);
                    glowEffectObj.name = "glowEffectObj";
                    // SelfDestroy selfDestroy = glowEffectObj.AddComponent<SelfDestroy>();
                    // selfDestroy.interval = 3.0f;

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
