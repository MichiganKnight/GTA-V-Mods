using System;
using System.Windows.Forms;
using GTA;
using GTA.Native;
using LemonUI;
using LemonUI.Menus;
using MenuV.Menus;
using Control = GTA.Control;

namespace MenuV
{
    public class MainMenu : Script
    {
        private static readonly ObjectPool MenuController = new ObjectPool();
        
        private static NativeMenu Menu { get; set; }
        
        private static NativeMenu PlayerSubmenu { get; set; }
        private static NativeMenu VehicleSubmenu { get; set; }
        private static NativeMenu WorldSubmenu { get; set; }
        
        private static VehicleOptions VehicleOptionsMenu { get; set; }
        
        private static WeatherOptions WeatherOptionsMenu { get; set; }
        private static TimeOptions TimeOptionsMenu { get; set; }
        
        private static MiscSettings MiscSettingsMenu { get; set; }
        
        private static About AboutMenu { get; set; }
        
        public static string Version { get; private set; } = "0.1";

        public MainMenu()
        {
            Game.DisableControlThisFrame(Control.InteractionMenu);
            Game.DisableControlThisFrame(Control.EnterCheatCode);
            
            Menu = new NativeMenu(Game.Player.Name, "Main Menu");
            MenuManager.Register(Menu);
            
            PlayerSubmenu = new NativeMenu("Player", "Player Related Options");
            VehicleSubmenu = new NativeMenu("Vehicle", "Vehicle Related Options");
            WorldSubmenu = new NativeMenu("World", "World Related Options");
            
            MenuManager.Register(PlayerSubmenu);
            MenuManager.Register(VehicleSubmenu);
            MenuManager.Register(WorldSubmenu);
            
            MenuController.Add(Menu);
            MenuController.Add(PlayerSubmenu);
            MenuController.Add(VehicleSubmenu);
            MenuController.Add(WorldSubmenu);
            
            Menu.AddSubMenu(PlayerSubmenu, "→→→");
            Menu.AddSubMenu(VehicleSubmenu, "→→→");
            Menu.AddSubMenu(WorldSubmenu, "→→→");
            
            CreateSubmenus();
            
            Tick += MainMenu_Tick;
            KeyDown += MainMenu_KeyDown;
            Aborted += MainMenu_Aborted;
        }

        private static void MainMenu_Tick(object sender, EventArgs e)
        {
            MenuController.Process();
            TimeOptionsMenu.ProcessTimeLogic();
        }

        private static void MainMenu_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.M && !MenuController.AreAnyVisible)
            {
                Menu.Visible = !Menu.Visible;
            }
        }

        private static void MainMenu_Aborted(object sender, EventArgs e)
        {
            Function.Call(Hash.CLEAR_BRIEF);
        }

        private static void AddMenu(NativeMenu parentMenu, NativeMenu submenu)
        {
            parentMenu.AddSubMenu(submenu, "→→→");
            MenuController.Add(submenu);
        }

        private static void CreateSubmenus()
        {
            VehicleOptionsMenu = new VehicleOptions();
            NativeMenu vehicleOptionsMenu = VehicleOptionsMenu.GetMenu(MenuController);
            AddMenu(VehicleSubmenu, vehicleOptionsMenu);
            
            MiscSettingsMenu = new MiscSettings();
            NativeMenu miscSettingsMenu = MiscSettingsMenu.GetMenu();
            AddMenu(Menu, miscSettingsMenu);
            
            WeatherOptionsMenu = new WeatherOptions();
            NativeMenu weatherOptionsMenu = WeatherOptionsMenu.GetMenu();
            AddMenu(WorldSubmenu, weatherOptionsMenu);
            
            TimeOptionsMenu = new TimeOptions();
            NativeMenu timeOptionsMenu = TimeOptionsMenu.GetMenu();
            AddMenu(WorldSubmenu, timeOptionsMenu);
            
            AboutMenu = new About();
            NativeMenu aboutMenu = AboutMenu.GetMenu();
            AddMenu(Menu, aboutMenu);
        }
    }
}