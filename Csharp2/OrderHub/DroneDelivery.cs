using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.OrderHub
{
    internal class DroneDelivery : IDeliveryStrategy
    {

        public decimal CalculateCost(decimal orderWeigth, decimal distanceKm)
        {

            if (orderWeigth > 5.0m) // для decimal нужен суффикс m
                throw new ArgumentException("Вес превышает лимит дрона (5 кг)!"); // исключение
            else return (50 * distanceKm) + 300;
        }
    }
}
