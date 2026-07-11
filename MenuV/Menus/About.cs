using LemonUI.Menus;

namespace MenuV.Menus
{
    public class About
    {
        private NativeMenu menu;

        private void CreateMenu()
        {
            menu = new NativeMenu("MenuV", "About MenuV", "Information About MenuV");
            
            MenuManager.Register(menu);
            
            NativeItem version = new NativeItem("MenuV Version", $"MenuV ~b~~h~v{MainMenu.Version}~h~~s~")
            {
                AltTitle = $"~h~v{MainMenu.Version}~h~"
            };
            
            NativeItem credits = new NativeItem("About MenuV / Credits", "MenuV Created by ~b~MichiganKnight~s~");
            
            menu.Add(version);
            menu.Add(credits);
        }

        public NativeMenu GetMenu()
        {
            if (menu == null)
            {
                CreateMenu();
            }
            
            return menu;
        }
    }
}