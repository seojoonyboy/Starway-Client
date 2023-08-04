using System;
using System.Collections.Generic;

using UnityEngine;

namespace Artistar.Puzzle.Core
{
    public class TemporatedCell 
    {
        public Cell cell = null;
        public BlockAttr attr = BlockAttr.Nullable;
        public BlockState state;
        public TemporatedCell(Cell cell) {
            this.cell = cell;
        }
        public void Enter() {
            // CAUTION: 원래부터 Fixable인 경우는 예외로 한다.
            // Jail의 경우 Movablel로 변경되는 경우가 있어서 예외로 하고 있다.
            if (null != this.cell.block) {
                this.attr
                    = BlockAttr.Fixable == this.cell.block.attr 
                    ? BlockAttr.Nullable
                    : this.cell.block.attr;
                this.state = this.cell.block.state;
            }
        }
        public void Leave() {
            if (null != this.cell.block) {
                if (BlockAttr.Nullable != this.attr)
                    this.cell.block.attr = this.attr;
                this.cell.block.state = this.state;
            }
        }
    }

    public enum WallResultType {
        Horizontal,
        Vertical,
    }

    public class WallResult
    {
        public Cell cell;
        public WallResultType type;
        public WallResult(Cell cell, WallResultType type)
        {
            this.cell = cell;
            this.type = type;
        }
    }

    public class SideResult {
        public BlockType fromBlockType = BlockType.None;
        public List<Cell> toCells = new List<Cell>();
    }

    public class SpecialMatchResult
    {
        public List<Cell> cells1 = null;
        public List<Cell> cells2 = null;
        public List<Cell> cells3 = null;
        public List<Cell> cells4 = null;
        public List<Cell> cells5 = null;
        public List<WallResult> walls = null;
        // public List<Cell> bottoms = null;
        public List<SideResult> sides = null; // 단일미러볼(BlockType.Mirrorball)일 경우에만 사용한다.
    }

    public class SpeicalMatchResult_RocketMirrorball : SpecialMatchResult 
    {
        public BlockType mustType;
        public List<Cell> mustCells = null;
        public List<Cell> crossCells = null;
    }

    public class SpecialMatch
    {
        private static System.Random random = new System.Random();
        private Stage s;
        private HashSet<Block> uniq;

        public SpecialMatch(Stage stage, List<Block> excludedBlocks = null)
        {
            this.s = stage;
            // 매칭에 포함 안되어야 할 블럭들
            this.uniq = new HashSet<Block>();
            if (null != excludedBlocks)
                foreach (Block block in excludedBlocks) 
                    if (null != block)
                        this.uniq.Add(block);
        }

