using System;

namespace Csharp2.CloudClusterOrchestrator;

public class VirtualMachine
{
    public int Id { get; }
    public string HostName { get; }
    public int CpuCores { get; }
    public int RumGb { get; }
    public decimal BaseHourlyRate { get; } // базовая стоимость аренды в час
    public bool IsRunning { get; set; }

    public VirtualMachine(int id, string hostName, int cpuCores, int rumGb, decimal baseHourlyRate)
    {
        if(id < 0 && cpuCores < 0 && rumGb < 0 && baseHourlyRate < 0 && hostName != null && hostName != "") throw new ArgumentException();
        Id = id;
        HostName = hostName;
        CpuCores = cpuCores;
        RumGb = rumGb;
        BaseHourlyRate = baseHourlyRate;
        IsRunning = false;
    }

    public void SetRunning (bool isRunning)
    {
        this.IsRunning = isRunning;
    }

    public virtual decimal CalculateActualHourlyRate()
    {
        return BaseHourlyRate;
    }
}
