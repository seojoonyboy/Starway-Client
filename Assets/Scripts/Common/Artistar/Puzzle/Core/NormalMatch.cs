using System;
using System.Collections.Generic;

namespace Artistar.Puzzle.Core
{
    public class NormalMatchResult
    {
        public BlockType blockType;
        public Cell[] cells;
        public MatchType type;
        public NormalMatchResult(BlockType blockType, Cell[] cells, MatchType type)
        {
            this.blockType = blockType;
            this.cells = cells;
            this.type = type;
        }
    }

    public class NormalMatch
    {
        private static System.Random randomIdx = new System.Random();
        private Stage s;
        private HashSet<Block> uniq;

        private delegate bool Getter(Zone zone, Cell me, out Cell[] result, out MatchType matchType);
        private Getter[] getters;

        public NormalMatch(Stage stage, List<Block> excludedBlocks = null)
        {
            this.s = stage;
            // 매칭에 포함 안되어야 할 블럭들
            this.uniq = new HashSet<Block>();
            if (null != excludedBlocks)
                foreach (Block block in excludedBlocks) 
                    if (null != block)
                        this.uniq.Add(block);
            // 당연하지만, 매칭 순서가 중요하다.
            this.getters = new Getter[8] {
                new Getter(this.GetSpecialFinaleMatch),
                new Getter(this.GetSpecialLaserMatch),
                new Getter(this.GetSpecialBombWith4Match),
                new Getter(this.GetSpecialBombMatch),
                new Getter(this.GetSpecialCrossMatch),
                new Getter(this.GetSpecialTargetWith3Match),
                new Getter(this.GetSpecialTargetMatch),
                new Getter(this.GetNormalMatch),
            };
        }

        // 셀 하나의 매칭 경우를 얻는다.
        // 중복으로 검사되지 않도록 HashSet을 이용하였다.
        public List<NormalMatchResult> AnalyseAll()
        {
            Cell[] outputs;
            MatchType matchType;
            var result = new List<NormalMatchResult>();
            foreach (Zone z in s.zones)
                foreach (Getter getter in this.getters)
                    for (int r = z.bottom; z.top <= r; r--)
                        for (int c = z.right; z.left <= c; c--) {
                            Cell cell = s.cells[r,c];
                            if (this.IsValidCell(cell) && getter(z, cell, out outputs, out matchType))
                                result.Add(new NormalMatchResult(cell.block.type, outputs, matchType));
                        }
            this.s.matchCount++;
            return 0 < result.Count ? result : null;
        }

        // 셀 여러개를 동시에 매칭 검사해서 가장 높은 매칭 결과들을 얻는다.
        public List<NormalMatchResult> Analyse(Cell[] cells)
        {
            var result = new List<NormalMatchResult>();
            foreach (Cell cell in cells) {
                NormalMatchResult mr = this.Analyse(cell);
                if (null != mr)
                    result.Add(mr);
            }
            this.s.matchCount++;
            return 0 < result.Count ? result : null;
        }

        // 셀 한개를 매칭 검사해서 가장 높은 매칭 결과 한 개를 얻는다.
        public NormalMatchResult Analyse(Cell cell)
        {
            Cell[] outputs;
            MatchType matchType;
            foreach (Getter getter in this.getters) {
                Zone z = this.FindZone(cell);
                if (null != z && this.IsValidCell(cell) && getter(z, cell, out outputs, out matchType))
                    return new NormalMatchResult(cell.block.type, outputs, matchType);
            }
            this.s.matchCount++;
            return null;
        }

