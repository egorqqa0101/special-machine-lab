using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using Avalonia;
using ListLib;
using SpecialMachineApp;

namespace SpecialMachineApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Выберите режим запуска:");
            Console.WriteLine("1 - Консольная часть (Лабораторная работа № 4)");
            Console.WriteLine("2 - Консольная часть (Лабораторная работа № 5: ListLib)");
            Console.WriteLine("3 - Графический интерфейс (Лабораторная работа № 6: Avalonia UI)");
            Console.Write("Ваш выбор (1/2/3): ");

            string choice = Console.ReadLine()?.Trim() ?? "3";
            switch (choice)
            {
                case "1":
                    RunLab4Console(args);
                    break;
                case "2":
                    RunLab5Console();
                    break;
                case "3":
                    AppBuilder.Configure<Lab6Avalonia.App>()
                        .UsePlatformDetect()
                        .WithInterFont()
                        .LogToTrace()
                        .StartWithClassicDesktopLifetime(args);
                    break;
                default:
                    Console.WriteLine("Неизвестный выбор.");
                    break;
            }
        }

        static void RunLab5Console()
        {
            var numbers = new ListLib<int>(new[] { 42, 7, 19, 3, 25, 7 });
            Console.WriteLine("Исходный список чисел: " + string.Join(", ", numbers));
            numbers.Sort(Comparer<int>.Default);
            Console.WriteLine("После сортировки по возрастанию: " + string.Join(", ", numbers));
        }

        static void RunLab4Console(string[] args)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "input.txt");
            if (args.Length > 0)
                path = args[0];

            try
            {
                List<SpecialMachine> machines = MachineFileReader.Read(path);

                SpecialMachine[] array = machines.ToArray();
                Console.WriteLine("Исходный массив:");
                PrintMachines(array);

                Console.WriteLine("\nСортировка по грузоподъёмности:");
                SortByLoadCapacity(array);
                PrintMachines(array);

                Console.WriteLine("\nСортировка по названию:");
                SortByName(array);
                PrintMachines(array);

                ShowSortedSet(array);

                Console.WriteLine("\nКласс-контейнер LinkedList:");
                MachineContainer container = new MachineContainer();
                foreach (SpecialMachine machine in array)
                    container.Add(machine);

                container.Print();
                Console.WriteLine("Количество машин: " + container.Count);
                Console.WriteLine("Первая машина: " + container.GetFirst());
                Console.WriteLine("Последняя машина: " + container.GetLast());
                Console.WriteLine("Есть первая машина: " + container.Contains(array[0]));

                Console.WriteLine("Машины с грузоподъёмностью не меньше 3 т:");
                List<SpecialMachine> selected = container.GetByLoadCapacity(3);
                foreach (SpecialMachine machine in selected)
                    Console.WriteLine(machine);

                Console.WriteLine("Удаление первой машины: " + container.Remove(array[0]));
                Console.WriteLine("Есть удалённая машина: " + container.Contains(array[0]));
                container.Print();
                container.Clear();
                Console.WriteLine("После очистки количество машин: " + container.Count);
                Console.WriteLine();


                foreach (SpecialMachine machine in machines)
                {
                    Console.WriteLine(machine);
                    machine.StartEngine();
                    machine.PerformDuty();
                    machine.StopEngine();
                    machine.IncreaseCvalification();
                    Console.WriteLine();
                }

                // if (machines.Count >= 2)
                // {
                //     if (machines[0] > machines[1])
                //         Console.WriteLine("У первой машины грузоподъёмность больше.");
                //     else if (machines[0] < machines[1])
                //         Console.WriteLine("У второй машины грузоподъёмность больше.");
                //     else
                //         Console.WriteLine("Грузоподъёмность машин одинаковая.");
                // }

            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Файл не найден. Проверьте путь: " + path);
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Папка не найдена. Проверьте путь: " + path);
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Нет доступа к файлу. Выберите файл, доступный для чтения.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Проверьте данные в файле и путь к нему: " + ex.Message);
            }
            catch (TankIsEmptyException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (EngineIsOffException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (IOException)
            {
                Console.WriteLine("Не удалось прочитать файл. Проверьте его доступность.");
            }
            catch (Exception ex)
            {
                ErrorLogger.Write(ex, path);
                Console.WriteLine("Произошла ошибка. Попробуйте перезапустить программу.");
            }
        }

        static void SortByLoadCapacity(SpecialMachine[] machines)
        {
            Array.Sort(machines);
        }

        static void SortByName(SpecialMachine[] machines)
        {
            Array.Sort(machines, new MachineNameComparer());
        }

        static void PrintMachines(SpecialMachine[] machines)
        {
            foreach (SpecialMachine machine in machines)
                Console.WriteLine(machine);
        }

        static void ShowSortedSet(SpecialMachine[] machines)
        {
            Console.WriteLine("\nКоллекция SortedSet:");
            SortedSet<SpecialMachine> set = new SortedSet<SpecialMachine>();
            foreach (SpecialMachine machine in machines)
                set.Add(machine);

            foreach (SpecialMachine machine in set)
                Console.WriteLine(machine);

            Console.WriteLine("Количество машин: " + set.Count);
            if (machines.Length > 0)
            {
                SpecialMachine first = machines[0];
                Console.WriteLine("Поиск машины: " + set.Contains(first));
                Console.WriteLine("Повторное добавление: " + set.Add(first));
                Console.WriteLine("Удаление машины: " + set.Remove(first));
                Console.WriteLine("Поиск после удаления: " + set.Contains(first));
            }

            set.Clear();
            Console.WriteLine("После очистки количество машин: " + set.Count);

            MachineContainer container = new MachineContainer();
            foreach (SpecialMachine machine in machines)
            {
                container.Add(machine);
            }

            Console.WriteLine("\nРеализация IEnumerable:");
            foreach (SpecialMachine machine in container)
            {
                Console.WriteLine(machine);
            }
        }
    }
}
