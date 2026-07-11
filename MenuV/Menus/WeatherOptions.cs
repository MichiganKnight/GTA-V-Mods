using System.Collections.Generic;
using GTA;
using GTA.Native;
using LemonUI.Menus;

namespace MenuV.Menus
{
    public class WeatherOptions
    {
        private NativeMenu _menu;

        public bool BlackoutEnabled { get; private set; }
        public bool SnowEnabled { get; private set; }

        private void CreateMenu()
        {
            _menu = new NativeMenu(Game.Player.Name, "Weather Options");
            MenuManager.Register(_menu);

            NativeCheckboxItem blackout = new NativeCheckboxItem("Blackout", "Enable or Disable Blackout", BlackoutEnabled);
            NativeCheckboxItem snowEnabled = new NativeCheckboxItem("Snow Enabled", "Enable or Disable Snow", SnowEnabled);

            NativeItem extraSunny = new NativeItem("Extra Sunny", "Set the Weather to ~y~Extra Sunny~s~!")
            {
                Tag = "EXTRASUNNY"
            };
            NativeItem clear = new NativeItem("Clear", "Set the Weather to ~y~Clear~s~!")
            {
                Tag = "CLEAR"
            };
            NativeItem neutral = new NativeItem("Neutral", "Set the Weather to ~y~Neutral~s~!")
            {
                Tag = "NEUTRAL"
            };
            NativeItem smog = new NativeItem("Smog", "Set the Weather to ~y~Smog~s~!")
            {
                Tag = "SMOG"
            };
            NativeItem foggy = new NativeItem("Foggy", "Set the Weather to ~y~Foggy~s~!")
            {
                Tag = "FOGGY"
            };
            NativeItem clouds = new NativeItem("Clouds", "Set the Weather to ~y~Clouds~s~!")
            {
                Tag = "CLOUDS"
            };
            NativeItem overcast = new NativeItem("Overcast", "Set the Weather to ~y~Overcast~s~!")
            {
                Tag = "OVERCAST"
            };
            NativeItem clearing = new NativeItem("Clearing", "Set the Weather to ~y~Clearing~s~!")
            {
                Tag = "CLEARING"
            };
            NativeItem rain = new NativeItem("Rain", "Set the Weather to ~y~Rain~s~!")
            {
                Tag = "RAIN"
            };
            NativeItem thunder = new NativeItem("Thunder", "Set the Weather to ~y~Thunder~s~!")
            {
                Tag = "THUNDER"
            };
            NativeItem blizzard = new NativeItem("Blizzard", "Set the Weather to ~y~Blizzard~s~!")
            {
                Tag = "BLIZZARD"
            };
            NativeItem snow = new NativeItem("Snow", "Set the Weather to ~y~Snow~s~!")
            {
                Tag = "SNOW"
            };
            NativeItem snowlight = new NativeItem("Snowlight", "Set the Weather to ~y~Snowlight~s~!")
            {
                Tag = "SNOWLIGHT"
            };
            NativeItem xmas = new NativeItem("Christmas", "Set the Weather to ~y~Christmas~s~!")
            {
                Tag = "XMAS"
            };
            NativeItem halloween = new NativeItem("Halloween", "Set the Weather to ~y~Halloween~s~!")
            {
                Tag = "HALLOWEEN"
            };

            Dictionary<NativeItem, Weather> keyValuePairs = new Dictionary<NativeItem, Weather>
            {
                { extraSunny, Weather.ExtraSunny },
                { clear, Weather.Clear },
                { neutral, Weather.Neutral },
                { smog, Weather.Smog },
                { foggy, Weather.Foggy },
                { clouds, Weather.Clouds },
                { overcast, Weather.Overcast },
                { clearing, Weather.Clearing },
                { rain, Weather.Raining },
                { thunder, Weather.ThunderStorm },
                { blizzard, Weather.Blizzard },
                { snow, Weather.Snowing },
                { snowlight, Weather.Snowlight },
                { xmas, Weather.Christmas },
                { halloween, Weather.Halloween }
            };

            _menu.Add(blackout);
            _menu.Add(snowEnabled);
            _menu.Add(extraSunny);
            _menu.Add(clear);
            _menu.Add(neutral);
            _menu.Add(smog);
            _menu.Add(foggy);
            _menu.Add(clouds);
            _menu.Add(overcast);
            _menu.Add(clearing);
            _menu.Add(rain);
            _menu.Add(thunder);
            _menu.Add(blizzard);
            _menu.Add(snow);
            _menu.Add(snowlight);
            _menu.Add(xmas);
            _menu.Add(halloween);

            blackout.CheckboxChanged += (s, e) =>
            {
                Notify.Custom($"Blackout Mode is Now {(blackout.Checked ? "~g~Enabled" : "~r~Disabled")}~s~.");
                World.Blackout = blackout.Checked;
            };

            snowEnabled.CheckboxChanged += (s, e) =>
            {
                Function.Call(Hash.USE_SNOW_FOOT_VFX_WHEN_UNSHELTERED, SnowEnabled);
                Function.Call(Hash.USE_SNOW_WHEEL_VFX_WHEN_UNSHELTERED, SnowEnabled);
                Function.Call(Hash.SET_SNOW, 2f);

                World.Weather = SnowEnabled ? Weather.Christmas : Weather.Clear;
            };

            _menu.ItemActivated += (s, e) =>
            {
                if (_menu.SelectedItem.Tag is string)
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