using System;
using System.Collections.Generic;
using Snowballs.Client.Etc;
using UnityEngine.Assertions;
using Newtonsoft.Json.Linq;

namespace Artistar.Puzzle.Core
{
    // 스테이지의 설명하고 동작하는 기능을 담고 있는 클래스이다.
    public class Stage : Base
    {
        private static Stage _singleton = null;
        public static Stage singleton { get {
            if (null == Stage._singleton) {
                Stage._singleton = new Stage();
            }
            return Stage._singleton;
        }}

        // 스테이지 기본 정보
        public string name;
        public string description;
        public UInt64 stageNo;
        public UInt64 collectionNo;
        public string version;

        // 행과 열의 갯수
        public uint rowCount { get; private set; }
        public uint colCount { get; private set; }

        // 게임모드
        public Mode mode = 0;

        // 클리어 조건
        public List<Clear> clears = new List<Clear>();
        public int totalClearTime {
            get {
                if (3 < this.clears.Count)
                    return this.clears[3].total;
                else
                    return 0;
            }
        }

        // 블럭의 모음으로 사용되는 컴포넌츠
        public Dictionary<string, List<Block>> components = new Dictionary<string, List<Block>>();

        public List<Genesis> genesises = new List<Genesis>();

        // 중력효과를 적용할 존목록
        public List<Zone> zones = new List<Zone>();

        public int totalTurn = 0; // 최대 턴 값
        public int turn = 0;      // 현재 턴, 1부터 시작하고 있다.
        public int remainTurn { get { return Math.Max(0, this.totalTurn - this.turn); }}

        // 행과 열로 이뤄진 셀 2차원 배열 좌상단이 0,0인 좌표계를 갖는다.
        // 행열방식의 좌표계이므로 XY좌표계로 하자면 Y,X 좌표순서를 가지게 된다.
        // public Block[,] Blocks = null;

        public Cell[,] cells = null;

        // 화분터미널 셀을 별도로 모아서 사용한다. 레퍼이다.
        public List<Cell> throphyTerminalCells = new List<Cell>();

        // 잔디가 있는 스테이지 인가?, 레퍼이다.
        public bool isWeeding = false;

        // 쓰레드 모드로 Stage 클래스를 사용하는 부분이 있어서 static 선안 안하였다.
        private System.Random Random = new System.Random();

        // 스킬피버
        public int skillFever = 0;
        public int skillFeverMax = 32;
        // 스킬피버 상수값들
        public readonly static int SKILLFEVER_NORMAL = 1;
        public readonly static int SKILLFEVER_NORMAL_CREATE_SPECIAL = 2;
        public readonly static int SKILLFEVER_USE_SEPCIAL = 5;
        public readonly static int SKILLFEVER_USE_COMBINED_SPECIAL = 10;

        public static int SCORE_NORMAL = 10;
        
        // 재시도 횟수
        public int retryCount = 0;

        // 매칭 연산 할 때마다 1씩 증가하여 고유번호를 얻도록 한다.
        // 2x2 매칭 할 때 각 연산에 의한 공격이 중복되지 않도록 하는데 사용된다.
        // 저장하지 않는다.
        public int matchCount = 0;

        // 시작 플레이타임
        public DateTime startDate = DateTime.MinValue;
        // 끝 플레이타임
        public DateTime endDate = DateTime.MaxValue;
        public float lastSeconds = 0.0f;
        // 스코어
        public double score = 0.0;

        private Stage()
        {
            this.SetSize(0, 0);
        }

        public void Clear()
        {
            this.SetSize(0, 0);
            this.name = "";
            this.clears.Clear();
            this.components.Clear();
            this.genesises.Clear();
            this.zones.Clear();
            this.totalTurn = 0;
            this.turn = 0;
            this.throphyTerminalCells.Clear();
            this.skillFever = 0;
            this.retryCount = 0;
            this.mode = 0;
            this.startDate = DateTime.MinValue;
            this.endDate = DateTime.MaxValue;
            this.score = 0.0;
            this.lastSeconds = 0;
        }

