using System.Reflection;
using EFT;
using EFT.InputSystem;
using HarmonyLib;
using SPT.Reflection.Patching;

namespace Tosox.WeaponHolstering.Patches
{
    internal class WeaponKeyPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(PlayerInputTranslator), nameof(PlayerInputTranslator.TranslateCommand));
        }

        [PatchPrefix]
        public static bool PatchPrefix(PlayerInputTranslator __instance, ECommand command, ref InputNode.ETranslateResult __result)
        {
            if (!WeaponKey.Press(__instance._player, command))
                return true;

            __result = InputNode.ETranslateResult.Block;
            return false;
        }
    }

    // Runs before WeaponKeyPatch for the same key press
    internal class LauncherTogglePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(FirearmHandsInputTranslator), nameof(FirearmHandsInputTranslator.ChangeWeaponMode));
        }

        [PatchPrefix]
        public static bool PatchPrefix(FirearmHandsInputTranslator __instance, ECommand command)
        {
            return !WeaponKey.HandlesLauncher(__instance._player, command);
        }
    }
}
