using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.type;
using com.snowballs.SWHJ.view;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class EnjoyCardView : View
    {

        [HideInInspector]
        public List<Material> matCards = new List<Material>();
        [HideInInspector]
        public List<Material> matCardBacks = new List<Material>();

        [SerializeField]
        private RawImage background;

        [SerializeField]
        private RawImage backgroundSub;

        public GameObject cardObj;

        public GameObject markPlaneObj;
        public GameObject decoPlaneObj;
        public GameObject frontPlaneObj;
        public GameObject backboardPlaneObj;
        public GameObject backgroundImageObj;

        public TMP_Text message;
        public TMP_Text createdAt;
        public TMP_Text editionNumber;

        private bool isTouched = false;
        private bool isFront = true;
        private Vector2 fromPos;
        private Vector3 lastPos;
        private float touchTime;

        [SerializeField] private GameObject effectParent;
        [SerializeField] private CanvasParticleEmitter effect;

        [SerializeField]
        private TMP_Text name;

        [SerializeField]
        private Camera mainCam;

        [SerializeField]
        private Image sceneBackground;

        [SerializeField]
        private Image sceneBackground2;

        [SerializeField]
        private SpriteMulti sceneBackgroundSprites;

        [SerializeField] 
        private Texture noneBackground;

        public class Params
        {
            public string name; 

            public CardLargeView.Params cardParam;

            public WWWFile.DownloadPath signPath;

            public CardGradeType grade;

            public bool isKorean;

            public string message;
            public string createdAt;
            public string editionNumber;
        }
        public enum EVENT
        {

        }

        public void Init()
        {
            float fieldOfView = 16f;

            if (mainCam.aspect > 0.72f)
            {
                fieldOfView = 20f;
            }
            if (mainCam.aspect > 0.62f)
            {
                fieldOfView = 18f;
            }          

            mainCam.fieldOfView = Camera.HorizontalToVerticalFieldOfView(fieldOfView, mainCam.aspect);

            // 카드와 카드 머티리얼을 얻는다.
            this.frontPlaneObj.GetComponent<MeshRenderer>().GetMaterials(this.matCards);
            this.backboardPlaneObj.GetComponent<MeshRenderer>().GetMaterials(this.matCardBacks);
            this.lastPos = this.cardObj.transform.position;
        }

        float currTime;
        int index = 0;

        float changeTime = 10f;
        Color transparentColor = new Color(1, 1, 1, 0);

        private void Update()
        {
            currTime += Time.deltaTime;
            if (currTime > changeTime)
            {
                sceneBackground2.color = Color.Lerp(sceneBackground2.color, transparentColor, 1f * Time.deltaTime);
                if (sceneBackground2.color.a <= 0.01f)
                {
                    index++;

                    if (index >= sceneBackgroundSprites.GetSpriteCount())
                    {
                        index = 0;
                    }
                    sceneBackground2.sprite = sceneBackgroundSprites.GetSprite(index);

                    int index2 = (index + 1 >= sceneBackgroundSprites.GetSpriteCount()) ? 0 : index + 1;

                    sceneBackground.sprite = sceneBackgroundSprites.GetSprite(index2);

                    sceneBackground2.color = new Color(1, 1, 1, 1);

                    currTime = 0;          
                }
            }

            if (Input.GetMouseButtonDown(0))
            {
                this.isTouched = true;
                this.fromPos = Input.mousePosition;
                this.touchTime = Time.time;
            }
            else if (this.isTouched)
            {
                Vector2 toPos = Input.mousePosition;
                const float limit = 0.7f;
                const float angle = 12f;
                float ratioX = Mathf.Max(-limit, Mathf.Min(limit, (toPos.x - fromPos.x) / Screen.width));
                float ratioY = Mathf.Max(-limit, Mathf.Min(limit, (toPos.y - fromPos.y) / Screen.width));
                this.cardObj.transform.position = new Vector3(
                    EasingFunction.EaseOutSine(0f, 0.01f, ratioX / limit),
                    EasingFunction.EaseOutSine(0f, 0.01f, ratioY / limit),
                    0f);
                this.cardObj.transform.rotation = Quaternion.Euler(
                    EasingFunction.EaseOutSine(0f, angle, ratioY / limit) * (this.isFront ? 1f : -1f),
                    EasingFunction.EaseOutSine(0f, -angle, ratioX / limit) - (this.isFront ? 0f : 180f),
                    0f);
                if (Input.GetMouseButtonUp(0))
                {
                    this.isTouched = false;
                    float touchPeriod = Time.time - this.touchTime;
                    float distanceRatio = Vector2.Distance(toPos, this.fromPos) / Screen.width;
                    // Debug.Log(touchPeriod + ", " + distanceRatio);
                    if (touchPeriod < 0.25f && 0.25f < distanceRatio)
                        // 뒤집었다.
                        StartCoroutine(this.Flip(toPos.x < fromPos.x ? 1f : -1f));
                    else
                        // 원점으로 돌아온다.
                        StartCoroutine(this.MoveOrigin());
                }
            }

            // 초상화의 틸트를 적용한다.
            // X축은 -면 오른쪽으로 +이면 왼쪽으로 이미지가 이동한다. 최대 최소(-0.05 ~ 0.05)
            // Y축은 -면 윗쪽으로 +이면 아랫쪽으로 이미지가 이동한다. (-0.035 ~ 0.035)
            if (this.lastPos != this.cardObj.transform.position)
            {
                Vector3 pos = this.cardObj.transform.position;
                this.matCards[1].SetFloat("_GlassTilt", this.Linear(0, 0.3f, pos.y / 0.01f));
                this.matCards[1].SetFloat("_PortraitTiltX", this.Linear(0, 0.05f * 0.5f, pos.x / 0.01f));
                this.matCards[1].SetFloat("_PortraitTiltY", this.Linear(0, 0.035f * 0.5f, pos.y / 0.01f));
                this.backgroundImageObj.transform.localPosition = new Vector3(
                    this.Linear(0, -50f * 0.517f, pos.x / 0.01f),
                    this.Linear(0, -35f * 0.25f, pos.y / 0.01f),
                    this.backgroundImageObj.transform.localPosition.z
                );
                this.matCards[2].SetFloat("_BackgroundTiltX", this.Linear(0, 0.05f * 0.483f, pos.x / 0.01f));
                this.matCards[2].SetFloat("_BackgroundTiltY", this.Linear(0, 0.035f * 0.75f, pos.y / 0.01f));

                this.matCardBacks[0].SetFloat("_HoloTiltX", this.Linear(0, 0.05f * 0.483f, pos.x / 0.01f * 5f));
                this.matCardBacks[0].SetFloat("_HoloTiltY", this.Linear(0, 0.035f * 0.75f, pos.y / 0.01f * 3f));
            }
        }
        private IEnumerator MoveOrigin()
        {
            Vector2 p = this.cardObj.transform.position;
            Vector2 q = this.cardObj.transform.rotation.eulerAngles;
            Vector2 qe = new Vector2(
                Mathf.Round(q.x / 360f) * 360f,
                Mathf.Round(q.y / 180f) * 180f
            );
            const float duration = 0.50f;
            float tick = 0f;
            while (tick <= duration)
            {
                this.cardObj.transform.position = new Vector3(
                    EasingFunction.EaseOutCirc(p.x, 0f, tick / duration),
                    EasingFunction.EaseOutCirc(p.y, 0f, tick / duration),
                    0f);
                this.cardObj.transform.rotation = Quaternion.Euler(
                    EasingFunction.EaseOutCirc(q.x, qe.x, tick / duration),
                    EasingFunction.EaseOutCirc(q.y, qe.y, tick / duration),
                    0f);
                // EaseOutCirc
                tick += Time.deltaTime;
                yield return null;
            }
            this.cardObj.transform.position = new Vector3(0f, 0f, 0f);
            this.cardObj.transform.rotation = Quaternion.Euler(0f, (this.isFront ? 0f : 180f), 0f);
        }

        private IEnumerator Flip(float dir)
        {
            Vector2 p = this.cardObj.transform.position;
            Vector2 q = this.cardObj.transform.rotation.eulerAngles;
            const float duration = 0.25f;
            const float depth = 0.15f;
            Vector2[] paths = new Vector2[] {
            new Vector2(q.x, q.y),
            new Vector2(),
            new Vector2(
                Mathf.Round(q.x/360f) * 360f,
                Mathf.Round(q.y/180f) * 180f + dir * 180f),
        };
            paths[1] = new Vector2((paths[0].x + paths[2].x) / 2f, (paths[0].y + paths[2].y) / 2f);

            float tick = 0f;
            while (tick <= duration)
            {
                this.cardObj.transform.position = new Vector3(
                    EasingFunction.EaseInOutSine(p.x, 0f, tick / duration),
                    EasingFunction.EaseInOutSine(p.y, 0f, tick / duration),
                    EasingFunction.EaseInOutSine(0f, depth, tick / duration));
                this.cardObj.transform.rotation = Quaternion.Euler(
                    EasingFunction.Linear(paths[0].x, paths[1].x, tick / duration),
                    EasingFunction.Linear(paths[0].y, paths[1].y, tick / duration),
                    0);
                tick += Time.deltaTime;
                yield return null;
            }
            this.cardObj.transform.position = new Vector3(0f, 0f, depth);
            this.cardObj.transform.rotation = Quaternion.Euler(paths[1].x, paths[1].y, 0f);
            yield return null;
            this.isFront = !this.isFront;
            tick = 0;
            while (tick <= duration)
            {
                this.cardObj.transform.position = new Vector3(0f, 0f, EasingFunction.EaseInOutSine(depth, 0, tick / duration));
                this.cardObj.transform.rotation = Quaternion.Euler(
                    EasingFunction.EaseOutSine(paths[1].x, paths[2].x, tick / duration),
                    EasingFunction.EaseOutSine(paths[1].y, paths[2].y, tick / duration),
                    0f);
                tick += Time.deltaTime;
                yield return null;
            }
            this.cardObj.transform.position = new Vector3(0f, 0f, 0f);
            this.cardObj.transform.rotation = Quaternion.Euler(paths[2].x, paths[2].y, 0f);
        }

        private float Linear(float start, float end, float value)
        {
            return start + (end - start) * value;
        }

        public void Refresh(Params param)
        {
          
            if (param.cardParam.effectPath == null)
            {
                effectParent.gameObject.SetActive(false);
            }
            else
            {
                effectParent.gameObject.SetActive(true);

                StreamReader sr = new StreamReader(param.cardParam.effectPath.GetFilePath());
                JsonUtility.FromJsonOverwrite(sr.ReadToEnd(), effect);
                sr.Close();

                for (int i = 0; i < param.cardParam.texturePaths.Count; i++)
                {
                    byte[] bytes = File.ReadAllBytes(param.cardParam.texturePaths[i].GetFilePath());
                    Texture2D backgroundTexture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    backgroundTexture.LoadImage(bytes);
                    effect.TextureArray[i] = (Texture)backgroundTexture;
                }

                effect.CreateTextureAtlas();
                effect.RestartEmitter();

                effect.SetAnchor();
            }



            this.name.text = param.name;

            var decoPlaneMats = new List<Material>();
            this.decoPlaneObj.GetComponent<MeshRenderer>().GetMaterials(decoPlaneMats);

            bool isAllNull = true;

            if (param.cardParam.LTPath == null)
            {
                decoPlaneMats[0].SetTexture("_DecoLeftTopTex", Texture2D.blackTexture);
            }
            else
            {
                isAllNull = false;
                TextureController.GetTexture(param.cardParam.LTPath, true, (isSuccess, texture) =>
                {
                    decoPlaneMats[0].SetTexture("_DecoLeftTopTex", texture);
                });
            }


            if (param.cardParam.RTPath == null)
            {
                decoPlaneMats[0].SetTexture("_DecoRightTopTex", Texture2D.blackTexture);
            }
            else
            {
                isAllNull = false;
                TextureController.GetTexture(param.cardParam.RTPath, true, (isSuccess, texture) =>
                {
                    decoPlaneMats[0].SetTexture("_DecoRightTopTex", texture);
                });
            }


            if (param.cardParam.LBPath == null)
            {
                decoPlaneMats[0].SetTexture("_DecoLeftBottomTex", Texture2D.blackTexture);
            }
            else
            {
                isAllNull = false;
                TextureController.GetTexture(param.cardParam.LBPath, true, (isSuccess, texture) =>
                {
                    decoPlaneMats[0].SetTexture("_DecoLeftBottomTex", texture);
                });
            }

            if (param.cardParam.RBPath == null)
            {
                decoPlaneMats[0].SetTexture("_DecoRightBottomTex", Texture2D.blackTexture);
            }
            else
            {
                isAllNull = false;
                TextureController.GetTexture(param.cardParam.RBPath, true, (isSuccess, texture) =>
                {
                    decoPlaneMats[0].SetTexture("_DecoRightBottomTex", texture);
                });
            }

            /*decoPlaneMats[0].SetTexture("_DecoLeftTopTex", this.LoadTexture(string.Format("CARDS/V{0}/FRAMES/{1}/1", card.version, card.leftTopNo)));
            decoPlaneMats[0].SetTexture("_DecoRightTopTex", this.LoadTexture(string.Format("CARDS/V{0}/FRAMES/{1}/2", card.version, card.rightTopNo)));
            decoPlaneMats[0].SetTexture("_DecoLeftBottomTex", this.LoadTexture(string.Format("CARDS/V{0}/FRAMES/{1}/3", card.version, card.leftBottomNo)));
            decoPlaneMats[0].SetTexture("_DecoRightBottomTex", this.LoadTexture(string.Format("CARDS/V{0}/FRAMES/{1}/4", card.version, card.rightBottomNo)));*/

            var frontPlaneMats = new List<Material>();
            this.frontPlaneObj.GetComponent<MeshRenderer>().GetMaterials(frontPlaneMats);

            if (param.cardParam.decorationPath == null)
            {
                frontPlaneMats[0].SetTexture("_DecoTex", Texture2D.blackTexture);
            }
            else
            {
                isAllNull = false;
                TextureController.GetTexture(param.cardParam.decorationPath, true, (isSuccess, texture) =>
                {
                    frontPlaneMats[0].SetTexture("_DecoTex", texture);
                });
            }


            if (param.cardParam.backgroundSubPath == null)
            {
                frontPlaneMats[0].SetTexture("_FrameTex", Texture2D.blackTexture);
            }
            else
            {
                isAllNull = false;
                TextureController.GetTexture(param.cardParam.backgroundSubPath, true, (isSuccess, texture) =>
                {
                    frontPlaneMats[0].SetTexture("_FrameTex", texture);
                });
            }


            if (param.cardParam.artistPath == null)
            {
                frontPlaneMats[1].SetTexture("_PortraitTex", Texture2D.blackTexture);
            }
            else
            {
                TextureController.GetTexture(param.cardParam.artistPath, true, (isSuccess, texture) =>
                {  
                    frontPlaneMats[1].SetTexture("_PortraitTex", texture);
                });
            }

            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                    if (param.cardParam.backgroundSubPath == null)
                    {
                        frontPlaneMats[3].SetTexture("_MarkTex", Texture2D.blackTexture);
                    }
                    else
                    {
                        TextureController.GetTexture(param.cardParam.backgroundSubPath, true, (isSuccess, texture) =>
                        {
                            frontPlaneMats[3].SetTexture("_MarkTex", texture);
                        });
                    }
                    break;

                default:
                    break;
            }

            var backPlaneMats = new List<Material>();
            this.backboardPlaneObj.GetComponent<MeshRenderer>().GetMaterials(backPlaneMats);

            /*backPlaneMats[0].SetTexture("_HoloTex", this.LoadTexture(string.Format("CARDS/V1/BACKBOARDS/{0}", (int)param.grade)));

            if (param.isKorean)
            {
                backPlaneMats[0].SetTexture("_BackTex", this.LoadTexture("CARDS/V1/BACKBOARDS/backboard_ko"));
            }
            else
            {
                backPlaneMats[0].SetTexture("_BackTex", this.LoadTexture("CARDS/V1/BACKBOARDS/backboard_en"));
            }*/


            // 싸인 이미지 가져와아햠.
            TextureController.GetTexture(param.signPath, true, (isSuccess, texture) =>
            {
                texture.wrapMode = TextureWrapMode.Clamp;
                texture.Apply();
                backPlaneMats[1].SetTexture("_SignTex", texture);
            });

            if (param.cardParam.backgroundPath == null)
            {
                this.background.texture = noneBackground;
            }
            else
            {
                if (param.cardParam.backgroundPath != null)
                {
                    isAllNull = false;
                    this.background.SetTexture(param.cardParam.backgroundPath, true);
                }
            }

            if (param.cardParam.backgroundSubPath == null)
            {
                this.backgroundSub.gameObject.SetActive(false);
            }
            else
            {
                if (param.cardParam.backgroundSubPath != null)
                {
                    isAllNull = false;
                    this.backgroundSub.SetTexture(param.cardParam.backgroundSubPath, true);
                }
            }


            if (isAllNull)
            {
                markPlaneObj.transform.localPosition = new Vector3(0, 0, -0.0001f);
            }
            else
            {
                markPlaneObj.transform.localPosition = new Vector3(0, 0, -0.0046f);
            }

            /*  frontPlaneMats[0].SetTexture("_DecoTex", this.LoadTexture(string.Format("CARDS/V{0}/FRAMES/{1}/5", card.version, card.decoFrameNo)));
              frontPlaneMats[0].SetTexture("_FrameTex", this.LoadTexture(string.Format("CARDS/V{0}/FRAMES/{1}/6", card.version, card.frameNo)));*/

            this.message.text = param.message;
            this.createdAt.text = param.createdAt;
            this.editionNumber.text = param.editionNumber;
        }

        private Texture2D LoadTexture(string path)
        {
            Texture2D tex = Resources.Load<Texture2D>(path);
            return tex ?? Texture2D.blackTexture;
        }
    }
}
