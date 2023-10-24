using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Snowballs.Client.Ext.Event;
using Snowballs.Client.Foundation;
using Snowballs.Client.Model;
using UnityEngine;

namespace Snowballs.Client.Controller.Etc
{
    public class RedDotRecorder : MonoBehaviour
    {
        private static RedDotRecorder _instance = null;
        public static RedDotRecorder Instance => _instance;
        private bool isOpened = false;

        private SBTree<string> record;

        private void Awake()
        {
            _instance = this;
        }

        private void OnDisable()
        {
            _instance = null;
        }

        public bool IsRedDotExist(string[] _args)
        {
            if (this.record == null) return false;
            if (this.record.Root == null) return false;

            if (_args == null) return false;
            if (_args.Length == 0) return false;
            
            string[] args = _args;
            for (int i = 0; i < args.Length; i++)
            {
                args[i] = args[i].ToLower();
            }
            
            if (args.Length == 1)
            {
                return this.record.Root.Children.Exists(x => x.Data == args[0]);
            }
            else if (args.Length == 2)
            {
                var targetScene = this.record.Root.Children
                    .Find(x => x.Data == args[0]);
                if (targetScene == null) return false;

                if (args[1].Contains(":"))
                {
                    var split = args[1].Split(':');
                    var targetObjInScene = targetScene.Children
                        .Find(x => x.Data.Contains(split[1]));

                    return targetObjInScene != null;
                }
                else
                {
                    var targetObjInScene = targetScene.Children
                        .Find(x => x.Data.Contains(args[1]));
                    
                    return targetObjInScene != null;
                }
            }
            else
            {
                var targetScene = this.record.Root.Children
                    .Find(x => x.Data == args[0]);
                if (targetScene == null) return false;

                var targetObjInScene = targetScene.Children
                    .Find(x => x.Data == args[1]);

                if (targetObjInScene == null) return false;

                var targetReason = targetObjInScene.Children
                    .Find(x => x.Data == args[2]);

                return targetReason != null;
            }
        }

        public void LoadRedDotRecordFile(Action<bool> cb)
        {
            try
            {
                string redDotRecordFilePath = AssetPathController.PATH_REDOT_RECORD_FILE_PATH.ToString();

                if (!File.Exists(redDotRecordFilePath)) { WriteRedDotRecordFile(); }
                
                string jsonStr = File.ReadAllText(redDotRecordFilePath);
                this.record = JsonConvert.DeserializeObject<SBTree<string>>(jsonStr);
                this.isOpened = true;
                
                cb?.Invoke(true);
            }
            catch (Exception ex)
            {
                this.isOpened = false;
                cb?.Invoke(false);
            }
        }

        /// <summary>
        /// args 0 : Scene, args 1 : 해당 GameObject (종류), args 2 : 세부 발생 요인
        /// </summary>
        /// <param name="args"></param>
        public void AddRedDot(string[] _args)
        {
            if(_args.Length == 0) return;

            string[] args = _args;
            for (int i = 0; i < args.Length; i++)
            {
                args[i] = args[i].ToLower();
            }
            
            var targetScene = this.record.Root.Children.Find(x => x.Data == args[0]);
            if (args.Length == 1)
            {
                if (targetScene == null)
                {
                    SBTreeNode<string> newTreeNode = new SBTreeNode<string>(args[0]);
                    this.record.Root.AddChild(newTreeNode);
                }
                else
                {
                    //중복 추가 요청
                }
            }
            else if (args.Length == 2)
            {
                if (targetScene == null)
                {
                    SBTreeNode<string> newTreeNode = new SBTreeNode<string>(args[0]);
                    SBTreeNode<string> newChildTreeNode = new SBTreeNode<string>(args[1]);
                    
                    newTreeNode.AddChild(newChildTreeNode);
                    this.record.Root.AddChild(newTreeNode);
                }
                else
                {
                    var targetObjInScene = targetScene.Children
                        .Find(x => x.Data == args[1]);

                    if (targetObjInScene == null)
                    {
                        SBTreeNode<string> newChildTreeNode = new SBTreeNode<string>(args[1]);
                        targetScene.AddChild(newChildTreeNode);
                    }
                    else
                    {
                        //중복 추가 요청
                    }
                }
            }
            else
            {
                if (targetScene == null)
                {
                    SBTreeNode<string> newTreeNode = new SBTreeNode<string>(args[0]);
                    SBTreeNode<string> newChildTreeNode = new SBTreeNode<string>(args[1]);
                    SBTreeNode<string> newChildChildTreeNode = new SBTreeNode<string>(args[2]);

                    newChildTreeNode.AddChild(newChildChildTreeNode);
                    newTreeNode.AddChild(newChildTreeNode);
                    this.record.Root.AddChild(newTreeNode);
                }
                else
                {
                    var targetObjInScene = targetScene.Children
                        .Find(x => x.Data == args[1]);

                    if (targetObjInScene == null)
                    {
                        SBTreeNode<string> newChildTreeNode = new SBTreeNode<string>(args[1]);
                        SBTreeNode<string> newChildChildTreeNode = new SBTreeNode<string>(args[2]);

                        newChildTreeNode.AddChild(newChildChildTreeNode);
                        targetScene.AddChild(newChildTreeNode);
                    }
                    else
                    {
                        var targetReason = targetObjInScene.Children
                            .Find(x => x.Data == args[2]);

                        if (targetReason == null)
                        {
                            SBTreeNode<string> newTreeNode = new SBTreeNode<string>(args[2]);
                            targetObjInScene.AddChild(newTreeNode);
                        }
                        else
                        {
                            //중복 추가 요청
                        }
                    }
                }
            }
            this.WriteRedDotRecordFile();
        }

