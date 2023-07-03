using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Artistar.Puzzle.Core;


public class BackController : BaseController
{
    public GameObject backPrefab;

    public void LoadStage()
    {
        for (int r = -1; r < stage.rowCount + 1; r++)
            for (int c = -1; c < stage.colCount + 1; c++) {
                string filename = IsAlivedCell(this.stage, r, c)
                    ? "111-111-111"
                    : GetBackFilename(this.stage, r, c);
                if (null != filename) {
                    GameObject prefabObject = Instantiate(this.backPrefab, this.transform);
                    prefabObject.name = "T" + r + "x" + c;
                    prefabObject.GetComponent<SpriteRenderer>().sprite = Resources.Load("Tiles/Backgrounds/110/" + filename, typeof(Sprite)) as Sprite;
                    prefabObject.transform.localPosition = GetPositionByMatrix(r, c);
                }
            }
    }

    public static bool IsAlivedCell(Stage stage, int r, int c)
    {
        return 
            0 <= r && r < (int)stage.rowCount &&
            0 <= c && c < (int)stage.colCount &&
            CellType.Alive == stage.cells[r, c].type;
    }

    public static string GetBackFilename(Stage stage, int r, int c)
    {
        bool LT = IsAlivedCell(stage, r-1, c-1);
        bool  T = IsAlivedCell(stage, r-1, c  );
        bool RT = IsAlivedCell(stage, r-1, c+1);
        bool  L = IsAlivedCell(stage, r  , c-1);
        bool  R = IsAlivedCell(stage, r  , c+1);
        bool LB = IsAlivedCell(stage, r+1, c-1);
        bool  B = IsAlivedCell(stage, r+1, c  );
        bool RB = IsAlivedCell(stage, r+1, c+1);

        if      ( LT&&!T&&!RT && !L&&!R && !LB&&!B&&!RB) return "100-000-000";
        else if (!LT&&!T&& RT && !L&&!R && !LB&&!B&&!RB) return "001-000-000";
        else if (!LT&&!T&&!RT && !L&&!R && !LB&&!B&& RB) return "000-000-001";
        else if (!LT&&!T&&!RT && !L&&!R &&  LB&&!B&&!RB) return "000-000-100";
        else if ( LT&&!T&& RT && !L&&!R && !LB&&!B&&!RB) return "101-000-000";
        else if (!LT&&!T&& RT && !L&&!R && !LB&&!B&& RB) return "001-000-001";
        else if (!LT&&!T&&!RT && !L&&!R &&  LB&&!B&& RB) return "000-000-101";
        else if ( LT&&!T&&!RT && !L&&!R &&  LB&&!B&&!RB) return "100-000-100";
        else if ( LT&&!T&& RT && !L&&!R && !LB&&!B&& RB) return "101-000-001";
        else if (!LT&&!T&& RT && !L&&!R &&  LB&&!B&& RB) return "001-000-101";
        else if ( LT&&!T&&!RT && !L&&!R &&  LB&&!B&& RB) return "100-000-101";
        else if ( LT&&!T&& RT && !L&&!R &&  LB&&!B&&!RB) return "101-000-100";
        else if ( LT&&!T&& RT && !L&&!R &&  LB&&!B&& RB) return "101-000-101";

        else if (!LT&&!T&& RT && !L&&!R &&  LB&&!B&&!RB) return "001-000-100";
        else if ( LT&&!T&&!RT && !L&&!R && !LB&&!B&& RB) return "100-000-001";


        else if (      T      && !L&&!R &&  LB&&!B&&!RB) return "111-000-100";
        else if (      T      && !L&&!R && !LB&&!B&& RB) return "111-000-001";
        else if (      T      && !L&&!R &&  LB&&!B&& RB) return "111-000-101";
        else if ( LT&&!T      && !L&& R && !LB&&!B     ) return "101-001-001";
        else if (!LT&&!T      && !L&& R &&  LB&&!B     ) return "001-001-101";
        else if ( LT&&!T      && !L&& R &&  LB&&!B     ) return "101-001-101";
        else if ( LT&&!T&&!RT && !L&&!R &&       B     ) return "100-000-111";
        else if (!LT&&!T&& RT && !L&&!R &&       B     ) return "001-000-111";
        else if ( LT&&!T&& RT && !L&&!R &&       B     ) return "101-000-111";
        else if (     !T&& RT &&  L&&!R &&      !B&&!RB) return "101-100-100";
        else if (     !T&&!RT &&  L&&!R &&      !B&& RB) return "100-100-101";
        else if (     !T&& RT &&  L&&!R &&      !B&& RB) return "101-100-101";

        else if (      T      && !L&& R &&  LB&&!B     ) return "111-001-101";
        else if ( LT&&!T      && !L&& R &&       B     ) return "101-001-111";
        else if (     !T&& RT &&  L&&!R &&       B     ) return "101-100-111";
        else if (      T      &&  L&&!R &&      !B&& RB) return "111-100-101";

        else if (      T      && !L&&!R &&      !B     ) return "111-000-000";
        else if (     !T      && !L&& R &&      !B     ) return "001-001-001";
        else if (     !T      && !L&&!R &&       B     ) return "000-000-111";
        else if (     !T      &&  L&&!R &&      !B     ) return "100-100-100";

        else if (      T      && !L&& R &&      !B     ) return "111-001-001";
        else if (     !T      && !L&& R &&       B     ) return "001-001-111";
        else if (     !T      &&  L&&!R &&       B     ) return "100-100-111";
        else if (      T      &&  L&&!R &&      !B     ) return "111-100-100";
        else if (      T      && !L&&!R &&       B     ) return "111-000-111";
        else if (     !T      &&  L&& R &&      !B     ) return "101-101-101";

        else if (      T      &&  L&& R &&      !B     ) return "111-101-101";
        else if (      T      && !L&& R &&       B     ) return "111-001-111";
        else if (     !T      &&  L&& R &&       B     ) return "101-101-111";
        else if (      T      &&  L&&!R &&       B     ) return "111-100-111";

        else if (      T      &&  L&& R &&       B     ) return "111-101-111";

        return null;
    }
}