        // 특수블럭이 터졌을 때 영향받는 셀을 얻는다.
        // targetBlockType는 미롤볼을 이동해서 선택한 셀을 말한다.
        public SpecialMatchResult Analyse(Cell me,int shootingStarLoopCount=0, BlockType mirrorballTargetBlockType = BlockType.None)
        {
            SpecialMatchResult result = new SpecialMatchResult();
            BlockType type = null != me.block ? me.block.type : BlockType.None;
            this.s.matchCount++;
            switch (type) {
                // 타겟이 임의의 블럭에 날라가서 해당 블럭 1개를 SP로 터트린다.
                case BlockType.PaperPlane:
                    // cells1 : 날라가는 표적 셀
                    // cells2 : 제자리 4방 셀
                    result.cells2 = this.GetTarget4way(me);
                    result.cells1 = this.GetTarget(me, 1);
                    result.walls = this.GetTarget4wayForWall(me);
                    //result.bottoms = this.GetTarget4WayForBottom(me);
                    //result.bottoms = this.CheckAdd_BottomBlocks(result.bottoms, result.cells1);
                    break;
                // me위치에서 십자형으로 SP로 터트린다.
                case BlockType.Rocket:
                    result.cells1 = this.GetCross(me, 1);
                    result.walls = this.GetCrossForWall(me, 1);
                    // result.bottoms = this.GetCrossForBottom(me, 1);
                    break;
                // my위치에서 5x5블럭들을 SP로 터트린다.
                case BlockType.Bomb:
                    result.cells1 = this.GetBomb(me, 5);
                    result.walls = this.GetBombForWall(me, 5);
                    // result.bottoms = this.GetBombForBottom(me, 5);
                    break;
                // you에 해당하는 셀을 미롤볼 적용한다.
                case BlockType.Mirrorball:
                    result.cells1 = this.GetMirrorball(me, mirrorballTargetBlockType);
                    if (null != result.cells1) {
                        // result.bottoms = new List<Cell>();
                        // NOTE: 노말블록만 대상으로 하므로 모든 셀이 해당된다.
                        // result.bottoms.AddRange(result.cells1);
                        result.sides = this.GetSides(result.cells1);
                    }
                    // 미러볼은 벽을 제거 안한다.
                    break;
                // 전체 블럭의 모든 블럭을 터트린다.
                case BlockType.ShootingStar:
                    result.cells1 = this.GetFinale(me,shootingStarLoopCount);
                    result.walls = this.GetFinaleForWall(me);
                    // result.bottoms = this.GetFinaleForBottom(me);
                    break;

                // 3줄짜리 크로스가 생긴다.
                case BlockType.RocketRocket:
                    result.cells1 = this.GetCross(me, 3);
                    result.walls = this.GetCrossForWall(me, 3);
                    // result.bottoms = this.GetCrossForBottom(me, 3);
                    break;
                // 타겟이 날라가서 그 위치에 크로스가 발생
                case BlockType.RocketPaperPlane:
                    // cells1 : 날라가는 표적 셀
                    // cells2 : 제자리 4방 셀
                    // cells3 : 십자폭탄이 터지는 셀
                    result.cells2 = this.GetTarget4way(me);
                    result.cells1 = this.GetTarget(me, 1);
                    result.walls = this.GetTarget4wayForWall(me);
                    // result.bottoms = this.GetTarget4WayForBottom(me);
                    if (null != result.cells1 && 1 == result.cells1.Count) {
                        result.cells3 = this.GetCross(result.cells1[0], 1);
                        var walls = this.GetCrossForWall(result.cells1[0], 1);
                        if (null != walls) {
                            if (null != result.walls)
                                result.walls.AddRange(walls);
                            else
                                result.walls = walls;
                        }
                        // var bottoms = this.GetCrossForBottom(result.cells1[0], 1);
                        // if (null != bottoms) {
                        //     if (null != result.bottoms)
                        //         result.bottoms.AddRange(bottoms);
                        //     else
                        //         result.bottoms = bottoms;
                        // }
                    }
                    break;
                // 5줄짜리 크로스가 생긴다.
                case BlockType.RocketBomb:
                    result.cells1 = this.GetCross(me, 5);
                    result.walls = this.GetCrossForWall(me, 5);
                    // result.bottoms = this.GetCrossForBottom(me, 5);
                    break;
                // 가장 많은 개수의 일반 블록을 전부 십자블록으로 바꾸고 한 번에 폭파
                case BlockType.RocketMirrorball:
                    result.cells1 = this.GetMustNormal(me);
                    if (null != result.cells1) {
                        foreach (Cell cell in result.cells1) {
                            var resultCells = this.GetCross(cell, 1);
                            var resultWalls = this.GetCrossForWall(cell, 1);
                            if (null != resultCells) {
                                if (null != result.cells2)
                                    result.cells2.AddRange(resultCells);
                                else
                                    result.cells2 = resultCells;
                            }
                            if (null != resultWalls) {
                                if (null != result.walls)
                                    result.walls.AddRange(resultWalls);
                                else
                                    result.walls = resultWalls;
                            }
                        }
                    }
                    break;
                // 3개의 타겟이 날라간다.
                case BlockType.PaperPlanePaperPlane:
                    result.cells2 = this.GetTarget4way(me);
                    result.cells1 = this.GetTarget(me, 3);
                    result.walls = this.GetTarget4wayForWall(me);
                    // result.bottoms = this.GetTarget4WayForBottom(me);
                    // result.bottoms = this.CheckAdd_BottomBlocks(result.bottoms, result.cells1);
                    break;
                // 타겟이 날라가서 폭탄을 터트린다.
                case BlockType.PaperPlaneBomb:
                    result.cells2 = this.GetTarget4way(me);
                    result.cells1 = this.GetTarget(me, 1);
                    result.walls = this.GetTarget4wayForWall(me);
                    // result.bottoms = this.GetTarget4WayForBottom(me);
                    // result.bottoms = this.CheckAdd_BottomBlocks(result.bottoms, result.cells1);
                    if (null != result.cells1 && 1 == result.cells1.Count) {
                        result.cells3 = this.GetBomb(result.cells1[0], 5);
                        var walls = this.GetBombForWall(me, 5);
                        if (null != walls) {
                            if (null != result.walls)
                                result.walls.AddRange(walls);
                            else
                                result.walls = walls;
                        }
                        // var bottoms = this.GetBombForBottom(result.cells1[0], 5);
                        // result.bottoms = this.CheckAdd_BottomBlocks(result.bottoms, bottoms);
                    }
                    break;
                // 가장 많은 개수의 일반 블록을 전부 티겟블록으로 바꾸고 한 번에 폭파
                case BlockType.PaperPlaneMirrorball:
                    // 가장 많은 일반블록을 구하고
                    result.cells1 = this.GetMustNormal(me);
                    // 4방셀을 구하고
                    result.cells2 = this.GetTarget4way(me);
                    // result.bottoms = this.CheckAdd_BottomBlocks(result.bottoms, result.cells1);
                    // result.bottoms = this.CheckAdd_BottomBlocks(result.bottoms, result.cells2);
                    if (null != result.cells1) {
                        // 가장많은 일반 블록의 수량 만큼 임의의 타겟블록을 얻고
                        result.cells3 = this.GetTarget(me, result.cells1.Count);
                        // 타겟 블럭(cells2)의 십자형 폭파 후
                        foreach (Cell c1 in result.cells1) {
                            // 4방 블럭을 넣고
                            var cells4 = this.GetTarget4way(c1);
                            if (null != cells4) {
                                if (null != result.cells4)
                                    result.cells4.AddRange(cells4);
                                else 
                                    result.cells4 = cells4;
                            }
                            // 벽을 얻는다.
                            // var wrs = this.GetTarget4wayForWall(c1);
                            // if (null != wrs) {
                            //     if (null != result.walls) {
                            //         foreach (WallResult wr in wrs) 
                            //             result.walls.Add(wr);
                            //     } else
                            //         result.walls = wrs;
                            // }
                            // 4방 보텀을 넣는다.
                            // var bottoms = this.GetTarget4WayForBottom(c1);
                            // result.bottoms = this.CheckAdd_BottomBlocks(result.bottoms, bottoms);
                        }
                        foreach (Cell c3 in result.cells3) {
                            var cells5 = this.GetTarget4way(c3);
                            if (null != cells5) {
                                if (null != result.cells5)
                                    result.cells5.AddRange(cells5);
                                else
                                    result.cells5 = cells5;
                            }
                            var wrs = this.GetTarget4wayForWall(c3);
                            if (null != wrs) {
                                if (null != result.walls) {
                                    foreach (WallResult wr in wrs)
                                        result.walls.Add(wr);
                                } else
                                    result.walls = wrs;
                            }
                            // var bottoms = this.GetTarget4WayForBottom(c3);
                            // result.bottoms = this.CheckAdd_BottomBlocks(result.bottoms, bottoms);
                        }
                    }
                    break;
                // 9x9 영역을 폭파~
                case BlockType.BombBomb:
                    result.cells1 = this.GetBomb(me, 9);
                    result.walls = this.GetBombForWall(me, 9);
                    // result.bottoms = this.GetBombForBottom(me, 9);
                    break;
                // 가장 많은 개수의 일반 블록을 전부 폭탄블록으로 바꾸고 한 번에 폭파
                case BlockType.BombMirrorball:
                    result.cells1 = this.GetMustNormal(me);
                    // result.bottoms = this.CheckAdd_BottomBlocks(result.bottoms, result.cells1);
                    if (null != result.cells1) {
                        foreach (Cell c1 in result.cells1) {
                            var cells2 = this.GetBomb(c1, 5); 
                            if (null != cells2) {
                                if (null != result.cells2)
                                    result.cells2.AddRange(cells2);
                                else
                                    result.cells2 = cells2;
                            }
                            var wrs = this.GetBombForWall(c1, 5);
                            if (null != wrs) {
                                if (null != result.walls)
                                    result.walls.AddRange(wrs);
                                else
                                    result.walls = wrs;
                            }
                            // var bottoms = this.GetBombForBottom(c1, 5);
                            // result.bottoms = this.CheckAdd_BottomBlocks(result.bottoms, bottoms);
                        }
                    }
                    break;
                // 피날레 폭파와 동일
                case BlockType.MirrorballMirrorball:
                    result.cells1 = this.GetFinale(me);
                    result.walls = this.GetFinaleForWall(me);
                    // result.bottoms = this.GetFinaleForBottom(me);
                    break;
            }
            return result;
        }

