using com.snowballs.SWHJ.client.view;
using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;
using Profile = ProfilePopup;
public class ProfilePopup : Popup, IEnhancedScrollerDelegate
{
    public static ProfilePopup instance;
    
    private const int numberOfCellsPerRow = 4;
    
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("로비 -> 프로필클릭 -> 내정보창에서 프로필 밑에 버튼 클릭 // 프로필 관리 팝업입니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("ProfileCellView,ProfileSlot을 사용합니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    
    [Header("Icon")]
    [SerializeField] private GameObject filterCheck;
    [SerializeField] private GameObject filterPlus;
    [SerializeField] private GameObject shadowImage;

    [Header("EnhancedScroll")]
    [SerializeField] private EnhancedScroller scroller;
    public EnhancedScroller Scroller => this.scroller;

    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;

    [SerializeField] private int screenCount;
    [SerializeField] private double screenMaxCount;

    public enum EVENT
    {
        ClickFilter,
    }
    public override void OnOpen()
    {
        instance = this;

        this.scroller.Delegate = this;

        base.OnOpen();
        StartCoroutine(WaitEnhancedScroll());
    }
    private IEnumerator WaitEnhancedScroll()
    {
        // EnhancedScroller이 만들어 지고 나서 EndDataIndex를 가져오기 위해
        yield return null;
        this.screenCount = (this.scroller.EndDataIndex+1) * Profile.numberOfCellsPerRow;
        this.screenMaxCount = System.Math.Truncate(this.scroller.ScrollRectSize / 180) * Profile.numberOfCellsPerRow;
        SetShadow(ProfileAssist.instance.data);
    }
    public int GetNumberOfCells(EnhancedScroller scroller) => Mathf.CeilToInt(ProfileAssist.instance.data.Count / (float)Profile.numberOfCellsPerRow);

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        const float cellHeight = 140.0f;
        return cellHeight;
    }
    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        var cellView = scroller.GetCellView(cellViewPrefab) as ProfileCellView;

        var di = dataIndex * Profile.numberOfCellsPerRow;

        cellView!.name = "Cell " + (di).ToString() + " to " + ((di) + Profile.numberOfCellsPerRow - 1).ToString();

        cellView.SetData(ProfileAssist.instance.data, di);

        return cellView;
    }
    public void OpenProfileFilter(GameObject go) => this.DoEvent(EVENT.ClickFilter, go);

    public void SetFilter(ProfileAssist.ProfileSortType state)
    {
        switch (state)
        {
            case ProfileAssist.ProfileSortType.ProfileNone:
                this.filterPlus.SetActive(true);
                this.filterCheck.SetActive(false);
                break;
            case ProfileAssist.ProfileSortType.ProfileGet:
            case ProfileAssist.ProfileSortType.ProfileNotGet:
            default:
                this.filterPlus.SetActive(false);
                this.filterCheck.SetActive(true);
                break;
        }
    }
    public void SetShadow(List<ProfileAssist.Params> info)
    {
        this.shadowImage.SetActive(info.Count > this.screenCount && (screenCount > this.screenMaxCount));
    }
}