using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Pool;
using Artistar.Rhythm.Core;

namespace Artistar.Rhythm.Controller
{
    public class LineController : BaseController
    {

        #region SerializeField

        [SerializeField]
        private MeshFilter meshFilter;

        [SerializeField]
        private MeshRenderer meshRenderer;

        [SerializeField]
        private Material[] lineMaterials;


        [SerializeField]
        private Material[] rendLineMaterials;

        // [SerializeField]
        //  private Material lineDisable;

        #endregion



        #region Private Variables

        private UInt32 tickNumber = 0;

        private Line line = null;

        private NoteController fromNoteController = null;

        private NoteController toNoteController = null;

        private StageController fastStageController = null;

        // StageController 에서 사용하는 오브젝트 풀 객체.
        private IObjectPool<LineController> lineManagedPool;

        private NoteData noteData = new NoteData();

        private float newTick;

        // 라인 계산에 필요한 변수들.
        private int[] triangles = {
            // lower left triangle
            0, 2, 1,
            // upper right triangle
            2, 3, 1
             };

        private float fromRadius;
        private float toRadius;

        private Vector3 xVector = new Vector3(0f, 0f, 10f);
        private Vector3 xxVector = new Vector3(0f, 0f, 10f);
        private Vector3 xxxVector = new Vector3(0f, 0f, 10f);
        private Vector3 xxxxVector = new Vector3(0f, 0f, 10f);
        private Vector3[] vertices = new Vector3[4];

        private Vector2[] uvs = new Vector2[]
        {
            new Vector2(0, 0),
            new Vector2(1, 0),
            new Vector2(0, 1),
            new Vector2(1, 1)
        };

        private Vector3 initPos = new Vector3(50000f, 50000f, 0f);

        #endregion



        #region Property

        public Line Line
        {
            get
            {
                return this.line;
            }
        }

        public NoteController FromNoteController
        {
            get
            {
                return this.fromNoteController;
            }
        }

        public NoteController ToNoteController
        {
            get
            {
                return this.toNoteController;
            }
        }

        #endregion



        #region Class

        public class NoteData
        {
            public Vector3 fromPos;
            public Vector3 toPos;
            public Vector3 fromScale;
            public Vector3 toScale;
            public float fromSize;
            public float toSize;
            public float fromMid;
            public float toMid;
        }

        #endregion



        #region Public Methods

        public void SetManagedPool(IObjectPool<LineController> pool)
        {
            lineManagedPool = pool;
            rendLineMaterials = meshRenderer.materials;
        }

        public void SetLine(Line line)
        {

            // 에디터 실행중 Hierarchy에서 구분하기 쉽게 게임오브젝트를 변경. 모바일 디바이스에서는 굳이 실행 할 필요없음.
#if UNITY_EDITOR
            this.gameObject.name = string.Format("L-{0}", line.fromNote.uniq);
#endif

           meshFilter.mesh = new Mesh();
           meshFilter.mesh.vertices = new Vector3[4];


            meshRenderer.enabled = true;
          

            this.line = line;

            if(this.fastStageController == null)
                this.fastStageController = BaseController.stageController;

            this.gameObject.transform.localPosition = Vector3.zero;

            // 넣을 위치를 잡고
            this.Locate(this.fastStageController.tickNumber, this.fastStageController.newTick);

            this.SetIsAlive(true);

            meshRenderer.material = lineMaterials[0];
            // if (meshRenderer.material == lineDisable)
            // {
            //    meshRenderer.material = lineEnable;
            // }

            //    StartCoroutine(UpdateMe());
        }


        public void SetDisabled()
        {
            SBDebug.Log("SetDisabled !!!!");
                this.meshRenderer.material = lineMaterials[1];
            // this.meshRenderer.material = lineDisable;
        }


        public void InitLine()
        {
            this.gameObject.transform.localPosition = initPos;
            this.toNoteController = null;
            this.fromNoteController = null;
            this.line = null;
        }


        public void DestroyLine()
        {
           // meshRenderer.material = meshRenderer.materials[0];
            //    StopCoroutine(UpdateMe());
            this.lineManagedPool.Release(this);
        }

        #endregion



        #region Private Methods

