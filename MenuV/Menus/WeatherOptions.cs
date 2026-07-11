using System;
using System.Collections.Generic;
using GTA;
using LemonUI.Menus;

namespace MenuV.Menus
{
    public class WeatherOptions
    {
        private NativeMenu _menu;
        
        public bool BlackoutEnabled { get; private set; }

        public static readonly List<string> weatherTypes = new List<string>()
        {
            "EXTRASUNNY",
            "CLEAR",
            "NEUTRAL",
            "SMOG",
            "FOGGY",
            "CLOUDS",
            "OVERCAST",
            "CLEARING",
            "RAIN",
            "THUNDER",
            "BLIZZARD",
            "SNOW",
            "SNOWLIGHT",
            "XMAS",
            "HALLOWEEN"
        };

        private void CreateMenu()
        {
            _menu = new NativeMenu(Game.Player.Name, "Weather Options");
            MenuManager.Register(_menu);
            
            NativeCheckboxItem blackout = new NativeCheckboxItem("Blackout", "Enable or Disable Blackout", BlackoutEnabled);
            NativeItem extraSunny = new NativeItem("Extra Sunny", "Set the Weather to ~y~Extra Sunny~s~!")
            {
                Tag = "EXTRASUNNY"
            };
            NativeItem clear = new NativeItem("Clear", "Set the Weather to ~y~Clear~s~!")
            {
                Tag = "CLEAR"
            };
            
            Dictionary<NativeItem, Weather> keyValuePairs = new Dictionary<NativeItem, Weather>
            {
                { extraSunny, Weather.ExtraSunny },
                { clear, Weather.Clear },
                /*{ neutral, Weather.Neutral },
                { smog, Weather.Smog},
                { foggy, Weather.Foggy },
                { clouds, Weather.Clouds },
                { overcast, Weather.Overcast },
                { clearing, Weather.Clearing },
                { rain, Weather.Raining },
                { thunder, Weather.ThunderStorm },
                { blizzard, Weather.Blizzard },
                { snow, Weather.Snowing },
                {snowlight, Weather.Snowlight },
                { xmas, Weather.Christmas },
                { halloween, Weather.Halloween }*/
            };
            
            _menu.Add(blackout);
            _menu.Add(extraSunny);
            _menu.Add(clear);
            
            blackout.CheckboxChanged += (s, e) =>
            {
                Notify.Custom($"Blackout Mode is Now {(blackout.Checked ? "~g~Enabled" : "~r~Disabled")}~s~.");
                World.Blackout = blackout.Checked;
            };

            _menu.ItemActivated += (s, e) =>
            {
                if (_menu.SelectedItem.Tag is string weatherType)
                {
                    Notify.Custom($"Weather Set To: ~y~{_menu.SelectedItem.Title}~s~");
                    World.Weather = keyValuePairs[_menu.SelectedItem];
                }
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