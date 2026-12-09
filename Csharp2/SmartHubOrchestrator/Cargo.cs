using System;

namespace Csharp2.SmartHubOrchestrator;

public class Cargo
{
    public int Id { get; }
    public int Weight { get; }
    public string Type { get; }
    public decimal ProcessingCost { get; private set; }

    public void CalculateProcessingCost()
    {
        ProcessingCost = Weight * 1
    }
}
