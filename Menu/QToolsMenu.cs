using BoneLib.BoneMenu;
using UnityEngine;

namespace QTools
{
    internal static class QToolsMenu
    {
        public static Page MainPage { get; private set; }

        public static Page GraphicsPage { get; private set; }
        public static Page AudioPage { get; private set; }
        public static Page VirtualMemoryPage { get; private set; }
        public static Page GameplayPage { get; private set; }
        public static Page WorldPage { get; private set; }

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
        }
    }
}
