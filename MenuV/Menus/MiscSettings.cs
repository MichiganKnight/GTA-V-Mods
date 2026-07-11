using GTA;
using LemonUI.Menus;

namespace MenuV.Menus
{
    public class MiscSettings
    {
        private NativeMenu _menu;

        private static bool RightAlignMenu
        {
            get => UserDefaults.RightAlignMenu;
            set => MenuManager.SetGlobalAlignment(value);
        }

        private void CreateMenu()
        {
            _menu = new NativeMenu(Game.Player.Name, "Misc Settings");
            
            MenuManager.Register(_menu);
            
            NativeCheckboxItem rightAlign = new NativeCheckboxItem("Right Align Menu", RightAlignMenu);
            
            _menu.Add(rightAlign);

            rightAlign.CheckboxChanged += (s, e) =>
            {
                RightAlignMenu = rightAlign.Checked;
            };
        }

        public NativeMenu GetMenu()
        {
            if (_menu == null)
            {
                CreateMenu();
            }
            
            return _menu;
        }
    }
}