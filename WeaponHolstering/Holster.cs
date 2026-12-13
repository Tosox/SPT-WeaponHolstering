using System;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Tosox.WeaponHolstering.Configuration;

namespace Tosox.WeaponHolstering
{
    public static class Holster
    {
        public static event Action<Player> Holstered;
        public static Func<Player, bool> IsBareHands;

        static Item _lastItem;

        public static Player LocalPlayer
        {
            get { return Singleton<GameWorld>.Instantiated ? Singleton<GameWorld>.Instance.MainPlayer : null; }
        }

        public static bool HandsAreBare(Player p)
        {
            return p.HandsController == null || p.HandsController is Player.EmptyHandsController || (IsBareHands?.Invoke(p) == true);
        }

        public static void Toggle(Player p)
        {
            if (HandsAreBare(p))
                Draw(p);
            else
                Put(p);
        }

        public static void Put(Player p)
        {
            _lastItem = p.HandsController.Item;
            p.SetEmptyHands(result =>
            {
                if (result.Succeed)
                    Holstered?.Invoke(p);
            });

            if (Settings.VerboseLogging.Value)
                Plugin.Log.LogInfo("Holstered " + (_lastItem?.ShortName.Localized() ?? "nothing"));
        }

        public static void Draw(Player p)
        {
            if (_lastItem == null || !p.InventoryController.IsAtReachablePlace(_lastItem))
                return;

            p.TryProceed(_lastItem, null);

            if (Settings.VerboseLogging.Value)
                Plugin.Log.LogInfo("Drew " + _lastItem.ShortName.Localized());
        }
    }
}