        // 스테이지 블럭 크기를 설정한다.
        // 기존할당 되어 있는것이 있다면, 복사해서 남겨준다.
        private void SetSize(uint rowCount, uint colCount)
        {
            if (this.rowCount == rowCount && this.colCount == colCount)
                return;
            // 배열을 할당해주고
            Cell[,] cells = new Cell[rowCount, colCount];
            // 배열내 인스턴스 메모리 할당해주고
            for (int c = 0; c < colCount; c++)
                for (int r = 0; r < rowCount; r++)
                    cells[r,c] = new Cell(r, c, CellType.Alive, CellAttr.None);
            // 기존값을 복사해준다.
            if (this.cells != null)
                for (int c = 0; c < colCount; c++)
                    if (c < this.colCount)
                        for (int r = 0; r < rowCount; r++)
                            if (r < this.rowCount)
                                this.cells[r, c].CopyTo(cells[r, c]);
            // 객체에 할당한다.
            this.rowCount = rowCount;
            this.colCount = colCount;
            this.cells = cells;
        }

        public Cell GetCellSafely(int row, int col)
        {
            if (0 <= row && row < this.rowCount && 0 <= col && col < this.colCount) 
                return this.cells[row, col];
            else
                return null;
        }

        // 블럭을 삭제 한다.
        public void RemoveBlock(uint row, uint col) 
        {
            if (row < this.rowCount && col < this.colCount)
                this.RemoveBlock(this.cells[row, col]);
        }

        public void RemoveBlock(Cell cell) 
        {
            BlockLog.Instance.RemoveBlock(cell.block);
            cell.block = null;
        }

        public void RemoveTopBlock(Cell cell)
        {
            cell.topBlock = null;
        }

        public void RemoveBottomBlock(Cell cell)
        {
            cell.bottomBlock = null;
        }

        public void AddBlock(Cell cell, Block block)
        {
            cell.block = block;
        }

        // 전후좌우 1칸 간격임이 보장되어 입장되어야 한다.
        public bool IsDefancedByWall(Cell fromCell, Cell toCell)
        {
            if (fromCell.row == toCell.row) {
                // 오른쪽으로 이동
                if (fromCell.col < toCell.col)
                    return null != fromCell.rightBlock;
                // 왼쪽으로 이동
                else
                    return null != toCell.rightBlock;
            } else {
                // 아랫쪽으로 이동
                if (fromCell.row < toCell.row)
                   return null != fromCell.belowBlock;
                // 윗쪽으로 이동
                else
                    return null != toCell.belowBlock;
            }
        }

        public void ChangeBlocks(Cell fromCell, Cell toCell)
        {
            Block toBlock = toCell.block;
            toCell.block = fromCell.block;
            fromCell.block = toBlock;
        }

        public Block CreateBlockFromGenesis(Genesis g)
        {
            Block block = null;
            if (GenesisType.Randomable == g.type) {
                if (null != g.blocks && 0 < g.blocks.Count) {
                    Block tmp = g.blocks[Random.Next(0, g.blocks.Count)];
                    block = _FactoryBlock(g, tmp);
                }
            } else if (GenesisType.Stackable == g.type) {
                Block tmp = g.shift();
                if (null != tmp) {
                    block = _FactoryBlock(g, tmp);
                }
            } else if (GenesisType.RepeatedlyStackable == g.type) {
                Block tmp = g.shift();
                if (null != tmp) {
                    g.push(tmp);
                    block = _FactoryBlock(g, tmp);
                }
            }
            return block;
            Block _FactoryBlock(Genesis g, Block tmp) {
                if (BlockType.Random == tmp.type) {
                    string componentName = tmp.componentName;
                    List<Block> blocks = this.components[componentName];
                    if (null != blocks) {
                        Block tmpBlock = blocks[Random.Next(0, blocks.Count)];
                        if (BlockType.None != tmpBlock.type && BlockType.Invalid != tmpBlock.type) {
                            Block result = Block.Factory(tmpBlock);
                            if (result.IsNormal)
                                result.normalPoint = 1;
                            return result;
                        } else
                            return null;
                    } else {
                        throw new Exception("랜덤 블럭용 컴포넌트가 없습니다.");
                    }
                } else {
                    if (BlockType.None != tmp.type && BlockType.Invalid != tmp.type) {
                        Block result = Block.Factory(tmp);
                        if (result.IsNormal)
                            result.normalPoint = 1;
                        return result;
                    } else
                        return null;
                }
            }
        }