        // 일반매칭과 특수매칭을 하고 나서 매칭된 셀 주위로 NormalSideAttack 영향을 받는 블록을 얻는다.
        public bool AnalyseSide(NormalMatchResult match, out List<Cell> result)
        {
            Cell cell = match.cells[0];
            var cells = new List<Cell>();
            int r = cell.row;
            int c = cell.col;
            this.s.matchCount++;
            // _A함수는 로컬함수임, 하단에 있음
            switch (match.type) {
                // 일반매치
                case MatchType.NormalLeftHorizontal:
                                A(-1, 0); A(-1, 1); A(-1, 2);
                    A( 0,-1);                               A( 0, 3);
                                A( 1, 0); A( 1, 1); A( 1, 2);
                    break;
                case MatchType.NormalCenterHorizontal:
                                A(-1,-1); A(-1, 0); A(-1, 1);
                    A( 0,-2);                               A( 0, 2);
                                A( 1,-1); A( 1, 0); A( 1, 1);
                    break;
                case MatchType.NormalRightHorizontal:
                                A(-1,-2); A(-1,-1); A(-1, 0);
                    A( 0,-3);                               A( 0, 1);
                                A( 1,-2); A( 1,-1); A( 1, 0);
                    break;
                case MatchType.NormalTopVertical:
                                A(-1, 0);
                    A( 0,-1);           A( 0, 1);
                    A( 1,-1);           A( 1, 1);
                    A( 2,-1);           A( 2, 1);
                                A( 3, 0);
                    break;
                case MatchType.NormalCenterVertical:
                                A(-2, 0);
                    A(-1,-1);           A(-1, 1);
                    A( 0,-1);           A( 0, 1);
                    A( 1,-1);           A( 1, 1);
                                A( 2, 0);
                    break;
                case MatchType.NormalBottomVertical:
                                A(-3, 0);
                    A(-2,-1);           A(-2, 1);
                    A(-1,-1);           A(-1, 1);
                    A( 0,-1);           A( 0, 1);
                                A( 1, 0);
                    break;
                // 특수매치 타겟
                case MatchType.SpecialTargetRightBottom:
                                A(-2,-1); A(-2, 0);
                    A(-1,-2);                     A(-1, 1);
                    A( 0,-2);                     A( 0, 1);
                                A( 1,-1); A( 1, 0);
                    break;
                case MatchType.SpecialTargetLeftBottom:
                                A(-2, 0); A(-2, 1);
                    A(-1,-1);                     A(-1, 2);
                    A( 0,-1);                     A( 0, 2);
                                A( 1, 0); A( 1, 1);
                    break;
                case MatchType.SpecialTargetLeftTop:
                                A(-1, 0); A(-1, 1);
                    A( 0,-1);                     A( 0, 2);
                    A( 1,-1);                     A( 1, 2);
                                A( 2, 0); A( 2, 1);
                    break;
                case MatchType.SpecialTargetRightTop:
                                A(-1,-1); A(-1, 0);
                    A( 0,-2);                     A( 0, 1);
                    A( 1,-2);                     A( 1, 1);
                                A( 2,-1); A( 2, 0);
                    break;
                // 특수매치 크로스
                case MatchType.SpecialCrossHorizontalLeft:
                                A(-1,-1); A(-1, 0); A(-1, 1); A(-1, 2);
                    A( 0,-2);                                         A( 0, 3);
                                A( 1,-1); A( 1, 0); A( 1, 1); A( 1, 2);
                    break;
                case MatchType.SpecialCrossHorizontalRight:
                                A(-1,-2); A(-1,-1); A(-1, 0); A(-1, 1);
                    A( 0,-3);                                         A( 0, 2);
                                A( 1,-2); A( 1,-1); A( 1, 0); A( 1, 1);
                    break;
                case MatchType.SpecialCrossVerticalTop:
                                A(-2, 0);
                    A(-1,-1);           A(-1, 1);
                    A( 0,-1);           A( 0, 1);
                    A( 1,-1);           A( 1, 1);
                    A( 2,-1);           A( 2, 1);
                                A( 3, 0);
                    break;
                case MatchType.SpecialCrossVerticalBottom:
                                A(-3, 0);
                    A(-2,-1);           A(-2, 1);
                    A(-1,-1);           A(-1, 1);
                    A( 0,-1);           A( 0, 1);
                    A( 1,-1);           A( 1, 1);
                                A( 2, 0);
                    break;
                // 특수매치 폭탄
                case MatchType.SpecialBombSickleRightTop:
                                A(-1,-2); A(-1,-1); A(-1, 0);
                    A( 0,-3);                               A( 0, 1);
                                A( 1,-2); A( 1,-1);           A( 1, 1);
                                        A( 2,-1);           A( 2, 1);
                                                    A( 3, 0);
                    break;
                case MatchType.SpecialBombSickleRightBottom:
                                                    A(-3, 0);
                                        A(-2,-1);           A(-2, 1);
                                A(-1,-2); A(-1,-1);           A(-1, 1);
                    A( 0,-3);                               A( 0, 1);
                                A( 1,-2); A( 1,-1); A( 1, 0);
                    break;
                case MatchType.SpecialBombSickleLeftBottom:
                                A(-3, 0);
                    A(-2,-1);           A(-2, 1);
                    A(-1,-1);           A(-1, 1); A(-1, 2);
                    A( 0,-1);                               A( 0, 3);
                                A( 1, 0); A( 1, 1); A( 1, 2);
                    break;
                case MatchType.SpecialBombSickleLeftTop:
                                A(-1, 0); A(-1, 1); A(-1, 2);
                    A( 0,-1);                               A( 0, 3);
                    A( 1,-1);           A( 1, 1); A( 1, 2);
                    A( 2,-1);           A( 2, 1);
                                A( 3, 0);
                    break;
                case MatchType.SpecialBombTeeTop:
                                A(-1,-1); A(-1, 0); A(-1, 1);
                    A( 0,-2);                               A( 0, 2);
                                A( 1,-1);           A( 1, 1);
                                A( 2,-1);           A( 2, 1);
                                        A( 3, 0);
                    break;
                case MatchType.SpecialBombTeeLeft:
                                A(-2, 0);
                    A(-1,-1);           A(-1, 1); A(-1, 2);
                    A( 0,-1);                               A( 0, 3);
                    A( 1,-1);           A( 1, 1); A( 1, 2);
                                A( 2, 0);
                    break;
                case MatchType.SpecialBombTeeBottom:
                                        A(-3, 0);
                                A(-2,-1);           A(-2, 1);
                                A(-1,-1);           A(-1, 1);
                    A( 0,-2);                               A( 0, 2);
                                A( 1,-1); A( 1, 0); A( 1, 1);
                    break;
                case MatchType.SpecialBombTeeRight:
                                                    A(-2, 0);
                                A(-1,-2); A(-1,-1);           A(-1, 1);
                    A( 0,-3);                               A( 0, 1);
                                A( 1,-2); A( 1,-1);           A( 1, 1);
                                                    A( 2, 0);
                    break;
                // 특수매치 레이져
                case MatchType.SpecialLaserHorizontal:
                                A(-1,-2); A(-1,-1); A(-1, 0); A(-1, 1); A(-1, 2);
                    A( 0,-3);                                                   A( 0, 3);
                                A( 1,-2); A( 1,-1); A( 1, 0); A( 1, 1); A( 1, 2);
                    break;
                case MatchType.SpecialLaserVertical:
                                A(-3, 0);
                    A(-2,-1);           A(-2, 1);
                    A(-1,-1);           A(-1, 1);
                    A( 0,-1);           A( 0, 1);
                    A( 1,-1);           A( 1, 1);
                    A( 2,-1);           A( 2, 1);
                                A( 3, 0);
                    break;
                // 특수매치 피날레
                case MatchType.SpecialFinaleTeeTop:
                                A(-1,-2); A(-1,-1); A(-1, 0); A(-1, 1); A(-1, 2);
                    A( 0,-3);                                                   A( 0, 3);
                                A( 1,-2); A( 1,-1);           A( 1, 1); A( 1, 2);
                                        A( 2,-1);           A( 2, 1);
                                                    A( 3, 0);
                    break;
                case MatchType.SpecialFinaleTeeLeft:
                                A(-3, 0);
                    A(-2,-1);           A(-2, 1);
                    A(-1,-1);           A(-1, 1); A(-1, 2);
                    A( 0,-1);                               A( 0, 3);
                    A( 1,-1);           A( 1, 1); A( 1, 2);
                    A( 2,-1);           A( 2, 1);
                                A( 3, 0);
                    break;
                case MatchType.SpecialFinaleTeeBottom:
                                                    A(-3, 0);
                                        A(-2,-1);           A(-2, 1);
                                A(-1,-2); A(-1,-1);           A(-1, 1); A(-1, 2);
                    A( 0,-3);                                                   A( 0, 3);
                                A( 1,-2); A( 1,-1); A( 1, 0); A( 1, 1); A( 1, 2);
                    break;
                case MatchType.SpecialFinaleTeeRight:
                                                    A(-3, 0);
                                        A(-2,-1);           A(-2, 1);
                                A(-1,-2); A(-1,-1);           A(-1, 1);
                    A( 0,-3);                               A( 0, 1);
                                A( 1,-2); A( 1,-1);           A( 1, 1);
                                        A( 2,-1);           A( 2, 1);
                                                    A( 3, 0);
                    break;
                // 특수매치 폭탄 + 4Match
                case MatchType.SpecialBombTeeTop4MatchLeft:
                                A(-1,-1); A(-1, 0); A(-1, 1); A(-1, 2);
                    A( 0,-2);                                         A( 0, 3);
                                A( 1,-1);           A( 1, 1); A( 1, 2);
                                A( 2,-1);           A( 2, 1);
                                        A( 3, 0);
                    break;
                case MatchType.SpecialBombTeeTop4MatchRight:
                                A(-1,-2); A(-1,-1); A(-1, 0); A(-1, 1);
                    A( 0,-3);                                         A( 0, 2);
                                A( 1,-2); A( 1,-1);           A( 1, 1);
                                        A( 2,-1);           A( 2, 1);
                                                    A( 3, 0);
                    break;
                case MatchType.SpecialBombTeeLeft4MatchTop:
                                A(-2, 0);
                    A(-1,-1);           A(-1, 1); A(-1, 2);
                    A( 0,-1);                               A( 0, 3);
                    A( 1,-1);           A( 1, 1); A( 1, 2);
                    A( 2,-1);           A( 2, 1);
                                A( 3, 0);
                    break;
                case MatchType.SpecialBombTeeLeft4MatchBottom:
                                A(-3, 0);
                    A(-2,-1);           A(-2, 1);
                    A(-1,-1);           A(-1, 1); A(-1, 2);
                    A( 0,-1);                               A( 0, 3);
                    A( 1,-1);           A( 1, 1); A( 1, 2);
                                A( 2, 0);
                    break;
                case MatchType.SpecialBombTeeBottom4MatchLeft:
                                        A(-3, 0);
                                A(-2,-1);           A(-2, 1);
                                A(-1,-1);           A(-1, 1); A(-1, 2);
                    A( 0,-2);                                         A( 0, 3);
                                A( 1,-1); A( 1, 0); A( 1, 1); A( 1, 2);
                    break;
                case MatchType.SpecialBombTeeBottom4MatchRight:
                                                    A(-3, 0);
                                        A(-2,-1);           A(-2, 1);
                                A(-1,-2); A(-1,-1);           A(-1, 1);
                    A( 0,-3);                                         A( 0, 2);
                                A( 1,-2); A( 1,-1); A( 1, 0); A( 1, 1);
                    break;
                case MatchType.SpecialBombTeeRight4MatchTop:
                                                    A(-2, 0);
                                A(-1,-2); A(-1,-1);           A(-1, 1);
                    A( 0,-3);                               A( 0, 1);
                                A( 1,-2); A( 1,-1);           A( 1, 1);
                                        A( 2,-1);           A( 2, 1);
                                                    A( 3, 0);
                    break;
                case MatchType.SpecialBombTeeRight4MatchBottom:
                                                    A(-3, 0);
                                        A(-2,-1);           A(-2, 1);
                                A(-1,-2); A(-1,-1);           A(-1, 1);
                    A( 0,-3);                               A( 0, 1);
                                A( 1,-2); A( 1,-1);           A( 1, 1);
                                                    A( 2, 0);
                    break;
                // 특수매치 타겟 + 3Match
                case MatchType.SpecialTargetRightBottom3MatchHorizontal:
                                        A(-2,-1); A(-2, 0);
                                A(-1,-2);                     A(-1, 1);
                    A( 0,-3);                               A( 0, 1);
                                A( 1,-2); A( 1,-1); A( 1, 0);
                    break;
                case MatchType.SpecialTargetRightBottom3MatchVertical:
                                        A(-3, 0);
                                A(-2,-1);           A(-2, 1);
                    A(-1,-2);                     A(-1, 1);
                    A( 0,-2);                     A( 0, 1);
                                A( 1,-1); A( 1, 0);
                    break;
                case MatchType.SpecialTargetLeftBottom3MatchHorizontal:
                                A(-2, 0); A(-2, 1);
                    A(-1,-1);                     A(-1, 2);
                    A( 0,-1);                               A( 0, 3);
                                A( 1, 0); A( 1, 1); A( 1, 2);
                    break;
                case MatchType.SpecialTargetLeftBottom3MatchVertical:
                                A(-3, 0);
                    A(-2,-1);          A(-2, 1);
                    A(-1,-1);                    A(-1, 2);
                    A( 0,-1);                    A( 0, 2);
                                A( 1, 0); A( 1, 1);
                    break;
                case MatchType.SpecialTargetLeftTop3MatchHorizontal:
                                A(-1, 0); A(-1, 1); A(-1, 2);
                    A( 0,-1);                               A( 0, 3);
                    A( 1,-1);                     A( 1, 2);
                                A( 2, 0); A( 2, 1);
                    break;
                case MatchType.SpecialTargetLeftTop3MatchVertical:
                                A(-1, 0); A(-1, 1);
                    A( 0,-1);                     A( 0, 2);
                    A( 1,-1);                     A( 1, 2);
                    A( 2,-1);           A( 2, 1);
                                A( 3, 0);
                    break;
                case MatchType.SpecialTargetRightTop3MatchHorizontal:
                                A(-1,-2); A(-1,-1); A(-1, 0);
                    A( 0,-3);                               A( 0, 1);
                                A( 1,-2);                     A( 1, 1);
                                        A( 2,-1); A( 2, 0);
                    break;
                case MatchType.SpecialTargetRightTop3MatchVertical:
                                A(-1,-1); A(-1, 0);
                    A( 0,-2);                     A( 0, 1);
                    A( 1,-2);                     A( 1, 1);
                                A( 2,-1);           A( 2, 1);
                                        A( 3, 0);
                    break;
                default:
                    result = null;
                    return false;
            }
            if (0 < cells.Count) {
                result = cells;
                return true;
            } else {
                result = null;
                return false;
            }
            // NOTE: 로컬함수가 리턴 밑에 있다.
            void A(int offsetRow, int offsetCol)
            {
                if (0 <= r + offsetRow &&
                    r + offsetRow < this.s.rowCount &&
                    0 <= c + offsetCol &&
                    c + offsetCol < this.s.colCount)
                {
                    Cell tmpCell = this.s.cells[r+offsetRow, c+offsetCol];
                    if (CellType.Alive == tmpCell.type && null != tmpCell.block)
                        cells.Add(tmpCell);
                }
            }
        }

