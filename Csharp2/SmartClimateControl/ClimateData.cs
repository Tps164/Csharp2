using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Csharp2.SmartClimateControl
{
    internal class ClimateData
    {
        public string RoomName { get; set; }
        public double Temperature { get; set; }
        public double Humidity { get; set; }
        public int Co2Level { get; set; }
        public DateTime Timestamp { get; set; } // че это за тип? и как этим пользоваться?

        public ClimateData(string RoomName, double Temperature, double Humidity, int Co2Level, DateTime Timestamp)
        {
            if (RoomName == null || RoomName == "")
            {
                throw new ArgumentException(); // оно выбрасывает причину ошибки?
            }
            this.RoomName = RoomName;
            this.Temperature = Temperature;
            this.Humidity = Humidity;
            this.Co2Level = Co2Level;
            this.Timestamp = Timestamp;
        }

    }
}
