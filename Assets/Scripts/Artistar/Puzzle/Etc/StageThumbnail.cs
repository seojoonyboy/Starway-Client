using System;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Artistar.Puzzle.Core
{
    public class StageThumbnail 
    {
        private class StageThumbnailTexture
        {
            public Texture2D texture;
            public Color[] colors;
            public StageThumbnailTexture(Texture2D texture, Color[] colors)
            {
                this.texture = texture;
                this.colors = colors;
            }
        }

        private string rootPath;
        private string backgroundImage;
        // 캐시용 텍스춰.
        private static Dictionary<string, StageThumbnailTexture> cacheTextures = new Dictionary<string, StageThumbnailTexture>();

        public StageThumbnail(string rootPath, string backgroundImage)
        {
            this.rootPath = rootPath;
            this.backgroundImage = backgroundImage;
        }

        public Texture2D Make(String stageFilePath)
        {
            // 스테이지파일을 로딩하여 Cells 구조를 얻는다.
            string json;
            FileInfo info = new FileInfo(stageFilePath);
            if (info.Exists) {
                StreamReader reader = new StreamReader(stageFilePath);
                json = reader.ReadToEnd();
                reader.Close();
            } else {
                return null;
            }
            JObject obj = JObject.Parse(json);
            // 스테이지 객체를 얻고
            Stage stage = Stage.Factory(obj);

            // 블록판 전체 크기의 좌상단 오프셋 픽셀 크기를 얻고
            int offsetX = (int)((9.0f - (float)stage.colCount) / 2.0f * 55.0f + 10.0f);
            int offsetY = (int)((11.0f - (float)stage.rowCount) / 2.0f * 55.0f - 10.0f);

            // 배경이미지를 메모리로 로딩하고
            Texture2D background = new Texture2D(0, 0, TextureFormat.ARGB32, false);
            background.LoadImage(System.IO.File.ReadAllBytes(Path.Combine(this.rootPath, this.backgroundImage)));

            for (int r=0; r<stage.rowCount; r++)
                for (int c=0; c<stage.colCount; c++) {
                    Cell cell = stage.cells[r, c];
                    // TopBlock
                    if (null != cell.topBlock)
                        DrawBlock(background, offsetX, offsetY, r, c, TopController.GetSpriteName(cell.topBlock));
                    // Block
                    if (null != cell.block) {
                        if (BlockType.Stand == cell.block.type || 
                            BlockType.Pizza == cell.block.type || 
                            BlockType.Fridge == cell.block.type || 
                            BlockType.Fishbowl == cell.block.type ||
                            BlockType.RainbowBalloonBox == cell.block.type ||
                            BlockType.RedBalloonBox == cell.block.type ||
                            BlockType.YellowBalloonBox == cell.block.type ||
                            BlockType.GreenBalloonBox == cell.block.type ||
                            BlockType.PurpleBalloonBox == cell.block.type ||
                            BlockType.Vault == cell.block.type)
                        {
                            if (BlockRank.Master == cell.block.rank)
                                DrawBlock(background, offsetX, offsetY + 55, r, c, BlockController.GetSpriteName(cell.block));
                        } else {
                            DrawBlock(background, offsetX, offsetY, r, c, BlockController.GetSpriteName(cell.block));
                        }
                    }

                    // BottomBlock
                    if (null != cell.bottomBlock)
                        DrawBlock(background, offsetX, offsetY, r, c, BottomController.GetSpriteName(cell.bottomBlock));
                }
            // Wall
            for (int r=0; r<stage.rowCount; r++)
                for (int c=0; c<stage.colCount; c++) {
                    Cell cell = stage.cells[r, c];
                    // belowBlock, rightBlock를 넣어주고
                    if (null != cell.rightBlock)
                        DrawBlock(background, offsetX + 55-5, offsetY, r, c, WallController.GetSpriteName(cell.rightBlock, WallControllerType.Vertical));
                    if (null != cell.belowBlock)
                        DrawBlock(background, offsetX, offsetY + 5, r, c, WallController.GetSpriteName(cell.belowBlock, WallControllerType.Horizontal));
                }

            // 바닥판을 넣어준다.
            for (int r=-1; r<stage.rowCount+1; r++)
                for (int c=-1; c<stage.colCount+1; c++) {
                    string spriteName = BackController.IsAlivedCell(stage, r, c) ? "111-111-111" : BackController.GetBackFilename(stage, r, c);
                    if (null != spriteName)
                        DrawBlock(background, offsetX, offsetY, r, c, spriteName);
                }

            background.Apply();
            return background;
        }

        private void DrawBlock(Texture2D background, int ox, int oy, int r, int c, string spriteName, bool isFirst=false)
        {
            string blockFilePath = Path.Combine(this.rootPath, spriteName + ".png");
            var blockInfo = new FileInfo(blockFilePath);
            Texture2D tex = null;
            Color[] colors = null;
            if (blockInfo.Exists) {
                if (cacheTextures.ContainsKey(blockFilePath)) {
                    // 캐시에서 찾고
                    var stageTexture = cacheTextures[blockFilePath];
                    tex = stageTexture.texture;
                    colors = stageTexture.colors;
                } else {
                    // 없으면 파일에서 찾아서 캐시에 저장 후 사용
                    tex = new Texture2D(0, 0, TextureFormat.ARGB32, false);
                    if (tex.LoadImage(System.IO.File.ReadAllBytes(blockFilePath))) {
                        colors = tex.GetPixels();
                        cacheTextures.Add(blockFilePath, new StageThumbnailTexture(tex, colors));
                    }
                }
            } else {
                blockFilePath = Path.Combine(this.rootPath, "random.png");
                if (cacheTextures.ContainsKey(blockFilePath)) {
                    var stageTexture = cacheTextures[blockFilePath];
                    tex = stageTexture.texture;
                    colors = stageTexture.colors;
                } else {
                    tex = new Texture2D(0, 0, TextureFormat.ARGB32, false);
                    if (tex.LoadImage(System.IO.File.ReadAllBytes(blockFilePath))) {
                        colors = tex.GetPixels();
                        cacheTextures.Add(blockFilePath, new StageThumbnailTexture(tex, colors));
                    }
                }
            }
            if (null == tex || null == colors)
                return;

            int sx = ox + 55*c + 0;
            int sy = 605 - (oy + 55*(r+1) - 0);
            int ex = sx + tex.width;
            int ey = sy + tex.height;
            int tw = tex.width;
            int th = tex.height;
            int bw = background.width;
            int bh = background.height;
            int x, y;

            if (0 <= sx && 0 <= sy && ex<background.width && ey<background.height) {
                Color[] bkColors = background.GetPixels(sx, sy, tw, th);
                for (y=0; y<th; y++) {
                    for (x=0; x<tw; x++) {
                        int offset = y * tex.width + x;
                        Color bkColor = bkColors[offset];
                        Color blockColor = colors[offset];
                        bkColors[offset] = Color.Lerp(blockColor, bkColor, bkColor.a);
                    }
                }
                background.SetPixels(sx, sy, tw, th, bkColors);
                bkColors = null;
            } else {
                for (y=0; y<th; y++) {
                    for (x=0; x<tw; x++) {
                        sx = ox + 55*c + x;
                        sy = 605 - (oy + 55*(r+1) - y);
                        if (0 <= sx && sx < bw && 0 <= sy && sy < bh) {
                            Color bkColor = background.GetPixel(sx, sy);
                            Color blockColor = colors[y * tw + x];
                            background.SetPixel(sx, sy, Color.Lerp(blockColor, bkColor, bkColor.a));
                        }
                    }
                }
            }
            // int sx = ox + 55*c + 0;
            // int sy = 605 - (oy + 55*(r+1) - 0);
            // background.SetPixels(sx, sy, tex.width, tex.height, colors);
        }
    }

}
