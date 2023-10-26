using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace Snowballs.Client.View
{
    public class CardLargeView : CardView
    {
        new public class Params : CardView.Params
        {
            public WWWFile.DownloadPath effectPath;
            public List<WWWFile.DownloadPath> texturePaths;
        }

        protected override void OnRefresh()
        {
            var param = (Params)this.paramBuffer;

            base.OnRefresh();
        }
    }
}

