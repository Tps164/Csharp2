using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.WarehouseFulfillmentCore
{
    internal class Executor
    {
        public int Id { get; }
        public string Model { get; }
        public int MaxLoadCapacity { get; }
        public int ChargeLevel { get; private set; }
        public decimal TotalWeightCargo { get; private set; }
        
        public Executor(int id, string model, int maxLoadCapacity, int chargeLevel, int totalWeigthCargo)
        {
            if (chargeLevel < 0 || chargeLevel > 100) throw new ArgumentException();
            Id = id;
            Model = model;
            MaxLoadCapacity = maxLoadCapacity;
            ChargeLevel = chargeLevel;
            TotalWeightCargo = totalWeigthCargo;
        }

        public bool ExamAcceptShipping(Shipping shipping)
        {
            if(MaxLoadCapacity < shipping.MassСargo || ChargeLevel < 10)
            {
                return false;
            }
            return true;
        }

        public void TransportShipping(Shipping shipping)
        {
            TotalWeightCargo += shipping.MassСargo;
            decimal energy = shipping.CostCalculation();
            ChargeLevel -= (int)energy;
        }

        public void CompensationShipping(Shipping shipping)
        {
            TotalWeightCargo -= shipping.MassСargo;
            decimal energy = shipping.CostCalculation();
            ChargeLevel += (int)energy;
        }


    }
}
