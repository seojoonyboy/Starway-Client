using UnityEngine;

using Artistar.Puzzle.Core;

public class BaseController : MonoBehaviour
{
    static protected GameObject stageObject { get { return GameObject.Find("Stage"); }}
    static protected StageController stageController { get { return GameObject.Find("Stage").GetComponent<StageController>(); }}
    protected Stage stage { get { return Stage.singleton; }}

    static private float _offsetX = 0f;
    static private float _offsetY = 0f;

    protected void InitOffset() {
        Rect rect = GameObject.Find("Stage").GetComponent<RectTransform>().rect;
        BaseController._offsetX = - ((this.stage.colCount*92f + (this.stage.colCount-1)*18f) / 2f - 46f);
        BaseController._offsetY = (this.stage.rowCount*92f + (this.stage.rowCount-1)*18f) / 2f - 46f + 55f;
    }

    // 행렬좌표 -> 유니티좌표로 변환
    static protected Vector3 GetPositionByMatrix(int row, int col, float ox = 0f, float oy = 0f)
    {
        return new Vector3(_offsetX + 110f*col + ox, _offsetY - (110f*row + oy), 0f);
    }

    static protected void GetMatrixByPosition(Vector2 position, out int row, out int col)
    {
        row = (int)Mathf.Round((-position.y + _offsetY) / 110f);
        col = (int)Mathf.Round((position.x - _offsetX) / 110f);
    }

    // 입력좌표로 행렬좌표를 얻는다.
    protected bool GetMaxtrixByInput(out int row, out int col)
    {
        Vector2 pos;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            BaseController.stageObject.GetComponent<RectTransform>(),
            new Vector2(Input.mousePosition.x, Input.mousePosition.y),
            Camera.main,
            out pos))
        {
            GetMatrixByPosition(pos, out row, out col);
            return true;
        } else {
            row = 0;
            col = 0;
            return false;
        }
    }

    protected bool IsDestroyed()
    {
        return this == null || null == this.gameObject;
    }


}