        public void Clear()
        {
            this.uniq.Clear();
        }

        ////// PRIVATE METHOD //////

        private Zone FindZone(Cell cell)
        {
            foreach (Zone z in s.zones)
                if (z.left <= cell.col && cell.col <= z.right && z.top <= cell.row && cell.row <= z.bottom)
                    return z;
            return null;
        }
        
        private bool IsValidCell(Cell cell)
        {
            return
                CellType.Alive == cell.type && 
                null != cell.block && 
                cell.block.IsNormal &&
                BlockState.Fixed == cell.block.state &&
                ! this.uniq.Contains(cell.block);
        }

        private bool IsSameBlockTypeAndTouch(BlockType type, Cell[] cells)
        {
            foreach (Cell cell in cells) {
                Block block = cell.block;
                if (block == null || block.type != type || this.uniq.Contains(block) || BlockState.Fixed != block.state)
                    return false;
            }
            for (int i = 0; i < cells.Length; i++)
                this.uniq.Add(cells[i].block);
            return true;
        }

        private static bool IsInZone(Zone z, int r, int c, int left, int top, int right, int bottom) 
        {
            return z.left<=c+left && z.top<=r+top && c+right<=z.right && r+bottom<=z.bottom;
        }

        // 일반매치
        private bool GetNormalMatch(Zone z, Cell me, out Cell[] result, out MatchType matchType)
        {
            int r = me.row;
            int c = me.col;
            BlockType blockType = me.block.type;
            // 수평3칸, 기준블럭이 왼쪽
            if (NormalMatch.IsInZone(z, r, c, 0, 0, 2, 0)) {
                Cell[] cells = new Cell[3] { s.cells[r,c], s.cells[r,c+1], s.cells[r,c+2] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.NormalLeftHorizontal;
                    return true;
                }
            }
            // 수평3칸, 기준블럭이 중앙
            if (NormalMatch.IsInZone(z, r, c, -1, 0, 1, 0)) {
                Cell[] cells = new Cell[3] { s.cells[r,c], s.cells[r,c-1], s.cells[r,c+1] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.NormalCenterHorizontal;
                    return true;
                }
            }
            // 수평3칸, 기준블럭이 오른쪽
            if (NormalMatch.IsInZone(z, r, c, -2, 0, 0, 0)) {
                Cell[] cells = new Cell[3] { s.cells[r,c], s.cells[r,c-2], s.cells[r,c-1] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.NormalRightHorizontal;
                    return true;
                }
            }
            // 수직3칸, 기준블럭이 윗쪽
            if (NormalMatch.IsInZone(z, r, c, 0, 0, 0, 2)) {
                Cell[] cells = new Cell[3] { s.cells[r,c], s.cells[r+1,c], s.cells[r+2,c] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.NormalTopVertical;
                    return true;
                }
            }
            // 수직3칸, 기준블럭이 중앙
            if (NormalMatch.IsInZone(z, r, c, 0, -1, 0, 1)) {
                Cell[] cells = new Cell[3] { s.cells[r,c], s.cells[r-1,c], s.cells[r+1,c] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.NormalCenterVertical;
                    return true;
                }
            }
            // 수직3칸 기준블럭이 아랫쪽
            if (NormalMatch.IsInZone(z, r, c, 0, -2, 0, 0)) {
                Cell[] cells = new Cell[3] { s.cells[r,c], s.cells[r-2,c], s.cells[r-1,c] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.NormalBottomVertical;
                    return true;
                }
            }
            result = null;
            matchType = MatchType.None;
            return false;
        }

