using System;

namespace SpecialMachineApp
{
    class PoliceCar : SpecialMachine
    {
        private string _department = "";

        public PoliceCar()
            : this("Полицейская машина", "Не указан", 0, 1, "Дежурная часть") { }

        public PoliceCar(
            string name,
            string number,
            double loadCapacity,
            int crewSize,
            string department
        )
            : base(name, number, loadCapacity, crewSize)
        {
            Department = department;
        }

        public string Department
        {
            get { return _department; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _department = value;
                else
                    throw new ArgumentException("Подразделение не должно быть пустым.");
            }
        }

        public override void PerformDuty()
        {
            CheckEngine();
            Console.WriteLine("Полицейская машина патрулирует территорию.");
        }

        public override string ToString()
        {
            return base.ToString() + string.Format(", подразделение: {0}", Department);
        }

        public override void IncreaseCvalification()
        {
            Random rd = new Random();
            int x = rd.Next(0, CrewSize);
            Console.Write("На курсы повышения квалификации полицейских идут {0} человек", x);
        }
    }
}
