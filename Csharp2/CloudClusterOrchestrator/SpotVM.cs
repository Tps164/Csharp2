using System;

namespace Csharp2.CloudClusterOrchestrator;

public class SpotVM : VirtualMachine // прерываемый сервер со скидкой
{
    public SpotVM(int id, string hostName, int cpuCores, int rumGb, decimal baseHourlyRate) : base(id, hostName, cpuCores, rumGb, baseHourlyRate)
    {
    }

    public override decimal CalculateActualHourlyRate()
    {
        return base.CalculateActualHourlyRate() * 0.6m;
    }
}
