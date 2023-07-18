using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Newtonsoft.Json.Linq;

using Artistar.Puzzle.Core;
using Cysharp.Threading.Tasks;

public class AutoplayController : BaseController
{
    public Text dashboardObject;
    public Text dashboard2Object;
    public Text dashboard3Object;
    public InputField datapathField;
    public Text datapathObject;
    public Text undoObject;
    public Button undoButtonObject;
    public Text redoObject;
    public Button redoButtonObject;

    public Button reloadObject;
    public Text reloadTextObject;

    public SpriteRenderer skillPointSpriteRenderer;
    public SpriteRenderer thumbnailSpriteRenderer;
    public SpriteRenderer thumbnailSpriteRendererBackWhiteboard;

    // public Toggle isAutoPlay;

    private int autoplayMaxCount = 10;
    private List<int> autoplayTurns = new List<int>();

    private Image prevButtonImage = null;

    [HideInInspector]
    public bool isAutoplaying = false;

    private bool isInitilized = false;
    private Text[] RecentFiles = new Text[6*9];
    private string stageName;
    private DateTime lastWriteTime;
    private bool oldIsIdling;

    private void Start()
    {
        // 프레임 레이트를 설정한다.
        Application.targetFrameRate = 60;

        // StageController에 델리게이트 설정한다.
        BaseController.stageController.delegateAutoplay = this.NextTrun;
        BaseController.stageController.delegateUpdateDashboard = this.UpdateDashboard;
        BaseController.stageController.delegateClearStage = this.ClearStage;
        BaseController.stageController.delegateUpdateSeconds = this.UpdateSeconds;
        BaseController.stageController.delegateCalcScore = this.CalcScore;
        BaseController.stageController.delegateTimeout = this.UpdateTimeout;

        this.Init();
        this.LoadStage();

        // 버튼 색상을 넣어준다.
        Text currentText = null;
        if (this.stageName != "") {
            foreach (var text in this.RecentFiles) {
                if (this.stageName == text.text) {
                    currentText = text;
                    break;
                }
            }
            if (null != currentText) {
                Image image = currentText.gameObject.GetComponentInParent<Image>();
                if (null != image)
                    this.paintButtonColor(image);
            }
        }

        oldIsIdling = stageController.isIdling;
        this.SetReloadState(this.oldIsIdling);
    }

    private void Update()
    {
        bool isIdling = stageController.isIdling;
        if (this.oldIsIdling != isIdling) {
            this.SetReloadState(isIdling);
            this.oldIsIdling = isIdling;

            if (this.oldIsIdling) {
                this.undoObject.color = UndoManager.singleton.CanUndo() ?
                    new Color(0.196f, 0.196f, 0.196f)
                    :
                    new Color(0.784f, 0.784f, 0.784f);
                this.redoObject.color = UndoManager.singleton.CanRedo() ?
                    new Color(0.196f, 0.196f, 0.196f)
                    :
                    new Color(0.784f, 0.784f, 0.784f);
                this.undoButtonObject.enabled = UndoManager.singleton.CanUndo();
                this.redoButtonObject.enabled = UndoManager.singleton.CanRedo();
            } else {
                this.undoObject.color = new Color(0.784f, 0.784f, 0.784f);
                this.redoObject.color = new Color(0.784f, 0.784f, 0.784f);
                this.undoButtonObject.enabled = false;
                this.redoButtonObject.enabled = false;
            }
        }
    }

    private void SetReloadState(bool isIdling)
    {
        if (isIdling) {
            this.reloadObject.enabled = true;
            this.reloadTextObject.color = new Color(50f/255f, 50f/255f, 50f/255f);
        } else {
            this.reloadObject.enabled = false;
            this.reloadTextObject.color = new Color(180f/255f, 180f/255f, 180f/255f);
        }
    }

    ////////////////// BUTTON CLICK //////////////////

    public void OnClickRELOAD()
    {
        this.dashboard2Object.text = "----";
        this.autoplayTurns.Clear();
        this.LoadStage();
    }

    public void OnClickLOG()
    {
        JObject obj = this.stage.ToJObject();
        string filePath =
            this.datapathField.text + "/" +
            this.stageName +
            DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".log";
        File.WriteAllText(filePath, obj.ToString(), System.Text.Encoding.UTF8);
        // 하단에 메시지를 넣고
        this.datapathObject.text = "SAVE LOG : " + filePath;
        this.datapathObject.color = new Color(0f,1f,0f);
    }

    public void OnClickButton(Text text)
    {
        for (int i = 0; i < this.transform.childCount; i++)
            Destroy(transform.GetChild(i).gameObject);
        this.stage.Clear();
        this.stageName = text.text;
        this.SavePrefs();
        this.LoadStage();
        // 버튼 색상을 넣어준다.
        Image image = text.gameObject.GetComponentInParent<Image>();
        if (null != image)
            this.paintButtonColor(image);
    }

