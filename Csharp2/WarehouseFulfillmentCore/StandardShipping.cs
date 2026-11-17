using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.WarehouseFulfillmentCore
{
    internal class StandardShipping : Shipping
    {
        public StandardShipping(string id, decimal massCargo, int distance, bool fragility) : base(id, massCargo, distance, fragility)
        {
        }

        public override decimal CostCalculation()
        {
            return MassСargo * Distance * 0.1m;
        }
    }
}
