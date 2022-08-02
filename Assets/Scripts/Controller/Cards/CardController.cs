using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardController : MonoBehaviour
{
    public GameObject decoPlaneObj;
    public GameObject frontPlaneObj;
    public GameObject backboardPlaneObj;
    public GameObject backgroundImageObj;

    public Text message;
    public Text createdAt;
    public Text editionNumber;

    [HideInInspector]
    public List<Material> matCards = new List<Material>();
    [HideInInspector]
    public List<Material> matCardBacks = new List<Material>();

    private bool isTouched = false;
    private bool isFront = true;
    private Vector2 fromPos;
    private Vector3 lastPos;
    private float touchTime;

    private void Awake()
    {
        Application.targetFrameRate = 60;
    }

    private void Start()
    {
        // 폭기준으로 카드가 보이게 FOV를 설정한다.
        const float fieldOfView = 14f;
        Camera.main.fieldOfView = Camera.HorizontalToVerticalFieldOfView(fieldOfView, Camera.main.aspect);

        // 카드와 카드 머티리얼을 얻는다.
        this.frontPlaneObj.GetComponent<MeshRenderer>().GetMaterials(this.matCards);
        this.backboardPlaneObj.GetComponent<MeshRenderer>().GetMaterials(this.matCardBacks);
        this.lastPos = this.transform.position;
   }

    // Update is called once per frame
    private void Update()
    {
        if (Input.GetMouseButtonDown(0)) {
            this.isTouched = true;
            this.fromPos = Input.mousePosition;
            this.touchTime = Time.time;
        } else if (this.isTouched) {
            Vector2 toPos = Input.mousePosition;
            const float limit = 0.7f;
            const float angle = 12f;
            float ratioX = Mathf.Max(-limit, Mathf.Min(limit, (toPos.x - fromPos.x) / Screen.width));
            float ratioY = Mathf.Max(-limit, Mathf.Min(limit, (toPos.y - fromPos.y) / Screen.width));
            this.transform.position = new Vector3(
                EasingFunction.EaseOutSine(0f, 0.01f, ratioX/limit),
                EasingFunction.EaseOutSine(0f, 0.01f, ratioY/limit),
                0f);
            this.transform.rotation = Quaternion.Euler(
                EasingFunction.EaseOutSine(0f, angle, ratioY/limit) * (this.isFront ? 1f : -1f),
                EasingFunction.EaseOutSine(0f, -angle, ratioX/limit) - (this.isFront ? 0f : 180f),
                0f);
            if (Input.GetMouseButtonUp(0)) {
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
        if (this.lastPos != this.transform.position) {
            Vector3 pos = this.transform.position;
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
        Vector2 p = this.transform.position;
        Vector2 q = this.transform.rotation.eulerAngles;
        Vector2 qe = new Vector2(
            Mathf.Round(q.x/360f) * 360f,
            Mathf.Round(q.y/180f) * 180f
        );
        const float duration = 0.50f;
        float tick = 0f;
        while (tick <= duration) {
            this.transform.position = new Vector3(
                EasingFunction.EaseOutCirc(p.x, 0f, tick/duration),
                EasingFunction.EaseOutCirc(p.y, 0f, tick/duration),
                0f);
            this.transform.rotation = Quaternion.Euler(
                EasingFunction.EaseOutCirc(q.x, qe.x, tick/duration),
                EasingFunction.EaseOutCirc(q.y, qe.y, tick/duration),
                0f);
            // EaseOutCirc
            tick += Time.deltaTime;
            yield return null;
        }
        this.transform.position = new Vector3(0f, 0f, 0f);
        this.transform.rotation = Quaternion.Euler(0f, (this.isFront ? 0f : 180f), 0f);
    }

    private IEnumerator Flip(float dir)
    {
        Vector2 p = this.transform.position;
        Vector2 q = this.transform.rotation.eulerAngles;
        const float duration = 0.25f;
        const float depth = 0.15f;
        Vector2[] paths = new Vector2[] {
            new Vector2(q.x, q.y),
            new Vector2(),
            new Vector2(
                Mathf.Round(q.x/360f) * 360f, 
                Mathf.Round(q.y/180f) * 180f + dir * 180f),
        };
        paths[1] = new Vector2((paths[0].x + paths[2].x)/2f, (paths[0].y + paths[2].y)/2f);

        float tick = 0f;
        while (tick <= duration) {
            this.transform.position = new Vector3(
                EasingFunction.EaseInOutSine(p.x, 0f, tick/duration),
                EasingFunction.EaseInOutSine(p.y, 0f, tick/duration),
                EasingFunction.EaseInOutSine(0f, depth, tick/duration));
            this.transform.rotation = Quaternion.Euler(
                EasingFunction.Linear(paths[0].x, paths[1].x, tick/duration),
                EasingFunction.Linear(paths[0].y, paths[1].y, tick/duration),
                0);
            tick += Time.deltaTime;
            yield return null;
        }
        this.transform.position = new Vector3(0f, 0f, depth);
        this.transform.rotation = Quaternion.Euler(paths[1].x, paths[1].y, 0f);
        yield return null;
        this.isFront = !this.isFront;
        tick = 0;
        while (tick <= duration) {
            this.transform.position = new Vector3(0f, 0f, EasingFunction.EaseInOutSine(depth, 0, tick/duration));
            this.transform.rotation = Quaternion.Euler(
                EasingFunction.EaseOutSine(paths[1].x, paths[2].x, tick/duration),
                EasingFunction.EaseOutSine(paths[1].y, paths[2].y, tick/duration),
                0f);
            tick += Time.deltaTime;
            yield return null;
        }
        this.transform.position = new Vector3(0f, 0f, 0f);
        this.transform.rotation = Quaternion.Euler(paths[2].x, paths[2].y, 0f);
    }


    public void SetCard(Card card)
    {
        var decoPlaneMats = new List<Material>();
        this.decoPlaneObj.GetComponent<MeshRenderer>().GetMaterials(decoPlaneMats);
        decoPlaneMats[0].SetTexture("_DecoLeftTopTex", this.LoadTexture(string.Format("CARDS/V{0}/FRAMES/{1}/1", card.version, card.leftTopNo)));
        decoPlaneMats[0].SetTexture("_DecoRightTopTex", this.LoadTexture(string.Format("CARDS/V{0}/FRAMES/{1}/2", card.version, card.rightTopNo)));
        decoPlaneMats[0].SetTexture("_DecoLeftBottomTex", this.LoadTexture(string.Format("CARDS/V{0}/FRAMES/{1}/3", card.version, card.leftBottomNo)));
        decoPlaneMats[0].SetTexture("_DecoRightBottomTex", this.LoadTexture(string.Format("CARDS/V{0}/FRAMES/{1}/4", card.version, card.rightBottomNo)));

        var frontPlaneMats = new List<Material>();
        this.frontPlaneObj.GetComponent<MeshRenderer>().GetMaterials(frontPlaneMats);
        frontPlaneMats[0].SetTexture("_DecoTex", this.LoadTexture(string.Format("CARDS/V{0}/FRAMES/{1}/5", card.version, card.decoFrameNo)));
        frontPlaneMats[0].SetTexture("_FrameTex", this.LoadTexture(string.Format("CARDS/V{0}/FRAMES/{1}/6", card.version, card.frameNo)));

        // card.portraitNo
        // card.effectNo
        // card.backgroundNo
        // card.backboardNo

        // 뒷판 메시지 할당
        this.message.text = card.message;
        this.createdAt.text = card.createdAt;
        this.editionNumber.text = card.editionNumber;
    }

    /////////////  PRIVATE FUNCTION  /////////////

    private Texture2D LoadTexture(string path)
    {
        Texture2D tex = Resources.Load<Texture2D>(path);
        return tex ?? Texture2D.blackTexture;
    }

    private float Linear(float start, float end, float value)
    {
        return start + (end - start) * value;
    }

}