        // 블럭을 이동한다.
        // dir = 0 : 블럭을 상단으로 움직였다.
        //       1 : 블럭을 오른쪽으로 움직였다.
        //       2 : 블럭을 아래로 움직였다.
        //       3 : 블럭을 좌측으로 움직였다.
        public bool MoveBlock(uint fromRow, uint fromCol, uint dir)
        {
            // 좌표내에 있는가?
            if (this.rowCount <= fromRow && this.colCount <= fromCol)
                throw new System.Exception("시작위치가 좌표를 벗어난 움직임입니다.");
            uint toRow = fromRow, toCol = fromCol;
            switch (dir) {
                case 0: fromRow--; break;
                case 1: fromCol++; break;
                case 2: fromRow++; break;
                case 3: fromCol--; break;
            }
            if (this.rowCount <= toRow && this.colCount <= toCol)
                throw new System.Exception("종착위치가 좌표를 벗어난 움직임입니다.");
            // 살아 있는 셀인가?
            Cell fromCell = this.cells[fromRow, fromCol];
            Cell toCell = this.cells[toRow, toCol];
            if (fromCell.type != CellType.Alive || toCell.type != CellType.Alive)
                throw new System.Exception("셀의 속성이 살아 있지 않습니다.");

            Block fromBlock = this.cells[fromRow, fromCol].block;
            Block toBlock = this.cells[toRow, toCol].block;

            // 블럭이 할당되어 있는 곳인가?
            if (null == fromBlock || null == toBlock)
                throw new System.Exception("블럭이 할당되어 있지 않습니다.");

            // 둘다 움직일 수 있는 블럭인가?
            if (fromBlock.attr != BlockAttr.Movable || toBlock.attr != BlockAttr.Movable)
                throw new System.Exception("움직일 수 있는 블럭이 아닙니다.");

            // 두 블럭을 교환한다.
            this.cells[fromRow, fromCol].block = toBlock;
            this.cells[toRow, toCol].block = fromBlock;
            return true;   
        }

        public bool ClearCountdown(ClearType type, int count = 1)
        {
            if (type == ClearType.Red)
            {
                SBDebug.Log("Red Normal Block Clear Countdown");
            }
            foreach (Clear c in this.clears)
                if (c.type == type) {
                    if (c.current + count < 0) {
                        int tmp = c.current;
                        c.current = 0;
                        c.total = c.total - (tmp + count);
                    } else 
                        c.current = Math.Min(c.total, c.current + count);
                    return true;
                }
            return false;
        }

        public bool ClearCountdownForNormalBlock(Block block, int count = 1)
        {
            if (block.IsNormal)
            {
                ClearType clearType = (ClearType)((int)block.type);
                if (this.ClearCountdown(clearType, count)) return true;
                
                foreach (Clear c in this.clears)
                    if ((int)c.type == (int)block.type) {
                        if (c.current + count < 0) {
                            int tmp = c.current;
                            c.current = 0;
                            c.total = c.total - (tmp + count);
                        } else 
                            c.current = Math.Min(c.total, c.current + count);
                        return true;
                    }
            }
            return false;
        }

        public int GetClearCountdown(ClearType type)
        {
            foreach (Clear c in this.clears)
                if (c.type == type)
                    return c.remain;
            return 0;
        }

        public void TurnCountDown(int count = 1)
        {
            if (! this.IsCleared)
                this.turn += count;
        }