        private bool Check(Cell me, Cell cell)
        {
            if (CellType.Alive != cell.type)
                return false;
            if (null != cell.topBlock)
                return !this.uniq.Contains(cell.topBlock);
            if (null != cell.block)
                return BlockState.Fixed == cell.block.state && me != cell && !this.uniq.Contains(cell.block);
            if (null != cell.bottomBlock)
                return !this.uniq.Contains(cell.bottomBlock);
            return false;
        }

        private bool Check_MiddleBlock(Cell me, Cell cell)
        {
            if (CellType.Alive != cell.type)
                return false;
            if (null != cell.block)
                return BlockState.Fixed == cell.block.state && me != cell && !this.uniq.Contains(cell.block);
            return false;
        }

        private void Add(List<Cell> cells, Cell cell) 
        {
            if (null != cell.topBlock)
                this.uniq.Add(cell.topBlock);
            else if (null != cell.block)
                this.uniq.Add(cell.block);
            else if (null != cell.bottomBlock)
                this.uniq.Add(cell.bottomBlock);
            cells.Add(cell);
        }

        private void CheckAdd(Cell me, List<Cell> cells, Cell cell)
        {
            if (this.Check(me, cell))
                this.Add(cells, cell);
        }

        
        private void CheckAdd_BelowBlock(List<WallResult> wrs, Cell cell)
        {
            if (CellType.Alive == cell.type && null != cell.belowBlock && !this.uniq.Contains(cell.belowBlock)) {
                this.uniq.Add(cell.belowBlock);
                wrs.Add(new WallResult(cell, WallResultType.Horizontal));
            }
        }

        private void CheckAdd_RightBlock(List<WallResult> wrs, Cell cell)
        {
            if (CellType.Alive == cell.type && null != cell.rightBlock && !this.uniq.Contains(cell.rightBlock)) {
                this.uniq.Add(cell.rightBlock);
                wrs.Add(new WallResult(cell, WallResultType.Vertical));
            }
        }

        // private void CheckAdd_BottomBlock(List<Cell> bottoms, Cell cell)
        // {
        //     if (CellType.Alive == cell.type && 
        //         null != cell.bottomBlock && 
        //         (cell.bottomBlock.IsNormal || cell.bottomBlock.IsSpecial) &&
        //         !this.uniq.Contains(cell.bottomBlock))
        //     {
        //         this.uniq.Add(cell.bottomBlock);
        //         bottoms.Add(cell);
        //     }
        // }

