using com.snowballs.SWHJ.presenter;
using UnityEngine;

public class LogViewerController : MonoBehaviour
{
    [SerializeField] private GameObject logViewerPref;

    void Start()
    {
#if ENABLE_SELECT_SERVER
        var isLiveServer = GameScene.Instance.NetworkManager.GetAccessInfoURL
            .ToLower().Contains("live");
        if (!isLiveServer)
        {
            GameObject logViewer = Instantiate(this.logViewerPref);
            logViewer.name = "LogViewer";
        }
#endif
    }
}