        // 스테이지가 클리어 되었는가?
        public bool IsCleared {
            get {
                switch (this.mode) {
                    case Mode.Normal: 
                    case Mode.NormalAndTime:
                        foreach (Clear c in this.clears)
                            if (! c.IsCleared && c.type != ClearType.TimeAttack)
                                return false;
                        return true;
                    case Mode.TimeAttack:
                        return this.totalClearTime <= this.lastSeconds;
                }
                return false;
            }
        }

        // 잔디가 자랄 셀을 얻는다.
        public Cell GetNewWeedsCell()
        {
            List<Cell> cells = new List<Cell>();
            for (int r = 0; r < this.rowCount; r++)
                for (int c = 0; c < this.colCount; c++) {
                    Cell cell = this.cells[r, c];
                    // 셀이 살아 있고, 보텀이 비워 있으며,
                    if (CellType.Alive == cell.type && null == cell.bottomBlock) {
                        // 4방에 잔디가 있으면 확장 가능한 셀이다.
                        Cell cell0 = this.GetCellSafely(cell.row-1, cell.col); // top
                        Cell cell1 = this.GetCellSafely(cell.row, cell.col+1); // right
                        Cell cell2 = this.GetCellSafely(cell.row+1, cell.col); // bottom
                        Cell cell3 = this.GetCellSafely(cell.row, cell.col-1); // left
                        if ((null != cell0 && null != cell0.bottomBlock && BlockType.Puddle == cell0.bottomBlock.type) ||
                            (null != cell1 && null != cell1.bottomBlock && BlockType.Puddle == cell1.bottomBlock.type) ||
                            (null != cell2 && null != cell2.bottomBlock && BlockType.Puddle == cell2.bottomBlock.type) ||
                            (null != cell3 && null != cell3.bottomBlock && BlockType.Puddle == cell3.bottomBlock.type))
                            cells.Add(cell);
                    }
                }
            if (0 < cells.Count)
                return cells[Random.Next(0, cells.Count)];
            else
                return null;
        }

        // 특수블럭 합성해서 나올 블럭타입을 얻는다.
        public BlockType GetCombineTypeOfSpecialBlocks(Block a, Block b)
        {
            if (BlockType.Rocket == a.type && BlockType.Rocket == b.type)
                return BlockType.RocketRocket;
            else if ((BlockType.Rocket == a.type && BlockType.PaperPlane == b.type) || (BlockType.PaperPlane == a.type && BlockType.Rocket == b.type))
                return BlockType.RocketPaperPlane;
            else if ((BlockType.Rocket == a.type && BlockType.Bomb == b.type) || (BlockType.Bomb == a.type && BlockType.Rocket == b.type))
                return BlockType.RocketBomb;
            else if ((BlockType.Rocket == a.type && BlockType.Mirrorball == b.type) || (BlockType.Mirrorball == a.type && BlockType.Rocket == b.type))
                return BlockType.RocketMirrorball;

            else if (BlockType.PaperPlane == a.type && BlockType.PaperPlane == b.type)
                return BlockType.PaperPlanePaperPlane;
            else if ((BlockType.PaperPlane == a.type && BlockType.Bomb == b.type) || (BlockType.Bomb == a.type && BlockType.PaperPlane == b.type))
                return BlockType.PaperPlaneBomb;
            else if ((BlockType.PaperPlane == a.type && BlockType.Mirrorball == b.type) || (BlockType.Mirrorball == a.type && BlockType.PaperPlane == b.type))
                return BlockType.PaperPlaneMirrorball;

            else if (BlockType.Bomb == a.type && BlockType.Bomb == b.type)
                return BlockType.BombBomb;
            else if ((BlockType.Bomb == a.type && BlockType.Mirrorball == b.type) || (BlockType.Mirrorball == a.type && BlockType.Bomb == b.type))
                return BlockType.BombMirrorball;

            else if (BlockType.Mirrorball == a.type && BlockType.Mirrorball == b.type)
                return BlockType.MirrorballMirrorball;

            else
                return BlockType.None;
        }

        static public Stage Factory(JObject obj)
        {
            Stage stage = new Stage();
            stage.FromJObject(obj);
            return stage;
        } 

