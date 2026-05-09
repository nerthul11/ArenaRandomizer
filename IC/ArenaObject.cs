using System;
using System.Collections.Generic;

namespace ArenaRandomizer.IC
{
    [Serializable]
    public class ArenaObject
    {
        public string name;
        public string sceneName;
        public string gameObject;
        public string fsmName;
        public string sourceState;
        public string sourceEvent;
        public string openState;
        public string vanillaState;
        public int index;
        public float x;
        public float y;
        public string logic;
        public Dictionary<string, string> logicOverrides;
        public Dictionary<string, Dictionary<string, string>> logicSubstitutions;
    }
}