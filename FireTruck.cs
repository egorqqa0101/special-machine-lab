using System;

namespace SpecialMachineApp
{
    class FireTruck : SpecialMachine
    {
        private double _waterCapacity;

        public FireTruck()
            : this("Пожарная машина", "Не указан", 0, 1, 0) { }

        public FireTruck(
            string name,
            string number,
            double loadCapacity,
            int crewSize,
            double waterCapacity
        )
            : base(name, number, loadCapacity, crewSize)
        {
            WaterCapacity = waterCapacity;
        }

        public double WaterCapacity
        {
            get { return _waterCapacity; }
            set
            {
                if (value >= 0 && !double.IsInfinity(value))
                    _waterCapacity = value;
                else
                    throw new ArgumentException(
                        "Объём цистерны должен быть неотрицательным конечным числом."
                    );
            }
        }

        public override void PerformDuty()
        {
            CheckEngine();
            if (WaterCapacity == 0)
                throw new TankIsEmptyException("В цистерне нет воды.");
            Console.WriteLine("Пожарная машина тушит пожар.");
        }

        public override string ToString()
        {
            return base.ToString() + string.Format(", цистерна (л): {0}", WaterCapacity);
        }

        public override void IncreaseCvalification()
        {
            Random rd = new Random();
            int x = rd.Next(0, CrewSize);
            Console.Write("На курсы повышения квалификации пожарных идут {0} человек", x);
        }
    }
}
