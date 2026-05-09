using ItemChanger;
using ItemChanger.Internal;
using Newtonsoft.Json;
using System;
using UnityEngine;

namespace ArenaRandomizer.IC
{
    [Serializable]
    public class ArenaSprite : ISprite
    {
        private static SpriteManager EmbeddedSpriteManager = new(typeof(ArenaSprite).Assembly, "ArenaRandomizer.Resources.Sprites.");
        public string Key { get; set; }
        public ArenaSprite(string key)
        {
            if (!string.IsNullOrEmpty(key))
                Key = key;
        }
        [JsonIgnore]
        public Sprite Value => EmbeddedSpriteManager.GetSprite(Key);
        public ISprite Clone() => (ISprite)MemberwiseClone();
    }
}