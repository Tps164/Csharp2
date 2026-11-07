using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.SmartClimateControl
{
    internal class ClimateHub
    {
        private List<ClimateData> ClimateDateList = new List<ClimateData>();

        public event Action<ClimateData> NormalMetricsReceived;
        public event Action<ClimateData, string> AlertTriggered;

        public void RecordMetrics(ClimateData data)
        {
            ClimateDateList.Add(data);
        }

        public void Analyze(ClimateData data, Func<ClimateData, bool> anomalyRule, string alertmsg)
        {
            if (anomalyRule(data))
            {
                AlertTriggered.Invoke(data, alertmsg);
            }
            else
            {
                NormalMetricsReceived(data);
            }
        }

        public List<ClimateData> QueryMetrics(Func<ClimateData, bool> filter)
        {
            ClimateDateList.Where(filter);

            foreach(var el in ClimateDateList)
            {
                Console.WriteLine(el.RoomName);
            }
        }

        public double ComputeAverage(Func<ClimateData, bool> filter, Func<ClimateData, double> selector)
        {
            ClimateDateList.Where(filter).Average(selector); // фильтрует и считает среднее арифметическое значение
        }

    }
}