        // private List<Cell> CheckAdd_BottomBlocks(List<Cell> bottoms, List<Cell> cells)
        // {
        //     if (null == bottoms)
        //         bottoms = new List<Cell>();
        //     if (null != cells)
        //         foreach (var cell in cells) 
        //             this.CheckAdd_BottomBlock(bottoms, cell);
        //     return 0 < bottoms.Count ? bottoms : null;
        // }

        // 십자형 공격, width = 직선의 폭, 홀수 임
        private List<Cell> GetCross(Cell me, int width)
        {
            var cells = new List<Cell>();
            int r = me.row;
            int c = me.col;
            int w = width / 2;
            for (int rw = Math.Max(0, r-w); rw <= Math.Min(s.rowCount-1, r+w); rw++)
                for (int n = 0; n<s.colCount; n++)
                    this.CheckAdd(me, cells, s.cells[rw, n]);
            for (int cw = Math.Max(0, c-w); cw <= Math.Min(s.colCount-1, c+w); cw++)
                for (int m = 0; m<s.rowCount; m++)
                    if (r < m-w || m+w < r)
                        this.CheckAdd(me, cells, s.cells[m, cw]);
            return cells;
        }

        private List<WallResult> GetCrossForWall(Cell me, int width)
        {
            var wrs = new List<WallResult>();
            int r = me.row;
            int c = me.col;
            int w = width / 2;
            for (int rw = Math.Max(0, r-w); rw <= Math.Min(s.rowCount-1, r+w); rw++)
                for (int n = 0; n<s.colCount-1; n++)
                    this.CheckAdd_RightBlock(wrs, s.cells[rw, n]);
            for (int cw = Math.Max(0, c-w); cw <= Math.Min(s.colCount-1, c+w); cw++)
                for (int m = 0; m<s.rowCount-1; m++)
                    this.CheckAdd_BelowBlock(wrs, s.cells[m, cw]);
            return 0 < wrs.Count ? wrs : null;
        }

        // private List<Cell> GetCrossForBottom(Cell me, int width)
        // {
        //     var bottoms = new List<Cell>();
        //     int r = me.row;
        //     int c = me.col;
        //     int w = width / 2;
        //     for (int rw = Math.Max(0, r-w); rw <= Math.Min(s.rowCount-1, r+w); rw++)
        //         for (int n = 0; n<s.colCount; n++)
        //             this.CheckAdd_BottomBlock(bottoms, s.cells[rw, n]);
        //     for (int cw = Math.Max(0, c-w); cw <= Math.Min(s.colCount-1, c+w); cw++)
        //         for (int m = 0; m<s.rowCount; m++)
        //             if (r < m-w || m+w < r)
        //                 this.CheckAdd_BottomBlock(bottoms, s.cells[m, cw]);
        //     return 0 < bottoms.Count ? bottoms : null;
        // }

        private List<Cell> GetTarget4way(Cell me)
        {
            var result = new List<Cell>();
            // 공격위치 상하좌우 4위치를 넣어준다.
            if (0 < me.row)
                this.CheckAdd(me, result, s.cells[me.row-1, me.col]);
            if (me.row < s.rowCount-1)
                this.CheckAdd(me, result, s.cells[me.row+1, me.col]);
            if (0 < me.col)
                this.CheckAdd(me, result, s.cells[me.row, me.col-1]);
            if (me.col < s.colCount-1)
                this.CheckAdd(me, result, s.cells[me.row, me.col+1]);
            return 0 < result.Count ? result : null;
        }

        private List<WallResult> GetTarget4wayForWall(Cell me)
        {
            var wrs = new List<WallResult>();
            // 상단 셀의 하단 벽
            if (0 < me.row)
                this.CheckAdd_BelowBlock(wrs, s.cells[me.row-1, me.col]);
            // 좌측 셀의 우측 벽
            if (0 < me.col)
                this.CheckAdd_RightBlock(wrs, s.cells[me.row, me.col-1]);
            // 지금 셀의 하단 벽
            this.CheckAdd_BelowBlock(wrs, me);
            this.CheckAdd_RightBlock(wrs, me);
            // 지금 셀의 우측 벽
            return 0 < wrs.Count ? wrs : null;
        }

        // private List<Cell> GetTarget4WayForBottom(Cell me)
        // {
        //     var bottoms = new List<Cell>();
        //     // 상단
        //     if (0 < me.row)
        //         this.CheckAdd_BottomBlock(bottoms, s.cells[me.row-1, me.col]);
        //     // 좌측
        //     if (0 < me.col)
        //         this.CheckAdd_BottomBlock(bottoms, s.cells[me.row, me.col-1]);
        //     // 우측
        //     if (me.col < s.colCount-1)
        //         this.CheckAdd_BottomBlock(bottoms, s.cells[me.row, me.col+1]);
        //     // 하단
        //     if (me.row < s.rowCount-1)
        //         this.CheckAdd_BottomBlock(bottoms, s.cells[me.row+1, me.col]);
        //     return 0 < bottoms.Count ? bottoms : null;
        // }

