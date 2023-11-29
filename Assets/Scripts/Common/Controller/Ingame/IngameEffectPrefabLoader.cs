using System;
using System.Text;
using Artistar.Puzzle.Core;
using UnityEngine;

public partial class IngameEffectPrefabLoader : MonoBehaviour
{
    private static IngameEffectPrefabLoader _instance;
    public static IngameEffectPrefabLoader Instance => IngameEffectPrefabLoader._instance;

    private void Awake()
    {
        IngameEffectPrefabLoader._instance = this;
    }

    private void OnDestroy()
    {
        IngameEffectPrefabLoader._instance = null;
    }
    
    //블록 생성 이펙트
    public GameObject GetBlockCreatePrefab(BlockType blockType)
    {
        GameObject targetPrefab = null;
        int category = (int)blockType / 100;
        switch (category)
        {
            //특수 블록
            case 3:
                targetPrefab = GetSpecialBlockCreate(blockType);
                break;
        }
        return targetPrefab;
        
        GameObject GetSpecialBlockCreate(BlockType blockType)
        {
            string targetPath = string.Empty;
            
            // StringBuilder 쓰는게 좋아보인다..
            
            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO:    
                    switch (blockType)
                    {
                        case BlockType.PaperPlane:
                            targetPath = IngameEffectPrefabLoader.SPECIAL_BLOCK_EFFECT_ROOT_PATH + "301/" + "Block_Airplane_StarWay";
                            break;
                        case BlockType.Rocket:
                            targetPath = IngameEffectPrefabLoader.SPECIAL_BLOCK_EFFECT_ROOT_PATH + "302/" + "Block_Missile_StarWay";
                            break;
                        case BlockType.Bomb:
                            targetPath = IngameEffectPrefabLoader.SPECIAL_BLOCK_EFFECT_ROOT_PATH + "303/" + "Block_Bomb_StarWay";
                            break;
                        case BlockType.Mirrorball:
                            targetPath = IngameEffectPrefabLoader.SPECIAL_BLOCK_EFFECT_ROOT_PATH + "304/" + "Block_MirrorBall_StarWay";
                            break;
                        case BlockType.ShootingStar:
                            targetPath = IngameEffectPrefabLoader.SPECIAL_BLOCK_EFFECT_ROOT_PATH + "305/" + "Block_StarRay_StarWay";
                            break;
                    }
                    break;
                default :
                    targetPath = SetSpecialBlockPathAteez(blockType);
                    break;
            }

            SBDebug.Log("GetSpecialBlockCreate : " + targetPath);
            
            if (string.IsNullOrEmpty(targetPath)) { return null; }
            return Resources.Load<GameObject>(targetPath);
        }