        // NOTE: 클래스가 경직되는 것을 방지하기 위해서 이곳에 일괄처리하였음
        public override JObject ToJObject()
        {
            JObject obj = new JObject();
            
            // header
            JObject header = new JObject();
            header.Add("name", this.name);
            header.Add("description", this.description);
            header.Add("stageNo", this.stageNo);
            header.Add("collectionNo", this.collectionNo);
            header.Add("rowCount", this.rowCount);
            header.Add("colCount", this.colCount);
            header.Add("totalTurn", this.totalTurn);
            header.Add("turn", this.turn);
            header.Add("skillFever", this.skillFever);
            header.Add("skillFeverMax", this.skillFeverMax);
            header.Add("version", this.version);
            header.Add("mode", (int)this.mode);
            header.Add("score", this.score);
            obj.Add("header", header);

            // clears
            JArray clears = new JArray();
            foreach (Clear c in this.clears)
                clears.Add(c.ToJObject());
            obj.Add("clears", clears);

            // components
            JObject components = new JObject();
            foreach (KeyValuePair<string, List<Block>> com in this.components) {
                JArray component = new JArray();
                foreach (Block b in com.Value)
                    component.Add(b.ToJObject());
                components.Add(com.Key, component);
            }
            obj.Add("components", components);

            // genesises
            JArray genesises = new JArray();
            foreach (Genesis g in this.genesises)
                genesises.Add(g.ToJObject());
            obj.Add("genesises", genesises);

            // zones
            JArray zones = new JArray();
            foreach (Zone z in this.zones)
                zones.Add(z.ToJObject());
            obj.Add("zones", zones);

            // cells
            JArray cells = new JArray();
            for (int r = 0; r < this.rowCount; r++) {
                JArray rcells = new JArray();
                for (int c = 0; c < this.colCount; c++)
                    rcells.Add(this.cells[r,c].ToJObject());
                cells.Add(rcells);
            }
            obj.Add("cells", cells);

            return obj;
        }