        // 특수매치/타겟
        private bool GetSpecialTargetMatch(Zone z, Cell me, out Cell[] result, out MatchType matchType)
        {
            int r = me.row;
            int c = me.col;
            BlockType blockType = me.block.type;
            // 2x2, 기준블럭이 우하단 기준
            if (NormalMatch.IsInZone(z, r, c, -1, -1, 0, 0)) {
                Cell[] cells = new Cell[4] { s.cells[r,c], s.cells[r-1,c-1], s.cells[r-1,c], s.cells[r,c-1] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialTargetRightBottom;
                    return true;
                }
            }
            // 2x2, 기준블럭이 좌하단 기준
            if (NormalMatch.IsInZone(z, r, c, 0, -1, 1, 0)) {
                Cell[] cells = new Cell[4] { s.cells[r,c], s.cells[r-1,c], s.cells[r-1,c+1], s.cells[r,c+1] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialTargetLeftBottom;
                    return true;
                }
            }
            // 2x2, 기준블럭이 좌상단 기준
            if (NormalMatch.IsInZone(z, r, c, 0, 0, 1, 1)) {
                Cell[] cells = new Cell[4] { s.cells[r,c], s.cells[r,c+1], s.cells[r+1,c], s.cells[r+1,c+1] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialTargetLeftTop;
                    return true;
                }
            }
            // 2x2, 기준블럭이 우상단 기준
            if (NormalMatch.IsInZone(z, r, c, -1, 0, 0, 1)) {
                Cell[] cells = new Cell[4] { s.cells[r,c], s.cells[r,c-1], s.cells[r+1,c-1], s.cells[r+1,c] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialTargetRightTop;
                    return true;
                }
            }
            result = null;
            matchType = MatchType.None;
            return false;
        }

