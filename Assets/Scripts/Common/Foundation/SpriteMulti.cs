using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Snowballs.Client.Foundation
{
    public class SpriteMulti : MonoBehaviour
    {
        [SerializeField]
        protected Sprite[] sprites;

        public Sprite GetSpriteIndex(int index)
        {
            if (null != this.sprites && 0 <= index && index < this.sprites.Length)
                return this.sprites[index];

            return null;
        }

        public Sprite GetSprite(int index)
        {
            var sprite = this.GetSpriteIndex(index);
            if (sprite != null)
                return sprite;

            return null;
        }

        public int GetSpriteCount()
        {
            if (sprites != null)
                return sprites.Length;
            else
                return 0;
        }

    }
}
