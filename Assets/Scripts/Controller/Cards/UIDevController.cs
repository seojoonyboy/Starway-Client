using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIDevController : MonoBehaviour
{
    public GameObject panelObj;
    public CardController cardController;

    public Toggle toggleAutoFlip;
    public Toggle toggleLT;
    public Toggle toggleRT;
    public Toggle toggleLB;
    public Toggle toggleRB;
    public Toggle toggleDE;
    public Toggle toggleFR;

    private bool isOpenedPanel = true;
    private Card card = new Card();

    void Start()
    {
        panelObj.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 60);
        this.OnClickFrame(1);
    }

    public void OnClickOpenAndClose()
    {
        StartCoroutine(this.OpenAndClosePanel(!this.isOpenedPanel));
    }

    public void OnClickFrame(int no)
    {
        if (this.toggleLT.isOn)
            this.card.leftTopNo = (uint)no;
        if (this.toggleRT.isOn)
            this.card.rightTopNo = (uint)no;
        if (this.toggleLB.isOn)
            this.card.leftBottomNo = (uint)no;
        if (this.toggleRB.isOn)
            this.card.rightBottomNo = (uint)no;
        if (this.toggleDE.isOn)
            this.card.decoFrameNo = (uint)no;
        if (this.toggleFR.isOn)
            this.card.frameNo = (uint)no;
        this.card.portraitNo = 1;
        this.card.effectNo = 1;
        this.card.backgroundNo = 1;
        this.card.backboardNo = 1;

        this.card.message = "사랑해요 아리스 !";
        this.card.createdAt = "22.05.04";
        this.card.editionNumber = "고유번호 A10010054";

        // Debug.Log("FRAME = " + no);
        this.cardController.SetCard(card);

        if (this.toggleAutoFlip.isOn)
            this.OnClickOpenAndClose();
    }

    /////////////  PRIVATE FUNCTION  /////////////

    private IEnumerator OpenAndClosePanel(bool isOpen)
    {
        this.isOpenedPanel = isOpen;
        RectTransform rect = panelObj.GetComponent<RectTransform>();

        const float duration = 0.2f;
        float start = rect.anchoredPosition.y;// isOpen ? 60 : 960;
        float end = isOpen ? 440 : 60; //960 : 60;
        float tick = 0;
        while (tick < duration) {
            rect.anchoredPosition = new Vector2(0, EasingFunction.EaseInOutSine(start, end, tick/duration));
            tick += Time.deltaTime;
            yield return null;
        }
        rect.anchoredPosition = new Vector2(0, end);
    }
}
