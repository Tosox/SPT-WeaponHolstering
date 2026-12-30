using Comfort.Common;
using EFT;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.Settings;
using Tosox.WeaponHolstering.Configuration;
using UnityEngine;

namespace Tosox.WeaponHolstering
{
    internal static class WeaponKey
    {
        private static Item _pendingItem;
        private static WeaponKeyAction _pendingAction;
        private static EGameKey _pendingKey;
        private static float _pressedAt;

        internal static bool HandlesLauncher(Player player, ECommand command)
        {
            // Whether the mod decides when the launcher toggles, instead of the game on every press
            return TryGetHeldItem(player, command, out var item, out _) && HasLauncher(item) && GetAction(item) != WeaponKeyAction.Off;
        }

        internal static bool Press(Player player, ECommand command)
        {
            var pendingItem = _pendingItem;
            _pendingItem = null;

            if (!TryGetHeldItem(player, command, out var item, out var key))
                return false;

            var action = GetAction(item);
            if (action == WeaponKeyAction.Off)
                return false;

            // The game only sends one command for keys it binds to a double click, like the quick sidearm key
            var isDoublePress = (pendingItem == item || GetBinding(key)?.pressType == EPressType.DoubleClick);
            if (action == WeaponKeyAction.Press || (action == WeaponKeyAction.DoublePress && isDoublePress))
            {
                Holster.Put(player);
                return true;
            }

            _pendingItem = item;
            _pendingAction = action;
            _pendingKey = key;
            _pressedAt = Time.time;
            return false;
        }

        internal static void Update()
        {
            if (_pendingItem == null)
                return;

            var player = Holster.LocalPlayer;
            if (player?.HealthController?.IsAlive != true || player.HandsController?.Item != _pendingItem)
            {
                _pendingItem = null;
                return;
            }

            var timeIsUp = Time.time - _pressedAt >= Settings.PressTime.Value;
            var isHold = _pendingAction == WeaponKeyAction.Hold;
            if (isHold ? !timeIsUp && IsKeyHeld(_pendingKey) : !timeIsUp)
                return;

            _pendingItem = null;
            if (isHold && IsKeyHeld(_pendingKey))
                Holster.Put(player);
            else if (player.HandsController is Player.FirearmController controller && HasLauncher(controller.Item))
                controller.ToggleLauncher(() => { });
        }

        private static bool TryGetHeldItem(Player player, ECommand command, out Item item, out EGameKey key)
        {
            item = null;
            key = default;
            if (player == null || !player.IsYourPlayer || player.HandsController == null)
                return false;

            EquipmentSlot slot;
            switch (command)
            {
                case ECommand.SelectKnife: slot = EquipmentSlot.Scabbard; key = EGameKey.Knife; break;
                case ECommand.SelectFirstPrimaryWeapon: slot = EquipmentSlot.FirstPrimaryWeapon; key = EGameKey.PrimaryWeaponFirst; break;
                case ECommand.SelectSecondPrimaryWeapon: slot = EquipmentSlot.SecondPrimaryWeapon; key = EGameKey.PrimaryWeaponSecond; break;
                case ECommand.SelectSecondaryWeapon: slot = EquipmentSlot.Holster; key = EGameKey.SecondaryWeapon; break;
                case ECommand.QuickSelectSecondaryWeapon: slot = EquipmentSlot.Holster; key = EGameKey.QuickSecondaryWeapon; break;
                default: return false;
            }

            item = player.InventoryController.Inventory.Equipment.GetSlot(slot).ContainedItem;
            return item != null && item == player.HandsController.Item;
        }

        private static WeaponKeyAction GetAction(Item item)
        {
            return HasLauncher(item) ? (WeaponKeyAction)Settings.LauncherWeaponKey.Value : Settings.WeaponKey.Value;
        }

        private static bool HasLauncher(Item item)
        {
            return item is Weapon weapon && weapon.GetUnderbarrelWeapon() != null;
        }

        private static KeyGroup GetBinding(EGameKey key)
        {
            return Singleton<SettingsManager>.Instance.Control.Settings.UserKeyBindings.Value.Find(x => x.keyName == key);
        }

        private static bool IsKeyHeld(EGameKey key)
        {
            return GetBinding(key)?.variants.Exists(x => x.keyCode.Count > 0 && x.keyCode.TrueForAll(Input.GetKey)) == true;
        }
    }
}
