using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Pool;
using Artistar.Rhythm.Core;
using System.Collections.Generic;

namespace Artistar.Rhythm.Controller
{
    public class NoteController : BaseController
    {

        #region SerializeField

        [SerializeField]
        private GameObject noteObject;

        [SerializeField]
        private SpriteRenderer sr;

        [SerializeField]
        private GameObject flickEffect;

        [SerializeField]
        private Animator flickAnimator;

        #endregion



        #region Private Variables

        // StageController 에서 사용하는 오브젝트 풀 객체.
        private IObjectPool<NoteController> noteManagedPool;

        private LineController forwardLine;

        private StageController fastStageController = null;

        private Note note = null;

        private float velocity;

        private float scale;

        private bool isBeginTouch;

        private bool isFlickBeginTouch;

        private Vector2 flickBeginTouchPos;

        private float effectPosX;

        private List<Vector3> flickEffectPos = new List<Vector3>()
        {
            new Vector3(0.2f, 0, 0),
            new Vector3(0.1f, 0, 0),
            new Vector3(0, 0, 0),
            new Vector3(-0.1f, 0, 0),
            new Vector3(-0.2f, 0, 0),
        };

        // 틱 관련 변수들.
        private float newTick;
        private UInt32 nowTickNumber;

        // 계산에 필요한 변수들. (굳이 초기화 할 필요 없음)
        private Vector3 p;
        private Vector3 s;
        private float v;
        private float gap;
        private float tmpScale;
        private float offsetY;
        private float screenHeight = 0;
        private Vector3 noteScale = new Vector3(100f, 100f, 100f);

        // 매 노트마다 초기화 필요 한 변수들.
        private bool isFirstCheck = false;
        private float firstTick = 0;
        private float toNotePos = 0;
        //private float fromNotePos = 0;
        private float firstX = 0;
        private float fromToIntervalTime = 0;

        #endregion



        #region Property

        public GameObject NoteObject
        {
            get
            {
                return this.noteObject;
            }
        }

        public Note Note
        {
            get
            {
                return this.note;
            }
        }

        public bool IsFlickBeginTouch
        {
            get
            {
                return this.isFlickBeginTouch;
            }
        }

        public Vector2 FlickBeginTouchPos
        {
            get
            {
                return this.flickBeginTouchPos;
            }
        }

        public float EffectPosX
        {
            get
            {
                return this.effectPosX;
            }
        }

        #endregion



        #region ReadOnly Variables

        private readonly Vector2 noteInitSize = new Vector2(2.2f, 1.4f);
        
        private readonly Vector3 noteInitPos = new Vector3(50000f, 50000f, 0f);

        private readonly int FLICK_OFFSET_HASH = Animator.StringToHash("offset");

        #endregion



        #region Public Methods

        public void SetManagedPool(IObjectPool<NoteController> pool)
        {
            noteManagedPool = pool;
        }


        public void SetNote(Note note, float velocity)
        {
            // 에디터 실행중 Hierarchy에서 구분하기 쉽게 게임오브젝트를 변경. 모바일 디바이스에서는 굳이 실행 할 필요없음.
#if UNITY_EDITOR
            this.gameObject.name = string.Format("N-{0}", note.uniq);
#endif

            this.note = note;
            this.velocity = velocity;
            this.sr.sprite = base.LoadNoteSprite(note.type);

            // 검색하지 않도록 레퍼를 미리 얻어둔다.
            if (this.fastStageController == null)
            {
                this.fastStageController = BaseController.stageController;
            }

            // 변수들 초기화.
            this.InitializeNote();

            // 넣을 위치를 잡고
            this.AllocPosition(this.fastStageController.tickNumber, this.fastStageController.newTick);

            // Alive On.
            this.SetIsAlive(true);

            // 튕기기 노트 설정.
            this.SetFlickNote();

            // 행동 Coroutine 시작.
            StartCoroutine(this.UpdateMe());
        }


