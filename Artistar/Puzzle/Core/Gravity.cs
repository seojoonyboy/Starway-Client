using System;
using System.Collections.Generic;
using UnityEngine;

namespace Artistar.Puzzle.Core
{
    public enum TossType 
    {
        Normal = 0,
        Genesis = 1,
        WrapIn= 2,
        WrapOut = 3,
    };

    public class Toss
    {
        public int no;
        public Cell from;
        public Cell to;
        public Block block;
        public TossType type;

        public int fromRow = 0;
        public int fromCol = 0;
        public int toRow = 0;
        public int toCol = 0;

        public Toss(int no, Cell from, Cell to, Block block, TossType type)
        {
            this.no = no;
            this.from = from;
            this.to = to;
            this.block = block;
            this.type = type;
            if (null != from) {
                this.fromRow = from.row;
                this.fromCol = from.col;
            }
            if (null != to) {
                this.toRow = to.row;
                this.toCol = to.col;
            }
        }
    }

    public class Snap
    {
        public int no;
        public List<Toss> tosses;
        public Snap(int no, List<Toss> tosses)
        {
            this.no = no;
            this.tosses = tosses;
        }
    }

    // 블럭단위로 나눈움직임 목록
    public class Movement 
    {
        public Block block;
        List<Toss> tosses;
        public Movement(Block block)
        {
            this.block = block;
        }
    }

    public static class Gravity
    {
        public static Dictionary<Block, List<Toss>> CalcMovements(Stage s)
        {
            List<Snap> snaps = Gravity.CalcSnaps(s);
            if (null != snaps) {
                Dictionary<Block, List<Toss>> movements = new Dictionary<Block, List<Toss>>(); 
                foreach (Snap snap in snaps) {
                    foreach (Toss toss in snap.tosses) {
                        if (null == toss.block)
                            Debug.Log("ERROR : toss가 널 입니다.");
                        else {
                            if (! movements.ContainsKey(toss.block))
                                movements.Add(toss.block, new List<Toss>());
                            movements[toss.block].Add(toss);
                        }
                    }
                }
                return movements;
            } else
                return null;
        }

        private static List<Snap> CalcSnaps(Stage s)
        {
            List<Snap> snaps = new List<Snap>();
            int no = 0;
            List<Toss> tosses;
            while (Gravity.takeTossesVertically(no, s, out tosses)) {
                snaps.Add(new Snap(no, tosses));
                no++;
            }
            while (Gravity.takeTosses(no, s, out tosses)) {
                snaps.Add(new Snap(no, tosses));
                no++;
            }
            return 0 == snaps.Count ? null : snaps;
        }

        private static bool takeTossesVertically(int no, Stage s, out List<Toss> tosses)
        {
            // 좌우균등 분배를 위해 시작위치 셀을 검색용으로 사용하고 있음
            HashSet<Cell> fromCells = new HashSet<Cell>();

            // 셀의 이동 목록
            List<Toss> result = new List<Toss>();
            Dictionary<Cell, Toss> wrapIns = new Dictionary<Cell, Toss>();

            // NOTE: 워프 기능 때문에 역순으로 해야 할지 논의 필요
            // for (int i=s.zones.Count-1; i>=0; i--) {
            //     Zone z = s.zones[i];
            foreach (Zone z in s.zones) {

                // 1.WrapOut에 새로운 블록을 넣어주고
                for (int r = z.bottom; z.top <= r; r--) {
                    for (int c = z.right; z.left <= c; c--) {
                        Cell cell = s.cells[r, c];
                        if (null == cell.block && CellType.Alive == cell.type && CellAttr.WarpOut == cell.attr) {
                            Cell wrapInCell = cell.wrapCell;
                            if (wrapIns.ContainsKey(wrapInCell) && null == cell.block) {
                                Toss tossWrapIn = wrapIns[wrapInCell];
                                Block block = Block.Factory(tossWrapIn.block);
                                Toss toss = new Toss(no, null, cell, block, TossType.WrapOut);
                                toss.fromRow = cell.row - 1;
                                toss.fromCol = cell.col;
                                cell.block = block;
                                result.Add(toss);
                            }
                        }
                    }
                }

                // 2.WrapIn으로 사라질 블록을 처리하고
                for (int r = z.bottom; z.top <= r; r--) {
                    for (int c = z.right; z.left <= c; c--) {
                        Cell cell = s.cells[r, c];
                        if (Gravity.IsMoveableBlock(cell) && CellAttr.WarpIn == cell.attr) {
                            Cell wrapOutCell = cell.wrapCell;
                            if (null != cell.block && null != wrapOutCell && null == wrapOutCell.block) {
                                Toss toss = new Toss(no, cell, null, cell.block, TossType.WrapIn);
                                toss.toRow = cell.row + 1;
                                toss.toCol = cell.col;
                                cell.block = null;
                                result.Add(toss);
                                wrapIns.Add(cell, toss);
                            }
                        }
                    }
                }

                // 3.일반블록을 움직인다.
                // NOTO: 맨 밑바닥은 고정으로 확정 -> -1함
                for (int r = z.bottom-1; z.top <= r; r--) {
                    // 1.바로아래 이동
                    for (int c = z.right; z.left <= c; c--) {
                        Cell from = s.cells[r, c];
                        // 셀이 살아 있고 셀 내의 블럭이 이동가능하고 플로팅의 경우에만 이동 가능한지 체크
                        if (Gravity.IsMoveableBlock(from)) {
                            Toss toss;
                            if (Gravity.UpdateDownCell(no, s, z, from, ref fromCells, out toss))
                                result.Add(toss);
                        }
                    }
                }
            }

            // 제네시스셀이 비었다면 블록을 하나 넣어준다.
            foreach (Genesis g in s.genesises) {
                Cell c = s.cells[g.row, g.col];
                if (null == c.block) {
                    Block block = s.CreateBlockFromGenesis(g);
                    if (null != block) {
                        Toss ts = new Toss(no, null, c, block, TossType.Genesis);
                        c.block = block;
                        result.Add(ts);
                    }
                }
            }

            fromCells = null;
            tosses = 0 < result.Count ? result : null;
            return null != tosses;
        }

