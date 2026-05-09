using System;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using ItemChanger;
using ItemChanger.Locations;
using ItemChanger.Tags;
using ItemChanger.Util;
using Satchel;
using Satchel.Futils;

namespace ArenaRandomizer.IC
{
    [Serializable]
    public class ArenaLocation : AutoLocation
    {
        public string gameObject;
        public string fsmName;
        public string sourceState;
        public string sourceEvent;
        public string openState;
        public string vanillaState;
        public int index;
        public ArenaLocation(string name, string sceneName, string gameObject, string fsmName, string sourceState, string sourceEvent, string openState, string vanillaState, int index, float x, float y)
        {
            this.name = name;
            this.sceneName = sceneName;
            this.gameObject = gameObject;
            this.fsmName = fsmName;
            this.sourceState = sourceState;
            this.sourceEvent = sourceEvent;
            this.openState = openState;
            this.vanillaState = vanillaState;
            this.index = index;
            flingType = FlingType.DirectDeposit;
            tags = [LocationTag(name, sceneName, x, y)];
        }

        private static Tag LocationTag(string name, string sceneName, float x, float y)
        {
            InteropTag tag = new();
            tag.Properties["ModSource"] = "ArenaRandomizer";
            tag.Properties["PoolGroup"] = "Keys";
            tag.Properties["PinSprite"] = new ArenaSprite("Arena");
            tag.Properties["VanillaItem"] = name;
            tag.Properties["MapLocations"] = new (string, float, float)[] {(sceneName, x, y)};
            tag.Message = "RandoSupplementalMetadata";
            return tag;
        }

        protected override void OnLoad()
        {
            Events.AddFsmEdit(sceneName, new(gameObject, fsmName), ArenaHandling);
        }

        protected override void OnUnload()
        {
            Events.RemoveFsmEdit(sceneName, new(gameObject, fsmName), ArenaHandling);
        }

        private void ArenaHandling(PlayMakerFSM fsm)
        {
            SetBoolValue setBool = new() {
                boolVariable = new("Activated"), 
                boolValue = Placement.AllObtained()
            };
            fsm.InsertAction("Init", setBool, 0);
            
            // Replaces the Activate state and manages flow according to location completion.
            fsm.AddState("IC Unlock");
            fsm.AddCustomAction("IC Unlock", () =>
            {
                if (Placement.AllObtained())
                {
                    fsm.AddTransition("IC Unlock", "FINISHED", openState);
                }
                else
                {
                    fsm.AddTransition("IC Unlock", "FINISHED", vanillaState);
                }
                fsm.SendEvent("FINISHED");
            });

            // Inserts validation.
            fsm.ChangeTransition(sourceState, sourceEvent, "IC Unlock");

            // Give item and remove vanilla BG Open
            FsmState state = fsm.GetValidState(openState);
            state.RemoveAction(index);
            state.InsertCustomAction(() => {
                ItemUtility.GiveSequentially(Placement.Items, Placement, new GiveInfo()
                {
                    FlingType = FlingType.DirectDeposit,
                    MessageType = MessageType.Corner,
                });
            }, index);
            
        }
    }
}