        public void BeginTouch()
        {
            if (isBeginTouch)
                return;

            this.isBeginTouch = true;
        }


        public void FlickBeginTouch(Vector2 pos)
        {
            this.isFlickBeginTouch = true;
            this.flickBeginTouchPos = pos;
        }


        public Vector3 GetAllocPosition(UInt32 tickNumber, float newTick)
        {
            this.AllocPosition(tickNumber, newTick);

            return this.transform.localPosition;
        }


        public bool Explode(bool isChannelEffect)
        {
            // 단 노트 일때.
            if (note.Location == NoteLocationType.Single)
            {
                stageController.GameEffectController.PlayChannelTouchEffect(note.NoteChannel, note.type);
                //TestUIController.instance.ComboScore++;
                this.DestroyNote();
            }
            // 라인 노트 일때.
            else
            {
                if (note.Location == NoteLocationType.EndNote)
                {
                    // this.DestroyNote();
                    // this.DestroyNote();
                    // this.line.fromNoteController.DestroyNote();
                    //this.line.DestroyLine();
                    this.fastStageController.RemoveAllLine(this);
                    this.fastStageController.delegateNoteCheck?.Invoke();
                }
            }

            return true;
        }


        /*public void CheckMissAndDestory()
        {
            if (note.jUDGMENT == JUDGMENT.None && !note.isCount)
            {
                note.jUDGMENT = JUDGMENT.Miss;

                    this.fastStageController.EndNoteParticle();
                
                TestUIController.instance.CheckMiss();

                note.isCount = true;
                this.fastStageController.delegateNoteCheck?.Invoke();
            }

            if (note.Location == NoteLocationType.CenterNote)
            {
                //   DestroyNote();
                this.forwardLine.fromNoteController.DestroyNote();
            }
            else if (note.Location == NoteLocationType.EndNote)
            {
                this.DestroyNote();
            }
            //DestroyNote();
        }*/


        public void InitNotePostition()
        {
            this.gameObject.transform.localPosition = noteInitPos;
        }


        public void DestroyNote()
        {
            if (this.note.isLastNote)
            {
                this.fastStageController.EndNoteParticle();
            }

            StopCoroutine(this.UpdateMe());
            this.noteManagedPool.Release(this);
        }

        #endregion



        #region Private Methods

        private void InitializeNote()
        {
            this.scale = 1.0f;
            this.isBeginTouch = false;
            this.isFlickBeginTouch = false;
            this.isFirstCheck = false;
            this.newTick = 0;
            this.firstTick = 0;
            this.toNotePos = 0;
            //this.fromNotePos = 0;
            this.firstX = 0;
            this.fromToIntervalTime = 0;
            this.sr.size = noteInitSize;
            this.sr.enabled = true;
            this.flickBeginTouchPos = Vector2.zero;
            this.transform.localScale = noteScale;
            //sorting 이 필요하면 살릴필요 있음.
            //sr.sortingOrder = -(int)(note.beginTime * 100f);
        }

