using System;

namespace SpecialMachineApp
{
    class FireLadderTruck : FireTruck
    {
        private double _ladderHeight;

        public FireLadderTruck()
            : this("Пожарная автолестница", "Не указан", 0, 1, 0, 30) { }

        public FireLadderTruck(
            string name,
            string number,
            double loadCapacity,
            int crewSize,
            double waterCapacity,
            double ladderHeight
        )
            : base(name, number, loadCapacity, crewSize, waterCapacity)
        {
            LadderHeight = ladderHeight;
        }

        public double LadderHeight
        {
            get { return _ladderHeight; }
            set
            {
                if (value > 0 && !double.IsInfinity(value))
                    _ladderHeight = value;
                else
                    throw new ArgumentException(
                        "Высота лестницы должна быть положительным конечным числом."
                    );
            }
        }

        public override void PerformDuty()
        {
            CheckEngine();
            Console.WriteLine("Автолестница спасает людей с высоты.");
        }

        public override string ToString()
        {
            return base.ToString() + string.Format(", лестница (м): {0}", LadderHeight);
        }
    }
}