    public void OnClickAutoplay()
    {
        this.isAutoplaying = !this.isAutoplaying;
        if (this.isAutoplaying) {
            this.OnClickRELOAD();
        }
        // this.SavePrefs();
    }

    public void OnClickUNDO()
    {
        // this.isAutoPlay.isOn = false;
        BaseController.stageController.gameObject.SendMessage("Undo");
    }

    public void OnClickREDO()
    {
        // this.isAutoPlay.isOn = false;
        BaseController.stageController.gameObject.SendMessage("Redo");
    }

    public void OnChangeTextfield()
    {
        this.OnApplicationFocus(true);
        this.SavePrefs();
    }

    ////////////////// PRIVATE METHODS //////////////////

    private void paintButtonColor(Image image)
    {
        if (null != this.prevButtonImage)
            this.prevButtonImage.color = new Color(1f,1f,1f,1f);
        image.color = new Color(88f/255f, 1f, 142f/255f, 1f);
        this.prevButtonImage = image;
    }

    private void Init()
    {
        if (false == this.isInitilized) {
            // 54개의 Text UI를 얻는다.
            if (null == this.RecentFiles[0]) {
                // Debug.Log("INIT RecentFiles");
                GameObject root = GameObject.Find("UI").transform.Find("STAGES").gameObject;
                for (int i=0; i<this.RecentFiles.Length ;i++) {
                    string caption = i.ToString("D3");
                    this.RecentFiles[i] = root.transform.Find(caption).Find(caption).gameObject.GetComponent<Text>();
                }
            }
            this.LoadPrefs();
            this.isInitilized = true;
        }
    }

    private void LoadPrefs()
    {
        if (PlayerPrefs.HasKey("StagePath"))
            this.datapathField.text = PlayerPrefs.GetString("StagePath");
        else {
            string stagePath = Application.persistentDataPath;
            this.datapathField.text = stagePath;
            PlayerPrefs.SetString("StagePath", stagePath);
        }
        if (PlayerPrefs.HasKey("StageName"))
            this.stageName = PlayerPrefs.GetString("StageName");
        else {
            this.stageName = "000";
            PlayerPrefs.SetString("StageName", this.stageName);
        }
        // if (PlayerPrefs.HasKey("IsAutoplay"))
        //     this.isAutoPlay.isOn = 1 == PlayerPrefs.GetInt("IsAutoplay");
        // else {
        //     this.isAutoPlay.isOn = true;
        //     PlayerPrefs.SetInt("IsAutoplay", 1);
        // }
    }

    private void SavePrefs()
    {
        PlayerPrefs.SetString("StageName", this.stageName);
        PlayerPrefs.SetString("StagePath", this.datapathField.text);
        // PlayerPrefs.SetInt("IsAutoplay", this.isAutoPlay.isOn ? 1 : 0);
    }

    private void NextTrun(StageController stageController)
    {
        Cell _FindRealCell(Cell cell) {
            return this.stage.cells[cell.row, cell.col];
        }
        Hint hint = new Hint(this.stage);
        hint.Calc();
        // 매칭이 하나도 없는 경우 새로 정렬한다.
        if (0 == hint.hints.Count) {
            // 재배치하고
            hint.Refresh();
            List<SwapBlock> swapCells = hint.swaps;
            if (null != swapCells)
                foreach (SwapBlock swap in swapCells) {
                    Cell cell = this.stage.cells[swap.cell.row, swap.cell.col];
                    Block beforeBlock = cell.block;
                    cell.block = swap.afterBlock;
                    BaseController.stageController.FindBlockController(beforeBlock).SwapNewBlock(swap.afterBlock);
                }
        }
        // 첫번 째 결과를 가져오고
        HintResult hr = hint.hints[0];
        if (HintType.TouchSpecial == hr.type) {
            Cell fromCell = _FindRealCell(hr.from);
            // 한 개의 블럭을 터치하라는 힌트의 경우
            BaseController.stageController.SwapBlocks(new Cell[1] { fromCell }).Forget();
            //BaseController.stageController.StartCoroutine(BaseController.stageController.SwapBlocks(new Cell[1] { fromCell }));
        } else if (HintType.MoveNormal == hr.type) {
            // 노말 블럭을 이동하는 힌트의 경우
            Cell fromCell = _FindRealCell(hr.from);
            Cell toCell = _FindRealCell(hr.to);
            BaseController.stageController.SwapBlocks(new Cell[2] { fromCell, toCell }).Forget();
            //BaseController.stageController.StartCoroutine(BaseController.stageController.SwapBlocks(new Cell[2] { fromCell, toCell }));
        }
        hint = null;
    }

