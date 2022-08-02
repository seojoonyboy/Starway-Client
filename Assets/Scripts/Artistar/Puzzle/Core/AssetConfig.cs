using System;
using System.Collections.Generic;
using UnityEngine.Assertions;
using Newtonsoft.Json.Linq;

namespace Artistar.Puzzle.Core
{
    // 스테이지의 설명하고 동작하는 기능을 담고 있는 클래스이다.
    public class AssetConfig : Base
    {
        public List<string> deleteFiles = new List<string>();
        public bool isFullAsset = false;

        public override void FromJObject(JObject obj)
        {
            JArray deleteFiles = obj["deleteFiles"] as JArray;
            if (null != deleteFiles) {
                foreach (var o in deleteFiles.Children()) {
                    string file = o.Value<string>().ToString();
                    this.deleteFiles.Add(file);
                }
            }
            this.isFullAsset = (bool)obj["isFullAsset"];
        }
    }
}