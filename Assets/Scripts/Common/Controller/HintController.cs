using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Artistar.Puzzle.Core;

public class HintController : BaseController
{
    public GameObject hintPrefab;

    private IEnumerator coroutine = null;
    private List<GameObject> tiles = new List<GameObject>();

    public void Select(Cell cell)
    {
        this.Unselect();
        this.AddTiles(cell);
        StartCoroutine(this.coroutine = this.AnimateSprites(BaseController.stageController.dirtyCount));
    }

    public void Select(Cell from, Cell to, MatchType type, List<Cell> cells)
    {
        this.Unselect();
        this.AddTiles(from, to, type, cells);
        StartCoroutine(this.coroutine = this.AnimateSprites(BaseController.stageController.dirtyCount));
    }

    public void Unselect()
    {
        if (null != this.coroutine) {
            StopCoroutine(this.coroutine);
            this.coroutine = null;
        }
        foreach (GameObject obj in this.tiles)
            Destroy(obj);
        this.tiles.Clear();
    }

    private IEnumerator AnimateSprites(uint dityNumber)
    {
        try {
            const float duration = 0.65f;
            float tick = 0;
            for (;;) {
                if (0 == this.tiles.Count)
                    yield break;
                if (duration < tick) {
                    foreach (GameObject obj in this.tiles) {
                        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
                        sr.enabled = !sr.enabled;
                    }
                    tick = 0f;
                }
                tick += Time.deltaTime;
                yield return null;
                if (BaseController.stageController.dirtyCount != dityNumber || this.stage.IsCleared)
                    yield break;
            }
        } finally {
            this.Unselect();
            this.coroutine = null;
        }
    }

    private void AddTiles(Cell cell) 
    {
        this.tiles.Add(this.AddSprite(cell.row-1, cell.col-1, "000-000-001"));
        this.tiles.Add(this.AddSprite(cell.row-1, cell.col  , "000-000-111"));
        this.tiles.Add(this.AddSprite(cell.row-1, cell.col+1, "000-000-100"));

        this.tiles.Add(this.AddSprite(cell.row  , cell.col-1, "001-001-001"));
        this.tiles.Add(this.AddSprite(cell.row  , cell.col+1, "100-100-100"));

        this.tiles.Add(this.AddSprite(cell.row+1, cell.col-1, "001-000-000"));
        this.tiles.Add(this.AddSprite(cell.row+1, cell.col  , "111-000-000"));
        this.tiles.Add(this.AddSprite(cell.row+1, cell.col+1, "100-000-000"));
    }

    private void AddTiles(Cell from, Cell to, MatchType type, List<Cell> cells)
    {
        // 영역과 매핑변수를 얻은 후
        Dictionary<string, Cell> map = new Dictionary<string, Cell>();
        int left = 9999 , top = 9999, right = -1, bottom = -1;
        foreach (Cell cell in cells) {
            left = System.Math.Min(left, cell.col);
            top = System.Math.Min(top, cell.row);
            right = System.Math.Max(right, cell.col);
            bottom = System.Math.Max(bottom, cell.row);
            map.Add(cell.row.ToString() + "x" + cell.col.ToString(), cell);
        }
        for (int r = top - 1; r <= bottom + 1; r++)
            for (int c = left - 1; c <= right + 1; c++) {
                string filename = GetOutlineFilename(r, c);
                if (null != filename)
                    this.tiles.Add(this.AddSprite(r, c, filename));
            }            
        string GetOutlineFilename(int r, int c) {
            if (map.ContainsKey(r.ToString() + "x" + c.ToString()))
                return null;
            else {
                bool LT = IsSelectedCell(r-1, c-1);
                bool  T = IsSelectedCell(r-1, c  );
                bool RT = IsSelectedCell(r-1, c+1);
                bool  L = IsSelectedCell(r  , c-1);
                bool  R = IsSelectedCell(r  , c+1);
                bool LB = IsSelectedCell(r+1, c-1);
                bool  B = IsSelectedCell(r+1, c  );
                bool RB = IsSelectedCell(r+1, c+1);
                if      ( LT&&!T&&!RT && !L&&!R && !LB&&!B&&!RB) return "100-000-000";
                else if (!LT&&!T&& RT && !L&&!R && !LB&&!B&&!RB) return "001-000-000";
                else if (!LT&&!T&&!RT && !L&&!R && !LB&&!B&& RB) return "000-000-001";
                else if (!LT&&!T&&!RT && !L&&!R &&  LB&&!B&&!RB) return "000-000-100";
                else if (      T      && !L&&!R &&      !B     ) return "111-000-000";
                else if (     !T      && !L&& R &&      !B     ) return "001-001-001";
                else if (     !T      && !L&&!R &&       B     ) return "000-000-111";
                else if (     !T      &&  L&&!R &&      !B     ) return "100-100-100";
                else if (      T      && !L&& R &&      !B     ) return "111-001-001";
                else if (     !T      && !L&& R &&       B     ) return "001-001-111";
                else if (     !T      &&  L&&!R &&       B     ) return "100-100-111";
                else if (      T      &&  L&&!R &&      !B     ) return "111-100-100";
                return null;
            }
        }
        bool IsSelectedCell(int r2, int c2) {
            return 
                top <= r2 && r2 <= bottom &&
                left <= c2 && c2 <= right &&
                map.ContainsKey(r2.ToString() + "x" + c2.ToString());
        }
    }

    private GameObject AddSprite(int r, int c, string filename)
    {
        GameObject prefabObject = Instantiate(this.hintPrefab, this.transform);
        prefabObject.name = "SE" + r + "x" + c;
        prefabObject.GetComponent<SpriteRenderer>().sprite = Resources.Load("Tiles/Hints/110/" + filename, typeof(Sprite)) as Sprite;
        prefabObject.transform.localPosition = GetPositionByMatrix(r, c);
        return prefabObject;
    }
}
