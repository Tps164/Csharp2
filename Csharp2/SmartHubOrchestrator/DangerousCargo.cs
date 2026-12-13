using System;

namespace Csharp2.SmartHubOrchestrator;

public class DangerousCargo : Cargo
{
    public int RiskCoefficient { get; }

    public DangerousCargo(int Id, int Weight, string Type, int RiskCoefficient) : base(Id, Weight, Type)
    {
        this.RiskCoefficient = RiskCoefficient;
    }

    public override decimal CalculateProcessingCost()
    {
        return (base.CalculateProcessingCost() / 10) * 20 * RiskCoefficient;
    }
}
