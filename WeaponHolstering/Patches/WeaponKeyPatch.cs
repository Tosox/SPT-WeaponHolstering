using System.Reflection;
using EFT;
using EFT.InputSystem;
using EFT.InventoryLogic;
using HarmonyLib;
using SPT.Reflection.Patching;
using Tosox.WeaponHolstering.Configuration;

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
            if (!Settings.HolsterOnWeaponKey.Value)
                return true;

            var player = __instance._player;
            if (player == null || !player.IsYourPlayer || player.HandsController == null)
                return true;

            EquipmentSlot slot;
            switch (command)
            {
                case ECommand.SelectKnife: slot = EquipmentSlot.Scabbard; break;
                case ECommand.SelectFirstPrimaryWeapon: slot = EquipmentSlot.FirstPrimaryWeapon; break;
                case ECommand.SelectSecondPrimaryWeapon: slot = EquipmentSlot.SecondPrimaryWeapon; break;
                case ECommand.SelectSecondaryWeapon:
                case ECommand.QuickSelectSecondaryWeapon: slot = EquipmentSlot.Holster; break;
                default: return true;
            }

            var item = player.InventoryController.Inventory.Equipment.GetSlot(slot).ContainedItem;
            if (item == null || item != player.HandsController.Item)
                return true;

            // On a weapon with an underbarrel launcher this key keeps toggling the launcher
            if (item is Weapon weapon && weapon.GetUnderbarrelWeapon() != null)
                return true;

            Holster.Put(player);
            __result = InputNode.ETranslateResult.Block;
            return false;
        }
    }
}
