using BuilderPrototypeSingleton.Models;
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
