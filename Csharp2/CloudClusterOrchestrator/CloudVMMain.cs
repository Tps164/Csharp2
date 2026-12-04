using System;

namespace Csharp2.CloudClusterOrchestrator;

public class CloudVMMain
{
    public static void ProgramCloudMain() // что такое static? почему c# поспринимает именно этот метод как точку входа
    {
        CloudCluster cloudCluster = new();
        MonitoringService monitoringService = new();
        ClusterBilling clusterBilling = new();

        cloudCluster.ServerStarted += monitoringService.MonitorRun;
        cloudCluster.ServerStarted += clusterBilling.BillngStart;
        cloudCluster.ServerProvisiongFailed += monitoringService.MonitorFailed;

        // ты мне когда то показывал способ, быстро зарегать(без повторения одной и тойже строки(можешь еще раз показать?))

        cloudCluster.RegisterVM(new VirtualMachine(1, "app-node-01", 4, 16, 10.0m));
        cloudCluster.RegisterVM(new DedicatedVM(2, "db-primary", 16, 64, 50.0m, 20.0m));
        cloudCluster.RegisterVM(new SpotVM(3, "worker-spot", 8, 32, 20.0m));

        try
        {
            cloudCluster.RegisterVM(new VirtualMachine(1, "app-node-01", 4, 16, 10.0m));
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"ошибка: {ex}");
        }

        // Серверы с RAM > 32 разрешены, только если они НЕ SpotVM; серверы со ставкой < 5.0m ЗАПРЕЩЕНЫ
        cloudCluster.ProvisionNext(b => b.BaseHourlyRate >= 5.0m && !(b.RumGb > 32 && b is SpotVM)); // is - для проверки типа
        cloudCluster.ProvisionNext(b => b.BaseHourlyRate >= 5.0m && !(b.RumGb > 32 && b is SpotVM));
        cloudCluster.ProvisionNext(b => b.BaseHourlyRate >= 5.0m && !(b.RumGb > 32 && b is SpotVM));

        var filterVm = cloudCluster.GetRunningServerByFilter(b => b.CpuCores > 8);

        foreach (var el in filterVm)
        {
            System.Console.WriteLine($"{el.Id}, {el.HostName}, {el.CpuCores}, {el.RumGb}, {el.BaseHourlyRate}, {el.IsRunning}");
        }

        System.Console.WriteLine($"сумма выручки {cloudCluster.CalculateTotalHourlyRevenue()}");

        System.Console.WriteLine($"всего накполеного биллинга: {clusterBilling.TotalTrackedCost}");



    }

}
