using BepInEx.Configuration;

namespace Tosox.WeaponHolstering.Configuration
{
    internal static class Settings
    {
        private const string GeneralSection = "1. General";
        private const string BonusSection = "2. Bare Hands Bonuses";
        private const string DebugSection = "3. Debug";

        internal static ConfigEntry<KeyboardShortcut> HolsterKey;
        internal static ConfigEntry<WeaponKeyAction> WeaponKey;
        internal static ConfigEntry<LauncherWeaponKeyAction> LauncherWeaponKey;
        internal static ConfigEntry<float> PressTime;

        internal static ConfigEntry<float> MoveSpeed;
        internal static ConfigEntry<float> StaminaDrain;
        internal static ConfigEntry<float> JumpBoost;

        internal static ConfigEntry<bool> VerboseLogging;

        internal static void Init(ConfigFile config)
        {       
            HolsterKey = config.Bind(GeneralSection, "Holster key", KeyboardShortcut.Empty,
                new ConfigDescription("Puts the weapon away; press again to bring it back",
                    null, Order(0)));

            WeaponKey = config.Bind(GeneralSection, "Weapon key", WeaponKeyAction.Press,
                new ConfigDescription("How the key of the weapon already in hands puts it away",
                    null, Order(1)));

            LauncherWeaponKey = config.Bind(GeneralSection, "Weapon key with launcher", LauncherWeaponKeyAction.Hold,
                new ConfigDescription("Same for weapons with an underbarrel launcher. Double press delays the launcher toggle a bit",
                    null, Order(2)));

            PressTime = config.Bind(GeneralSection, "Press time", 0.3f,
                new ConfigDescription("How long to hold the weapon key, or how fast to press it twice, in seconds",
                    new AcceptableValueRange<float>(0.15f, 1f), Order(3, true)));

            MoveSpeed = config.Bind(BonusSection, "Movement speed", 1.1f,
                new ConfigDescription("Walk and sprint speed multiplier with empty hands",
                    new AcceptableValueRange<float>(1f, 2f), Order(0)));

            StaminaDrain = config.Bind(BonusSection, "Stamina drain", 0.85f,
                new ConfigDescription("Stamina drain multiplier with empty hands, lower lets you run longer",
                    new AcceptableValueRange<float>(0f, 1f), Order(1)));

            JumpBoost = config.Bind(BonusSection, "Jump boost", 1f,
                new ConfigDescription("Jump strength multiplier with empty hands",
                    new AcceptableValueRange<float>(1f, 2f), Order(2)));

            VerboseLogging = config.Bind(DebugSection, "Verbose Logging", false,
                new ConfigDescription("Write additional details to the log for troubleshooting",
                    null, Order(0)));
        }

        private static ConfigurationManagerAttributes Order(int position, bool advanced = false)
        {
            return new ConfigurationManagerAttributes { Order = short.MaxValue - position, IsAdvanced = advanced };
        }
    }
}
