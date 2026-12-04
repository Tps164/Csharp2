using System;

namespace Csharp2.ITSupportDispatchHub;

public class SupportEngineer
{
    public int Id { get; } // id инженера
    public string Name { get; } // имя инженера
    public decimal MaxCapacity { get; } // максимальный предел суммерной нагрузки
    public decimal CurrentWorkload { get; private set; } // текущая нагрузка

    public SupportEngineer(int id, string name, decimal maxCapacity, decimal currentWorkLoad = 0m)
    {
        if (maxCapacity < 0 && name == null) throw new ArgumentException();
        Id = id;
        Name = name;
        MaxCapacity = maxCapacity;
        CurrentWorkload = currentWorkLoad;
    }

    public bool CanTakeIncident(Incident incident)
    {
        if (CurrentWorkload + incident.CalculateResolutionWeight() <= MaxCapacity) return true;
        return false;
    }

    public void AssignIncident(Incident incident)
    {
        CurrentWorkload += incident.Sevetity;
    }
}
