using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IngameFxResource : MonoBehaviour
{
    private static IngameFxResource _instance;
    public static IngameFxResource Instance => IngameFxResource._instance;

    [SerializeField] private GameObject blockCombinePrefab;
    
    [SerializeField] private GameObject createBombPrefab;
    [SerializeField] private GameObject createRocketPrefab;
    [SerializeField] private GameObject createMirrorBallPrefab;
    [SerializeField] private GameObject createAirplanePrefab;
    [SerializeField] private GameObject createStarRayPrefab;

    [SerializeField] private GameObject rocketMovePrefab;
    [SerializeField] private GameObject mirrorBallRays;

    [SerializeField] private GameObject fxBlockExplosionRed;
    [SerializeField] private GameObject fxBlockExplosionYellow;
    [SerializeField] private GameObject fxBlockExplosionGreen;
    [SerializeField] private GameObject fxBlockExplosionBlue;
    [SerializeField] private GameObject fxBlockExplosionPurple;
    [SerializeField] private GameObject fxBlockExplosionPink;
    [SerializeField] private GameObject fxBlockExplosionBrown;
    
    [SerializeField] private GameObject fxBombSingleActPrefab;
    [SerializeField] private GameObject fxBombMultiActPrefab;
    
    [SerializeField] private GameObject fxBlockPang01Prefab;
    [SerializeField] private GameObject fxStarRayActPrefab;

    [SerializeField] private GameObject fxTouchRed;
    [SerializeField] private GameObject fxTouchYellow;
    [SerializeField] private GameObject fxTouchGreen;
    [SerializeField] private GameObject fxTouchBlue;
    [SerializeField] private GameObject fxTouchPurple;
    [SerializeField] private GameObject fxTouchPink;
    [SerializeField] private GameObject fxTouchBrown;

    [SerializeField] private GameObject fxBlockPang_LuckyBall;
    [SerializeField] private GameObject fxBlockPang_WoodBox;
    [SerializeField] private GameObject fxBlockPang_GemStone;
    [SerializeField] private GameObject fxBlockPang_Stand;
    [SerializeField] private GameObject fxBlockPang_Grass;
    [SerializeField] private GameObject fxBlockPang_Barricade;

    [SerializeField] private GameObject missionTailEffectPrefab;
    
    private Dictionary<string, GameObject> clearTypeDict;
    private Dictionary<string, GameObject> blockTypeDict;
    void Awake()
    {
        IngameFxResource._instance = this;
        this.InitDict();
    }

    public enum PrefabType
    {
        BlockPang_Stand,
        MissionTail
    }

    private const string baseFxPath = "GUI/Fx/Prefabs/Ingame/";
    private void InitDict()
    {
        {
            this.clearTypeDict = new Dictionary<string, GameObject>();
        }
        
        {
            this.blockTypeDict = new Dictionary<string, GameObject>();
            
            this.blockTypeDict.Add(
                "Fx_Airplane_Move_rev", 
                Resources.Load<GameObject>(baseFxPath + "Fx_Airplane_Move_rev")
            );
            
            this.blockTypeDict.Add(
                "Fx_Airplane_Pang_Alarm", 
                Resources.Load<GameObject>(baseFxPath + "Fx_Airplane_Pang_Alarm")
            );
            
            this.blockTypeDict.Add(
                "Fx_MirrorBall_Ray", 
                Resources.Load<GameObject>(baseFxPath + "Fx_MirrorBall_Ray")
            );
            
            this.blockTypeDict.Add(
                "Fx_MirrorBall_Idle", 
                Resources.Load<GameObject>(baseFxPath + "Fx_MirrorBall_Idle")
            );
            
            this.blockTypeDict.Add(
                "Fx_Block_Pang_Barricade", 
                Resources.Load<GameObject>(baseFxPath + "Fx_Block_Pang_Barricade")
            );
            
            this.blockTypeDict.Add(
                "Fx_Block_Pang_Grass", 
                Resources.Load<GameObject>(baseFxPath + "Fx_Block_Pang_Grass")
            );
            
            this.blockTypeDict.Add(
                "Create_Bomb", 
                Resources.Load<GameObject>(baseFxPath + "Create_Bomb")
            );
            
            this.blockTypeDict.Add(
                "Create_MirrorBall", 
                Resources.Load<GameObject>(baseFxPath + "Create_MirrorBall")
            );
            
            this.blockTypeDict.Add(
                "Create_Missile", 
                Resources.Load<GameObject>(baseFxPath + "Create_Missile")
            );
            
            this.blockTypeDict.Add(
                "Create_StarRay", 
                Resources.Load<GameObject>(baseFxPath + "Create_StarRay")
            );
            
            this.blockTypeDict.Add(
                "Airplane_Block", 
                Resources.Load<GameObject>(baseFxPath + "Airplane_Block")
            );
            
            this.blockTypeDict.Add(
                "Block_Combine", 
                Resources.Load<GameObject>(baseFxPath + "Block_Combine")
            );
            
            this.blockTypeDict.Add(
                "Fx_Block_Pang_LuckyBall", 
                Resources.Load<GameObject>(baseFxPath + "Fx_Block_Pang_LuckyBall")
            );
            
            this.blockTypeDict.Add(
                "NormalExplosion", 
                Resources.Load<GameObject>(baseFxPath + "Fx_Block_Pang_01")
            );
            
            this.blockTypeDict.Add(
                "RedNormalExplosion", 
                Resources.Load<GameObject>(baseFxPath + "Fx_Block_Explosion_red")
            );
            
            this.blockTypeDict.Add(
                "BlueNormalExplosion", 
                Resources.Load<GameObject>(baseFxPath + "Fx_Block_Explosion_blue")
            );
            
            this.blockTypeDict.Add(
                "BrownNormalExplosion", 
                Resources.Load<GameObject>(baseFxPath + "Fx_Block_Explosion_brown")
            );
            
            this.blockTypeDict.Add(
                "GreenNormalExplosion", 
                Resources.Load<GameObject>(baseFxPath + "Fx_Block_Explosion_green")
            );
            
            this.blockTypeDict.Add(
                "PinkNormalExplosion", 
                Resources.Load<GameObject>(baseFxPath + "Fx_Block_Explosion_pink")
            );
            
            this.blockTypeDict.Add(
                "PurpleNormalExplosion", 
                Resources.Load<GameObject>(baseFxPath + "Fx_Block_Explosion_purple")
            );
            
            this.blockTypeDict.Add(
                "YellowNormalExplosion", 
                Resources.Load<GameObject>(baseFxPath + "Fx_Block_Explosion_yellow")
            );
            
            this.blockTypeDict.Add(
                "SmallBombExplosion", 
                Resources.Load<GameObject>(baseFxPath + "Fx_Bomb_Single_Act")
            );
            
            this.blockTypeDict.Add(
                "Missile_Move", 
                Resources.Load<GameObject>(baseFxPath + "Missile_Move")
            );
            
            this.blockTypeDict.Add(
                "WoodBoxExplosion", 
                Resources.Load<GameObject>(baseFxPath + "Fx_Block_Pang_WoodBox")
            );
            
            this.blockTypeDict.Add(
                "TouchNormalRedBlock", 
                Resources.Load<GameObject>(baseFxPath + "Fx_Touch_Red")
            );
            
            this.blockTypeDict.Add(
                "TouchNormalYellowBlock", 
                Resources.Load<GameObject>(baseFxPath + "Fx_Touch_Yellow")
            );
            
            this.blockTypeDict.Add(
                "TouchNormalBlueBlock", 
                Resources.Load<GameObject>(baseFxPath + "Fx_Touch_Blue")
            );
            
            this.blockTypeDict.Add(
                "TouchNormalGreenBlock", 
                Resources.Load<GameObject>(baseFxPath + "Fx_Touch_Green")
            );
            
            this.blockTypeDict.Add(
                "TouchNormalPurpleBlock", 
                Resources.Load<GameObject>(baseFxPath + "Fx_Touch_Purple")
            );
            
            this.blockTypeDict.Add(
                "TouchNormalPinkBlock", 
                Resources.Load<GameObject>(baseFxPath + "Fx_Touch_Pink")
            );
            
            this.blockTypeDict.Add(
                "TouchNormalBrownBlock", 
                Resources.Load<GameObject>(baseFxPath + "Fx_Touch_Brown")
            );
            
            this.blockTypeDict.Add(
                "StarRayExplosion", 
                Resources.Load<GameObject>(baseFxPath + "Fx_StarRay_Act")
            );
            
            this.blockTypeDict.Add(
                "GemStoneExplosion", 
                Resources.Load<GameObject>(baseFxPath + "Fx_Block_Pang_GemStone")
            );
            
            this.blockTypeDict.Add(
                "StandExplosion", 
                Resources.Load<GameObject>(baseFxPath + "Fx_Block_Pang_Stand")
            );
            
            this.blockTypeDict.Add(
                "MissionTailEffect", 
                Resources.Load<GameObject>(baseFxPath + "MissionEffect")
            );
        }
    }

    private GameObject GetPrefab(string dictKey, string code)
    {
        switch (dictKey)
        {
            case "BlockType":
                if (this.blockTypeDict == null) return null;
                if (!this.blockTypeDict.ContainsKey(code)) return null;
                return this.blockTypeDict[code];
                break;
            case "ClearType":
                if (this.clearTypeDict == null) return null;
                if (!this.clearTypeDict.ContainsKey(code)) return null;
                return this.clearTypeDict[code];
        }
        return null;
    }

    public void ClearDict()
    {
        this.blockTypeDict.Clear();
        this.clearTypeDict.Clear();
    }

    private void OnDestroy()
    {
        this.ClearDict();
    }

    public GameObject GetMissionPrefab(string prefabName)
    {
        return GetPrefab("ClearType", prefabName);
    }

    public GameObject GetBlockEffect(string prefabName)
    {
        return GetPrefab("BlockType", prefabName);
    }
}
