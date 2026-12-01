using BoneLib.BoneMenu;
using Il2CppSLZ.Marrow;
using UnityEngine;

namespace QTools
{
    internal static class QToolsMenu
    {
        private const int AmmoTarget = 9999;

        public static Page MainPage { get; private set; }

        public static Page GraphicsPage { get; private set; }
        public static Page AudioPage { get; private set; }
        public static Page VirtualMemoryPage { get; private set; }
        public static Page GameplayPage { get; private set; }
        public static Page WorldPage { get; private set; }

        private static bool _infiniteAmmoEnabled;
        private static bool _lightAmmoEnabled = true;
        private static bool _mediumAmmoEnabled = true;
        private static bool _heavyAmmoEnabled = true;

        public static void Initialize()
        {
            if (Page.Root == null)
            {
                return;
            }

            MainPage = Page.Root.CreatePage("QTools", Color.white);

            GraphicsPage = MainPage.CreatePage("Graphics", Color.white);
            AudioPage = MainPage.CreatePage("Audio", Color.white);
            VirtualMemoryPage = MainPage.CreatePage("Virtual Memory", Color.white);
            GameplayPage = MainPage.CreatePage("Gameplay", Color.white);
            WorldPage = MainPage.CreatePage("World & Environment", Color.white);

            Page ammoPage = GameplayPage.CreatePage("Infinite Ammo", Color.green);
            ammoPage.CreateBool("Enabled", Color.yellow, _infiniteAmmoEnabled, value => _infiniteAmmoEnabled = value);
            ammoPage.CreateBool("Light Ammo", Color.cyan, _lightAmmoEnabled, value => _lightAmmoEnabled = value);
            ammoPage.CreateBool("Medium Ammo", Color.green, _mediumAmmoEnabled, value => _mediumAmmoEnabled = value);
            ammoPage.CreateBool("Heavy Ammo", Color.red, _heavyAmmoEnabled, value => _heavyAmmoEnabled = value);
        }

        public static void UpdateAmmo()
        {
            if (!_infiniteAmmoEnabled)
            {
                return;
            }

            AmmoInventory inventory = AmmoInventory.Instance;
            if (inventory == null)
            {
                return;
            }

            TopUpAmmo(inventory, inventory.lightAmmoGroup, _lightAmmoEnabled);
            TopUpAmmo(inventory, inventory.mediumAmmoGroup, _mediumAmmoEnabled);
            TopUpAmmo(inventory, inventory.heavyAmmoGroup, _heavyAmmoEnabled);
        }

        private static void TopUpAmmo(AmmoInventory inventory, AmmoGroup group, bool enabled)
        {
            if (!enabled || group == null)
            {
                return;
            }

            int currentAmount = inventory.GetCartridgeCount(group.KeyName);
            if (currentAmount < AmmoTarget)
            {
                inventory.AddCartridge(group, AmmoTarget - currentAmount);
            }
        }
    }
}
