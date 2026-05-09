using System;
using ItemChanger;
using ItemChanger.Tags;
using ItemChanger.UIDefs;

namespace ArenaRandomizer.IC
{
    [Serializable]
    public class ArenaItem : AbstractItem
    {
        public ArenaItem(string name)
        {
            this.name = name;
            UIDef = new MsgUIDef()
            {
                name = new BoxedString(name.Replace('_', ' ').Replace("-", " - ")),
                shopDesc = new BoxedString("Finally! The DLC Waterways arena is no longer trash!"),
                sprite = new ArenaSprite("Arena")
            };
            tags = [ItemTag()];
        }
        public override bool Redundant() => ArenaRandomizer.Instance.LS.GetVariable<bool>(name);
        public override void GiveImmediate(GiveInfo info)
        {
            ArenaRandomizer.Instance.LS.SetVariable(name, true);
        }
        private static Tag ItemTag()
        {
            InteropTag tag = new();
            tag.Properties["ModSource"] = "ArenaRandomizer";
            tag.Properties["PoolGroup"] = "Keys";
            tag.Properties["PinSprite"] = new ArenaSprite("Arena");
            tag.Message = "RandoSupplementalMetadata";
            return tag;
        }
    }
}