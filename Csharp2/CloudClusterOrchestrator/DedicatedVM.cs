using System;
using System.ComponentModel;

namespace Csharp2.CloudClusterOrchestrator;

public class DedicatedVM : VirtualMachine // выделенный физический сервер
{

    public decimal DedicatedHardwareFee { get; } // сбор за выделенное железо

    public DedicatedVM(int id, string hostName, int cpuCores, int rumGb, decimal baseHourlyRate, decimal dedicatedHardwareFee) : base(id, hostName, cpuCores, rumGb, baseHourlyRate)
    {
        DedicatedHardwareFee = dedicatedHardwareFee;
    }

    public override decimal CalculateActualHourlyRate()
    {
        return base.CalculateActualHourlyRate() + DedicatedHardwareFee;
    }
}
