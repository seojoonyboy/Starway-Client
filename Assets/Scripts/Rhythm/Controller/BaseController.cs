using UnityEngine;
using Artistar.Rhythm.Core;

namespace Artistar.Rhythm.Controller
{
    public class BaseController : MonoBehaviour
    {
        static protected GameObject stageObject;
        static protected StageController stageController;
        protected Stage stage { get { return Stage.singleton; }}

        static protected float touchWidth;
        static protected float sideMargin;
        static protected float inputLineY;

        //static private Sprite[] nodeSprites = null;

        // 살아있는지.
        bool isAlive = false;

        public bool IsAlive
        {
            get
            {
                return this.isAlive;
            }
        }

        protected virtual void Init()
        {
            BaseController.touchWidth = 100f;// Constants.SCREEN_WIDTH / (4f + Constants.MAX_CHANNEL);
            BaseController.sideMargin = BaseController.touchWidth * 2f;
            BaseController.inputLineY = -(float)Screen.height / 2f + Constants.BASE_HEIGHT;
        }

        public void SetObject()
        {
            if (stageObject == null)
            {
                stageObject = GameObject.Find("Stage");
            }

            if (stageController == null)
            {
                stageController = GameObject.Find("Stage").GetComponent<StageController>();
            }
        }

        protected Sprite LoadNoteSprite(NoteType type)
        {
            return InGameLoadingScene.LoadDatas.NodeSprites[(int)type - 1];
        }

        protected Sprite LoadLineSprite(LineType type)
        {
            return InGameLoadingScene.LoadDatas.NodeSprites[(int)type - 1];
        }

        public float GetMidChannel(Position pos)
        {
            return (pos.startChannel + pos.endChannel) * 0.5f;
        }
        public int GetSize(Position pos)
        {
            return Mathf.Abs((int)pos.startChannel - (int)pos.endChannel) + 2;
        }

        public void SetIsAlive(bool isAlive)
        {
            this.isAlive = isAlive;
        }

        public bool IsDestroyed()
        {
            return !isAlive || this == null || null == this.gameObject;
        }
    }
}
