using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.SmartClimateControl
{
    internal class EmergencyNotificationService
    {
        private int _alarmCount;
        public int AlarmCount { get; private set; } => _alarmCount; // что это значит?

        public void EventHandler(ClimateData data, string msg) 
        {
            AlarmCount++; // как я увеличу, если свйоство на private?
            Console.WriteLine($"Название комнаты: {data.RoomName}, Аварийное значение: {0}, описание: {msg}"); // а как понять какой значение аварийное?
        }



    }
}
