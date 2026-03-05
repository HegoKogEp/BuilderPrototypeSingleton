using System;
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
