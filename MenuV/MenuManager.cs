using System.Collections.Generic;
using GTA.UI;
using LemonUI.Menus;

namespace MenuV
{
    public static class MenuManager
    {
        private static readonly List<NativeMenu> TrackedMenus = new List<NativeMenu>();

        public static void Register(NativeMenu menu)
        {
            if (!TrackedMenus.Contains(menu))
            {
                TrackedMenus.Add(menu);
            }
            
            ApplyAlignmentToMenu(menu, UserDefaults.RightAlignMenu);
        }

        public static void SetGlobalAlignment(bool rightAlign)
        {
            UserDefaults.RightAlignMenu = rightAlign;

            foreach (NativeMenu menu in TrackedMenus)
            {
                ApplyAlignmentToMenu(menu, rightAlign);
            }
        }

        private static void ApplyAlignmentToMenu(NativeMenu menu, bool rightAlign)
        {
            menu.Alignment = rightAlign ? Alignment.Right : Alignment.Left;
        }
    }
}