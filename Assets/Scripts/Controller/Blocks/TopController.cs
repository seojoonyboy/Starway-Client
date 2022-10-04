using System;
using System.Collections;
using UnityEngine;

using Artistar.Puzzle.Core;

public class TopController : BaseController
{
    private Block block = null;
    private GameObject blockObject = null;

    // 외부의 공격에 포인트변화를 알기 위한 값들
    private int prevNormalPoint = 0;
    private int prevNormalSidePoint = 0;
    private int prevSpecialPoint = 0;

    public static TopController Create(Block block, int row, int col)
    {
        GameObject prefab = Resources.Load<GameObject>("Prefabs/topPrefab");
        GameObject prefabObject = Instantiate(prefab, BaseController.stageObject.transform);
        prefabObject.name = "TB" + block.ToString();

        TopController self = prefabObject.GetComponent<TopController>();
        self.blockObject = prefabObject.transform.Find("Block").gameObject;
        self.block = block;
        self.blockObject.GetComponent<SpriteRenderer>().sprite = Resources.Load("Blocks/110/" + self.GetSpriteName(), typeof(Sprite)) as Sprite;
        self.transform.localPosition = GetPositionByMatrix(row, col);

        self.prevNormalPoint = block.normalPoint;
        self.prevNormalSidePoint = block.normalSidePoint;
        self.prevSpecialPoint = block.specialPoint;

        return self;
    }

    private void Update()
    {
        int prevPoint = Math.Max(this.prevNormalPoint, this.prevSpecialPoint);
        int point = Math.Max(this.block.normalPoint, this.block.specialPoint);
        if (prevPoint != point) {
            SpriteRenderer sr = this.blockObject.GetComponent<SpriteRenderer>();
            sr.sprite = Resources.Load("Blocks/110/" + this.GetSpriteName(), typeof(Sprite)) as Sprite;
            this.prevNormalPoint = block.normalPoint;
            this.prevNormalSidePoint = block.normalSidePoint;
            this.prevSpecialPoint = block.specialPoint;
        }
    }

    public IEnumerator Remove(float duration)
    {
        Destroy(this.gameObject);
        yield return null;
    }

    private string GetSpriteName()
    {
        switch (this.block.type) {
            case BlockType.Barricade: {
                int point = Math.Max(this.block.normalPoint, this.block.specialPoint);
                return ((int)block.type).ToString() + "-" + Math.Max(1, point).ToString();
            }
            default: 
                return ((int)block.type).ToString();
        }
    }

    public void showBarricadeChangeEffect()
    {
        // GameObject prefab = IngameFxResource.Instance.GetPrefab(IngameFxResource.PrefabType.BlockPang_Barricade);
        GameObject prefab = IngameFxResource.Instance.GetBlockEffect("Fx_Block_Pang_Barricade");
        GameObject obj = Instantiate(prefab, this.transform);
        obj.transform.position = this.transform.position;
    }

}
