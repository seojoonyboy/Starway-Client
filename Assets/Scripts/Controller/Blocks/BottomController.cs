using System;
using System.Collections;
using UnityEngine;

using Artistar.Puzzle.Core;


// public enum BottomControllerType 
// {
//     Bubblewrap,
//     Weeds,
//     Paints,
// }

public class BottomController : BaseController
{
    private Block block = null;
    private GameObject blockObject = null;

    // 외부의 공격에 포인트변화를 알기 위한 값들
    private int prevNormalPoint = 0;
    private int prevNormalSidePoint = 0;
    private int prevSpecialPoint = 0;

    public static BottomController Create(Block block, int row, int col)
    {
        GameObject prefab = Resources.Load<GameObject>("Prefabs/bottomPrefab");
        GameObject prefabObject = Instantiate(prefab, BaseController.stageObject.transform);
        prefabObject.name = "BB" + block.ToString();

        BottomController self = prefabObject.GetComponent<BottomController>();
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

    public IEnumerator removeGrassWithEffect(float duration)
    {
        // var grassPrefab = IngameFxResource.Instance.GetPrefab(IngameFxResource.PrefabType.BlockPang_Grass);
        var grassPrefab = IngameFxResource.Instance.GetBlockEffect("Fx_Block_Pang_Grass");
        Instantiate(grassPrefab, this.blockObject.transform);
        yield return new WaitForSeconds(0.3f);
        Destroy(this.gameObject);
    }

    public void showGemstoneChangeEffect()
    {
        // GameObject prefab = IngameFxResource.Instance.GetPrefab(IngameFxResource.PrefabType.BlockPang_GemStone);
        GameObject prefab = IngameFxResource.Instance.GetBlockEffect("Fx_Block_Pang_GemStone");
        GameObject obj = Instantiate(prefab, this.transform);
        obj.transform.position = this.transform.position;
    }

    private string GetSpriteName()
    {
        switch (this.block.type) {
            case BlockType.Grass:
            case BlockType.Snow: {
                int point = Math.Max(this.block.normalPoint, this.block.specialPoint);
                return ((int)block.type).ToString() + "-" + Math.Max(1, point).ToString();
            }
            default: 
                return ((int)block.type).ToString();
        }
    }

}