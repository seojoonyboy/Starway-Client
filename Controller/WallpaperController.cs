using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallpaperController : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        if ((float)Screen.width / (float)Screen.height < 1080f/1920f) {
            float ratio = (float)Screen.width / 1080f * 1920f;
            float scale = Screen.height / ratio;
            this.transform.localScale = new Vector3(scale * 100f, scale * 100f, 1f);
        } else {
            // float ratio = (float)Screen.height / 1920f * 1080f;
            // float scale = Screen.width / ratio;
            // this.transform.localScale = new Vector3(scale * 100f, scale * 100f, 1f);
        }
    }
}
