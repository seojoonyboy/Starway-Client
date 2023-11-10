using System.Collections.Generic;
using UnityEngine;
using Constants = Artistar.Rhythm.Core.Constants;

namespace Artistar.Rhythm.Controller
{
    /// <summary>
    /// 게임내 Touch 와 관련된 부분을 관리하고 제어하는 StageController.
    /// </summary>
    public partial class StageController : BaseController
    {

        #region SerializeField

        // 터치 가능한 영역.
        [SerializeField]
        private RectTransform touchArea;

        [SerializeField]
        private List<GameObject> channelGameObj;

        [SerializeField]
        private List<Animation> channelAreaAnims;

        // Editor에서 사용 되는 값.
        private Vector2 editorTouchPos;

        #endregion



        #region Private Variables

        // 터치에 대한 정보를 갖고있는 딕셔너리. (value는 아마 라인에 toNote에 관한 정보.)
        private Dictionary<int, TouchInfo> touchInfos = new Dictionary<int, TouchInfo>();


        private List<Vector2> channelPos;

        #endregion



        #region Class

        // 롱노트를 제어하기 위해 만들어진 터치관련 정보를 가지고 있는 클래스.
        public class TouchInfo
        {
            public bool IsTouch;                     // 터치가 되었는지.
            public bool IsSetController;           // FromNote, ToNote 컨트롤러가 셋팅 되어있는지.

            public bool IsTouchEffect;             // 터치효과가 시작했는지.

            public float TouchBeginTime;        // 터치 Begin 처음 시간.

            public NoteController FromNote;   // 롱노트의 처음 (FromNote) NoteController.
            public NoteController ToNote;       // 롱노트의 뒤쪽 (ToNote) NoteController.
            public LineController Line;            // 롱노트의 라인 LineController.

            public TouchEffectController LongTouchEffect; // 터치에 뿌려줄 터치이펙트.

            public void Clear()
            {
                IsTouch = false;
                IsSetController = false;

                IsTouchEffect = false;
                TouchBeginTime = 0;

                FromNote = default(NoteController);
                ToNote = default(NoteController);
                Line = default(LineController);
                //   LongTouchEffect = default(TouchEffectController);
                if (LongTouchEffect != null)
                {
                    LongTouchEffect.DestroyEffect();
                }
                LongTouchEffect = null;
            }

            // 해당 터치의 노트, 라인 정보를 셋팅해준다.
            public void SetTouchInfo(NoteController fromNote, NoteController toNote, LineController line)
            {
                this.FromNote = fromNote;
                this.ToNote = toNote;
                this.Line = line;
                this.IsTouch = true;
                this.IsSetController = true;

            }
        }

        #endregion



        #region Private Methods

        // 터치 관련 정보 딕셔너리 초기화.
        private void InitTouchInfos()
        {
            this.touchInfos.Clear();

            for (int i = 0; i < 10; i++)
            {
                TouchInfo info = new TouchInfo();
                info.Clear();

                touchInfos.Add(i, info);
            }
        }


        // 터치 채널 설정. 판정 아래를 터치해도 해당 채널로 인식되게 설정.
        private void SetTouchChannel()
        {
            if (channelPos == null || channelPos.Count == 0)
            {
                channelPos = new List<Vector2>();
                for (int i = 0; i < channelGameObj.Count; i++)
                {
                    Vector3 objPos = cam.WorldToScreenPoint(channelGameObj[i].transform.position);

                    channelPos.Add(objPos);
                }
            }
        }

     
        private TouchInfo GetTouchInfos(int key)
        {
            return touchInfos[key];
            /*
            TouchInfo info2;
            if (touchInfos.TryGetValue(key, out info2))
            {
                return info2;
            }
            else
            {
                TouchInfo newInfo = new TouchInfo();
                touchInfos.Add(key, newInfo);

                return newInfo;
            }*/
        }

