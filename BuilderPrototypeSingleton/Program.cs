using BuilderPrototypeSingleton.Models;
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