        private static bool takeTosses(int no, Stage s, out List<Toss> tosses)
        {
            // 좌우균등 분배를 위해 시작위치 셀을 검색용으로 사용하고 있음
            HashSet<Cell> fromCells = new HashSet<Cell>();

            // 셀의 이동 목록
            List<Toss> result = new List<Toss>();
            Dictionary<Cell, Toss> wrapIns = new Dictionary<Cell, Toss>();

            // for (int i=s.zones.Count-1; i>=0; i--) {
            //     Zone z = s.zones[i];
            foreach (Zone z in s.zones) {
                // Debug.Log("Zone " + z.left + "," + z.top + "," + z.right + "," + z.bottom);

                // 1.WrapOut에 새로운 블록을 넣어주고
                for (int r = z.bottom; z.top <= r; r--) {
                    for (int c = z.right; z.left <= c; c--) {
                        Cell cell = s.cells[r, c];
                        if (null == cell.block && CellType.Alive == cell.type && CellAttr.WarpOut == cell.attr) {
                            Cell wrapInCell = cell.wrapCell;
                            if (wrapIns.ContainsKey(wrapInCell) && null == cell.block) {
                                Toss tossWrapIn = wrapIns[wrapInCell];
                                Block block = Block.Factory(tossWrapIn.block);
                                Toss toss = new Toss(no, null, cell, block, TossType.WrapOut);
                                toss.fromRow = cell.row - 1;
                                toss.fromCol = cell.col;
                                cell.block = block;
                                result.Add(toss);
                            }
                        }
                    }
                }

                // 2.WrapIn으로 사라질 블록을 처리하고
                for (int r = z.bottom; z.top <= r; r--) {
                    for (int c = z.right; z.left <= c; c--) {
                        Cell cell = s.cells[r, c];
                        if (Gravity.IsMoveableBlock(cell) && CellAttr.WarpIn == cell.attr) {
                            Cell wrapOutCell = cell.wrapCell;
                            if (null != cell.block && null != wrapOutCell && null == wrapOutCell.block) {
                                Toss toss = new Toss(no, cell, null, cell.block, TossType.WrapIn);
                                toss.toRow = cell.row + 1;
                                toss.toCol = cell.col;
                                cell.block = null;
                                result.Add(toss);
                                wrapIns.Add(cell, toss);
                            }
                        }
                    }
                }

                // 이동해야 하는 무브먼트를 얻는다.
                // 하단우측부터 중력효과를 적용하여 이동 시킨다.
                // NOTO: 맨 밑바닥은 고정으로 확정 -> -1함
                for (int r = z.bottom-1; z.top <= r; r--) {

                    // 1.바로아래 이동
                    for (int c = z.right; z.left <= c; c--) {
                        Cell from = s.cells[r, c];
                        // 셀이 살아 있고 셀 내의 블럭이 이동가능하고 플로팅의 경우에만 이동 가능한지 체크
                        if (Gravity.IsMoveableBlock(from)) {
                            Toss toss;
                            if (Gravity.UpdateDownCell(no, s, z, from, ref fromCells, out toss))
                                result.Add(toss);
                        }
                    }

                    // 2.우측아래 이동
                    for (int c = z.right-1; z.left <= c; c--) {
                        Cell from = s.cells[r, c];
                        // 셀이 살아 있고 셀 내의 블럭이 이동가능하고 플로팅의 경우에만 이동 가능한지 체크
                        if (Gravity.IsMoveableBlock(from)) {
                            Toss toss;
                            if (Gravity.UpdateRightDownCell(no, s, z, from, ref fromCells, out toss))
                                result.Add(toss);
                        }
                    }

                    // 3.좌측아래 이동
                    for (int c = z.right; z.left+1 <= c; c--) {
                        Cell from = s.cells[r, c];
                        // 셀이 살아 있고 셀 내의 블럭이 이동가능하고 플로팅의 경우에만 이동 가능한지 체크
                        if (Gravity.IsMoveableBlock(from)) {
                            Toss toss;
                            if (Gravity.UpdateLeftDownCell(no, s, z, from, ref fromCells, out toss))
                                result.Add(toss);
                        }
                    }
                }
            }

            // 제네시스셀이 비었다면 블록을 하나 넣어준다.
            foreach (Genesis g in s.genesises) {
                Cell c = s.cells[g.row, g.col];
                if (null == c.block) {
                    Block block = s.CreateBlockFromGenesis(g);
                    if (null != block) {
                        Toss ts = new Toss(no, null, c, block, TossType.Genesis);
                        c.block = ts.block;
                        result.Add(ts);
                    }
                }
            }
            fromCells = null;
            tosses = 0 < result.Count ? result : null;
            return null != tosses;
        }