        // 특수매치/크로스
        private bool GetSpecialCrossMatch(Zone z, Cell me, out Cell[] result, out MatchType matchType)
        {
            int r = me.row;
            int c = me.col;
            BlockType blockType = me.block.type;
            // 1x4, 수평모양 좌측기준블록
            if (NormalMatch.IsInZone(z, r, c, -1, 0, 2, 0)) {
                Cell[] cells = new Cell[4] { s.cells[r,c], s.cells[r,c-1], s.cells[r,c+1], s.cells[r,c+2] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialCrossHorizontalLeft;
                    return true;
                }
            }
            // 1x4, 수평모양 우측기준블록
            if (NormalMatch.IsInZone(z, r, c, -2, 0, 1, 0)) {
                Cell[] cells = new Cell[4] { s.cells[r,c], s.cells[r,c-2], s.cells[r,c-1], s.cells[r,c+1] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialCrossHorizontalRight;
                    return true;
                }
            }
            // 1x4, 수직모양 윗쪽기준블록
            if (NormalMatch.IsInZone(z, r, c, 0, -1, 0, 2)) {
                Cell[] cells = new Cell[4] { s.cells[r,c], s.cells[r-1,c], s.cells[r+1,c], s.cells[r+2,c] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialCrossVerticalTop;
                    return true;
                }
            }
            // 1x4, 수직모양 아랫쪽기준블록
            if (NormalMatch.IsInZone(z, r, c, 0, -2, 0, 1)) {
                Cell[] cells = new Cell[4] { s.cells[r,c], s.cells[r-2,c], s.cells[r-1,c], s.cells[r+1,c] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialCrossVerticalBottom;
                    return true;
                }
            }
            result = null;
            matchType = MatchType.None;
            return false;
        }

