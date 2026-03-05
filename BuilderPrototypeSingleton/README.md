# BuilderPrototypeSingleton - Документация по проекту

## Содержание
1. [BuilderPrototypeSingleton.csproj](#builderprototypesingletoncsproj)
2. [Program.cs](#programcs)
3. [Models](#models)
   1. [Computer.cs](#computercs)
4. [Services](#services)
   1. [ComputerBuilder.cs](#computerbuildercs)
   2. [GamingComputerFactory.cs](#gamingcomputerfactorycs)
   3. [HomeComputerFactory.cs](#homecomputerfactorycs)
   4. [IComputerFactory.cs](#icomputerfactorycs)
   5. [OfficeComputerFactory.cs](#officecomputerfactorycs)
   6. [PrototypeRegistry.cs](#prototyperegistrycs)

## FILE 1: BuilderPrototypeSingleton.csproj

<a id='builderprototypesingletoncsproj'></a>

```xml
﻿<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

</Project>
```

---

## FILE 2: Computer.cs

<a id='computercs'></a>

```csharp
﻿using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices.Swift;
using System.Security.Cryptography;
using System.Text;

namespace BuilderPrototypeSingleton.Models
{
    public class Computer
    {
        private string? _cpu;
        private int? _ram;
        private string? _gpu;
        private List<string>? _additionalComponents;

        public string? Cpu => _cpu;
        public int? Ram => _ram;
        public string? Gpu => _gpu;
        public List<string>? AdditionalComponents => _additionalComponents;
        
        public Computer(string cpu, int ram, string gpu, List<string> additionalComponents)
        {
            _cpu = cpu;
            _ram = ram;
            _gpu = gpu;
            _additionalComponents = additionalComponents;
        }

        public Computer ShallowCopy()
        {
            return (Computer)this.MemberwiseClone();
        }

        public Computer DeepCopy()
        {
            return new Computer(
                _cpu ?? string.Empty, 
                _ram ?? 0,
                _gpu ?? string.Empty,
                new List<string>(_additionalComponents ?? new List<string>()));
        }

        public string Display()
        {
            return new StringBuilder()
                .Append("Computer Information:\n")
                .Append($"CPU Information: {_cpu}\n")
                .Append($"RAM capacity: {_ram}\n GB")
                .Append($"GPU Information: {_gpu}\n")
                .Append("----------------------\n")
                .Append("Additional Components:\n")
                .Append(string.Join("\n", _additionalComponents ?? Enumerable.Empty<string>()))
                .ToString();
        }
    }
}
```

---

## FILE 3: Program.cs

<a id='programcs'></a>

```csharp
﻿using BuilderPrototypeSingleton.Models;
using BuilderPrototypeSingleton.Services;

namespace BuilderPrototypeSingleton
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Demonstrate Builder
            var computerBuilder = new ComputerBuilder();
            var computer = computerBuilder
                .WithCpu("Intel Core i5 12600KF")
                .WithGpu("NVIDIA RTX 3070Ti")
                .WithRam(16)
                .WithComponent("Gigabyte B760m")
                .WithComponent("Samsung EVO990 Pro")
                .Build();

            Console.WriteLine("Созданный ПК через Builder\n" + computer.Display());
            #endregion

            #region Demonstrate Prototype
            var shallowCopy = computer.ShallowCopy();
            var deepCopy = computer.DeepCopy();

            Console.WriteLine(
                $"""

                -----------Поверхностная копия-----------
                Оригинал (хэш списка компонентов): {computer.AdditionalComponents?.GetHashCode()}
                Копия (хэш списка компонентов): {shallowCopy.AdditionalComponents?.GetHashCode()}
                Ссылки одинаковы?: {ReferenceEquals(computer.AdditionalComponents, shallowCopy.AdditionalComponents)}

                """
                );

            Console.WriteLine(
                $"""

                -----------Глубокая копия-----------
                Оригинал (хэш списка компонентов): {computer.AdditionalComponents?.GetHashCode()}
                Копия (хэш списка компонентов): {deepCopy.AdditionalComponents?.GetHashCode()}
                Ссылки одинаковы?: {ReferenceEquals(computer.AdditionalComponents, deepCopy.AdditionalComponents)}
                
                """
                );
            #endregion

            #region Demonstrate Singleton
            var registry1 = PrototypeRegistry.Instance;
            var registry2 = PrototypeRegistry.Instance;

            Console.WriteLine(
                $"""

                -----------Singleton-----------
                Ссылки на экземпляры реестра:
                registry1: {registry1.GetHashCode()}
                registry2: {registry2.GetHashCode()}
                Ссылки одинаковы?: {ReferenceEquals(registry1, registry2)}
                Создание нового экземпляра приводит к созданию того же объекта.

                """
                );

            var gamingComputer = registry1.GetPrototype("Gaming");
            if (gamingComputer != null)
            {
                Console.WriteLine("Полученный прототип из реестра:\n" + gamingComputer.Display());
            }

            Console.WriteLine("\n-----------Модификация прототипа-----------");
            gamingComputer.AdditionalComponents?.Add("Headphones");
            Console.WriteLine("После модификации прототипа:\n" + gamingComputer.Display() + Environment.NewLine);

            Console.WriteLine("-----------Получение нового экземпляра того же прототипа-----------");
            var gamingComputer2 = registry1.GetPrototype("Gaming");
            Console.WriteLine("Получение прототипа по тому же ключу:\n" + gamingComputer2.Display() + Environment.NewLine);
            #endregion
        }
    }
}
```

---

## FILE 4: ComputerBuilder.cs

<a id='computerbuildercs'></a>

```csharp
﻿using BuilderPrototypeSingleton.Models;

namespace BuilderPrototypeSingleton.Services
{
    public class ComputerBuilder
    {
        private string? _cpu;
        private int _ram;
        private string? _gpu;
        private List<string>? _additionalComponents = new();

        public ComputerBuilder WithCpu(string cpu)
        {
            _cpu = cpu;
            return this;
        }
        
        public ComputerBuilder WithRam(int ram) 
        { 
            _ram = ram; 
            return this; 
        }

        public ComputerBuilder WithGpu(string gpu)
        {
            _gpu = gpu;
            return this;
        }

        public ComputerBuilder WithComponent(string component)
        {
            _additionalComponents.Add(component);
            return this;
        }

        public Computer Build()
        {
            return new Computer(_cpu, _ram, _gpu, _additionalComponents);
        }
    }
}
```

---

## FILE 5: GamingComputerFactory.cs

<a id='gamingcomputerfactorycs'></a>

```csharp
﻿using BuilderPrototypeSingleton.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BuilderPrototypeSingleton.Services
{
    public class GamingComputerFactory : IComputerFactory
    {
        public Computer CreateComputer()
        {
            return new ComputerBuilder()
                .WithCpu("Intel Core i9")
                .WithRam(32)
                .WithGpu("NVIDIA GeForce RTX 3080")
                .WithComponent("Gaming Software Suite")
                .WithComponent("High-Refresh-Rate Monitor")
                .Build();
        }
    }
}
```

---

## FILE 6: HomeComputerFactory.cs

<a id='homecomputerfactorycs'></a>

```csharp
﻿using BuilderPrototypeSingleton.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BuilderPrototypeSingleton.Services
{
    public class HomeComputerFactory : IComputerFactory
    {
        public Computer CreateComputer()
        {
            return new ComputerBuilder()
                .WithCpu("AMD Ryzen 5")
                .WithRam(16)
                .WithGpu("NVIDIA GeForce GTX 1660")
                .WithComponent("Media Center Software")
                .WithComponent("Web Browser")
                .Build();
        }
    }
}
```

---

## FILE 7: IComputerFactory.cs

<a id='icomputerfactorycs'></a>

```csharp
﻿using BuilderPrototypeSingleton.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BuilderPrototypeSingleton.Services
{
    public interface IComputerFactory
    {
        public Computer CreateComputer();
    }
}
```

---

## FILE 8: OfficeComputerFactory.cs

<a id='officecomputerfactorycs'></a>

```csharp
﻿using BuilderPrototypeSingleton.Models;

namespace BuilderPrototypeSingleton.Services
{
    public class OfficeComputerFactory : IComputerFactory
    {
        public Computer CreateComputer()
        {
            return new ComputerBuilder()
                .WithCpu("Intel Core i5")
                .WithRam(16)
                .WithGpu("Integrated Graphics")
                .WithComponent("Office Software Suite")
                .WithComponent("Web Browser")
                .Build();
        }
    }
}
```

---

## FILE 9: PrototypeRegistry.cs

<a id='prototyperegistrycs'></a>

```csharp
﻿using BuilderPrototypeSingleton.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BuilderPrototypeSingleton.Services
{
    public sealed class PrototypeRegistry
    {
        private static readonly Lazy<PrototypeRegistry> _instance = new(() => new PrototypeRegistry());
        private readonly Dictionary<string, Computer> _prototypes = new();
        public static PrototypeRegistry Instance => _instance.Value;

        private PrototypeRegistry()
        {
            var officeFactory = new OfficeComputerFactory();
            var gamingFactory = new GamingComputerFactory();
            var homeFactory = new HomeComputerFactory();

            _prototypes["Office"] = officeFactory.CreateComputer();
            _prototypes["Gaming"] = gamingFactory.CreateComputer();
            _prototypes["Home"] = homeFactory.CreateComputer();
        }

        public Computer? GetPrototype(string key)
        {
            if (_prototypes.TryGetValue(key, out var prototype))
            {
                return prototype.DeepCopy();
            }
            return null;
        }


    }
}
```

---