        private bool IsTouchingLong()
        {
            for(int i = 0; i < 10; i++)
            {
                var info = GetTouchInfos(i);

                if(info.IsTouchEffect)
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsTouchingLongEndMiss()
        {
            for (int i = 0; i < 10; i++)
            {
                var info = GetTouchInfos(i);

                if (info.IsTouchEffect)
                {
                    if (info.ToNote.Note.jUDGMENT != Core.JUDGMENT.Miss)
                    {
                        return true;
                    }
                }
            }

            return false;
        }


        private void PlayTouchEffect(int key)
        {
            var info = GetTouchInfos(key);

            if (info.LongTouchEffect == null)
            {
                info.LongTouchEffect = TouchObjectPool.Get();
            }

            if (info.FromNote != null)
            {
                if (!info.IsTouchEffect)
                {
                    info.IsTouchEffect = true;
                }

                info.LongTouchEffect.PlayEffectPlarticle(info.FromNote.EffectPosX);
            }
        }

        public void StopTouchEffect(int key)
        {
            var info = GetTouchInfos(key);

            if (info.LongTouchEffect != null)
            {
                info.IsTouchEffect = false;
             //   info.LongTouchEffect.DestroyEffect();
            }
        }


        private bool IsTouch(int key)
        {
            return touchInfos[key].IsTouch;
            /*
            if (touchInfos.TryGetValue(key, out info))
            {
                return info.IsTouch;
            }
            else
            {
                TouchInfo newInfo = new TouchInfo();
                touchInfos.Add(key, newInfo);

                return newInfo.IsTouch;
            }*/
        }

        private void PlayChannelEffect(int index)
        {
            if(index == -1)
            {
                return;
            }

            if(this.channelAreaAnims[index].isPlaying)
            {
                this.channelAreaAnims[index].Rewind();
            }

            this.channelAreaAnims[index].Play();
        }


        private void MouseTouchCheck()
        {
#if UNITY_EDITOR || UNITY_STANDALONE
            // 터치한 부분을 처리하고
            if (Input.GetMouseButtonDown(0))
            {
                if (this.GetMousePos(out editorTouchPos))
                {
                    // Vector3 를 아래 함수파라메터에서 사용할 수 있도록 Vector2로 변경.
                    Vector2 v2 = Input.mousePosition;

                    // Y축 터치영역내 있는지 확인한다.
                    if (RectTransformUtility.RectangleContainsScreenPoint(touchArea, v2, cam))
                    {
                        this.TouchPointBegin(v2, ref isRefreshDashboard, TouchPhase.Began, 0);
                    }
                }
            }
            else if (Input.GetMouseButtonUp(0))
            {
                if (this.GetMousePos(out editorTouchPos))
                {
                    if (editorTouchPos.y < -Screen.height / 2f + Constants.BASE_HEIGHT + 500f)
                    {
                        Vector2 v2 = Input.mousePosition;
                        this.TouchPointEnded(v2, ref isRefreshDashboard, TouchPhase.Ended, 0);
                    }
                }
            }
            else if (Input.GetMouseButton(0))
            {
                if (this.GetMousePos(out editorTouchPos))
                {
                    if (editorTouchPos.y < -Screen.height / 2f + Constants.BASE_HEIGHT + 500f)
                    {
                        Vector2 v2 = Input.mousePosition;
                        this.TouchPointMoveStationary(v2, ref isRefreshDashboard, TouchPhase.Moved, 0);
                    }
                }
            }
#endif
        }


        private void ScreenTouchCheck()
        {
#if UNITY_IOS || UNITY_ANDROID
            if (0 < Input.touchCount)
            {
                for (int i = 0; i < Input.touchCount; i++)
                {
                    Touch touch = Input.GetTouch(i);
                    // 터치가 시작되었다면.

                    // Y축 터치영역내 있는지 확인한다.
                    if (RectTransformUtility.RectangleContainsScreenPoint(touchArea, touch.position, cam))
                    {
                        switch (touch.phase)
                        {
                            case TouchPhase.Began:
                                // 노트 검출
                                this.TouchPointBegin(touch.position, ref isRefreshDashboard, touch.phase, touch.fingerId);
                                // touchTime = newTick;
                                // deltaTime = touchTime - 0.5f;
                                break;
                            case TouchPhase.Moved:
                                this.TouchPointMoveStationary(touch.position, ref isRefreshDashboard, touch.phase, touch.fingerId);
                                // deltaTime += Time.deltaTime;
                                break;
                            case TouchPhase.Stationary:
                                this.TouchPointMoveStationary(touch.position, ref isRefreshDashboard, touch.phase, touch.fingerId);
                                // deltaTime += Time.deltaTime;
                                break;
                            case TouchPhase.Ended:
                                // 라인 끝의 노트 검출                                        
                                this.TouchPointEnded(touch.position, ref isRefreshDashboard, touch.phase, touch.fingerId);
                                break;
                        }
                    }
                }
            }
#endif
        }


        private bool GetMousePos(out Vector2 pos)
        {
            return RectTransformUtility.ScreenPointToLocalPointInRectangle(
                        BaseController.stageObject.GetComponent<RectTransform>(),
                        new Vector2(Input.mousePosition.x, Input.mousePosition.y),
                        cam,
                        out pos);
        }

        #endregion

    }
}
