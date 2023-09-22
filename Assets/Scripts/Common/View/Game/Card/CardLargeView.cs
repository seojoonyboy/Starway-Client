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

        [SerializeField] private GameObject effectParent;
        [SerializeField] private CanvasParticleEmitter effect;
        new public class Params : CardView.Params
        {
            public WWWFile.DownloadPath effectPath;
            public List<WWWFile.DownloadPath> texturePaths;
        }

        // 임시
        public RawImage image;
        
        //[SerializeField] private Text Index;

        protected override void OnRefresh()
        {
            var param = (Params)this.paramBuffer;

            base.OnRefresh();

            if (param.effectPath == null)
            {
                effectParent.gameObject.SetActive(false);
            }
            else
            {
                effectParent.gameObject.SetActive(true);

                StreamReader sr = new StreamReader(param.effectPath.GetFilePath());
                JsonUtility.FromJsonOverwrite(sr.ReadToEnd(), effect);
                //effect.noneDisable = true;
                sr.Close();

                for (int i = 0; i < param.texturePaths.Count; i++)
                {
                    if (TextureController.CheckTexture(param.texturePaths[i].GetFilePath()) != null)
                    {
                        effect.TextureArray[i] = TextureController.CheckTexture(param.texturePaths[i].GetFilePath());
                    }
                    else
                    {
                        byte[] bytes = File.ReadAllBytes(param.texturePaths[i].GetFilePath());
                        Texture2D backgroundTexture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                        backgroundTexture.LoadImage(bytes);

                        TextureController.AddTexture(param.texturePaths[i].GetFilePath(), backgroundTexture);

                        effect.TextureArray[i] = (Texture)backgroundTexture;
                    }
                }

                effect.CreateTextureAtlas();
                effect.RestartEmitter();

                effect.SetAnchor();
            }
        }

        public void ClearTextureAtlas()
        {
            this.effect.ClearAtlasTexture();
        }

        public RawImage GetBackground()
        {
            return this.background;
        }
    }
}

