using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

using Artistar.Puzzle.Core;
using com.snowballs.SWHJ.client.view;

public class CardSkillController : BaseController
{
    [SerializeField] private Camera UICamera;
    private System.Random Random = new System.Random();

    public bool isCardUsed = false;
    public void OnClickCardSkill(
        int type, 
        Transform cardPos, 
        GameObject flashPrefab, 
        GameObject tailPrefab, 
        GameObject hitPrefab)
    {
        var result = this.Analyse(type);
        
        AttackCardSkillArgs args = new AttackCardSkillArgs();
        args.match = result;
        args.tf = cardPos;
        args.flashPrefab = flashPrefab;
        args.tailPrefab = tailPrefab;
        args.hitPrefab = hitPrefab;
        StartCoroutine(this.AttackCardSkill(args));
    }
    
    public void OnClickCardSkill(int type)
    {
        var result = this.Analyse(type);
        // TODO: 여기에 카드스킬 소모되었음을 넣어줘야 한다.
        // NOTE: 카드스킬은 턴을 소모하지 않는다.
        // 셀내에 있는 블록을 어덱차감 적용한다.
        AttackCardSkillArgs args = new AttackCardSkillArgs();
        args.match = result;
        StartCoroutine(this.AttackCardSkill(args));
    }

    public void OnClickCardSkillForAutoplay(int type)
    {
        var result = this.Analyse(type, 1);
        // TODO: 여기에 카드스킬 소모되었음을 넣어줘야 한다.
        this.stage.skillFever = 0;
        // NOTE: 카드스킬은 턴을 소모하지 않는다.
        // 셀내에 있는 블록을 어덱차감 적용한다.
        AttackCardSkillArgs args = new AttackCardSkillArgs();
        args.match = result;
        StartCoroutine(this.AttackCardSkill(args));
    }


    private CardSkillMatchResult Analyse(int type, int method = 2)
    {
        CardSkillType cktype = (CardSkillType)type;
        CardSkillMatch match = new CardSkillMatch(this.stage);
        CardSkillMatchResult result = 2 == method ? match.Analyse2(cktype) : match.Analyse(cktype);
        return result;
    }

    public class AttackCardSkillArgs
    {
        public Transform tf;
        public CardSkillMatchResult match;
        public GameObject flashPrefab;
        public GameObject tailPrefab;
        public GameObject hitPrefab;
    }
    
    private IEnumerator AttackCardSkill(AttackCardSkillArgs args)
    {
        StageController sc = stageController;
        List<TemporatedCell> temps = new List<TemporatedCell>();
        
        // 폭파해야 할 셀들을 락 걸고
        _AddLock(args.match.cells);
        
        // 날라가는 이펙트를 보여주고
        if (args.tf != null)
            yield return TailEffectTask(args);
        
        try {

            // 1.탑(감옥창살) 블록 처리하고
            var tmpCells = new List<Cell>();
            foreach (Cell cell in args.match.cells) {
                if (null != cell.topBlock) {
                    Block block = cell.topBlock;
                    // CAUTION: topBlock이 Jail 타입이라면 이 셀을 목록에서 제거하여 보텀 및 일반블록 제거처리 안되도록 해야 한다.
                    if (BlockType.Barricade == block.type) {
                        block.normalPoint = Math.Max(0, block.normalPoint - 1);
                        if (block.IsDead)
                            if (sc.RemoveTopBlock(cell))
                                sc.UpdateDashboard();
                        tmpCells.Add(cell);
                    }
                }
            }
            // 탑쪽 Jail을 처리한 셀은 이후 다른 블록처리에서 제외한다.
            if (0 < tmpCells.Count)
                foreach (var cell in tmpCells)
                    args.match.cells.Remove(cell);
                
            // 2.보텀(뽁뽁이,잔디) 블록을 처리하고
            foreach (Cell cell in args.match.cells) {
                // 보텀(뽁뽁이,잔디)블록
                if (null != cell.bottomBlock) {
                    Block block = cell.bottomBlock;
                    block.normalPoint = Math.Max(0, block.normalPoint - 1);
                    if (block.IsDead)
                        if (sc.RemoveBottomBlock(cell))
                            sc.UpdateDashboard();
                }
            }

            // 3.일반블록 목록을 처리하고
            int normalBlockCount = 0;
            foreach (Cell cell in args.match.cells) {
                Block block = cell.block;
                if (null != block && block.IsNormal) {
                    block.normalPoint = Math.Max(0, block.normalPoint - 1);
                    if (block.IsDead) {
                        StartCoroutine(sc.FindBlockController(block).Explode());
                        // sc.audioRemoveBlock.Play();
                        this.stage.RemoveBlock(cell);
                        if (this.stage.ClearCountdownForNormalBlock(block))
                            sc.UpdateDashboard();
                        normalBlockCount++;
                    }
                }
            }
            // 노말 블록이 없어질 때까지 잠시 대기
            if (0 < normalBlockCount)
                yield return new WaitForSeconds(0.25f);

            // 4.미션블록 목록을 순차적으로 처리하고
            foreach (Cell cell in args.match.cells) {
                Block block = cell.block;
                if (null != block && block.IsMission)
                    sc.AttackMission(cell, 1, 1);
            }

            // 5.특수블록 목록을 순차적으로 처리한다.
            foreach (Cell cell in args.match.cells) {
                Block block = cell.block;
                if (null != block && block.IsSpecial)
                    yield return StartCoroutine(sc.AttackSpecial(cell));
            }

        } finally {
            _UnlockAll();
        }

        // 중력 & 매칭 실행
        StartCoroutine(sc.coMatchAndGravity = sc.MatchAndGravity());

        // 셀내 블록을 락 상태로
        void _AddLock(List<Cell> cells) {
            if (null != cells)
                foreach (Cell c in cells)
                    if (null != c.block) {
                        var tc = new TemporatedCell(c);
                        tc.Enter();
                        temps.Add(tc);
                    }
        }
        
        // 언락한다.
        void _UnlockAll() {
            foreach (var tc in temps)
                tc.Leave();
        }
    }

