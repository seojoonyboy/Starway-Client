using EnhancedUI.EnhancedScroller;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public delegate void SelectedDelegate(EnhancedScrollerCellView cellView);
public class MusicCellView : EnhancedScrollerCellView
{

    //[SerializeField] private RawImage image;
    //[SerializeField] private TextMeshProUGUI musicLevel;
    [SerializeField] private TextMeshProUGUI musicTitle;
    [SerializeField] private TextMeshProUGUI clearRank;
    [SerializeField] private Image mv;
    [SerializeField] private Image Favorites;
    [SerializeField] private TextMeshProUGUI score;
    [SerializeField] private Image[] clearDifficulty;
    [SerializeField] private GameObject selectSong;

    [SerializeField] private Color selectedColor;
    [SerializeField] private Color unSelectedColor;
    //[SerializeField] private Image selectionPanel;    

    private SelectMusic.Params param;
    private LayoutElement layoutElement;
    private int dataIndex;
    public int DataIndex => this.dataIndex;

    public const float MUSIC_CELL_RAISE_HEIGHT = 200.0f;
    public const float MUSIC_CELL_HEIGHT = 150.0f;

    public SelectedDelegate selected;

    // Start is called before the first frame update
    void Start()
    {
        layoutElement = this.gameObject.GetComponent<LayoutElement>();
    }
      
    public void SetData(SelectMusic.Params data, int di)
    {
        //if (this.param != null) this.param.selectedChanged -= SelectedChanged;

        this.param = data;

        //this.dataIndex = di;

        //this.RefreshCellView();        

        //this.param.selectedChanged -= SelectedChanged;
        //this.param.selectedChanged += SelectedChanged;

        //SelectedChanged(data.Selected);
    }


    public override void RefreshCellView()
    {
        //this.musicLevel.text = param.levelToDiff[SelectMusic.instance.SelectedDiffIndex].level.ToString();
        this.musicTitle.text = param.title;
        //this.image.texture = param.image;
    }

    private void SelectedChanged(bool select)
    {
        // EnhancedScroll Height 초기화 여부
        this.isMusicHeightCheck = true;
        //this.selectionPanel.color = (select ? this.selectedColor : this.unSelectedColor);

        // 셀 크기 증가
        if (this.layoutElement != null)
        {
            this.layoutElement.minHeight = select
                ? MUSIC_CELL_RAISE_HEIGHT
                : MUSIC_CELL_HEIGHT;
        }
    }

    public void OnSelected()
    {
        if (this.selected != null)
        {
            SelectMusic.instance.MusicList = param;            
        }
        this.selected(this);
    }

}
