using System;

namespace Csharp2.SmartHubOrchestrator;

public class RefrigeratedCargo : Cargo
{
    public RefrigeratedCargo(int Id, int Weight, string Type) : base(Id, Weight, Type)
    {
    }

    public override decimal CalculateProcessingCost()
    {
        return (base.CalculateProcessingCost() / 10) * 15 + 100;
    }
}
