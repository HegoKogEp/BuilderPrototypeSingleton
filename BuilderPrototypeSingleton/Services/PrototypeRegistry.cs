using BuilderPrototypeSingleton.Models;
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
