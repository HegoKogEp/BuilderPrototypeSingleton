using BuilderPrototypeSingleton.Models;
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
