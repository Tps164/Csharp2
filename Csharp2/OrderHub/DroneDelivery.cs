using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.OrderHub
{
    internal class DroneDelivery : IDeliveryStrategy
    {

        public decimal CalculateCost(decimal orderWeigth, decimal distanceKm)
        {

            if (orderWeigth > 5.0m) return ArgumentException("Вес превышает лимит дрона (5 кг)!"); // че такое m?
            else return (25 * orderWeigth) + (30 * distanceKm) + 500;
        }
    }
}
