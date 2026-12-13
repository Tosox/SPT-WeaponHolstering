using BepInEx.Configuration;

namespace Tosox.WeaponHolstering.Configuration
{
    internal static class Settings
    {
        private const string GeneralSection = "1. General";
        private const string DebugSection = "2. Debug";

        internal static ConfigEntry<KeyboardShortcut> HolsterKey;
        internal static ConfigEntry<bool> HolsterOnWeaponKey;

        internal static ConfigEntry<bool> VerboseLogging;

        internal static void Init(ConfigFile config)
        {       
            HolsterKey = config.Bind(GeneralSection, "Holster key", KeyboardShortcut.Empty,
                new ConfigDescription("Puts the weapon away; press again to bring it back",
                    null, Order(0)));

            HolsterOnWeaponKey = config.Bind(GeneralSection, "Holster with weapon key", true,
                new ConfigDescription("Pressing the key of the weapon already in hands puts it away except for weapons with an underbarrel launcher",
                    null, Order(1)));

            VerboseLogging = config.Bind(DebugSection, "Verbose Logging", false,
                new ConfigDescription("Write additional details to the log for troubleshooting",
                    null, Order(0)));
        }

        private static ConfigurationManagerAttributes Order(int position)
        {
            return new ConfigurationManagerAttributes { Order = short.MaxValue - position };
        }
    }
}
