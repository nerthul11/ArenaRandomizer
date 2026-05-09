using ArenaRandomizer.Interop;
using ArenaRandomizer.Manager;
using ArenaRandomizer.Settings;
using Modding;
using System;

namespace ArenaRandomizer
{
    public class ArenaRandomizer : Mod, IGlobalSettings<ArenaSettings>, ILocalSettings<SaveSettings>
    {
        new public string GetName() => "ArenaRandomizer";
        public override string GetVersion() => "1.0.0.0";
        private static ArenaRandomizer _instance;
        public ArenaRandomizer() : base()
        {
            _instance = this;
        }
        internal static ArenaRandomizer Instance
        {
            get
            {
                if (_instance == null)
                {
                    throw new InvalidOperationException($"{nameof(ArenaRandomizer)} was never initialized");
                }
                return _instance;
            }
        }
        public ArenaSettings GS { get; internal set; } = new();
        public SaveSettings LS { get; internal set; } = new();
        public override void Initialize()
        {
            // Ignore completely if Randomizer 4 is inactive
            if (ModHooks.GetMod("Randomizer 4") is Mod)
            {
                Instance.Log("Initializing...");
                ArenaManager.Hook();
                
                if (ModHooks.GetMod("RandoSettingsManager") is Mod)
                    RSM_Interop.Hook();
                Instance.Log("Initialized.");
            }
        }
        public void OnLoadGlobal(ArenaSettings s) => GS = s;
        public ArenaSettings OnSaveGlobal() => GS;
        public void OnLoadLocal(SaveSettings s) => LS = s;
        public SaveSettings OnSaveLocal() => LS;
    }   
}