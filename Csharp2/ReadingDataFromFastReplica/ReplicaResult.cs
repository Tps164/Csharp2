using System;

namespace Csharp2.ReadingDataFromFastReplica;

public class ReplicaResult
{
    public string RegionName { get; }
    public string ReturnedData { get; }

    public ReplicaResult(string RegionName, string ReturnedData)
    {
        if (string.IsNullOrWhiteSpace(RegionName)) throw new ArgumentException();

        this.RegionName = RegionName;
        this.ReturnedData = ReturnedData;
    }
}
