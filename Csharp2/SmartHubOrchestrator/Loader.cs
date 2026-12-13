using System;

namespace Csharp2.SmartHubOrchestrator;

public class Loader
{
    public int Id { get; }
    public string Name { get; }
    public int MaxLoadCapacity { get; } // максимальная грузоподъемность
    public int CurrentUtilization { get; } // текущая нагрузка
    public Cargo Cargo { get; private set; }
    public int TransportedCargo { get; set; }


    public Loader(int Id, int MaxLoadCapacity, string Name)
    {
        this.Id = Id;
        this.MaxLoadCapacity = MaxLoadCapacity;
        this.Name = Name;
    }

    public bool assignCargo(Cargo cargo)
    {
        if (cargo.Weight <= MaxLoadCapacity)
        {

            return true;
        }
        return false;
    }

    public void setCargo(Cargo cargo)
    {
        this.Cargo = cargo;
    }

}
