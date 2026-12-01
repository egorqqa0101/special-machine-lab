using System;
using System.IO;
using System.Globalization;
using System.Collections.Generic;

namespace SpecialMachineApp
{
    class MachineFileReader
    {
        public static List<SpecialMachine> Read(string path)
        {
            List<SpecialMachine> machines = new List<SpecialMachine>();
            string[] lines = File.ReadAllLines(path);

            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                    continue;

                try
                {
                    string[] data = lines[i].Split(';');
                    string type = data[0].Trim();
                    int count;

                    switch (type)
                    {
                        case "SpecialMachine":
                            throw new ArgumentException("Укажите конкретный тип машины: FireTruck, FireLadderTruck, Ambulance или PoliceCar.");
                        case "FireTruck":
                        case "Ambulance":
                        case "PoliceCar":
                            count = 6;
                            break;
                        case "FireLadderTruck":
                            count = 7;
                            break;
                        default:
                            throw new ArgumentException("Неизвестный тип машины.");
                    }

                    if (data.Length != count)
                        throw new ArgumentException("Неверное количество полей.");

                    string name = data[1].Trim();
                    string number = data[2].Trim();
                    double loadCapacity = ReadDouble(data[3]);
                    int crewSize = ReadInt(data[4]);
                    SpecialMachine machine;

                    switch (type)
                    {
                        case "FireTruck":
                            machine = new FireTruck(name, number, loadCapacity, crewSize, ReadDouble(data[5]));
                            break;
                        case "FireLadderTruck":
                            machine = new FireLadderTruck(name, number, loadCapacity, crewSize, ReadDouble(data[5]), ReadDouble(data[6]));
                            break;
                        case "Ambulance":
                            machine = new Ambulance(name, number, loadCapacity, crewSize, ReadInt(data[5]));
                            break;
                        case "PoliceCar":
                            machine = new PoliceCar(name, number, loadCapacity, crewSize, data[5].Trim());
                            break;
                        default:
                            throw new ArgumentException("Неизвестный тип машины.");
                    }

                    machines.Add(machine);
                }
                catch (ArgumentException ex)
                {
                    throw new ArgumentException("Строка " + (i + 1) + ": " + ex.Message, ex);
                }
            }

            if (machines.Count == 0)
                throw new ArgumentException("Файл пустой.");

            return machines;
        }

        static double ReadDouble(string value)
        {
            double number;
            if (!double.TryParse(value.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out number))
                throw new ArgumentException("Неверное число: " + value);
            return number;
        }

        static int ReadInt(string value)
        {
            int number;
            if (!int.TryParse(value, out number))
                throw new ArgumentException("Неверное целое число: " + value);
            return number;
        }
    }
}
