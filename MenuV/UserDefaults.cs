using GTA;

namespace MenuV
{
    public abstract class UserDefaults : Script
    {
        private new static readonly ScriptSettings Settings = ScriptSettings.Load(@"scripts/UserDefaults.ini");

        #region Vehicle Options

        public static bool VehicleGodMode
        {
            get => GetBool("VehicleOptions", "VehicleGodMode", false);
            set => SetBool("VehicleOptions", "VehicleGodMode", value);
        }
        
        #endregion
        
        public static bool RightAlignMenu
        {
            get => GetBool("MiscSettings", "RightAlignMenu", false);
            set => SetBool("MiscSettings", "RightAlignMenu", value);
        }

        private static bool GetBool(string section, string key, bool defaultValue)
        {
            return Settings.GetValue(section, key, defaultValue);
        }
        
        private static void SetBool(string section, string key, bool value)
        {
            Settings.SetValue(section, key, value);
            Settings.Save();
        }
    }
}