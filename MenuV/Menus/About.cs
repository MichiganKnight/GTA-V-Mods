using LemonUI.Menus;

namespace MenuV.Menus
{
    public class About
    {
        private NativeMenu _menu;

        private void CreateMenu()
        {
            _menu = new NativeMenu("MenuV", "About MenuV", "Information About MenuV");
            MenuManager.Register(_menu);
            
            NativeItem version = new NativeItem("MenuV Version", $"MenuV ~b~~h~v{MainMenu.Version}~h~~s~")
            {
                AltTitle = $"~h~v{MainMenu.Version}~h~"
            };
            
            NativeItem credits = new NativeItem("About MenuV / Credits", "MenuV Created by ~b~MichiganKnight~s~");
            
            _menu.Add(version);
            _menu.Add(credits);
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