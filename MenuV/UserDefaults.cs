using GTA;

namespace MenuV
{
    public abstract class UserDefaults : Script
    {
        private new static readonly ScriptSettings Settings = ScriptSettings.Load(@"scripts/UserDefaults.ini");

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