        private void Locate(UInt32 tickNumber, float newTick)
        {
            this.SetFromNoteController();

            this.SetToNoteController();

            if (null != this.fromNoteController && null != this.toNoteController)
            {
                this.SetNoteData(newTick);
                this.SetStraightLineMesh();
            }

            this.tickNumber = tickNumber;
        }


        private void SetFromNoteController()
        {
            if (null == this.fromNoteController)
            {
                this.fromNoteController = this.fastStageController.FindNoteController(line.fromNote);
            }
        }


        private void SetToNoteController()
        {
            if (null == this.toNoteController)
            {
                this.toNoteController = this.fastStageController.FindNoteController(line.toNote);
            }
        }


        private void SetNoteData(float newTick)
        {
            this.noteData.fromPos = this.fromNoteController.GetAllocPosition(tickNumber, newTick);
            this.noteData.toPos = this.toNoteController.GetAllocPosition(tickNumber, newTick);

            this.noteData.fromScale = this.fromNoteController.NoteObject.transform.localScale;
            this.noteData.toScale = this.toNoteController.NoteObject.transform.localScale;

            this.noteData.fromSize = this.fromNoteController.GetSize(this.fromNoteController.Note.position);
            this.noteData.toSize = this.toNoteController.GetSize(this.toNoteController.Note.position);

            this.noteData.fromMid = this.fromNoteController.GetMidChannel(this.fromNoteController.Note.position);
            this.noteData.toMid = this.toNoteController.GetMidChannel(this.toNoteController.Note.position); 
        }


        private void SetStraightLineMesh()
        {
            Mesh mesh = this.meshFilter.mesh;

            this.fromRadius = (((this.noteData.fromSize - 1) * (Constants.LINE_RADIUS * 0.5f)) * this.noteData.fromScale.x);
            this.toRadius = (((this.noteData.toSize - 1) * (Constants.LINE_RADIUS * 0.5f)) * this.noteData.toScale.x);

            this.xVector.x = (this.noteData.fromPos.x) - this.fromRadius;
            this.xVector.y = this.noteData.fromPos.y;
            this.vertices[0] = this.xVector;

            this.xxVector.x = (this.noteData.fromPos.x) + this.fromRadius;
            this.xxVector.y = this.noteData.fromPos.y;
            this.vertices[1] = this.xxVector;

            this.xxxxVector.x = this.noteData.toPos.x - this.toRadius;
            this.xxxxVector.y = this.noteData.toPos.y;
            this.vertices[2] = this.xxxxVector;

            this.xxxVector.x = this.noteData.toPos.x + this.toRadius;
            this.xxxVector.y = this.noteData.toPos.y;
            this.vertices[3] = this.xxxVector;

            mesh.vertices = this.vertices;
            mesh.triangles = this.triangles;
            mesh.uv = this.uvs;
        }


        #endregion



        #region IEnumerator

        private void Update()
        {
            if (this.IsAlive)
            {
                this.newTick = this.fastStageController.newTick;

                if (this.newTick < this.line.toNote.beginTime + this.stage.bottomMarginTick)
                {
                    if (this.newTick >= this.line.toNote.beginTime)
                    {
                        meshRenderer.enabled = false;
                    }

                    this.Locate(this.fastStageController.tickNumber, this.newTick);
                }
                else
                {
                     this.Locate(this.fastStageController.tickNumber, this.newTick);

                    if (!this.IsDestroyed())
                    {
                        if (this.toNoteController != null && this.toNoteController.Note != null && fromNoteController != null && fromNoteController.Note != null)
                        {
                            if (this.toNoteController.Note.jUDGMENT != JUDGMENT.None && this.toNoteController.Note.jUDGMENT != JUDGMENT.Miss && this.fromNoteController.Note.jUDGMENT != JUDGMENT.Miss)
                            {
                                this.toNoteController.Note.jUDGMENT = this.fromNoteController.Note.jUDGMENT;
                            }
                        }

                        // 데쉬보드를 업데이트 한다.
                        //if (null != this.fastStageController.delegateUpdateDashboard)
                        //    this.fastStageController.delegateUpdateDashboard();
                    }
                }

             
            }

           // meshRenderer.sharedMaterial = lineEnable;
        }

        #endregion

    }
}
