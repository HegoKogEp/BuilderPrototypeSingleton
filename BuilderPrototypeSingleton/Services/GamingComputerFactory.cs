using BuilderPrototypeSingleton.Models;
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
