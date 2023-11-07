using System.Collections.Generic;
using UnityEngine;
using Artistar.Rhythm.Core;

namespace Artistar.Rhythm.Controller
{

    /// <summary>
    /// 게임내 Effect 와 관련된 부분을 관리하고 제어하는 StageController.
    /// </summary>
    public partial class StageController : BaseController
    {

        #region SerializeField

        // 게임내 효과를 컨트롤 하는 컨트롤러.
        [SerializeField]
        private GameEffectController gameEffectController;

      //  [SerializeField]
       // private GameObject effectLightStick;

        [SerializeField]
        private GameObject effectLight;

        [SerializeField]
        private List<ParticleSystem> lightStickParticles;

        [SerializeField]
        private List<Color32> mainColors;

        [SerializeField]
        private List<Color32> subColors;

        [SerializeField]
        Gradient basicGradiant;
        [SerializeField]
        Gradient basicSubGradiant;

        [SerializeField]
        Gradient rainbowGradiant;
        [SerializeField]
        Gradient rainbowSubGradiant;



        [SerializeField]
        private GameObject effectFlower;


        [SerializeField]
        private GameObject effectFirework;

        #endregion



        #region Private Variables

        // 프로토때 사용하던 변수. 확인 필요.
        int currentColorIndex = -1;

        // 프로토때 사용하던 변수. 확인 필요.
        bool isRainBowLight = false;

        // 프로토때 사용하던 변수. 확인 필요.
        private LightSpeed lightSpeed;


        #endregion



        #region Enum

        public enum LightSpeed
        {
            x1,
            x2,
            x3,
            Idle,
        }

        #endregion



        #region Property

        public GameEffectController GameEffectController
        {
            get
            {
                return gameEffectController;
            }
        }

        #endregion



        #region Private Methods

        private void PlayFlowerEffect()
        {
            this.effectFlower.SetActive(true);
        }

        private void PlayFireworkEffect()
        {
            this.effectFirework.SetActive(true);
        }


        // 프로토 타입때 사용하던 함수. 수정필요.
        private void SetBackgroundLight()
        {
          //  this.effectLight.SetActive(InGameLoadingScene.LoadDatas.IsLight);
         //   this.effectLightStick.SetActive(InGameLoadingScene.LoadDatas.IsLightStick);
        }


        // 프로토 타입때 사용하던 함수. 수정필요.
        /*private void SetLightStickColor(int colorIndex)
        {
            // 일단 실행 안되게 막아둠.
            return;

            if (isRainBowLight)
                return;

            if (currentColorIndex == colorIndex)
                return;

            currentColorIndex = colorIndex;

            for (int l = 0; l < lightStickParticles.Count; l++)
            {
                ParticleSystem ps = lightStickParticles[l];
                var col = ps.colorOverLifetime;

                ParticleSystem.MinMaxGradient newMinMax = new ParticleSystem.MinMaxGradient();
                newMinMax.mode = ParticleSystemGradientMode.TwoGradients;

                newMinMax.gradientMax = new Gradient();
                newMinMax.gradientMax = basicGradiant;
                GradientColorKey[] maxColor = new GradientColorKey[col.color.gradientMax.colorKeys.Length];

                for (int i = 0; i < col.color.gradientMax.colorKeys.Length; i++)
                {
                    if (i != col.color.gradientMax.colorKeys.Length - 1)
                    {
                        maxColor[i].color = mainColors[currentColorIndex];
                    }
                    else
                    {
                        maxColor[i].color = subColors[currentColorIndex];
                    }
                    maxColor[i].time = col.color.gradientMax.colorKeys[i].time;
                }

                GradientAlphaKey[] maxAlpha = new GradientAlphaKey[col.color.gradientMax.alphaKeys.Length];
                for (int i = 0; i < col.color.gradientMax.alphaKeys.Length; i++)
                {
                    maxAlpha[i].alpha = col.color.gradientMax.alphaKeys[i].alpha;
                    maxAlpha[i].time = col.color.gradientMax.alphaKeys[i].time;
                }

                newMinMax.gradientMax.SetKeys(maxColor, maxAlpha);

                newMinMax.gradientMin = new Gradient();
                newMinMax.gradientMin = basicSubGradiant;
                GradientColorKey[] minColor = new GradientColorKey[col.color.gradientMin.colorKeys.Length];

                for (int i = 0; i < col.color.gradientMin.colorKeys.Length; i++)
                {
                    if (i != col.color.gradientMin.colorKeys.Length - 1)
                    {
                        minColor[i].color = mainColors[currentColorIndex];
                    }
                    else
                    {
                        minColor[i].color = subColors[currentColorIndex];
                    }
                    minColor[i].time = col.color.gradientMin.colorKeys[i].time;
                }

                GradientAlphaKey[] minAlpha = new GradientAlphaKey[col.color.gradientMin.alphaKeys.Length];
                for (int i = 0; i < col.color.gradientMin.alphaKeys.Length; i++)
                {
                    minAlpha[i].alpha = col.color.gradientMin.alphaKeys[i].alpha;
                    minAlpha[i].time = col.color.gradientMin.alphaKeys[i].time;
                }

                newMinMax.gradientMin.SetKeys(minColor, minAlpha);

                ParticleSystem.MinMaxGradient newGrad = newMinMax;
                col.color = newGrad;
            }
        }


        // 프로토 타입때 사용하던 함수. 수정필요.
        private void SetLightStickRainbow()
        {
            for (int l = 0; l < lightStickParticles.Count; l++)
            {
                ParticleSystem ps = lightStickParticles[l];
                var col = ps.colorOverLifetime;

                ParticleSystem.MinMaxGradient newMinMax = new ParticleSystem.MinMaxGradient();
                newMinMax.mode = ParticleSystemGradientMode.TwoGradients;

                newMinMax.gradientMax = new Gradient();
                newMinMax.gradientMax = rainbowGradiant;

                newMinMax.gradientMin = new Gradient();
                newMinMax.gradientMin = rainbowSubGradiant;

                ParticleSystem.MinMaxGradient newGrad = newMinMax;
                col.color = newGrad;
            }

            isRainBowLight = true;
        }


        // 프로토 타입때 사용하던 함수. 수정필요.
        private void CheckSpeed(float newTick)
        {
            switch (lightSpeed)
            {
                case LightSpeed.x1:

                    if (newTick > 64.5f)
                    {
                        if (TestUIController.instance.ComboScore >= 140)
                        {
                            SetLightStickRainbow();
                        }

                        for (int i = 0; i < lightStickParticles.Count; i++)
                        {
                            var main = lightStickParticles[i].main;
                            main.simulationSpeed = 3f;
                        }

                        lightSpeed = LightSpeed.x3;
                    }
                    break;

                case LightSpeed.x2:


                    break;

                case LightSpeed.x3:

                    if (newTick > 80.1f)
                    {
                        for (int i = 0; i < lightStickParticles.Count; i++)
                        {
                            var main = lightStickParticles[i].main;
                            main.simulationSpeed = 1f;
                        }

                        lightSpeed = LightSpeed.Idle;

                        isRainBowLight = false;
                    }
                    break;
            }
        }
        */

        // 프로토 타입때 사용하던 함수. 수정필요.
      /*  private void CheckComboColor()
        {
            int comboIndex = (int)TestUIController.instance.ComboScore / 100 % 4;
            this.SetLightStickColor(comboIndex);
        }*/


        // 프로토 타입때 사용하던 함수. 수정필요.
        public void EndNoteParticle()
        {
      //      this.isRainBowLight = false;
       //     this.CheckComboColor();
        }

        #endregion


    }
}
