using ArenaRandomizer.IC;
using ItemChanger;
using Newtonsoft.Json;
using RandomizerMod.RC;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace ArenaRandomizer.Manager {
    internal static class ItemHandler
    {
        internal static void Hook()
        {
            DefineObjects();
            RequestBuilder.OnUpdate.Subscribe(0f, AddObjects);
        }

        public static void DefineObjects()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            JsonSerializer jsonSerializer = new() {TypeNameHandling = TypeNameHandling.Auto};

            using Stream gateStream = assembly.GetManifestResourceStream("ArenaRandomizer.Resources.Data.Arenas.json");
            StreamReader gateReader = new(gateStream);
            List<ArenaObject> gates = jsonSerializer.Deserialize<List<ArenaObject>>(new JsonTextReader(gateReader));

            foreach (ArenaObject a in gates)
            {
                Finder.DefineCustomItem(new ArenaItem(a.name));
                Finder.DefineCustomLocation(new ArenaLocation(a.name, a.sceneName, a.gameObject, a.fsmName, a.sourceState, a.sourceEvent, a.openState, a.vanillaState, a.index, a.x, a.y));
            }
        }

        public static void AddObjects(RequestBuilder rb)
        {
            if (!ArenaManager.Settings.Enabled)
                return;
            
            Assembly assembly = Assembly.GetExecutingAssembly();
            JsonSerializer jsonSerializer = new() {TypeNameHandling = TypeNameHandling.Auto};
            using Stream stream = assembly.GetManifestResourceStream("ArenaRandomizer.Resources.Data.Arenas.json");
            StreamReader reader = new(stream);
            List<ArenaObject> gates = jsonSerializer.Deserialize<List<ArenaObject>>(new JsonTextReader(reader));
            foreach (ArenaObject g in gates)
            {
                rb.AddItemByName(g.name);
                rb.EditItemRequest(g.name, info => 
                {
                    info.getItemDef = () => new()
                    {
                        MajorItem = false,
                        Name = g.name,
                        Pool = "Key",
                        PriceCap = 500
                    };
                });
                rb.AddLocationByName(g.name);
                rb.EditLocationRequest(g.name, info =>
                {
                    info.getLocationDef = () => new()
                    {
                        Name = g.name,
                        SceneName = g.sceneName,
                        FlexibleCount = false,
                        AdditionalProgressionPenalty = false
                    };
                });
            }
        }
    }
}