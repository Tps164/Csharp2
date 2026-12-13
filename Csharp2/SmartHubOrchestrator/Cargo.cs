using System;

namespace Csharp2.SmartHubOrchestrator;

public class Cargo
{
    public int Id { get; }
    public int Weight { get; }
    public string Type { get; }
    public decimal ProcessingCost { get; private set; }

    public Cargo(int Id, int Weight, string Type)
    {
        this.Id = Id;
        this.Weight = Weight;
        this.Type = Type;
    }

    public virtual decimal CalculateProcessingCost()
    {
        return this.Weight * 10m;
    }
}
