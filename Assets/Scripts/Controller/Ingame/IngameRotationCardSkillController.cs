using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using UnityEngine;
using DG.Tweening;

using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using com.snowballs.SWHJ.client.model;

namespace com.snowballs.Controller
{
    public class IngameRotationCardSkillController : BaseIngameCardSkillController
    {
        [SerializeField] private Transform frontArea;
        [SerializeField] private Transform deckArea;
        [SerializeField] private Transform poolArea;
        
        private Coroutine shiftCoroutine;
        private Coroutine cardRotateCoroutine;

        [SerializeField] private GameObject[] cardObjs;
        
        private int[] cardDeck;
        private int MAX_SLOT_NUM = 8;
        
        public override void Init(Params p)
        {
            base.Init(p);
            this.InitDeck();
            this.shiftCoroutine = CoroutineTaskManager.AddTask(this.ShiftTransform(this.cardDeck[0]));
        }

        private void InitDeck()
        {
            if(this.leaderCards == null || SBDataSheet.Instance.CardSkill == null) return;

            GameObject poolObj = this.poolArea.transform.GetChild(0).gameObject;
            this.cardObjs = new GameObject[this.MAX_SLOT_NUM];
            for (int i = 0; i < this.leaderCards.Count; i++)
            {
                GameObject cardObj = Instantiate(poolObj, this.deckArea);
                cardObj.name = this.leaderCards[i].cardID.ToString();
                this.cardObjs[i] = cardObj;
                
                IngameCardSmallView cardView = cardObj.GetComponent<IngameCardSmallView>();

                if (this.leaderCards[i] == null)
                {
                    cardView.SetEmptySlot();
                }
                else
                {
                    int cardID = leaderCards[i].CardData.Code;
                
                    //해당 CardID의 SkillSet을 찾는다.
                    CardInfo cardInfo = SBDataSheet.Instance.CardInfo[cardID];
                    List<CardSkillSet> cardSkillSet = cardInfo.GetCardSkillSet();
                    
                    if(cardSkillSet == null) continue;
                    
                    //SkillSet에서 내 등급에 해당하는 Skill 정보를 찾는다.
                    CardSkillSet targetSkillSet = cardSkillSet.Find(
                        x => x.GradeType == (int)leaderCards[i].grade
                    );

                    if(targetSkillSet == null) continue;
                    
                    CardSkill cardSkill = targetSkillSet.GetCardSkillBySkillType();
                    
                    //card image Param 세팅
                    MyCardStorage.CardItem cardItem = new MyCardStorage.CardItem(leaderCards[i].Raw);
                    var cardViewParam = ViewController.GetLargeCardView(cardItem);
                    cardView.Refresh(cardViewParam);
                    
                    //skill 관련 Param 세팅
                    IngameCardSmallView.Params cardSkillViewParam = new IngameCardSmallView.Params();
                    cardSkillViewParam.onClick = this.OnClickCard;
                    cardSkillViewParam.index = i;
                    cardSkillViewParam.cardSkillCode = cardSkill.Code;
                    cardSkillViewParam.cardSkillSet = targetSkillSet;
                    // cardSkillViewParam.cardTransform = this.cardWorldPos[i].transform;
                    cardSkillViewParam.cardViewBaseParam = cardViewParam;
                    
                    //skill 관련 프리팹 찾아 전달하기
                    string effectFileLocaleName = targetSkillSet.SkillEffect;
                    //todo. asset string 값 연동
                    effectFileLocaleName = "Fx_SkillBlock";
                    
                    StringBuilder idlePrefabPath = new StringBuilder()
                        .Append("Prefabs/CardSkillEffect/")
                        .Append(effectFileLocaleName)
                        .Append("_Idle");
                    
                    StringBuilder tailPrefabPath = new StringBuilder()
                        .Append("Prefabs/CardSkillEffect/")
                        .Append(effectFileLocaleName)
                        .Append("_Tail");
                    
                    cardSkillViewParam.blockGlowPrefab = Resources.Load(idlePrefabPath.ToString()) as GameObject;
                    cardSkillViewParam.skillTailPrefab = Resources.Load(tailPrefabPath.ToString()) as GameObject;
                    
                    //card skill icon 세팅
                    string localeAddress = SBDataSheet.Instance
                        .CardExtraResource[cardSkill.IconImage]
                        .Address;
                    string fileAddress = AssetPathController.PATH_FOLDER_ASSETS + localeAddress;
                    
                    WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                        WWWFile.TYPE.Bytes, String.Empty, fileAddress);
                    var tmp = i;
                    TextureController.GetTexture(downloadPath, false, (boolRes, texture) =>
                    {
                        if (boolRes)
                        {
                            cardSkillViewParam.skillIconTexture = texture;
                        }
                        
                        localeAddress = SBDataSheet.Instance.ProfileResource[cardInfo.SkillBlockIcon].Address;
                        fileAddress = AssetPathController.PATH_FOLDER_ASSETS + localeAddress;
                        downloadPath = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, String.Empty, fileAddress);
                        TextureController.GetTexture(downloadPath, false, (_boolRes, _texture) =>
                        {
                            if (_boolRes)
                            {
                                cardSkillViewParam.skillBlockTexture = _texture;
                            }

                            int skillBlockFlinkResourceCode = SBDataSheet.Instance
                                .CardGrade[targetSkillSet.GradeType]
                                .SkillRange;
                            localeAddress = SBDataSheet.Instance.CardExtraResource[skillBlockFlinkResourceCode].Address;
                            fileAddress = AssetPathController.PATH_FOLDER_ASSETS + localeAddress;
                            downloadPath = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, String.Empty, fileAddress);
                            
                            TextureController.GetTexture(downloadPath, false, (__boolRes, __texture) =>
                            {
                                if (__boolRes)
                                {
                                    cardSkillViewParam.skillBlockBeforeRemoveEffectTexture = __texture;
                                }
                                cardView.Refresh(cardSkillViewParam);
                            });
                        });
                    });
                }
            }

            for (int i = this.leaderCards.Count; i < this.MAX_SLOT_NUM; i++)
            {
                GameObject cardObj = Instantiate(poolObj, this.deckArea);
                cardObj.name = (-1 * i).ToString();
                this.cardObjs[i] = cardObj;
                
                IngameCardSmallView cardView = cardObj.GetComponent<IngameCardSmallView>();
                cardView.SetEmptySlot();
                
                cardView.ButtonComp.onClick.AddListener(() =>
                {
                    this.OnClickCard(null);
                });
                
                cardView.Refresh();
            }
            this.cardDeck = new int[this.MAX_SLOT_NUM];
            for (int i = 0; i < this.leaderCards.Count; i++)
            {
                this.cardDeck[i] = this.leaderCards[i].cardID;
            }

            for (int i = this.leaderCards.Count; i < this.MAX_SLOT_NUM; i++)
            {
                this.cardDeck[i] = -1 * i;
            }
        }

        private void OnClickCard(IngameCardSmallView.Params obj)
        {
            if (obj == null)
            {
                this.RotateLeft();
            }
            else
            {
                this.onClickCard?.Invoke(obj);
                this.RotateLeft();
            }
        }

        private IEnumerator DisappearFrontCard(int prevCardID)
        {
            var targetCardObj = this.cardObjs.ToList().Find(x => x.name == prevCardID.ToString());
            if(targetCardObj == null) yield break;

            var cardView = targetCardObj.GetComponent<IngameCardSmallView>();
            cardView.isUsed = true;
            
            float posX = targetCardObj.transform.localPosition.x;
            float endPosX = -1000f;
            bool tweenFinished = false;
            DOTween
                .To(
                    () => posX,
                    x => posX = x,
                    endPosX,
                    0.2f)
                .OnUpdate(
                    () =>
                    {
                        targetCardObj.transform.localPosition = new Vector3(posX, 0, 0);
                    }
                )
                .OnComplete(
                    () => tweenFinished = true
                );
            
            yield return new WaitUntil(() => tweenFinished);
        }

        private IEnumerator ShiftTransform(int prevFirstCardID)
        {
            yield return DisappearFrontCard(prevFirstCardID);
            
            for (int i = 0; i < this.cardDeck.Length; i++)
            {
                var targetCardObj = this.cardObjs.ToList().Find(x => x.name == this.cardDeck[i].ToString());
                if (targetCardObj != null)
                {
                    targetCardObj.gameObject.SetActive(true);

                    var cardView = targetCardObj.GetComponent<IngameCardSmallView>();
                    
                    if (i == 0)
                    {
                        cardView.isUsed = false;
                        
                        targetCardObj.transform.localScale = new Vector3(1.1f, 1.1f, 1.1f);
                        targetCardObj.transform.SetParent(this.frontArea.GetChild(0));
                        float val = targetCardObj.transform.localPosition.x;
                        DOTween
                            .To(
                                () => val, 
                                x => val = x, 
                                0, 
                                0.2f)
                            .OnUpdate(() =>
                            {
                                targetCardObj.transform.localPosition = new Vector3(val, 0, 0);
                            });
                    }
                    else
                    {
                        cardView.isUsed = true;
                        
                        targetCardObj.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
                        targetCardObj.transform.SetParent(
                            this.deckArea
                                .Find((i - 1).ToString()
                            )
                        );
                        if (this.cardDeck[i] == prevFirstCardID)
                        {
                            targetCardObj.transform.localPosition = new Vector3(200, 0, 0);
                        }
                        
                        float val = targetCardObj.transform.localPosition.x;
                        DOTween
                            .To(
                                () => val, 
                                x => val = x, 
                                0, 
                                0.2f)
                            .OnUpdate(() =>
                            {
                                targetCardObj.transform.localPosition = new Vector3(val, 0, 0);
                            });
                    }
                }

                yield return new WaitForSeconds(0.02f);
            }
        }


        private void Update()
        {
            if(Input.GetKeyDown(KeyCode.F10))
            {
                this.RotateLeft();
            }
        }

        //왼쪽으로 하나씩 회전하기
        private void RotateLeft()
        {
            if(this.cardDeck == null) return;
            if (this.cardDeck.Length < 2) return;
            
            SBDebug.Log("Rotate Left");

            int prevFirstCardID = this.cardDeck[0];
            int sizeOfArr = this.cardDeck.Length;
            
            int temp = this.cardDeck[0];
            for (int i = 0; i < sizeOfArr - 1; i++)
            {
                this.cardDeck[i] = this.cardDeck[i + 1];
            }
            this.cardDeck[sizeOfArr - 1] = temp;

            {
                StringBuilder sb = new StringBuilder();
                sb.Append("After Rotate : ");
                for (int i = 0; i < sizeOfArr; i++)
                {
                    int cardID = this.cardDeck[i];
                    sb.Append(cardID).Append(",");
                }
                SBDebug.Log(sb.ToString());
                sb.Clear();
            }

            if(this.shiftCoroutine != null) CoroutineTaskManager.RemoveTask(this.shiftCoroutine);
            this.shiftCoroutine = CoroutineTaskManager.AddTask(this.ShiftTransform(prevFirstCardID));
        }

        private void OnDestroy()
        {
            if(this.shiftCoroutine != null) CoroutineTaskManager.RemoveTask(this.shiftCoroutine);
            if(this.cardRotateCoroutine != null) CoroutineTaskManager.RemoveTask(this.cardRotateCoroutine);
            
            DOTween.Kill(transform);
        }
    }
}