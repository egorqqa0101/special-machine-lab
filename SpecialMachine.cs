using System;

namespace SpecialMachineApp
{
    abstract class SpecialMachine : IComparable<SpecialMachine>
    {
        private string _name;
        private string _number;
        private double _loadCapacity;
        private int _crewSize;
        private bool _engineIsRunning;

        public SpecialMachine()
        {
            Name = "Пожарная машина";
            Number = "Не указан";
            LoadCapacity = 0;
            CrewSize = 1;
            _engineIsRunning = false;
        }

        public SpecialMachine(string name, string number, double loadCapacity, int crewSize)
        {
            Name = name;
            Number = number;
            LoadCapacity = loadCapacity;
            CrewSize = crewSize;
            _engineIsRunning = false;
        }

        public SpecialMachine(string name, double loadCapacity) : this(name, "А123БД", loadCapacity, 1){}

        public string Name
        {
            get { return _name; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _name = value;
                else
                    throw new ArgumentException("Название не должно быть пустым.");
            }
        }

        public string Number
        {
            get { return _number; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _number = value;
                else
                    throw new ArgumentException("Номер не должен быть пустым.");
            }
        }

        public double LoadCapacity
        {
            get { return _loadCapacity; }
            set
            {
                if (value >= 0 && !double.IsInfinity(value))
                    _loadCapacity = value;
                else
                    throw new ArgumentException("Грузоподъёмность должна быть неотрицательным конечным числом.");
            }
        }

        public int CrewSize
        {
            get { return _crewSize; }
            set
            {
                if (value >= 1)
                    _crewSize = value;
                else
                    throw new ArgumentException("В экипаже должен быть хотя бы один человек.");
            }
        }

        public void StartEngine()
        {
            _engineIsRunning = true;
            Console.WriteLine("Двигатель запущен.");
        }

        public void StopEngine()
        {
            _engineIsRunning = false;
            Console.WriteLine("Двигатель остановлен.");
        }

        public abstract void PerformDuty();
        
        public virtual void IncreaseCvalification()
        {
            Random rd = new Random();
            int x = rd.Next(0, CrewSize);
            Console.Write("На курсы повышения квалификации идут {0} человек", x);
        }


        protected void CheckEngine()
        {
            if (!_engineIsRunning)
                throw new EngineIsOffException("Сначала запустите двигатель.");
        }

        public override string ToString()
        {
            string status = "остановлен";

            if (_engineIsRunning)
                status = "запущен";

            return string.Format("Название: {0}, номер: {1}, грузоподъёмность: {2} т, экипаж: {3}, двигатель: {4}", Name, Number, LoadCapacity, CrewSize, status);
        }

        public int CompareTo(SpecialMachine? other)
        {
            if (other == null)
                return 1;

            int result = other.LoadCapacity.CompareTo(LoadCapacity);
            if (result == 0)
                result = string.Compare(other.Number, Number, StringComparison.Ordinal);

            return result;
        }

        public static bool operator >(SpecialMachine first, SpecialMachine second)
        {
            return first.LoadCapacity > second.LoadCapacity;
        }

        public static bool operator <(SpecialMachine first, SpecialMachine second)
        {
            return first.LoadCapacity < second.LoadCapacity;
        }
    }

}
