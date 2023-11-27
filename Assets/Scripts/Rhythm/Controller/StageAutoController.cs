using System.Collections.Generic;
using Artistar.Rhythm.Core;

namespace Artistar.Rhythm.Controller
{
    /// <summary>
    /// 게임내 AutoPlay 와 관련된 부분을 관리하고 제어하는 StageController.
    /// </summary>
    public partial class StageController : BaseController
    {

        #region Private Variables

        private bool autoPlay = false;

        Dictionary<uint, AutoPlayInfo> Dic = new Dictionary<uint, AutoPlayInfo>();

        #endregion



        #region Class

        public class AutoPlayInfo
        {
            public TouchEffectController effect;
            public bool isStart;
            public bool isFinish;
            public bool isEffectRelease;

            public AutoPlayInfo(TouchEffectController effect)
            {
                this.effect = effect;
                this.isStart = false;
                this.isFinish = false;
            }
        }

        #endregion



        #region Public Methods

        public bool SetAutoPlayToggle()
        {
            this.autoPlay = !this.autoPlay;

            return this.autoPlay;
        }

        #endregion



        #region Private Methods

        private void AutoCheck()
        {
            for (int i = 0; i < activeNotes.Count; i++)
            {
                var controller = activeNotes[i];
                float time = controller.Note.beginTime;
                var check = CheckGradeAuto(time);
                if (controller.Note.Location == NoteLocationType.Single)
                {
                    if (controller.Note.jUDGMENT == JUDGMENT.None && check == JUDGMENT.Perfect)
                    {
                        controller.Explode(true);
                        //GameEffectController.PlayChannelTouchEffect(controller.Note.NoteChannel, controller.Note.type);

                        controller.Note.jUDGMENT = check;

                        this.NoteResultProcessing(controller, check);
                        this.PlayNoteTouchSound(controller.Note);

                        /*
                        controller.Note.SetNoteCheckBy(check);
                        this.ComboPlus(controller.Note.jUDGMENT);
                        this.ScoreCalculator(controller);*/

                        //  if (null != this.delegateUpdateDashboard)
                        //     isRefreshDashboard = true;

                        this.delegateNoteCheck?.Invoke();
                    }
                }
                else
                {
                    if (controller.Note.Location == NoteLocationType.BeginNote)
                    {
                        if (controller.Note.jUDGMENT == JUDGMENT.None)
                        {
                            if (check == JUDGMENT.Perfect)
                            {
                                controller.BeginTouch();

                                GameEffectController.PlayChannelTouchEffect(controller.Note.NoteChannel, controller.Note.type);

                                controller.Note.jUDGMENT = check;

                                this.NoteResultProcessing(controller, check);


                                this.PlayNoteTouchSound(controller.Note);
                                /*
                                controller.Note.SetNoteCheckBy(check);
                                this.ComboPlus(controller.Note.jUDGMENT);
                                this.ScoreCalculator(controller);*/

                                this.stage.score += controller.Note.score;
                                controller.Explode(true);


                               // if (null != this.delegateUpdateDashboard)
                                //    isRefreshDashboard = true;
                                this.delegateNoteCheck?.Invoke();
                            }
                        }
                        else
                        {
                            var line = FindLine(controller.Note.forwardLine);

                            if (line == null)
                            {
                                continue;
                            }

                            if (Dic.ContainsKey(line.FromNoteController.Note.uniq))
                            {
                                AutoPlayInfo auto;
                                Dic.TryGetValue(line.FromNoteController.Note.uniq, out auto);
                                if (!auto.isFinish)
                                {
                                    auto.effect.PlayEffectPlarticle(controller.EffectPosX);
                                }
                                else
                                {
                                    if (!auto.isEffectRelease)
                                    {
                                        auto.isEffectRelease = true;
                                        auto.effect.SetAutoRelease();
                                    }
                                }
                            }
                            else
                            {
                                var effect = TouchObjectPool.Get();

                                AutoPlayInfo autoInfo = new AutoPlayInfo(effect);
                                Dic.Add(line.FromNoteController.Note.uniq, autoInfo);
                                effect.PlayEffectPlarticle(controller.EffectPosX);
                            }
                        }
                    }
                    else if (controller.Note.Location == NoteLocationType.CenterNote)
                    {
                        if (controller.Note.jUDGMENT == JUDGMENT.None)
                        {
                            if (check == JUDGMENT.Perfect)
                            {
                                controller.BeginTouch();

                                GameEffectController.PlayChannelTouchEffect(controller.Note.NoteChannel, controller.Note.type);
                                var line = FindLine(controller.Note.backwardLine);

                                AutoPlayInfo auto;
                                Dic.TryGetValue(line.FromNoteController.Note.uniq, out auto);

                                if (auto != null)
                                {
                                    auto.isEffectRelease = true;
                                    auto.effect.SetAutoRelease();
                                }

                            
                                controller.Note.jUDGMENT = JUDGMENT.Perfect;

                                this.NoteResultProcessing(controller, check);
                                /*
                                controller.Note.SetNoteCheckBy(check);
                                this.ComboPlus(controller.Note.jUDGMENT);
                                this.ScoreCalculator(controller);*/

                                controller.Explode(true);

                                this.delegateNoteCheck?.Invoke();
                            }
                        }
                        else
                        {
                            var line = FindLine(controller.Note.forwardLine);

                            if (Dic.ContainsKey(line.FromNoteController.Note.uniq))
                            {
                                AutoPlayInfo auto;
                                Dic.TryGetValue(line.FromNoteController.Note.uniq, out auto);
                                if (!auto.isFinish)
                                {
                                    auto.effect.PlayEffectPlarticle(controller.EffectPosX);
                                }
                                else
                                {
                                    if (!auto.isEffectRelease)
                                    {
                                        auto.isEffectRelease = true;
                                        auto.effect.SetAutoRelease();
                                    }
                                }
                            }
                            else
                            {
                                var backwardLine = FindLine(controller.Note.backwardLine);

                                AutoPlayInfo auto;
                                Dic.TryGetValue(backwardLine.FromNoteController.Note.uniq, out auto);

                                if (auto != null)
                                {
                                    var effect = auto.effect;
                                    AutoPlayInfo autoInfo = new AutoPlayInfo(effect);
                                    Dic.Add(line.FromNoteController.Note.uniq, autoInfo);
                                    effect.PlayEffectPlarticle(controller.EffectPosX);
                                }
                                else
                                {
                                    var effect = TouchObjectPool.Get();
                                    AutoPlayInfo autoInfo = new AutoPlayInfo(effect);
                                    Dic.Add(line.FromNoteController.Note.uniq, autoInfo);
                                    effect.PlayEffectPlarticle(controller.EffectPosX);
                                }


                            }
                        }
                    }
                    else if (controller.Note.Location == NoteLocationType.EndNote)
                    {
                        if (controller.Note.jUDGMENT == JUDGMENT.None)
                        {
                            if (check == JUDGMENT.Perfect)
                            {

                                controller.Note.jUDGMENT = JUDGMENT.Perfect;
                                GameEffectController.PlayChannelTouchEffect(controller.Note.NoteChannel, controller.Note.type);
                                var line = FindLine(controller.Note.backwardLine);
                                AutoPlayInfo auto;
                                Dic.TryGetValue(line.FromNoteController.Note.uniq, out auto);

                                if (auto != null)
                                {
                                    auto.isFinish = true;
                                    auto.isEffectRelease = true;

                                    auto.effect.SetAutoRelease();
                                    auto.effect.DestroyEffect();
                                }

                                this.NoteResultProcessing(controller, check);
                                this.PlayNoteTouchSound(controller.Note);

                                if (IsCheckAutoLong() && this.isNoteSoundPlay)
                                {
                                    CommonProcessController.MuteEffectSoundNoneNull(INGAME_CONST, 23);
                                }

                                /*controller.Note.SetNoteCheckBy(check);
                                this.ComboPlus(controller.Note.jUDGMENT);

                                this.ScoreCalculator(controller);*/

                                controller.Explode(true);

                                this.delegateNoteCheck?.Invoke();
                            }
                        }
                    }
                }
            }
        }




        private bool IsCheckAutoLong()
        {
            return TouchObjectPool.CountInactive == touchEffectCreateCount;
        }


        private JUDGMENT CheckGradeAuto(float beginTime)
        {
            if (newTick >= beginTime)
            {
                return JUDGMENT.Perfect;
            }
            else
            {
                return JUDGMENT.None;
            }
        }


        // 오토모드일때 라인 이펙트 제거하는 함수.
        private void RemoveLineTouchEffect(LineController line)
        {
            AutoPlayInfo auto;
            Dic.TryGetValue(line.FromNoteController.Note.uniq, out auto);

            if (auto != null)
            {
                auto.isFinish = true;
                auto.isEffectRelease = true;

                auto.effect.SetAutoRelease();
                //auto.effect.DestroyEffect();
            }
        }

        #endregion

    }
}