    IEnumerator TailEffectTask(AttackCardSkillArgs args)
    {
        StageController sc = stageController;

        bool[] finishedList = new bool[args.match.cells.Count];
        int index = 0;
        foreach (Cell cell in args.match.cells)
        {
            finishedList[index] = false;
            
            Vector2 targetPos = GetPositionByMatrix(cell.row, cell.col);
            var tmpIndex = index;

            GameObject effectPrefab = Resources.Load("Prefabs/Game/Scene/Ingame/Effect") as GameObject;
            GameObject effectObj = Instantiate(effectPrefab);
            IngameCardSkillEffectView effectView = effectObj.GetComponent<IngameCardSkillEffectView>();
            
            IngameCardSkillEffectView.Params skillEffectParams = new IngameCardSkillEffectView.Params();
            skillEffectParams.beginPrefab = args.flashPrefab;
            skillEffectParams.tailPrefab = args.tailPrefab;
            skillEffectParams.endPrefab = args.hitPrefab;
            skillEffectParams.moveTo = new Vector3(targetPos.x, targetPos.y, 0);
            skillEffectParams.from = args.tf.gameObject.transform.position;
            skillEffectParams.parent = sc.transform;
            
            effectView.GetComponent<IngameCardSkillEffectView>()
                .OnMove(skillEffectParams, () =>
                {
                    finishedList[tmpIndex] = true;
                    Destroy(effectObj);
                });
            index++;
        }

        bool isAllFinished = false;
        while (!isAllFinished)
        {
            var isNotFinishedExist = finishedList.ToList().Exists(x => x == false);
            if (!isNotFinishedExist)
                isAllFinished = true;
            
            yield return new WaitForEndOfFrame();
        }

        yield return new WaitUntil(() => isAllFinished);
    }


