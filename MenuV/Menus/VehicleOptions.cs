using GTA;
using LemonUI;
using LemonUI.Menus;

using static MenuV.VehicleCommonFunctions;

namespace MenuV.Menus
{
    public class VehicleOptions
    {
        private NativeMenu _menu;

        public bool VehicleGodMode { get; private set; } = UserDefaults.VehicleGodMode;
        
        private void CreateMenu(ObjectPool menuController)
        {
            _menu = new NativeMenu(Game.Player.Name, "Vehicle Options");
            MenuManager.Register(_menu);
            
            NativeMenu vehGodMenu = new NativeMenu("Vehicle God Mode", "Vehicle God Mode Options");
            MenuManager.Register(vehGodMenu);

            NativeCheckboxItem vehicleGod = new NativeCheckboxItem("Vehicle God Mode", VehicleGodMode);
            
            NativeItem fixVehicle = new NativeItem("Repair Vehicle", "Repair Physical and Visual Damage to Your Vehicle");
            NativeItem cleanVehicle = new NativeItem("Wash Vehicle", "Clean Your Vehicle");
            NativeItem toggleEngine = new NativeItem("Toggle Engine On / Off", "Toggle Your Engine On or Off");
            
            NativeItem cycleSeats = new NativeItem("Cycle Through Seats", "Cycle Through Your Vehicle's Seats");
            
            menuController.Add(vehGodMenu);
            
            _menu.Add(vehicleGod);
            _menu.AddSubMenu(vehGodMenu);
            
            _menu.Add(fixVehicle);
            _menu.Add(cleanVehicle);
            _menu.Add(toggleEngine);
            _menu.Add(cycleSeats);
            
            #region Handle Button Presses

            _menu.ItemActivated += (s, e) =>
            {
                if (GetVehicle() != null && GetVehicle().Exists())
                {
                    Vehicle vehicle = GetVehicle();

                    if (vehicle.GetPedOnSeat(VehicleSeat.Driver) == Game.Player.Character)
                    {
                        if (_menu.SelectedItem == fixVehicle)
                        {
                            vehicle.Repair();
                        }
                        else if (_menu.SelectedItem == cleanVehicle)
                        {
                            vehicle.Wash();
                        }
                        else if (_menu.SelectedItem == toggleEngine)
                        {
                            vehicle.IsEngineRunning = !vehicle.IsEngineRunning;
                        }
                    }
                    else if (_menu.SelectedItem != cycleSeats)
                    {
                        Notify.Error("You Have to the Driver of a Vehicle to Access This Menu!", true);
                    }

                    if (_menu.SelectedItem == cycleSeats)
                    {
                        CycleThroughSeats();
                    }
                }
            };

            #endregion
        }
        
        public NativeMenu GetMenu(ObjectPool menuController)
        {
            if (_menu == null)
            {
                CreateMenu(menuController);
            }
            
            return _menu;
        }
    }
}