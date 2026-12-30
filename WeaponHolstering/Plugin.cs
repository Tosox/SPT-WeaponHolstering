using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using SPT.Reflection.Patching;
using Tosox.WeaponHolstering.Configuration;
using Tosox.WeaponHolstering.Patches;
using UnityEngine;

namespace Tosox.WeaponHolstering
{
    [BepInPlugin(ModInfo.ModGuid, ModInfo.Name, ModInfo.Version)]
    public class Plugin : BaseUnityPlugin
    {
        internal static ManualLogSource Log { get; private set; }

        private readonly ModulePatch[] _patches =
        [
            new WeaponKeyPatch(),
            new LauncherTogglePatch(),
            new MoveSpeedPatch(),
            new StaminaDrainPatch(),
            new JumpPatch()
        ];

        internal void Awake()
        {
            Log = Logger;
            Settings.Init(Config);

            foreach (var patch in _patches)
                patch.Enable();

            Logger.LogInfo("Plugin loaded successfully");
        }

        internal void Update()
        {
            WeaponKey.Update();

            if (!KeyDown(Settings.HolsterKey.Value))
                return;

            var player = Holster.LocalPlayer;
            if (player?.HealthController?.IsAlive == true)
                Holster.Toggle(player);
        }

        // BepInEx shortcuts refuse to fire while any other key is held, which would block holstering while walking
        private static bool KeyDown(KeyboardShortcut k)
        {
            if (k.MainKey == KeyCode.None)
                return false;

            foreach (var m in k.Modifiers)
                if (!Input.GetKey(m))
                    return false;

            return Input.GetKeyDown(k.MainKey);
        }

        internal void OnDestroy()
        {
            foreach (var patch in _patches)
                patch.Disable();
        }
    }
}
