using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Artistar.Rhythm.Core;


namespace Artistar.Rhythm.Controller
{
    /// <summary>
    ///  게임 이펙트를 전반적으로 관리하는 컨트롤러.
    /// </summary>
    public class GameEffectController : MonoBehaviour
    {

        // 채널에 노트를 터치하여 판정이 됐을때 효과들. 6채널 각각 효과가 1개씩 달려있다.
        [SerializeField]
        private ParticleSystem[] touchNoteEffects;


        [SerializeField]
        private ParticleSystem[] normalNoteEffects;


        [SerializeField]
        private ParticleSystem[] longNoteEffects;


        [SerializeField]
        private ParticleSystem[] flickNoteEffects;


        [SerializeField]
        private ParticleSystem[] boosterNoteEffects;



        [SerializeField]
        private GameObject[] normalNoteEffectsObjs;

        [SerializeField]
        private GameObject[] longNoteEffectsObjs;


        [SerializeField]
        private GameObject[] flickNoteEffectsObjs;


        [SerializeField]
        private GameObject[] boosterNoteEffectsObjs;


        [SerializeField]
        private ParticleSystem leftSideEffect;
        [SerializeField]
        private ParticleSystem rightSideEffect;

        // 해당 채널의 터치 이펙트를 플레이 한다.
        public void PlayChannelTouchEffect(int channel, NoteType type)
        {
            if(this.touchNoteEffects != null)
            {
                ParticleSystem particle = this.touchNoteEffects[channel - 1];



                switch(type)
                {
                    case NoteType.A:
                        particle.Play();

                        normalNoteEffectsObjs[channel - 1].SetActive(true);
                        longNoteEffectsObjs[channel - 1].SetActive(false);
                        flickNoteEffectsObjs[channel - 1].SetActive(false);
                        boosterNoteEffectsObjs[channel - 1].SetActive(false);

                        this.normalNoteEffects[channel - 1].Play();

                        break;

                    case NoteType.B:

                        normalNoteEffectsObjs[channel - 1].SetActive(false);
                        longNoteEffectsObjs[channel - 1].SetActive(true);
                        flickNoteEffectsObjs[channel - 1].SetActive(false);
                        boosterNoteEffectsObjs[channel - 1].SetActive(false);

                        this.longNoteEffects[channel - 1].Play();

                        break;

                    case NoteType.C:
                        particle.Play();

                        normalNoteEffectsObjs[channel - 1].SetActive(false);
                        longNoteEffectsObjs[channel - 1].SetActive(false);
                        flickNoteEffectsObjs[channel - 1].SetActive(true);
                        boosterNoteEffectsObjs[channel - 1].SetActive(false);

                        this.flickNoteEffects[channel - 1].Play();

                        break;


                    case NoteType.D:
                        particle.Play();

                        normalNoteEffectsObjs[channel - 1].SetActive(false);
                        longNoteEffectsObjs[channel - 1].SetActive(false);
                        flickNoteEffectsObjs[channel - 1].SetActive(false);
                        boosterNoteEffectsObjs[channel - 1].SetActive(true);

                        this.boosterNoteEffects[channel - 1].Play();

                        this.leftSideEffect.Play();
                        this.rightSideEffect.Play();

                        break;
                }
            }   
        }

    }
}