        // 특수매치/폭탄
        private bool GetSpecialBombMatch(Zone z, Cell me, out Cell[] result, out MatchType matchType)
        {
            int r = me.row;
            int c = me.col;
            BlockType blockType = me.block.type;
            // ㄱ자 모양, 우상단 기준블록
            if (NormalMatch.IsInZone(z, r, c, -2, 0, 0, 2)) {
                Cell[] cells = new Cell[5] { s.cells[r,c], s.cells[r,c-2], s.cells[r,c-1], s.cells[r+1,c], s.cells[r+2,c] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialBombSickleRightTop;
                    return true;
                }
            }
            // 90도 돌린 ㄱ자 모양, 우하단 기준블록
            if (NormalMatch.IsInZone(z, r, c, -2, -2, 0, 0)) {
                Cell[] cells = new Cell[5] { s.cells[r,c], s.cells[r-2,c], s.cells[r-1,c], s.cells[r,c-2], s.cells[r,c-1] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialBombSickleRightBottom;
                    return true;
                }
            }
            // 180도 돌린 ㄱ자 모양 => ㄴ자 모양, 좌하단 기준블록
            if (NormalMatch.IsInZone(z, r, c, 0, -2, 2, 0)) {
                Cell[] cells = new Cell[5] { s.cells[r,c], s.cells[r-2,c], s.cells[r-1,c], s.cells[r,c+1], s.cells[r,c+2] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialBombSickleLeftBottom;
                    return true;
                }
            }
            // 270도 돌린 ㄱ자 모양, 좌상단 기준블록
            if (NormalMatch.IsInZone(z, r, c, 0, 0, 2, 2)) {
                Cell[] cells = new Cell[5] { s.cells[r,c], s.cells[r,c+1], s.cells[r,c+2], s.cells[r+1,c], s.cells[r+2,c] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialBombSickleLeftTop;
                    return true;
                }
            }

            // T자모양 : 기준블록이 윗쪽
            if (NormalMatch.IsInZone(z, r, c, -1, 0, 1, 2)) {
                Cell[] cells = new Cell[5] { s.cells[r,c], s.cells[r,c-1], s.cells[r,c+1], s.cells[r+1,c], s.cells[r+2,c] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialBombTeeTop;
                    return true;
                }
            }
            // T자모양 : 기준블록이 왼쪽
            if (NormalMatch.IsInZone(z, r, c, 0, -1, 2, 1)) {
                Cell[] cells = new Cell[5] { s.cells[r,c], s.cells[r-1,c], s.cells[r,c+1], s.cells[r,c+2], s.cells[r+1,c] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialBombTeeLeft;
                    return true;
                }
            }
            // T자모양 : 기준블록이 아랬쪽
            if (NormalMatch.IsInZone(z, r, c, -1, -2, 1, 0)) {
                Cell[] cells = new Cell[5] { s.cells[r,c], s.cells[r-2,c], s.cells[r-1,c], s.cells[r,c-1], s.cells[r,c+1] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialBombTeeBottom;
                    return true;
                }
            }
            // T자모양 : 기준블록이 오른쪽
            if (NormalMatch.IsInZone(z, r, c, -2, -1, 0, 1)) {
                Cell[] cells = new Cell[5] { s.cells[r,c], s.cells[r-1,c], s.cells[r,c-2], s.cells[r,c-1], s.cells[r+1,c] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialBombTeeRight;
                    return true;
                }
            }
            result = null;
            matchType = MatchType.None;
            return false;
        }

        // 특수매치/레이져
        private bool GetSpecialLaserMatch(Zone z, Cell me, out Cell[] result, out MatchType matchType)
        {
            int r = me.row;
            int c = me.col;
            BlockType blockType = me.block.type;
            // 1x5, 특수블럭/레이져 : 수평모양 I
            if (NormalMatch.IsInZone(z, r, c, -2, 0, 2, 0)) {
                Cell[] cells = new Cell[5] { s.cells[r,c], s.cells[r,c-2], s.cells[r,c-1], s.cells[r,c+1], s.cells[r,c+2] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialLaserHorizontal;
                    return true;
                }
            }
            // 5x1, 특수블럭/레이져 : 수직모양 I
            if (NormalMatch.IsInZone(z, r, c, 0, -2, 0, 2)) {
                Cell[] cells = new Cell[5] { s.cells[r,c], s.cells[r-2,c], s.cells[r-1,c], s.cells[r+1,c], s.cells[r+2,c] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialLaserVertical;
                    return true;
                }
            }
            result = null;
            matchType = MatchType.None;
            return false;
        }