        public void RemoveRedDot(string sceneName, string subCategory)
        {
            // this.WriteRedDotRecordFile();
        }

        public void RemoveRedDot(string[] _args)
        {
            if(_args.Length == 0) return;
            
            string[] args = _args;
            for (int i = 0; i < args.Length; i++)
            {
                args[i] = args[i].ToLower();
            }
            
            if (args.Length == 1)
            {
                var targetScene = this.record.Root.Children.Find(x => x.Data == args[0]);
                if(targetScene == null) return;

                this.record.Root.Children.Remove(targetScene);
            }
            else if (args.Length == 2)
            {
                var targetScene = this.record.Root.Children.Find(x => x.Data == args[0]);
                if(targetScene == null) return;

                if (args[1].Contains(":"))
                {
                    var targetObjInScene = targetScene.Children
                        .Find(x => x.Data == args[1]);
                    
                    if(targetObjInScene == null) return;
                    
                    targetScene.Children.Remove(targetObjInScene);
                }
                else
                {
                    var targetObjInScene = targetScene.Children
                        .Find(x => x.Data.Contains(args[1]));
                    
                    if(targetObjInScene == null) return;
                    
                    targetScene.Children.Remove(targetObjInScene);
                }
            }
            else if (args.Length == 3)
            {
                var targetScene = this.record.Root.Children.Find(x => x.Data == args[0]);
                if(targetScene == null) return;

                if (args[1].Contains(":"))
                {
                    var targetObjInScene = targetScene.Children
                        .Find(x => x.Data == args[1]);
                    
                    if(targetObjInScene == null) return;
                    
                    var targetReason = targetObjInScene.Children
                        .Find(x => x.Data == args[2]);
                
                    if(targetReason == null) return;

                    targetObjInScene.Children.Remove(targetReason);
                }
                else
                {
                    var targetObjInScene = targetScene.Children
                        .Find(x => x.Data.Contains(args[1]));
                    
                    if(targetObjInScene == null) return;
                
                    var targetReason = targetObjInScene.Children
                        .Find(x => x.Data == args[2]);
                
                    if(targetReason == null) return;
                    
                    targetObjInScene.Children.Remove(targetReason);
                }
            }
            
            BroadcastTunnel<string, string[]>.Notify("Snowballs.Client.RefreshRedDot", args);
            this.WriteRedDotRecordFile();
        }
        
        private void WriteRedDotRecordFile()
        {
            try
            {
                if (this.record == null) this.record = new SBTree<string>("Root");
                string jsonStr = JsonConvert.SerializeObject(this.record);
                string redDotRecordFilePath = AssetPathController.PATH_REDOT_RECORD_FILE_PATH.ToString();
                File.WriteAllText(redDotRecordFilePath, jsonStr);
            }
            catch (Exception ex) { }
        }
    }
}
