using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.OrderHub
{
    internal class StandartDelivery : IDeliveryStrategy
    {
        public decimal CalculateCost(decimal orderWeigth, decimal distanceKm)
        {
            return (25 * orderWeigth) + (30 * distanceKm) + 500;
        }
    }
}