        public override void FromJObject(JObject obj)
        {
            // header
            JObject header = obj["header"] as JObject;
            this.name = (string)header["name"];
            this.description = (string)header["description"];
            this.stageNo = (UInt64)header["stageNo"];
            this.collectionNo = (UInt64)header["collectionNo"];
            this.rowCount = (uint)header["rowCount"];
            this.colCount = (uint)header["colCount"];
            this.totalTurn = (int)header["totalTurn"];

            //test code
            //this.totalTurn = 1;
            //end test code
            
            this.turn = null != header["turn"] ? (int)header["turn"] : 0;
            this.skillFever = null != header["skillFever"] ? (int)header["skillFever"] : 0;
            this.skillFeverMax = null != header["skillFeverMax"] ? (int)header["skillFeverMax"] : 32;
            this.version = null != header["version"] ? (string)header["version"] : "";
            
            int _mode = null != header["mode"] ? (int)header["mode"] : 0;
            this.mode = (Mode)_mode;
            
            this.score = null != header["score"] ? (double)header["score"] : 0.0;

            Clear clearLunchbox = null;

            // clears
            JArray clears = obj["clears"] as JArray;
            if (null != clears)
                foreach (JObject o in clears) {
                    Clear clear = new Clear();
                    clear.FromJObject(o);
                    this.clears.Add(clear);
                    // 도시락박스 클리어 객체
                    if (ClearType.TicketBox == clear.type)
                        clearLunchbox = clear;
                }

            // components
            var components = obj["components"].ToObject<Dictionary<string, List<JObject>>>();
            if (null != components)            
                foreach (KeyValuePair<string, List<JObject>> com in components) {
                    List<JObject> list = com.Value;
                    List<Block> component = new List<Block>();
                    foreach (JObject ele in list) {
                        Block block = Block.Factory(ele);
                        component.Add(block);
                    }
                    this.components.Add(com.Key, component);
                }
            
            // zones
            JArray zones = obj["zones"] as JArray;
            if (null != zones)
                foreach (JObject o in zones) {
                    Zone z = new Zone();
                    z.FromJObject(o);
                    this.zones.Add(z);
                }

            // 마스터셀의 임시보관
            var masterCells = new Dictionary<string, Cell>();

            // cells
            this.cells = new Cell[this.rowCount, this.colCount];
            JArray cells = obj["cells"] as JArray;
            Assert.AreEqual(this.rowCount, cells.Count);
            for (int r = 0; r < this.rowCount; r++) {
                JArray rcells = cells[r] as JArray;
                Assert.AreEqual(this.colCount, rcells.Count);
                for (int c = 0; c < this.colCount; c++) {
                    JObject o = rcells[c] as JObject;
                    Cell cell = new Cell();
                    cell.row = r;
                    cell.col = c;
                    cell.FromJObject(o);
                    this.cells[r, c] = cell;
                    // 잔디가 있는 스테이지인가? 
                    // 이곳에서 판단해서 넣어준다.
                    if (!this.isWeeding && null != cell.bottomBlock && BlockType.Puddle == cell.bottomBlock.type)
                        this.isWeeding = true;
                    // 도시락 클리어 조건이라면 도시락블럭에 클리어 조건 레퍼를 넣어준다.
                    if (null != cell.block && BlockType.TicketBox == cell.block.type)
                        cell.block.clear = clearLunchbox;
                    // 2x2는 master/slave 관계가 있으므로 이것을 엮어줘야 한다.
                    if (null != cell.block && (
                        BlockType.Stand == cell.block.type || 
                        BlockType.Pizza == cell.block.type || 
                        BlockType.Fridge == cell.block.type || 
                        BlockType.Fishbowl == cell.block.type ||
                        BlockType.RainbowBalloonBox == cell.block.type ||
                        BlockType.RedBalloonBox == cell.block.type ||
                        BlockType.YellowBalloonBox == cell.block.type ||
                        BlockType.GreenBalloonBox == cell.block.type ||
                        BlockType.PurpleBalloonBox == cell.block.type ||
                        BlockType.Vault == cell.block.type ))
                    {
                        if (BlockRank.Master == cell.block.rank) {
                            masterCells.Add(cell.block.nick, cell);
                            cell.block.masterCell = cell; // 자기 참조
                        } else {
                            // 마스터를 찾아서 
                            Cell masterCell = masterCells.ContainsKey(cell.block.nick) ? masterCells[cell.block.nick] : null;
                            if (null != masterCell)
                                cell.block.masterCell = masterCell;
                        } 
                    }
                }
            }

            // genesises
            JArray genesises = obj["genesises"] as JArray;
            if (null != genesises)
                foreach (JObject o in genesises) {
                    Genesis g = new Genesis();
                    g.FromJObject(o);
                    this.genesises.Add(g);
                    // 해당셀의 속성으로 제네시스를 넣어준다.
                    this.cells[g.row, g.col].attr = CellAttr.Genesis;
                    this.cells[g.row, g.col].genesis = g;
                }

            // 화분, 워프셀 처리
            var wrapInCells = new Dictionary<int, Cell>();
            var wrapOutCells = new Dictionary<int, Cell>();
            for (int r = 0; r < this.rowCount; r++)
                for (int c = 0; c < this.colCount; c++) {
                    Cell cell = this.cells[r, c];
                    // 화분터미널셀은 별도로 모아서 점검용으로 사용한다.
                    if (CellAttr.FlowerpotTerminal == cell.attr)
                        this.throphyTerminalCells.Add(cell);
                    else if (CellAttr.WarpIn == cell.attr) {
                        wrapInCells.Add(cell.wrapNumber, cell);
                    } else if (CellAttr.WarpOut == cell.attr)
                        wrapOutCells.Add(cell.wrapNumber, cell);
                }
            foreach (KeyValuePair<int, Cell> item in wrapInCells)
                if (wrapOutCells.ContainsKey(item.Key)) {
                    Cell inCell = item.Value;
                    Cell outCell = wrapOutCells[item.Key];
                    inCell.wrapCell = outCell;
                    outCell.wrapCell = inCell;
                }
            wrapInCells = null;
            wrapOutCells = null;
        }
    }
}
