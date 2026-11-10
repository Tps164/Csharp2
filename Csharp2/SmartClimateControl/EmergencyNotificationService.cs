using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.SmartClimateControl
{
    internal class EmergencyNotificationService
    {
        private int _alarmCount;
        public int AlarmCount => _alarmCount; // грубо говоря геттер

        public void EventHandler(ClimateData data, string msg)
        {
            _alarmCount++;
            Console.WriteLine($"Комната: {data.RoomName} | T: {data.Temperature}°C, CO2: {data.Co2Level} | Причина: {msg}");
        }
    }
}