        float scaleY;
        float toNoteMidChannel;
        float value;
        private void AllocPosition(UInt32 tickNumber, float newTick)
        {
            if (this.screenHeight == 0)
            {
                this.screenHeight = 1440f;
            }

            this.v = this.velocity;

            this.gap = this.screenHeight * 2f - Constants.BASE_HEIGHT / 2f + Constants.NOTE_RADIOUS / 2f + 2000f;
            this.tmpScale = (this.gap - this.screenHeight / this.v * (this.note.beginTime - newTick)) / this.gap;

            if (this.tmpScale < 0)
            {
                this.tmpScale = 0;
            }

            this.offsetY = this.gap * (1f - tmpScale);

            this.scale = (this.gap - this.offsetY) / this.gap;
            scaleY = (this.gap - this.offsetY * (0.01f - this.scale * 0.5f)) / this.gap;

            this.p.x = this.scale * (this.stage.touchWidth + 2.5f) * ((this.note.position.startChannel - 3f));
            this.p.y = -this.screenHeight / 2f + Constants.BASE_HEIGHT / 2f + this.offsetY;
            this.p.z = 10f;


            if ((this.note.forwardLine != null) && newTick >= this.note.beginTime)
            {
                if (!this.isFirstCheck)
                {
                    this.firstX = this.p.x;
                    this.firstTick = newTick;
                    this.isFirstCheck = true;
                    this.forwardLine = this.fastStageController.FindLine(this.note.forwardLine);

                    if (this.note != null && this.note.forwardLine != null)
                    {
                        toNoteMidChannel = GetMidChannel(this.note.forwardLine.toNote.position);
                        this.toNotePos = (this.stage.touchWidth + 2.5f) * (toNoteMidChannel - 3f);
                    }
                }

                this.fromToIntervalTime = Mathf.Abs(this.note.forwardLine.toNote.beginTime - this.note.forwardLine.fromNote.beginTime);

                if (this.forwardLine != null)
                {
                    value = (newTick - firstTick) / this.fromToIntervalTime;
                    value = value > 1 ? 1 : value;

                    if (this.forwardLine.FromNoteController.note.position.startChannel != this.forwardLine.ToNoteController.note.position.startChannel ||
                         this.forwardLine.FromNoteController.note.position.endChannel != this.forwardLine.ToNoteController.note.position.endChannel)
                    {
                        this.p.x = this.effectPosX = linear(firstX, toNotePos, value);
                        this.p.y = -554f;
                    }
                    else
                    {
                        this.p.x = this.effectPosX = firstX;
                        this.p.y = -554f;
                    }
                }
            }

            if ((this.note.Location == NoteLocationType.CenterNote) && newTick >= this.note.beginTime)
            {
                this.fastStageController.FindNoteController(this.note.backwardLine.fromNote).gameObject.transform.localScale = Vector3.zero;
           //     this.p.y = -547.2987f;
            }


            if (this.note.Location == NoteLocationType.BeginNote || this.note.Location == NoteLocationType.CenterNote)
            {
                if (newTick < this.note.beginTime)
                {
                    this.s.x = this.scale;
                    this.s.y = scaleY;
                    this.s.z = 1f;
                    this.noteObject.transform.localScale = this.s;

                    this.noteScale.y = 100f - (30f * this.scale);

                    this.transform.localScale = noteScale;
                }
            }
            else
            {
                this.s.x = this.scale;
                this.s.y = scaleY;
                this.s.z = 1f;
                this.noteObject.transform.localScale = this.s;

                this.noteScale.y = 100f - (30f * this.scale);

                this.transform.localScale = noteScale;
            }

            this.transform.localPosition = this.p;

#if Deprecate
            switch (this.stage.mode)
            {
            #region Straight
                case StageMode.Straight:
                    // 스트레이트 형
                    this.scale = 1.0f;

                    this.p.x = this.stage.touchWidth * ((this.note.position.startChannel + this.note.position.endChannel) / 2f - 7f);
                    this.p.y = -Screen.height / 2f + Constants.BASE_HEIGHT / 2f + Screen.height / this.velocity * (this.note.beginTime - newTick);
                    this.p.z = 10f;
                    this.transform.localPosition = this.p;
                    this.s.x = 1f;
                    this.s.y = 1f;
                    this.s.z = 1f;
                    this.noteObject.transform.localScale = this.s;
                    break;
            #endregion

            #region Pyramid
                case StageMode.Pyramid:
                    {
                        v = this.velocity;

                        gap = screenHeight * 2f - Constants.BASE_HEIGHT / 2f + Constants.NOTE_RADIOUS / 2f + 2000f;
                        tmpScale = (gap - screenHeight / v * (this.note.beginTime - newTick)) / gap;

                        if (tmpScale < 0)
                        {
                            tmpScale = 0;
                        }

                       // tmpScale = Mathf.Pow(tmpScale, 4f);

                        offsetY = gap * (1f - tmpScale);

                        this.scale = (gap - offsetY) / gap;
                        var scaleY = (gap - offsetY * (0.01f - this.scale * 0.5f)) / gap;

                        this.p.x = scale * (this.stage.touchWidth + 2.5f) * ((this.note.position.startChannel - 3f));
                        this.p.y = -screenHeight / 2f + Constants.BASE_HEIGHT / 2f + offsetY;
                        this.p.z = 10f;


                        if (note.forwardLine != null && isBeginTouch)
                        {
                            if (!isFirstCheck)
                            {
                                firstX = this.p.x;
                                firstTick = newTick;
                                isFirstCheck = true;
                                forwardLine = this.fastStageController.FindLine(note.forwardLine);

                                var toNoteMidChannel = GetMidChannel(note.forwardLine.toNote.position);
                                toNotePos = (this.stage.touchWidth + 2.5f) * (toNoteMidChannel - 3f);
                            }

                            fromToIntervalTime = Mathf.Abs(note.forwardLine.toNote.beginTime - note.forwardLine.fromNote.beginTime);

                            if (forwardLine != null)
                            {
                                float value = (newTick - firstTick) / fromToIntervalTime;
                                value = value > 1 ? 1 : value;

                                if (forwardLine.fromNoteController.note.position.startChannel != forwardLine.toNoteController.note.position.startChannel ||
                                       forwardLine.fromNoteController.note.position.endChannel != forwardLine.toNoteController.note.position.endChannel)
                                {
                                    effectPosX = linear(firstX, toNotePos, value);
                                }
                                else
                                {
                                    effectPosX = firstX;
                                }
                            }
                        }
                        /*var fromNoteCheck = false /*note.forwardLine != null && this.p.y <= -625f;
                        if (fromNoteCheck)
                        {
                            if(!isFirstCheck)
                            {
                                firstX = this.p.x;
                                firstTick = newTick;
                                isFirstCheck = true;
                                line = this.fastStageController.FindLine(note.forwardLine);
                            }

                        var toNoteMidChannel = GetMidChannel(note.forwardLine.toNote.position);

                        toNotePos = (this.stage.touchWidth + 2.5f) * (toNoteMidChannel - 3.5f);
                        fromNotePos = firstX;

                        fromToIntervalTime = Mathf.Abs(note.forwardLine.toNote.beginTime - note.forwardLine.fromNote.beginTime);

                        if (line != null)
                        {

                            float value = (newTick - firstTick) / fromToIntervalTime;
                            value = value > 1 ? 1 : value;

                            if (line.fromNoteController.note.position.startChannel != line.toNoteController.note.position.startChannel ||
                                   line.fromNoteController.note.position.endChannel != line.toNoteController.note.position.endChannel)
                            {
                                this.p.x = linear(firstX, toNotePos, value);    
                            }
                            else
                            {
                                this.p.x = firstX;
                            }

                            if (value >= 1f)
                            {
                                this.sr.enabled = false;
                            }
                        }

                        this.p.y = -625f;

                    }
                    else
                    {
                        this.s.x = this.scale;
                        this.s.y = scaleY;
                        this.s.z = 1f;
                        this.noteObject.transform.localScale = this.s;

                            this.transform.localScale = new Vector3(100, 200 - (130f * this.scale), 100);
                        }*/

                        this.s.x = this.scale;
                        this.s.y = scaleY;
                        this.s.z = 1f;
                        this.noteObject.transform.localScale = this.s;

                        noteScale.y = 100f - (30f * this.scale);

                       // noteScale.y = 130f - (60f * this.scale);


                        this.transform.localScale = noteScale;

                        this.transform.localPosition = this.p;

                        break;
                    }
            #endregion

            #region Popcorn
                default:
                    { // case StageType.Popcorn:
                        v = 4.5f * this.velocity;
                        gap = Screen.height * 6f - Constants.BASE_HEIGHT / 2f + Constants.NOTE_RADIOUS / 1f + 1000f;
                        tmpScale = (gap - Screen.height / v * (this.note.beginTime - newTick)) / gap;
                        //tmpScale = Mathf.Pow(tmpScale, 4f);
                        offsetY = gap * (1f - tmpScale);
                        this.scale = (gap - offsetY) / gap;
                        // 재산정
                        offsetY = this.scale * Screen.height / this.velocity * (this.note.beginTime - newTick) * 2f;
                        this.p.x = scale * this.stage.touchWidth * ((this.note.position.startChannel - 3f));//this.stage.touchWidth * (this.note.position.channel - 7f);
                        this.p.y = -Screen.height / 2f + Constants.BASE_HEIGHT / 2f + offsetY;
                        this.p.z = 10f;
                        this.transform.localPosition = this.p;
                        this.s.x = this.scale;// * 1.1f;
                        this.s.y = this.scale;// * 0.9f;
                        this.s.z = 1f;
                        this.noteObject.transform.localScale = this.s;
                        break;
                    }
            #endregion
            }
#endif
        }