        // width = 사각면적 한 변의 길이, 홀수 임
        private List<Cell> GetBomb(Cell me, int width)
        {
            // 5x5 격자로 폭탄이 터진다.
            var cells = new List<Cell>();
            int w = width / 2;
            int rmin = Math.Max(me.row - w, 0);
            int rmax = Math.Min(me.row + w, (int)s.rowCount - 1);
            int cmin = Math.Max(me.col - w, 0);
            int cmax = Math.Min(me.col + w, (int)s.colCount - 1);
            for (int m = rmin; m<=rmax; m++)
                for (int n = cmin; n<=cmax; n++)
                    this.CheckAdd(me, cells, s.cells[m, n]);
            return 0 < cells.Count ? cells : null;
        }

        private List<WallResult> GetBombForWall(Cell me, int width)
        {
            var wrs = new List<WallResult>();
            int w = width / 2;
            int rmin = Math.Max(me.row - w, 0);
            int rmax = Math.Min(me.row + w - 1, (int)s.rowCount - 1 - 1);
            int cmin = Math.Max(me.col - w, 0);
            int cmax = Math.Min(me.col + w - 1, (int)s.colCount - 1 - 1);
            for (int m = rmin; m<=rmax; m++)
                for (int n = cmin; n<=cmax; n++) {
                    Cell cell = s.cells[m, n];
                    this.CheckAdd_RightBlock(wrs, cell);
                    this.CheckAdd_BelowBlock(wrs, cell);
                }
            return 0 < wrs.Count ? wrs : null;
        }

        // private List<Cell> GetBombForBottom(Cell me, int width)
        // {
        //     var bottoms = new List<Cell>();
        //     int w = width / 2;
        //     int rmin = Math.Max(me.row - w, 0);
        //     int rmax = Math.Min(me.row + w, (int)s.rowCount - 1);
        //     int cmin = Math.Max(me.col - w, 0);
        //     int cmax = Math.Min(me.col + w, (int)s.colCount - 1);
        //     for (int m = rmin; m<=rmax; m++)
        //         for (int n = cmin; n<=cmax; n++)
        //             this.CheckAdd_BottomBlock(bottoms, s.cells[m, n]);
        //     return 0 < bottoms.Count ? bottoms : null;
        // }

        // 미롤볼은 자체 터치로 터트리진 못한다.
        // you 타입과 동일한 블록을 찾는다.
        // you는 일반블록이다.
        private List<Cell> GetMirrorball(Cell me, BlockType targetBlockType)
        {
            // BlockType.None이면 가장 많은 노말블럭을 얻어서 처리
            if (BlockType.None == targetBlockType) 
                return this.GetMustNormal(null);
            var cells = new List<Cell>();
            for (int r=0; r<s.rowCount; r++)
                for (int c=0; c<s.colCount; c++) {
                    Cell cell = s.cells[r, c];
                    if (this.Check_MiddleBlock(me, cell) && targetBlockType == cell.block.type)
                        this.Add(cells, cell);
                }
            return cells;
        }

        // 기존 피날레 폭발 버전 ( 전체 한번에 터짐 )
        private List<Cell> GetFinale(Cell me)
        {
            // 살아 있는 모든 셀을 얻는다.
            var cells = new List<Cell>();
            for (int m = 0; m<s.rowCount; m++)
                for (int n = 0; n<s.colCount; n++)
                    this.CheckAdd(me, cells, s.cells[m, n]);
            return cells;
        }
        
        // 피날레 연쇄 폭발 버전 ( 한줄씩 여러번 터지게 수정 )
        private List<Cell> GetFinale(Cell me,int width)
        {
            var cells = new List<Cell>();
            //int w = width / 2;
            int rmin = Math.Max(me.row - width, 0);
            int rmax = Math.Min(me.row + width, (int)s.rowCount - 1);
            int cmin = Math.Max(me.col - width, 0);
            int cmax = Math.Min(me.col + width, (int)s.colCount - 1);
            for (int m = rmin; m<=rmax; m++)
            for (int n = cmin; n <= cmax; n++)
            {
                if (m == me.row-width || m == me.row + width || n == me.col-width || n == me.col +width)
                    this.CheckAdd(me, cells, s.cells[m, n]);
            }

            return 0 < cells.Count ? cells : null;
        }

        private List<WallResult> GetFinaleForWall(Cell me)
        {
            var wrs = new List<WallResult>();
            for (int r = 0; r < s.rowCount; r++)
                for (int c = 0; c < s.colCount; c++) {
                    Cell cell = s.cells[r, c];
                    this.CheckAdd_RightBlock(wrs, cell);
                    this.CheckAdd_BelowBlock(wrs, cell);
                }
            return 0 < wrs.Count ? wrs : null;
        }

        // private List<Cell> GetFinaleForBottom(Cell me)
        // {
        //     var bottoms = new List<Cell>();
        //     for (int m = 0; m<s.rowCount; m++)
        //         for (int n = 0; n<s.colCount; n++)
        //             this.CheckAdd_BottomBlock(bottoms, s.cells[m, n]);
        //     return 0 < bottoms.Count ? bottoms : null;
        // }