        void GetPath()
        {
            
        }
    }

    public string SetSpecialBlockPathAteez(BlockType blockType)
    {
        string targetPath = string.Empty;
        
        switch (blockType)
        {
            case BlockType.PaperPlane:
                targetPath = IngameEffectPrefabLoader.SPECIAL_BLOCK_EFFECT_ROOT_PATH + "301/" + "Airplane_Block";
                break;
            case BlockType.Rocket:
                targetPath = IngameEffectPrefabLoader.SPECIAL_BLOCK_EFFECT_ROOT_PATH + "302/" + "Create_Missile";
                break;
            case BlockType.Bomb:
                targetPath = IngameEffectPrefabLoader.SPECIAL_BLOCK_EFFECT_ROOT_PATH + "303/" + "Create_Bomb";
                break;
            case BlockType.Mirrorball:
                targetPath = IngameEffectPrefabLoader.SPECIAL_BLOCK_EFFECT_ROOT_PATH + "304/" + "Create_MirrorBall";
                break;
            case BlockType.ShootingStar:
                targetPath = IngameEffectPrefabLoader.SPECIAL_BLOCK_EFFECT_ROOT_PATH + "305/" + "Create_StarRay";
                break;
        }

        return targetPath;
    }

    public GameObject GetSkillBlockExplosionPrefab()
    {
        string path = "GUI/Fx/Prefabs/Block/Fx_Block_Pang_SkillBlock_StarWay";
        
        GameObject prefab = Resources.Load<GameObject>(path);
        return prefab;
    }
    
    public GameObject GetBlockExplosionPrefab(BlockType blockType)
    {
        GameObject targetPrefab = null;
        int category = (int)blockType / 100;
        switch (category)
        {
            //일반 블록
            case 1:
                string normalBlock = IngameEffectPrefabLoader.NORMAL_BLOCK_EFFECT_ROOT_PATH + (int)blockType +
                                     "/Explode/Fx_Block_Pang_" + (int)blockType;
                targetPrefab = Resources.Load<GameObject>(normalBlock);
                break;

            //특수 블록
            case 3:
                targetPrefab = GetSpecialBlockExplodePrefab(blockType);
                break;

            //특수 블록 + 특수 블록
            case 5:
                if (blockType == BlockType.BombBomb)
                {
                    string bombBombPath =
                        IngameEffectPrefabLoader.SPECIAL_BLOCK_EFFECT_ROOT_PATH + "508/Fx_Bomb_Multi_Act";
                    targetPrefab = Resources.Load<GameObject>(bombBombPath);
                }

                break;

            //미션 블록
            default:
                string missionBlock = IngameEffectPrefabLoader.MISSION_BLOCK_EFFECT_ROOT_PATH + (int)blockType +
                                      "/Explode/Fx_Block_Pang_" + (int)blockType;

                targetPrefab = Resources.Load<GameObject>(missionBlock);
                
                //예외 처리
                if (targetPrefab == null)
                {
                    int targetCode = 703;
                    if (blockType == BlockType.IceCube) { targetCode = 7041; }
                    else if (blockType == BlockType.Grass) { targetCode = 704; }
                    else if (blockType == BlockType.TopiarySpring) { targetCode = 704; }
                    
                    missionBlock = IngameEffectPrefabLoader.MISSION_BLOCK_EFFECT_ROOT_PATH + 
                                   "Default" +
                                   "/Explode/Fx_Block_Pang_" + 
                                   "Default";
                    
                    targetPrefab = Resources.Load<GameObject>(missionBlock);
                    if(targetPrefab == null) SBDebug.LogError(missionBlock);
                }
                break;
        }

        return targetPrefab;


        GameObject GetSpecialBlockExplodePrefab(BlockType blockType)
        {
            string targetPath = String.Empty;
            switch (blockType)
            {
                case BlockType.PaperPlane:
                    targetPath = IngameEffectPrefabLoader.SPECIAL_BLOCK_EFFECT_ROOT_PATH + "301/Airplane_Block";
                    break;
                
                case BlockType.Bomb:
                    targetPath = IngameEffectPrefabLoader.SPECIAL_BLOCK_EFFECT_ROOT_PATH + "303/Fx_Bomb_Single_Act";
                    break;
                
                case BlockType.Rocket:
                    targetPath = IngameEffectPrefabLoader.SPECIAL_BLOCK_EFFECT_ROOT_PATH + "302/Missile_Move";
                    break;
                
                case BlockType.Mirrorball:
                    targetPath = IngameEffectPrefabLoader.SPECIAL_BLOCK_EFFECT_ROOT_PATH + "304/Fx_MirrorBall_Idle";
                    break;
                
                case BlockType.ShootingStar:
                    targetPath = IngameEffectPrefabLoader.SPECIAL_BLOCK_EFFECT_ROOT_PATH + "305/Fx_StarRay_Act";
                    break;
            }

            return Resources.Load<GameObject>(targetPath);
        }
    }

    public GameObject GetBlockCombinePrefab()
    {
        string blockCombinePath = "GUI/Fx/Prefabs/Block/Block_Combine";
        GameObject blockCombine = Resources.Load<GameObject>(blockCombinePath);
        
        return blockCombine;
    }
    
    public GameObject GetSpecialBlockFromShootingStarPrefab()
    {
        string sBEffectFromShootingStarPath = "GUI/Fx/Prefabs/Block/Fx_Block_Pang_SkillBlock_StarWay";
        GameObject sBEffectFromShootingStar = Resources.Load<GameObject>(sBEffectFromShootingStarPath);
        
        return sBEffectFromShootingStar;
    }

    public GameObject GetBlockTouchPrefab(BlockType blockType)
    {
        string touchPrefabPath = IngameEffectPrefabLoader.NORMAL_BLOCK_EFFECT_ROOT_PATH + (int)blockType + "/Touch/" +
                                 "Fx_Block_Touch_" + (int)blockType;
        GameObject touchPrefab = Resources.Load<GameObject>(touchPrefabPath);
        
        return touchPrefab;
    }

    public GameObject GetMissionTailPrefab()
    {
        string missionTailPrefabPath = IngameEffectPrefabLoader.MISSION_BLOCK_EFFECT_ROOT_PATH + "MissionEffect";
        GameObject missionTailPrefab = Resources.Load<GameObject>(missionTailPrefabPath);

        return missionTailPrefab;
    }

    public GameObject GetMirrorBallIdlePrefab()
    {
        string prefabPath =
            IngameEffectPrefabLoader.SPECIAL_BLOCK_EFFECT_ROOT_PATH + "304/Fx_MirrorBall_Idle";
        GameObject prefab =  Resources.Load<GameObject>(prefabPath);
        return prefab;
    }
    
    public GameObject GetMirrorBallShootingRayPrefab()
    {
        string prefabPath = SPECIAL_BLOCK_EFFECT_ROOT_PATH + "304/Fx_MirrorBall_Ray";
        GameObject prefab =  Resources.Load<GameObject>(prefabPath);
        return prefab;
    }

    public GameObject GetPaperPlaneMovePrefab()
    {
        string prefabPath = SPECIAL_BLOCK_EFFECT_ROOT_PATH + "301/Fx_Airplanel_Move_rev";
        GameObject prefab =  Resources.Load<GameObject>(prefabPath);
        return prefab;
    }

    public GameObject GetPaperPlaneAlarmPrefab()
    {
        string prefabPath = SPECIAL_BLOCK_EFFECT_ROOT_PATH + "301/Fx_Airplane_Pang_Alram";
        GameObject prefab =  Resources.Load<GameObject>(prefabPath);
        return prefab;
    }
    
    public GameObject GetMirrorBallAbsorptionPrefab()
    {
        string prefabPath = SPECIAL_BLOCK_EFFECT_ROOT_PATH + "304/Fx_MirrorBall_Absorption_StarWay";
        GameObject prefab =  Resources.Load<GameObject>(prefabPath);
        return prefab;
    }

    public static float GetEffectLifeTime(GameObject target)
    {
        ParticleSystem particleSystem = target.GetComponent<ParticleSystem>();
        if (particleSystem != null)
        {
            return particleSystem.main.duration;
        }
        return 0.0f;
    }
}

public partial class IngameEffectPrefabLoader
{
    private const string SKILL_BLOCK_PATH = "Prefabs/cardSkillPrefab";
    private const string BLOCK_PATH = "Prefabs/blockPrefab";
    
    private const string NORMAL_BLOCK_EFFECT_ROOT_PATH = "GUI/Fx/Prefabs/Block/Normal/";
    private const string MISSION_BLOCK_EFFECT_ROOT_PATH = "GUI/Fx/Prefabs/Block/Mission/";
    private const string SPECIAL_BLOCK_EFFECT_ROOT_PATH = "GUI/Fx/Prefabs/Block/Special/";
}