using BuilderPrototypeSingleton.Models;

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