        private List<SideResult> GetSides(List<Cell> cells)
        {
            List<Cell> uniqCell = new List<Cell>();
            var sides = new List<SideResult>();
            foreach (var cell in cells) {
                SideResult side = new SideResult();
                side.fromBlockType = null != cell.block ? cell.block.type : BlockType.None;
                if (0 < cell.col) {
                    Cell c = s.cells[cell.row, cell.col-1];
                    if (CellType.Alive == c.type && -1 == uniqCell.IndexOf(c)) {
                        side.toCells.Add(c);
                        uniqCell.Add(c);
                    }
                }
                if (cell.col < s.colCount-1) {
                    Cell c = s.cells[cell.row, cell.col+1];
                    if (CellType.Alive == c.type && -1 == uniqCell.IndexOf(c)) {
                        side.toCells.Add(c);
                        uniqCell.Add(c);
                    }
                }
                if (0 < cell.row) {
                    Cell c = s.cells[cell.row-1, cell.col];
                    if (CellType.Alive == c.type && -1 == uniqCell.IndexOf(c)) {
                        side.toCells.Add(c);
                        uniqCell.Add(c);
                    }
                }
                if (cell.row < s.rowCount-1) {
                    Cell c = s.cells[cell.row+1, cell.col];
                    if (CellType.Alive == c.type && -1 == uniqCell.IndexOf(c)) {
                        side.toCells.Add(c);
                        uniqCell.Add(c);
                    }
                }
                if (0 < side.toCells.Count)
                    sides.Add(side);
            }
            return 0 < sides.Count ? sides : null;
        }

        // 스테이지내 가장 많인 수량을 가진 일반블록과 타입을 얻는다.
        private List<Cell> GetMustNormal(Cell me)
        {
            BlockType[] types = new BlockType[] {
                BlockType.Red,
                BlockType.Blue,
                BlockType.Green,
                BlockType.Yellow,
                BlockType.Purple,
                BlockType.Pink,
                BlockType.Brown,
            };
            List<Cell> result = null;
            foreach (BlockType type in types) {
                var cells = new List<Cell>();
                for (int c=0; c<s.colCount; c++)
                    for (int r=0; r<s.rowCount; r++) {
                        Cell cell = s.cells[r, c];
                        if (Check_MiddleBlock(me, cell) && type == cell.block.type) 
                            // 바리케이드에 갖쳐 있다면 넣지 않는다.
                            if (null == cell.topBlock || BlockType.Barricade != cell.topBlock.type)
                                cells.Add(cell);
                    }
                if (null == result || result.Count < cells.Count)
                    result = cells;
            }
            // 해당 블록만 유니크를 걸어준다.
            if (null != result)
                foreach (var cell in result)
                    if (null != cell.block)
                        this.uniq.Add(cell.block);
            return result;
        }


