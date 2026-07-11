using System;
using System.Collections.Generic;
using GTA;
using LemonUI.Menus;

namespace MenuV.Menus
{
    public class TimeOptions
    {
        private NativeMenu _menu;

        private TimeSpan _lockedTime;

        private bool TimeFrozen { get; set; }

        private void CreateMenu()
        {
            _menu = new NativeMenu(Game.Player.Name, "Time Options");
            MenuManager.Register(_menu);
            
            NativeCheckboxItem freezeTimeToggle = new NativeCheckboxItem("Freeze / Unfreeze Time", "Enable or Disable Time Freezing", TimeFrozen);
            
            NativeItem earlyMorning = new NativeItem("Early Morning", "Set the time to 06:00.")
            {
                AltTitle = "06:00"
            };
            NativeItem morning = new NativeItem("Morning", "Set the time to 09:00.")
            {
                AltTitle = "09:00"
            };
            NativeItem noon = new NativeItem("Noon", "Set the time to 12:00.")
            {
                AltTitle = "12:00"
            };
            NativeItem earlyafternoon = new NativeItem("Early Afternoon", "Set the time to 15:00.")
            {
                AltTitle = "15:00"
            };
            NativeItem afternoon = new NativeItem("Afternoon", "Set the time to 18:00.")
            {
                AltTitle = "18:00"
            };
            NativeItem evening = new NativeItem("Evening", "Set the time to 21:00.")
            {
                AltTitle = "21:00"
            };
            NativeItem midnight = new NativeItem("Midnight", "Set the time to 00:00.")
            {
                AltTitle = "00:00"
            };
            NativeItem night = new NativeItem("Night", "Set the time to 03:00.")
            {
                AltTitle = "03:00"
            };
            
            List<string> hours = new List<string>() { "00", "01", "02", "03", "04", "05", "06", "07", "08", "09" };
            List<string> minutes = new List<string>() { "00", "01", "02", "03", "04", "05", "06", "07", "08", "09" };
            for (int i = 10; i < 60; i++)
            {
                if (i < 24)
                {
                    hours.Add(i.ToString());
                }
                
                minutes.Add(i.ToString());
            }

            NativeListItem<string> manualHour = new NativeListItem<string>("Set Custom Hour")
            {
                Items = hours
            };
            NativeListItem<string> manualMinute = new NativeListItem<string>("Set Custom Minute")
            {
                Items = minutes
            };
            
            _menu.Add(freezeTimeToggle);
            _menu.Add(earlyMorning);
            _menu.Add(morning);
            _menu.Add(noon);
            _menu.Add(earlyafternoon);
            _menu.Add(afternoon);
            _menu.Add(evening);
            _menu.Add(midnight);
            _menu.Add(night);
            _menu.Add(manualHour);
            _menu.Add(manualMinute);

            freezeTimeToggle.CheckboxChanged += (s, e) =>
            {
                TimeFrozen = freezeTimeToggle.Checked;

                if (TimeFrozen)
                {
                    _lockedTime = World.CurrentTimeOfDay;
                }
                
                Subtitle.Info($"Time Will Now: {(TimeFrozen ? "~y~Continue" : "~o~Freeze")}~s~", prefix: "Info: ");
            };

            _menu.ItemActivated += (s, e) =>
            {
                if (_menu.SelectedIndex == 0) return;

                int newHour = (_menu.SelectedIndex * 3) + 3;
                if (newHour > 23) newHour -= 24;
                
                TimeSpan targetTime = new TimeSpan(newHour, 0, 0);
                World.CurrentTimeOfDay = targetTime;
                
                Subtitle.Info($"Time Set To: ~y~{targetTime}");

                if (TimeFrozen)
                {
                    _lockedTime = targetTime;
                }
            };

            manualHour.Activated += (s, e) =>
            {
                int newHour = World.CurrentTimeOfDay.Hours;
                int newMinute = World.CurrentTimeOfDay.Minutes;
                
                Subtitle.Info($"Time Set To: ~y~{newHour}");
                
                World.CurrentTimeOfDay = new TimeSpan(newHour, newMinute, 0);
            };

            manualMinute.Activated += (s, e) =>
            {
                int newHour = World.CurrentTimeOfDay.Hours;
                int newMinute = World.CurrentTimeOfDay.Minutes;

                Subtitle.Info($"Time Set To: ~y~{newMinute}");

                World.CurrentTimeOfDay = new TimeSpan(newHour, newMinute, 0);
            };
        }

        public void ProcessTimeLogic()
        {
            if (TimeFrozen)
            {
                World.CurrentTimeOfDay = _lockedTime;
            }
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