    private void LoadStage()
    {
        string filePath = this.datapathField.text + "/" + this.stageName + ".json";
        // Debug.Log("LoadStage " + filePath);
        this.datapathObject.text = filePath;
        string json;
        FileInfo info = new FileInfo(filePath);
        if (info.Exists) {
            StreamReader reader = new StreamReader(filePath);
            json = reader.ReadToEnd();
            reader.Close();
            this.datapathObject.color = new Color(0f,0f,0f);
        } else {
            this.datapathObject.color = new Color(1f,0f,0f);
            return;
        }
        DateTime lastWriteTime = info.LastWriteTime;
        try {
            JObject obj = JObject.Parse(json);
            // for UndoManager
            UndoManager.singleton.Clear();
            // 초기화 순서 중요함
            BaseController.stageController.LoadStage(obj);
            this.lastWriteTime = lastWriteTime;
        } catch (Exception e) {
            Debug.Log(e.ToString());
            this.datapathObject.text = e.ToString();
            this.datapathObject.color = new Color(1f,0f,0f);
        }
    }

    private void UpdateDashboard(StageController controller)
    {
        if (this.stage.mode == Mode.Normal) {
            // 일반 모드
            string clears = "";
            foreach (Clear c in this.stage.clears)
                if (ClearType.None != c.type && c.type != ClearType.TimeAttack)
                    clears += ", " + c.type.ToString() + " " + c.remain;
            this.dashboardObject.text =
                BaseController.stageController.isAutoplaying
                ?
                    "[" + this.stage.mode + "] " +
                    this.stage.remainTurn.ToString() + "/" +
                    this.stage.totalTurn.ToString() +
                    clears
                :
                    "[" + this.stage.mode + "] " +
                    this.stage.remainTurn.ToString() +
                    clears;
        } else if (this.stage.mode == Mode.TimeAttack) {
            int lastSeconds = Math.Min((int)this.stage.lastSeconds, this.stage.totalClearTime);
            // 타임어텍 모드
            this.dashboardObject.text =
                "[" + this.stage.mode + "] " +
                "SEC:" +
                lastSeconds.ToString() + "/" +
                this.stage.totalClearTime.ToString() +
                " SCO:" +
                this.stage.score.ToString();
        } else {
            // 일반+플레이타임 모드
            string clears = "";
            foreach (Clear c in this.stage.clears)
                if (ClearType.None != c.type && c.type != ClearType.TimeAttack)
                    clears += ", " + c.type.ToString() + " " + c.remain;
            this.dashboardObject.text =
                "[" + this.stage.mode + "] " +
                this.stage.remainTurn.ToString() + "/" +
                this.stage.totalTurn.ToString() +
                clears +
                " - SEC:" + (int)this.stage.lastSeconds +
                " SCO:" + this.stage.score.ToString();
        }

        if (this.stage.mode == Mode.TimeAttack) {
            if (this.stage.lastSeconds < this.stage.totalClearTime)
                this.dashboardObject.color = new Color(1f,1f,1f);
            else
                this.dashboardObject.color = new Color(0f,1f,0f);
        } else {
            if (this.stage.turn < this.stage.totalTurn) {
                if (this.stage.IsCleared)
                    this.dashboardObject.color = new Color(0f,1f,0f);
                else
                    this.dashboardObject.color = new Color(1f,1f,1f);
            } else
                this.dashboardObject.color = new Color(1f,0f,0f);
        }

        this.UpdateSkillPoint();
    }

    static double standardDeviation(IEnumerable<int> sequence)
    {
        double result = 0;
        if (sequence.Any()) {
            double average = sequence.Average();
            double sum = sequence.Sum(d => Math.Pow(d - average, 2));
            result = Math.Sqrt((sum) / sequence.Count());
        }
        return result;
    }

    private void ClearStage(StageController controller)
    {
        // Debug.Log("CLEAR STAGE " + this.stage.turn.ToString());
        this.autoplayTurns.Add(this.stage.turn);
        string turnsStr = "";
        int count = this.autoplayTurns.Count;
        float average = 0f;
        if (0 < count) {
            // 평균을 구하고
            int total = 0;
            foreach (var turn in this.autoplayTurns) {
                total += turn;
                turnsStr += (string.IsNullOrEmpty(turnsStr) ? "" : "/") + turn.ToString();
            }
            average = (float)total / (float)this.autoplayTurns.Count;
        }
        double standardDeviation = AutoplayController.standardDeviation(this.autoplayTurns);
        this.dashboard2Object.text =
            "TURNS " + turnsStr + "   " +
            string.Format("{0:F1}", average) + "/" +
            string.Format("{0:F1}", standardDeviation) + "/" +
            count.ToString();
        // 스테이지 다시 시작
        // if (count < this.autoplayMaxCount)
        //     this.LoadStage();
        this.isAutoplaying = false;
    }