        private static bool UpdateWrapIn(int no, Stage s, Zone z, Cell from, Cell to, ref HashSet<Cell> fromCells, out Toss toss)
        {
            if (CellType.Alive == to.type && null == to.block) {
                Block block = from.block;
                s.RemoveBlock(from);
                toss = new Toss(no, from, to, block, TossType.WrapIn);
                fromCells.Add(from);
                return true;
            }
            toss = null;
            return false;

        }

        // 셀 하나를 이동가능한지 업데이트 한다.
        // 셀이 이동되었다면 true를 리턴한다.
        private static bool UpdateDownCell(int no, Stage s, Zone z, Cell from, ref HashSet<Cell> fromCells, out Toss toss)
        {
            Cell to;

            // 1. 하단 블럭 위치를 검사하고
            to = s.cells[from.row + 1, from.col];
            if (CellType.Alive == to.type &&
                null == to.block &&
                // 하단벽이 없어야 한다.
                null == from.belowBlock)
            {
                s.ChangeBlocks(from, to);
                toss = new Toss(no, from, to, to.block, TossType.Normal);
                fromCells.Add(from);
                return true;
            }

            // 1.1 좌우 균일한 분배를 위해서 우측보다 좌측으로 먼재 분배하는 예외경우 임.
            if (z.left < from.col && from.col < z.right) {
                Cell rc = s.cells[from.row + 1, from.col + 1];
                Cell cc = s.cells[from.row + 1, from.col];
                Cell lc = s.cells[from.row + 1, from.col - 1];
                if (CellType.Alive == rc.type && null == rc.block && CellType.Alive == lc.type && null == lc.block && fromCells.Contains(rc)) {
                    s.ChangeBlocks(from, lc);
                    toss = new Toss(no, from, lc, lc.block, TossType.Normal);
                    fromCells.Add(from);
                    return true;
                }
            }

            toss = null;
            return false;
        }

        private static bool UpdateRightDownCell(int no, Stage s, Zone z, Cell from, ref HashSet<Cell> fromCells, out Toss toss)
        {
            // 2. 하단우측 블럭 위치를 검사하고
            if (from.col < z.right && from.row < z.bottom) {
                Cell to = s.cells[from.row + 1, from.col + 1];
                if (CellType.Alive == to.type && null == to.block) {
                    s.ChangeBlocks(from, to);
                    toss = new Toss(no, from, to, to.block, TossType.Normal);
                    fromCells.Add(from);
                    return true;
                }
            }
            toss = null;
            return false;
        }

        private static bool UpdateLeftDownCell(int no, Stage s, Zone z, Cell from, ref HashSet<Cell> fromCells, out Toss toss)
        {
            // 3. 하단좌측 블럭 위치를 검사하고
            if (z.left < from.col && from.row < z.bottom) {
                Cell to = s.cells[from.row + 1, from.col - 1];
                if (CellType.Alive == to.type && null == to.block) {
                    s.ChangeBlocks(from, to);
                    toss = new Toss(no, from, to, to.block, TossType.Normal);
                    fromCells.Add(from);
                    return true;
                }
            }
            toss = null;
            return false;
        }

        private static bool IsMoveableBlock(Cell c)
        {
            return 
                CellType.Alive == c.type &&
                null != c.block &&
                BlockAttr.Movable == c.block.attr &&
                c.topBlock == null;
        }
    }
}
