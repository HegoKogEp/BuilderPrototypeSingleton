using BuilderPrototypeSingleton.Models;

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
