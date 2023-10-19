using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace Snowballs.Client.Foundation.Tutorial
{
    public class TutorialContentLink : MonoBehaviour
    {
        [SerializedDictionary("Code", "Target GameObject")]
        public SerializedDictionary<int, GameObject> contentLink;

        public Camera mainCam;
    
        public GameObject GetTargetGameObject(int code)
        {
            if (contentLink.ContainsKey(code))
            {
                return contentLink[code];
            }
            return null;
        }

        public void AddRuntimeTarget(int code, GameObject targetObj)
        {
            if (!contentLink.ContainsKey(code))
            {
                this.contentLink.Add(code, targetObj);
            }
        }
    }
}
