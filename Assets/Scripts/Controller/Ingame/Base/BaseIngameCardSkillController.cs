using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;

using Artistar.Puzzle.Core;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using Snowballs.Sheets.Data;
using System.Linq;

public class BaseIngameCardSkillController : BaseController
{
    protected List<MyCardStorage.CardItem> leaderCards;
    protected List<MyCardStorage.CardItem> battleCards;
    protected Action<IngameCardSmallView.Params> onClickCard;
    private System.Random Random = new System.Random();
    private Cell selectedCell;

    //초기화에 필요한 인자 전달
    public class Params
    {
        public InGameController inGameController;
        public Action<IngameCardSmallView.Params> onClickCard;
        
        public int cardSkillCode;
        public CardSkillSetSon cardSkillSet;

        public bool isScoreModeSelected;
        
        public Texture2D skillBlockTexture;
        public Texture2D skillBlockBeforeRemoveEffectTexture;
        
        public Transform tf;
        public CardSkillMatchResult match;
        public GameObject tailPrefab;
        public GameObject glowPrefab;
    }

    public void OnClickCard(
        int cardSkillCode, 
        CardSkillSetSon cardSkillSet, 
        Transform cardPos, 
        GameObject tailPrefab, 
        GameObject glowPrefab,
        Texture2D skillBlockTexture,
        Texture2D skillBlockBeforeRemoveEffectTexture,
        bool isScoreModeSelected)
    {
        var result = this.Analyse(cardSkillCode);
        
        Params args = new Params();
        args.match = result;
        args.cardSkillCode = cardSkillCode;
        args.cardSkillSet = cardSkillSet;
        
        args.skillBlockTexture = skillBlockTexture;
        args.skillBlockBeforeRemoveEffectTexture = skillBlockBeforeRemoveEffectTexture;
        
        args.tf = cardPos;
        args.glowPrefab = glowPrefab;
        args.tailPrefab = tailPrefab;
        args.isScoreModeSelected = isScoreModeSelected;
        StartCoroutine(this.AttackCardSkill(args));
    }
    private IEnumerator AttackCardSkill(Params args)
    {
        List<Cell> cells = this.getNormalCells();
        this.selectedCell = null;
        if (0 < cells.Count)
        {
            yield return new WaitUntil(() => CheckBlock(cells));
            this.ingameController.SkillActiveAnim(() =>
            {
                StartCoroutine(SetCardSkillBlock(BlockType.CardSkill, args, this.selectedCell));
            });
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
    
    private IEnumerator SetCardSkillBlock(BlockType type,Params args,Cell cell)
    {
        StageController sc = this.stageController;
        
        yield return new WaitUntil( ()=>cell.block!=null);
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

                yield return new WaitUntil(() => isFinishedMove);
            }

            yield return StartCoroutine(controller.Explode());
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
        }
        // 정지상태 해제
        this.stageController.isSkillPlaying = false;
    }

    private Stage stage => Stage.singleton;
    private InGameController ingameController;
    
    StageController stageController { get { return GameObject.Find("Stage").GetComponent<StageController>(); }}
    
    // 일반블록을 가진 셀을 모두 얻고
    private List<Cell> getNormalCells()
    {
        List<Cell> cells = new List<Cell>();
        // 일반블록을 가진 셀을 모두 얻고
        for (int r = 0; r < this.stage.rowCount; r++)
        for (int c = 0; c < this.stage.colCount; c++)
            if (null != this.stage.cells[r, c].block &&
                CellType.Alive == this.stage.cells[r, c].type &&
                this.stage.cells[r, c].block.IsNormal &&
                BlockState.Fixed == this.stage.cells[r, c].block.state &&
                this.stage.cells[r, c].topBlock == null)
                cells.Add(this.stage.cells[r, c]);
        return cells;
    }
    
    private CardSkillMatchResult Analyse(int type, int method = 2)
    {
        CardSkillType cktype = (CardSkillType)type;
        CardSkillMatch match = new CardSkillMatch(this.stage);
        CardSkillMatchResult result = 2 == method ? match.Analyse2(cktype) : match.Analyse(cktype);
        return result;
    }

    //초기화
    public virtual void Init(Params p)
    {
        MyCardStorage myCardStorage = GameStorage.Instance.GetStorage<MyCardStorage>();
        var leaderCards = myCardStorage.LeaderCards;
     
        this.leaderCards = leaderCards;

        var battleLeaderCards = myCardStorage.BattleLeaderCards;
        this.battleCards = battleLeaderCards.ToArray().ToList();

        this.ingameController = p.inGameController;
        this.onClickCard = p.onClickCard;
    }
    
    public List<MyCardStorage.CardItem> LeaderCards => this.leaderCards;
    public List<MyCardStorage.CardItem> BattleCards => this.battleCards;
}