    private void OnApplicationFocus(bool focused)
	{
        if (focused) {
            // 초가화 안되어 있다면 진행을(최초 실행될 때 Start() 보다 먼저 호출되므로...
            this.Init();
            if (null == this.RecentFiles[0]) {
                GameObject root = GameObject.Find("UI").transform.Find("STAGES").gameObject;
                for (int i=0; i<this.RecentFiles.Length ;i++) {
                    string caption = i.ToString("D3");
                    this.RecentFiles[i] = root.transform.Find(caption).Find(caption).gameObject.GetComponent<Text>();
                }
            }
            List<FileInfo> files = new List<FileInfo>();
            string folderName = this.datapathField.text + "/";
            DirectoryInfo di = new DirectoryInfo(folderName);
            foreach (FileInfo file in di.GetFiles()) {
                if (file.Extension.ToLower().CompareTo(".json") == 0) {
                    // string fileNameOnly = file.Name.Substring(0, file.Name.Length - 5);
                    // string fullFileName = file.FullName;
                    // Debug.Log(fileNameOnly + file.LastWriteTime.ToString());
                    files.Add(file);
                }
            }
            // 최근수정날짜 내림순으로 정렬하고
            files.Sort(delegate (FileInfo a, FileInfo b) {
                return -a.LastWriteTime.CompareTo(b.LastWriteTime);
            });
            int count = Math.Min(this.RecentFiles.Length, files.Count);
            for (int i = 0; i<count; i++) {
                string fileNameOnly = files[i].Name.Substring(0, files[i].Name.Length - 5);
                this.RecentFiles[i].text = fileNameOnly;
                // Debug.Log(fileNameOnly);
            }
            for (int i = count; i<this.RecentFiles.Length; i++)
                this.RecentFiles[i].text = "";
	    }
    }


    private void UpdateSkillPoint()
    {
        float ratio = Math.Max(0f, Math.Min(1f, (float)this.stage.skillFever / (float)(0 != this.stage.skillFeverMax ? this.stage.skillFeverMax : 400)));
        this.skillPointSpriteRenderer.size = new Vector2(0.12f + ratio * 10f, 0.12f);
        this.skillPointSpriteRenderer.gameObject.transform.localPosition = new Vector3( -1f * (500f - ratio * 500f), 0, 0);
        this.dashboard3Object.text = this.stage.skillFever.ToString() + " / " + this.stage.skillFeverMax.ToString();
    }

    private void UpdateSeconds(StageController controller)
    {
        this.UpdateDashboard(controller);
    }

    // Mode 1용 타임아웃 콜백
    private void UpdateTimeout(StageController controller)
    {
        Debug.Log("TIMEOUT");
    }

    private void CalcScore(StageController controller, double basicScore)
    {
        // TODO: 여기에 보유카드 등의 유무 등에 다라 기본 점수에 가산점을 부여해야 한다.
        this.stage.score += basicScore;
    }

    public void OnClickIMG()
    {
        if (null != this.thumbnailSpriteRenderer) {
            if (false == this.thumbnailSpriteRenderer.enabled) {
                // 입력 파라메터
                string rootPath = "Blocks/55/";
                string backgroundImage = "background_9x11.png";
                string stageFilePath = Path.Combine(this.datapathField.text, this.stageName + ".json");
                // 썸네일을 만들어 스프라이트에 할당한다.
                StageThumbnail thumbnail = new StageThumbnail(rootPath, backgroundImage);

                var watch = new System.Diagnostics.Stopwatch();
                Texture2D texture = null;

                watch.Start();
                try {
                    texture = thumbnail.Make(stageFilePath);
                } catch (Exception e) {
                    Debug.LogError(e.ToString());
                } finally {
                    watch.Stop();
                }
                Debug.Log("Generated Thumbnail Time: " + watch.ElapsedMilliseconds + " ms");

                if (null != texture) {
                    Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
                    this.thumbnailSpriteRenderer.enabled = true;
                    this.thumbnailSpriteRendererBackWhiteboard.enabled = true;
                    this.thumbnailSpriteRenderer.sprite = sprite;
                }
            } else {
                this.thumbnailSpriteRenderer.sprite = null;
                this.thumbnailSpriteRenderer.enabled = false;
                this.thumbnailSpriteRendererBackWhiteboard.enabled = false;
            }
        }
    }

}
