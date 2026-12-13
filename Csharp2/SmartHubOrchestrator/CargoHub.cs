using System;

namespace Csharp2.SmartHubOrchestrator;

public class CargoHub
{
    Queue<Cargo> processingCargo = new(); // очередь на обработку грузов
    HashSet<string> idLog = new();
    List<Cargo> cargosArchive = new();
    Dictionary<int, Loader> registerLoaders = new();

    public event Action<Cargo>? OnTaskAssigned;
    public event Action<Cargo, string>? OnTaskFailed;
    public event Action<Cargo, string>? OnSystemEmergency;



    public async Task processNext(Func<Cargo, bool> filter) // зачем нам тут фильтр?
    {
        var cargo = processingCargo.Dequeue();

        foreach (var el in registerLoaders)
        {
            if (el.Value.assignCargo(cargo) || el.Value.CurrentUtilization == 0)
            {
                el.Value.setCargo(cargo);
                OnTaskAssigned?.Invoke(cargo);
                el.Value.TransportedCargo++;
            }
            else
            {
                processingCargo.Enqueue(cargo);
                OnTaskFailed?.Invoke(cargo, "ошибка! подходящего погрузчика нет.");
            }

            OnSystemEmergency?.Invoke(cargo, "неизвестная ошибка");
            // я не знаю как проверить у кого меньше всего тек занятость. через проходом циклом?

        }
    }

    public void AddQueue(Cargo cargo)
    {
        processingCargo.Enqueue(cargo);
    }

    public List<Cargo> top3Heavy()
    {
        return cargosArchive.OrderByDescending(b => b.Weight).Take(3).ToList(); // хз как сравнивать опть же с другими элементами
    }

    public decimal totalProcessingCost<T>() where T : Cargo // как передать тип в метод?
    {
        return cargosArchive.OfType<T>().Sum(b => b.ProcessingCost);
    }

    public string NameHeavyLoader()
    {
        return registerLoaders.Values.OrderByDescending(b => b.TransportedCargo).Select(b => b.Name).FirstOrDefault();
    }

}

/*
    все методы мне помогла написать другая нейронка. ведь я не не думал про другие методы сортировок и отбора
*/

/*
    я фундаментально не понимаю где и как применять асихнронностьи токены отмены,
    видимо нужно остаться на этой теме столько же сколько и над делигатах и событиях..

*/