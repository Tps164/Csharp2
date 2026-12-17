using System;

namespace Csharp2.ReadingDataFromFastReplica;

public class Replica
{
    public string RegionName { get; }
    public int ResponseDelayMs { get; }
    public string ReturnedData { get; }
    public bool FailureFlag { get; }
    public string Status { get; private set; }

    public Replica(string RegionName, int ResponseDelayMs, string ReturnedData, bool FailureFlag)
    {
        if (string.IsNullOrWhiteSpace(RegionName) || ResponseDelayMs <= 0) throw new ArgumentException();

        this.RegionName = RegionName;
        this.ResponseDelayMs = ResponseDelayMs;
        this.ReturnedData = ReturnedData;
        this.FailureFlag = FailureFlag;
        this.Status = "Pending";
    }

    public void SetStatus(string newStatus) => this.Status = newStatus;
}
