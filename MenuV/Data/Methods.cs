using GTA;
using GTA.Native;

namespace MenuV.Data
{
    public static class Methods
    {
        public static void TriggerEvent(string eventName, params object[] args)
        {
            OutputArgument outputArgument = new OutputArgument(args);

            Function.Call(Hash.TRIGGER_SCRIPT_EVENT, eventName, outputArgument);
        }

        public static int GetGameTimer()
        {
            return Function.Call<int>(Hash.GET_GAME_TIMER);
        }

        public static void SetVehicleDoorsLockedForAllPlayers(Vehicle veh, bool toggle)
        {
            Function.Call(Hash.SET_VEHICLE_DOORS_LOCKED_FOR_ALL_PLAYERS, veh, toggle);
        }

        public static string GetLabelText(string labelName)
        {
            return Function.Call<string>(Hash.GET_MOD_TEXT_LABEL, labelName);
        }

        public static string GetDisplayNameFromVehicleModel(uint modelHash)
        {
            return Function.Call<string>(Hash.GET_DISPLAY_NAME_FROM_VEHICLE_MODEL, modelHash);
        }

        public static uint GetHashKey(string str)
        {
            return Function.Call<uint>(Hash.GET_HASH_KEY, str);
        }

        public static bool IsModelInCdimage(uint modelHash)
        {
            return Function.Call<bool>(Hash.IS_MODEL_IN_CDIMAGE, modelHash);
        }

        public static uint GetEntityModel(Entity entity)
        {
            return Function.Call<uint>(Hash.GET_ENTITY_MODEL, entity);
        }

        public static void ClearPedTasks(Ped ped)
        {
            ped.Task.ClearAll();
        }

        public static void ClearPedTasksImmediately(Ped ped)
        {
            ped.Task.ClearAllImmediately();
        }

        public static void SetDriverAbility(Ped ped, float flt)
        {
            Function.Call(Hash.SET_DRIVER_ABILITY, ped, flt);
        }

        public static void SetDriverAggressiveness(Ped ped, float flt)
        {
            Function.Call(Hash.SET_DRIVER_AGGRESSIVENESS, ped, flt);
        }
        
        public static bool AreAnyVehicleSeatsFree(Vehicle vehicle)
        {
            return Function.Call<bool>(Hash.ARE_ANY_VEHICLE_SEATS_FREE, vehicle);
        }
        
        public static int GetVehicleModelNumberOfSeats(uint modelHash)
        {
            return Function.Call<int>(Hash.GET_VEHICLE_MODEL_NUMBER_OF_SEATS, modelHash);
        }

        public static Ped GetPedInVehicleSeat(Vehicle vehicle, int index)
        {
            return Function.Call<Ped>(Hash.GET_PED_IN_VEHICLE_SEAT, vehicle, index);
        }

        public static void TaskWarpPedIntoVehicle(Ped ped, Vehicle vehicle, int seat)
        {
            Function.Call(Hash.TASK_WARP_PED_INTO_VEHICLE, ped, vehicle, seat);
        }

        public static bool IsVehicleSeatFree(Vehicle vehicle, int seat)
        {
            return Function.Call<bool>(Hash.IS_VEHICLE_SEAT_FREE, vehicle, seat);
        }
    }
}