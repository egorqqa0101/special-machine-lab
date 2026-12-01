using System;

namespace SpecialMachineApp
{

    class TankIsEmptyException : Exception
    {
        public TankIsEmptyException(string message) : base(message) {}
    }

    class EngineIsOffException : Exception
    {
        public EngineIsOffException(string message) : base(message) {}
    }
}
 