        // 특수매치/피날레
        private bool GetSpecialFinaleMatch(Zone z, Cell me, out Cell[] result, out MatchType matchType)
        {
            int r = me.row;
            int c = me.col;
            BlockType blockType = me.block.type;
            // 특수블럭/피날레 : 기준블록이 윗쪽
            if (NormalMatch.IsInZone(z, r, c, -2, 0, 2, 2)) {
                Cell[] cells = new Cell[7] { s.cells[r,c], s.cells[r,c-2], s.cells[r,c-1], s.cells[r,c+1], s.cells[r,c+2], s.cells[r+1,c], s.cells[r+2,c] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialFinaleTeeTop;
                    return true;
                }
            }
            // 특수블럭/피날레 : 기준블록이 왼쪽
            if (NormalMatch.IsInZone(z, r, c, 0, -2, 2, 2)) {
                Cell[] cells = new Cell[7] { s.cells[r,c], s.cells[r-2,c], s.cells[r-1,c], s.cells[r,c+1], s.cells[r,c+2], s.cells[r+1,c], s.cells[r+2,c] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialFinaleTeeLeft;
                    return true;
                }
            }
            // 특수블럭/피날레 : 기준블록이 아랫쪽
            if (NormalMatch.IsInZone(z, r, c, -2, -2, 2, 0)) {
                Cell[] cells = new Cell[7] { s.cells[r,c], s.cells[r-2,c], s.cells[r-1,c], s.cells[r,c-2], s.cells[r,c-1], s.cells[r,c+1], s.cells[r,c+2] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialFinaleTeeBottom;
                    return true;
                }
            }
            // 특수블럭/피날레 : 기준블록이 오른쪽
            if (NormalMatch.IsInZone(z, r, c, -2, -2, 0, 2)) {
                Cell[] cells = new Cell[7] { s.cells[r,c], s.cells[r-2,c], s.cells[r-1,c], s.cells[r,c-2], s.cells[r,c-1], s.cells[r+1,c], s.cells[r+2,c] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialFinaleTeeRight;
                    return true;
                }
            }
            result = null;
            matchType = MatchType.None;
            return false;
        }

        // 특수매치/폭탄 + 4Match
        private bool GetSpecialBombWith4Match(Zone z, Cell me, out Cell[] result, out MatchType matchType) 
        {
            int r = me.row;
            int c = me.col;
            BlockType blockType = me.block.type;
            // T자모양 : 기준블록 상단 4Match 좌측
            if (NormalMatch.IsInZone(z, r, c, -1, 0, 2, 2)) {
                Cell[] cells = new Cell[6] { s.cells[r,c], s.cells[r,c-1], s.cells[r,c+1], s.cells[r,c+2], s.cells[r+1,c], s.cells[r+2,c] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialBombTeeTop4MatchLeft;
                    return true;
                }
            }
            // T자모양 : 기준블록 상단 4Match 우측
            if (NormalMatch.IsInZone(z, r, c, -2, 0, 1, 2)) {
                Cell[] cells = new Cell[6] { s.cells[r,c], s.cells[r,c-2], s.cells[r,c-1], s.cells[r,c+1], s.cells[r+1,c], s.cells[r+2,c] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialBombTeeTop4MatchRight;
                    return true;
                }
            }
            // T자모양 : 기준블록 좌측 4Match 상단
            if (NormalMatch.IsInZone(z, r, c, 0, -1, 2, 2)) {
                Cell[] cells = new Cell[6] { s.cells[r,c], s.cells[r-1,c], s.cells[r,c+1], s.cells[r,c+2], s.cells[r+1,c], s.cells[r+2,c] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialBombTeeLeft4MatchTop;
                    return true;
                }
            }
            // T자모양 : 기준블록 좌측 4Match 하단
            if (NormalMatch.IsInZone(z, r, c, 0, -2, 2, 1)) {
                Cell[] cells = new Cell[6] { s.cells[r,c], s.cells[r-2,c], s.cells[r-1,c], s.cells[r,c+1], s.cells[r,c+2], s.cells[r+1,c] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialBombTeeLeft4MatchBottom;
                    return true;
                }
            }
            // T자모양 : 기준블록 하단 4Match 좌측
            if (NormalMatch.IsInZone(z, r, c, -1, -2, 2, 0)) {
                Cell[] cells = new Cell[6] { s.cells[r,c], s.cells[r-2,c], s.cells[r-1,c], s.cells[r,c-1], s.cells[r,c+1], s.cells[r,c+2] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialBombTeeBottom4MatchLeft;
                    return true;
                }
            }
            // T자모양 : 기준블록 하단 4Match 우측
            if (NormalMatch.IsInZone(z, r, c, -2, -2, 1, 0)) {
                Cell[] cells = new Cell[6] { s.cells[r,c], s.cells[r-2,c], s.cells[r-1,c], s.cells[r,c-2], s.cells[r,c-1], s.cells[r,c+1] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialBombTeeBottom4MatchRight;
                    return true;
                }
            }
            // T자모양 : 기준블록 우측 4Match 상단
            if (NormalMatch.IsInZone(z, r, c, -2, -1, 0, 2)) {
                Cell[] cells = new Cell[6] { s.cells[r,c], s.cells[r-1,c], s.cells[r,c-2], s.cells[r,c-1], s.cells[r+1,c], s.cells[r+2,c] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialBombTeeRight4MatchTop;
                    return true;
                }
            }
            // T자모양 : 기준블록 우측 4Match 하단
            if (NormalMatch.IsInZone(z, r, c, -2, -2, 0, 1)) {
                Cell[] cells = new Cell[6] { s.cells[r,c], s.cells[r-2,c], s.cells[r-1,c], s.cells[r,c-2], s.cells[r,c-1], s.cells[r+1,c] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialBombTeeRight4MatchBottom;
                    return true;
                }
            }
            result = null;
            matchType = MatchType.None;
            return false;
        }

