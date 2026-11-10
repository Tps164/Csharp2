using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Csharp2.SmartClimateControl
{
    internal class ClimateData
    {
        public string RoomName { get; }
        public double Temperature { get; }
        public double Humidity { get; }
        public int Co2Level { get; }
        public DateTime Timestamp { get; } // че это за тип? и как этим пользоваться?

        public ClimateData(string RoomName, double Temperature, double Humidity, int Co2Level)
        {
            if (RoomName == null || RoomName == "")
            {
                throw new ArgumentException(); // чтобы передать конкретную причину, нужно передать внутрь скобок строку, либо ничего
            }

            this.RoomName = RoomName;
            this.Temperature = Temperature;
            this.Humidity = Humidity;
            this.Co2Level = Co2Level;
            this.Timestamp = DateTime.Now; // Timestamp = timestamp ?? DateTime.Now;

        }

    }
}
