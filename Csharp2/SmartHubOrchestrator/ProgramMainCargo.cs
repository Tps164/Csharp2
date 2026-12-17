namespace Csharp2.SmartHubOrchestrator;

public class ProgramMainCargo
{
    public async static Task MainCargo()
    {
        CargoHub cargoHub = new();

        var l1 = new Loader(1, 1000, "озон");
        var l2 = new Loader(2, 500, "вб");
        var l3 = new Loader(3, 2000, "янд");


        List<Cargo> cargos = new()
        {
            new Cargo(1, 300, "Обычный"),
            new RefrigeratedCargo(3, 150, "Пластиковый"),
            new DangerousCargo(4, 600, "Топливо", 5),
            new DangerousCargo(5, 570, "Ядерный", 10),
            new RefrigeratedCargo(2, 900, "Стеклянный"),

        };

        foreach (var cargo in cargos)
        {
            cargoHub.AddQueue(cargo);
        }

        Console.WriteLine($"топ 3 тяж груза: ");
        var list = cargoHub.top3Heavy();
        foreach (var cargo in list)
        {
            Console.WriteLine($"id {cargo.Id}, weight: {cargo.Weight}, type {cargo.Type}");
        }

        Console.WriteLine($"суммарная стоимости обработки всех грузов: {cargoHub.totalProcessingCost<RefrigeratedCargo>()}");

        Console.WriteLine($"имя погрузчика, перевзшего больше всего грузов: {cargoHub.NameHeavyLoader()}");

    }
    /*
     * я абсолютно не понимаю как применять и где применять async
     * дай задание другому чату продолжжить с этой работы, расскажи ему условие че мы делем
     * (объядени тот промт(чтобы он со мной продолжил также как и ты. и скажи что я щас ему пришлю вот это решение.
     * спасибо за все
     */
}