using System.Collections.Generic;
using System.IO;
using System.Reflection;
using ArenaRandomizer.IC;
using ArenaRandomizer.Manager;
using Newtonsoft.Json;
using RandomizerCore.Logic;
using RandomizerCore.StringItems;
using RandomizerMod.RC;
using RandomizerMod.Settings;


namespace ArenaRandomizer.Manager
{
    public class LogicHandler
    {
        public static void Hook()
        {
            RCData.RuntimeLogicOverride.Subscribe(11f, ApplyLogic);
        }

        private static void ApplyLogic(GenerationSettings gs, LogicManagerBuilder lmb)
        {
            if (!ArenaManager.Settings.Enabled)
                return;

            Assembly assembly = Assembly.GetExecutingAssembly();
            JsonSerializer jsonSerializer = new() {TypeNameHandling = TypeNameHandling.Auto};
            using Stream gateStream = assembly.GetManifestResourceStream("ArenaRandomizer.Resources.Data.Arenas.json");
            StreamReader gateReader = new(gateStream);
            List<ArenaObject> arenas = jsonSerializer.Deserialize<List<ArenaObject>>(new JsonTextReader(gateReader));

            foreach (ArenaObject a in arenas)
            {
                lmb.GetOrAddTerm(a.name);
                lmb.AddItem(new StringItemTemplate(a.name, $"{a.name}++"));
                lmb.AddLogicDef(new(a.name, a.logic));

                foreach(var logicOverride in a.logicOverrides)
                {
                    bool exists = lmb.LogicLookup.TryGetValue(logicOverride.Key, out _);
                    if (exists)
                        lmb.DoLogicEdit(new(logicOverride.Key, logicOverride.Value));
                }

                foreach (var substitutionDef in a.logicSubstitutions)
                { 
                    foreach (var substitution in substitutionDef.Value)
                    {
                        bool exists = lmb.LogicLookup.TryGetValue(substitutionDef.Key, out _);
                        if (exists)
                            lmb.DoSubst(new(substitutionDef.Key, substitution.Key, substitution.Value));  
                    }
                }
            }
        }
    }
}