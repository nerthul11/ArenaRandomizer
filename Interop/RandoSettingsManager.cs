using RandoSettingsManager;
using RandoSettingsManager.SettingsManagement;
using RandoSettingsManager.SettingsManagement.Versioning;
using ArenaRandomizer.Manager;
using ArenaRandomizer.Settings;

namespace ArenaRandomizer.Interop
{
    internal static class RSM_Interop
    {
        public static void Hook()
        {
            RandoSettingsManagerMod.Instance.RegisterConnection(new SettingsProxy());
        }
    }

    internal class SettingsProxy : RandoSettingsProxy<ArenaSettings, string>
    {
        public override string ModKey => ArenaRandomizer.Instance.GetName();

        public override VersioningPolicy<string> VersioningPolicy { get; }
            = new EqualityVersioningPolicy<string>(ArenaRandomizer.Instance.GetVersion());

        public override void ReceiveSettings(ArenaSettings settings)
        {
            if (settings != null)
            {
                ConnectionMenu.Instance!.Apply(settings);
            }
            else
            {
                ConnectionMenu.Instance!.Disable();
            }
        }

        public override bool TryProvideSettings(out ArenaSettings settings)
        {
            settings = ArenaManager.Settings;
            return settings.Enabled;
        }
    }
}