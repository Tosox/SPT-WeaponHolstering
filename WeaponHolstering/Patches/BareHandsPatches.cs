using System.Reflection;
using EFT;
using HarmonyLib;
using SPT.Reflection.Patching;
using Tosox.WeaponHolstering.Configuration;
using UnityEngine;

namespace Tosox.WeaponHolstering.Patches
{
    internal static class BareHands
    {
        internal static bool Applies(MovementContext mc)
        {
            var p = Holster.LocalPlayer;
            return p != null && p.MovementContext == mc && Holster.HandsAreBare(p);
        }
    }

    internal class MoveSpeedPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(MovementState), nameof(MovementState.ApplyMotion));
        }

        [PatchPrefix]
        public static void PatchPrefix(MovementState __instance, ref Vector3 motion)
        {
            var m = Settings.MoveSpeed.Value;
            if (m == 1f || __instance is not MovePlayerState || !BareHands.Applies(__instance.MovementContext))
                return;

            motion.x *= m;
            motion.z *= m;
        }
    }

    internal class StaminaDrainPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(Stamina), nameof(Stamina.Process));
        }

        [PatchPrefix]
        public static void PatchPrefix(Stamina __instance, out float __state)
        {
            __state = __instance.Current;
        }

        [PatchPostfix]
        public static void PatchPostfix(Stamina __instance, float __state)
        {
            var m = Settings.StaminaDrain.Value;
            if (m == 1f || __instance.Current >= __state)
                return;

            var p = Holster.LocalPlayer;
            if (p == null || p.Physical?.Stamina != __instance || !Holster.HandsAreBare(p))
                return;

            __instance.Current = __state - (__state - __instance.Current) * m;
        }
    }

    internal class JumpPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(JumpPlayerState), nameof(JumpPlayerState.Enter));
        }

        [PatchPostfix]
        public static void PatchPostfix(JumpPlayerState __instance)
        {
            if (BareHands.Applies(__instance.MovementContext))
                __instance._skilledBoost *= Settings.JumpBoost.Value;
        }
    }
}