        private List<Cell> GetTarget(Cell me, int count)
        {
            var cells = new List<Cell>();
            var tmps = new List<Cell>();

            for (int x= 0; x < count; x++) {

                // 0순위 : 클리어 조건내에 미션클리어가 있다면 해당 조건을 얻고

                var ms = new List<Cell>();
                var ss = new List<Cell>();
                var ns = new List<Cell>();

                for (int n = 0; n<s.colCount; n++) {
                    for (int m = 0; m<s.rowCount; m++) {
                        Cell cell = s.cells[m, n];

                        // 일단 뭔가에 사용되고 있다면 다음 블록으로.
                        if (null != cell.block && this.uniq.Contains(cell.block))
                            continue;

                        for (int i = 0; i < s.clears.Count; i++) {
                            if (!s.clears[i].IsCleared) {
                                ClearType ct = s.clears[i].type;
                                switch (ct) {

                                    // 미션블록

                                    // 보텀블록
                                    case ClearType.Grass:
                                    case ClearType.RedCarpet:
                                    case ClearType.Puddle:
                                        if (CellType.Alive == cell.type && 
                                            null != cell.bottomBlock &&
                                            ((ClearType.Grass == ct && BlockType.Grass == cell.bottomBlock.type) || 
                                                (ClearType.RedCarpet == ct && BlockType.RedCarpet == cell.bottomBlock.type) || 
                                                (ClearType.Puddle == ct && BlockType.Puddle == cell.bottomBlock.type)) &&
                                            -1 == cells.IndexOf(cell))
                                        {
                                            // 트로피 타겟 제외
                                            if (cell.block is { IsNotDestroyAble: false })
                                            {
                                                ms.Add(cell);
                                            }
                                        }
                                        break;
                                    // 탑블록
                                    case ClearType.Barricade:
                                        if (CellType.Alive == cell.type && 
                                            null != cell.topBlock &&
                                            BlockType.Barricade == cell.topBlock.type &&
                                            -1 == cells.IndexOf(cell))
                                        {
                                            // 트로피 타겟 제외
                                            if (cell.block is { IsNotDestroyAble: false })
                                            {
                                                ms.Add(cell);
                                            }
                                        }
                                        break;
                                    // 미들블록
                                    case ClearType.Luckyball:
                                    case ClearType.TicketBox:
                                    case ClearType.Gemstone:
                                    case ClearType.Woodbox:
                                    case ClearType.Stand:
                                        if (CellType.Alive == cell.type && 
                                            null != cell.block &&
                                            BlockState.Fixed == cell.block.state && 
                                            (
                                                (ClearType.Luckyball == ct && BlockType.Luckyball == cell.block.type) || 
                                                (ClearType.TicketBox == ct && BlockType.TicketBox == cell.block.type) || 
                                                (ClearType.Gemstone == ct && BlockType.Gemstone == cell.block.type) ||
                                                (ClearType.Woodbox == ct && BlockType.Woodbox == cell.block.type) ||
                                                (ClearType.Stand == ct && BlockType.Stand == cell.block.type) ||
                                                (ClearType.IceCube == ct && BlockType.IceCube == cell.block.type) ||
                                                (ClearType.TopiarySpring == ct && BlockType.TopiarySpring == cell.block.type) ||
                                                (ClearType.TopiaryWinter == ct && BlockType.TopiaryWinter == cell.block.type) ||
                                                (ClearType.FloorLamp == ct && BlockType.FloorLamp == cell.block.type) ||
                                                (ClearType.TeaCup == ct && BlockType.TeaCup == cell.block.type) ||
                                                (ClearType.Vase == ct && BlockType.Vase == cell.block.type) ||
                                                (ClearType.Pumpkin == ct && BlockType.Pumpkin == cell.block.type) ||
                                                (ClearType.Lantern == ct && BlockType.Lantern == cell.block.type) ||
                                                (ClearType.Coconut == ct && BlockType.Coconut == cell.block.type) ||
                                                (ClearType.CannedSoda == ct && BlockType.CannedSoda == cell.block.type) ||
                                                (ClearType.CannedFood == ct && BlockType.CannedFood == cell.block.type) ||
                                                (ClearType.JewelStash == ct && BlockType.JewelStash == cell.block.type) ||
                                                (ClearType.Snow == ct && BlockType.Snow == cell.block.type) ||
                                                (ClearType.Pizza == ct && BlockType.Pizza == cell.block.type) ||
                                                (ClearType.Fridge == ct && BlockType.Fridge == cell.block.type) ||
                                                (ClearType.Fishbowl == ct && BlockType.Fishbowl == cell.block.type) ||
                                                (ClearType.BalloonBox == ct && (
                                                    BlockType.RainbowBalloonBox == cell.block.type ||
                                                    BlockType.RedBalloonBox == cell.block.type ||
                                                    BlockType.YellowBalloonBox == cell.block.type ||
                                                    BlockType.GreenBalloonBox == cell.block.type ||
                                                    BlockType.PurpleBalloonBox == cell.block.type
                                                )) ||
                                                (ClearType.RedBalloonBox == ct && BlockType.RedBalloonBox == cell.block.type) ||
                                                (ClearType.YellowBalloonBox == ct && BlockType.YellowBalloonBox == cell.block.type) ||
                                                (ClearType.GreenBalloonBox == ct && BlockType.GreenBalloonBox == cell.block.type) ||
                                                (ClearType.PurpleBalloonBox == ct && BlockType.PurpleBalloonBox == cell.block.type) ||
                                                (ClearType.RedWoodbox == ct && BlockType.RedWoodbox == cell.block.type) ||
                                                (ClearType.YellowWoodbox == ct && BlockType.YellowBalloonBox == cell.block.type) ||
                                                (ClearType.GreenWoodbox == ct && BlockType.GreenBalloonBox == cell.block.type) ||
                                                (ClearType.PurpleWoodbox == ct && BlockType.PurpleWoodbox == cell.block.type) ||
                                                (ClearType.Vault == ct && BlockType.Vault == cell.block.type) ||
                                                (ClearType.IronBox == ct && BlockType.IronBox == cell.block.type)
                                            ) &&
                                            -1 == cells.IndexOf(cell))
                                        {
                                            ms.Add(cell);
                                        }
                                        break;
                                    // 기타
                                    case ClearType.Throphy:
                                        // 트로피가 있다면
                                        if (CellType.Alive == cell.type && 
                                            null != cell.block && 
                                            BlockState.Fixed == cell.block.state && 
                                            BlockType.Trophy == cell.block.type)
                                        {
                                            if (!cell.block.IsNotDestroyAble)
                                            {
                                                // 화분바로 아랫것에 블록이 있다면 수집
                                                if (m + 1 < s.rowCount &&
                                                    this.Check(me, s.cells[m + 1, n]) &&
                                                    -1 == cells.IndexOf(s.cells[m + 1, n]))
                                                {
                                                    ms.Add(s.cells[m + 1, n]);
                                                }
                                            }
                                        }
                                        break;

                                    // 특수블록

                                    case ClearType.Special:
                                        if (CellType.Alive == cell.type && 
                                            null != cell.block &&
                                            BlockState.Fixed == cell.block.state && 
                                            cell.block.IsSpecial &&
                                            -1 == cells.IndexOf(cell))
                                        {
                                            ss.Add(cell);
                                        }
                                        break;
                                    //case ClearType.PaperPlane: 비행기가 비행기를 타겟하지는 않는다.
                                    case ClearType.Rocket:
                                    case ClearType.Bomb:
                                    case ClearType.Mirrorball:
                                    case ClearType.ShootingStar:
                                        if (CellType.Alive == cell.type && 
                                            null != cell.block &&
                                            BlockState.Fixed == cell.block.state && 
                                            (int)ct == (int)cell.block.type &&
                                            -1 == cells.IndexOf(cell))
                                        {
                                            ss.Add(cell);
                                        }
                                        break;

                                    // 일반블록

                                    case ClearType.Normal:
                                        if (CellType.Alive == cell.type && 
                                            null != cell.block &&
                                            BlockState.Fixed == cell.block.state && 
                                            cell.block.IsNormal &&
                                            -1 == cells.IndexOf(cell))
                                        {
                                            ns.Add(cell);
                                        }
                                        break;
                                    case ClearType.Red:
                                    case ClearType.Blue:
                                    case ClearType.Green:
                                    case ClearType.Yellow:
                                    case ClearType.Purple:
                                    case ClearType.Pink:
                                    case ClearType.Brown:
                                        if (CellType.Alive == cell.type && 
                                            null != cell.block &&
                                            BlockState.Fixed == cell.block.state && 
                                            (int)ct == (int)cell.block.type  &&
                                            -1 == cells.IndexOf(cell))
                                        {
                                            ns.Add(cell);
                                        }
                                        break;
                                }
                            }
                        }
                    }
                }

                // 클리어 조건내 미션블록 하고
                if (0 < ms.Count)
                    tmps = ms;
                // 클리어 조건내 특수블록 하고
                else if (0 < ss.Count)
                    tmps = ss;
                // 클리어 조건내 일반 블록 한다.
                else if (0 < ns.Count)
                    tmps = ns;

                // 랜덤으로 공격할 블럭을 하나 찾는다.
                // 1순위 : 미션 블록
                if (0 == tmps.Count)
                    for (int n = 0; n<s.colCount; n++)
                        for (int m = 0; m<s.rowCount; m++) {
                            Cell cell = s.cells[m, n];

                            // 일단 뭔가에 사용되고 있다면 다음 블록으로.
                            if (null != cell.block && this.uniq.Contains(cell.block))
                                continue;

                            // 바닥블록 : 잔디, 물웅덩이
                            if ((null == cell.block || (null != cell.block && BlockState.Fixed == cell.block.state && cell.block.IsNormal)) && 
                                null != cell.bottomBlock && 
                                (BlockType.Grass == cell.bottomBlock.type || BlockType.Puddle == cell.bottomBlock.type) &&
                                -1 == cells.IndexOf(cell))
                            {
                                tmps.Add(cell);
                            }
                            // 탑블록 : 바이케이드
                            else if (null != cell.topBlock &&
                                BlockType.Barricade == cell.topBlock.type &&
                                -1 == cells.IndexOf(cell))
                            {
                                tmps.Add(cell);
                            }
                            // 미들블록 : 나머지 모두
                            else if (this.Check_MiddleBlock(me, cell) &&
                                cell.block.IsMission && 
                                // 화분은 안하도록
                                BlockType.Trophy != cell.block.type &&
                                -1 == cells.IndexOf(cell))
                            {
                                // Ticketbox의 경우 미션 카운트가 0이면 추가 하지 않도록 한다.
                                if (BlockType.TicketBox == cell.block.type) {
                                    if (0 < s.GetClearCountdown(ClearType.TicketBox))
                                        tmps.Add(cell);
                                } else
                                    tmps.Add(cell);
                            }
                        }

                // 1.5순위 : 트로피의 경우 트로피 바로 아랫것을 타겟으로 잡는다.
                if (0 == tmps.Count)
                    for (int n = 0; n<s.colCount; n++)
                        for (int m = 0; m<s.rowCount; m++) {
                            Cell cell = s.cells[m, n];
                            // 트로피가 있다면
                            if (CellType.Alive == cell.type && 
                                null != cell.block && 
                                BlockState.Fixed == cell.block.state && 
                                BlockType.Trophy == cell.block.type)
                            {
                                // 화분바로 아랫것에 블록이 있다면 수집
                                if (m+1 < s.rowCount &&
                                    this.Check(me, s.cells[m+1, n]) &&
                                    -1 == cells.IndexOf(s.cells[m+1, n]))
                                {
                                    tmps.Add(s.cells[m+1, n]);
                                }
                            }
                        }

                // 2순위 : 특수 블록
                if (0 == tmps.Count)
                    for (int n = 0; n<s.colCount; n++)
                        for (int m = 0; m<s.rowCount; m++) {
                            Cell cell = s.cells[m, n];
                            if (this.Check(me, cell) &&
                                cell.block.IsSpecial &&
                                // 타겟이 타겟을 타겟하지 않도록...
                                BlockType.PaperPlane != cell.block.type &&
                                -1 == cells.IndexOf(cell))
                            {
                                tmps.Add(cell);
                            }
                        }

                // 3순위 : 일반 블록
                if (0 == tmps.Count)
                    for (int n = 0; n<s.colCount; n++)
                        for (int m = 0; m<s.rowCount; m++) {
                            Cell cell = s.cells[m, n];
                            if (this.Check(me, cell) &&
                                cell.block.IsNormal &&
                                -1 == cells.IndexOf(cell))
                            {
                                tmps.Add(cell);
                            }
                        }

                if (0 < tmps.Count)
                    this.Add(cells, tmps[random.Next(0, tmps.Count)]);

                tmps.Clear();
            }
            return 0 < cells.Count ? cells : null;
        }

        // 사용방법 : Shuffle<Cell>(tmp);
        // private static void Shuffle<T>(this IList<T> list)  
        // {  
        //     int n = list.Count;  
        //     while (n > 1) {  
        //         n--;  
        //         int k = random.Next(n + 1);  
        //         T value = list[k];  
        //         list[k] = list[n];  
        //         list[n] = value;  
        //     }  
        // }

    }
}
