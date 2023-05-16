using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using Newtonsoft.Json.Linq;

using Artistar.Puzzle.Core;

public class WorkerController : BaseController
{
    public Text dashboardObject;
    public InputField datapathField;
    public Text datapathObject;
    public Text undoObject;
    public Button undoButtonObject;
    public Text redoObject;
    public Button redoButtonObject;

    // 스테이지 클릭 정보
    private string stageNumber;
    private DateTime lastWriteTime;

    // Start is called before the first frame update
    void Start()
    {
        // 프레임 레이트를 설정한다.
        Application.targetFrameRate = 60;

        stageController.delegateUpdateDashboard = this.UpdateDashboard;

        if (PlayerPrefs.HasKey("StagePath")) {
            this.datapathField.text = PlayerPrefs.GetString("StagePath");
        } else {
            string stagePath = Application.persistentDataPath;
            this.datapathField.text = stagePath;
            PlayerPrefs.SetString("StagePath", stagePath);
        }
        if (PlayerPrefs.HasKey("StageNumber"))
            this.stageNumber = PlayerPrefs.GetString("StageNumber");
        else {
            this.stageNumber = "000";
            PlayerPrefs.SetString("StageNumber", this.stageNumber);
        }

        this.LoadStage();
    }

    public void LoadStage()
    {
        this.datapathObject.text = this.datapathField.text + "/" + this.stageNumber + ".json";

        string json;
        DateTime lastWriteTime = DateTime.Now;

#if UNITY_EDITOR
        string filePath = this.datapathField.text + "/" + this.stageNumber + ".json";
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
        lastWriteTime = info.LastWriteTime;
#else 
        json = Resources.Load<TextAsset>("TestStage/" + this.stageNumber).text;
        this.datapathField.enabled = false;
#endif

        try {
            JObject obj = JObject.Parse(json);
            // for UndoManager
            UndoManager.singleton.Clear();
            // 초기화 순서 중요함
            this.LoadStage(obj);
            this.lastWriteTime = lastWriteTime;
        } catch (Exception e) {
            Debug.Log(e.ToString());
            this.datapathObject.text = e.ToString();
            this.datapathObject.color = new Color(1f,0f,0f);
        }
    }

    public void LoadStage(JObject obj)
    {
        BaseController.stageController.LoadStage(obj);
    }

    // 화면에 포커스가 잡히면 json 파일변경 검사해서 리로드 한다.
    private void OnApplicationFocus(bool focused)
	{
        if (focused) {
            string filePath = this.datapathField.text + "/" + this.stageNumber + ".json";
            FileInfo info = new FileInfo(filePath);
            if (info.Exists && this.lastWriteTime != info.LastWriteTime) {
                this.LoadStage();
            }
        }
	}

    public void OnClickRELOAD()
    {
        this.LoadStage();
    }

    public void OnClickMATCHANDGRAVITY()
    {
        BaseController.stageController.MatchAndGravity().Forget();
        //StartCoroutine(BaseController.stageController.MatchAndGravity());
    }

    public void OnClickLOG()
    {
        JObject obj = this.stage.ToJObject();
        Debug.Log(obj.ToString());
    }

    public void OnClickSTAGE(string stageNumber)
    {
        for (int i = 0; i < this.transform.childCount; i++)
            Destroy(transform.GetChild(i).gameObject);
        this.stage.Clear();
        this.stageNumber = stageNumber;
        PlayerPrefs.SetString("StageNumber", this.stageNumber);
        PlayerPrefs.SetString("StagePath", this.datapathField.text);
        this.LoadStage();
    }

    public void OnClickUNDO()
    {
        BaseController.stageController.gameObject.SendMessage("Undo");
    }

    public void OnClickREDO()
    {
        BaseController.stageController.gameObject.SendMessage("Redo");
    }

    private void UpdateDashboard(StageController controller)
    {
        // 클리어 조건을 화면에 셋팅한다.
        string clears = "";
        foreach (Clear c in this.stage.clears)
            clears += ", " + c.type.ToString() + " " + c.remain;
        this.dashboardObject.text =
            stageController.isAutoplaying
            ?
                "STAGE " + this.stage.turn.ToString() + 
                clears
            :
                "STAGE " + this.stageNumber + " - " +
                this.stage.remainTurn.ToString() + 
                clears;

        if (this.stage.turn < this.stage.totalTurn) {
            if (this.stage.IsCleared)
                this.dashboardObject.color = new Color(0f,1f,0f);
            else
                this.dashboardObject.color = new Color(1f,1f,1f);
        }
        else this.dashboardObject.color = new Color(1f,0f,0f);
            

        // Undo & Redo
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
    }
}
