using System;
using System.Collections.Immutable;

namespace Csharp2.CloudClusterOrchestrator;

public class CloudCluster
{
    Queue<VirtualMachine> queueServers = new();
    HashSet<string> registryNames = new();
    Dictionary<int, VirtualMachine> registryRunServers = new();
    List<VirtualMachine> archiveMachine = new();

    /*
        Queue<T>:
            1. Enqueue(item) - положить элемент в конец очереди
            2. Dequeue() - извлечь и удалить из начала очереди

        HashSet<T>:
            1. Add(item) - пытается добавить эл-т. Если элемента не было, добавляет и возвращает true. 
            если элемент уже есть, ничего не делает и возвращает true

        Dictionary<TKey, TValue>:
            1. Add(key, value) - связать ключ со значением. Выбрасывает исключение при дубликате ключа.
        
        List<T>:
            1. Add(item) - добавить элемент в конец списка
    */


    public event Action<VirtualMachine>? ServerStarted;
    public event Action<VirtualMachine, string>? ServerProvisiongFailed;

    public void RegisterVM(VirtualMachine vm)
    {
        if (!registryNames.Add(vm.HostName))
        {
            throw new InvalidOperationException(); // коллизия имен
        }
        archiveMachine.Add(vm);
        queueServers.Enqueue(vm);
    }

    public void ProvisionNext(Func<VirtualMachine, bool> saferyPolicy)
    {
        if (queueServers.Count == 0)
        {
            return;
        }

        var server = queueServers.Dequeue();
        if (saferyPolicy(server))
        {
            server.IsRunning = true;
            registryRunServers.Add(server.Id, server);
            ServerStarted?.Invoke(server);
        }
        else
        {
            ServerProvisiongFailed?.Invoke(server, "нарушена политика безопасности кластера");
        }
    }

    // аналитика

    public List<VirtualMachine> GetRunningServerByFilter(Func<VirtualMachine, bool> filter)
    {
        return registryRunServers.Values.Where(filter).ToList();
        // Values - отдает коллекцию только значений
        // Keys - отдает коллекцию только ключей
        // это св-ва, LINQ работает с объектами машин напрямую
    }

    public decimal CalculateTotalHourlyRevenue()
    {
        return registryRunServers.Values.Sum(vm => vm.CalculateActualHourlyRate()); // что делает values? это метод, или что вообще, что это такое?
    }

}
