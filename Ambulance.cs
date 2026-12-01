using System;

namespace SpecialMachineApp
{
    class Ambulance : SpecialMachine
    {
        private int _patientCapacity;

        public Ambulance() : this("Скорая помощь", "Не указан", 0, 1, 1) {}

        public Ambulance(string name, string number, double loadCapacity, int crewSize, int patientCapacity) : base(name, number, loadCapacity, crewSize)
        {
            PatientCapacity = patientCapacity;
        }

        public int PatientCapacity
        {
            get { return _patientCapacity; }
            set
            {
                if (value >= 1)
                    _patientCapacity = value;
                else
                    throw new ArgumentException("Должно быть хотя бы одно место для пациента.");
            }
        }

        public override void PerformDuty()
        {
            CheckEngine();
            Console.WriteLine("Скорая помощь перевозит пациентов.");
        }

        public override string ToString()
        {
            return base.ToString() + string.Format(", мест для пациентов: {0}", PatientCapacity);
        }

        public override void IncreaseCvalification()
        {
            Random rd = new Random();
            int x = rd.Next(0, CrewSize);
            Console.Write("На курсы повышения медицинской квалификации идут {0} человек", x);
        }
    }
}
