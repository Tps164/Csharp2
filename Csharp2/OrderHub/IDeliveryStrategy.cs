using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.OrderHub
{
    internal interface IDeliveryStrategy
    {
        decimal CalculateCost(decimal orderWeigth, decimal distanceKm);
    }
}