    public void OnClickBoosterItem(int index)
    {
        BlockType type = BlockType.None;
        switch (index) {
            case 1: type = BlockType.Rocket; break;
            case 2: type = BlockType.Bomb; break;
            case 3: type = BlockType.Mirrorball; break;
        }

        // TODO: 사용한 아이템 차감 루틴을 넣어주세요.
        StartCoroutine(this.SetBoosterItem(type));
    }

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
                    BlockState.Fixed == this.stage.cells[r, c].block.state)
                    cells.Add(this.stage.cells[r, c]);
        return cells;
    }

    private IEnumerator SetBoosterItem(BlockType type)
    {
        List<Cell> cells = this.getNormalCells();
        StageController sc = stageController;
        if (0 < cells.Count && BlockType.None != type) {
            // 랜덤으로 셀을 하나 얻고
            Cell cell = cells[Random.Next(0, cells.Count)];
            Block oldBlock = cell.block;

            oldBlock.state = BlockState.Floating;
            try {
                // 기존 블록을 폭파시키고
                BlockController controller = sc.FindBlockController(oldBlock);
                yield return StartCoroutine(controller.Explode());
                cell.block = null;

                // 새 블록을 하나 메모리에 생성 후
                Block newBlock = Block.FactorySpecial(type);

                // 셀에 넣어준다.
                BlockController.Create(newBlock, cell.row, cell.col);
                this.stage.AddBlock(cell, newBlock);
            } finally {
                oldBlock.state = BlockState.Fixed;
            }
        }
	}

    public void OnClickContinue(int retryCount)
    {
        // 일반블록 전체 목록을 얻고
        List<Cell> normalCells = this.getNormalCells();

        // 추가할 턴수는 5개, 일반블록 중에 하나를 종이비행기로 교환
        int appendTurnCount = 0;
        BlockType[] types = new BlockType[] { BlockType.None, BlockType.None, BlockType.None };
        Cell[] cells = new Cell[3] { null, null, null };

        int tmpIndex;
        switch (retryCount) {
            case 1:
                appendTurnCount = 5;
                //test code
                // if (0 < normalCells.Count)
                // {
                //     types[0] = BlockType.Finale;
                //     cells[0] = normalCells[Random.Next(0, normalCells.Count)];
                // }
                //end test code
                
                // if (0 < normalCells.Count) {
                //     types[0] = BlockType.Target;
                //     cells[0] = normalCells[Random.Next(0, normalCells.Count)];
                // }
                break;
            case 2:
                appendTurnCount = 5;
                // if (0 < normalCells.Count) {
                //     types[0] = BlockType.Target;
                //     tmpIndex = Random.Next(0, normalCells.Count);
                //     cells[0] = normalCells[tmpIndex];
                //     normalCells.RemoveAt(tmpIndex);
                // }
                if (0 < normalCells.Count) {
                    types[1] = BlockType.Rocket;
                    cells[1] = normalCells[Random.Next(0, normalCells.Count)];
                }
                break;
            case 3:
                appendTurnCount = 5;
                // if (0 < normalCells.Count) {
                //     types[0] = BlockType.Target;
                //     tmpIndex = Random.Next(0, normalCells.Count);
                //     cells[0] = normalCells[tmpIndex];
                //     normalCells.RemoveAt(tmpIndex);
                // }
                if (0 < normalCells.Count) {
                    types[1] = BlockType.Rocket;
                    tmpIndex = Random.Next(0, normalCells.Count);
                    cells[1] = normalCells[tmpIndex];
                    normalCells.RemoveAt(tmpIndex);
                }
                if (0 < normalCells.Count) {
                    types[2] = BlockType.Bomb;
                    cells[2] = normalCells[Random.Next(0, normalCells.Count)];
                }
                break;
        }

        // 추가 턴을 넣어주고
        this.stage.totalTurn += appendTurnCount;
        stageController.UpdateDashboard();

        for (int i = 0; i < 3; i++)
            if (BlockType.None != types[i])
                StartCoroutine(this.SetContinueItem(types[i], cells[i]));
    }

    private IEnumerator SetContinueItem(BlockType type, Cell cell)
    {
        StageController sc = stageController;
        Block oldBlock = cell.block;
        oldBlock.state = BlockState.Floating;
        try {
            // 기존 블록을 폭파시키고
            BlockController controller = sc.FindBlockController(oldBlock);
            yield return StartCoroutine(controller.Explode());
            cell.block = null;

            // 새 블록을 하나 메모리에 생성 후
            Block newBlock = Block.FactorySpecial(type);

            // 셀에 넣어준다.
            BlockController.Create(newBlock, cell.row, cell.col);
            this.stage.AddBlock(cell, newBlock);
        } finally {
            oldBlock.state = BlockState.Fixed;
        }
    }


    // 카드스킬 테스트 버튼

    public void OnClickTEST()
    {
        BlockType type = BlockType.CardSkill;
        StartCoroutine(this.SetCardSkillBlock(type));
    }

    private IEnumerator SetCardSkillBlock(BlockType type)
    {
        List<Cell> cells = this.getNormalCells();
        StageController sc = stageController;
        if (0 < cells.Count) {
            // 랜덤으로 셀을 하나 얻고
            Cell cell = cells[Random.Next(0, cells.Count)];
            Block oldBlock = cell.block;

            oldBlock.state = BlockState.Floating;
            try {
                // 기존 블록을 폭파시키고
                BlockController controller = sc.FindBlockController(oldBlock);
                yield return StartCoroutine(controller.Explode());
                cell.block = null;

                // 카드 스킬 블록을 생성한 후.
                Block newBlock = Block.FactorySpecial(type);

                // TODO: 카드에서 얻은 카드스킬고유번호를 넣어준다.
                newBlock.cardSkillNo = 999;

                // 셀에 넣어준다.
                BlockController.Create(newBlock, cell.row, cell.col);
                this.stage.AddBlock(cell, newBlock);

                // TODO: 카드스킬 소요됨을 메모리에 넣는다.

            } finally {
                oldBlock.state = BlockState.Fixed;
            }
        }

    }

}
