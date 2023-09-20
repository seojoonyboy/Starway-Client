using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace Snowballs.Client.Foundation.Tutorial
{
    public class TutorialContentLink : MonoBehaviour
    {
        [SerializedDictionary("Code", "Target GameObject")]
        public SerializedDictionary<string, GameObject> contentLink;

        public Camera mainCam;
    
        public GameObject GetTargetGameObject(string code)
        {
            if (contentLink.ContainsKey(code))
            {
                return contentLink[code];
            }
            return null;
        }
    }
}