        // 특수매치/타겟 + 3Match
        private bool GetSpecialTargetWith3Match(Zone z, Cell me, out Cell[] result, out MatchType matchType)
        {
            int r = me.row;
            int c = me.col;
            BlockType blockType = me.block.type;
            // 2x2+1, 기준블록 우하단+수평3매치
            if (NormalMatch.IsInZone(z, r, c, -2, -1, 0, 0)) {
                Cell[] cells = new Cell[5] { s.cells[r,c], s.cells[r-1,c-1], s.cells[r-1,c], s.cells[r,c-2], s.cells[r,c-1] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialTargetRightBottom3MatchHorizontal;
                    return true;
                }
            }
            // 2x2+1, 기준블록 우하단+수직3매치
            if (NormalMatch.IsInZone(z, r, c, -1, -2, 0, 0)) {
                Cell[] cells = new Cell[5] { s.cells[r,c], s.cells[r-2,c], s.cells[r-1,c-1], s.cells[r-1,c], s.cells[r,c-1] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialTargetRightBottom3MatchVertical;
                    return true;
                }
            }
            // 2x2+1, 기준블록 좌하단+수평3매치
            if (NormalMatch.IsInZone(z, r, c, 0, -1, 2, 0)) {
                Cell[] cells = new Cell[5] { s.cells[r,c], s.cells[r-1,c], s.cells[r-1,c+1], s.cells[r,c+1], s.cells[r,c+2] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialTargetLeftBottom3MatchHorizontal;
                    return true;
                }
            }
            // 2x2+1, 기준블록 좌하단+수직3매치
            if (NormalMatch.IsInZone(z, r, c, 0, -2, 1, 0)) {
                Cell[] cells = new Cell[5] { s.cells[r,c], s.cells[r-2,c], s.cells[r-1,c], s.cells[r-1,c+1], s.cells[r,c+1] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialTargetLeftBottom3MatchVertical;
                    return true;
                }
            }
            // 2x2+1, 기준블록 좌상단+수평3매치
            if (NormalMatch.IsInZone(z, r, c, 0, 0, 2, 1)) {
                Cell[] cells = new Cell[5] { s.cells[r,c], s.cells[r,c+1], s.cells[r,c+2], s.cells[r+1,c], s.cells[r+1,c+1] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialTargetLeftTop3MatchHorizontal;
                    return true;
                }
            }
            // 2x2+1, 기준블록 좌상단+수직3매치
            if (NormalMatch.IsInZone(z, r, c, 0, 0, 1, 2)) {
                Cell[] cells = new Cell[5] { s.cells[r,c], s.cells[r,c+1], s.cells[r+1,c], s.cells[r+1,c+1], s.cells[r+2,c] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialTargetLeftTop3MatchVertical;
                    return true;
                }
            }
            // 2x2+1, 기준블록 우상단+수평3매치
            if (NormalMatch.IsInZone(z, r, c, -2, 0, 0, 1)) {
                Cell[] cells = new Cell[5] { s.cells[r,c], s.cells[r,c-2], s.cells[r,c-1], s.cells[r+1,c-1], s.cells[r+1,c] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialTargetRightTop3MatchHorizontal;
                    return true;
                }
            }
            // 2x2+1, 기준블럭 우상단+수직3매치
            if (NormalMatch.IsInZone(z, r, c, -1, 0, 0, 2)) {
                Cell[] cells = new Cell[5] { s.cells[r,c], s.cells[r,c-1], s.cells[r+1,c-1], s.cells[r+1,c], s.cells[r+2,c] };
                if (this.IsSameBlockTypeAndTouch(blockType, cells)) {
                    result = cells;
                    matchType = MatchType.SpecialTargetRightTop3MatchVertical;
                    return true;
                }
            }
            result = null;
            matchType = MatchType.None;
            return false;
        }
    }
}
