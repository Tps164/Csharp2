This file is a merged representation of the entire codebase, combined into a single document by Repomix.

# File Summary

## Purpose
This file contains a packed representation of the entire repository's contents.
It is designed to be easily consumable by AI systems for analysis, code review,
or other automated processes.

## File Format
The content is organized as follows:
1. This summary section
2. Repository information
3. Directory structure
4. Repository files (if enabled)
5. Multiple file entries, each consisting of:
  a. A header with the file path (## File: path/to/file)
  b. The full contents of the file in a code block

## Usage Guidelines
- This file should be treated as read-only. Any changes should be made to the
  original repository files, not this packed version.
- When processing this file, use the file path to distinguish
  between different files in the repository.
- Be aware that this file may contain sensitive information. Handle it with
  the same level of security as you would the original repository.

## Notes
- Some files may have been excluded based on .gitignore rules and Repomix's configuration
- Binary files are not included in this packed representation. Please refer to the Repository Structure section for a complete list of file paths, including binary files
- Files matching patterns in .gitignore are excluded
- Files matching default ignore patterns are excluded
- Files are sorted by Git change count (files with more changes are at the bottom)

# Directory Structure
```
Csharp2/
  bin/
    Debug/
      net10.0/
        Csharp2.deps.json
        Csharp2.dll
        Csharp2.exe
        Csharp2.pdb
        Csharp2.runtimeconfig.json
  EmployeeAnalytics/
    Employee.cs
    GameEngine.cs
  MagicShop/
    Amulet.cs
    Artifact.cs
    ArtifactMain.cs
    MagicShop.cs
    Main1.cs
    Staff.cs
  obj/
    Debug/
      net10.0/
        ref/
          Csharp2.dll
        refint/
          Csharp2.dll
        .NETCoreApp,Version=v10.0.AssemblyAttributes.cs
        apphost.exe
        Csharp2.AssemblyInfo.cs
        Csharp2.AssemblyInfoInputs.cache
        Csharp2.assets.cache
        Csharp2.csproj.BuildWithSkipAnalyzers
        Csharp2.csproj.CoreCompileInputs.cache
        Csharp2.csproj.FileListAbsolute.txt
        Csharp2.csproj.Up2Date
        Csharp2.dll
        Csharp2.GeneratedMSBuildEditorConfig.editorconfig
        Csharp2.genruntimeconfig.cache
        Csharp2.GlobalUsings.g.cs
        Csharp2.pdb
        Csharp2.sourcelink.json
    Csharp2.csproj.nuget.dgspec.json
    Csharp2.csproj.nuget.g.props
    Csharp2.csproj.nuget.g.targets
    project.assets.json
    project.nuget.cache
  SupportSystem/
    SupportSystem.cs
  Theory/
    DelegatesAndEvents/
      Delegates.cs
      Events.cs
      StockExchengeMonitor.cs
    Strategy/
      Strategies/
        Broom.cs
        IWeapon.cs
        Plunger.cs
        WaterGun.cs
      BadPrimer.cs
      Hero.cs
      Program.cs
  Csharp2.csproj
.gitignore
Csharp2.slnx
```

# Files

## File: Csharp2/Theory/DelegatesAndEvents/Delegates.cs
```csharp
using Csharp2.EmployeeAnalytics;
using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.Theory.DelegatesAndEvents
{
    internal class delegates
    {
        /*
        Делегаты - это ссылки на методы
        Есть два вида делегатов:
        1. Singlecast - ссылается на один метод
        2. Multicast - ссылается на несколько методов одновременно(с одинаковой сингатурой)
        
        Если наш код не может быть исполнен без вызова внешнего кода, то нужно выбрать делигат. Че это значит?
        
        */

        // не понял зачем нужны делигаты и где их применять


        public delegate void NoParameters();

        public delegate string WithParameters(string name1, string name2);

        static void Main()
        {
            // без параметров
            NoParameters noPrm = new(ShowMassage1); // Singlecast

            noPrm += ShowMassage3; // Multicast // можем прибавлять и удалять методы

            noPrm(); // вызов

            Console.ReadLine();

            // с параметрами
            WithParameters withPrm = new(ShowMassage2);

            string value = withPrm("Boris", "Ivan");

            Console.WriteLine(value);

            Console.ReadLine();

            // с анонимной функцией
            NoParameters noPrm2 = delegate ()
            { // чтобы не выносить логику в отд метод, можно сделать так
                Console.WriteLine($"Have fun!");
            };

            // noPrm2();

            Test(noPrm2);

            Console.ReadLine();
        }

        private static void Test(NoParameters noPrm)
        { // можно просить делегат в параметрах(т.к. это тип данных)
            noPrm2();
        }

        private static void ShowMassage1()
        {
            Console.WriteLine("Have fun!");
        }

        private static void ShowMassage3() => Console.WriteLine($"See you!");

        private static string ShowMassage2(string name1, string name2)
        {
            Console.WriteLine($"{name1}, {name2} Have fun!");

            return "hey sigma";
        }



        // классный пример (я тож его плохо понял)

        // ДЕЛИГАТ

        enum Position
        { // перечесление с должностями компании
            Manager,
            VicePresident
        }

        class Employee
        { // класс сотрудники с свойствами должности и бонусом(скоко денег получит сотр в конце года)
            public Position Position { get; set; }

            public int Bonus { get; set; }
        }

        public delegate int CalculateBonus(Position position);
        // делегат, который хранит ссылку на метод(который принимает позицию сотрудника,
        // и высчитывает годовой бонус(int)).
        // У каждого сотрудника в зависимости от должности будет разный годовой бонус

        public CalculateBonus CalculateBonusForEmployee { get; set; } // свойство с типом нашего делегета, ждем от внешнего кода, метод с заданной сигнатурой

        private void CalculateBonus(IEnumerable<Employee> employees)
        {
            foreach (var item in employees)
            {
                employees.Bonus = CalculateBonusForEmployee(employee.Position); // расчитываем бонус для каждого сотрудника
            }
        }

        // просим код из вне, помочь нам с расчетом бонуса(без это помощи наш метод не сможет обойтись)


        // СОБЫТИЕ

        class Employee
        {
            public int Id { get; set; }
        }

        public delegate void Congratulate(int employeeId); // делигат

        public event Congratulate Congratulated; // событие

        public void CongratulateEmployees(Ienumerable<Employee> employees)
        {
            foreach (Employee employee in employees)
            {
                // ... код бизнес логики... (начисление премии, рассылка, выдача путевок) (все что необходимо сделать, делаем сами. Помощь из вне не нужна)

                // оповещение
                Congratulated(employee.Id); // оповещяем через событие всех, что сотрудник с Id, поздравлен 
            }
        }

        // Не зависим от внешней логики. В таких случаеях уместно событие а не делигат
    }
}

/*
Событие: нет возвращаемого значения
        вызов может сделан токо из внутри класса где объявлено событие(снаруже нельзя)
        событие может быть объявлено на уровне интерфэйса

Делигат: есть возвращаемое значение
        возможен вызов извне
        нельзя исп в интерфэйсах
        могут быть переданы в параметрах метода

ЕСЛИ НЕ ПОНЯТНО ЧТО БРАТЬ, БЕРИ СОБЫТИЕ
*/

/*
public delegate void Congratulate(int employeeId);
public interface IMeneger
{
    event Congratulate Congratulated;
}
*/
```

## File: Csharp2/Theory/DelegatesAndEvents/Events.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.Theory.DelegatesAndEvents
{
    internal class Events
    {
    }
}
```

## File: Csharp2/Theory/DelegatesAndEvents/StockExchengeMonitor.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.Theory.DelegatesAndEvents
{

    // пример(так и ни че не понял)

    internal class StockExchengeMonitor
    {
        public delegate void PriceChange(int price);

        public PriceChange PriceChangeHandler { get; set; }

        public void Start()
        {
            while (true)
            {
                int bankOfAmericaPrice = (new Random()).Next(100); // Linq?

                PriceChangeHandler(bankOfAmericaPrice);
                Thread.Sleep(2000); // ждем 2 сек и вновь опрашиваем
            }
        }

        public static void Main(string[] args)
        {
            StockExchengeMonitor stockExchengeMonitor = new StockExchengeMonitor();

            stockExchengeMonitor.PriceChangeHandler = ShowPrice;
            stockExchengeMonitor.Start();

        }

        public static void ShowPrice(int price)
        {
            Console.WriteLine($"New price is: {price}");
        }
    }
}
```

## File: Csharp2/Theory/Strategy/Strategies/Broom.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.Theory.Strategy
{
    internal class Broom
    {
    }
}
```

## File: Csharp2/Theory/Strategy/Strategies/IWeapon.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.Theory.Strategy
{
    internal interface Interface1
    {
    }
}
```

## File: Csharp2/Theory/Strategy/Strategies/Plunger.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.Theory.Strategy
{
    internal class Plunger
    {
    }
}
```

## File: Csharp2/Theory/Strategy/Strategies/WaterGun.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.Theory.Strategy
{
    internal class WaterGun
    {
    }
}
```

## File: Csharp2/Theory/Strategy/BadPrimer.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.Theory.Strategy
{
    internal class Hero
    {
        public String Name = "Сквидвард";
        
        public void Attack(GunType gunType) {
            Console.WriteLine($"{Name} грозно стоит");
        
            switch(gunType) {
                case GunType.WaterGun:
                    Console.WriteLine($"{Name} нападает водяным пистолетом");
                    break;
                
                case GunType.Plunger:
                    Console.WriteLine($"{Name} нападает вантузом");
                    break;
                
                case GunType.Broom:
                    Console.WriteLine($"{Name} нападает веником");
                    break;
                
            }

            Console.WriteLine($"{Name} перестрает грозно стоять");


    }
}
```

## File: Csharp2/Theory/Strategy/Hero.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.Theory.Strategy
{
    internal class Hero
    {
    }
}
```

## File: Csharp2/Theory/Strategy/Program.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.Theory.Strategy
{
    internal class Program
    {
    }
}
```

## File: Csharp2/bin/Debug/net10.0/Csharp2.deps.json
```json
{
  "runtimeTarget": {
    "name": ".NETCoreApp,Version=v10.0",
    "signature": ""
  },
  "compilationOptions": {},
  "targets": {
    ".NETCoreApp,Version=v10.0": {
      "Csharp2/1.0.0": {
        "runtime": {
          "Csharp2.dll": {}
        }
      }
    }
  },
  "libraries": {
    "Csharp2/1.0.0": {
      "type": "project",
      "serviceable": false,
      "sha512": ""
    }
  }
}
```

## File: Csharp2/bin/Debug/net10.0/Csharp2.runtimeconfig.json
```json
{
  "runtimeOptions": {
    "tfm": "net10.0",
    "framework": {
      "name": "Microsoft.NETCore.App",
      "version": "10.0.0"
    },
    "configProperties": {
      "System.Runtime.Serialization.EnableUnsafeBinaryFormatterSerialization": false
    }
  }
}
```

## File: Csharp2/EmployeeAnalytics/Employee.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.EmployeeAnalytics
{
    internal class Employee
    {
        // Используем авто-свойства для всех данных
        public string Name { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; } // Для денег лучше использовать decimal, а не int
        public int Age { get; set; }
        public bool IsActive { get; set; }

        // Конструктор
        public Employee(string name, string department, decimal salary, int age, bool isActive)
        {
            Name = name;
            Department = department;
            Salary = salary;
            Age = age;
            IsActive = isActive;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Имя: {Name}, Отдел: {Department}, Зарплата: {Salary}, Возраст: {Age}, Активен: {IsActive}");
        }
    }
}
```

## File: Csharp2/EmployeeAnalytics/GameEngine.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.EmployeeAnalytics
{
    internal class GameEngine
    {
        List<Employee> employees = new List<Employee>(); // динамический - который безграниц(сам увеличивается?)

        public void AverageEmployee()
        {
            var averageEmployee = employees
                .Where(x => x.IsActive == true && x.Salary > 70000)
                .OrderBy(x => x.Age);

            Console.WriteLine("Выборка активных сотрудников с зарплатой более 70к: \n");
            foreach(var i in averageEmployee)
            {
                i.ShowInfo();
            }
        }

        public void UniqueDepartments()
        {
            var uniqueDepartments = employees
                .Select(x => x.Department)
                .Distinct()
                .OrderBy(x => x)  // сортируй саму эту строку по ее значению
                .ToList();

            Console.WriteLine("Список всех уникальных названий отделов: \n");
            foreach(var i in uniqueDepartments)
            {
                Console.WriteLine(i);
            }
        }

        public void GroupingByDepartments()
        {
            var groups = employees.GroupBy(x => x.Department);

            foreach(var group in groups)
            {
                Console.WriteLine($"Отдел: {group.Key}");
                Console.WriteLine($"Колво сотрудников: {group.Count()}");
                Console.WriteLine($"Средняя зарплата: {group.Average(x => x.Salary)}");
                Console.WriteLine();
            }
        }

        public void fdsf()
        {
            var hasYoung = employees.Any(x => x.Age < 21);
            var hrAllRich = employees.Where(x => x.Department == "HR").All(x => x.Salary > 30000);

            Console.WriteLine($"Есть ли сотрудники младше 21: {hasYoung}");
            Console.WriteLine($"У всех ли в HR зарплата >30к {hrAllRich}");
        }

        public void Top3HighestPaidEmployees()
        {
            var topEmployees = employees
                .Where(x => x.IsActive && x.Age > 25)       // 1. Только работающие и старше 25
                .OrderByDescending(x => x.Salary)          // 2. Сортируем по зарплате (от большего к меньшему)
                .Take(3)                                   // 3. Берем ровно топ-3
                .ToList();                                 // 4. Упаковываем в реальный список

            Console.WriteLine("--- Топ-3 самых высокооплачиваемых сотрудника (старше 25) ---");
            foreach (var emp in topEmployees)
            {
                emp.ShowInfo(); // Выводим каждого топ-сотрудника
            }
        }


    }
}
```

## File: Csharp2/MagicShop/Amulet.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.MagicShop.MagicShop
{
    internal class Amulet : Artifact
    {
        private string element;

        public Amulet(string name, decimal price, int power, string rarity, string element) : base(name, price, power, rarity)
        {
            this.element = element;
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Element: {element}");
        }
    }
}
```

## File: Csharp2/MagicShop/Artifact.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.MagicShop.MagicShop
{
    internal abstract class Artifact
    {
        private string Name { get; set; }
        private decimal price { get; set; }
        private int power;
        private string rarity;
        

        public Artifact(string name, decimal price, int power, string rarity)
        {
            Name = name;
            this.price = price;
            this.power = power;
            this.rarity = rarity;
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine($"Name: {Name}, Price: {price}, Power: {power}, Rarity: {rarity}");
        }

        public string GetRarity()
        {
            return this.rarity;
        }

        public int GetPower()
        {
            return this.power;
        }

        public decimal GetPrice()
        {
            return this.price;
        }

    }
}
```

## File: Csharp2/MagicShop/ArtifactMain.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.MagicShop.MagicShop
{
    internal class ArtifactMain
    {
        public static void ArtifactMain1()
        {
            MagicShop shop = new MagicShop();

            shop.AddArtifact(new Staff("Посох лоховской", 500, 41, "Легендарный", 100));
            shop.AddArtifact(new Amulet("Амулет крутой", 1000, 7, "Эпический", "Звезда"));
            shop.AddArtifact(new Staff("Посох крутой", 3200, 3217, "Эпический", 5100));
            shop.AddArtifact(new Staff("Посох сигмы", 155400, 75, "Редкий", 14200));
            shop.AddArtifact(new Amulet("Амулет отстойный", 10, 17, "Нищий", "Мусор"));

            shop.ShowInventory();

            shop.GetArtifactByCategory("Эпический");

            shop.GetMostPowerful();

            shop.GetTotalShopValue();

            shop.ShowItemsByCategory();

            shop.HasItemMoreExpensiveThan(100);

            shop.ShowTopChear(3);
        }
    }
}
```

## File: Csharp2/MagicShop/MagicShop.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.MagicShop
{
    internal class MagicShop
    {
        public List<Artifact> inventory = new List<Artifact>();

       
        public void AddArtifact(Artifact artifact)
        {
            inventory.Add(artifact);
        }

        public void ShowInventory()
        {
            foreach (var artifact in inventory)
            {
                artifact.ShowInfo();
            }
        }

        public void GetArtifactByCategory(string rarity)
        {
            var j = inventory.Where(x => x.GetRarity() == rarity).ToList();
            
            Console.WriteLine("По редкости: \n");
            foreach(var i in j)
            {
                i.ShowInfo();
            } 
        }

        public void GetMostPowerful()
        {
            var j = inventory.OrderByDescending(x => x.GetPower()).FirstOrDefault();

            if(j != null)
            {
                Console.WriteLine($"Самый мощный артефакт в магазине: \n");
                j.ShowInfo();
            }
        }

        public void GetTotalShopValue()
        {
            var sum = inventory.Sum(x => x.GetPrice());
            Console.WriteLine($"Общая стоимость всех товаров на складе: {sum}");
        }

        public void ShowItemsByCategory()
        {
            var groups = inventory.GroupBy(x => x.GetRarity());

            foreach(var group in groups)
            {
                Console.WriteLine($"Редкость: {group.Key}");
                foreach(var item in group)
                {
                    item.ShowInfo();
                }
            }
        }

        public bool HasItemMoreExpensiveThan(decimal targetPrice)
        {
            return inventory.Any(x => x.GetPrice() > targetPrice);

        }

        public void ShowTopChear(int count)
        {
            var cheapItems = inventory.OrderBy(x => x.GetPrice()).Take(count);

            Console.WriteLine($"Топ {count} самых дешевых товаров: ");
            foreach(var item in cheapItems)
            {
                item.ShowInfo();
            }
        }

        
    }
}
```

## File: Csharp2/MagicShop/Main1.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.MagicShop
{
    internal class Main1
    {
        public static void Main()
        {
            ArtifactMain.ArtifactMain1();
        }
    }
}
```

## File: Csharp2/MagicShop/Staff.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.MagicShop
{
    internal class Staff : Artifact
    {
        private int manaBonus;

        public Staff(string name, decimal price, int power, string rarity, int manaBonus) : base(name, price, power, rarity)
        {
            this.manaBonus = manaBonus;
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Mana Bonus: {manaBonus}");
        }
    }
}
```

## File: Csharp2/obj/Debug/net10.0/.NETCoreApp,Version=v10.0.AssemblyAttributes.cs
```csharp
// <autogenerated />
using System;
using System.Reflection;
[assembly: global::System.Runtime.Versioning.TargetFrameworkAttribute(".NETCoreApp,Version=v10.0", FrameworkDisplayName = ".NET 10.0")]
```

## File: Csharp2/obj/Debug/net10.0/Csharp2.csproj.BuildWithSkipAnalyzers
```

```

## File: Csharp2/obj/Debug/net10.0/Csharp2.csproj.CoreCompileInputs.cache
```
f21e9ff90bcbe0e35693e4ccc02b23e997dcc928d45adb8c6bb6ab867bba53a9
```

## File: Csharp2/obj/Debug/net10.0/Csharp2.csproj.Up2Date
```

```

## File: Csharp2/obj/Debug/net10.0/Csharp2.GeneratedMSBuildEditorConfig.editorconfig
```
is_global = true
build_property.TargetFramework = net10.0
build_property.TargetFrameworkIdentifier = .NETCoreApp
build_property.TargetFrameworkVersion = v10.0
build_property.TargetPlatformMinVersion = 
build_property.UsingMicrosoftNETSdkWeb = 
build_property.ProjectTypeGuids = 
build_property.InvariantGlobalization = 
build_property.PlatformNeutralAssembly = 
build_property.EnforceExtendedAnalyzerRules = 
build_property.EntryPointFilePath = 
build_property._SupportedPlatformList = Linux,macOS,Windows
build_property.RootNamespace = Csharp2
build_property.ProjectDir = C:\Users\m9789\source\repos\Csharp2\Csharp2\
build_property.EnableComHosting = 
build_property.EnableGeneratedComInterfaceComImportInterop = 
build_property.EffectiveAnalysisLevelStyle = 10.0
build_property.EnableCodeStyleSeverity =
```

## File: Csharp2/obj/Debug/net10.0/Csharp2.genruntimeconfig.cache
```
dc7337e317df8ef2c5ffdb49314aa99ea257dae86f3d7550ed6e28ac52323861
```

## File: Csharp2/obj/Debug/net10.0/Csharp2.GlobalUsings.g.cs
```csharp
// <auto-generated/>
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
```

## File: Csharp2/obj/Csharp2.csproj.nuget.dgspec.json
```json
{
  "format": 1,
  "restore": {
    "C:\\Users\\m9789\\source\\repos\\Csharp2\\Csharp2\\Csharp2.csproj": {}
  },
  "projects": {
    "C:\\Users\\m9789\\source\\repos\\Csharp2\\Csharp2\\Csharp2.csproj": {
      "version": "1.0.0",
      "restore": {
        "projectUniqueName": "C:\\Users\\m9789\\source\\repos\\Csharp2\\Csharp2\\Csharp2.csproj",
        "projectName": "Csharp2",
        "projectPath": "C:\\Users\\m9789\\source\\repos\\Csharp2\\Csharp2\\Csharp2.csproj",
        "packagesPath": "C:\\Users\\m9789\\.nuget\\packages\\",
        "outputPath": "C:\\Users\\m9789\\source\\repos\\Csharp2\\Csharp2\\obj\\",
        "projectStyle": "PackageReference",
        "fallbackFolders": [
          "C:\\Program Files (x86)\\Microsoft Visual Studio\\Shared\\NuGetPackages"
        ],
        "configFilePaths": [
          "C:\\Users\\m9789\\AppData\\Roaming\\NuGet\\NuGet.Config",
          "C:\\Program Files (x86)\\NuGet\\Config\\Microsoft.VisualStudio.FallbackLocation.config",
          "C:\\Program Files (x86)\\NuGet\\Config\\Microsoft.VisualStudio.Offline.config"
        ],
        "originalTargetFrameworks": [
          "net10.0"
        ],
        "sources": {
          "C:\\Program Files (x86)\\Microsoft SDKs\\NuGetPackages\\": {},
          "https://api.nuget.org/v3/index.json": {}
        },
        "frameworks": {
          "net10.0": {
            "framework": "net10.0",
            "targetAlias": "net10.0",
            "projectReferences": {}
          }
        },
        "warningProperties": {
          "warnAsError": [
            "NU1605"
          ]
        },
        "restoreAuditProperties": {
          "enableAudit": "true",
          "auditLevel": "low",
          "auditMode": "all"
        },
        "SdkAnalysisLevel": "10.0.400"
      },
      "frameworks": {
        "net10.0": {
          "framework": "net10.0",
          "targetAlias": "net10.0",
          "imports": [
            "net461",
            "net462",
            "net47",
            "net471",
            "net472",
            "net48",
            "net481"
          ],
          "assetTargetFallback": true,
          "warn": true,
          "frameworkReferences": {
            "Microsoft.NETCore.App": {
              "privateAssets": "all"
            }
          },
          "runtimeIdentifierGraphPath": "C:\\Program Files\\dotnet\\sdk\\10.0.401/PortableRuntimeIdentifierGraph.json",
          "packagesToPrune": {
            "Microsoft.CSharp": "(,4.7.32767]",
            "Microsoft.VisualBasic": "(,10.4.32767]",
            "Microsoft.Win32.Primitives": "(,4.3.32767]",
            "Microsoft.Win32.Registry": "(,5.0.32767]",
            "runtime.any.System.Collections": "(,4.3.32767]",
            "runtime.any.System.Diagnostics.Tools": "(,4.3.32767]",
            "runtime.any.System.Diagnostics.Tracing": "(,4.3.32767]",
            "runtime.any.System.Globalization": "(,4.3.32767]",
            "runtime.any.System.Globalization.Calendars": "(,4.3.32767]",
            "runtime.any.System.IO": "(,4.3.32767]",
            "runtime.any.System.Reflection": "(,4.3.32767]",
            "runtime.any.System.Reflection.Extensions": "(,4.3.32767]",
            "runtime.any.System.Reflection.Primitives": "(,4.3.32767]",
            "runtime.any.System.Resources.ResourceManager": "(,4.3.32767]",
            "runtime.any.System.Runtime": "(,4.3.32767]",
            "runtime.any.System.Runtime.Handles": "(,4.3.32767]",
            "runtime.any.System.Runtime.InteropServices": "(,4.3.32767]",
            "runtime.any.System.Text.Encoding": "(,4.3.32767]",
            "runtime.any.System.Text.Encoding.Extensions": "(,4.3.32767]",
            "runtime.any.System.Threading.Tasks": "(,4.3.32767]",
            "runtime.any.System.Threading.Timer": "(,4.3.32767]",
            "runtime.aot.System.Collections": "(,4.3.32767]",
            "runtime.aot.System.Diagnostics.Tools": "(,4.3.32767]",
            "runtime.aot.System.Diagnostics.Tracing": "(,4.3.32767]",
            "runtime.aot.System.Globalization": "(,4.3.32767]",
            "runtime.aot.System.Globalization.Calendars": "(,4.3.32767]",
            "runtime.aot.System.IO": "(,4.3.32767]",
            "runtime.aot.System.Reflection": "(,4.3.32767]",
            "runtime.aot.System.Reflection.Extensions": "(,4.3.32767]",
            "runtime.aot.System.Reflection.Primitives": "(,4.3.32767]",
            "runtime.aot.System.Resources.ResourceManager": "(,4.3.32767]",
            "runtime.aot.System.Runtime": "(,4.3.32767]",
            "runtime.aot.System.Runtime.Handles": "(,4.3.32767]",
            "runtime.aot.System.Runtime.InteropServices": "(,4.3.32767]",
            "runtime.aot.System.Text.Encoding": "(,4.3.32767]",
            "runtime.aot.System.Text.Encoding.Extensions": "(,4.3.32767]",
            "runtime.aot.System.Threading.Tasks": "(,4.3.32767]",
            "runtime.aot.System.Threading.Timer": "(,4.3.32767]",
            "runtime.debian.8-x64.runtime.native.System": "(,4.3.32767]",
            "runtime.debian.8-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
            "runtime.debian.8-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
            "runtime.debian.8-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
            "runtime.debian.8-x64.runtime.native.System.Security.Cryptography": "(,4.3.32767]",
            "runtime.debian.8-x64.runtime.native.System.Security.Cryptography.OpenSsl": "(,4.3.32767]",
            "runtime.debian.9-x64.runtime.native.System": "(,4.3.32767]",
            "runtime.debian.9-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
            "runtime.debian.9-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
            "runtime.debian.9-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
            "runtime.fedora.23-x64.runtime.native.System": "(,4.3.32767]",
            "runtime.fedora.23-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
            "runtime.fedora.23-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
            "runtime.fedora.23-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
            "runtime.fedora.23-x64.runtime.native.System.Security.Cryptography": "(,4.3.32767]",
            "runtime.fedora.23-x64.runtime.native.System.Security.Cryptography.OpenSsl": "(,4.3.32767]",
            "runtime.fedora.24-x64.runtime.native.System": "(,4.3.32767]",
            "runtime.fedora.24-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
            "runtime.fedora.24-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
            "runtime.fedora.24-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
            "runtime.fedora.24-x64.runtime.native.System.Security.Cryptography": "(,4.3.32767]",
            "runtime.fedora.24-x64.runtime.native.System.Security.Cryptography.OpenSsl": "(,4.3.32767]",
            "runtime.fedora.27-x64.runtime.native.System": "(,4.3.32767]",
            "runtime.fedora.27-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
            "runtime.fedora.27-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
            "runtime.fedora.27-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
            "runtime.fedora.28-x64.runtime.native.System": "(,4.3.32767]",
            "runtime.fedora.28-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
            "runtime.fedora.28-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
            "runtime.fedora.28-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
            "runtime.opensuse.13.2-x64.runtime.native.System": "(,4.3.32767]",
            "runtime.opensuse.13.2-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
            "runtime.opensuse.13.2-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
            "runtime.opensuse.13.2-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
            "runtime.opensuse.13.2-x64.runtime.native.System.Security.Cryptography": "(,4.3.32767]",
            "runtime.opensuse.13.2-x64.runtime.native.System.Security.Cryptography.OpenSsl": "(,4.3.32767]",
            "runtime.opensuse.42.1-x64.runtime.native.System": "(,4.3.32767]",
            "runtime.opensuse.42.1-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
            "runtime.opensuse.42.1-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
            "runtime.opensuse.42.1-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
            "runtime.opensuse.42.1-x64.runtime.native.System.Security.Cryptography": "(,4.3.32767]",
            "runtime.opensuse.42.1-x64.runtime.native.System.Security.Cryptography.OpenSsl": "(,4.3.32767]",
            "runtime.opensuse.42.3-x64.runtime.native.System": "(,4.3.32767]",
            "runtime.opensuse.42.3-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
            "runtime.opensuse.42.3-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
            "runtime.opensuse.42.3-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
            "runtime.osx.10.10-x64.runtime.native.System": "(,4.3.32767]",
            "runtime.osx.10.10-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
            "runtime.osx.10.10-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
            "runtime.osx.10.10-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
            "runtime.osx.10.10-x64.runtime.native.System.Security.Cryptography": "(,4.3.32767]",
            "runtime.osx.10.10-x64.runtime.native.System.Security.Cryptography.Apple": "(,4.3.32767]",
            "runtime.osx.10.10-x64.runtime.native.System.Security.Cryptography.OpenSsl": "(,4.3.32767]",
            "runtime.rhel.7-x64.runtime.native.System": "(,4.3.32767]",
            "runtime.rhel.7-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
            "runtime.rhel.7-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
            "runtime.rhel.7-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
            "runtime.rhel.7-x64.runtime.native.System.Security.Cryptography": "(,4.3.32767]",
            "runtime.rhel.7-x64.runtime.native.System.Security.Cryptography.OpenSsl": "(,4.3.32767]",
            "runtime.ubuntu.14.04-x64.runtime.native.System": "(,4.3.32767]",
            "runtime.ubuntu.14.04-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
            "runtime.ubuntu.14.04-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
            "runtime.ubuntu.14.04-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
            "runtime.ubuntu.14.04-x64.runtime.native.System.Security.Cryptography": "(,4.3.32767]",
            "runtime.ubuntu.14.04-x64.runtime.native.System.Security.Cryptography.OpenSsl": "(,4.3.32767]",
            "runtime.ubuntu.16.04-x64.runtime.native.System": "(,4.3.32767]",
            "runtime.ubuntu.16.04-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
            "runtime.ubuntu.16.04-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
            "runtime.ubuntu.16.04-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
            "runtime.ubuntu.16.04-x64.runtime.native.System.Security.Cryptography": "(,4.3.32767]",
            "runtime.ubuntu.16.04-x64.runtime.native.System.Security.Cryptography.OpenSsl": "(,4.3.32767]",
            "runtime.ubuntu.16.10-x64.runtime.native.System": "(,4.3.32767]",
            "runtime.ubuntu.16.10-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
            "runtime.ubuntu.16.10-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
            "runtime.ubuntu.16.10-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
            "runtime.ubuntu.16.10-x64.runtime.native.System.Security.Cryptography": "(,4.3.32767]",
            "runtime.ubuntu.16.10-x64.runtime.native.System.Security.Cryptography.OpenSsl": "(,4.3.32767]",
            "runtime.ubuntu.18.04-x64.runtime.native.System": "(,4.3.32767]",
            "runtime.ubuntu.18.04-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
            "runtime.ubuntu.18.04-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
            "runtime.ubuntu.18.04-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
            "runtime.unix.Microsoft.Win32.Primitives": "(,4.3.32767]",
            "runtime.unix.System.Console": "(,4.3.32767]",
            "runtime.unix.System.Diagnostics.Debug": "(,4.3.32767]",
            "runtime.unix.System.IO.FileSystem": "(,4.3.32767]",
            "runtime.unix.System.Net.Primitives": "(,4.3.32767]",
            "runtime.unix.System.Net.Sockets": "(,4.3.32767]",
            "runtime.unix.System.Private.Uri": "(,4.3.32767]",
            "runtime.unix.System.Runtime.Extensions": "(,4.3.32767]",
            "runtime.win.Microsoft.Win32.Primitives": "(,4.3.32767]",
            "runtime.win.System.Console": "(,4.3.32767]",
            "runtime.win.System.Diagnostics.Debug": "(,4.3.32767]",
            "runtime.win.System.IO.FileSystem": "(,4.3.32767]",
            "runtime.win.System.Net.Primitives": "(,4.3.32767]",
            "runtime.win.System.Net.Sockets": "(,4.3.32767]",
            "runtime.win.System.Runtime.Extensions": "(,4.3.32767]",
            "runtime.win10-arm-aot.runtime.native.System.IO.Compression": "(,4.0.32767]",
            "runtime.win10-arm64.runtime.native.System.IO.Compression": "(,4.3.32767]",
            "runtime.win10-x64-aot.runtime.native.System.IO.Compression": "(,4.0.32767]",
            "runtime.win10-x86-aot.runtime.native.System.IO.Compression": "(,4.0.32767]",
            "runtime.win7-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
            "runtime.win7-x86.runtime.native.System.IO.Compression": "(,4.3.32767]",
            "runtime.win7.System.Private.Uri": "(,4.3.32767]",
            "runtime.win8-arm.runtime.native.System.IO.Compression": "(,4.3.32767]",
            "System.AppContext": "(,4.3.32767]",
            "System.Buffers": "(,5.0.32767]",
            "System.Collections": "(,4.3.32767]",
            "System.Collections.Concurrent": "(,4.3.32767]",
            "System.Collections.Immutable": "(,10.0.32767]",
            "System.Collections.NonGeneric": "(,4.3.32767]",
            "System.Collections.Specialized": "(,4.3.32767]",
            "System.ComponentModel": "(,4.3.32767]",
            "System.ComponentModel.Annotations": "(,4.3.32767]",
            "System.ComponentModel.EventBasedAsync": "(,4.3.32767]",
            "System.ComponentModel.Primitives": "(,4.3.32767]",
            "System.ComponentModel.TypeConverter": "(,4.3.32767]",
            "System.Console": "(,4.3.32767]",
            "System.Data.Common": "(,4.3.32767]",
            "System.Data.DataSetExtensions": "(,4.4.32767]",
            "System.Diagnostics.Contracts": "(,4.3.32767]",
            "System.Diagnostics.Debug": "(,4.3.32767]",
            "System.Diagnostics.DiagnosticSource": "(,10.0.32767]",
            "System.Diagnostics.FileVersionInfo": "(,4.3.32767]",
            "System.Diagnostics.Process": "(,4.3.32767]",
            "System.Diagnostics.StackTrace": "(,4.3.32767]",
            "System.Diagnostics.TextWriterTraceListener": "(,4.3.32767]",
            "System.Diagnostics.Tools": "(,4.3.32767]",
            "System.Diagnostics.TraceSource": "(,4.3.32767]",
            "System.Diagnostics.Tracing": "(,4.3.32767]",
            "System.Drawing.Primitives": "(,4.3.32767]",
            "System.Dynamic.Runtime": "(,4.3.32767]",
            "System.Formats.Asn1": "(,10.0.32767]",
            "System.Formats.Tar": "(,10.0.32767]",
            "System.Globalization": "(,4.3.32767]",
            "System.Globalization.Calendars": "(,4.3.32767]",
            "System.Globalization.Extensions": "(,4.3.32767]",
            "System.IO": "(,4.3.32767]",
            "System.IO.Compression": "(,4.3.32767]",
            "System.IO.Compression.ZipFile": "(,4.3.32767]",
            "System.IO.FileSystem": "(,4.3.32767]",
            "System.IO.FileSystem.AccessControl": "(,4.4.32767]",
            "System.IO.FileSystem.DriveInfo": "(,4.3.32767]",
            "System.IO.FileSystem.Primitives": "(,4.3.32767]",
            "System.IO.FileSystem.Watcher": "(,4.3.32767]",
            "System.IO.IsolatedStorage": "(,4.3.32767]",
            "System.IO.MemoryMappedFiles": "(,4.3.32767]",
            "System.IO.Pipelines": "(,10.0.32767]",
            "System.IO.Pipes": "(,4.3.32767]",
            "System.IO.Pipes.AccessControl": "(,5.0.32767]",
            "System.IO.UnmanagedMemoryStream": "(,4.3.32767]",
            "System.Linq": "(,4.3.32767]",
            "System.Linq.AsyncEnumerable": "(,10.0.32767]",
            "System.Linq.Expressions": "(,4.3.32767]",
            "System.Linq.Parallel": "(,4.3.32767]",
            "System.Linq.Queryable": "(,4.3.32767]",
            "System.Memory": "(,5.0.32767]",
            "System.Net.Http": "(,4.3.32767]",
            "System.Net.Http.Json": "(,10.0.32767]",
            "System.Net.NameResolution": "(,4.3.32767]",
            "System.Net.NetworkInformation": "(,4.3.32767]",
            "System.Net.Ping": "(,4.3.32767]",
            "System.Net.Primitives": "(,4.3.32767]",
            "System.Net.Requests": "(,4.3.32767]",
            "System.Net.Security": "(,4.3.32767]",
            "System.Net.ServerSentEvents": "(,10.0.32767]",
            "System.Net.Sockets": "(,4.3.32767]",
            "System.Net.WebHeaderCollection": "(,4.3.32767]",
            "System.Net.WebSockets": "(,4.3.32767]",
            "System.Net.WebSockets.Client": "(,4.3.32767]",
            "System.Numerics.Vectors": "(,5.0.32767]",
            "System.ObjectModel": "(,4.3.32767]",
            "System.Private.DataContractSerialization": "(,4.3.32767]",
            "System.Private.Uri": "(,4.3.32767]",
            "System.Reflection": "(,4.3.32767]",
            "System.Reflection.DispatchProxy": "(,6.0.32767]",
            "System.Reflection.Emit": "(,4.7.32767]",
            "System.Reflection.Emit.ILGeneration": "(,4.7.32767]",
            "System.Reflection.Emit.Lightweight": "(,4.7.32767]",
            "System.Reflection.Extensions": "(,4.3.32767]",
            "System.Reflection.Metadata": "(,10.0.32767]",
            "System.Reflection.Primitives": "(,4.3.32767]",
            "System.Reflection.TypeExtensions": "(,4.3.32767]",
            "System.Resources.Reader": "(,4.3.32767]",
            "System.Resources.ResourceManager": "(,4.3.32767]",
            "System.Resources.Writer": "(,4.3.32767]",
            "System.Runtime": "(,4.3.32767]",
            "System.Runtime.CompilerServices.Unsafe": "(,7.0.32767]",
            "System.Runtime.CompilerServices.VisualC": "(,4.3.32767]",
            "System.Runtime.Extensions": "(,4.3.32767]",
            "System.Runtime.Handles": "(,4.3.32767]",
            "System.Runtime.InteropServices": "(,4.3.32767]",
            "System.Runtime.InteropServices.RuntimeInformation": "(,4.3.32767]",
            "System.Runtime.Loader": "(,4.3.32767]",
            "System.Runtime.Numerics": "(,4.3.32767]",
            "System.Runtime.Serialization.Formatters": "(,4.3.32767]",
            "System.Runtime.Serialization.Json": "(,4.3.32767]",
            "System.Runtime.Serialization.Primitives": "(,4.3.32767]",
            "System.Runtime.Serialization.Xml": "(,4.3.32767]",
            "System.Security.AccessControl": "(,6.0.32767]",
            "System.Security.Claims": "(,4.3.32767]",
            "System.Security.Cryptography.Algorithms": "(,4.3.32767]",
            "System.Security.Cryptography.Cng": "(,5.0.32767]",
            "System.Security.Cryptography.Csp": "(,4.3.32767]",
            "System.Security.Cryptography.Encoding": "(,4.3.32767]",
            "System.Security.Cryptography.OpenSsl": "(,5.0.32767]",
            "System.Security.Cryptography.Primitives": "(,4.3.32767]",
            "System.Security.Cryptography.X509Certificates": "(,4.3.32767]",
            "System.Security.Principal": "(,4.3.32767]",
            "System.Security.Principal.Windows": "(,5.0.32767]",
            "System.Security.SecureString": "(,4.3.32767]",
            "System.Text.Encoding": "(,4.3.32767]",
            "System.Text.Encoding.CodePages": "(,10.0.32767]",
            "System.Text.Encoding.Extensions": "(,4.3.32767]",
            "System.Text.Encodings.Web": "(,10.0.32767]",
            "System.Text.Json": "(,10.0.32767]",
            "System.Text.RegularExpressions": "(,4.3.32767]",
            "System.Threading": "(,4.3.32767]",
            "System.Threading.AccessControl": "(,10.0.32767]",
            "System.Threading.Channels": "(,10.0.32767]",
            "System.Threading.Overlapped": "(,4.3.32767]",
            "System.Threading.Tasks": "(,4.3.32767]",
            "System.Threading.Tasks.Dataflow": "(,10.0.32767]",
            "System.Threading.Tasks.Extensions": "(,5.0.32767]",
            "System.Threading.Tasks.Parallel": "(,4.3.32767]",
            "System.Threading.Thread": "(,4.3.32767]",
            "System.Threading.ThreadPool": "(,4.3.32767]",
            "System.Threading.Timer": "(,4.3.32767]",
            "System.ValueTuple": "(,4.5.32767]",
            "System.Xml.ReaderWriter": "(,4.3.32767]",
            "System.Xml.XDocument": "(,4.3.32767]",
            "System.Xml.XmlDocument": "(,4.3.32767]",
            "System.Xml.XmlSerializer": "(,4.3.32767]",
            "System.Xml.XPath": "(,4.3.32767]",
            "System.Xml.XPath.XDocument": "(,5.0.32767]"
          }
        }
      }
    }
  }
}
```

## File: Csharp2/obj/Csharp2.csproj.nuget.g.props
```
<?xml version="1.0" encoding="utf-8" standalone="no"?>
<Project ToolsVersion="14.0" xmlns="http://schemas.microsoft.com/developer/msbuild/2003">
  <PropertyGroup Condition=" '$(ExcludeRestorePackageImports)' != 'true' ">
    <RestoreSuccess Condition=" '$(RestoreSuccess)' == '' ">True</RestoreSuccess>
    <RestoreTool Condition=" '$(RestoreTool)' == '' ">NuGet</RestoreTool>
    <ProjectAssetsFile Condition=" '$(ProjectAssetsFile)' == '' ">$(MSBuildThisFileDirectory)project.assets.json</ProjectAssetsFile>
    <NuGetPackageRoot Condition=" '$(NuGetPackageRoot)' == '' ">$(UserProfile)\.nuget\packages\</NuGetPackageRoot>
    <NuGetPackageFolders Condition=" '$(NuGetPackageFolders)' == '' ">C:\Users\m9789\.nuget\packages\;C:\Program Files (x86)\Microsoft Visual Studio\Shared\NuGetPackages</NuGetPackageFolders>
    <NuGetProjectStyle Condition=" '$(NuGetProjectStyle)' == '' ">PackageReference</NuGetProjectStyle>
    <NuGetToolVersion Condition=" '$(NuGetToolVersion)' == '' ">7.0.0</NuGetToolVersion>
  </PropertyGroup>
  <ItemGroup Condition=" '$(ExcludeRestorePackageImports)' != 'true' ">
    <SourceRoot Include="C:\Users\m9789\.nuget\packages\" />
    <SourceRoot Include="C:\Program Files (x86)\Microsoft Visual Studio\Shared\NuGetPackages\" />
  </ItemGroup>
</Project>
```

## File: Csharp2/obj/Csharp2.csproj.nuget.g.targets
```
<?xml version="1.0" encoding="utf-8" standalone="no"?>
<Project ToolsVersion="14.0" xmlns="http://schemas.microsoft.com/developer/msbuild/2003" />
```

## File: Csharp2/obj/project.assets.json
```json
{
  "version": 4,
  "targets": {
    "net10.0": {}
  },
  "libraries": {},
  "projectFileDependencyGroups": {
    "net10.0": []
  },
  "packageFolders": {
    "C:\\Users\\m9789\\.nuget\\packages\\": {},
    "C:\\Program Files (x86)\\Microsoft Visual Studio\\Shared\\NuGetPackages": {}
  },
  "project": {
    "version": "1.0.0",
    "restore": {
      "projectUniqueName": "C:\\Users\\m9789\\source\\repos\\Csharp2\\Csharp2\\Csharp2.csproj",
      "projectName": "Csharp2",
      "projectPath": "C:\\Users\\m9789\\source\\repos\\Csharp2\\Csharp2\\Csharp2.csproj",
      "packagesPath": "C:\\Users\\m9789\\.nuget\\packages\\",
      "outputPath": "C:\\Users\\m9789\\source\\repos\\Csharp2\\Csharp2\\obj\\",
      "projectStyle": "PackageReference",
      "fallbackFolders": [
        "C:\\Program Files (x86)\\Microsoft Visual Studio\\Shared\\NuGetPackages"
      ],
      "configFilePaths": [
        "C:\\Users\\m9789\\AppData\\Roaming\\NuGet\\NuGet.Config",
        "C:\\Program Files (x86)\\NuGet\\Config\\Microsoft.VisualStudio.FallbackLocation.config",
        "C:\\Program Files (x86)\\NuGet\\Config\\Microsoft.VisualStudio.Offline.config"
      ],
      "originalTargetFrameworks": [
        "net10.0"
      ],
      "sources": {
        "C:\\Program Files (x86)\\Microsoft SDKs\\NuGetPackages\\": {},
        "https://api.nuget.org/v3/index.json": {}
      },
      "frameworks": {
        "net10.0": {
          "framework": "net10.0",
          "targetAlias": "net10.0",
          "projectReferences": {}
        }
      },
      "warningProperties": {
        "warnAsError": [
          "NU1605"
        ]
      },
      "restoreAuditProperties": {
        "enableAudit": "true",
        "auditLevel": "low",
        "auditMode": "all"
      },
      "SdkAnalysisLevel": "10.0.400"
    },
    "frameworks": {
      "net10.0": {
        "framework": "net10.0",
        "targetAlias": "net10.0",
        "imports": [
          "net461",
          "net462",
          "net47",
          "net471",
          "net472",
          "net48",
          "net481"
        ],
        "assetTargetFallback": true,
        "warn": true,
        "frameworkReferences": {
          "Microsoft.NETCore.App": {
            "privateAssets": "all"
          }
        },
        "runtimeIdentifierGraphPath": "C:\\Program Files\\dotnet\\sdk\\10.0.401/PortableRuntimeIdentifierGraph.json",
        "packagesToPrune": {
          "Microsoft.CSharp": "(,4.7.32767]",
          "Microsoft.VisualBasic": "(,10.4.32767]",
          "Microsoft.Win32.Primitives": "(,4.3.32767]",
          "Microsoft.Win32.Registry": "(,5.0.32767]",
          "runtime.any.System.Collections": "(,4.3.32767]",
          "runtime.any.System.Diagnostics.Tools": "(,4.3.32767]",
          "runtime.any.System.Diagnostics.Tracing": "(,4.3.32767]",
          "runtime.any.System.Globalization": "(,4.3.32767]",
          "runtime.any.System.Globalization.Calendars": "(,4.3.32767]",
          "runtime.any.System.IO": "(,4.3.32767]",
          "runtime.any.System.Reflection": "(,4.3.32767]",
          "runtime.any.System.Reflection.Extensions": "(,4.3.32767]",
          "runtime.any.System.Reflection.Primitives": "(,4.3.32767]",
          "runtime.any.System.Resources.ResourceManager": "(,4.3.32767]",
          "runtime.any.System.Runtime": "(,4.3.32767]",
          "runtime.any.System.Runtime.Handles": "(,4.3.32767]",
          "runtime.any.System.Runtime.InteropServices": "(,4.3.32767]",
          "runtime.any.System.Text.Encoding": "(,4.3.32767]",
          "runtime.any.System.Text.Encoding.Extensions": "(,4.3.32767]",
          "runtime.any.System.Threading.Tasks": "(,4.3.32767]",
          "runtime.any.System.Threading.Timer": "(,4.3.32767]",
          "runtime.aot.System.Collections": "(,4.3.32767]",
          "runtime.aot.System.Diagnostics.Tools": "(,4.3.32767]",
          "runtime.aot.System.Diagnostics.Tracing": "(,4.3.32767]",
          "runtime.aot.System.Globalization": "(,4.3.32767]",
          "runtime.aot.System.Globalization.Calendars": "(,4.3.32767]",
          "runtime.aot.System.IO": "(,4.3.32767]",
          "runtime.aot.System.Reflection": "(,4.3.32767]",
          "runtime.aot.System.Reflection.Extensions": "(,4.3.32767]",
          "runtime.aot.System.Reflection.Primitives": "(,4.3.32767]",
          "runtime.aot.System.Resources.ResourceManager": "(,4.3.32767]",
          "runtime.aot.System.Runtime": "(,4.3.32767]",
          "runtime.aot.System.Runtime.Handles": "(,4.3.32767]",
          "runtime.aot.System.Runtime.InteropServices": "(,4.3.32767]",
          "runtime.aot.System.Text.Encoding": "(,4.3.32767]",
          "runtime.aot.System.Text.Encoding.Extensions": "(,4.3.32767]",
          "runtime.aot.System.Threading.Tasks": "(,4.3.32767]",
          "runtime.aot.System.Threading.Timer": "(,4.3.32767]",
          "runtime.debian.8-x64.runtime.native.System": "(,4.3.32767]",
          "runtime.debian.8-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
          "runtime.debian.8-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
          "runtime.debian.8-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
          "runtime.debian.8-x64.runtime.native.System.Security.Cryptography": "(,4.3.32767]",
          "runtime.debian.8-x64.runtime.native.System.Security.Cryptography.OpenSsl": "(,4.3.32767]",
          "runtime.debian.9-x64.runtime.native.System": "(,4.3.32767]",
          "runtime.debian.9-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
          "runtime.debian.9-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
          "runtime.debian.9-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
          "runtime.fedora.23-x64.runtime.native.System": "(,4.3.32767]",
          "runtime.fedora.23-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
          "runtime.fedora.23-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
          "runtime.fedora.23-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
          "runtime.fedora.23-x64.runtime.native.System.Security.Cryptography": "(,4.3.32767]",
          "runtime.fedora.23-x64.runtime.native.System.Security.Cryptography.OpenSsl": "(,4.3.32767]",
          "runtime.fedora.24-x64.runtime.native.System": "(,4.3.32767]",
          "runtime.fedora.24-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
          "runtime.fedora.24-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
          "runtime.fedora.24-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
          "runtime.fedora.24-x64.runtime.native.System.Security.Cryptography": "(,4.3.32767]",
          "runtime.fedora.24-x64.runtime.native.System.Security.Cryptography.OpenSsl": "(,4.3.32767]",
          "runtime.fedora.27-x64.runtime.native.System": "(,4.3.32767]",
          "runtime.fedora.27-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
          "runtime.fedora.27-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
          "runtime.fedora.27-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
          "runtime.fedora.28-x64.runtime.native.System": "(,4.3.32767]",
          "runtime.fedora.28-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
          "runtime.fedora.28-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
          "runtime.fedora.28-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
          "runtime.opensuse.13.2-x64.runtime.native.System": "(,4.3.32767]",
          "runtime.opensuse.13.2-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
          "runtime.opensuse.13.2-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
          "runtime.opensuse.13.2-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
          "runtime.opensuse.13.2-x64.runtime.native.System.Security.Cryptography": "(,4.3.32767]",
          "runtime.opensuse.13.2-x64.runtime.native.System.Security.Cryptography.OpenSsl": "(,4.3.32767]",
          "runtime.opensuse.42.1-x64.runtime.native.System": "(,4.3.32767]",
          "runtime.opensuse.42.1-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
          "runtime.opensuse.42.1-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
          "runtime.opensuse.42.1-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
          "runtime.opensuse.42.1-x64.runtime.native.System.Security.Cryptography": "(,4.3.32767]",
          "runtime.opensuse.42.1-x64.runtime.native.System.Security.Cryptography.OpenSsl": "(,4.3.32767]",
          "runtime.opensuse.42.3-x64.runtime.native.System": "(,4.3.32767]",
          "runtime.opensuse.42.3-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
          "runtime.opensuse.42.3-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
          "runtime.opensuse.42.3-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
          "runtime.osx.10.10-x64.runtime.native.System": "(,4.3.32767]",
          "runtime.osx.10.10-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
          "runtime.osx.10.10-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
          "runtime.osx.10.10-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
          "runtime.osx.10.10-x64.runtime.native.System.Security.Cryptography": "(,4.3.32767]",
          "runtime.osx.10.10-x64.runtime.native.System.Security.Cryptography.Apple": "(,4.3.32767]",
          "runtime.osx.10.10-x64.runtime.native.System.Security.Cryptography.OpenSsl": "(,4.3.32767]",
          "runtime.rhel.7-x64.runtime.native.System": "(,4.3.32767]",
          "runtime.rhel.7-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
          "runtime.rhel.7-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
          "runtime.rhel.7-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
          "runtime.rhel.7-x64.runtime.native.System.Security.Cryptography": "(,4.3.32767]",
          "runtime.rhel.7-x64.runtime.native.System.Security.Cryptography.OpenSsl": "(,4.3.32767]",
          "runtime.ubuntu.14.04-x64.runtime.native.System": "(,4.3.32767]",
          "runtime.ubuntu.14.04-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
          "runtime.ubuntu.14.04-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
          "runtime.ubuntu.14.04-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
          "runtime.ubuntu.14.04-x64.runtime.native.System.Security.Cryptography": "(,4.3.32767]",
          "runtime.ubuntu.14.04-x64.runtime.native.System.Security.Cryptography.OpenSsl": "(,4.3.32767]",
          "runtime.ubuntu.16.04-x64.runtime.native.System": "(,4.3.32767]",
          "runtime.ubuntu.16.04-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
          "runtime.ubuntu.16.04-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
          "runtime.ubuntu.16.04-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
          "runtime.ubuntu.16.04-x64.runtime.native.System.Security.Cryptography": "(,4.3.32767]",
          "runtime.ubuntu.16.04-x64.runtime.native.System.Security.Cryptography.OpenSsl": "(,4.3.32767]",
          "runtime.ubuntu.16.10-x64.runtime.native.System": "(,4.3.32767]",
          "runtime.ubuntu.16.10-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
          "runtime.ubuntu.16.10-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
          "runtime.ubuntu.16.10-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
          "runtime.ubuntu.16.10-x64.runtime.native.System.Security.Cryptography": "(,4.3.32767]",
          "runtime.ubuntu.16.10-x64.runtime.native.System.Security.Cryptography.OpenSsl": "(,4.3.32767]",
          "runtime.ubuntu.18.04-x64.runtime.native.System": "(,4.3.32767]",
          "runtime.ubuntu.18.04-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
          "runtime.ubuntu.18.04-x64.runtime.native.System.Net.Http": "(,4.3.32767]",
          "runtime.ubuntu.18.04-x64.runtime.native.System.Net.Security": "(,4.3.32767]",
          "runtime.unix.Microsoft.Win32.Primitives": "(,4.3.32767]",
          "runtime.unix.System.Console": "(,4.3.32767]",
          "runtime.unix.System.Diagnostics.Debug": "(,4.3.32767]",
          "runtime.unix.System.IO.FileSystem": "(,4.3.32767]",
          "runtime.unix.System.Net.Primitives": "(,4.3.32767]",
          "runtime.unix.System.Net.Sockets": "(,4.3.32767]",
          "runtime.unix.System.Private.Uri": "(,4.3.32767]",
          "runtime.unix.System.Runtime.Extensions": "(,4.3.32767]",
          "runtime.win.Microsoft.Win32.Primitives": "(,4.3.32767]",
          "runtime.win.System.Console": "(,4.3.32767]",
          "runtime.win.System.Diagnostics.Debug": "(,4.3.32767]",
          "runtime.win.System.IO.FileSystem": "(,4.3.32767]",
          "runtime.win.System.Net.Primitives": "(,4.3.32767]",
          "runtime.win.System.Net.Sockets": "(,4.3.32767]",
          "runtime.win.System.Runtime.Extensions": "(,4.3.32767]",
          "runtime.win10-arm-aot.runtime.native.System.IO.Compression": "(,4.0.32767]",
          "runtime.win10-arm64.runtime.native.System.IO.Compression": "(,4.3.32767]",
          "runtime.win10-x64-aot.runtime.native.System.IO.Compression": "(,4.0.32767]",
          "runtime.win10-x86-aot.runtime.native.System.IO.Compression": "(,4.0.32767]",
          "runtime.win7-x64.runtime.native.System.IO.Compression": "(,4.3.32767]",
          "runtime.win7-x86.runtime.native.System.IO.Compression": "(,4.3.32767]",
          "runtime.win7.System.Private.Uri": "(,4.3.32767]",
          "runtime.win8-arm.runtime.native.System.IO.Compression": "(,4.3.32767]",
          "System.AppContext": "(,4.3.32767]",
          "System.Buffers": "(,5.0.32767]",
          "System.Collections": "(,4.3.32767]",
          "System.Collections.Concurrent": "(,4.3.32767]",
          "System.Collections.Immutable": "(,10.0.32767]",
          "System.Collections.NonGeneric": "(,4.3.32767]",
          "System.Collections.Specialized": "(,4.3.32767]",
          "System.ComponentModel": "(,4.3.32767]",
          "System.ComponentModel.Annotations": "(,4.3.32767]",
          "System.ComponentModel.EventBasedAsync": "(,4.3.32767]",
          "System.ComponentModel.Primitives": "(,4.3.32767]",
          "System.ComponentModel.TypeConverter": "(,4.3.32767]",
          "System.Console": "(,4.3.32767]",
          "System.Data.Common": "(,4.3.32767]",
          "System.Data.DataSetExtensions": "(,4.4.32767]",
          "System.Diagnostics.Contracts": "(,4.3.32767]",
          "System.Diagnostics.Debug": "(,4.3.32767]",
          "System.Diagnostics.DiagnosticSource": "(,10.0.32767]",
          "System.Diagnostics.FileVersionInfo": "(,4.3.32767]",
          "System.Diagnostics.Process": "(,4.3.32767]",
          "System.Diagnostics.StackTrace": "(,4.3.32767]",
          "System.Diagnostics.TextWriterTraceListener": "(,4.3.32767]",
          "System.Diagnostics.Tools": "(,4.3.32767]",
          "System.Diagnostics.TraceSource": "(,4.3.32767]",
          "System.Diagnostics.Tracing": "(,4.3.32767]",
          "System.Drawing.Primitives": "(,4.3.32767]",
          "System.Dynamic.Runtime": "(,4.3.32767]",
          "System.Formats.Asn1": "(,10.0.32767]",
          "System.Formats.Tar": "(,10.0.32767]",
          "System.Globalization": "(,4.3.32767]",
          "System.Globalization.Calendars": "(,4.3.32767]",
          "System.Globalization.Extensions": "(,4.3.32767]",
          "System.IO": "(,4.3.32767]",
          "System.IO.Compression": "(,4.3.32767]",
          "System.IO.Compression.ZipFile": "(,4.3.32767]",
          "System.IO.FileSystem": "(,4.3.32767]",
          "System.IO.FileSystem.AccessControl": "(,4.4.32767]",
          "System.IO.FileSystem.DriveInfo": "(,4.3.32767]",
          "System.IO.FileSystem.Primitives": "(,4.3.32767]",
          "System.IO.FileSystem.Watcher": "(,4.3.32767]",
          "System.IO.IsolatedStorage": "(,4.3.32767]",
          "System.IO.MemoryMappedFiles": "(,4.3.32767]",
          "System.IO.Pipelines": "(,10.0.32767]",
          "System.IO.Pipes": "(,4.3.32767]",
          "System.IO.Pipes.AccessControl": "(,5.0.32767]",
          "System.IO.UnmanagedMemoryStream": "(,4.3.32767]",
          "System.Linq": "(,4.3.32767]",
          "System.Linq.AsyncEnumerable": "(,10.0.32767]",
          "System.Linq.Expressions": "(,4.3.32767]",
          "System.Linq.Parallel": "(,4.3.32767]",
          "System.Linq.Queryable": "(,4.3.32767]",
          "System.Memory": "(,5.0.32767]",
          "System.Net.Http": "(,4.3.32767]",
          "System.Net.Http.Json": "(,10.0.32767]",
          "System.Net.NameResolution": "(,4.3.32767]",
          "System.Net.NetworkInformation": "(,4.3.32767]",
          "System.Net.Ping": "(,4.3.32767]",
          "System.Net.Primitives": "(,4.3.32767]",
          "System.Net.Requests": "(,4.3.32767]",
          "System.Net.Security": "(,4.3.32767]",
          "System.Net.ServerSentEvents": "(,10.0.32767]",
          "System.Net.Sockets": "(,4.3.32767]",
          "System.Net.WebHeaderCollection": "(,4.3.32767]",
          "System.Net.WebSockets": "(,4.3.32767]",
          "System.Net.WebSockets.Client": "(,4.3.32767]",
          "System.Numerics.Vectors": "(,5.0.32767]",
          "System.ObjectModel": "(,4.3.32767]",
          "System.Private.DataContractSerialization": "(,4.3.32767]",
          "System.Private.Uri": "(,4.3.32767]",
          "System.Reflection": "(,4.3.32767]",
          "System.Reflection.DispatchProxy": "(,6.0.32767]",
          "System.Reflection.Emit": "(,4.7.32767]",
          "System.Reflection.Emit.ILGeneration": "(,4.7.32767]",
          "System.Reflection.Emit.Lightweight": "(,4.7.32767]",
          "System.Reflection.Extensions": "(,4.3.32767]",
          "System.Reflection.Metadata": "(,10.0.32767]",
          "System.Reflection.Primitives": "(,4.3.32767]",
          "System.Reflection.TypeExtensions": "(,4.3.32767]",
          "System.Resources.Reader": "(,4.3.32767]",
          "System.Resources.ResourceManager": "(,4.3.32767]",
          "System.Resources.Writer": "(,4.3.32767]",
          "System.Runtime": "(,4.3.32767]",
          "System.Runtime.CompilerServices.Unsafe": "(,7.0.32767]",
          "System.Runtime.CompilerServices.VisualC": "(,4.3.32767]",
          "System.Runtime.Extensions": "(,4.3.32767]",
          "System.Runtime.Handles": "(,4.3.32767]",
          "System.Runtime.InteropServices": "(,4.3.32767]",
          "System.Runtime.InteropServices.RuntimeInformation": "(,4.3.32767]",
          "System.Runtime.Loader": "(,4.3.32767]",
          "System.Runtime.Numerics": "(,4.3.32767]",
          "System.Runtime.Serialization.Formatters": "(,4.3.32767]",
          "System.Runtime.Serialization.Json": "(,4.3.32767]",
          "System.Runtime.Serialization.Primitives": "(,4.3.32767]",
          "System.Runtime.Serialization.Xml": "(,4.3.32767]",
          "System.Security.AccessControl": "(,6.0.32767]",
          "System.Security.Claims": "(,4.3.32767]",
          "System.Security.Cryptography.Algorithms": "(,4.3.32767]",
          "System.Security.Cryptography.Cng": "(,5.0.32767]",
          "System.Security.Cryptography.Csp": "(,4.3.32767]",
          "System.Security.Cryptography.Encoding": "(,4.3.32767]",
          "System.Security.Cryptography.OpenSsl": "(,5.0.32767]",
          "System.Security.Cryptography.Primitives": "(,4.3.32767]",
          "System.Security.Cryptography.X509Certificates": "(,4.3.32767]",
          "System.Security.Principal": "(,4.3.32767]",
          "System.Security.Principal.Windows": "(,5.0.32767]",
          "System.Security.SecureString": "(,4.3.32767]",
          "System.Text.Encoding": "(,4.3.32767]",
          "System.Text.Encoding.CodePages": "(,10.0.32767]",
          "System.Text.Encoding.Extensions": "(,4.3.32767]",
          "System.Text.Encodings.Web": "(,10.0.32767]",
          "System.Text.Json": "(,10.0.32767]",
          "System.Text.RegularExpressions": "(,4.3.32767]",
          "System.Threading": "(,4.3.32767]",
          "System.Threading.AccessControl": "(,10.0.32767]",
          "System.Threading.Channels": "(,10.0.32767]",
          "System.Threading.Overlapped": "(,4.3.32767]",
          "System.Threading.Tasks": "(,4.3.32767]",
          "System.Threading.Tasks.Dataflow": "(,10.0.32767]",
          "System.Threading.Tasks.Extensions": "(,5.0.32767]",
          "System.Threading.Tasks.Parallel": "(,4.3.32767]",
          "System.Threading.Thread": "(,4.3.32767]",
          "System.Threading.ThreadPool": "(,4.3.32767]",
          "System.Threading.Timer": "(,4.3.32767]",
          "System.ValueTuple": "(,4.5.32767]",
          "System.Xml.ReaderWriter": "(,4.3.32767]",
          "System.Xml.XDocument": "(,4.3.32767]",
          "System.Xml.XmlDocument": "(,4.3.32767]",
          "System.Xml.XmlSerializer": "(,4.3.32767]",
          "System.Xml.XPath": "(,4.3.32767]",
          "System.Xml.XPath.XDocument": "(,5.0.32767]"
        }
      }
    }
  }
}
```

## File: Csharp2/obj/project.nuget.cache
```
{
  "version": 2,
  "dgSpecHash": "J9/o89bvPVE=",
  "success": true,
  "projectFilePath": "C:\\Users\\m9789\\source\\repos\\Csharp2\\Csharp2\\Csharp2.csproj",
  "expectedPackageFiles": [],
  "logs": []
}
```

## File: Csharp2/SupportSystem/SupportSystem.cs
```csharp
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Channels;

namespace Csharp2.SupportSystem
{
    internal class SupportSystem
    {
        // HashSet
        public HashSet<string> ipAdreses = new HashSet<string>();

        //Queue
        public Queue<string> tickets = new Queue<string>();

        //Dictionary
        Dictionary<int, string> idEmployees = new Dictionary<int, string>(); // int - ID сотрудника поддержки, string - его имя

        public void addHashSet()
        {
            ipAdreses.Add("192.168.1.1");
            ipAdreses.Add("10.0.0.5");
            ipAdreses.Add("192.168.1.1");

            foreach(var el in ipAdreses)
            {
                Console.WriteLine(el);
            }
        }

        public void addTikets()
        {
            tickets.Enqueue("Проблема с входом");
            tickets.Enqueue("Ошибка оплаты");
            tickets.Enqueue("Забыл пароль");
   
        }

        public void removeTickets()
        {
            while (tickets.Count > 0)
            {
                
                string ticket = tickets.Dequeue(); // достали и сразу удалили из начала очереди
                Console.WriteLine($"Оператор обрабатывает запрос: {ticket}");
            }
        }

        public void addEmployees()
        {
            idEmployees.Add(1, "Алексей");
            idEmployees.Add(2, "Ольга");
        }

        public void searchEmployees(int item)
        {
            if (idEmployees.ContainsKey(item)) // че делает ContainsKey?
                Console.WriteLine($"Найден новый сотрудник: {idEmployees[item]}");
            else
                Console.WriteLine("Сотрудник с таким ID не найден.");
        }

    }
}
```

## File: Csharp2/Csharp2.csproj
```
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

</Project>
```

## File: Csharp2.slnx
```
<Solution>
  <Project Path="Csharp2/Csharp2.csproj" />
</Solution>
```

## File: Csharp2/obj/Debug/net10.0/Csharp2.csproj.FileListAbsolute.txt
```
C:\Users\Maksim\source\repos\Csharp2\Csharp2\bin\Debug\net10.0\Csharp2.exe
C:\Users\Maksim\source\repos\Csharp2\Csharp2\bin\Debug\net10.0\Csharp2.deps.json
C:\Users\Maksim\source\repos\Csharp2\Csharp2\bin\Debug\net10.0\Csharp2.runtimeconfig.json
C:\Users\Maksim\source\repos\Csharp2\Csharp2\bin\Debug\net10.0\Csharp2.dll
C:\Users\Maksim\source\repos\Csharp2\Csharp2\bin\Debug\net10.0\Csharp2.pdb
C:\Users\Maksim\source\repos\Csharp2\Csharp2\obj\Debug\net10.0\Csharp2.GeneratedMSBuildEditorConfig.editorconfig
C:\Users\Maksim\source\repos\Csharp2\Csharp2\obj\Debug\net10.0\Csharp2.AssemblyInfoInputs.cache
C:\Users\Maksim\source\repos\Csharp2\Csharp2\obj\Debug\net10.0\Csharp2.AssemblyInfo.cs
C:\Users\Maksim\source\repos\Csharp2\Csharp2\obj\Debug\net10.0\Csharp2.csproj.CoreCompileInputs.cache
C:\Users\Maksim\source\repos\Csharp2\Csharp2\obj\Debug\net10.0\Csharp2.dll
C:\Users\Maksim\source\repos\Csharp2\Csharp2\obj\Debug\net10.0\refint\Csharp2.dll
C:\Users\Maksim\source\repos\Csharp2\Csharp2\obj\Debug\net10.0\Csharp2.pdb
C:\Users\Maksim\source\repos\Csharp2\Csharp2\obj\Debug\net10.0\Csharp2.genruntimeconfig.cache
C:\Users\Maksim\source\repos\Csharp2\Csharp2\obj\Debug\net10.0\ref\Csharp2.dll
C:\Users\Maksim\source\repos\Csharp2\Csharp2\obj\Debug\net10.0\Csharp2.csproj.Up2Date
C:\Users\Maksim\source\repos\Csharp2\Csharp2\obj\Debug\net10.0\Csharp2.sourcelink.json
C:\Users\m9789\source\repos\Csharp2\Csharp2\obj\Debug\net10.0\Csharp2.GeneratedMSBuildEditorConfig.editorconfig
C:\Users\m9789\source\repos\Csharp2\Csharp2\obj\Debug\net10.0\Csharp2.AssemblyInfoInputs.cache
C:\Users\m9789\source\repos\Csharp2\Csharp2\obj\Debug\net10.0\Csharp2.AssemblyInfo.cs
C:\Users\m9789\source\repos\Csharp2\Csharp2\obj\Debug\net10.0\Csharp2.csproj.CoreCompileInputs.cache
C:\Users\m9789\source\repos\Csharp2\Csharp2\obj\Debug\net10.0\Csharp2.sourcelink.json
C:\Users\m9789\source\repos\Csharp2\Csharp2\obj\Debug\net10.0\Csharp2.dll
C:\Users\m9789\source\repos\Csharp2\Csharp2\obj\Debug\net10.0\refint\Csharp2.dll
C:\Users\m9789\source\repos\Csharp2\Csharp2\obj\Debug\net10.0\Csharp2.pdb
```

## File: Csharp2/obj/Debug/net10.0/Csharp2.sourcelink.json
```json
{"documents":{"C:\\Users\\m9789\\source\\repos\\Csharp2\\*":"https://raw.githubusercontent.com/Tps164/Csharp2/5ad42579caaa304ec4d4cb94b257124068f169e3/*"}}
```

## File: .gitignore
```
.vs/
repomix-output.md
```

## File: Csharp2/obj/Debug/net10.0/Csharp2.AssemblyInfo.cs
```csharp
//------------------------------------------------------------------------------
// <auto-generated>
//     Этот код создан программой.
//     Исполняемая версия:4.0.30319.42000
//
//     Изменения в этом файле могут привести к неправильной работе и будут потеряны в случае
//     повторной генерации кода.
// </auto-generated>
//------------------------------------------------------------------------------

using System;
using System.Reflection;

[assembly: System.Reflection.AssemblyCompanyAttribute("Csharp2")]
[assembly: System.Reflection.AssemblyConfigurationAttribute("Debug")]
[assembly: System.Reflection.AssemblyFileVersionAttribute("1.0.0.0")]
[assembly: System.Reflection.AssemblyInformationalVersionAttribute("1.0.0+5ad42579caaa304ec4d4cb94b257124068f169e3")]
[assembly: System.Reflection.AssemblyProductAttribute("Csharp2")]
[assembly: System.Reflection.AssemblyTitleAttribute("Csharp2")]
[assembly: System.Reflection.AssemblyVersionAttribute("1.0.0.0")]

// Generated by the MSBuild WriteCodeFragment class.
```

## File: Csharp2/obj/Debug/net10.0/Csharp2.AssemblyInfoInputs.cache
```
9cd8596be6b19403ad3879b1421bd1fed115cd24d37487249a58820de896224f
```
