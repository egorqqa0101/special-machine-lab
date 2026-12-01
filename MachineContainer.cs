using System;
using System.Collections.Generic;

namespace SpecialMachineApp
{
    class MachineContainer : IEnumerable<SpecialMachine>
    {
        private LinkedList<SpecialMachine> _machines = new LinkedList<SpecialMachine>();

        public int Count
        {
            get { return _machines.Count; }
        }

        public void Add(SpecialMachine machine)
        {
            _machines.AddLast(machine);
        }

        public bool Remove(SpecialMachine machine)
        {
            return _machines.Remove(machine);
        }

        public bool Contains(SpecialMachine machine)
        {
            return _machines.Contains(machine);
        }

        public SpecialMachine GetFirst()
        {
            if (_machines.First == null)
                throw new InvalidOperationException("Контейнер пустой.");

            return _machines.First.Value;
        }

        public SpecialMachine GetLast()
        {
            if (_machines.Last == null)
                throw new InvalidOperationException("Контейнер пустой.");

            return _machines.Last.Value;
        }

        public List<SpecialMachine> GetByLoadCapacity(double minCapacity)
        {
            List<SpecialMachine> result = new List<SpecialMachine>();
            foreach (SpecialMachine machine in _machines)
            {
                if (machine.LoadCapacity >= minCapacity)
                    result.Add(machine);
            }

            return result;
        }

        public void Clear()
        {
            _machines.Clear();
        }

        public void Print()
        {
            foreach (SpecialMachine machine in _machines)
                Console.WriteLine(machine);
        }

        public IEnumerator<SpecialMachine> GetEnumerator()
        {
            return _machines.GetEnumerator();

        }
        System.Collections.IEnumerator
            System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
