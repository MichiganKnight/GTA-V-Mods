using GTA;

using static MenuV.Data.Methods;

namespace MenuV
{
    public static class VehicleCommonFunctions
    {
        #region GetVehicle
        
        public static Vehicle GetVehicle(bool lastVehicle = false)
        {
            if (lastVehicle)
            {
                return Game.Player.Character.LastVehicle;
            }
            else
            {
                if (Game.Player.Character.IsInVehicle())
                {
                    return Game.Player.Character.CurrentVehicle;
                }
            }
            
            return null;
        }

        public static Vehicle GetVehicle(Ped ped, bool lastVehicle = false)
        {
            if (lastVehicle)
            {
                return ped.LastVehicle;
            }
            else
            {
                if (ped.IsInVehicle())
                {
                    return ped.CurrentVehicle;
                }
            }
            
            return null;
        }

        public static Vehicle GetVehicle(Player player, bool lastVehicle = false)
        {
            if (lastVehicle)
            {
                return player.Character.LastVehicle;
            }
            else
            {
                if (player.Character.IsInVehicle())
                {
                    return player.Character.CurrentVehicle;
                }
            }
            
            return null;
        }
        
        #endregion

        public static void CycleThroughSeats()
        {
            Vehicle vehicle = GetVehicle();

            if (AreAnyVehicleSeatsFree(vehicle))
            {
                int maxSeats = GetVehicleModelNumberOfSeats(GetEntityModel(vehicle));

                if (GetPedInVehicleSeat(vehicle, maxSeats - 2) == Game.Player.Character)
                {
                    for (int seat = -1; seat < maxSeats; seat++)
                    {
                        if (vehicle.IsSeatFree(((VehicleSeat) seat)))
                        {
                            TaskWarpPedIntoVehicle(Game.Player.Character, vehicle, seat);
                            break;
                        }
                    }
                }
                else
                {
                    bool switchedPlace = false;
                    bool passedCurrentSeat = false;

                    for (int seat = -1; seat < maxSeats - 1; seat++)
                    {
                        if (!passedCurrentSeat && GetPedInVehicleSeat(vehicle, seat) == Game.Player.Character)
                        {
                            passedCurrentSeat = true;
                        }

                        if (passedCurrentSeat && IsVehicleSeatFree(vehicle, seat))
                        {
                            switchedPlace = true;
                            TaskWarpPedIntoVehicle(Game.Player.Character, vehicle, seat);
                            break;
                        }
                    }

                    if (!switchedPlace)
                    {
                        for (int seat = -1; seat < maxSeats - 1; seat++)
                        {
                            if (IsVehicleSeatFree(vehicle, seat))
                            {
                                TaskWarpPedIntoVehicle(Game.Player.Character, vehicle, seat);
                                break;
                            }
                        }
                    }
                }
            }
            else
            {
                Subtitle.Info("No More Available Seats!");
            }
        }
    }
}