        private float linear(float start, float end, float val)
        {
            return Mathf.Lerp(start, end, val);
        }


        private void SetFlickNote()
        {
            if (this.note.IsFlickNote)
            {
                this.flickEffect.gameObject.SetActive(true);
                this.flickEffect.transform.localPosition = flickEffectPos[this.note.NoteChannel - 1];

                this.flickAnimator.SetFloat(FLICK_OFFSET_HASH, this.fastStageController.FlickAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime % 1);
            }
            else
            {
                this.flickEffect.gameObject.SetActive(false);
            }
        }

        #endregion



        #region IEnumerator

        private IEnumerator UpdateMe()
        {
            while (this.IsAlive)
            {
                if (this.IsDestroyed())
                {
                    this.DestroyNote();
                    break;
                }

                this.nowTickNumber = BaseController.stageController.tickNumber;
                this.newTick = this.fastStageController.newTick;

                // 단 노트 일때.
                if (this.note.Location == NoteLocationType.Single)
                {
                    if (newTick < this.note.beginTime + this.stage.bottomMarginTick)
                    {
                        this.AllocPosition(nowTickNumber, newTick);
                    }
                    else
                    {
                        if (this.note.jUDGMENT == JUDGMENT.None && !note.isCount)
                        {
                            this.note.jUDGMENT = JUDGMENT.Miss;

                            this.fastStageController.EndNoteParticle();

                            TestUIController.instance.CheckMiss();
                            this.note.isCount = true;
                            this.fastStageController.delegateNoteCheck?.Invoke();
                        }
                        this.DestroyNote();
                    }
                }
                // 라인노트일 때.
                else
                {
                    if (newTick < this.note.beginTime + this.stage.bottomMarginTick)
                    {
                        this.AllocPosition(nowTickNumber, newTick);
                    }
                    else
                    {
                       // this.AllocPosition(nowTickNumber, newTick);

                        if (this.note.jUDGMENT == JUDGMENT.None && !this.note.isCount)
                        {
                            this.note.jUDGMENT = JUDGMENT.Miss;

                            this.fastStageController.EndNoteParticle();

                            TestUIController.instance.CheckMiss();
                            this.note.isCount = true;
                            this.fastStageController.delegateNoteCheck?.Invoke();
                        }

                        if (this.note.Location == NoteLocationType.EndNote)
                        {
                            this.fastStageController.RemoveAllLine(this);
                            //this.DestroyNote();
                        }
                    }
                }

                yield return null;
            }

            if (this.note != null)
            {
                //TestUIController.instance.CheckMiss();
                this.fastStageController.delegateNoteCheck?.Invoke();
                this.DestroyNote();
            }
        }

        #endregion

    }
}
