using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json.Linq;

namespace Artistar.Puzzle.Core
{
    public class UndoManager
    {
        // for singleton
        private static UndoManager _singleton = null;
        public static UndoManager singleton { get {
            if (null == UndoManager._singleton)
                UndoManager._singleton = new UndoManager();
            return UndoManager._singleton;
        }}

        List<JObject> undos = new List<JObject>();
        List<JObject> redos = new List<JObject>();

        private UndoManager() {}

        public void Snap() 
        {
            JObject snap = Stage.singleton.ToJObject();
            undos.Add(snap);
            redos.Clear();
        }

        public void Clear()
        {
            undos.Clear();
            redos.Clear();
        }

        public JObject Undo()
        {
            if (0 < this.undos.Count) {
                JObject currentSnap = Stage.singleton.ToJObject();
                this.redos.Add(currentSnap);
                JObject prevSnap = this.undos[this.undos.Count-1];
                this.undos.RemoveAt(this.undos.Count-1);
                Stage.singleton.Clear();
                Stage.singleton.FromJObject(prevSnap);
                return prevSnap;
            } else
                return null;
        }

        public JObject Redo()
        {
            if (0 < this.redos.Count) {
                JObject currentSnap = Stage.singleton.ToJObject();
                this.undos.Add(currentSnap);
                JObject nextSnap = this.redos[this.redos.Count-1];
                this.redos.RemoveAt(this.redos.Count-1);
                Stage.singleton.Clear();
                Stage.singleton.FromJObject(nextSnap);
                return nextSnap;
            } else
                return null;
        }
        
        public bool CanUndo()
        {
            return 0 < undos.Count;
        }

        public bool CanRedo()
        {
            return 0 < redos.Count;
        }
    }
}
